using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using Newtonsoft.Json;

internal static class OrpheaLicenseClient
{
	internal const string ApiUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=activate";
	internal const string RefreshUrl = "https://admin.perfectworldold.com/admin/apicls/orphea_license_api.php?action=refresh";
	private static readonly string StateDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore");
	private static readonly string StateFile = Path.Combine(StateDirectory, "license.dat");
	internal static ActivationState CurrentState { get; private set; }

	internal sealed class ActivationState
	{
		public string LicenseKeyHint { get; set; }
		public string SessionToken { get; set; }
		public DateTime OfflineUntilUtc { get; set; }
		public DateTime? ExpiresAtUtc { get; set; }
		public int MaxDevices { get; set; }
		public string DeviceHash { get; set; }
	}

	private sealed class ActivationResponse
	{
		public bool ok { get; set; }
		public string error { get; set; }
		public string session_token { get; set; }
		public string offline_until { get; set; }
		public string expires_at { get; set; }
		public int max_devices { get; set; }
	}

	internal static string DeviceHash()
	{
		string machineGuid = "";
		try { using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography")) machineGuid = Convert.ToString(key?.GetValue("MachineGuid")) ?? ""; } catch { }
		string systemDrive = Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\";
		string material = machineGuid + "|" + Environment.MachineName + "|" + systemDrive.ToUpperInvariant();
		using (SHA256 sha = SHA256.Create()) return Hex(sha.ComputeHash(Encoding.UTF8.GetBytes(material)));
	}

	internal static ActivationState Activate(string licenseKey)
	{
		string normalized = (licenseKey ?? "").Trim().ToUpperInvariant();
		if (normalized.Length < 16) throw new InvalidOperationException("Informe uma chave de licença válida.");
		string device = DeviceHash();
		var request = new { license_key = normalized, device_hash = device, device_name = Environment.MachineName, app_version = "1.7.4" };
		string raw;
		try
		{
			using (var client = new WebClient())
			{
				client.Headers[HttpRequestHeader.ContentType] = "application/json";
				client.Encoding = Encoding.UTF8;
				raw = client.UploadString(ApiUrl, "POST", JsonConvert.SerializeObject(request));
			}
		}
		catch (WebException ex)
		{
			string server = "";
			try { using (var reader = new StreamReader(ex.Response?.GetResponseStream() ?? Stream.Null)) server = reader.ReadToEnd(); } catch { }
			ActivationResponse failure = null; try { failure = JsonConvert.DeserializeObject<ActivationResponse>(server); } catch { }
			throw new InvalidOperationException(ErrorText(failure?.error), ex);
		}
		ActivationResponse response = JsonConvert.DeserializeObject<ActivationResponse>(raw);
		if (response == null || !response.ok || string.IsNullOrWhiteSpace(response.session_token)) throw new InvalidOperationException(ErrorText(response?.error));
		DateTime offline; if (!DateTime.TryParse(response.offline_until, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out offline)) offline = DateTime.UtcNow.AddHours(72);
		DateTime expires; DateTime? expiry = DateTime.TryParse(response.expires_at, out expires) ? expires.ToUniversalTime() : (DateTime?)null;
		var state = new ActivationState { LicenseKeyHint = normalized.Substring(Math.Max(0, normalized.Length - 4)), SessionToken = response.session_token, OfflineUntilUtc = offline.ToUniversalTime(), ExpiresAtUtc = expiry, MaxDevices = response.max_devices, DeviceHash = device };
		Save(state); CurrentState = state; return state;
	}

	internal static ActivationState Load()
	{
		try
		{
			if (!File.Exists(StateFile)) return null;
			byte[] encrypted = File.ReadAllBytes(StateFile);
			byte[] clear = ProtectedData.Unprotect(encrypted, Encoding.UTF8.GetBytes("OrpheaCore-1.7.4"), DataProtectionScope.CurrentUser);
			ActivationState state = JsonConvert.DeserializeObject<ActivationState>(Encoding.UTF8.GetString(clear));
			if (state == null || state.DeviceHash != DeviceHash() || state.OfflineUntilUtc <= DateTime.UtcNow) return null;
			CurrentState = state;
			return state;
		}
		catch { return null; }
	}

	internal static ActivationState Refresh(ActivationState current)
	{
		if (current == null || string.IsNullOrWhiteSpace(current.SessionToken)) throw new InvalidOperationException("Sessão de licença inválida.");
		var request = new { session_token = current.SessionToken, device_hash = DeviceHash(), app_version = "1.7.4" };
		string raw;
		try
		{
			using (var client = new WebClient())
			{
				client.Headers[HttpRequestHeader.ContentType] = "application/json";
				client.Encoding = Encoding.UTF8;
				raw = client.UploadString(RefreshUrl, "POST", JsonConvert.SerializeObject(request));
			}
		}
		catch (WebException ex)
		{
			string server = "";
			try { using (var reader = new StreamReader(ex.Response?.GetResponseStream() ?? Stream.Null)) server = reader.ReadToEnd(); } catch { }
			ActivationResponse failure = null; try { failure = JsonConvert.DeserializeObject<ActivationResponse>(server); } catch { }
			if (!string.IsNullOrWhiteSpace(failure?.error)) throw new InvalidOperationException(ErrorText(failure.error), ex);
			throw;
		}
		ActivationResponse response = JsonConvert.DeserializeObject<ActivationResponse>(raw);
		if (response == null || !response.ok || string.IsNullOrWhiteSpace(response.session_token)) throw new InvalidOperationException(ErrorText(response?.error));
		DateTime offline; if (!DateTime.TryParse(response.offline_until, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out offline)) offline = DateTime.UtcNow.AddHours(72);
		DateTime expires; DateTime? expiry = DateTime.TryParse(response.expires_at, out expires) ? expires.ToUniversalTime() : (DateTime?)null;
		current.SessionToken = response.session_token;
		current.OfflineUntilUtc = offline.ToUniversalTime();
		current.ExpiresAtUtc = expiry;
		current.MaxDevices = response.max_devices;
		Save(current);
		CurrentState = current;
		return current;
	}

	internal static ActivationState AcceptAccountLicense(string sessionToken, string offlineUntil, string expiresAt, int maxDevices, string licenseHint)
	{
		if (string.IsNullOrWhiteSpace(sessionToken)) throw new InvalidOperationException("A conta não retornou uma licença válida.");
		DateTime offline; if (!DateTime.TryParse(offlineUntil, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out offline)) offline = DateTime.UtcNow.AddHours(72);
		DateTime expires; DateTime? expiry = DateTime.TryParse(expiresAt, out expires) ? expires.ToUniversalTime() : (DateTime?)null;
		var state = new ActivationState { LicenseKeyHint = licenseHint ?? "", SessionToken = sessionToken, OfflineUntilUtc = offline.ToUniversalTime(), ExpiresAtUtc = expiry, MaxDevices = maxDevices, DeviceHash = DeviceHash() };
		Save(state); CurrentState = state; return state;
	}

	internal static void Clear() { try { if (File.Exists(StateFile)) File.Delete(StateFile); } catch { } }
	private static void Save(ActivationState state) { Directory.CreateDirectory(StateDirectory); byte[] clear=Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(state)); File.WriteAllBytes(StateFile,ProtectedData.Protect(clear,Encoding.UTF8.GetBytes("OrpheaCore-1.7.4"),DataProtectionScope.CurrentUser)); }
	private static string Hex(byte[] value) { var b=new StringBuilder(value.Length*2);foreach(byte item in value)b.Append(item.ToString("x2"));return b.ToString(); }
	private static string ErrorText(string code)
	{
		switch(code){case "invalid_license":return "Chave de licença inválida.";case "license_expired":return "Esta licença expirou.";case "license_suspended":return "Esta licença está suspensa.";case "license_revoked":return "Esta licença foi revogada.";case "device_revoked":return "Este dispositivo foi revogado.";case "device_limit_reached":return "O limite de dispositivos da licença foi atingido.";default:return "Não foi possível validar a licença. Verifique a conexão e tente novamente.";}
	}
}
