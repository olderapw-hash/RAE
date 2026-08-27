using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RSGlobal;

public class DBReaderClass
{
	public CommonStorage CStorage;

	public GAMES Game;

	public string LangPrefix;

	public string GamePrefix;

	public ushort file_version;

	public bool bChina = false;

	public DBReaderClass(CommonStorage CStorage, string LangPrefix, GAMES Game, string GamePrefix, ushort file_version)
	{
		this.CStorage = CStorage;
		this.LangPrefix = LangPrefix;
		this.Game = Game;
		this.GamePrefix = GamePrefix;
		this.file_version = file_version;
	}

	public string[] Read(string BaseName, [MarshalAs(UnmanagedType.U1)] bool bVersion2, ref string fn)
	{
		if (BaseName == "")
		{
			GC.KeepAlive(this);
			return null;
		}
		ushort num = file_version;
		string text = ((!bVersion2) ? "" : "2");
		string path;
		do
		{
			string text2 = ".udedb";
			string text3 = "_";
			string gamePrefix = GamePrefix;
			string text4 = "\\";
			string langPrefix = LangPrefix;
			string text5 = "\\Database\\";
			path = (fn = string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(Application.StartupPath + text5, langPrefix), text4), gamePrefix), text3), BaseName), num), text2), text));
			num += 65535;
			num = (ushort)((num != 52) ? num : 33);
		}
		while (!File.Exists(path) && (uint)num >= 6u);
		if (!File.Exists(fn))
		{
			GC.KeepAlive(this);
			return null;
		}
		string[] result;
		if (bVersion2)
		{
			result = File.ReadAllLines(fn, Encoding.Unicode);
		}
		else
		{
			string input = File.ReadAllText(fn, Encoding.UTF8);
			input = RSCommon.RemoveComments(input);
			if (input.Contains("\n\n"))
			{
				do
				{
					input = input.Replace("\n\n", "\n");
				}
				while (input.Contains("\n\n"));
			}
			if (input.StartsWith("\n"))
			{
				input = input.Substring(1);
			}
			result = input.Split('\n');
		}
		GC.KeepAlive(this);
		return result;
	}

	public string[] Read(string BaseName)
	{
		string fn = null;
		return Read(BaseName, bVersion2: false, ref fn);
	}
}
