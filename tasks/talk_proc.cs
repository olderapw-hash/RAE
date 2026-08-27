using System.IO;

namespace tasks;

public class talk_proc
{
	public int crypt_key { get; set; }

	public int id_talk { get; set; }

	public short[] text { get; set; } = new short[64];

	public int num_window { get; set; }

	public window[] windows { get; set; } = new window[0];

	public string DialogText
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

	internal static void Read(int version, BinaryReader br, int Id, talk_proc tp)
	{
		tp.crypt_key = Id;
		tp.id_talk = br.ReadInt32();
		tp.text = GlobalFunctions.ReadNameChars(64, br);
		tp.num_window = br.ReadInt32();
		tp.windows = new window[tp.num_window];
		for (int i = 0; i < tp.num_window; i++)
		{
			tp.windows[i] = new window();
			tp.windows[i].crypt_key = tp.crypt_key;
			window.Read(version, br, tp.windows[i]);
		}
	}

	internal static void Write(int version, BinaryWriter bw, talk_proc tp)
	{
		bw.Write(tp.id_talk);
		GlobalFunctions.WriteNameChars(bw, tp.text);
		bw.Write(tp.num_window);
		for (int i = 0; i < tp.num_window; i++)
		{
			window.Write(version, bw, tp.windows[i]);
		}
	}
}
