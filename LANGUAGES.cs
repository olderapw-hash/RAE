using System;
using System.IO;
using System.Windows.Forms;

public class LANGUAGES
{
	public LANG_INFO[] Languages;

	public int Count;

	private void AddLanguage(string Prefix, string Name, string IconName)
	{
		int newSize = ++Count;
		Array.Resize(ref Languages, newSize);
		int num = Count - 1;
		LANG_INFO lANG_INFO = new LANG_INFO();
		lANG_INFO.Prefix = Prefix;
		lANG_INFO.Name = Name;
		lANG_INFO.IconName = IconName;
		lANG_INFO.Index = num;
		Languages[num] = lANG_INFO;
	}

	private void AddDefaultLanguages()
	{
		AddLanguage("ru", "Русский", "ru");
		AddLanguage("en", "English", "en");
		AddLanguage("zh", "中文", "zh");
		AddLanguage("pt", "Português (Brasil)", "pt");
	}

	public LANGUAGES()
	{
		Languages = new LANG_INFO[0];
		Count = 0;
		string text = "\\Lang\\Languages.csv";
		string text2 = Application.StartupPath + text;
		if (!File.Exists(text2))
		{
			AddDefaultLanguages();
			return;
		}
		StreamReader streamReader = File.OpenText(text2);
		string text3 = streamReader.ReadLine();
		if (text3 != null)
		{
			do
			{
				if (!string.IsNullOrWhiteSpace(text3) && !text3.StartsWith("#"))
				{
					string[] array = text3.Split(';');
					if (array.Length >= 3)
					{
						string prefix = array[0];
						switch (prefix)
						{
						case "0":
							prefix = "ru";
							break;
						case "1":
							prefix = "en";
							break;
						case "2":
							prefix = "ch";
							break;
						case "3":
							prefix = "pt";
							break;
						}
						AddLanguage(prefix, array[1], string.IsNullOrWhiteSpace(array[2]) ? prefix : array[2]);
					}
				}
				text3 = streamReader.ReadLine();
			}
			while (text3 != null);
		}
		streamReader.Close();
		if (Count <= 0)
		{
			AddDefaultLanguages();
		}
	}

	public string[] GetLanguages()
	{
		int count = Count;
		string[] array = new string[count];
		int num = 0;
		if (0 < count)
		{
			do
			{
				array[num] = Languages[num].Name;
				num++;
			}
			while (num < Count);
		}
		return array;
	}
}
