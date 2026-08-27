using System;
using System.Windows.Forms;

namespace RSGlobal;

public class PanelEx : Panel
{
	public short scroll_step;

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 522)
		{
			short num = scroll_step;
			if ((short)((long)m.WParam >>> 16) < 0)
			{
				num = (short)(-num);
			}
			long num2 = m.WParam.ToInt64();
			long value = (ushort)num2 | ((ushort)num << 16);
			m.WParam = new IntPtr(value);
		}
		base.WndProc(ref m);
	}
}
