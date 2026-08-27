using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public static class Lang
{
	public static Dictionary<string, Dictionary<string, string>> Langs = new Dictionary<string, Dictionary<string, string>>();

	private static string CurrentLang = "";

	private static Dictionary<string, string> _Lang => Langs[CurrentLang];

	public static void Init()
	{
		string[] files = Directory.GetFiles(Application.StartupPath + "\\Lang", "*.lang");
		string[] array = files;
		foreach (string path in array)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			StreamReader streamReader = new StreamReader(path);
			while (!streamReader.EndOfStream)
			{
				string[] array2 = streamReader.ReadLine().Split('=');
				if (array2.Length > 1)
				{
					dictionary.Add(array2[0], array2[1]);
				}
			}
			streamReader.Close();
			Langs.Add(Path.GetFileNameWithoutExtension(path), dictionary);
		}
	}

	public static void SetLang(string Lang)
	{
		CurrentLang = Lang;
	}

	public static string Translate(string text)
	{
		return (!_Lang.ContainsKey(text)) ? text : _Lang[text];
	}
}
