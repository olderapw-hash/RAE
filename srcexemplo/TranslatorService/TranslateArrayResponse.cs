using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace TranslatorService;

[Serializable]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[DebuggerStepThrough]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
public class TranslateArrayResponse
{
	private string errorField;

	private string fromField;

	private int[] originalTextSentenceLengthsField;

	private string stateField;

	private string translatedTextField;

	private int[] translatedTextSentenceLengthsField;

	[XmlArray(IsNullable = true)]
	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays", IsNullable = false)]
	public int[] TranslatedTextSentenceLengths
	{
		get
		{
			return translatedTextSentenceLengthsField;
		}
		set
		{
			translatedTextSentenceLengthsField = value;
		}
	}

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

	[XmlArray(IsNullable = true)]
	[XmlArrayItem(Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays", IsNullable = false)]
	public int[] OriginalTextSentenceLengths
	{
		get
		{
			return originalTextSentenceLengthsField;
		}
		set
		{
			originalTextSentenceLengthsField = value;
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
}
