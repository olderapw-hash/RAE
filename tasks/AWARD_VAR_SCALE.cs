using System.IO;

namespace tasks;

public class AWARD_VAR_SCALE
{
	public int m_ulScales { get; set; }

	public TASK_EXPRESSION[] AwardVar { get; set; } = TASK_EXPRESSION.New(16);

	public AWARD_DATA[] m_Awards { get; set; } = new AWARD_DATA[0];

	internal static void Read(int version, BinaryReader br, AWARD_VAR_SCALE AWARD_VAR_SCALE)
	{
		AWARD_VAR_SCALE.m_ulScales = br.ReadInt32();
		for (int i = 0; i < AWARD_VAR_SCALE.AwardVar.Length; i++)
		{
			TASK_EXPRESSION.Read(version, br, AWARD_VAR_SCALE.AwardVar[i]);
		}
		AWARD_VAR_SCALE.m_Awards = new AWARD_DATA[AWARD_VAR_SCALE.m_ulScales];
		for (int j = 0; j < AWARD_VAR_SCALE.m_Awards.Length; j++)
		{
			AWARD_VAR_SCALE.m_Awards[j] = new AWARD_DATA();
			AWARD_DATA.Read(version, br, AWARD_VAR_SCALE.m_Awards[j]);
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_VAR_SCALE AWARD_VAR_SCALE)
	{
		bw.Write(AWARD_VAR_SCALE.m_ulScales);
		for (int i = 0; i < AWARD_VAR_SCALE.AwardVar.Length; i++)
		{
			TASK_EXPRESSION.Write(version, bw, AWARD_VAR_SCALE.AwardVar[i]);
		}
		for (int j = 0; j < AWARD_VAR_SCALE.m_Awards.Length; j++)
		{
			AWARD_DATA.Write(version, bw, AWARD_VAR_SCALE.m_Awards[j]);
		}
	}
}
