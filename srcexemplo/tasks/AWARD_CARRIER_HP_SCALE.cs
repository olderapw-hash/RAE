using System.IO;

namespace tasks;

public class AWARD_CARRIER_HP_SCALE
{
	public int m_ulScales { get; set; }

	public int[] AwardCarrierHp { get; set; } = new int[5];

	public AWARD_DATA[] m_Awards { get; set; } = new AWARD_DATA[0];

	internal static void Read(int version, BinaryReader br, AWARD_CARRIER_HP_SCALE ACHS)
	{
		ACHS.m_ulScales = br.ReadInt32();
		for (int i = 0; i < ACHS.AwardCarrierHp.Length; i++)
		{
			ACHS.AwardCarrierHp[i] = br.ReadInt32();
		}
		ACHS.m_Awards = new AWARD_DATA[ACHS.m_ulScales];
		for (int j = 0; j < ACHS.m_Awards.Length; j++)
		{
			ACHS.m_Awards[j] = new AWARD_DATA();
			AWARD_DATA.Read(version, br, ACHS.m_Awards[j]);
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_CARRIER_HP_SCALE ACHS)
	{
		bw.Write(ACHS.m_ulScales);
		for (int i = 0; i < ACHS.AwardCarrierHp.Length; i++)
		{
			bw.Write(ACHS.AwardCarrierHp[i]);
		}
		for (int j = 0; j < ACHS.m_Awards.Length; j++)
		{
			AWARD_DATA.Write(version, bw, ACHS.m_Awards[j]);
		}
	}
}
