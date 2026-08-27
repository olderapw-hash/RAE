using System.IO;

namespace tasks;

public class AWARD_ITEMS_SCALE
{
	public int m_ulScales { get; set; }

	public int m_ulItemId { get; set; }

	public int[] m_Counts { get; set; } = new int[6];

	public AWARD_DATA[] m_Awards { get; set; } = new AWARD_DATA[0];

	internal static void Read(int version, BinaryReader br, AWARD_ITEMS_SCALE AWARD_ITEMS_SCALE)
	{
		AWARD_ITEMS_SCALE.m_ulScales = br.ReadInt32();
		AWARD_ITEMS_SCALE.m_ulItemId = br.ReadInt32();
		int maxAwardScales = GlobalFunctions.GetMaxAwardScales(version);
		for (int i = 0; i < maxAwardScales; i++)
		{
			AWARD_ITEMS_SCALE.m_Counts[i] = br.ReadInt32();
		}
		AWARD_ITEMS_SCALE.m_Awards = new AWARD_DATA[AWARD_ITEMS_SCALE.m_ulScales];
		for (int j = 0; j < AWARD_ITEMS_SCALE.m_ulScales; j++)
		{
			AWARD_ITEMS_SCALE.m_Awards[j] = new AWARD_DATA();
			AWARD_DATA.Read(version, br, AWARD_ITEMS_SCALE.m_Awards[j]);
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_ITEMS_SCALE AWARD_ITEMS_SCALE)
	{
		int maxAwardScales = GlobalFunctions.GetMaxAwardScales(version);
		if (AWARD_ITEMS_SCALE.m_ulScales > maxAwardScales)
		{
			bw.Write(maxAwardScales);
		}
		else
		{
			bw.Write(AWARD_ITEMS_SCALE.m_ulScales);
		}
		bw.Write(AWARD_ITEMS_SCALE.m_ulItemId);
		for (int i = 0; i < maxAwardScales; i++)
		{
			bw.Write(AWARD_ITEMS_SCALE.m_Counts[i]);
		}
		for (int j = 0; j < AWARD_ITEMS_SCALE.m_ulScales && j < maxAwardScales; j++)
		{
			AWARD_DATA.Write(version, bw, AWARD_ITEMS_SCALE.m_Awards[j]);
		}
	}
}
