using System.IO;

namespace tasks;

public class task_tm
{
	public int year { get; set; }

	public int month { get; set; }

	public int day { get; set; }

	public int hour { get; set; }

	public int min { get; set; }

	public int wday { get; set; }

	internal static void Read(int version, BinaryReader br, task_tm TM)
	{
		TM.year = br.ReadInt32();
		TM.month = br.ReadInt32();
		TM.day = br.ReadInt32();
		TM.hour = br.ReadInt32();
		TM.min = br.ReadInt32();
		TM.wday = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, task_tm TM)
	{
		bw.Write(TM.year);
		bw.Write(TM.month);
		bw.Write(TM.day);
		bw.Write(TM.hour);
		bw.Write(TM.min);
		bw.Write(TM.wday);
	}
}
