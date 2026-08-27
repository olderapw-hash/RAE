using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace RSGlobal;

internal class EnumDescriptionConverter : EnumConverter
{
	private Type _enumType;

	public EnumDescriptionConverter(Type type)
		: base(type)
	{
		_enumType = type;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
	{
		bool result = destType == typeof(string);
		GC.KeepAlive(this);
		return result;
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destType)
	{
		string text = value.ToString().Replace("_", " ");
		if (text == "AUTO")
		{
			text = "NONE";
		}
		GC.KeepAlive(this);
		return text;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type srcType)
	{
		bool result = srcType == typeof(string);
		GC.KeepAlive(this);
		return result;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		string text = ((string)value).Replace(" ", "_").Replace(",_", ", ");
		if (text == "NONE")
		{
			text = "AUTO";
		}
		object result = Enum.Parse(_enumType, text);
		GC.KeepAlive(this);
		return result;
	}
}
