using System.IO;

namespace tasks;

public class MONSTERS_SUMMONED
{
	public int m_ulMonsterTemplId { get; set; }

	public int m_ulMonsterNum { get; set; }

	public float m_fSummonProb { get; set; }

	public int m_lPeriod { get; set; }

	internal static void Read(int version, BinaryReader br, MONSTERS_SUMMONED MS)
	{
		MS.m_ulMonsterTemplId = br.ReadInt32();
		MS.m_ulMonsterNum = br.ReadInt32();
		MS.m_fSummonProb = br.ReadSingle();
		MS.m_lPeriod = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, MONSTERS_SUMMONED MS)
	{
		bw.Write(MS.m_ulMonsterTemplId);
		bw.Write(MS.m_ulMonsterNum);
		bw.Write(MS.m_fSummonProb);
		bw.Write(MS.m_lPeriod);
	}

	public static MONSTERS_SUMMONED[] NewArray(int size)
	{
		MONSTERS_SUMMONED[] array = new MONSTERS_SUMMONED[size];
		for (int i = 0; i < size; i++)
		{
			array[i] = new MONSTERS_SUMMONED();
		}
		return array;
	}
}
