using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;

namespace sTASKedit;

internal class mConvert
{
	public static string SecondsToString(int time, int Type = 0)
	{
		if (Type == 1 && (uint)time > 2147483648u)
		{
			int num = Convert.ToInt32(((long)((ulong)time & 0x7FFFFFFFuL) >> 24) + 100);
			int num2 = ((time & 0xFF0000) >> 16) - 1;
			int day = (time & 0xFF00) >> 8;
			int hour = (byte)time;
			return new DateTime(num + 1900, num2 + 1, day, hour, 0, 0, 0).ToString("yyyy-MM-dd HH:mm");
		}
		uint num3 = (uint)time;
		uint num4 = num3 / 86400;
		num3 -= num4 * 86400;
		uint num5 = num3 / 3600;
		num3 -= num5 * 3600;
		uint num6 = num3 / 60;
		uint num7 = num3 - num6 * 60;
		return num4.ToString("D2") + "-" + num5.ToString("D2") + ":" + num6.ToString("D2") + ":" + num7.ToString("D2");
	}

	public static int StringToSeconds(string time)
	{
		if (!uint.TryParse(time, out var _))
		{
			if (DateTime.TryParse(time, out var result2))
			{
				return BitConverter.ToInt32(new byte[4]
				{
					Convert.ToByte(result2.Hour),
					Convert.ToByte(result2.Day),
					Convert.ToByte(result2.Month),
					Convert.ToByte(result2.Year - 1872)
				}, 0);
			}
			char[] separator = new char[2] { '-', ':' };
			string[] array = time.Split(separator);
			return (int)(86400 * Convert.ToUInt32(array[0]) + 3600 * Convert.ToUInt32(array[1]) + 60 * Convert.ToUInt32(array[2]) + Convert.ToUInt32(array[3]));
		}
		return (int)Convert.ToUInt32(time);
	}

	public static string TimestampToString(uint timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(timestamp).ToString("yyyy-MM-dd HH:mm:ss");
	}

	public static string ServerXToClientX(float x)
	{
		return (400.0 + Math.Truncate((double)x * 0.1)).ToString();
	}

	public static string ServerYToClientY(float y)
	{
		return Math.Truncate((double)y * 0.1).ToString();
	}

	public static string ServerZToClientZ(float z)
	{
		return (550.0 + Math.Truncate((double)z * 0.1)).ToString();
	}

	public static string Int32ToString(int value)
	{
		return value.ToString(GlobalProgramData.ValueFormat, CultureInfo.CreateSpecificCulture("ru-RU"));
	}

	public static string UInt32ToString(int value)
	{
		uint num = (uint)value;
		return num.ToString(GlobalProgramData.ValueFormat, CultureInfo.CreateSpecificCulture("ru-RU"));
	}

	public static int DigitNumberToInt32(object value)
	{
		string value2 = Convert.ToString(value).Replace("\u00a0", "").Replace(" ", "");
		return Convert.ToInt32(value2);
	}

	public static int DigitNumberToUInt32(object value)
	{
		string value2 = Convert.ToString(value).Replace("\u00a0", "").Replace(" ", "");
		return (int)Convert.ToUInt32(value2);
	}

	public static string Int32ToSilver(int value)
	{
		string text = "";
		if (Settings.Fields.EnableShowDigits)
		{
			if (value < 100)
			{
				return value.ToString();
			}
			string text2 = value.ToString();
			string text3 = text2.Substring(0, text2.Length - 2);
			string text4 = text2.Substring(text2.Length - 2, 2);
			return text3 + " " + text4;
		}
		return value.ToString();
	}

	public static string UInt32ToSilver(int value)
	{
		string text = "";
		uint num;
		if (Settings.Fields.EnableShowDigits)
		{
			if ((uint)value < 100u)
			{
				num = (uint)value;
				return num.ToString();
			}
			num = (uint)value;
			string text2 = num.ToString();
			string text3 = text2.Substring(0, text2.Length - 2);
			string text4 = text2.Substring(text2.Length - 2, 2);
			return text3 + " " + text4;
		}
		num = (uint)value;
		return num.ToString();
	}

	public static float PercentNumberToSingle(object value, bool EnableShowPercents)
	{
		if (EnableShowPercents)
		{
			float num = Convert.ToSingle(Convert.ToString(value).Replace("%", ""));
			return Convert.ToSingle((double)num * 0.01);
		}
		return Convert.ToSingle(value);
	}

