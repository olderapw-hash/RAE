using System;
using System.Collections.Generic;
using RAE;
using RSGlobal;

public class ELEMENTS_DECODED_VALUES
{
	private Dictionary<int, VALUES_ARRAY_PAIR> ValuesDictionary;

	public static CommonStorage CStorage;

	public ELEMENTS_DECODED_VALUES()
	{
		ValuesDictionary = new Dictionary<int, VALUES_ARRAY_PAIR>();
	}

	public void AddValues(int ftype, string[] decodedvalues, decimal[] realvalues)
	{
		if (ValuesDictionary.ContainsKey(ftype))
		{
			GC.KeepAlive(this);
			return;
		}
		VALUES_ARRAY_PAIR value = new VALUES_ARRAY_PAIR(decodedvalues, realvalues);
		ValuesDictionary.Add(ftype, value);
		GC.KeepAlive(this);
	}

	public void AddValues(int ftype, string[] decodedvalues, params ulong[] realvalues)
	{
		int num = realvalues.Length;
		decimal[] array = new decimal[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				decimal num3 = realvalues[num2];
				array[num2] = num3;
				num2++;
			}
			while (num2 < (nint)realvalues.LongLength);
		}
		AddValues(ftype, decodedvalues, array);
	}

	public void AddValues(int ftype, string[] decodedvalues)
	{
		AddValues(ftype, decodedvalues, RAE.RSGlobal.DecimalArray(0, (int)((nint)decodedvalues.LongLength - 1)));
		GC.KeepAlive(this);
	}

	public void AddValues(FIELDTYPE ftype, string[] decodedvalues, params ulong[] realvalues)
	{
		AddValues((int)ftype, decodedvalues, realvalues);
	}

	public void AddValues(FIELDTYPE ftype, string[] decodedvalues, decimal[] realvalues)
	{
		AddValues((int)ftype, decodedvalues, realvalues);
	}

	public void AddValues(FIELDTYPE ftype, string[] decodedvalues)
	{
		AddValues((int)ftype, decodedvalues, RAE.RSGlobal.DecimalArray(0, (int)((nint)decodedvalues.LongLength - 1)));
		GC.KeepAlive(this);
	}

	public void AddValues(int str_id)
	{
		if (ValuesDictionary.ContainsKey(str_id))
		{
			GC.KeepAlive(this);
			return;
		}
		if (!CommonStorage.Texts.Texts.ContainsKey(str_id))
		{
			GC.KeepAlive(this);
			return;
		}
		string[] texts = CommonStorage.Texts.GetTexts(str_id);
		VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = new VALUES_ARRAY_PAIR(texts.Length);
		int num = 0;
		if (0 < (nint)texts.LongLength)
		{
			do
			{
				string text = texts[num];
				decimal num2 = num;
				if (text.Contains("="))
				{
					string[] array = text.Split('=');
					text = array[0];
					num2 = decimal.Parse(array[1].Trim());
				}
				vALUES_ARRAY_PAIR.decodedvalues[num] = text;
				vALUES_ARRAY_PAIR.realvalues[num] = num2;
				num++;
			}
			while (num < (nint)texts.LongLength);
		}
		ValuesDictionary.Add(str_id, vALUES_ARRAY_PAIR);
		GC.KeepAlive(this);
	}

	public void AddValues(int str_id, VALUES_ARRAY_PAIR arrpair)
	{
		ValuesDictionary.Add(str_id, arrpair);
		GC.KeepAlive(this);
	}

	public string DecodeValue(int ftype, decimal value)
	{
		if ((ftype == 47 || ftype == 46) && value == default(decimal))
		{
			string result = TextStorage.TEXTS._GetText(10, 1, null);
			GC.KeepAlive(this);
			return result;
		}
		if (!ValuesDictionary.ContainsKey(ftype))
		{
			string result2 = TextStorage.TEXTS._GetText(10, 3, null);
			GC.KeepAlive(this);
			return result2;
		}
		VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = ValuesDictionary[ftype];
		int num = 0;
		decimal[] realvalues = vALUES_ARRAY_PAIR.realvalues;
		if (0 < (nint)realvalues.LongLength)
		{
			do
			{
				if (!(realvalues[num] == value))
				{
					num++;
					realvalues = vALUES_ARRAY_PAIR.realvalues;
					continue;
				}
				GC.KeepAlive(this);
				return vALUES_ARRAY_PAIR.decodedvalues[num];
			}
			while (num < (nint)realvalues.LongLength);
		}
		decimal num2 = -1m;
		realvalues = vALUES_ARRAY_PAIR.realvalues;
		decimal[] array = realvalues;
		if (array[(nint)array.LongLength - 1] != num2)
		{
			string text = TextStorage.TEXTS._GetText(10, 0, null);
			string text2 = ": ";
			string result3 = string.Concat(text + text2, value.ToString());
			GC.KeepAlive(this);
			return result3;
		}
		GC.KeepAlive(this);
		string[] decodedvalues = vALUES_ARRAY_PAIR.decodedvalues;
		return decodedvalues[(nint)decodedvalues.LongLength - 1];
	}

	public decimal[] GetRealValuesArray(int ftype)
	{
		if (!ValuesDictionary.ContainsKey(ftype))
		{
			decimal[] result = new decimal[1] { default(decimal) };
			GC.KeepAlive(this);
			return result;
		}
		VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = ValuesDictionary[ftype];
		GC.KeepAlive(this);
		return vALUES_ARRAY_PAIR.realvalues;
	}

	public string[] GetDecodedValuesArray(int ftype)
	{
		if (!ValuesDictionary.ContainsKey(ftype))
		{
			string[] result = new string[1] { "Type not initialized" };
			GC.KeepAlive(this);
			return result;
		}
		VALUES_ARRAY_PAIR vALUES_ARRAY_PAIR = ValuesDictionary[ftype];
		GC.KeepAlive(this);
		return vALUES_ARRAY_PAIR.decodedvalues;
	}

	public void Close()
	{
		ValuesDictionary?.Clear();
		GC.KeepAlive(this);
	}
}
