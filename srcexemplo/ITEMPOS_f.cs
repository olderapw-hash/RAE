public class ITEMPOS_f
{
	public ITEMPOS ItemPos;

	public int f;

	public ITEMPOS_f(ITEMPOS ItemPos, int f)
	{
		this.ItemPos = ItemPos;
		this.f = f;
	}

	public ITEMPOS_f()
	{
	}

	public ITEMPOS_f Clone()
	{
		ITEMPOS_f iTEMPOS_f = new ITEMPOS_f();
		ITEMPOS itemPos = ItemPos;
		if (itemPos != null)
		{
			ITEMPOS iTEMPOS = itemPos;
			iTEMPOS_f.ItemPos = new ITEMPOS(iTEMPOS.l, iTEMPOS.e);
		}
		iTEMPOS_f.f = f;
		return iTEMPOS_f;
	}
}
