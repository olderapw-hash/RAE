using System.IO;

namespace tasks;

public class MONSTER_WANTED
{
	public int m_ulMonsterTemplId { get; set; }

	public int m_ulMonsterNum { get; set; }

	public int m_ulDropItemId { get; set; }

	public int m_ulDropItemCount { get; set; }

	public bool m_bDropCmnItem { get; set; }

	public float m_fDropProb { get; set; }

	public byte m_bKillerLev { get; set; }

	public int m_iDPH { get; set; }

	public int m_iDPS { get; set; }

	public int m_iWorldLevel { get; set; }

	internal static void Read(int version, BinaryReader br, MONSTER_WANTED MW)
	{
		MW.m_ulMonsterTemplId = br.ReadInt32();
		MW.m_ulMonsterNum = br.ReadInt32();
		MW.m_ulDropItemId = br.ReadInt32();
		MW.m_ulDropItemCount = br.ReadInt32();
		MW.m_bDropCmnItem = br.ReadBoolean();
		MW.m_fDropProb = br.ReadSingle();
		MW.m_bKillerLev = br.ReadByte();
		if (version >= 92)
		{
			MW.m_iDPH = br.ReadInt32();
			MW.m_iDPS = br.ReadInt32();
		}
		if (version >= 226)
		{
			MW.m_iWorldLevel = br.ReadInt32();
		}
	}

	internal static void Write(int version, BinaryWriter bw, MONSTER_WANTED MW)
	{
		bw.Write(MW.m_ulMonsterTemplId);
		bw.Write(MW.m_ulMonsterNum);
		bw.Write(MW.m_ulDropItemId);
		bw.Write(MW.m_ulDropItemCount);
		bw.Write(MW.m_bDropCmnItem);
		bw.Write(MW.m_fDropProb);
		bw.Write(MW.m_bKillerLev);
		if (version >= 92)
		{
			bw.Write(MW.m_iDPH);
			bw.Write(MW.m_iDPS);
		}
		if (version >= 226)
		{
			bw.Write(MW.m_iWorldLevel);
		}
	}
}
