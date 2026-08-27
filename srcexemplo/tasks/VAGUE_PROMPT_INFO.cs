using System.IO;

namespace tasks;

public class VAGUE_PROMPT_INFO
{
	public float m_fVaguePromptRadius { get; set; }

	public float m_fVaguePromptX { get; set; }

	public float m_fVaguePromptY { get; set; }

	internal static void Read(int version, BinaryReader br, VAGUE_PROMPT_INFO vpi)
	{
		vpi.m_fVaguePromptRadius = br.ReadSingle();
		vpi.m_fVaguePromptX = br.ReadSingle();
		vpi.m_fVaguePromptY = br.ReadSingle();
	}

	internal static void Write(int version, BinaryWriter bw, VAGUE_PROMPT_INFO vpi)
	{
		bw.Write(vpi.m_fVaguePromptRadius);
		bw.Write(vpi.m_fVaguePromptX);
		bw.Write(vpi.m_fVaguePromptY);
	}
}
