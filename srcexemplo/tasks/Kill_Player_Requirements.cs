using System.IO;

namespace tasks;

public class Kill_Player_Requirements
{
	public int m_ulOccupations { get; set; }

	public int m_iMinLevel { get; set; } = 1;

	public int m_iMaxLevel { get; set; } = 150;

	public int m_iGender { get; set; }

	public int m_iForce { get; set; }

	public bool ModelCheck { get; set; }

	public byte[] ModelType { get; set; } = new byte[3];

	internal static void Read(int version, BinaryReader br, Kill_Player_Requirements KPR)
	{
		KPR.m_ulOccupations = br.ReadInt32();
		KPR.m_iMinLevel = br.ReadInt32();
		KPR.m_iMaxLevel = br.ReadInt32();
		KPR.m_iGender = br.ReadInt32();
		KPR.m_iForce = br.ReadInt32();
		if (version >= 130)
		{
			KPR.ModelCheck = br.ReadBoolean();
			for (int i = 0; i < 3; i++)
			{
				KPR.ModelType[i] = br.ReadByte();
			}
		}
	}

	internal static void Write(int version, BinaryWriter bw, Kill_Player_Requirements KPR)
	{
		bw.Write(KPR.m_ulOccupations);
		bw.Write(KPR.m_iMinLevel);
		bw.Write(KPR.m_iMaxLevel);
		bw.Write(KPR.m_iGender);
		bw.Write(KPR.m_iForce);
		if (version >= 130)
		{
			bw.Write(KPR.ModelCheck);
			for (byte b = 0; b < 3; b++)
			{
				bw.Write(KPR.ModelType[b]);
			}
		}
	}
}
