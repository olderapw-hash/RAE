using System.IO;

namespace tasks;

public class AWARD_ITEMS_CAND
{
	public bool m_bRandChoose { get; set; }

	public int m_ulAwardItems { get; set; }

	public ITEM_WANTED[] m_AwardItems { get; set; } = new ITEM_WANTED[0];

	internal static void Read(int version, BinaryReader br, AWARD_ITEMS_CAND AC)
	{
		AC.m_bRandChoose = br.ReadBoolean();
		AC.m_ulAwardItems = br.ReadInt32();
		AC.m_AwardItems = new ITEM_WANTED[AC.m_ulAwardItems];
		for (int i = 0; i < AC.m_ulAwardItems; i++)
		{
			AC.m_AwardItems[i] = new ITEM_WANTED();
			ITEM_WANTED.Read(version, br, AC.m_AwardItems[i]);
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_ITEMS_CAND AC)
	{
		bw.Write(AC.m_bRandChoose);
		bw.Write(AC.m_ulAwardItems);
		for (int i = 0; i < AC.m_ulAwardItems; i++)
		{
			ITEM_WANTED.Write(version, bw, AC.m_AwardItems[i]);
		}
	}
}
