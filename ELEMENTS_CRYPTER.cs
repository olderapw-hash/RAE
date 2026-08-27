using System;
using System.Runtime.CompilerServices;
using RSGlobal;

public class ELEMENTS_CRYPTER
{
	public byte[] key;

	private int key_len;

	private int char_index;

	public ELEMENTS_CRYPTER(byte[] key)
	{
		this.key = key;
		Reset();
	}

	public ELEMENTS_CRYPTER()
	{
		GenerateKey();
	}

	public void GenerateKey()
	{
		int num = (key_len = RND.GenerateRnd(40, 80));
		key = new byte[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				byte b = (byte)RND.GenerateRnd(0, 50);
				key[num2] = b;
				num2++;
			}
			while (num2 < key_len);
		}
	}

	public void Reset()
	{
		key_len = key.Length;
		char_index = 0;
	}

	public float EncryptValue(float value)
	{
		int num = char_index;
		Unsafe.As<float, sbyte>(ref Unsafe.AddByteOffset(ref value, new IntPtr(3))) = (sbyte)(key[num] ^ Unsafe.As<float, byte>(ref Unsafe.AddByteOffset(ref value, new IntPtr(3))));
		if ((char_index = num + 1) == key_len)
		{
			char_index = 0;
		}
		return value;
	}

	public float DecodeValue(float value)
	{
		int num = char_index;
		Unsafe.As<float, sbyte>(ref Unsafe.AddByteOffset(ref value, new IntPtr(3))) = (sbyte)(key[num] ^ Unsafe.As<float, byte>(ref Unsafe.AddByteOffset(ref value, new IntPtr(3))));
		if ((char_index = num + 1) == key_len)
		{
			char_index = 0;
		}
		return value;
	}
}
