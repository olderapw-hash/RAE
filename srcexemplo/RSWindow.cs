using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RSGlobal;
using WinApi;

public class RSWindow
{
	private static string tmpWindowName;

	private static IntPtr tmpHwnd;

	public string WindowName;

	public string WindowClass;

	public IntPtr hWnd = IntPtr.Zero;

	public IntPtr ownerHwnd = IntPtr.Zero;

	public int iWait = 0;

	public bool IsRAE = false;

	public bool bProcessStarted = false;

	public string RAEArguments;

	public bool RunNewCopy = false;

	public RSWindow(IntPtr hWnd)
	{
		this.hWnd = hWnd;
	}

	public RSWindow(string WindowName, [MarshalAs(UnmanagedType.U1)] bool IsRAE)
	{
		this.WindowName = WindowName;
		this.IsRAE = IsRAE;
	}

	public RSWindow(string WindowClass, string WindowName)
	{
		this.WindowName = WindowName;
		this.WindowClass = WindowClass;
	}

	public RSWindow(string WindowName)
	{
		this.WindowName = WindowName;
	}

	public int SendMessage(int msg, int wParam, int lParam)
	{
		GetHwnd();
		if (IsRAE && RAEArguments != null && bProcessStarted)
		{
			return 1;
		}
		int result = global::RSGlobal.RSGlobal.SendMessage(hWnd, msg, wParam, lParam);
		GC.KeepAlive(this);
		return result;
	}

	public int SendMessage(int msg, IntPtr wParam, IntPtr lParam)
	{
		GetHwnd();
		if (IsRAE && RAEArguments != null && bProcessStarted)
		{
			return 1;
		}
		int result = global::RSGlobal.RSGlobal.SendMessage(hWnd, msg, wParam, lParam);
		GC.KeepAlive(this);
		return result;
	}

