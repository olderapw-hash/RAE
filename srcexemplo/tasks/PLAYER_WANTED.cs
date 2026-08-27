using System.IO;

namespace tasks;

public class PLAYER_WANTED
{
	public int m_ulPlayerNum { get; set; } = 1;

	public int m_ulDropItemId { get; set; }

	public int m_ulDropItemCount { get; set; }

	public bool m_bDropCmnItem { get; set; }

	public float m_fDropProb { get; set; }

	public Kill_Player_Requirements m_Requirements { get; set; } = new Kill_Player_Requirements();

	internal static void Read(int version, BinaryReader br, PLAYER_WANTED PW)
	{
		PW.m_ulPlayerNum = br.ReadInt32();
		PW.m_ulDropItemId = br.ReadInt32();
		PW.m_ulDropItemCount = br.ReadInt32();
		PW.m_bDropCmnItem = br.ReadBoolean();
		PW.m_fDropProb = br.ReadSingle();
		Kill_Player_Requirements.Read(version, br, PW.m_Requirements);
	}

	internal static void Write(int version, BinaryWriter bw, PLAYER_WANTED PW)
	{
		bw.Write(PW.m_ulPlayerNum);
		bw.Write(PW.m_ulDropItemId);
		bw.Write(PW.m_ulDropItemCount);
		bw.Write(PW.m_bDropCmnItem);
		bw.Write(PW.m_fDropProb);
		Kill_Player_Requirements.Write(version, bw, PW.m_Requirements);
	}
}
