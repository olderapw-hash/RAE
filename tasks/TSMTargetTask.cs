using System.IO;

namespace tasks;

public class TSMTargetTask
{
	public uint target1 { get; set; }

	public uint target2 { get; set; }

	internal static void Read(int version, BinaryReader br, TSMTargetTask tts)
	{
		tts.target1 = br.ReadUInt32();
		tts.target2 = br.ReadUInt32();
	}

	internal static void Write(int version, BinaryWriter bw, TSMTargetTask tts)
	{
		bw.Write(tts.target1);
		bw.Write(tts.target2);
	}
}
