using System.Runtime.InteropServices;

public class ITEMPOS
{
	public int l;

	public int e;

	public ITEMPOS(int ListIndex, int ItemIndex)
	{
		l = ListIndex;
		e = ItemIndex;
	}

	public ITEMPOS()
	{
		l = -1;
		e = -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsValid()
	{
		int num = ((l > -1 && e > -1) ? 1 : 0);
		return (byte)num != 0;
	}

	public ITEMPOS Clone()
	{
		return new ITEMPOS(l, e);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool Equals(object obj)
	{
		if (obj is ITEMPOS iTEMPOS && l == iTEMPOS.l && e == iTEMPOS.e)
		{
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(ITEMPOS left, ITEMPOS right)
	{
		if ((object)left == null && (object)right == null)
		{
			return true;
		}
		if ((object)left == null || (object)right == null)
		{
			return false;
		}
		return left.l == right.l && left.e == right.e;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(ITEMPOS left, ITEMPOS right)
	{
		return !(left == right);
	}

	public override int GetHashCode()
	{
		return l * 1000000 + e;
	}
}

[StructLayout(LayoutKind.Sequential)]
public struct tagPOINT
{
	public int x;
	public int y;
}
