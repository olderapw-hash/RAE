using System;

namespace WinApi;

public delegate int WindowProc(IntPtr hWnd, int Msg, int wparam, int lparam);
