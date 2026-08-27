using System.IO;

namespace tasks;

public class CameraPos
{
	public float x { get; set; } = 1f;

	public float y { get; set; } = 1f;

	public float z { get; set; } = 1f;

	internal static void Read(int version, BinaryReader br, CameraPos CameraPos)
	{
		CameraPos.x = br.ReadSingle();
		CameraPos.y = br.ReadSingle();
		CameraPos.z = br.ReadSingle();
	}

	internal static void Write(int version, BinaryWriter bw, CameraPos CameraPos)
	{
		bw.Write(CameraPos.x);
		bw.Write(CameraPos.y);
		bw.Write(CameraPos.z);
	}
}
