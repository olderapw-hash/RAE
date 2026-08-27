using System.Globalization;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace sTASKedit;

public class Settings
{
	public static Fields Fields;

	public static string XMLFileName = Application.StartupPath + "\\settings.xml";

	public static void WriteXml()
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(Fields));
		TextWriter textWriter = new StreamWriter(XMLFileName);
		xmlSerializer.Serialize(textWriter, Fields);
		textWriter.Close();
	}

	public static void ReadXml()
	{
		Fields = new Fields();
		if (File.Exists(XMLFileName))
		{
			try
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(Fields));
				TextReader textReader = new StreamReader(XMLFileName);
				Fields = xmlSerializer.Deserialize(textReader) as Fields;
				textReader.Close();
			}
			catch
			{
			}
		}
	}

	public static void CheckLanguage()
	{
		CultureInfo installedUICulture = CultureInfo.InstalledUICulture;
		string twoLetterISOLanguageName = installedUICulture.TwoLetterISOLanguageName;
		// Builds antigos gravavam 0 (ingles) mesmo em instalacoes brasileiras.
		// Corrigimos esse legado, preservando escolhas explicitas de russo/chines.
		if (twoLetterISOLanguageName == "pt" && (Fields.Language == -1 || Fields.Language == 0))
		{
			Fields.Language = 3;
		}
		else if (Fields.Language == -1)
		{
			if (twoLetterISOLanguageName == "ru" || twoLetterISOLanguageName == "uk")
			{
				Fields.Language = 1;
			}
			else if (twoLetterISOLanguageName == "zh")
			{
				Fields.Language = 2;
			}
			else
			{
				Fields.Language = 0;
			}
		}
		if (twoLetterISOLanguageName == "zh" && Fields.Language != 2 && MessageBox.Show("启用中文？", "Switch Language", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			Fields.Language = 2;
		}
	}
}
