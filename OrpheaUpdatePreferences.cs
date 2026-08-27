using System;
using System.IO;
using System.Text;

internal static class OrpheaUpdatePreferences
{
	private const string StableChannel = "stable";
	private const string BetaChannel = "beta";

	private static string PreferencesDirectory => Path.Combine(
		Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"OrpheaCore");

	private static string ChannelFile => Path.Combine(PreferencesDirectory, "update-channel.txt");

	internal static string Channel
	{
		get
		{
			try
			{
				return Normalize(File.ReadAllText(ChannelFile, Encoding.UTF8));
			}
			catch
			{
				return StableChannel;
			}
		}
	}

	internal static bool IsBeta => string.Equals(Channel, BetaChannel, StringComparison.Ordinal);

	internal static void SaveChannel(string channel)
	{
		string normalized = Normalize(channel);
		Directory.CreateDirectory(PreferencesDirectory);
		string temporary = ChannelFile + ".tmp";
		File.WriteAllText(temporary, normalized, new UTF8Encoding(false));

		if (File.Exists(ChannelFile))
		{
			string backup = ChannelFile + ".bak";
			File.Replace(temporary, ChannelFile, backup, true);
			try { File.Delete(backup); } catch { }
		}
		else
		{
			File.Move(temporary, ChannelFile);
		}
	}

	private static string Normalize(string channel)
	{
		return string.Equals((channel ?? "").Trim(), BetaChannel, StringComparison.OrdinalIgnoreCase)
			? BetaChannel
			: StableChannel;
	}
}
