using System;
using System.IO;

public static class Logger
{
	private static readonly object _lock = new object();

	private static readonly string _logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log");

	public static void Log(string message, string className = "", string methodName = "")
	{
		lock (_lock)
		{
			string text = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
			string text2 = "[" + text + "] " + className + "::" + methodName + " - " + message;
			File.AppendAllText(_logFile, text2 + Environment.NewLine);
		}
	}
}
