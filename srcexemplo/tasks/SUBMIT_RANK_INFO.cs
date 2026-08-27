using System.IO;

namespace tasks;

public class SUBMIT_RANK_INFO
{
	public int m_iSubmitType { get; set; }

	public int m_iRankID { get; set; }

	public int m_iTempRankID { get; set; }

	internal static void Read(int version, BinaryReader br, SUBMIT_RANK_INFO SUBMIT_RANK_INFO)
	{
		SUBMIT_RANK_INFO.m_iSubmitType = br.ReadInt32();
		SUBMIT_RANK_INFO.m_iRankID = br.ReadInt32();
		SUBMIT_RANK_INFO.m_iTempRankID = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, SUBMIT_RANK_INFO SUBMIT_RANK_INFO)
	{
		bw.Write(SUBMIT_RANK_INFO.m_iSubmitType);
		bw.Write(SUBMIT_RANK_INFO.m_iRankID);
		bw.Write(SUBMIT_RANK_INFO.m_iTempRankID);
	}
}