	public int PostMessage(int msg, int wParam, int lParam)
	{
		int result = global::RSGlobal.RSGlobal.PostMessage(GetHwnd(), msg, wParam, lParam);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsWindowAvailable(RSWindow window)
	{
		int num;
		if (window != null)
		{
			bool flag = window.GetHwnd() != IntPtr.Zero;
			GC.KeepAlive(window);
			if (flag)
			{
				num = 1;
				goto IL_0031;
			}
		}
		num = 0;
		goto IL_0031;
		IL_0031:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool WaitForHandleCreation()
	{
		uint tickCount = global::RSGlobal.RSGlobal.GetTickCount();
		IntPtr hwnd = GetHwnd();
		bool flag = hwnd != IntPtr.Zero;
		GC.KeepAlive(this);
		if (!flag)
		{
			do
			{
				Application.DoEvents();
				if (global::RSGlobal.RSGlobal.GetTickCount() - tickCount <= 5000)
				{
					hwnd = GetHwnd();
					flag = hwnd != IntPtr.Zero;
					GC.KeepAlive(this);
					continue;
				}
				GC.KeepAlive(this);
				return false;
			}
			while (!flag);
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool WaitForWindowCreation()
	{
		uint tickCount = global::RSGlobal.RSGlobal.GetTickCount();
		if (!global::RSGlobal.RSGlobal.IsWindowEnabled(hWnd))
		{
			do
			{
				Application.DoEvents();
				if (global::RSGlobal.RSGlobal.GetTickCount() - tickCount > 5000)
				{
					GC.KeepAlive(this);
					return false;
				}
			}
			while (!global::RSGlobal.RSGlobal.IsWindowEnabled(hWnd));
		}
		return true;
	}

	public IntPtr GetHwnd()
	{
		bProcessStarted = false;
		if (hWnd == IntPtr.Zero || !global::RSGlobal.RSGlobal.IsWindowEnabled(hWnd))
		{
			if (!string.IsNullOrWhiteSpace(WindowClass))
			{
				if (!string.IsNullOrEmpty(WindowName))
				{
					IntPtr intPtr = (IntPtr)global::RSGlobal.RSGlobal.FindWindow(WindowClass, WindowName);
					hWnd = intPtr;
				}
				else
				{
					IntPtr intPtr2 = (IntPtr)global::RSGlobal.RSGlobal.FindWindow(WindowClass, null);
					hWnd = intPtr2;
				}
			}
			else if (!string.IsNullOrEmpty(WindowName))
			{
				tmpWindowName = WindowName;
				tmpHwnd = IntPtr.Zero;
				global::RSGlobal.RSGlobal.EnumWindows(enumFunc, IntPtr.Zero);
				hWnd = tmpHwnd;
			}
		}
		if ((RunNewCopy || hWnd == IntPtr.Zero) && IsRAE)
		{
			string text = Application.StartupPath + "\\Angelica Editor.exe";
			if (File.Exists(Application.StartupPath + "\\Universal data Editor.pdb"))
			{
				text = Application.StartupPath + "\\Universal data Editor.exe";
			}
			if (!File.Exists(text))
			{
				GC.KeepAlive(this);
				return IntPtr.Zero;
			}
			string rAEArguments = RAEArguments;
			if (rAEArguments != null && !rAEArguments.Contains("minimized"))
			{
				Process.Start(text, "-api " + RAEArguments);
			}
			else
			{
				Process.Start(text, "-api " + RAEArguments);
			}
			RunNewCopy = false;
		}
		return hWnd;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Show()
	{
		IntPtr hwnd = GetHwnd();
		hWnd = hwnd;
		if (hWnd != IntPtr.Zero)
		{
			IntPtr intPtr = hWnd;
			global::RSGlobal.RSGlobal.ShowWindow(intPtr, FormWindowState.Minimized);
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool enumFunc(IntPtr hWnd, int lParam)
	{
		int num = global::RSGlobal.RSGlobal.GetWindowTextLength(hWnd) + 1;
		if (num > tmpWindowName.Length && global::RSGlobal.RSGlobal.IsWindowVisible(hWnd))
		{
			StringBuilder stringBuilder = new StringBuilder(num);
			global::RSGlobal.RSGlobal.GetWindowText(hWnd, stringBuilder, num);
			if (stringBuilder.ToString().Contains(tmpWindowName))
			{
				tmpHwnd = hWnd;
				return false;
			}
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsWindowVisible()
	{
		bool result = hWnd != IntPtr.Zero && global::RSGlobal.RSGlobal.IsWindowVisible(hWnd);
		GC.KeepAlive(this);
		return result;
	}

	public void Hide()
	{
		if (IsWindowVisible())
		{
			global::RSGlobal.RSGlobal.ShowWindow(hWnd, 0);
		}
		GC.KeepAlive(this);
	}

	public void ShowWithoutActivation()
	{
		global::RSGlobal.RSGlobal.ShowWindow(hWnd, 4);
		GC.KeepAlive(this);
	}

	public Point GetWindowPos()
	{
		Point result = default(Point);
		RECT rECT = default(RECT);
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf<RECT>());
		try
		{
			global::RSGlobal.RSGlobal.GetWindowRect(hWnd, intPtr);
			rECT = Marshal.PtrToStructure<RECT>(intPtr);
			result.X = rECT.left;
			result.Y = rECT.top;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsWindowOnScreen()
	{
		if (!IsWindowVisible())
		{
			return false;
		}
		Point windowPos = GetWindowPos();
		Rectangle virtualScreen = SystemInformation.VirtualScreen;
		Rectangle virtualScreen2 = SystemInformation.VirtualScreen;
		int y = virtualScreen.Height - 100;
		int x = virtualScreen2.Width - 100;
		bool result = global::RSGlobal.RSGlobal.IsPointOnPlane(0, x, 0, y, windowPos.X, windowPos.Y);
		GC.KeepAlive(this);
		return result;
	}

	public void SetPosition(int x, int y, [MarshalAs(UnmanagedType.U1)] bool bCheckBorders, int current_width, int current_height)
	{
		if (bCheckBorders)
		{
			if (current_width == -1)
			{
				RECT rECT = default(RECT);
				IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf<RECT>());
				try
				{
					global::RSGlobal.RSGlobal.GetWindowRect(hWnd, intPtr);
					rECT = Marshal.PtrToStructure<RECT>(intPtr);
					current_width = rECT.right - rECT.left;
					current_height = rECT.bottom - rECT.top;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
			if (x + current_width > SystemInformation.VirtualScreen.Width)
			{
				x = SystemInformation.VirtualScreen.Width - current_width;
			}
			if (y == -1)
			{
				y = SystemInformation.VirtualScreen.Height / 2 - current_height / 2;
			}
		}
		global::RSGlobal.RSGlobal.SetWindowPos(hWnd, ownerHwnd, x, y, 0, 0, 17u);
		GC.KeepAlive(this);
	}
}
