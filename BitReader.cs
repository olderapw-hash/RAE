using System;

public class BitReader
{
	public int Position;

	private byte[] source;

	public int Length => source.Length * 8;

	public BitReader(byte[] source)
	{
		this.source = source;
	}

	public int Read()
	{
		if (Position >= Length)
		{
			return -1;
		}
		int num = Position / 8;
		int num2 = Position % 8;
		Position++;
		return ((source[num] & (1 << num2)) != 0) ? 1 : 0;
	}

	public bool ReadBool()
	{
		return Read() == 1;
	}

	public int ReadInt32(int bitCount)
	{
		int num = 0;
		for (int i = 0; i < bitCount; i++)
		{
			int num2 = Read();
			if (num2 < 0)
			{
				throw new Exception("Cannot read needed count of the bits");
			}
			if (num2 == 1)
			{
				num |= 1 << i;
			}
		}
		return num;
	}

	public uint ReadUInt32(int bitCount)
	{
		uint num = 0u;
		for (int i = 0; i < bitCount; i++)
		{
			int num2 = Read();
			if (num2 < 0)
			{
				throw new Exception("Cannot read needed count of the bits");
			}
			num = (num << 1) | (uint)num2;
		}
		return num;
	}

	public bool Seek(int shift)
	{
		Position += shift;
		if (Position < 0)
		{
			Position = 0;
			return false;
		}
		if (Position >= Length)
		{
			Position = Length - 1;
			return false;
		}
		return true;
	}
}
