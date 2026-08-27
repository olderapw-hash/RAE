using System;
using System.Runtime.InteropServices;

[Serializable]
public struct vITEMPOS
{
	private int _l;

	private int _e;

	public int e
	{
		get
		{
			return _e;
		}
		set
		{
			_e = value;
		}
	}

	public int l
	{
		get
		{
			return _l;
		}
		set
		{
			_l = value;
		}
	}

	public vITEMPOS(ITEMPOS ItemPos)
	{
		_l = ItemPos.l;
		_e = ItemPos.e;
	}

	public vITEMPOS(int ListIndex, int ItemIndex)
	{
		_l = ListIndex;
		_e = ItemIndex;
	}

	public ITEMPOS ToRef()
	{
		int itemIndex = _e;
		return new ITEMPOS(_l, itemIndex);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsValid()
	{
		int num = ((_l > -1 && _e > -1) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool Equals(object obj)
	{
		vITEMPOS vITEMPOS2 = (vITEMPOS)obj;
		int num = ((_l == vITEMPOS2._l && _e == vITEMPOS2._e) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(vITEMPOS left, vITEMPOS right)
	{
		return left._l == right._l && left._e == right._e;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(vITEMPOS left, vITEMPOS right)
	{
		return !(left == right);
	}

	public override int GetHashCode()
	{
		return _l * 1000000 + _e;
	}
}
