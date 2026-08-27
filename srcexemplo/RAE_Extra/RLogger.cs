#define TRACE
using System;
using System.Diagnostics;

namespace RAE_Extra;

public static class RLogger
{
	private static readonly TraceSource TraceSource = new TraceSource("RLogger");

	public static void Fatal(string message)
	{
		TraceSource.TraceEvent(TraceEventType.Critical, 0, message);
	}

	public static void Fatal(Exception e, string message)
	{
		if (e != null)
		{
			TraceSource.TraceEvent(TraceEventType.Critical, 0, $"{message} Exception: {e}");
		}
		else
		{
			TraceSource.TraceEvent(TraceEventType.Critical, 0, message);
		}
	}

	public static void CloseAndFlush()
	{
		TraceSource.Close();
	}
}
