using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using RAE;
using Yandex.Translate.NET;
using Yandex.Translate.NET.Models;

public class UniversalTranslator
{
	private class TRANSLATION_CACHE
	{
		private static Dictionary<int, Dictionary<int, Dictionary<string, string>>> Cache;

		public static void Init()
		{
			Cache = new Dictionary<int, Dictionary<int, Dictionary<string, string>>>();
		}

		public static void AddTranslation(int fromLan, int toLan, string Value, string Translation)
		{
			Dictionary<string, string> dictionary = null;
			Dictionary<int, Dictionary<string, string>> value = null;
			if (!Cache.TryGetValue(fromLan, out value))
			{
				value = new Dictionary<int, Dictionary<string, string>>();
				Cache.Add(fromLan, value);
			}
			dictionary = null;
			if (!value.TryGetValue(toLan, out dictionary))
			{
				dictionary = new Dictionary<string, string>();
				value.Add(toLan, dictionary);
			}
			dictionary.Add(Value, Translation);
		}

		[return: MarshalAs(UnmanagedType.U1)]
		public static bool TryGetTranslation(int from, int to, string Value, ref string Translation)
		{
			Dictionary<string, string> dictionary = null;
			Dictionary<int, Dictionary<string, string>> value = null;
			if (Cache.TryGetValue(from, out value))
			{
				dictionary = null;
				if (value.TryGetValue(to, out dictionary))
				{
					return dictionary.TryGetValue(Value, out Translation);
				}
			}
			return false;
		}
	}

	public static MSTranslator BingTranslator;

	public static YandexTranslateClientSync YTranslator;

	public static Language[] YLanguages;

	public static string YandexApiKey;

	public static bool bUseYandex = false;

	public static bool Initialized = false;

	public static int cn_index;

	public static int ru_index;

	public static int en_index;

	public static int pt_index;

	public static Dictionary<string, string> CacheEN = new Dictionary<string, string>();

	public static Dictionary<string, string> CacheRU = new Dictionary<string, string>();

	public static void SwitchTranslator([MarshalAs(UnmanagedType.U1)] bool bUseYandex)
	{
		if (UniversalTranslator.bUseYandex != bUseYandex)
		{
			UniversalTranslator.bUseYandex = bUseYandex;
			Initialized = false;
			Init();
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool Init()
	{
		if (Initialized)
		{
			return true;
		}
		try
		{
			if (bUseYandex)
			{
				if (string.IsNullOrWhiteSpace(YandexApiKey))
				{
					YandexApiKey = "prZC7vdc";
				}
				if (YTranslator == null)
				{
					YTranslator = new YandexTranslateClientSync(YandexApiKey);
				}
				YLanguages = YTranslator.GetLanguages();
				string[] languagesCodes = GetLanguagesCodes();
				cn_index = Array.IndexOf(languagesCodes, "zh");
				ru_index = Array.IndexOf(languagesCodes, "ru");
				en_index = Array.IndexOf(languagesCodes, "en");
				pt_index = Array.IndexOf(languagesCodes, "pt");
			}
			else
			{
				if (BingTranslator == null)
				{
					BingTranslator = new MSTranslator("763743C8043FA427227700179E653860B731D443");
				}
				cn_index = Array.IndexOf(BingTranslator.LanguagesForTranslate, "zh-CHS");
				ru_index = Array.IndexOf(BingTranslator.LanguagesForTranslate, "ru");
				en_index = Array.IndexOf(BingTranslator.LanguagesForTranslate, "en");
				pt_index = Array.IndexOf(BingTranslator.LanguagesForTranslate, "pt");
			}
			TRANSLATION_CACHE.Init();
			Initialized = true;
			return true;
		}
		catch (Exception ex)
		{
			string text = "Error while init translator: ";
			RAE.RSGlobal.ShowHandledException(ex, text + ex.Message);
			return false;
		}
	}

	public static string[] GetLanguagesNames()
	{
		if (bUseYandex)
		{
			if (YTranslator == null)
			{
				Init();
			}
			if (YLanguages != null)
			{
				string[] array = new string[(nint)YLanguages.LongLength];
				int num = 0;
				if (0 < (nint)YLanguages.LongLength)
				{
					do
					{
						string text = ")";
						Language language = YLanguages[num];
						string text2 = " (";
						string text3 = string.Concat(string.Concat(YLanguages[num].Name + text2, language.Code), text);
						array[num] = text3;
						num++;
					}
					while (num < (nint)YLanguages.LongLength);
				}
				return array;
			}
			return new string[0];
		}
		if (BingTranslator == null)
		{
			Init();
		}
		return BingTranslator.LanguagesForTranslate;
	}

	public static string[] GetLanguagesCodes()
	{
		if (bUseYandex)
		{
			if (YTranslator == null)
			{
				Init();
			}
			if (YLanguages != null)
			{
				string[] array = new string[(nint)YLanguages.LongLength];
				int num = 0;
				if (0 < (nint)YLanguages.LongLength)
				{
					do
					{
						string code = YLanguages[num].Code;
						array[num] = code;
						num++;
					}
					while (num < (nint)YLanguages.LongLength);
				}
				return array;
			}
			return new string[0];
		}
		if (BingTranslator == null)
		{
			Init();
		}
		return BingTranslator.LanguagesForTranslate;
	}

	public static string Translate(string text, int from, int to)
	{
		string Translation = null;
		if (!TRANSLATION_CACHE.TryGetTranslation(from, to, text, ref Translation))
		{
			if (bUseYandex)
			{
				if (YTranslator == null)
				{
					Init();
				}
				string targetLanguageCode = GetLanguagesCodes()[to];
				string sourceLanguageCode = GetLanguagesCodes()[from];
				Translation = YTranslator.Translate(sourceLanguageCode, targetLanguageCode, text);
			}
			else
			{
				if (BingTranslator == null)
				{
					Init();
				}
				Translation = BingTranslator.Translate(text, from, to);
			}
			if (!string.IsNullOrWhiteSpace(Translation))
			{
				TRANSLATION_CACHE.AddTranslation(from, to, text, Translation);
			}
		}
		return Translation;
	}

	public static string Chinese2Russian(string text)
	{
		return Translate(text, cn_index, ru_index);
	}

	public static string Chinese2English(string text)
	{
		return Translate(text, cn_index, en_index);
	}

	public static string English2Chinese(string text)
	{
		string value = null;
		string text2;
		if (CacheEN.TryGetValue(text, out value))
		{
			text2 = value;
		}
		else
		{
			text2 = Translate(text, en_index, cn_index);
			CacheEN.Add(text, text2);
		}
		return text2;
	}

	public static string Russian2Chinese(string text)
	{
		string value = null;
		string text2;
		if (CacheRU.TryGetValue(text, out value))
		{
			text2 = value;
		}
		else
		{
			text2 = Translate(text, ru_index, cn_index);
			CacheRU.Add(text, text2);
		}
		return text2;
	}

	public static string Russian2Portuguese(string text)
	{
		return Translate(text, ru_index, pt_index);
	}

	public static string English2Portuguese(string text)
	{
		return Translate(text, en_index, pt_index);
	}
}
