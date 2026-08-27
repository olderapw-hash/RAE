using System;
using System.Runtime.InteropServices;
using System.Text;
using RAE;

namespace RSGlobal;

public class RSCrypt
{
	public bool IS_LICENSE_KEY;

	public bool IS_ACT_KEY;

	public static RSCrypt STATIC_CRYPTER = new RSCrypt(bGenerateKey: false);

	public string Key;

	public byte[] key;

	private static int TRASH_MAX_LEN = 36;

	private static int STATIC_KEYS_COUNT = 3;

	private int static_key_index;

	private int trash_len;

	public static string GetProtectedString(string str_base64)
	{
		byte[] input = Convert.FromBase64String(str_base64);
		return STATIC2().DecryptString(input);
	}

	public static string ProtectString(string str)
	{
		RSCrypt rSCrypt = STATIC2();
		byte[] inArray = rSCrypt.EncryptBytes(Encoding.UTF8.GetBytes(str), bBase64: true);
		GC.KeepAlive(rSCrypt);
		return Convert.ToBase64String(inArray);
	}

	public static byte[] GetS3()
	{
		byte[] array = new byte[31];
		RAE.RSGlobal.Static3();
		int num = 0;
		do
		{
			array[num] = RAE.RSGlobal.STATIC_LICENSE_KEY[num];
			RAE.RSGlobal.STATIC_LICENSE_KEY[num] = 0;
			num++;
		}
		while (num < 31);
		RAE.RSGlobal.STATIC_LICENSE_KEY = null;
		return array;
	}

	public static RSCrypt STATIC1()
	{
		byte[] lICENSE_FILE_KEY = RAE.RSGlobal.LICENSE_FILE_KEY;
		if (lICENSE_FILE_KEY == null || lICENSE_FILE_KEY.Length < 6)
		{
			lICENSE_FILE_KEY = Encoding.ASCII.GetBytes(new string(RAE.RSGlobal.SETTINGS_CONST));
			RAE.RSGlobal.LICENSE_FILE_KEY = lICENSE_FILE_KEY;
		}
		char[] array = new char[lICENSE_FILE_KEY.Length];
		for (int i = 0; i < lICENSE_FILE_KEY.Length; i++)
		{
			array[i] = (char)lICENSE_FILE_KEY[i];
		}
		STATIC_CRYPTER.SetKey(new string(array));
		return STATIC_CRYPTER;
	}

	public static RSCrypt STATIC2()
	{
		byte[] pROTECTED_STRINGS_KEY = RAE.RSGlobal.PROTECTED_STRINGS_KEY;
		if (pROTECTED_STRINGS_KEY == null || pROTECTED_STRINGS_KEY.Length < 6)
		{
			pROTECTED_STRINGS_KEY = Encoding.ASCII.GetBytes(new string(RAE.RSGlobal.SETTINGS_CONST));
			RAE.RSGlobal.PROTECTED_STRINGS_KEY = pROTECTED_STRINGS_KEY;
		}
		char[] array = new char[pROTECTED_STRINGS_KEY.Length];
		for (int i = 0; i < pROTECTED_STRINGS_KEY.Length; i++)
		{
			array[i] = (char)pROTECTED_STRINGS_KEY[i];
		}
		STATIC_CRYPTER.SetKey(new string(array));
		return STATIC_CRYPTER;
	}

	public static string GetActKey(string Username)
	{
		STATIC_CRYPTER.IS_ACT_KEY = true;
		byte[] aCTKEY_KEY = RAE.RSGlobal.ACTKEY_KEY;
		if (aCTKEY_KEY == null || aCTKEY_KEY.Length < 6)
		{
			aCTKEY_KEY = Encoding.ASCII.GetBytes(new string(RAE.RSGlobal.SETTINGS_CONST));
			RAE.RSGlobal.ACTKEY_KEY = aCTKEY_KEY;
		}
		char[] array = new char[aCTKEY_KEY.Length];
		for (int i = 0; i < aCTKEY_KEY.Length; i++)
		{
			array[i] = (char)aCTKEY_KEY[i];
		}
		STATIC_CRYPTER.SetKey(new string(array));
		string result = RSMD5.Encode(STATIC_CRYPTER.EncryptString(RSMD5.Encode(Username)));
		STATIC_CRYPTER.IS_ACT_KEY = false;
		return result;
	}

	public RSCrypt(byte[] key)
	{
		SetKey(key);
	}

	public RSCrypt([MarshalAs(UnmanagedType.U1)] bool bGenerateKey)
	{
		if (bGenerateKey)
		{
			GenerateNewKey(40, 60);
		}
	}

	public void SetKey(byte[] key)
	{
		this.key = key;
		Key = Encoding.UTF8.GetString(key);
		int num = key[0];
		static_key_index = num % STATIC_KEYS_COUNT;
		if (IS_ACT_KEY)
		{
			trash_len = 0;
			return;
		}
		int num2 = (int)((nint)key.LongLength * 3);
		trash_len = num2 % TRASH_MAX_LEN;
	}

