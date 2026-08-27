using System.IO;

namespace tasks;

public class AWARD_RATIO_SCALE
{
	public int m_ulScales { get; set; }

	public float[] m_Ratios { get; set; } = new float[6];

	public AWARD_DATA[] m_Awards { get; set; } = new AWARD_DATA[0];

	internal static void Read(int version, BinaryReader br, AWARD_RATIO_SCALE AWARD_RATIO_SCALE)
	{
		AWARD_RATIO_SCALE.m_ulScales = br.ReadInt32();
		int maxAwardScales = GlobalFunctions.GetMaxAwardScales(version);
		for (int i = 0; i < maxAwardScales; i++)
		{
			AWARD_RATIO_SCALE.m_Ratios[i] = br.ReadSingle();
		}
		AWARD_RATIO_SCALE.m_Awards = new AWARD_DATA[AWARD_RATIO_SCALE.m_ulScales];
		for (int j = 0; j < AWARD_RATIO_SCALE.m_ulScales; j++)
		{
			AWARD_RATIO_SCALE.m_Awards[j] = new AWARD_DATA();
			AWARD_DATA.Read(version, br, AWARD_RATIO_SCALE.m_Awards[j]);
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_RATIO_SCALE AWARD_RATIO_SCALE)
	{
		int maxAwardScales = GlobalFunctions.GetMaxAwardScales(version);
		if (AWARD_RATIO_SCALE.m_ulScales > maxAwardScales)
		{
			bw.Write(maxAwardScales);
		}
		else
		{
			bw.Write(AWARD_RATIO_SCALE.m_ulScales);
		}
		for (int i = 0; i < maxAwardScales; i++)
		{
			bw.Write(AWARD_RATIO_SCALE.m_Ratios[i]);
		}
		for (int j = 0; j < AWARD_RATIO_SCALE.m_ulScales && j < maxAwardScales; j++)
		{
			AWARD_DATA.Write(version, bw, AWARD_RATIO_SCALE.m_Awards[j]);
		}
	}
}
