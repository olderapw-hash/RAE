using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

internal static class OrpheaSecurity
{
	private static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore");
	private static readonly string StateFile = Path.Combine(Root, "security-state.dat");
	private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("OrpheaCore-SecurityState-1.7.4-v1");

	internal static Version CurrentVersion => Assembly.GetExecutingAssembly().GetName().Version ?? new Version(0, 0);

	internal static bool AcceptCurrentVersion(out string error, bool deferHigherVersion = false)
	{
		error = null;
		try
		{
			Version current = CurrentVersion;
			Version highest = LoadHighestVersion();
			if (highest != null && current < highest)
			{
				error = "Esta instalação é mais antiga que a versão já validada neste computador (" + highest + ").\n\nReinstale ou atualize o Orphea Core.";
				return false;
			}
			if (!deferHigherVersion && (highest == null || current > highest)) SaveHighestVersion(current);
			return true;
		}
		catch (CryptographicException)
		{
			error = "O estado de segurança local não pôde ser validado. Reinstale o Orphea Core para continuar.";
			return false;
		}
	}

	internal static bool IsStrictUpgrade(Version candidate)
	{
		if (candidate == null || candidate <= CurrentVersion) return false;
		Version highest = LoadHighestVersion();
		return highest == null || candidate > highest;
	}

	internal static string WriteCrashReport(Exception exception, string source)
	{
		try
		{
			string directory = Path.Combine(Root, "logs");
			Directory.CreateDirectory(directory);
			string path = Path.Combine(directory, "crash-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
			var text = new StringBuilder();
			text.AppendLine("Orphea Core " + CurrentVersion);
			text.AppendLine("Data: " + DateTime.Now.ToString("O"));
			text.AppendLine("Origem: " + source);
			text.AppendLine("Windows: " + Environment.OSVersion);
			text.AppendLine("64 bits: " + Environment.Is64BitOperatingSystem);
			text.AppendLine("Resumo em português: " + OrpheaDiagnostics.FriendlyError(exception));
			text.AppendLine();
			text.AppendLine(exception?.ToString() ?? "Erro desconhecido.");
			File.WriteAllText(path, text.ToString(), Encoding.UTF8);
			return path;
		}
		catch { return null; }
	}

	private static Version LoadHighestVersion()
	{
		if (!File.Exists(StateFile)) return null;
		byte[] clear = ProtectedData.Unprotect(File.ReadAllBytes(StateFile), Entropy, DataProtectionScope.CurrentUser);
		Version version;
		if (!Version.TryParse(Encoding.UTF8.GetString(clear), out version)) throw new CryptographicException("Estado de versão inválido.");
		return version;
	}

	private static void SaveHighestVersion(Version version)
	{
		Directory.CreateDirectory(Root);
		byte[] clear = Encoding.UTF8.GetBytes(version.ToString());
		File.WriteAllBytes(StateFile, ProtectedData.Protect(clear, Entropy, DataProtectionScope.CurrentUser));
	}
}
