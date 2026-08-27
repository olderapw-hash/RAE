using System;
using System.Windows.Forms;

public class NotesClass
{
	private SettingsClass XmlNotes;

	public NotesClass()
	{
		string text = "\\Notes.xml";
		XmlNotes = new SettingsClass(Application.StartupPath + text);
		GC.KeepAlive(this);
	}

	public void SetGame(string GamePrefix)
	{
		XmlNotes.DefaultSection = GamePrefix;
	}

	public string GetNote(int l, int id)
	{
		int num = id;
		int num2 = l;
		string text = "-";
		string text2 = "l";
		string setting = XmlNotes.GetSetting(string.Concat(string.Concat(text2 + num2, text), num.ToString()));
		GC.KeepAlive(this);
		return setting;
	}

	public void SetNote(int l, int id, string NoteText)
	{
		int num = id;
		int num2 = l;
		string text = "-";
		string settingName = string.Concat(string.Concat("l" + num2, text), num.ToString());
		SettingsClass xmlNotes = XmlNotes;
		xmlNotes.SaveSetting(xmlNotes.DefaultSection, settingName, NoteText);
		GC.KeepAlive(this);
	}

	public void IDChanged(int l, int old_id, int new_id)
	{
		int num = old_id;
		int num2 = l;
		string text = "-";
		string text2 = "l";
		string setting = XmlNotes.GetSetting(string.Concat(string.Concat(text2 + num2, text), num.ToString()));
		if (setting != "")
		{
			int num3 = new_id;
			int num4 = l;
			string text3 = "-";
			string settingName = string.Concat(string.Concat("l" + num4, text3), num3.ToString());
			SettingsClass xmlNotes = XmlNotes;
			xmlNotes.SaveSetting(xmlNotes.DefaultSection, settingName, setting);
		}
		int num5 = old_id;
		int num6 = l;
		string text4 = "-";
		string settingName2 = string.Concat(string.Concat("l" + num6, text4), num5.ToString());
		SettingsClass xmlNotes2 = XmlNotes;
		xmlNotes2.DeleteSetting(xmlNotes2.DefaultSection, settingName2);
		GC.KeepAlive(this);
	}
}
