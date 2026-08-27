using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NextAIPolicyEditor2.ElementsFile;

internal class ElementsData
{
	public eFile Elements = new eFile();

	private string fPath;

	private MainForm f;

	public ElementsData(string path, MainForm f)
	{
		this.f = f;
		fPath = path;
	}

	public void Read()
	{
		BinaryReader binaryReader = new BinaryReader(new FileStream(fPath, FileMode.Open, FileAccess.Read));
		Elements.version = binaryReader.ReadInt16();
		Elements.sig = binaryReader.ReadInt16();
		ConfLoader confLoader = new ConfLoader();
		if (confLoader.Load(Elements.version))
		{
			f.Progress.Maximum = confLoader.config.lists.Count;
			f.Progress.Value = 0;
			for (int i = 0; i < confLoader.config.lists.Count; i++)
			{
				ProgressBar progress = f.Progress;
				int value = progress.Value + 1;
				progress.Value = value;
				if (confLoader.config.lists[i].offset > 0)
				{
					confLoader.config.lists[i].header = binaryReader.ReadBytes(confLoader.config.lists[i].offset);
				}
				else
				{
					if (i == 20)
					{
						byte[] array = binaryReader.ReadBytes(4);
						byte[] array2 = binaryReader.ReadBytes(4);
						byte[] array3 = binaryReader.ReadBytes(BitConverter.ToInt32(array2, 0));
						byte[] array4 = binaryReader.ReadBytes(4);
						confLoader.config.lists[i].header = new byte[array.Length + array2.Length + array3.Length + array4.Length];
						Array.Copy(array, 0, confLoader.config.lists[i].header, 0, array.Length);
						Array.Copy(array2, 0, confLoader.config.lists[i].header, 4, array2.Length);
						Array.Copy(array3, 0, confLoader.config.lists[i].header, 8, array3.Length);
						Array.Copy(array4, 0, confLoader.config.lists[i].header, 8 + array3.Length, array4.Length);
					}
					if (i == 100)
					{
						byte[] array5 = binaryReader.ReadBytes(4);
						byte[] array6 = binaryReader.ReadBytes(4);
						byte[] array7 = binaryReader.ReadBytes(BitConverter.ToInt32(array6, 0));
						confLoader.config.lists[i].header = new byte[array5.Length + array6.Length + array7.Length];
						Array.Copy(array5, 0, confLoader.config.lists[i].header, 0, array5.Length);
						Array.Copy(array6, 0, confLoader.config.lists[i].header, 4, array6.Length);
						Array.Copy(array7, 0, confLoader.config.lists[i].header, 8, array7.Length);
					}
				}
				if (i == confLoader.config.conv_list)
				{
					byte[] bytes = Encoding.GetEncoding("GBK").GetBytes("facedata\\");
					long position = binaryReader.BaseStream.Position;
					int num = -72 - bytes.Length;
					bool flag = true;
					while (flag)
					{
						flag = false;
						for (int j = 0; j < bytes.Length; j++)
						{
							num++;
							if (binaryReader.ReadByte() != bytes[j])
							{
								flag = true;
								break;
							}
						}
					}
					binaryReader.BaseStream.Position = position;
					confLoader.config.lists[i].types[0] = "byte:" + num;
					eItem eItem2 = new eItem();
					eItem2.values.Add(ReadValue(binaryReader, confLoader.config.lists[i].types[0]));
					confLoader.config.lists[i].items.Add(eItem2);
				}
				else
				{
					int num2 = binaryReader.ReadInt32();
					for (int k = 0; k < num2; k++)
					{
						Application.DoEvents();
						eItem eItem3 = new eItem();
						for (int l = 0; l < confLoader.config.lists[i].types.Count; l++)
						{
							eItem3.values.Add(ReadValue(binaryReader, confLoader.config.lists[i].types[l]));
							if (confLoader.config.lists[i].fields[l].ToLower() == "id")
							{
								eItem3.ID = Convert.ToInt32(eItem3.values.Last());
							}
							else if (confLoader.config.lists[i].fields[l].ToLower() == "name")
							{
								eItem3.name = eItem3.values.Last().ToString();
							}
						}
						confLoader.config.lists[i].items.Add(eItem3);
					}
				}
				Elements.lists.Add(confLoader.config.lists[i]);
			}
		}
		binaryReader.Close();
		MessageBox.Show("Загружен Elements.data версии: " + Elements.version);
		f.Progress.Value = 0;
	}

	public void Save()
	{
	}

	private object ReadValue(BinaryReader br, string type)
	{
		if (type.Contains("int32") || type.Contains("link") || type.Contains("combo"))
		{
			return br.ReadInt32();
		}
		if (type.Contains("float"))
		{
			return br.ReadSingle();
		}
		if (type.Contains("byte"))
		{
			return br.ReadBytes(Convert.ToInt32(type.Split(':')[1]));
		}
		if (type.Contains("wstring"))
		{
			return Encoding.Unicode.GetString(br.ReadBytes(Convert.ToInt32(type.Split(':')[1]))).ToString().Split(default(char))[0];
		}
		if (type.Contains("string"))
		{
			return Encoding.GetEncoding("GBK").GetString(br.ReadBytes(Convert.ToInt32(type.Split(':')[1]))).ToString()
				.Split(default(char))[0];
		}
		return "";
	}
}
