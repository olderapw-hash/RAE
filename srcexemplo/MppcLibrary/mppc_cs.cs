using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MppcLibrary;

public class mppc_cs
{
	private const int DECOMP_ERROR = -1;

	private const int MPPE_HIST_LEN = 8192;

	public static uint compressBound(uint sourcelen)
	{
		return sourcelen * 9 / 8 + 1 + 2 + 3;
	}

	public static int compress(byte[] dest, ref int destLen, byte[] source, int sourceLen)
	{
		int num = mppc_compress(source, dest, sourceLen, destLen);
		if (num > 0 && num <= destLen)
		{
			destLen = num;
			return 0;
		}
		return -1;
	}

	public unsafe static int uncompress(byte* dest, int* destLen, byte* source, int sourceLen)
	{
		int num = mppc_decompress(source, dest, sourceLen, *destLen);
		if (num > 0 && num <= *destLen)
		{
			*destLen = num;
			return 0;
		}
		return -1;
	}

	public static int compress2(byte[] dest, ref int destLen, byte[] source, int sourceLen)
	{
		int num = destLen;
		destLen = 0;
		uint num2 = 0u;
		uint num3 = 0u;
		while (sourceLen > 0 && num > 2)
		{
			int num4 = ((sourceLen > 8192) ? 8192 : sourceLen);
			int num5 = mppc_compress(source, dest, num4, num - 2, num2, num3 + 2);
			if (num5 > 0 && num5 < num4 && num5 <= num - 2)
			{
				BitConverter.GetBytes((ushort)(num5 | 0x8000)).CopyTo(dest, num3);
			}
			else
			{
				if (num4 <= 0 || num4 > num - 2)
				{
					return -1;
				}
				num5 = num4;
				Array.Copy(source, num2, dest, num3 + 2, num5);
				BitConverter.GetBytes((ushort)num5).CopyTo(dest, num3);
			}
			num2 += (uint)num4;
			sourceLen -= num4;
			num3 += (uint)(num5 + 2);
			num -= num5 + 2;
			destLen += num5 + 2;
		}
		if (sourceLen != 0)
		{
			return -1;
		}
		return 0;
	}

	public unsafe static int uncompress2(byte* dest, int* destLen, byte* source, int sourceLen)
	{
		int num = *destLen;
		*destLen = 0;
		while (sourceLen > 2 && num > 0)
		{
			int num2 = *(ushort*)source & 0x7FFF;
			if (num2 <= 0 || num2 + 2 > sourceLen || num2 > 8192)
			{
				return -1;
			}
			int num3;
			if ((*(ushort*)source & 0x8000) != 0)
			{
				num3 = mppc_decompress(source + 2, dest, num2, num);
				if (num3 <= 0 || num3 > num || num3 > 8192)
				{
					return -1;
				}
			}
			else
			{
				num3 = num2;
				if (num3 > num)
				{
					return -1;
				}
				Buffer.MemoryCopy(source + 2, dest, num3, num3);
			}
			source += num2 + 2;
			sourceLen -= num2 + 2;
			dest += num3;
			num -= num3;
			*destLen += num3;
		}
		if (sourceLen != 0)
		{
			return -1;
		}
		return 0;
	}

	private static void putbits(byte[] buf, uint val, uint n, ref uint l, ref uint addr_buf)
	{
		l += n;
		BitConverter.GetBytes(byteorder_32(val << (int)(32 - l)) | buf[addr_buf]).CopyTo(buf, addr_buf);
		addr_buf += l >> 3;
		l &= 7u;
	}

	private static void putlit(byte[] buf, uint c, ref uint l, ref uint addr_buf)
	{
		if (c < 128)
		{
			putbits(buf, c, 8u, ref l, ref addr_buf);
		}
		else
		{
			putbits(buf, (c & 0x7F) | 0x100, 9u, ref l, ref addr_buf);
		}
	}

	private static void putoff(byte[] buf, uint off, ref uint l, ref uint addr_buf)
	{
		if (off < 64)
		{
			putbits(buf, 0x3C0 | off, 10u, ref l, ref addr_buf);
		}
		else if (off < 320)
		{
			putbits(buf, 0xE00 | (off - 64), 12u, ref l, ref addr_buf);
		}
		else
		{
			putbits(buf, 0xC000 | (off - 320), 16u, ref l, ref addr_buf);
		}
	}

