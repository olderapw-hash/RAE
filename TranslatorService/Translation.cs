using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace TranslatorService;

[Serializable]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
[DebuggerStepThrough]
public class Translation
{
	private string originalTextField;

	private int ratingField;

	private bool ratingFieldSpecified;

	private int sequenceField;

	private bool sequenceFieldSpecified;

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

	[XmlIgnore]
	public bool SequenceSpecified
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return sequenceFieldSpecified;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			sequenceFieldSpecified = value;
		}
	}

	public int Sequence
	{
		get
		{
			return sequenceField;
		}
		set
		{
			sequenceField = value;
		}
	}

	[XmlIgnore]
	public bool RatingSpecified
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return ratingFieldSpecified;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			ratingFieldSpecified = value;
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
	public string OriginalText
	{
		get
		{
			return originalTextField;
		}
		set
		{
			originalTextField = value;
		}
	}
}
