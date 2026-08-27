using System;
using System.IO;
using System.Windows.Forms;

namespace NextAIPolicyEditor2.ElementsFile;

internal class ConfLoader
{
	public eConfig config = new eConfig();

	public bool Load(int version)
	{
		string[] files = Directory.GetFiles(Application.StartupPath + "\\Configs", "PW_*_v" + version + ".cfg");
		if (files.Length == 0)
		{
			MessageBox.Show("Unknown file version: " + version);
			return false;
		}
		StreamReader streamReader = new StreamReader(files[0]);
		config.list_count = Convert.ToInt32(streamReader.ReadLine());
		config.conv_list = Convert.ToInt32(streamReader.ReadLine());
		for (int i = 0; i < config.list_count; i++)
		{
			Application.DoEvents();
			string text = "";
			while (string.IsNullOrEmpty(text))
			{
				text = streamReader.ReadLine();
			}
			eList eList2 = new eList();
			eList2.name = text;
			string text2 = streamReader.ReadLine();
			if (text2 != "AUTO")
			{
				eList2.offset = Convert.ToInt32(text2);
			}
			string[] array = streamReader.ReadLine().Split(';');
			string[] array2 = streamReader.ReadLine().Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].IndexOf(":") > -1 && !array2[j].StartsWith("string") && !array2[j].StartsWith("wstring") && !array2[j].StartsWith("byte") && !array2[j].StartsWith("link") && !array2[j].StartsWith("combo"))
				{
					int num = Convert.ToInt32(array2[j].Split(':')[1]);
					string item = array2[j].Split(':')[0];
					for (int k = 1; k < num + 1; k++)
					{
						eList2.types.Add(item);
						string text3 = array[j];
						if (text3.IndexOf("%") > -1)
						{
							text3 = text3.Replace("%", "{0}");
							text3 = string.Format(text3, k);
						}
						eList2.fields.Add(text3);
					}
				}
				else
				{
					eList2.fields.Add(array[j]);
					eList2.types.Add(array2[j]);
				}
			}
			config.lists.Add(eList2);
		}
		streamReader.Close();
		return true;
	}
}
