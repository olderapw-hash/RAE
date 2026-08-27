using System;
using TranslatorService;

public class MSTranslator
{
	public SoapService soap;

	public string appID;

	public string[] LanguagesForTranslate;

	public MSTranslator(string appID)
	{
		soap = new SoapService();
		this.appID = appID;
		LanguagesForTranslate = new string[44]
		{
			"ar", "bg", "ca", "zh-CHS", "zh-CHT", "cs", "da", "nl", "en", "et",
			"fi", "fr", "de", "el", "ht", "he", "hi", "mww", "hu", "id",
			"it", "ja", "tlh", "tlh-Qaak", "ko", "lv", "lt", "ms", "mt", "no",
			"fa", "pl", "pt", "ro", "ru", "sk", "sl", "es", "sv", "th",
			"tr", "uk", "ur", "vi"
		};
	}

	public MSTranslator()
	{
		soap = new SoapService();
		appID = "763743C8043FA427227700179E653860B731D443";
		LanguagesForTranslate = new string[44]
		{
			"ar", "bg", "ca", "zh-CHS", "zh-CHT", "cs", "da", "nl", "en", "et",
			"fi", "fr", "de", "el", "ht", "he", "hi", "mww", "hu", "id",
			"it", "ja", "tlh", "tlh-Qaak", "ko", "lv", "lt", "ms", "mt", "no",
			"fa", "pl", "pt", "ro", "ru", "sk", "sl", "es", "sv", "th",
			"tr", "uk", "ur", "vi"
		};
	}

	public string Translate(string text, int from, int to)
	{
		string[] languagesForTranslate = LanguagesForTranslate;
		string result = soap.Translate(appID, text, languagesForTranslate[from], languagesForTranslate[to], "text/plain", "general");
		GC.KeepAlive(this);
		return result;
	}
}
