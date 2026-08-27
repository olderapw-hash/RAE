using System.IO;

namespace tasks;

public class AWARD_MONSTERS_SUMMONED
{
	public int m_ulMonsterNum { get; set; }

	public bool m_bRandChoose { get; set; }

	public int m_ulSummonRadius { get; set; }

	public bool m_bDeathDisappear { get; set; }

	public MONSTERS_SUMMONED[] m_Monsters { get; set; } = new MONSTERS_SUMMONED[0];

	internal static void Read(int version, BinaryReader br, AWARD_MONSTERS_SUMMONED AMS)
	{
		AMS.m_bRandChoose = br.ReadBoolean();
		AMS.m_ulSummonRadius = br.ReadInt32();
		AMS.m_bDeathDisappear = br.ReadBoolean();
		AMS.m_Monsters = new MONSTERS_SUMMONED[AMS.m_ulMonsterNum];
		for (int i = 0; i < AMS.m_ulMonsterNum; i++)
		{
			AMS.m_Monsters[i] = new MONSTERS_SUMMONED();
			MONSTERS_SUMMONED.Read(version, br, AMS.m_Monsters[i]);
		}
	}

	internal static void Read2(int version, BinaryReader br, AWARD_MONSTERS_SUMMONED AMS)
	{
		AMS.m_Monsters = new MONSTERS_SUMMONED[32];
		if (version >= 180)
		{
			AMS.m_ulMonsterNum = br.ReadInt32();
			AMS.m_bRandChoose = br.ReadBoolean();
			AMS.m_ulSummonRadius = br.ReadInt32();
			AMS.m_bDeathDisappear = br.ReadBoolean();
		}
		for (int i = 0; i < 32; i++)
		{
			AMS.m_Monsters[i] = new MONSTERS_SUMMONED();
			if (version >= 180)
			{
				MONSTERS_SUMMONED.Read(version, br, AMS.m_Monsters[i]);
			}
		}
	}

	internal static void Read3(int version, BinaryReader br, AWARD_MONSTERS_SUMMONED AMS)
	{
		if (AMS.m_ulMonsterNum > 0)
		{
			AMS.m_ulMonsterNum = br.ReadInt32();
			AMS.m_bRandChoose = br.ReadBoolean();
			AMS.m_ulSummonRadius = br.ReadInt32();
			AMS.m_bDeathDisappear = br.ReadBoolean();
		}
		AMS.m_Monsters = new MONSTERS_SUMMONED[32];
		for (int i = 0; i < 32; i++)
		{
			AMS.m_Monsters[i] = new MONSTERS_SUMMONED();
			if (i < AMS.m_ulMonsterNum)
			{
				MONSTERS_SUMMONED.Read(version, br, AMS.m_Monsters[i]);
			}
		}
	}

	internal static void Write(int version, BinaryWriter bw, AWARD_MONSTERS_SUMMONED AMS)
	{
		bw.Write(AMS.m_bRandChoose);
		bw.Write(AMS.m_ulSummonRadius);
		bw.Write(AMS.m_bDeathDisappear);
		for (int i = 0; i < AMS.m_Monsters.Length; i++)
		{
			MONSTERS_SUMMONED.Write(version, bw, AMS.m_Monsters[i]);
		}
	}

	internal static void Write2(int version, BinaryWriter bw, AWARD_MONSTERS_SUMMONED AMS)
	{
		// O layout fixo só passou a conter este bloco na versão 180.
		// Read2 já respeita esse limite; a escrita antiga emitia 522 bytes
		// indevidos nas versões anteriores (incluindo a v125 do PW 1.5.3).
		if (version < 180)
		{
			return;
		}

		bw.Write(AMS.m_ulMonsterNum);
		bw.Write(AMS.m_bRandChoose);
		bw.Write(AMS.m_ulSummonRadius);
		bw.Write(AMS.m_bDeathDisappear);
		for (int i = 0; i < AMS.m_Monsters.Length; i++)
		{
			MONSTERS_SUMMONED.Write(version, bw, AMS.m_Monsters[i]);
		}
	}

	internal static void Write3(int version, BinaryWriter bw, AWARD_MONSTERS_SUMMONED AMS)
	{
		bw.Write(AMS.m_ulMonsterNum);
		bw.Write(AMS.m_bRandChoose);
		bw.Write(AMS.m_ulSummonRadius);
		bw.Write(AMS.m_bDeathDisappear);
		for (int i = 0; i < AMS.m_ulMonsterNum; i++)
		{
			MONSTERS_SUMMONED.Write(version, bw, AMS.m_Monsters[i]);
		}
	}
}
