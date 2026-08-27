using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TranslatorService;

[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("wsdl", "2.0.50727.3038")]
public class GetLanguagesForTranslateCompletedEventArgs : AsyncCompletedEventArgs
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

	internal GetLanguagesForTranslateCompletedEventArgs(object[] results, Exception exception, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
