using System.IO;

namespace tasks;

public class FACTION_TARGET_DATA
{
	public int FactionTargetId { get; set; }

	public int FactionNum { get; set; } = 1;

	internal static void Read(int version, BinaryReader br, FACTION_TARGET_DATA FACTION_TARGET_DATA)
	{
		FACTION_TARGET_DATA.FactionTargetId = br.ReadInt32();
		FACTION_TARGET_DATA.FactionNum = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, FACTION_TARGET_DATA FACTION_TARGET_DATA)
	{
		bw.Write(FACTION_TARGET_DATA.FactionTargetId);
		bw.Write(FACTION_TARGET_DATA.FactionNum);
	}
}
