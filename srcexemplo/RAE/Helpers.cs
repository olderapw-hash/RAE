using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RAE;

public static class Helpers
{
	public static async void WithDelay(Action action, TimeSpan delay)
	{
		await Task.Delay(delay);
		action();
	}

	public static string ConvertCStringToCompositeFormatting(string s, out int _valCount)
	{
		string text = s.Replace("%%", "%");
		int varCount = 0;
		if (text.Contains("%d"))
		{
			text = Regex.Replace(text, "%d", (Match m) => "{" + varCount++ + "}");
		}
		if (text.Contains("%."))
		{
			text = Regex.Replace(text, "%\\.(\\d+)f", (Match m) => "{" + varCount++ + ":F" + m.Groups[1]?.ToString() + "}");
		}
		_valCount = varCount;
		return text;
	}

	public static byte[] Hex2Bytes(this string hexString)
	{
		if (hexString.Length % 2 == 1)
		{
			throw new Exception("The binary key cannot have an odd number of digits");
		}
		byte[] array = new byte[hexString.Length >> 1];
		for (int i = 0; i < hexString.Length >> 1; i++)
		{
			array[i] = (byte)((GetHexVal(hexString[i << 1]) << 4) + GetHexVal(hexString[(i << 1) + 1]));
		}
		return array;
		static int GetHexVal(char hex)
		{
			return hex - ((hex < ':') ? 48 : 55);
		}
	}
}
