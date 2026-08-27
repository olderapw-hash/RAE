using System.IO;

namespace tasks;

public class option
{
	public int crypt_key { get; set; }

	public int param { get; set; }

	public short[] text { get; set; } = new short[64];

	public int id { get; set; }

	public string optiontext
	{
		get
		{
			return tasksConvert.decrypt(crypt_key, text);
		}
		set
		{
			text = tasksConvert.encrypt(crypt_key, value, 64, appendZero: false);
		}
	}

	internal static void Read(int version, BinaryReader br, option option)
	{
		option.param = br.ReadInt32();
		option.text = GlobalFunctions.ReadNameChars(64, br);
		option.id = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, option option)
	{
		bw.Write(option.param);
		GlobalFunctions.WriteNameChars(bw, option.text);
		bw.Write(option.id);
	}
}
