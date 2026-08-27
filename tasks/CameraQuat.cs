using System.IO;

namespace tasks;

public class CameraQuat
{
	public float x { get; set; } = 1f;

	public float y { get; set; } = 1f;

	public float z { get; set; } = 1f;

	public float a { get; set; } = 1f;

	internal static void Read(int version, BinaryReader br, CameraQuat CQ)
	{
		CQ.x = br.ReadSingle();
		CQ.y = br.ReadSingle();
		CQ.z = br.ReadSingle();
		CQ.a = br.ReadSingle();
	}

	internal static void Write(int version, BinaryWriter bw, CameraQuat CQ)
	{
		bw.Write(CQ.x);
		bw.Write(CQ.y);
		bw.Write(CQ.z);
		bw.Write(CQ.a);
	}
}
