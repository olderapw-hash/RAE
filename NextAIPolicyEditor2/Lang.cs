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
		Langs.Clear();
		string directory = Application.StartupPath + "\\Lang";
		string[] files = Directory.Exists(directory) ? Directory.GetFiles(directory, "*.lang") : new string[0];
		string[] array = files;
		foreach (string path in array)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			using (StreamReader streamReader = new StreamReader(path))
			{
				while (!streamReader.EndOfStream)
				{
					string[] array2 = streamReader.ReadLine().Split(new[] { '=' }, 2);
					if (array2.Length > 1) dictionary[array2[0]] = array2[1];
				}
			}
			Langs[Path.GetFileNameWithoutExtension(path)] = dictionary;
		}
		if (Langs.Count == 0) Langs["Português"] = new Dictionary<string, string>();
	}

	public static void SetLang(string Lang)
	{
		CurrentLang = Langs.ContainsKey(Lang) ? Lang : new List<string>(Langs.Keys)[0];
	}

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(CurrentLang) || !Langs.ContainsKey(CurrentLang)) return text;
		return (!_Lang.ContainsKey(text)) ? text : _Lang[text];
	}
}
