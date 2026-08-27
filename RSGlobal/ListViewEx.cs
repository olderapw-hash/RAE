using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace RSGlobal;

public class ListViewEx : ListView
{
	public bool bBusy = false;

	[DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
	private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		UpdateTheme();
	}

	protected override void OnBackColorChanged(EventArgs e)
	{
		base.OnBackColorChanged(e);
		UpdateTheme();
	}

	private void UpdateTheme()
	{
		if (!IsHandleCreated)
		{
			return;
		}
		string pszSubAppName = (IsDark(BackColor) ? "DarkMode_Explorer" : "Explorer");
		_ = SetWindowTheme(Handle, pszSubAppName, null);
	}

	private static bool IsDark(Color color)
	{
		if (color == Color.Empty)
		{
			return false;
		}
		return color.R + color.G + color.B < 3 * 128;
	}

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
