using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace TranslatorService;

[Serializable]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
[DesignerCategory("code")]
[DebuggerStepThrough]
[GeneratedCode("wsdl", "2.0.50727.3038")]
public class GetTranslationsResponse
{
	private string fromField;

	private string stateField;

	private TranslationMatch[] translationsField;

	[XmlArray(IsNullable = true)]
	public TranslationMatch[] Translations
	{
		get
		{
			return translationsField;
		}
		set
		{
			translationsField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string State
	{
		get
		{
			return stateField;
		}
		set
		{
			stateField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string From
	{
		get
		{
			return fromField;
		}
		set
		{
			fromField = value;
		}
	}
}
