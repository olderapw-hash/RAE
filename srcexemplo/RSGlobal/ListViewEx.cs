using System;
using System.Windows.Forms;

namespace RSGlobal;

public class ListViewEx : ListView
{
	public bool bBusy = false;

	protected override void WndProc(ref Message m)
	{
		if (bBusy && (m.Msg == 513 || m.Msg == 514 || m.Msg == 515 || m.Msg == 516 || m.Msg == 517 || m.Msg == 518 || m.Msg == 256 || m.Msg == 257))
		{
			m.Result = IntPtr.Zero;
		}
		else
		{
			base.WndProc(ref m);
		}
	}
}
