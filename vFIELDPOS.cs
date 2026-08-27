using System;

[Serializable]
public struct vFIELDPOS
{
	public int l;

	public int e;

	public int f;

	public vFIELDPOS(ITEMPOS ItemPos, int FieldIndex)
	{
		l = ItemPos.l;
		e = ItemPos.e;
		f = FieldIndex;
	}

	public vFIELDPOS(int ListIndex, int FieldIndex)
	{
		e = 0;
		l = ListIndex;
		f = FieldIndex;
	}

	public vFIELDPOS(int ListIndex, int ItemIndex, int FieldIndex)
	{
		l = ListIndex;
		e = ItemIndex;
		f = FieldIndex;
	}

	public FIELDPOS ToRef()
	{
		return new FIELDPOS(l, e, f);
	}
}
