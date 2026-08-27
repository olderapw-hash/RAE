using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

internal static class OrpheaUpdateClient
{
	private const string CheckUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=update-check";
	private const string ReleasePublicKey = "<RSAKeyValue><Modulus>0amrHbA3dkmdkiQFRokBqB8CQRSe+0AZy1UN31WE8seNgyurwICHA6f/wD3cZeweCa45SiqG/0mEBRIKeUtpRr/025/di9lvMcL/CYgQ2v755bgEKAq7DqyTV5UrFPCB1HNeFRgcGVXXDLtUoVZsPdih49p1/ypyIJhjVj7RB162YG3yHjpqyQK7Vy0cOZqhpwITRfJDh/Rg0hNIOgU5/e2a456S2Nv4u9s1ayKII+CVZecpXaWO/rB3KkyY0P6mCVga/4KOML1jmVDh5IwuIueR5LSZAFcJAAzyDVichde1GFSyzK8U9XkKSx3BSjYxqySkKGb30McLPcfngoTuzIjyFEeid+e0jKavMfKIBax7OIDwsADr97PCI6bfR2d6lICncEU3UDxqjMLkTx68ZKyVqxdjMc9WkQzhh/Dw/d+/3hSKGfjpvCjXn63I5a0UZyogqHq2FLIbOhfYEI8yXUtaurRQAgPwH9Rcaar2rXfzJvJrU7iGWZUcT/rqJOtr</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private sealed class CheckResponse { public bool ok { get; set; } public bool update_available { get; set; } public Release release { get; set; } }
	private sealed class Release { public string version { get; set; } public string channel { get; set; } public string file_name { get; set; } public string download_url { get; set; } public string sha256 { get; set; } public long file_size { get; set; } public string signature { get; set; } public string changelog { get; set; } public bool mandatory { get; set; } }

	internal static bool CheckAndInstall()
	{
		var user = OrpheaUserSessionClient.Current;
		if (user == null) return false;

		CheckResponse response;
		try
		{
			using (var client = new TimeoutWebClient())
			{
				client.Headers[HttpRequestHeader.ContentType] = "application/json";
				client.Encoding = Encoding.UTF8;
				string current = Assembly.GetExecutingAssembly().GetName().Version.ToString();
				string channel = OrpheaUpdatePreferences.Channel;
				string json = client.UploadString(CheckUrl, "POST", JsonConvert.SerializeObject(new { auth_token = user.AuthToken, device_hash = user.DeviceHash, current_version = current, channel }));
				response = JsonConvert.DeserializeObject<CheckResponse>(json);
			}
		}
		catch (WebException) { return false; }
		catch { return false; }

		if (response == null || !response.ok || !response.update_available || response.release == null) return false;
		var release = response.release;
		Version candidate;
		if (!Version.TryParse(release.version, out candidate) || !OrpheaSecurity.IsStrictUpgrade(candidate))
		{
			MessageBox.Show("A atualização publicada foi recusada porque sua versão não é superior à instalação protegida neste computador.", "Segurança do Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return false;
		}
		string notes = string.IsNullOrWhiteSpace(release.changelog) ? "Nova versão disponível." : release.changelog.Trim();
		string channelLabel = string.Equals(release.channel, "beta", StringComparison.OrdinalIgnoreCase) ? "Beta (testes)" : "Estável";
		DialogResult choice = MessageBox.Show("Orphea Core " + release.version + " está disponível.\nCanal: " + channelLabel + "\n\n" + notes + "\n\nDeseja baixar e instalar agora?", "Atualização do Orphea Core", response.release.mandatory ? MessageBoxButtons.OKCancel : MessageBoxButtons.YesNo, MessageBoxIcon.Information);
		if (choice != DialogResult.Yes && choice != DialogResult.OK)
		{
			if (release.mandatory) Application.Exit();
			return release.mandatory;
		}

		try
		{
			if (!Uri.TryCreate(release.download_url, UriKind.Absolute, out Uri uri) ||
				uri.Scheme != Uri.UriSchemeHttps ||
				!string.Equals(uri.Host, "admin.perfectworldold.com", StringComparison.OrdinalIgnoreCase) ||
				!uri.IsDefaultPort)
				throw new InvalidOperationException("A URL da atualização não é segura.");
			string updateDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "updates");
			Directory.CreateDirectory(updateDir);
			string package = Path.Combine(updateDir, "orphea-" + release.version + ".zip");
			using (var client = new TimeoutWebClient(120000)) client.DownloadFile(uri, package);
			var info = new FileInfo(package);
			if (release.file_size > 0 && info.Length != release.file_size) throw new InvalidDataException("O tamanho do pacote baixado é diferente do publicado.");
			if (!string.Equals(Sha256(package), release.sha256, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("A verificação SHA-256 do pacote falhou.");
			if (!VerifyReleaseSignature(release)) throw new CryptographicException("A assinatura digital da atualização é inválida ou está ausente.");
			ValidatePackage(package, candidate);

			string appDir = AppDomain.CurrentDomain.BaseDirectory;
			string updaterSource = Path.Combine(appDir, "Orphea Updater.exe");
			if (!File.Exists(updaterSource)) throw new FileNotFoundException("O componente Orphea Updater.exe não foi encontrado.");
			string updater = Path.Combine(updateDir, "Orphea Updater.exe");
			File.Copy(updaterSource, updater, true);
			Process.Start(new ProcessStartInfo(updater, "--apply \"" + package + "\" \"" + appDir.TrimEnd('\\') + "\" " + Process.GetCurrentProcess().Id) { UseShellExecute = true });
			return true;
		}
		catch (Exception ex)
		{
			MessageBox.Show("A atualização não foi instalada. O programa atual não foi alterado.\n\n" + ex.Message, "Atualização do Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return false;
		}
	}

	private static bool VerifyReleaseSignature(Release release)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(release.signature) || string.IsNullOrWhiteSpace(release.sha256)) return false;
			string canonical = release.version + "|" + release.channel + "|" + release.sha256.ToLowerInvariant() + "|" + release.file_size.ToString(CultureInfo.InvariantCulture);
			byte[] data = Encoding.UTF8.GetBytes(canonical);
			byte[] signature = Convert.FromBase64String(release.signature);
			using (var rsa = new RSACryptoServiceProvider())
			{
				rsa.PersistKeyInCsp = false;
				rsa.FromXmlString(ReleasePublicKey);
				return rsa.VerifyData(data, CryptoConfig.MapNameToOID("SHA256"), signature);
			}
		}
		catch { return false; }
	}