	public void SetKey(string Key)
	{
		if (this.Key != Key)
		{
			this.Key = Key;
			if (string.IsNullOrEmpty(Key))
			{
				key = null;
			}
			else
			{
				SetKey(Encoding.UTF8.GetBytes(Key));
			}
		}
		GC.KeepAlive(this);
	}

	public string GenerateNewKey(int min_len, int max_len)
	{
		byte[] array = (key = new byte[RND.GenerateRnd(min_len, max_len)]);
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				int num2 = RND.GenerateRnd(0, 255);
				num++;
			}
			while (num < (nint)key.LongLength);
		}
		byte[] bytes = key;
		Key = Encoding.UTF8.GetString(bytes);
		int num3 = key[0];
		static_key_index = num3 % STATIC_KEYS_COUNT;
		if ((trash_len = (int)((nint)key.LongLength * 3 % TRASH_MAX_LEN)) > 0)
		{
			return Key;
		}
		return GenerateNewKey(40, 60);
	}

	public string GenerateNewKey()
	{
		return GenerateNewKey(40, 60);
	}

	public byte[] EncryptString(string Input, [MarshalAs(UnmanagedType.U1)] bool bBase64)
	{
		byte[] result = EncryptBytes(Encoding.UTF8.GetBytes(Input), bBase64);
		GC.KeepAlive(this);
		return result;
	}

	public string EncryptString(string Input)
	{
		byte[] bytes = EncryptBytes(Encoding.UTF8.GetBytes(Input), bBase64: true);
		string result = Encoding.UTF8.GetString(bytes);
		GC.KeepAlive(this);
		return result;
	}

	public byte[] EncryptBytes(byte[] input, [MarshalAs(UnmanagedType.U1)] bool bBase64)
	{
		if (bBase64)
		{
			string s = Convert.ToBase64String(input);
			input = Encoding.UTF8.GetBytes(s);
		}
		if (key == null)
		{
			GenerateNewKey(40, 60);
		}
		int num = input.Length;
		byte[] array = new byte[trash_len + num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				byte byte_ = input[num2];
				byte[] array2 = key;
				int num3 = array2.Length;
				byte byte_2 = array2[num3 - num2 % (num3 - 1) - 2];
				array[num2] = RAE.RSGlobal.CryptChar(byte_, byte_2, static_key_index);
				num2++;
			}
			while (num2 < (nint)input.LongLength);
		}
		int num4 = input.Length;
		if (num4 < (nint)array.LongLength)
		{
			do
			{
				byte b = (byte)RND.GenerateRnd(54, 127);
				array[num4] = b;
				num4++;
			}
			while (num4 < (nint)array.LongLength);
		}
		GC.KeepAlive(this);
		return array;
	}

	public string DecryptString(byte[] input)
	{
		byte[] bytes = DecryptBytes(input, bBase64: true);
		string result = Encoding.UTF8.GetString(bytes);
		GC.KeepAlive(this);
		return result;
	}

	public string DecryptString(string Input)
	{
		byte[] bytes = DecryptBytes(Encoding.UTF8.GetBytes(Input), bBase64: true);
		string result = Encoding.UTF8.GetString(bytes);
		GC.KeepAlive(this);
		return result;
	}

	public byte[] DecryptBytes(byte[] input, [MarshalAs(UnmanagedType.U1)] bool bBase64)
	{
		byte[] array = key;
		if (array != null && (nint)array.LongLength >= 6)
		{
			int num = (int)((nint)input.LongLength - trash_len);
			if (num < 1)
			{
				return input;
			}
			byte[] array2 = new byte[num];
			int num2 = 0;
			if (0 < (nint)array2.LongLength)
			{
				do
				{
					byte byte_ = input[num2];
					byte[] array3 = key;
					int num3 = array3.Length;
					byte byte_2 = array3[num3 - num2 % (num3 - 1) - 2];
					array2[num2] = RAE.RSGlobal.CryptChar(byte_, byte_2, static_key_index);
					num2++;
				}
				while (num2 < (nint)array2.LongLength);
			}
			if (IS_LICENSE_KEY)
			{
				int num4 = 0;
				if (0 < (nint)array2.LongLength)
				{
					do
					{
						byte b = array2[num4];
						byte b2 = ((num4 >= 6) ? array2[num4 - 6] : key[num4]);
						array2[num4] = (byte)(b2 ^ b);
						num4++;
					}
					while (num4 < (nint)array2.LongLength);
				}
			}
			if (bBase64)
			{
				try
				{
					array2 = Convert.FromBase64String(Encoding.UTF8.GetString(array2));
				}
				catch (Exception)
				{
				}
			}
			GC.KeepAlive(this);
			return array2;
		}
		return input;
	}
}
