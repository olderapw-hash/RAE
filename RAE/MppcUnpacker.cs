using System;
using System.Collections.Generic;

namespace RAE;

public class MppcUnpacker
{
	private int code1;

	private int code2;

	private int code3;

	private int code4;

	private byte packedOffset;

	private readonly List<byte> packedBytes;

	private readonly List<byte> unpackedBytes;

	private List<byte> unpackedChunk;

	public static byte[] Decompress(byte[] compressedBytes)
	{
		return new MppcUnpacker().Unpack(compressedBytes);
	}

	public MppcUnpacker()
	{
		code3 = 0;
		code4 = 0;
		packedBytes = new List<byte>();
		unpackedChunk = new List<byte>();
		unpackedBytes = new List<byte>(8192);
	}

	public void Unpack(byte packedByte, List<byte> unpackedChunk)
	{
		packedBytes.Add(packedByte);
		if (unpackedBytes.Count >= 10240)
		{
			unpackedBytes.RemoveRange(0, 2048);
		}
		while (true)
		{
			if (code3 == 0)
			{
				if (!HasBits(4))
				{
					break;
				}
				if (GetPackedBits(1) == 0)
				{
					code1 = 1;
					code3 = 1;
				}
				else if (GetPackedBits(1) == 0)
				{
					code1 = 2;
					code3 = 1;
				}
				else if (GetPackedBits(1) == 0)
				{
					code1 = 3;
					code3 = 1;
				}
				else if (GetPackedBits(1) == 0)
				{
					code1 = 4;
					code3 = 1;
				}
				else
				{
					code1 = 5;
					code3 = 1;
				}
			}
			else if (code3 == 1)
			{
				if (code1 == 1)
				{
					if (!HasBits(7))
					{
						break;
					}
					byte item = (byte)GetPackedBits(7);
					unpackedChunk.Add(item);
					unpackedBytes.Add(item);
					code3 = 0;
				}
				else if (code1 == 2)
				{
					if (!HasBits(7))
					{
						break;
					}
					byte item2 = (byte)(GetPackedBits(7) | 0x80);
					unpackedChunk.Add(item2);
					unpackedBytes.Add(item2);
					code3 = 0;
				}
				else if (code1 == 3)
				{
					if (!HasBits(13))
					{
						break;
					}
					code4 = (int)(GetPackedBits(13) + 320);
					code3 = 2;
				}
				else if (code1 == 4)
				{
					if (!HasBits(8))
					{
						break;
					}
					code4 = (int)(GetPackedBits(8) + 64);
					code3 = 2;
				}
				else if (code1 == 5)
				{
					if (!HasBits(6))
					{
						break;
					}
					code4 = (int)GetPackedBits(6);
					code3 = 2;
				}
			}
			else if (code3 == 2)
			{
				if (code4 == 0)
				{
					if (packedOffset != 0)
					{
						packedOffset = 0;
						packedBytes.RemoveAt(0);
					}
					code3 = 0;
				}
				else
				{
					code2 = 0;
					code3 = 3;
				}
			}
			else if (code3 == 3)
			{
				if (!HasBits(1))
				{
					break;
				}
				if (GetPackedBits(1) == 0)
				{
					code3 = 4;
				}
				else
				{
					code2++;
				}
			}
			else
			{
				if (code3 != 4)
				{
					continue;
				}
				int size;
				if (code2 == 0)
				{
					size = 3;
				}
				else
				{
					int num = code2 + 1;
					if (!HasBits(num))
					{
						break;
					}
					size = (int)GetPackedBits(num) + (1 << num);
				}
				Copy(code4, size, ref unpackedChunk);
				code3 = 0;
			}
		}
	}

	public byte[] Unpack(byte packetByte)
	{
		unpackedChunk.Clear();
		Unpack(packetByte, unpackedChunk);
		return unpackedChunk.ToArray();
	}

	public byte[] Unpack(byte[] compressedBytes)
	{
		return Unpack(compressedBytes, 0, compressedBytes.Length);
	}

	public byte[] Unpack(byte[] compressedBytes, int offset, int count)
	{
		unpackedChunk.Clear();
		for (int i = 0; i < count; i++)
		{
			Unpack(compressedBytes[offset + i], unpackedChunk);
		}
		return unpackedChunk.ToArray();
	}

	private void Copy(int shift, int size, ref List<byte> unpackedChunkData)
	{
		for (int i = 0; i < size; i++)
		{
			int num = unpackedBytes.Count - shift;
			if (num < 0)
			{
				break;
			}
			byte item = unpackedBytes[num];
			unpackedBytes.Add(item);
			unpackedChunkData.Add(item);
		}
	}

	private uint GetPackedBits(int bitCount)
	{
		if (bitCount > 16)
		{
			return 0u;
		}
		if (!HasBits(bitCount))
		{
			throw new Exception("Unpack bit stream overflow");
		}
		int num = (bitCount + packedOffset + 7) / 8;
		uint num2 = 0u;
		for (int i = 0; i < num; i++)
		{
			num2 |= (uint)(packedBytes[i] << 24 - i * 8);
		}
		num2 <<= (int)packedOffset;
		num2 >>= 32 - bitCount;
		packedOffset += (byte)bitCount;
		int num3 = packedOffset / 8;
		if (num3 != 0)
		{
			packedBytes.RemoveRange(0, num3);
		}
		packedOffset %= 8;
		return num2;
	}

	private bool HasBits(int count)
	{
		return packedBytes.Count * 8 - packedOffset >= count;
	}
}