	private static void ValidatePackage(string package, Version expectedVersion)
	{
		const long MaxCompressedBytes = 250L * 1024 * 1024;
		const long MaxExpandedBytes = 500L * 1024 * 1024;
		if (new FileInfo(package).Length > MaxCompressedBytes) throw new InvalidDataException("O pacote excede o limite de segurança.");

		string verificationDir = Path.Combine(Path.GetTempPath(), "OrpheaVerify-" + Guid.NewGuid().ToString("N"));
		string expectedExe = "Orphea Core 1.7.4.exe";
		try
		{
			Directory.CreateDirectory(verificationDir);
			using (ZipArchive archive = ZipFile.OpenRead(package))
			{
				if (archive.Entries.Count == 0 || archive.Entries.Count > 2000) throw new InvalidDataException("A estrutura do pacote é inválida.");
				long expanded = 0;
				var names = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
				ZipArchiveEntry executableEntry = null;
				foreach (ZipArchiveEntry entry in archive.Entries)
				{
					string normalized = (entry.FullName ?? "").Replace('/', '\\');
					if (string.IsNullOrWhiteSpace(normalized) || Path.IsPathRooted(normalized)) throw new InvalidDataException("O pacote contém um caminho inválido.");
					string destination = Path.GetFullPath(Path.Combine(verificationDir, normalized));
					if (!destination.StartsWith(verificationDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("O pacote tentou gravar fora da instalação.");
					if (!names.Add(normalized.TrimEnd('\\'))) throw new InvalidDataException("O pacote contém arquivos duplicados.");
					expanded += entry.Length;
					if (expanded > MaxExpandedBytes) throw new InvalidDataException("O conteúdo expandido excede o limite de segurança.");
					if (string.Equals(normalized, expectedExe, StringComparison.OrdinalIgnoreCase)) executableEntry = entry;
				}
				if (executableEntry == null || executableEntry.Length == 0) throw new InvalidDataException("O executável principal não foi encontrado no pacote.");
				string temporaryExe = Path.Combine(verificationDir, expectedExe);
				executableEntry.ExtractToFile(temporaryExe, true);
				Version embeddedVersion;
				string actual = FileVersionInfo.GetVersionInfo(temporaryExe).FileVersion;
				if (!Version.TryParse(actual, out embeddedVersion) || embeddedVersion != expectedVersion)
					throw new InvalidDataException("A versão interna do executável não corresponde à versão publicada.");
			}
		}
		finally
		{
			try { if (Directory.Exists(verificationDir)) Directory.Delete(verificationDir, true); } catch { }
		}
	}

	private static string Sha256(string path)
	{
		using (var stream = File.OpenRead(path))
		using (var sha = SHA256.Create()) return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant();
	}

	private sealed class TimeoutWebClient : WebClient
	{
		private readonly int timeout;
		internal TimeoutWebClient(int timeout = 10000) { this.timeout = timeout; }
		protected override WebRequest GetWebRequest(Uri address) { var request = base.GetWebRequest(address); request.Timeout = timeout; return request; }
	}
}
