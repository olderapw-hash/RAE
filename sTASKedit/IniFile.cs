using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace sTASKedit;

public class IniFile
{
	private string Path;

	[DllImport("kernel32")]
	private static extern long WritePrivateProfileString(string Section, string Key, string Value, string FilePath);

	[DllImport("kernel32")]
	private static extern int GetPrivateProfileString(string Section, string Key, string Default, StringBuilder RetVal, int Size, string FilePath);

	public IniFile(string IniPath)
	{
		Path = new FileInfo(IniPath).FullName.ToString();
	}

	public string Read(string Section, string Key)
	{
		StringBuilder stringBuilder = new StringBuilder(255);
		GetPrivateProfileString(Section, Key, "", stringBuilder, 255, Path);
		return stringBuilder.ToString();
	}

	public void Write(string Section, string Key, string Value)
	{
		WritePrivateProfileString(Section, Key, Value, Path);
	}

	public bool KeyExists(string Key, string Section = null)
	{
		return Read(Section, Key).Length > 0;
	}
}
