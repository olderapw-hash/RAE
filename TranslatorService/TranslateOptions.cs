using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace TranslatorService;

[Serializable]
[DebuggerStepThrough]
[GeneratedCode("wsdl", "2.0.50727.3038")]
[DesignerCategory("code")]
[XmlType(Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.MT.Web.Service.V2")]
public class TranslateOptions
{
	private string categoryField;

	private string contentTypeField;

	private string reservedFlagsField;

	private string stateField;

	private string uriField;

	private string userField;

	[XmlElement(IsNullable = true)]
	public string User
	{
		get
		{
			return userField;
		}
		set
		{
			userField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string Uri
	{
		get
		{
			return uriField;
		}
		set
		{
			uriField = value;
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
	public string ReservedFlags
	{
		get
		{
			return reservedFlagsField;
		}
		set
		{
			reservedFlagsField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string ContentType
	{
		get
		{
			return contentTypeField;
		}
		set
		{
			contentTypeField = value;
		}
	}

	[XmlElement(IsNullable = true)]
	public string Category
	{
		get
		{
			return categoryField;
		}
		set
		{
			categoryField = value;
		}
	}
}
