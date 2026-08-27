using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TranslatorService;

[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[DebuggerStepThrough]
public class TranslateArrayCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public TranslateArrayResponse[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (TranslateArrayResponse[])results[0];
		}
	}

	internal TranslateArrayCompletedEventArgs(object[] results, Exception exception, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
