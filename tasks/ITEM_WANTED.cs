using System.IO;

namespace tasks;

public class ITEM_WANTED
{
	public int m_ulItemTemplId { get; set; }

	public bool m_bCommonItem { get; set; } = true;

	public int m_ulItemNum { get; set; }

	public float m_fProb { get; set; }

	public int m_lPeriod { get; set; }

	public uint m_ulServerLimit { get; set; }

	internal static void Read(int version, BinaryReader br, ITEM_WANTED ITW)
	{
		ITW.m_ulItemTemplId = br.ReadInt32();
		ITW.m_bCommonItem = br.ReadBoolean();
		ITW.m_ulItemNum = br.ReadInt32();
		ITW.m_fProb = br.ReadSingle();
		if (version >= 60)
		{
			ITW.m_lPeriod = br.ReadInt32();
		}
		if (version >= 234)
		{
			ITW.m_ulServerLimit = br.ReadUInt32();
		}
	}

	internal static void Write(int version, BinaryWriter bw, ITEM_WANTED ITW)
	{
		bw.Write(ITW.m_ulItemTemplId);
		bw.Write(ITW.m_bCommonItem);
		bw.Write(ITW.m_ulItemNum);
		bw.Write(ITW.m_fProb);
		if (version >= 60)
		{
			bw.Write(ITW.m_lPeriod);
		}
		if (version >= 234)
		{
			bw.Write(ITW.m_ulServerLimit);
		}
	}
}
