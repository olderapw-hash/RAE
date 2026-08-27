using System.IO;

namespace tasks;

public class TEAM_MEM_WANTED
{
	public int m_ulLevelMin { get; set; } = 0;

	public int m_ulLevelMax { get; set; } = 150;

	public int m_ulRace { get; set; }

	public int m_ulOccupation { get; set; }

	public int m_ulGender { get; set; } = 0;

	public int m_ulMinCount { get; set; }

	public int m_ulMaxCount { get; set; } = 10;

	public int m_ulTask { get; set; }

	public int m_iForce { get; set; }

	public short TeamMemTaskSpace { get; set; }

	internal static void Read(int version, BinaryReader br, TEAM_MEM_WANTED TMW)
	{
		TMW.m_ulLevelMin = br.ReadInt32();
		TMW.m_ulLevelMax = br.ReadInt32();
		TMW.m_ulRace = br.ReadInt32();
		TMW.m_ulOccupation = br.ReadInt32();
		TMW.m_ulGender = br.ReadInt32();
		TMW.m_ulMinCount = br.ReadInt32();
		TMW.m_ulMaxCount = br.ReadInt32();
		TMW.m_ulTask = br.ReadInt32();
		if (version >= 97)
		{
			TMW.m_iForce = br.ReadInt32();
		}
		if (version >= 153)
		{
			TMW.TeamMemTaskSpace = br.ReadInt16();
		}
	}

	internal static void Write(int version, BinaryWriter bw, TEAM_MEM_WANTED TMW)
	{
		bw.Write(TMW.m_ulLevelMin);
		bw.Write(TMW.m_ulLevelMax);
		bw.Write(TMW.m_ulRace);
		bw.Write(TMW.m_ulOccupation);
		bw.Write(TMW.m_ulGender);
		bw.Write(TMW.m_ulMinCount);
		bw.Write(TMW.m_ulMaxCount);
		bw.Write(TMW.m_ulTask);
		if (version >= 97)
		{
			bw.Write(TMW.m_iForce);
		}
		if (version >= 153)
		{
			bw.Write(TMW.TeamMemTaskSpace);
		}
	}
}
