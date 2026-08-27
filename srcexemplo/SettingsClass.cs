using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using RSGlobal;

public class SettingsClass
{
	private XmlDocument XMLSettings;

	public static string DefaultFileName;

	public string FileName;

	public bool IsUdeProfile;

	public string DefaultSection;

	public string EncryptedSection;

	public static byte[] EncryptionConstant;

	public static RSCrypt Crypter;

	public bool IsNewProfile;

	public SettingsClass(string ProfilePath)
	{
		IsUdeProfile = false;
		IsNewProfile = false;
		if (ProfilePath == null)
		{
			ProfilePath = DefaultFileName;
		}
		FileName = ProfilePath;
		DefaultSection = "Main";
		EncryptedSection = "Encrypted";
		XMLSettings = new XmlDocument();
		if (File.Exists(FileName))
		{
			try
			{
				XMLSettings.Load(FileName);
			}
			catch (Exception)
			{
			}
		}
		IsUdeProfile = FileName.EndsWith(".udeprofile");
		GC.KeepAlive(this);
	}

	public static void SetEncryptionConstant(byte[] key)
	{
		EncryptionConstant = key;
		Crypter = new RSCrypt(key);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsDefaultProfile()
	{
		bool result = FileName == DefaultFileName;
		GC.KeepAlive(this);
		return result;
	}

	public string GetSetting(string Section, string SettingName, string Default)
	{
		XmlNode xmlNode = XMLSettings.GetElementsByTagName(Section)[0];
		if (xmlNode == null)
		{
			GC.KeepAlive(this);
			return Default;
		}
		foreach (XmlNode item in xmlNode)
		{
			if (item.Name == SettingName)
			{
				string innerText = item.InnerText;
				GC.KeepAlive(this);
				return innerText;
			}
		}
		GC.KeepAlive(this);
		return Default;
	}

	public string GetSetting(string Section, string SettingName)
	{
		return GetSetting(Section, SettingName, "");
	}

	public string GetSetting(string SettingName)
	{
		string defaultSection = DefaultSection;
		return GetSetting(defaultSection, SettingName, "");
	}

	public Point GetSetting(string SettingName, Point Default)
	{
		string setting = GetSetting(SettingName + "_X");
		string setting2 = GetSetting(SettingName + "_Y");
		int result = Default.X;
		int result2 = Default.Y;
		if (int.TryParse(setting, out result) && int.TryParse(setting2, out result2) && result > 0 && result2 > 0)
		{
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			if (result < virtualScreen.Width)
			{
				Rectangle virtualScreen2 = SystemInformation.VirtualScreen;
				if (result2 < virtualScreen2.Height)
				{
					Point result3 = new Point(result, result2);
					GC.KeepAlive(this);
					return result3;
				}
			}
		}
		GC.KeepAlive(this);
		return Default;
	}

	public int GetSetting(string SettingName, int Default, int min, int max)
	{
		string setting = GetSetting(SettingName);
		int result = 0;
		if (!int.TryParse(setting, out result))
		{
			GC.KeepAlive(this);
			return Default;
		}
		if (result < min)
		{
			return min;
		}
		return (result > max) ? max : result;
	}

	public int GetSetting(string SettingName, int Default)
	{
		string setting = GetSetting(SettingName);
		int result = 0;
		if (!int.TryParse(setting, out result))
		{
			GC.KeepAlive(this);
			return Default;
		}
		if (result < int.MinValue)
		{
			return int.MinValue;
		}
		return (result > int.MaxValue) ? int.MaxValue : result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetSetting(string SettingName, [MarshalAs(UnmanagedType.U1)] bool Default)
	{
		string setting = GetSetting(SettingName);
		if (setting.Length > 0)
		{
			bool result = Convert.ToBoolean(setting);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return Default;
	}

	public string[] GetSetting(string SettingName, string[] Default)
	{
		string setting = GetSetting(SettingName);
		if (setting.Length > 0)
		{
			string[] result = setting.Split(';');
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return Default;
	}

	public string GetEncryptedSetting(string SettingName, string Default)
	{
		string setting = GetSetting(EncryptedSection, SettingName, null);
		if (!string.IsNullOrWhiteSpace(setting))
		{
			string result = Crypter.DecryptString(Convert.FromBase64String(setting));
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return Default;
	}

	public void SaveEncryptedSetting(string SettingName, string Value)
	{
		if (!string.IsNullOrWhiteSpace(Value))
		{
			string value = Convert.ToBase64String(Crypter.EncryptString(Value, bBase64: true));
			SaveSetting(EncryptedSection, SettingName, value);
		}
		else
		{
			SaveSetting(EncryptedSection, SettingName, "");
		}
	}

	public void SaveSetting(string Section, string SettingName, object Value)
	{
		if (Value == null)
		{
			return;
		}
		CheckXMLData();
		XmlNode xmlNode = XMLSettings.GetElementsByTagName(Section)[0];
		if (xmlNode != null)
		{
			foreach (XmlNode item in xmlNode)
			{
				if (!(item.Name == SettingName))
				{
					continue;
				}
				item.InnerText = Value.ToString();
				goto IL_010c;
			}
		}
		else
		{
			XmlElement newChild = XMLSettings.CreateElement(Section);
			XmlDocument xMLSettings = XMLSettings;
			XMLSettings.DocumentElement.InsertAfter(newChild, xMLSettings.DocumentElement.LastChild);
			xmlNode = XMLSettings.GetElementsByTagName(Section)[0];
		}
		XmlElement xmlElement = XMLSettings.CreateElement(SettingName);
		xmlElement.InnerText = Value.ToString();
		xmlNode.InsertAfter(xmlElement, xmlNode.LastChild);
		goto IL_010c;
		IL_010c:
		SaveXml(0);
	}

	public void SaveSetting(string SettingName, object Value)
	{
		SaveSetting(DefaultSection, SettingName, Value);
	}

	public void SaveSetting(string SettingName, string[] sa)
	{
		string defaultSection = DefaultSection;
		SaveSetting(defaultSection, SettingName, string.Join(";", sa));
		GC.KeepAlive(this);
	}

	public void SaveSetting(string SettingName, Point p)
	{
		string text = "_X";
		string defaultSection = DefaultSection;
		SaveSetting(defaultSection, SettingName + text, p.X);
		string text2 = "_Y";
		string defaultSection2 = DefaultSection;
		SaveSetting(defaultSection2, SettingName + text2, p.Y);
		GC.KeepAlive(this);
	}

	public void DeleteSetting(string Section, string SettingName)
	{
		CheckXMLData();
		XmlNode xmlNode = XMLSettings.GetElementsByTagName(Section)[0];
		if (xmlNode != null)
		{
			foreach (XmlNode item in xmlNode)
			{
				if (item.Name == SettingName)
				{
					xmlNode.RemoveChild(item);
					break;
				}
			}
		}
		SaveXml(0);
	}

	public void DeleteSetting(string SettingName)
	{
		DeleteSetting(DefaultSection, SettingName);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SaveXml(int attempt)
	{
		try
		{
			XMLSettings.Save(FileName);
		}
		catch (Exception ex)
		{
			attempt++;
			if (attempt < 10)
			{
				Thread.Sleep(100);
				return SaveXml(attempt);
			}
			string caption = "Error during saving xml";
			MessageBox.Show(ex.Message, caption);
		}
		GC.KeepAlive(this);
		return true;
	}

	public void DeleteSection(string Section)
	{
		CheckXMLData();
		XmlNode xmlNode = XMLSettings.GetElementsByTagName("root")[0];
		if (xmlNode != null)
		{
			foreach (XmlNode item in xmlNode)
			{
				if (item.Name == Section)
				{
					xmlNode.RemoveChild(item);
					break;
				}
			}
		}
		SaveXml(0);
	}

	private void CheckXMLData()
	{
		if (XMLSettings.GetElementsByTagName("root")[0] == null)
		{
			if (File.Exists(FileName))
			{
				if (IsFileLocked(FileName))
				{
					throw new IOException("O arquivo " + FileName + " está sendo usado por outro processo.");
				}
				File.Delete(FileName);
			}
			XMLSettings.LoadXml("<?xml version='1.0' encoding='utf-8' standalone='yes'?>\r\n<root ProductName='Angelica Editor'>\r\n</root>");
		}
		GC.KeepAlive(this);
	}

	private bool IsFileLocked(string filePath)
	{
		try
		{
			using FileStream fileStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None);
			fileStream.Close();
		}
		catch (IOException)
		{
			return true;
		}
		return false;
	}

	static SettingsClass()
	{
		string text = "Default.rae";
		string text2 = "\\";
		DefaultFileName = string.Concat(Application.StartupPath + text2, text);
	}
}
