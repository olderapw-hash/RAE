using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TranslatorService;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.3038")]
public class DetectArrayCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public string[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string[])results[0];
		}
	}

	internal DetectArrayCompletedEventArgs(object[] results, Exception exception, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
