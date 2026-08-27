using System;

public static class Settings
{
	public static string ServerSMTP { get; set; }

	public static int PortSMTP { get; set; }

	public static string PasswdSMTP { get; set; }

	public static string UserSMTP { get; set; }

	public static string ProgrammerEmail { get; set; }

	public static string FromEmail { get; set; }

	public static string ExceptionSubject { get; set; }

	public static string UdE_Language { get; set; }

	public static string UserName { get; set; }

	public static string ProductName { get; set; }

	public static string ExtraInfo { get; set; }

	public static string GamePrefix { get; set; }

	public static bool AutoSendIfPossible { get; set; }

	public static bool IsReportSent { get; set; }

	public static int LangIndex { get; set; }

	public static IntPtr ParentHwnd { get; set; }
}