	private static int mppc_compress(byte[] ibuf, byte[] obuf, int isize, int osize, uint ptr_ibuf = 0u, uint ptr_obuf = 0u)
	{
		Dictionary<ushort, int> dictionary = new Dictionary<ushort, int>();
		uint num = ptr_obuf;
		uint num2 = ptr_ibuf;
		uint num3 = (uint)(ptr_ibuf + isize);
		uint num4 = ptr_ibuf;
		obuf[ptr_obuf] = 0;
		uint l = 0u;
		while (num3 - num4 > 2)
		{
			ushort key = BitConverter.ToUInt16(ibuf, (int)num4);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, -1);
			}
			int num5 = dictionary[key];
			dictionary[key] = (int)num4;
			if (num5 < num2)
			{
				putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
				num4 = ptr_ibuf;
				continue;
			}
			if (num5 >= num4)
			{
				putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
				num4 = ptr_ibuf;
				continue;
			}
			if (BitConverter.ToUInt16(ibuf, num5) != BitConverter.ToUInt16(ibuf, (int)num4++))
			{
				putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
				continue;
			}
			if (ibuf[num5 += 2] != ibuf[++num4])
			{
				putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
				num4 = ptr_ibuf;
				continue;
			}
			num5++;
			for (num4++; num4 < num3 && ibuf[num5] == ibuf[num4]; num4++)
			{
				num5++;
			}
			uint num6 = num4 - ptr_ibuf;
			ptr_ibuf = num4;
			putoff(obuf, (uint)(num4 - num5), ref l, ref ptr_obuf);
			if (num6 < 4)
			{
				putbits(obuf, 0u, 1u, ref l, ref ptr_obuf);
			}
			else if (num6 < 8)
			{
				putbits(obuf, 8 | (num6 & 3), 4u, ref l, ref ptr_obuf);
			}
			else if (num6 < 16)
			{
				putbits(obuf, 0x30 | (num6 & 7), 6u, ref l, ref ptr_obuf);
			}
			else if (num6 < 32)
			{
				putbits(obuf, 0xE0 | (num6 & 0xF), 8u, ref l, ref ptr_obuf);
			}
			else if (num6 < 64)
			{
				putbits(obuf, 0x3C0 | (num6 & 0x1F), 10u, ref l, ref ptr_obuf);
			}
			else if (num6 < 128)
			{
				putbits(obuf, 0xF80 | (num6 & 0x3F), 12u, ref l, ref ptr_obuf);
			}
			else if (num6 < 256)
			{
				putbits(obuf, 0x3F00 | (num6 & 0x7F), 14u, ref l, ref ptr_obuf);
			}
			else if (num6 < 512)
			{
				putbits(obuf, 0xFE00 | (num6 & 0xFF), 16u, ref l, ref ptr_obuf);
			}
			else if (num6 < 1024)
			{
				putbits(obuf, 0x3FC00 | (num6 & 0x1FF), 18u, ref l, ref ptr_obuf);
			}
			else if (num6 < 2048)
			{
				putbits(obuf, 0xFF800 | (num6 & 0x3FF), 20u, ref l, ref ptr_obuf);
			}
			else if (num6 < 4096)
			{
				putbits(obuf, 0x3FF000 | (num6 & 0x7FF), 22u, ref l, ref ptr_obuf);
			}
			else if (num6 < 8192)
			{
				putbits(obuf, 0xFFE000 | (num6 & 0xFFF), 24u, ref l, ref ptr_obuf);
			}
		}
		switch (num3 - num4)
		{
		case 2u:
			putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
			putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
			break;
		case 1u:
			putlit(obuf, ibuf[ptr_ibuf++], ref l, ref ptr_obuf);
			break;
		}
		if (l != 0)
		{
			putbits(obuf, 0u, 8 - l, ref l, ref ptr_obuf);
		}
		return (int)(ptr_obuf - num);
	}

	private static void passbits(uint n, ref uint l, ref uint blen)
	{
		l += n;
		blen += n;
	}

	private unsafe static uint fetch(ref byte* buf, ref uint l)
	{
		buf += l >> 3;
		l &= 7u;
		return byteorder_32(*(uint*)buf) << (int)l;
	}

	private unsafe static void lamecopy(byte* dst, byte* src, uint len)
	{
		if (dst - src > 3)
		{
			while (len > 3)
			{
				*(int*)dst = *(int*)src;
				dst += 4;
				src += 4;
				len -= 4;
			}
		}
		while (len-- != 0)
		{
			*(dst++) = *(src++);
		}
	}

	private unsafe static int mppc_decompress(byte* ibuf, byte* obuf, int isize, int osize)
	{
		if (isize > 9217)
		{
			return -1;
		}
		byte* ptr = (byte*)(void*)Marshal.AllocHGlobal(16384);
		memcpy(ptr, ibuf, isize);
		ibuf = ptr;
		byte* ptr2 = obuf;
		byte* ptr3 = obuf + osize;
		uint num = (uint)(isize * 8);
		uint l = 0u;
		uint blen = 7u;
		while (num > blen)
		{
			uint num2 = fetch(ref ibuf, ref l);
			if (num2 < 2147483648u)
			{
				if (obuf >= ptr3)
				{
					Marshal.FreeHGlobal((IntPtr)ptr);
					return -1;
				}
				*(obuf++) = (byte)(num2 >> 24);
				passbits(8u, ref l, ref blen);
				continue;
			}
			if (num2 < 3221225472u)
			{
				if (obuf >= ptr3)
				{
					Marshal.FreeHGlobal((IntPtr)ptr);
					return -1;
				}
				*(obuf++) = (byte)(((num2 >> 23) | 0x80) & 0xFF);
				passbits(9u, ref l, ref blen);
				continue;
			}
			uint num3;
			uint num4;
			if (num2 >= 4026531840u)
			{
				num3 = (num2 >> 22) & 0x3F;
				num2 <<= 10;
				if (num2 < 2147483648u)
				{
					num4 = 3u;
					passbits(11u, ref l, ref blen);
				}
				else if (num2 < 3221225472u)
				{
					num4 = 4 | ((num2 >> 28) & 3);
					passbits(14u, ref l, ref blen);
				}
				else if (num2 < 3758096384u)
				{
					num4 = 8 | ((num2 >> 26) & 7);
					passbits(16u, ref l, ref blen);
				}
				else if (num2 < 4026531840u)
				{
					num4 = 0x10 | ((num2 >> 24) & 0xF);
					passbits(18u, ref l, ref blen);
				}
				else if (num2 < 4160749568u)
				{
					num4 = 0x20 | ((num2 >> 22) & 0x1F);
					passbits(20u, ref l, ref blen);
				}
				else if (num2 < 4227858432u)
				{
					num4 = 0x40 | ((num2 >> 20) & 0x3F);
					passbits(22u, ref l, ref blen);
				}
				else if (num2 < 4261412864u)
				{
					num4 = 0x80 | ((num2 >> 18) & 0x7F);
					passbits(24u, ref l, ref blen);
				}
				else
				{
					passbits(10u, ref l, ref blen);
					num2 = fetch(ref ibuf, ref l);
					if (num2 < 4278190080u)
					{
						num4 = 0x100 | ((num2 >> 16) & 0xFF);
						passbits(16u, ref l, ref blen);
					}
					else if (num2 < 4286578688u)
					{
						num4 = 0x200 | ((num2 >> 14) & 0x1FF);
						passbits(18u, ref l, ref blen);
					}
					else if (num2 < 4290772992u)
					{
						num4 = 0x400 | ((num2 >> 12) & 0x3FF);
						passbits(20u, ref l, ref blen);
					}
					else if (num2 < 4292870144u)
					{
						num4 = 0x800 | ((num2 >> 10) & 0x7FF);
						passbits(22u, ref l, ref blen);
					}
					else
					{
						if (num2 >= 4293918720u)
						{
							Marshal.FreeHGlobal((IntPtr)ptr);
							return -1;
						}
						num4 = 0x1000 | ((num2 >> 8) & 0xFFF);
						passbits(24u, ref l, ref blen);
					}
				}
			}
			else if (num2 >= 3758096384u)
			{
				num3 = ((num2 >> 20) & 0xFF) + 64;
				num2 <<= 12;
				if (num2 < 2147483648u)
				{
					num4 = 3u;
					passbits(13u, ref l, ref blen);
				}
				else if (num2 < 3221225472u)
				{
					num4 = 4 | ((num2 >> 28) & 3);
					passbits(16u, ref l, ref blen);
				}
				else if (num2 < 3758096384u)
				{
					num4 = 8 | ((num2 >> 26) & 7);
					passbits(18u, ref l, ref blen);
				}
				else if (num2 < 4026531840u)
				{
					num4 = 0x10 | ((num2 >> 24) & 0xF);
					passbits(20u, ref l, ref blen);
				}
				else if (num2 < 4160749568u)
				{
					num4 = 0x20 | ((num2 >> 22) & 0x1F);
					passbits(22u, ref l, ref blen);
				}
				else if (num2 < 4227858432u)
				{
					num4 = 0x40 | ((num2 >> 20) & 0x3F);
					passbits(24u, ref l, ref blen);
				}
				else
				{
					passbits(12u, ref l, ref blen);
					num2 = fetch(ref ibuf, ref l);
					if (num2 < 4261412864u)
					{
						num4 = 0x80 | ((num2 >> 18) & 0x7F);
						passbits(14u, ref l, ref blen);
					}
					else if (num2 < 4278190080u)
					{
						num4 = 0x100 | ((num2 >> 16) & 0xFF);
						passbits(16u, ref l, ref blen);
					}
					else if (num2 < 4286578688u)
					{
						num4 = 0x200 | ((num2 >> 14) & 0x1FF);
						passbits(18u, ref l, ref blen);
					}
					else if (num2 < 4290772992u)
					{
						num4 = 0x400 | ((num2 >> 12) & 0x3FF);
						passbits(20u, ref l, ref blen);
					}
					else if (num2 < 4292870144u)
					{
						num4 = 0x800 | ((num2 >> 10) & 0x7FF);
						passbits(22u, ref l, ref blen);
					}
					else
					{
						if (num2 >= 4293918720u)
						{
							Marshal.FreeHGlobal((IntPtr)ptr);
							return -1;
						}
						num4 = 0x1000 | ((num2 >> 8) & 0xFFF);
						passbits(24u, ref l, ref blen);
					}
				}
			}
			else
			{
				num3 = ((num2 >> 16) & 0x1FFF) + 320;
				num2 <<= 16;
				if (num2 < 2147483648u)
				{
					num4 = 3u;
					passbits(17u, ref l, ref blen);
				}
				else if (num2 < 3221225472u)
				{
					num4 = 4 | ((num2 >> 28) & 3);
					passbits(20u, ref l, ref blen);
				}
				else if (num2 < 3758096384u)
				{
					num4 = 8 | ((num2 >> 26) & 7);
					passbits(22u, ref l, ref blen);
				}
				else if (num2 < 4026531840u)
				{
					num4 = 0x10 | ((num2 >> 24) & 0xF);
					passbits(24u, ref l, ref blen);
				}
				else
				{
					passbits(16u, ref l, ref blen);
					num2 = fetch(ref ibuf, ref l);
					if (num2 < 4160749568u)
					{
						num4 = 0x20 | ((num2 >> 22) & 0x1F);
						passbits(10u, ref l, ref blen);
					}
					else if (num2 < 4227858432u)
					{
						num4 = 0x40 | ((num2 >> 20) & 0x3F);
						passbits(12u, ref l, ref blen);
					}
					else if (num2 < 4261412864u)
					{
						num4 = 0x80 | ((num2 >> 18) & 0x7F);
						passbits(14u, ref l, ref blen);
					}
					else if (num2 < 4278190080u)
					{
						num4 = 0x100 | ((num2 >> 16) & 0xFF);
						passbits(16u, ref l, ref blen);
					}
					else if (num2 < 4286578688u)
					{
						num4 = 0x200 | ((num2 >> 14) & 0x1FF);
						passbits(18u, ref l, ref blen);
					}
					else if (num2 < 4290772992u)
					{
						num4 = 0x400 | ((num2 >> 12) & 0x3FF);
						passbits(20u, ref l, ref blen);
					}
					else if (num2 < 4292870144u)
					{
						num4 = 0x800 | ((num2 >> 10) & 0x7FF);
						passbits(22u, ref l, ref blen);
					}
					else
					{
						if (num2 >= 4293918720u)
						{
							Marshal.FreeHGlobal((IntPtr)ptr);
							return -1;
						}
						num4 = 0x1000 | ((num2 >> 8) & 0xFFF);
						passbits(24u, ref l, ref blen);
					}
				}
			}
			if (obuf - num3 < ptr2 || obuf + num4 > ptr3)
			{
				Marshal.FreeHGlobal((IntPtr)ptr);
				return -1;
			}
			lamecopy(obuf, obuf - num3, num4);
			obuf += num4;
		}
		Marshal.FreeHGlobal((IntPtr)ptr);
		return (int)(obuf - ptr2);
	}

	private static uint byteorder_32(uint x)
	{
		return ((x & 0xFF) << 24) + (((x >> 8) & 0xFF) << 16) + (((x >> 16) & 0xFF) << 8) + ((x >> 24) & 0xFF);
	}

	private unsafe static void memcpy(void* dst, void* src, int count)
	{
		byte[] array = new byte[4096];
		byte* ptr = (byte*)dst;
		byte* ptr2 = (byte*)src;
		int num = 0;
		while (num < count)
		{
			int num2 = count - num;
			if (num2 > 4096)
			{
				num2 = 4096;
			}
			Marshal.Copy(new IntPtr(ptr2), array, 0, num2);
			Marshal.Copy(array, 0, new IntPtr(ptr), num2);
			num += num2;
			ptr += num2;
			ptr2 += num2;
		}
	}
}