	public static string ItemPropsSecondsToString(uint time)
	{
		string result = "";
		uint num = time;
		uint num2 = time / 86400;
		time -= num2 * 86400;
		uint num3 = time / 3600;
		time -= num3 * 3600;
		uint num4 = time / 60;
		uint num5 = time - num4 * 60;
		if (num == 60)
		{
			num5 = 60u;
		}
		if (num == 3600)
		{
			num4 = 60u;
		}
		if (num == 86400)
		{
			num3 = 24u;
		}
		if (num <= 60)
		{
			result = num5 + GlobalProgramData.TX(7091);
		}
		if (num > 60 && num <= 3600)
		{
			result = num4 + GlobalProgramData.TX(7092) + " " + num5 + GlobalProgramData.TX(7091);
		}
		if (num > 3600 && num <= 86400)
		{
			result = num3 + GlobalProgramData.TX(7093) + " " + num4 + GlobalProgramData.TX(7092);
		}
		if (num > 86400)
		{
			result = num2 + GlobalProgramData.TX(7094) + " " + num3 + GlobalProgramData.TX(7093);
		}
		return result;
	}

	public static string ItemPropsSecondsToString2(uint time)
	{
		string result = "";
		uint num = time;
		uint num2 = time / 86400;
		time -= num2 * 86400;
		uint num3 = time / 3600;
		time -= num3 * 3600;
		uint num4 = time / 60;
		uint num5 = time - num4 * 60;
		if (num == 60)
		{
			num5 = 60u;
		}
		if (num == 3600)
		{
			num4 = 60u;
		}
		if (num == 86400)
		{
			num3 = 24u;
		}
		if (num <= 60)
		{
			result = num5 + GlobalProgramData.TX(7114);
		}
		if (num > 60 && num <= 3600)
		{
			result = num4 + GlobalProgramData.TX(7115) + " " + num5 + GlobalProgramData.TX(7114);
		}
		if (num > 3600 && num <= 86400)
		{
			result = num3 + GlobalProgramData.TX(7116) + " " + num4 + GlobalProgramData.TX(7115);
		}
		if (num > 86400)
		{
			result = num2 + GlobalProgramData.TX(7117) + " " + num3 + GlobalProgramData.TX(7116);
		}
		return result;
	}

	public static string ColorToString(Color color)
	{
		return $"^{color.R:x2}{color.G:x2}{color.B:x2}".ToUpper();
	}

	public static Color StringToColor(string String, int StartIndex)
	{
		Color result = Color.FromArgb(1, 0, 0, 0);
		if (String.Length >= 6 + StartIndex && int.TryParse("FF" + String.Substring(StartIndex, 6), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result2))
		{
			return Color.FromArgb(result2);
		}
		return result;
	}

	public static string BS(bool value)
	{
		if (value)
		{
			return GlobalProgramData.TX(2311);
		}
		return GlobalProgramData.TX(2310);
	}

	public static string StringToRTF(string String, Color DefaultColor, Font Font)
	{
		String = String.Replace("\\", "\\\\");
		String = String.Replace("{", "\\{");
		String = String.Replace("}", "\\}");
		string text = "";
		string text2 = "{\\colortbl ;";
		List<Color> list = new List<Color>();
		list.Add(DefaultColor);
		text2 = text2 + "\\red" + list[0].R + "\\green" + list[0].G + "\\blue" + list[0].B + ";";
		Color color = DefaultColor;
		bool flag = true;
		string[] array = (ColorToString(DefaultColor) + String).Split('^');
		for (int i = 1; i < array.Length; i++)
		{
			if (!(array[i] != ""))
			{
				continue;
			}
			try
			{
				Color color2 = StringToColor(array[i], 0);
				if (color2.A != 1)
				{
					color = ((!(color2.Name == "ffffff")) ? color2 : DefaultColor);
					flag = true;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j] == color)
						{
							text += ConvertStringRTF("\\cf" + (j + 1) + " " + array[i].Substring(6));
							flag = false;
							break;
						}
					}
					if (flag)
					{
						list.Add(color);
						text2 = text2 + "\\red" + list[list.Count - 1].R + "\\green" + list[list.Count - 1].G + "\\blue" + list[list.Count - 1].B + ";";
						text += ConvertStringRTF("\\cf" + list.Count + " " + array[i].Substring(6));
					}
				}
				else
				{
					text += ConvertStringRTF("^" + array[i]);
				}
			}
			catch
			{
				text += ConvertStringRTF("^" + array[i]);
			}
		}
		text2 += "}\r\n";
		string text3 = "{\\rtf1\\ansi\\ansicpg936\\deff0\\deflang1033\\deflangfe2052{\\fonttbl{\\f0\\fnil\\fcharset0 " + Font.Name + ";}}\r\n" + text2 + "\\viewkind4\\uc1\\pard\\lang2052";
		if (Font.Bold)
		{
			text3 += "\\b";
		}
		return text3 + "\\f0\\fs" + Math.Ceiling(Font.Size * 2f) + " " + text;
	}

	private static string ConvertStringRTF(string input)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = input.Replace("\r\n", "\\par\r\n");
		foreach (char c in text)
		{
			if (c <= '\u007f')
			{
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.Append("\\u" + Convert.ToUInt32(c) + "?");
			}
		}
		return stringBuilder.ToString();
	}
}
