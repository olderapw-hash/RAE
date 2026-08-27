using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace TranslatorService;

[Serializable]
[DebuggerStepThrough]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
[DesignerCategory("code")]
public class TranslationMatch
{
	private int countField;

	private string errorField;

	private int matchDegreeField;

	private string matchedOriginalTextField;

	private int ratingField;

	private string translatedTextField;

	[XmlElement(IsNullable = true)]
	public string TranslatedText
	{
		get
		{
			return translatedTextField;
		}
		set
		{
			translatedTextField = value;
		}
	}

	public int Rating
	{
		get
		{
			return ratingField;
		}
		set
		{
			ratingField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string MatchedOriginalText
	{
		get
		{
			return matchedOriginalTextField;
		}
		set
		{
			matchedOriginalTextField = value;
		}
	}

	public int MatchDegree
	{
		get
		{
			return matchDegreeField;
		}
		set
		{
			matchDegreeField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string Error
	{
		get
		{
			return errorField;
		}
		set
		{
			errorField = value;
		}
	}

	public int Count
	{
		get
		{
			return countField;
		}
		set
		{
			countField = value;
		}
	}
}
