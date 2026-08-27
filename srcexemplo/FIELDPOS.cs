using System;
using System.Runtime.InteropServices;

public class FIELDPOS
{
	public int l;

	public int e;

	public int f;

	public FIELDPOS(ITEMPOS ItemPos, int FieldIndex)
	{
		l = ItemPos.l;
		e = ItemPos.e;
		f = FieldIndex;
	}

	public FIELDPOS(int ListIndex, int ItemIndex, int FieldIndex)
	{
		l = ListIndex;
		e = ItemIndex;
		f = FieldIndex;
	}

	public FIELDPOS()
	{
	}

	public FIELDPOS Clone()
	{
		return new FIELDPOS(l, e, f);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool Equals(object obj)
	{
		if (!(obj is FIELDPOS fIELDPOS))
		{
			return false;
		}
		return l == fIELDPOS.l && e == fIELDPOS.e && f == fIELDPOS.f;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(l, e, f);
	}
}
