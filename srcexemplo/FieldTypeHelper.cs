using System.Runtime.InteropServices;

public class FieldTypeHelper
{
	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsAnyList(FIELDTYPE ftype)
	{
		int num = (((ftype >= (FIELDTYPE)96 && ftype <= (FIELDTYPE)105) || ftype == (FIELDTYPE)87 || ftype == (FIELDTYPE)86) ? 1 : 0);
		return (byte)num != 0;
	}
}
