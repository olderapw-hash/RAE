using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace TranslatorService;

[DesignerCategory("code")]
[WebServiceBinding(Name = "BasicHttpBinding_LanguageService", Namespace = "http://tempuri.org/")]
[DebuggerStepThrough]
[GeneratedCode("wsdl", "2.0.50727.3038")]
public class SoapService : SoapHttpClientProtocol
{
	private SendOrPostCallback AddTranslationOperationCompleted;

	private SendOrPostCallback BreakSentencesOperationCompleted;

	private SendOrPostCallback DetectOperationCompleted;

	private SendOrPostCallback DetectArrayOperationCompleted;

	private SendOrPostCallback GetAppIdTokenOperationCompleted;

	private SendOrPostCallback GetLanguageNamesOperationCompleted;

	private SendOrPostCallback GetLanguagesForSpeakOperationCompleted;

	private SendOrPostCallback GetLanguagesForTranslateOperationCompleted;

	private SendOrPostCallback GetTranslationsOperationCompleted;

	private SendOrPostCallback TranslateOperationCompleted;

	private SendOrPostCallback AddTranslationArrayOperationCompleted;

	private SendOrPostCallback GetTranslationsArrayOperationCompleted;

	private SendOrPostCallback SpeakOperationCompleted;

	private SendOrPostCallback TranslateArrayOperationCompleted;

	private AddTranslationCompletedEventHandler _003Cbacking_store_003EAddTranslationCompleted;

	private BreakSentencesCompletedEventHandler _003Cbacking_store_003EBreakSentencesCompleted;

	private DetectCompletedEventHandler _003Cbacking_store_003EDetectCompleted;

	private DetectArrayCompletedEventHandler _003Cbacking_store_003EDetectArrayCompleted;

	private GetAppIdTokenCompletedEventHandler _003Cbacking_store_003EGetAppIdTokenCompleted;

	private GetLanguageNamesCompletedEventHandler _003Cbacking_store_003EGetLanguageNamesCompleted;

	private GetLanguagesForSpeakCompletedEventHandler _003Cbacking_store_003EGetLanguagesForSpeakCompleted;

	private GetLanguagesForTranslateCompletedEventHandler _003Cbacking_store_003EGetLanguagesForTranslateCompleted;

	private GetTranslationsCompletedEventHandler _003Cbacking_store_003EGetTranslationsCompleted;

	private TranslateCompletedEventHandler _003Cbacking_store_003ETranslateCompleted;

	private AddTranslationArrayCompletedEventHandler _003Cbacking_store_003EAddTranslationArrayCompleted;

	private GetTranslationsArrayCompletedEventHandler _003Cbacking_store_003EGetTranslationsArrayCompleted;

	private SpeakCompletedEventHandler _003Cbacking_store_003ESpeakCompleted;

	private TranslateArrayCompletedEventHandler _003Cbacking_store_003ETranslateArrayCompleted;

