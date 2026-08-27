using System.IO;
using System.Runtime.InteropServices;
using RAE;
using RSGlobal;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 2)]
public class ExportInfo
{
	public int export_time;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string export_vss_name;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
	public string export_computer_name;

	public void Write(BinaryWriter bw)
	{
		global::RSGlobal.RSGlobal.WriteStruct(bw, this);
	}

	public static ExportInfo Read(BinaryReader br)
	{
		return RAE.RSGlobal.ReadStructExport(br);
	}
}
