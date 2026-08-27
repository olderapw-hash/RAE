using System;
using System.Collections.Generic;
using System.Linq;
using RAE;
using RSGlobal;

public class TASKS_DECODED_VALUES
{
	public static CommonStorage CStorage;

	public static IDictionary<string, VALUES_ARRAY_PAIR> ValuesDictionary;

	public static void Init()
	{
		ValuesDictionary = new Dictionary<string, VALUES_ARRAY_PAIR>();
		decimal[] array = new decimal[17]
		{
			default(decimal),
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m,
			0m
		};
		decimal num = 1m;
		array[1] = num;
		decimal num2 = 2m;
		array[2] = num2;
		decimal num3 = 3m;
		array[3] = num3;
		decimal num4 = 4m;
		array[4] = num4;
		decimal num5 = 5m;
		array[5] = num5;
		decimal num6 = 6m;
		array[6] = num6;
		decimal num7 = 7m;
		array[7] = num7;
		decimal num8 = 8m;
		array[8] = num8;
		decimal num9 = 20m;
		array[9] = num9;
		decimal num10 = 30m;
		array[10] = num10;
		decimal num11 = 21m;
		array[11] = num11;
		decimal num12 = 31m;
		array[12] = num12;
		decimal num13 = 22m;
		array[13] = num13;
		decimal num14 = 32m;
		array[14] = num14;
		decimal num15 = 40m;
		array[15] = num15;
		decimal num16 = 41m;
		array[16] = num16;
		AddValues("m_ulNewPeriod", 742, array);
		AddValues("m_nMsgChannel", 743);
	}

	public static void AddValues(string prop, int str_index, decimal[] realvalues)
	{
		if (ValuesDictionary == null)
		{
			ValuesDictionary = new Dictionary<string, VALUES_ARRAY_PAIR>();
		}
		string[] texts = TextStorage.TEXTS.GetTexts(str_index);
		if (texts == null || texts.Length == 0)
		{
			texts = new string[1] { str_index.ToString() };
		}
		decimal[] array = ((realvalues == null || realvalues.Length == 0) ? RAE.RSGlobal.DecimalArray(0, texts.Length - 1) : realvalues);
		if (texts.Length != array.Length)
		{
			int num = ((texts.Length < array.Length) ? texts.Length : array.Length);
			string[] array2 = new string[num];
			decimal[] array3 = new decimal[num];
			Array.Copy(texts, array2, num);
			Array.Copy(array, array3, num);
			texts = array2;
			array = array3;
		}
		VALUES_ARRAY_PAIR value = new VALUES_ARRAY_PAIR(texts, array);
		ValuesDictionary[prop] = value;
	}

	public static void AddValues(string prop, int str_index)
	{
		if (ValuesDictionary == null)
		{
			ValuesDictionary = new Dictionary<string, VALUES_ARRAY_PAIR>();
		}
		string[] texts = TextStorage.TEXTS.GetTexts(str_index);
		if (texts == null || texts.Length == 0)
		{
			texts = new string[1] { str_index.ToString() };
		}
		VALUES_ARRAY_PAIR value = new VALUES_ARRAY_PAIR(texts, (from x in RAE.RSGlobal.DecimalArray(0, texts.Length)
			select (x)).ToArray());
		ValuesDictionary[prop] = value;
	}

	public static string DecodeValue(string prop, int value)
	{
		if (!ValuesDictionary.ContainsKey(prop))
		{
			int num = value;
			string text = TextStorage.TEXTS._GetText(10, 3, null);
			string text2 = " ";
			return string.Concat(num + text2, text);
		}
		VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = ValuesDictionary[prop];
		int num2 = 0;
		if (0 < (nint)vALUES_ARRAY_PAIR.realvalues.LongLength)
		{
			do
			{
				decimal num3 = value;
				if (!(vALUES_ARRAY_PAIR.realvalues[num2] == num3))
				{
					num2++;
					continue;
				}
				return vALUES_ARRAY_PAIR.decodedvalues[num2];
			}
			while (num2 < (nint)vALUES_ARRAY_PAIR.realvalues.LongLength);
		}
		decimal num4 = -1m;
		decimal[] realvalues = vALUES_ARRAY_PAIR.realvalues;
		if (realvalues[(nint)realvalues.LongLength - 1] != num4)
		{
			int num5 = value;
			string text3 = TextStorage.TEXTS._GetText(10, 0, null);
			string text4 = " ";
			return string.Concat(num5 + text4, text3);
		}
		string[] decodedvalues = vALUES_ARRAY_PAIR.decodedvalues;
		return decodedvalues[(nint)decodedvalues.LongLength - 1];
	}
}
