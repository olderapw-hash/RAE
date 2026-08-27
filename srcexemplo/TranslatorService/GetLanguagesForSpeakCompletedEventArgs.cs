using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TranslatorService;

[GeneratedCode("wsdl", "2.0.50727.3038")]
[DesignerCategory("code")]
[DebuggerStepThrough]
public class GetLanguagesForSpeakCompletedEventArgs : AsyncCompletedEventArgs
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

	internal GetLanguagesForSpeakCompletedEventArgs(object[] results, Exception exception, [MarshalAs(UnmanagedType.U1)] bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
