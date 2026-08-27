using System.IO;

namespace tasks;

public class TSMNPCServices
{
	public uint service1 { get; set; }

	public uint service2 { get; set; }

	public uint service3 { get; set; }

	public uint service4 { get; set; }

	internal static void Read(int version, BinaryReader br, TSMNPCServices tns)
	{
		tns.service1 = br.ReadUInt32();
		tns.service2 = br.ReadUInt32();
		tns.service3 = br.ReadUInt32();
		tns.service4 = br.ReadUInt32();
	}

	internal static void Write(int version, BinaryWriter bw, TSMNPCServices tns)
	{
		bw.Write(tns.service1);
		bw.Write(tns.service2);
		bw.Write(tns.service3);
		bw.Write(tns.service4);
	}
}
