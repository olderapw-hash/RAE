using System.IO;

namespace tasks;

public class HOME_ITEM_WANTED
{
	public int m_ulHomeItemTid { get; set; }

	public int m_ulHomeItemCount { get; set; } = 1;

	internal static void Read(int version, BinaryReader br, HOME_ITEM_WANTED HIW)
	{
		HIW.m_ulHomeItemTid = br.ReadInt32();
		HIW.m_ulHomeItemCount = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, HOME_ITEM_WANTED HIW)
	{
		bw.Write(HIW.m_ulHomeItemTid);
		bw.Write(HIW.m_ulHomeItemCount);
	}
}
