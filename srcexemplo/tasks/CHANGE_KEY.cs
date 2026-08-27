using System.IO;

namespace tasks;

public class CHANGE_KEY
{
	public int key { get; set; }

	public int value { get; set; }

	public int value2 { get; set; }

	public byte type { get; set; }

	internal static void Read(int version, BinaryReader br, CHANGE_KEY CK)
	{
		CK.key = br.ReadInt32();
		CK.value = br.ReadInt32();
		if (version >= 215)
		{
			CK.value2 = br.ReadInt32();
		}
		CK.type = br.ReadByte();
	}

	internal static void Write(int version, BinaryWriter bw, CHANGE_KEY CK)
	{
		bw.Write(CK.key);
		bw.Write(CK.value);
		if (version >= 215)
		{
			bw.Write(CK.value2);
		}
		bw.Write(CK.type);
	}
}
