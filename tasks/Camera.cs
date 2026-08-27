using System.IO;

namespace tasks;

public class Camera
{
	public int CameraRotateAxis;

	public float CameraRotateAngle;

	public float CameraTakeSeconds;

	public CameraPos pos { get; set; } = new CameraPos();

	public CameraQuat quat { get; set; } = new CameraQuat();

	internal static void Read(int version, BinaryReader br, Camera Camera)
	{
		CameraPos.Read(version, br, Camera.pos);
		CameraQuat.Read(version, br, Camera.quat);
		Camera.CameraRotateAxis = br.ReadInt32();
		Camera.CameraRotateAngle = br.ReadSingle();
		Camera.CameraTakeSeconds = br.ReadSingle();
	}

	internal static void Write(int version, BinaryWriter bw, Camera Camera)
	{
		CameraPos.Write(version, bw, Camera.pos);
		CameraQuat.Write(version, bw, Camera.quat);
		bw.Write(Camera.CameraRotateAxis);
		bw.Write(Camera.CameraRotateAngle);
		bw.Write(Camera.CameraTakeSeconds);
	}
}