	[SpecialName]
	public event TranslateArrayCompletedEventHandler TranslateArrayCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003ETranslateArrayCompleted = (TranslateArrayCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003ETranslateArrayCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003ETranslateArrayCompleted = (TranslateArrayCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003ETranslateArrayCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event SpeakCompletedEventHandler SpeakCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003ESpeakCompleted = (SpeakCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003ESpeakCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003ESpeakCompleted = (SpeakCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003ESpeakCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event GetTranslationsArrayCompletedEventHandler GetTranslationsArrayCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EGetTranslationsArrayCompleted = (GetTranslationsArrayCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EGetTranslationsArrayCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EGetTranslationsArrayCompleted = (GetTranslationsArrayCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EGetTranslationsArrayCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event AddTranslationArrayCompletedEventHandler AddTranslationArrayCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EAddTranslationArrayCompleted = (AddTranslationArrayCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EAddTranslationArrayCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EAddTranslationArrayCompleted = (AddTranslationArrayCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EAddTranslationArrayCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event TranslateCompletedEventHandler TranslateCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003ETranslateCompleted = (TranslateCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003ETranslateCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003ETranslateCompleted = (TranslateCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003ETranslateCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event GetTranslationsCompletedEventHandler GetTranslationsCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EGetTranslationsCompleted = (GetTranslationsCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EGetTranslationsCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EGetTranslationsCompleted = (GetTranslationsCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EGetTranslationsCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event GetLanguagesForTranslateCompletedEventHandler GetLanguagesForTranslateCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EGetLanguagesForTranslateCompleted = (GetLanguagesForTranslateCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EGetLanguagesForTranslateCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EGetLanguagesForTranslateCompleted = (GetLanguagesForTranslateCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EGetLanguagesForTranslateCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event GetLanguagesForSpeakCompletedEventHandler GetLanguagesForSpeakCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EGetLanguagesForSpeakCompleted = (GetLanguagesForSpeakCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EGetLanguagesForSpeakCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EGetLanguagesForSpeakCompleted = (GetLanguagesForSpeakCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EGetLanguagesForSpeakCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event GetLanguageNamesCompletedEventHandler GetLanguageNamesCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EGetLanguageNamesCompleted = (GetLanguageNamesCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EGetLanguageNamesCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EGetLanguageNamesCompleted = (GetLanguageNamesCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EGetLanguageNamesCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event GetAppIdTokenCompletedEventHandler GetAppIdTokenCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EGetAppIdTokenCompleted = (GetAppIdTokenCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EGetAppIdTokenCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EGetAppIdTokenCompleted = (GetAppIdTokenCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EGetAppIdTokenCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event DetectArrayCompletedEventHandler DetectArrayCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EDetectArrayCompleted = (DetectArrayCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EDetectArrayCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EDetectArrayCompleted = (DetectArrayCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EDetectArrayCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event DetectCompletedEventHandler DetectCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EDetectCompleted = (DetectCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EDetectCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EDetectCompleted = (DetectCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EDetectCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event BreakSentencesCompletedEventHandler BreakSentencesCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EBreakSentencesCompleted = (BreakSentencesCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EBreakSentencesCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EBreakSentencesCompleted = (BreakSentencesCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EBreakSentencesCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public event AddTranslationCompletedEventHandler AddTranslationCompleted
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_003Cbacking_store_003EAddTranslationCompleted = (AddTranslationCompletedEventHandler)Delegate.Combine(_003Cbacking_store_003EAddTranslationCompleted, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_003Cbacking_store_003EAddTranslationCompleted = (AddTranslationCompletedEventHandler)Delegate.Remove(_003Cbacking_store_003EAddTranslationCompleted, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	protected void raise_AddTranslationCompleted(object sender, AsyncCompletedEventArgs e)
	{
		_003Cbacking_store_003EAddTranslationCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_BreakSentencesCompleted(object sender, BreakSentencesCompletedEventArgs e)
	{
		_003Cbacking_store_003EBreakSentencesCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_DetectCompleted(object sender, DetectCompletedEventArgs e)
	{
		_003Cbacking_store_003EDetectCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_DetectArrayCompleted(object sender, DetectArrayCompletedEventArgs e)
	{
		_003Cbacking_store_003EDetectArrayCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_GetAppIdTokenCompleted(object sender, GetAppIdTokenCompletedEventArgs e)
	{
		_003Cbacking_store_003EGetAppIdTokenCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_GetLanguageNamesCompleted(object sender, GetLanguageNamesCompletedEventArgs e)
	{
		_003Cbacking_store_003EGetLanguageNamesCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_GetLanguagesForSpeakCompleted(object sender, GetLanguagesForSpeakCompletedEventArgs e)
	{
		_003Cbacking_store_003EGetLanguagesForSpeakCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_GetLanguagesForTranslateCompleted(object sender, GetLanguagesForTranslateCompletedEventArgs e)
	{
		_003Cbacking_store_003EGetLanguagesForTranslateCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_GetTranslationsCompleted(object sender, GetTranslationsCompletedEventArgs e)
	{
		_003Cbacking_store_003EGetTranslationsCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_TranslateCompleted(object sender, TranslateCompletedEventArgs e)
	{
		_003Cbacking_store_003ETranslateCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_AddTranslationArrayCompleted(object sender, AsyncCompletedEventArgs e)
	{
		_003Cbacking_store_003EAddTranslationArrayCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_GetTranslationsArrayCompleted(object sender, GetTranslationsArrayCompletedEventArgs e)
	{
		_003Cbacking_store_003EGetTranslationsArrayCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_SpeakCompleted(object sender, SpeakCompletedEventArgs e)
	{
		_003Cbacking_store_003ESpeakCompleted?.Invoke(sender, e);
	}

	[SpecialName]
	protected void raise_TranslateArrayCompleted(object sender, TranslateArrayCompletedEventArgs e)
	{
		_003Cbacking_store_003ETranslateArrayCompleted?.Invoke(sender, e);
	}

	public SoapService()
	{
		try
		{
			base.Url = "http://api.microsofttranslator.com/V2/soap.svc";
		}
		catch
		{
			base.Dispose(disposing: true);
			throw;
		}
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/AddTranslation", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void AddTranslation([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string originalText, [XmlElement(IsNullable = true)] string translatedText, [XmlElement(IsNullable = true)] string from, [XmlElement(IsNullable = true)] string to, int rating, [XmlIgnore][MarshalAs(UnmanagedType.U1)] bool ratingSpecified, [XmlElement(IsNullable = true)] string contentType, [XmlElement(IsNullable = true)] string category, [XmlElement(IsNullable = true)] string user, [XmlElement(IsNullable = true)] string uri)
	{
		Invoke("AddTranslation", new object[11]
		{
			appId, originalText, translatedText, from, to, rating, ratingSpecified, contentType, category, user,
			uri
		});
	}

	public IAsyncResult BeginAddTranslation(string appId, string originalText, string translatedText, string from, string to, int rating, [MarshalAs(UnmanagedType.U1)] bool ratingSpecified, string contentType, string category, string user, string uri, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AddTranslation", new object[11]
		{
			appId, originalText, translatedText, from, to, rating, ratingSpecified, contentType, category, user,
			uri
		}, callback, asyncState);
	}

	public void EndAddTranslation(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	public void AddTranslationAsync(string appId, string originalText, string translatedText, string from, string to, int rating, [MarshalAs(UnmanagedType.U1)] bool ratingSpecified, string contentType, string category, string user, string uri, object userState)
	{
		if (AddTranslationOperationCompleted == null)
		{
			AddTranslationOperationCompleted = OnAddTranslationOperationCompleted;
		}
		InvokeAsync("AddTranslation", new object[11]
		{
			appId, originalText, translatedText, from, to, rating, ratingSpecified, contentType, category, user,
			uri
		}, AddTranslationOperationCompleted, userState);
	}

	public void AddTranslationAsync(string appId, string originalText, string translatedText, string from, string to, int rating, [MarshalAs(UnmanagedType.U1)] bool ratingSpecified, string contentType, string category, string user, string uri)
	{
		AddTranslationAsync(appId, originalText, translatedText, from, to, rating, ratingSpecified, contentType, category, user, uri, null);
	}

	private void OnAddTranslationOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_AddTranslationCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/BreakSentences", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays", IsNullable = false)]
	[return: XmlArray(IsNullable = true)]
	public int[] BreakSentences([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string text, [XmlElement(IsNullable = true)] string language)
	{
		return (int[])Invoke("BreakSentences", new object[3] { appId, text, language })[0];
	}

	public IAsyncResult BeginBreakSentences(string appId, string text, string language, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("BreakSentences", new object[3] { appId, text, language }, callback, asyncState);
	}

	public int[] EndBreakSentences(IAsyncResult asyncResult)
	{
		return (int[])EndInvoke(asyncResult)[0];
	}

	public void BreakSentencesAsync(string appId, string text, string language, object userState)
	{
		if (BreakSentencesOperationCompleted == null)
		{
			BreakSentencesOperationCompleted = OnBreakSentencesOperationCompleted;
		}
		InvokeAsync("BreakSentences", new object[3] { appId, text, language }, BreakSentencesOperationCompleted, userState);
	}

	public void BreakSentencesAsync(string appId, string text, string language)
	{
		BreakSentencesAsync(appId, text, language, null);
	}

	private void OnBreakSentencesOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_BreakSentencesCompleted(this, new BreakSentencesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/Detect", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string Detect([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string text)
	{
		return (string)Invoke("Detect", new object[2] { appId, text })[0];
	}

	public IAsyncResult BeginDetect(string appId, string text, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Detect", new object[2] { appId, text }, callback, asyncState);
	}

	public string EndDetect(IAsyncResult asyncResult)
	{
		return (string)EndInvoke(asyncResult)[0];
	}

	public void DetectAsync(string appId, string text, object userState)
	{
		if (DetectOperationCompleted == null)
		{
			DetectOperationCompleted = OnDetectOperationCompleted;
		}
		InvokeAsync("Detect", new object[2] { appId, text }, DetectOperationCompleted, userState);
	}

	public void DetectAsync(string appId, string text)
	{
		DetectAsync(appId, text, null);
	}

	private void OnDetectOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_DetectCompleted(this, new DetectCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/DetectArray", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray(IsNullable = true)]
	[return: XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	public string[] DetectArray([XmlElement(IsNullable = true)] string appId, [XmlArray(IsNullable = true)][XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")] string[] texts)
	{
		return (string[])Invoke("DetectArray", new object[2] { appId, texts })[0];
	}

	public IAsyncResult BeginDetectArray(string appId, string[] texts, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("DetectArray", new object[2] { appId, texts }, callback, asyncState);
	}

	public string[] EndDetectArray(IAsyncResult asyncResult)
	{
		return (string[])EndInvoke(asyncResult)[0];
	}

	public void DetectArrayAsync(string appId, string[] texts, object userState)
	{
		if (DetectArrayOperationCompleted == null)
		{
			DetectArrayOperationCompleted = OnDetectArrayOperationCompleted;
		}
		InvokeAsync("DetectArray", new object[2] { appId, texts }, DetectArrayOperationCompleted, userState);
	}

	public void DetectArrayAsync(string appId, string[] texts)
	{
		DetectArrayAsync(appId, texts, null);
	}

	private void OnDetectArrayOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_DetectArrayCompleted(this, new DetectArrayCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/GetAppIdToken", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string GetAppIdToken([XmlElement(IsNullable = true)] string appId, int minRatingRead, [XmlIgnore][MarshalAs(UnmanagedType.U1)] bool minRatingReadSpecified, int maxRatingWrite, [XmlIgnore][MarshalAs(UnmanagedType.U1)] bool maxRatingWriteSpecified, int expireSeconds, [XmlIgnore][MarshalAs(UnmanagedType.U1)] bool expireSecondsSpecified)
	{
		return (string)Invoke("GetAppIdToken", new object[7] { appId, minRatingRead, minRatingReadSpecified, maxRatingWrite, maxRatingWriteSpecified, expireSeconds, expireSecondsSpecified })[0];
	}

	public IAsyncResult BeginGetAppIdToken(string appId, int minRatingRead, [MarshalAs(UnmanagedType.U1)] bool minRatingReadSpecified, int maxRatingWrite, [MarshalAs(UnmanagedType.U1)] bool maxRatingWriteSpecified, int expireSeconds, [MarshalAs(UnmanagedType.U1)] bool expireSecondsSpecified, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetAppIdToken", new object[7] { appId, minRatingRead, minRatingReadSpecified, maxRatingWrite, maxRatingWriteSpecified, expireSeconds, expireSecondsSpecified }, callback, asyncState);
	}

	public string EndGetAppIdToken(IAsyncResult asyncResult)
	{
		return (string)EndInvoke(asyncResult)[0];
	}

	public void GetAppIdTokenAsync(string appId, int minRatingRead, [MarshalAs(UnmanagedType.U1)] bool minRatingReadSpecified, int maxRatingWrite, [MarshalAs(UnmanagedType.U1)] bool maxRatingWriteSpecified, int expireSeconds, [MarshalAs(UnmanagedType.U1)] bool expireSecondsSpecified, object userState)
	{
		if (GetAppIdTokenOperationCompleted == null)
		{
			GetAppIdTokenOperationCompleted = OnGetAppIdTokenOperationCompleted;
		}
		InvokeAsync("GetAppIdToken", new object[7] { appId, minRatingRead, minRatingReadSpecified, maxRatingWrite, maxRatingWriteSpecified, expireSeconds, expireSecondsSpecified }, GetAppIdTokenOperationCompleted, userState);
	}

	public void GetAppIdTokenAsync(string appId, int minRatingRead, [MarshalAs(UnmanagedType.U1)] bool minRatingReadSpecified, int maxRatingWrite, [MarshalAs(UnmanagedType.U1)] bool maxRatingWriteSpecified, int expireSeconds, [MarshalAs(UnmanagedType.U1)] bool expireSecondsSpecified)
	{
		GetAppIdTokenAsync(appId, minRatingRead, minRatingReadSpecified, maxRatingWrite, maxRatingWriteSpecified, expireSeconds, expireSecondsSpecified, null);
	}

	private void OnGetAppIdTokenOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_GetAppIdTokenCompleted(this, new GetAppIdTokenCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/GetLanguageNames", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	[return: XmlArray(IsNullable = true)]
	public string[] GetLanguageNames([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string locale, [XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")][XmlArray(IsNullable = true)] string[] languageCodes)
	{
		return (string[])Invoke("GetLanguageNames", new object[3] { appId, locale, languageCodes })[0];
	}

	public IAsyncResult BeginGetLanguageNames(string appId, string locale, string[] languageCodes, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetLanguageNames", new object[3] { appId, locale, languageCodes }, callback, asyncState);
	}

	public string[] EndGetLanguageNames(IAsyncResult asyncResult)
	{
		return (string[])EndInvoke(asyncResult)[0];
	}

	public void GetLanguageNamesAsync(string appId, string locale, string[] languageCodes, object userState)
	{
		if (GetLanguageNamesOperationCompleted == null)
		{
			GetLanguageNamesOperationCompleted = OnGetLanguageNamesOperationCompleted;
		}
		InvokeAsync("GetLanguageNames", new object[3] { appId, locale, languageCodes }, GetLanguageNamesOperationCompleted, userState);
	}

	public void GetLanguageNamesAsync(string appId, string locale, string[] languageCodes)
	{
		GetLanguageNamesAsync(appId, locale, languageCodes, null);
	}

	private void OnGetLanguageNamesOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_GetLanguageNamesCompleted(this, new GetLanguageNamesCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/GetLanguagesForSpeak", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	[return: XmlArray(IsNullable = true)]
	public string[] GetLanguagesForSpeak([XmlElement(IsNullable = true)] string appId)
	{
		return (string[])Invoke("GetLanguagesForSpeak", new object[1] { appId })[0];
	}

	public IAsyncResult BeginGetLanguagesForSpeak(string appId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetLanguagesForSpeak", new object[1] { appId }, callback, asyncState);
	}

	public string[] EndGetLanguagesForSpeak(IAsyncResult asyncResult)
	{
		return (string[])EndInvoke(asyncResult)[0];
	}

	public void GetLanguagesForSpeakAsync(string appId, object userState)
	{
		if (GetLanguagesForSpeakOperationCompleted == null)
		{
			GetLanguagesForSpeakOperationCompleted = OnGetLanguagesForSpeakOperationCompleted;
		}
		InvokeAsync("GetLanguagesForSpeak", new object[1] { appId }, GetLanguagesForSpeakOperationCompleted, userState);
	}

	public void GetLanguagesForSpeakAsync(string appId)
	{
		GetLanguagesForSpeakAsync(appId, null);
	}

	private void OnGetLanguagesForSpeakOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_GetLanguagesForSpeakCompleted(this, new GetLanguagesForSpeakCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/GetLanguagesForTranslate", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray(IsNullable = true)]
	[return: XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
	public string[] GetLanguagesForTranslate([XmlElement(IsNullable = true)] string appId)
	{
		return (string[])Invoke("GetLanguagesForTranslate", new object[1] { appId })[0];
	}

	public IAsyncResult BeginGetLanguagesForTranslate(string appId, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetLanguagesForTranslate", new object[1] { appId }, callback, asyncState);
	}

	public string[] EndGetLanguagesForTranslate(IAsyncResult asyncResult)
	{
		return (string[])EndInvoke(asyncResult)[0];
	}

	public void GetLanguagesForTranslateAsync(string appId, object userState)
	{
		if (GetLanguagesForTranslateOperationCompleted == null)
		{
			GetLanguagesForTranslateOperationCompleted = OnGetLanguagesForTranslateOperationCompleted;
		}
		InvokeAsync("GetLanguagesForTranslate", new object[1] { appId }, GetLanguagesForTranslateOperationCompleted, userState);
	}

	public void GetLanguagesForTranslateAsync(string appId)
	{
		GetLanguagesForTranslateAsync(appId, null);
	}

	private void OnGetLanguagesForTranslateOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_GetLanguagesForTranslateCompleted(this, new GetLanguagesForTranslateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/GetTranslations", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public GetTranslationsResponse GetTranslations([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string text, [XmlElement(IsNullable = true)] string from, [XmlElement(IsNullable = true)] string to, int maxTranslations, [XmlIgnore][MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, [XmlElement(IsNullable = true)] TranslateOptions options)
	{
		return (GetTranslationsResponse)Invoke("GetTranslations", new object[7] { appId, text, from, to, maxTranslations, maxTranslationsSpecified, options })[0];
	}

	public IAsyncResult BeginGetTranslations(string appId, string text, string from, string to, int maxTranslations, [MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, TranslateOptions options, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetTranslations", new object[7] { appId, text, from, to, maxTranslations, maxTranslationsSpecified, options }, callback, asyncState);
	}

	public GetTranslationsResponse EndGetTranslations(IAsyncResult asyncResult)
	{
		return (GetTranslationsResponse)EndInvoke(asyncResult)[0];
	}

	public void GetTranslationsAsync(string appId, string text, string from, string to, int maxTranslations, [MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, TranslateOptions options, object userState)
	{
		if (GetTranslationsOperationCompleted == null)
		{
			GetTranslationsOperationCompleted = OnGetTranslationsOperationCompleted;
		}
		InvokeAsync("GetTranslations", new object[7] { appId, text, from, to, maxTranslations, maxTranslationsSpecified, options }, GetTranslationsOperationCompleted, userState);
	}

	public void GetTranslationsAsync(string appId, string text, string from, string to, int maxTranslations, [MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, TranslateOptions options)
	{
		GetTranslationsAsync(appId, text, from, to, maxTranslations, maxTranslationsSpecified, options, null);
	}

	private void OnGetTranslationsOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_GetTranslationsCompleted(this, new GetTranslationsCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/Translate", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string Translate([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string text, [XmlElement(IsNullable = true)] string from, [XmlElement(IsNullable = true)] string to, [XmlElement(IsNullable = true)] string contentType, [XmlElement(IsNullable = true)] string category)
	{
		return (string)Invoke("Translate", new object[6] { appId, text, from, to, contentType, category })[0];
	}

	public IAsyncResult BeginTranslate(string appId, string text, string from, string to, string contentType, string category, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Translate", new object[6] { appId, text, from, to, contentType, category }, callback, asyncState);
	}

	public string EndTranslate(IAsyncResult asyncResult)
	{
		return (string)EndInvoke(asyncResult)[0];
	}

	public void TranslateAsync(string appId, string text, string from, string to, string contentType, string category, object userState)
	{
		if (TranslateOperationCompleted == null)
		{
			TranslateOperationCompleted = OnTranslateOperationCompleted;
		}
		InvokeAsync("Translate", new object[6] { appId, text, from, to, contentType, category }, TranslateOperationCompleted, userState);
	}

	public void TranslateAsync(string appId, string text, string from, string to, string contentType, string category)
	{
		TranslateAsync(appId, text, from, to, contentType, category, null);
	}

	private void OnTranslateOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_TranslateCompleted(this, new TranslateCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/AddTranslationArray", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public void AddTranslationArray([XmlElement(IsNullable = true)] string appId, [XmlArray(IsNullable = true)][XmlArrayItem(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")] Translation[] translations, [XmlElement(IsNullable = true)] string from, [XmlElement(IsNullable = true)] string to, [XmlElement(IsNullable = true)] TranslateOptions options)
	{
		Invoke("AddTranslationArray", new object[5] { appId, translations, from, to, options });
	}

	public IAsyncResult BeginAddTranslationArray(string appId, Translation[] translations, string from, string to, TranslateOptions options, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("AddTranslationArray", new object[5] { appId, translations, from, to, options }, callback, asyncState);
	}

	public void EndAddTranslationArray(IAsyncResult asyncResult)
	{
		EndInvoke(asyncResult);
	}

	public void AddTranslationArrayAsync(string appId, Translation[] translations, string from, string to, TranslateOptions options, object userState)
	{
		if (AddTranslationArrayOperationCompleted == null)
		{
			AddTranslationArrayOperationCompleted = OnAddTranslationArrayOperationCompleted;
		}
		InvokeAsync("AddTranslationArray", new object[5] { appId, translations, from, to, options }, AddTranslationArrayOperationCompleted, userState);
	}

	public void AddTranslationArrayAsync(string appId, Translation[] translations, string from, string to, TranslateOptions options)
	{
		AddTranslationArrayAsync(appId, translations, from, to, options, null);
	}

	private void OnAddTranslationArrayOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_AddTranslationArrayCompleted(this, new AsyncCompletedEventArgs(e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/GetTranslationsArray", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArray(IsNullable = true)]
	[return: XmlArrayItem(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
	public GetTranslationsResponse[] GetTranslationsArray([XmlElement(IsNullable = true)] string appId, [XmlArray(IsNullable = true)][XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")] string[] texts, [XmlElement(IsNullable = true)] string from, [XmlElement(IsNullable = true)] string to, int maxTranslations, [XmlIgnore][MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, [XmlElement(IsNullable = true)] TranslateOptions options)
	{
		return (GetTranslationsResponse[])Invoke("GetTranslationsArray", new object[7] { appId, texts, from, to, maxTranslations, maxTranslationsSpecified, options })[0];
	}

	public IAsyncResult BeginGetTranslationsArray(string appId, string[] texts, string from, string to, int maxTranslations, [MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, TranslateOptions options, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetTranslationsArray", new object[7] { appId, texts, from, to, maxTranslations, maxTranslationsSpecified, options }, callback, asyncState);
	}

	public GetTranslationsResponse[] EndGetTranslationsArray(IAsyncResult asyncResult)
	{
		return (GetTranslationsResponse[])EndInvoke(asyncResult)[0];
	}

	public void GetTranslationsArrayAsync(string appId, string[] texts, string from, string to, int maxTranslations, [MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, TranslateOptions options, object userState)
	{
		if (GetTranslationsArrayOperationCompleted == null)
		{
			GetTranslationsArrayOperationCompleted = OnGetTranslationsArrayOperationCompleted;
		}
		InvokeAsync("GetTranslationsArray", new object[7] { appId, texts, from, to, maxTranslations, maxTranslationsSpecified, options }, GetTranslationsArrayOperationCompleted, userState);
	}

	public void GetTranslationsArrayAsync(string appId, string[] texts, string from, string to, int maxTranslations, [MarshalAs(UnmanagedType.U1)] bool maxTranslationsSpecified, TranslateOptions options)
	{
		GetTranslationsArrayAsync(appId, texts, from, to, maxTranslations, maxTranslationsSpecified, options, null);
	}

	private void OnGetTranslationsArrayOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_GetTranslationsArrayCompleted(this, new GetTranslationsArrayCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/Speak", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(IsNullable = true)]
	public string Speak([XmlElement(IsNullable = true)] string appId, [XmlElement(IsNullable = true)] string text, [XmlElement(IsNullable = true)] string language, [XmlElement(IsNullable = true)] string format)
	{
		return (string)Invoke("Speak", new object[4] { appId, text, language, format })[0];
	}

	public IAsyncResult BeginSpeak(string appId, string text, string language, string format, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("Speak", new object[4] { appId, text, language, format }, callback, asyncState);
	}

	public string EndSpeak(IAsyncResult asyncResult)
	{
		return (string)EndInvoke(asyncResult)[0];
	}

	public void SpeakAsync(string appId, string text, string language, string format, object userState)
	{
		if (SpeakOperationCompleted == null)
		{
			SpeakOperationCompleted = OnSpeakOperationCompleted;
		}
		InvokeAsync("Speak", new object[4] { appId, text, language, format }, SpeakOperationCompleted, userState);
	}

	public void SpeakAsync(string appId, string text, string language, string format)
	{
		SpeakAsync(appId, text, language, format, null);
	}

	private void OnSpeakOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_SpeakCompleted(this, new SpeakCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	[SoapDocumentMethod("http://api.microsofttranslator.com/V2/LanguageService/TranslateArray", RequestNamespace = "http://api.microsofttranslator.com/V2", ResponseNamespace = "http://api.microsofttranslator.com/V2", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlArrayItem(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
	[return: XmlArray(IsNullable = true)]
	public TranslateArrayResponse[] TranslateArray([XmlElement(IsNullable = true)] string appId, [XmlArray(IsNullable = true)][XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")] string[] texts, [XmlElement(IsNullable = true)] string from, [XmlElement(IsNullable = true)] string to, [XmlElement(IsNullable = true)] TranslateOptions options)
	{
		return (TranslateArrayResponse[])Invoke("TranslateArray", new object[5] { appId, texts, from, to, options })[0];
	}

	public IAsyncResult BeginTranslateArray(string appId, string[] texts, string from, string to, TranslateOptions options, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("TranslateArray", new object[5] { appId, texts, from, to, options }, callback, asyncState);
	}

	public TranslateArrayResponse[] EndTranslateArray(IAsyncResult asyncResult)
	{
		return (TranslateArrayResponse[])EndInvoke(asyncResult)[0];
	}

	public void TranslateArrayAsync(string appId, string[] texts, string from, string to, TranslateOptions options, object userState)
	{
		if (TranslateArrayOperationCompleted == null)
		{
			TranslateArrayOperationCompleted = OnTranslateArrayOperationCompleted;
		}
		InvokeAsync("TranslateArray", new object[5] { appId, texts, from, to, options }, TranslateArrayOperationCompleted, userState);
	}

	public void TranslateArrayAsync(string appId, string[] texts, string from, string to, TranslateOptions options)
	{
		TranslateArrayAsync(appId, texts, from, to, options, null);
	}

	private void OnTranslateArrayOperationCompleted(object arg)
	{
		InvokeCompletedEventArgs e = (InvokeCompletedEventArgs)arg;
		raise_TranslateArrayCompleted(this, new TranslateArrayCompletedEventArgs(e.Results, e.Error, e.Cancelled, e.UserState));
		GC.KeepAlive(this);
	}

	public new void CancelAsync(object userState)
	{
		base.CancelAsync(userState);
	}
}
