using System.IO;

namespace tasks;

public class RANKING_AWARD
{
	public int m_iRankingStart { get; set; }

	public int m_iRankingEnd { get; set; }

	public bool m_bCommonItem { get; set; } = true;

	public int m_ulAwardItemId { get; set; }

	public int m_ulAwardItemNum { get; set; } = 1;

	public int m_lPeriod { get; set; }

	internal static void Read(int version, BinaryReader br, RANKING_AWARD RA)
	{
		RA.m_iRankingStart = br.ReadInt32();
		RA.m_iRankingEnd = br.ReadInt32();
		RA.m_bCommonItem = br.ReadBoolean();
		RA.m_ulAwardItemId = br.ReadInt32();
		RA.m_ulAwardItemNum = br.ReadInt32();
		RA.m_lPeriod = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, RANKING_AWARD PW)
	{
		bw.Write(PW.m_iRankingStart);
		bw.Write(PW.m_iRankingEnd);
		bw.Write(PW.m_bCommonItem);
		bw.Write(PW.m_ulAwardItemId);
		bw.Write(PW.m_ulAwardItemNum);
		bw.Write(PW.m_lPeriod);
	}
}
