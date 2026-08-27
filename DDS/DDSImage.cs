using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DDS;

public class DDSImage : IDisposable
{
	private struct Colour8888
	{
		public byte red;

		public byte green;

		public byte blue;

		public byte alpha;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private struct Colour565
	{
		public ushort blue;

		public ushort green;

		public ushort red;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private struct DDSStruct
	{
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct pixelformatstruct
		{
			public uint size;

			public uint flags;

			public uint fourcc;

			public uint rgbbitcount;

			public uint rbitmask;

			public uint gbitmask;

			public uint bbitmask;

			public uint alphabitmask;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct ddscapsstruct
		{
			public uint caps1;

			public uint caps2;

			public uint caps3;

			public uint caps4;
		}

		public uint size;

		public uint flags;

		public uint height;

		public uint width;

		public uint sizeorpitch;

		public uint depth;

		public uint mipmapcount;

		public uint alphabitdepth;

		public uint[] reserved;

		public pixelformatstruct pixelformat;

		public ddscapsstruct ddscaps;

		public uint texturestage;
	}

	private enum PixelFormat
	{
		RGBA,
		RGB,
		DXT1,
		DXT2,
		DXT3,
		DXT4,
		DXT5,
		THREEDC,
		ATI1N,
		LUMINANCE,
		LUMINANCE_ALPHA,
		RXGB,
		A16B16G16R16,
		R16F,
		G16R16F,
		A16B16G16R16F,
		R32F,
		G32R32F,
		A32B32G32R32F,
		UNKNOWN
	}

	private bool m_isValid;

	private Bitmap m_bitmap;

	private const int DDSD_CAPS = 1;

	private const int DDSD_HEIGHT = 2;

	private const int DDSD_WIDTH = 4;

	private const int DDSD_PITCH = 8;

	private const int DDSD_PIXELFORMAT = 4096;

	private const int DDSD_MIPMAPCOUNT = 131072;

	private const int DDSD_LINEARSIZE = 524288;

	private const int DDSD_DEPTH = 8388608;

	private const int DDPF_ALPHAPIXELS = 1;

	private const int DDPF_FOURCC = 4;

	private const int DDPF_RGB = 64;

	private const int DDPF_LUMINANCE = 131072;

	private const int DDSCAPS_COMPLEX = 8;

	private const int DDSCAPS_TEXTURE = 4096;

	private const int DDSCAPS_MIPMAP = 4194304;

	private const int DDSCAPS2_CUBEMAP = 512;

	private const int DDSCAPS2_CUBEMAP_POSITIVEX = 1024;

	private const int DDSCAPS2_CUBEMAP_NEGATIVEX = 2048;

	private const int DDSCAPS2_CUBEMAP_POSITIVEY = 4096;

	private const int DDSCAPS2_CUBEMAP_NEGATIVEY = 8192;

	private const int DDSCAPS2_CUBEMAP_POSITIVEZ = 16384;

	private const int DDSCAPS2_CUBEMAP_NEGATIVEZ = 32768;

	private const int DDSCAPS2_VOLUME = 2097152;

	private const uint FOURCC_DXT1 = 827611204u;

	private const uint FOURCC_DXT2 = 844388420u;

	private const uint FOURCC_DXT3 = 861165636u;

	private const uint FOURCC_DXT4 = 877942852u;

	private const uint FOURCC_DXT5 = 894720068u;

	private const uint FOURCC_ATI1 = 826889281u;

	private const uint FOURCC_ATI2 = 843666497u;

	private const uint FOURCC_RXGB = 1111971922u;

	private const uint FOURCC_DOLLARNULL = 36u;

	private const uint FOURCC_oNULL = 111u;

	private const uint FOURCC_pNULL = 112u;

	private const uint FOURCC_qNULL = 113u;

	private const uint FOURCC_rNULL = 114u;

	private const uint FOURCC_sNULL = 115u;

	private const uint FOURCC_tNULL = 116u;

	public Bitmap BitmapImage => m_bitmap;

	public bool IsValid => m_isValid;

	public DDSImage(byte[] ddsImage)
	{
		if (ddsImage == null || ddsImage.Length == 0)
		{
			return;
		}
		using MemoryStream memoryStream = new MemoryStream(ddsImage.Length);
		memoryStream.Write(ddsImage, 0, ddsImage.Length);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		using BinaryReader reader = new BinaryReader(memoryStream);
		Parse(reader);
	}

	public DDSImage(Stream ddsImage)
	{
		if (ddsImage == null || !ddsImage.CanRead)
		{
			return;
		}
		using BinaryReader reader = new BinaryReader(ddsImage);
		Parse(reader);
	}

	private DDSImage(Bitmap bitmap)
	{
		m_bitmap = bitmap;
	}

	private void Parse(BinaryReader reader)
	{
		DDSStruct header = default(DDSStruct);
		PixelFormat pixelFormat = PixelFormat.UNKNOWN;
		byte[] array = null;
		if (ReadHeader(reader, ref header))
		{
			m_isValid = true;
			if (header.depth == 0)
			{
				header.depth = 1u;
			}
			uint blocksize = 0u;
			pixelFormat = GetFormat(header, ref blocksize);
			if (pixelFormat == PixelFormat.UNKNOWN)
			{
				MessageBox.Show("Unknown pixel format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				m_isValid = false;
			}
			array = ReadData(reader, header);
			if (array != null)
			{
				byte[] rawData = DecompressData(header, array, pixelFormat);
				m_bitmap = CreateBitmap((int)header.width, (int)header.height, rawData);
			}
		}
	}

	private byte[] ReadData(BinaryReader reader, DDSStruct header)
	{
		byte[] array = null;
		if ((header.flags & 0x80000) > 1)
		{
			array = reader.ReadBytes((int)header.sizeorpitch);
			_ = array.Length;
		}
		else
		{
			uint num = header.width;
			if (header.pixelformat.rgbbitcount != 0)
			{
				num = num * header.pixelformat.rgbbitcount / 8;
			}
			uint num2 = num * header.height * header.depth;
			array = new byte[num2];
			MemoryStream memoryStream = new MemoryStream((int)num2);
			for (int i = 0; i < header.depth; i++)
			{
				for (int j = 0; j < header.height; j++)
				{
					byte[] array2 = reader.ReadBytes((int)num);
					memoryStream.Write(array2, 0, array2.Length);
				}
			}
			memoryStream.Seek(0L, SeekOrigin.Begin);
			memoryStream.Read(array, 0, array.Length);
			memoryStream.Close();
		}
		return array;
	}

	private unsafe Bitmap CreateBitmap(int width, int height, byte[] rawData)
	{
		Bitmap bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
		IntPtr scan = bitmapData.Scan0;
		int num = bitmap.Width * bitmap.Height * 4;
		byte* ptr = (byte*)(void*)scan;
		for (int i = 0; i < num; i += 4)
		{
			ptr[i] = rawData[i + 2];
			ptr[i + 1] = rawData[i + 1];
			ptr[i + 2] = rawData[i];
			ptr[i + 3] = rawData[i + 3];
		}
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	private bool ReadHeader(BinaryReader reader, ref DDSStruct header)
	{
		byte[] array = reader.ReadBytes(4);
		if (array[0] != 68 || array[1] != 68 || array[2] != 83 || array[3] != 32)
		{
			return false;
		}
		header.size = reader.ReadUInt32();
		if (header.size != 124)
		{
			return false;
		}
		header.flags = reader.ReadUInt32();
		header.height = reader.ReadUInt32();
		header.width = reader.ReadUInt32();
		header.sizeorpitch = reader.ReadUInt32();
		header.depth = reader.ReadUInt32();
		header.mipmapcount = reader.ReadUInt32();
		header.alphabitdepth = reader.ReadUInt32();
		header.reserved = new uint[10];
		for (int i = 0; i < 10; i++)
		{
			header.reserved[i] = reader.ReadUInt32();
		}
		header.pixelformat.size = reader.ReadUInt32();
		header.pixelformat.flags = reader.ReadUInt32();
		header.pixelformat.fourcc = reader.ReadUInt32();
		header.pixelformat.rgbbitcount = reader.ReadUInt32();
		header.pixelformat.rbitmask = reader.ReadUInt32();
		header.pixelformat.gbitmask = reader.ReadUInt32();
		header.pixelformat.bbitmask = reader.ReadUInt32();
		header.pixelformat.alphabitmask = reader.ReadUInt32();
		header.ddscaps.caps1 = reader.ReadUInt32();
		header.ddscaps.caps2 = reader.ReadUInt32();
		header.ddscaps.caps3 = reader.ReadUInt32();
		header.ddscaps.caps4 = reader.ReadUInt32();
		header.texturestage = reader.ReadUInt32();
		return true;
	}

	private PixelFormat GetFormat(DDSStruct header, ref uint blocksize)
	{
		PixelFormat pixelFormat = PixelFormat.UNKNOWN;
		if ((header.pixelformat.flags & 4) == 4)
		{
			blocksize = (header.width + 3) / 4 * ((header.height + 3) / 4) * header.depth;
			switch (header.pixelformat.fourcc)
			{
			case 827611204u:
				pixelFormat = PixelFormat.DXT1;
				blocksize *= 8u;
				break;
			case 844388420u:
				pixelFormat = PixelFormat.DXT2;
				blocksize *= 16u;
				break;
			case 861165636u:
				pixelFormat = PixelFormat.DXT3;
				blocksize *= 16u;
				break;
			case 877942852u:
				pixelFormat = PixelFormat.DXT4;
				blocksize *= 16u;
				break;
			case 894720068u:
				pixelFormat = PixelFormat.DXT5;
				blocksize *= 16u;
				break;
			case 826889281u:
				pixelFormat = PixelFormat.ATI1N;
				blocksize *= 8u;
				break;
			case 843666497u:
				pixelFormat = PixelFormat.THREEDC;
				blocksize *= 16u;
				break;
			case 1111971922u:
				pixelFormat = PixelFormat.RXGB;
				blocksize *= 16u;
				break;
			case 36u:
				pixelFormat = PixelFormat.A16B16G16R16;
				blocksize = header.width * header.height * header.depth * 8;
				break;
			case 111u:
				pixelFormat = PixelFormat.R16F;
				blocksize = header.width * header.height * header.depth * 2;
				break;
			case 112u:
				pixelFormat = PixelFormat.G16R16F;
				blocksize = header.width * header.height * header.depth * 4;
				break;
			case 113u:
				pixelFormat = PixelFormat.A16B16G16R16F;
				blocksize = header.width * header.height * header.depth * 8;
				break;
			case 114u:
				pixelFormat = PixelFormat.R32F;
				blocksize = header.width * header.height * header.depth * 4;
				break;
			case 115u:
				pixelFormat = PixelFormat.G32R32F;
				blocksize = header.width * header.height * header.depth * 8;
				break;
			case 116u:
				pixelFormat = PixelFormat.A32B32G32R32F;
				blocksize = header.width * header.height * header.depth * 16;
				break;
			default:
				pixelFormat = PixelFormat.UNKNOWN;
				blocksize *= 16u;
				break;
			}
		}
		else
		{
			pixelFormat = (((header.pixelformat.flags & 0x20000) != 131072) ? (((header.pixelformat.flags & 1) != 1) ? PixelFormat.RGB : PixelFormat.RGBA) : (((header.pixelformat.flags & 1) != 1) ? PixelFormat.LUMINANCE : PixelFormat.LUMINANCE_ALPHA));
			blocksize = header.width * header.height * header.depth * (header.pixelformat.rgbbitcount >> 3);
		}
		return pixelFormat;
	}

	private uint PixelFormatToBpp(PixelFormat pf, uint rgbbitcount)
	{
		switch (pf)
		{
		case PixelFormat.RGBA:
		case PixelFormat.RGB:
		case PixelFormat.LUMINANCE:
		case PixelFormat.LUMINANCE_ALPHA:
			return rgbbitcount / 8;
		case PixelFormat.THREEDC:
		case PixelFormat.RXGB:
			return 3u;
		case PixelFormat.ATI1N:
			return 1u;
		case PixelFormat.R16F:
			return 2u;
		case PixelFormat.A16B16G16R16:
		case PixelFormat.A16B16G16R16F:
		case PixelFormat.G32R32F:
			return 8u;
		case PixelFormat.A32B32G32R32F:
			return 16u;
		default:
			return 4u;
		}
	}

	private uint PixelFormatToBpc(PixelFormat pf)
	{
		switch (pf)
		{
		case PixelFormat.R16F:
		case PixelFormat.G16R16F:
		case PixelFormat.A16B16G16R16F:
			return 4u;
		case PixelFormat.R32F:
		case PixelFormat.G32R32F:
		case PixelFormat.A32B32G32R32F:
			return 4u;
		case PixelFormat.A16B16G16R16:
			return 2u;
		default:
			return 1u;
		}
	}

	private bool Check16BitComponents(DDSStruct header)
	{
		if (header.pixelformat.rgbbitcount != 32)
		{
			return false;
		}
		if (header.pixelformat.rbitmask == 1072693248 && header.pixelformat.gbitmask == 1047552 && header.pixelformat.bbitmask == 1023 && header.pixelformat.alphabitmask == 3221225472u)
		{
			return true;
		}
		if (header.pixelformat.rbitmask == 1023 && header.pixelformat.gbitmask == 1047552 && header.pixelformat.bbitmask == 1072693248 && header.pixelformat.alphabitmask == 3221225472u)
		{
			return true;
		}
		return false;
	}

	private void CorrectPremult(uint pixnum, ref byte[] buffer)
	{
		for (uint num = 0u; num < pixnum; num++)
		{
			byte b = buffer[num + 3];
			if (b != 0)
			{
				int num2 = (buffer[num] << 8) / b;
				int num3 = (buffer[num + 1] << 8) / b;
				int num4 = (buffer[num + 2] << 8) / b;
				buffer[num] = (byte)num2;
				buffer[num + 1] = (byte)num3;
				buffer[num + 2] = (byte)num4;
			}
		}
	}

	private void ComputeMaskParams(uint mask, ref int shift1, ref int mul, ref int shift2)
	{
		shift1 = 0;
		mul = 1;
		shift2 = 0;
		while ((mask & 1) == 0)
		{
			mask >>= 1;
			shift1++;
		}
		uint num;
		for (num = 0u; (mask & (1 << (int)num)) != 0; num++)
		{
		}
		while (mask * mul < 255)
		{
			mul = (mul << (int)num) + 1;
		}
		mask *= (uint)mul;
		while ((mask & -256) != 0)
		{
			mask >>= 1;
			shift2++;
		}
	}

	private unsafe void DxtcReadColors(byte* data, ref Colour8888[] op)
	{
		byte b = (byte)(*data & 0x1F);
		byte b2 = (byte)(((*data & 0xE0) >> 5) | ((data[1] & 7) << 3));
		byte b3 = (byte)((data[1] & 0xF8) >> 3);
		byte b4 = (byte)(data[2] & 0x1F);
		byte b5 = (byte)(((data[2] & 0xE0) >> 5) | ((data[3] & 7) << 3));
		byte b6 = (byte)((data[3] & 0xF8) >> 3);
		op[0].red = (byte)((b3 << 3) | (b3 >> 2));
		op[0].green = (byte)((b2 << 2) | (b2 >> 3));
		op[0].blue = (byte)((b << 3) | (b >> 2));
		op[1].red = (byte)((b6 << 3) | (b6 >> 2));
		op[1].green = (byte)((b5 << 2) | (b5 >> 3));
		op[1].blue = (byte)((b4 << 3) | (b4 >> 2));
	}

	private void DxtcReadColor(ushort data, ref Colour8888 op)
	{
		byte b = (byte)(data & 0x1F);
		byte b2 = (byte)((data & 0x7E0) >> 5);
		byte b3 = (byte)((data & 0xF800) >> 11);
		op.red = (byte)((b3 << 3) | (b3 >> 2));
		op.green = (byte)((b2 << 2) | (b2 >> 3));
		op.blue = (byte)((b << 3) | (b3 >> 2));
	}

	private unsafe void DxtcReadColors(byte* data, ref Colour565 color_0, ref Colour565 color_1)
	{
		color_0.blue = (byte)(*data & 0x1F);
		color_0.green = (byte)(((*data & 0xE0) >> 5) | ((data[1] & 7) << 3));
		color_0.red = (byte)((data[1] & 0xF8) >> 3);
		color_0.blue = (byte)(data[2] & 0x1F);
		color_0.green = (byte)(((data[2] & 0xE0) >> 5) | ((data[3] & 7) << 3));
		color_0.red = (byte)((data[3] & 0xF8) >> 3);
	}

	private void GetBitsFromMask(uint mask, ref uint shiftLeft, ref uint shiftRight)
	{
		if (mask == 0)
		{
			shiftLeft = (shiftRight = 0u);
			return;
		}
		uint num = mask;
		uint num2 = 0u;
		while (num2 < 32 && (num & 1) == 0)
		{
			num2++;
			num >>= 1;
		}
		shiftRight = num2;
		num2 = 0u;
		while (num2 < 8 && (num & 1) != 0)
		{
			num2++;
			num >>= 1;
		}
		shiftLeft = 8 - num2;
	}

	private uint CountBitsFromMask(uint mask)
	{
		uint num = 1u;
		uint num2 = 0u;
		bool flag = false;
		uint num3 = 0u;
		while (num3 < 32)
		{
			if ((mask & num) != 0)
			{
				if (!flag)
				{
					flag = true;
				}
				num2++;
			}
			else if (flag)
			{
				return num2;
			}
			num3++;
			num <<= 1;
		}
		return num2;
	}

	private uint HalfToFloat(ushort y)
	{
		int num = (y >> 15) & 1;
		int num2 = (y >> 10) & 0x1F;
		int num3 = y & 0x3FF;
		switch (num2)
		{
		case 0:
			if (num3 == 0)
			{
				return (uint)(num << 31);
			}
			while ((num3 & 0x400) == 0)
			{
				num3 <<= 1;
				num2--;
			}
			num2++;
			num3 &= -1025;
			break;
		case 31:
			if (num3 == 0)
			{
				return (uint)((num << 31) | 0x7F800000);
			}
			return (uint)((num << 31) | 0x7F800000 | (num3 << 13));
		}
		num2 += 112;
		num3 <<= 13;
		return (uint)((num << 31) | (num2 << 23) | num3);
	}

	private unsafe void ConvFloat16ToFloat32(uint* dest, ushort* src, uint size)
	{
		uint num = 0u;
		while (num < size)
		{
			*dest = HalfToFloat(*src);
			num++;
			dest++;
			src++;
		}
	}

	private unsafe void ConvG16R16ToFloat32(uint* dest, ushort* src, uint size)
	{
		for (uint num = 0u; num < size; num += 3)
		{
			*(dest++) = HalfToFloat(*(src++));
			*(dest++) = HalfToFloat(*(src++));
			*(float*)dest++ = 1f;
		}
	}

	private unsafe void ConvR16ToFloat32(uint* dest, ushort* src, uint size)
	{
		for (uint num = 0u; num < size; num += 3)
		{
			*(dest++) = HalfToFloat(*(src++));
			*(float*)dest++ = 1f;
			*(float*)dest++ = 1f;
		}
	}

	private byte[] DecompressData(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		switch (pixelFormat)
		{
		case PixelFormat.RGBA:
			return DecompressRGBA(header, data, pixelFormat);
		case PixelFormat.RGB:
			return DecompressRGB(header, data, pixelFormat);
		case PixelFormat.LUMINANCE:
		case PixelFormat.LUMINANCE_ALPHA:
			return DecompressLum(header, data, pixelFormat);
		case PixelFormat.DXT1:
			return DecompressDXT1(header, data, pixelFormat);
		case PixelFormat.DXT2:
			return DecompressDXT2(header, data, pixelFormat);
		case PixelFormat.DXT3:
			return DecompressDXT3(header, data, pixelFormat);
		case PixelFormat.DXT4:
			return DecompressDXT4(header, data, pixelFormat);
		case PixelFormat.DXT5:
			return DecompressDXT5(header, data, pixelFormat);
		case PixelFormat.THREEDC:
			return Decompress3Dc(header, data, pixelFormat);
		case PixelFormat.ATI1N:
			return DecompressAti1n(header, data, pixelFormat);
		case PixelFormat.RXGB:
			return DecompressRXGB(header, data, pixelFormat);
		case PixelFormat.R16F:
		case PixelFormat.G16R16F:
		case PixelFormat.A16B16G16R16F:
		case PixelFormat.R32F:
		case PixelFormat.G32R32F:
		case PixelFormat.A32B32G32R32F:
			return DecompressFloat(header, data, pixelFormat);
		default:
			MessageBox.Show("Unknown pixel format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return null;
		}
	}

	private unsafe byte[] DecompressDXT1(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		Colour8888[] array2 = new Colour8888[4];
		array2[0].alpha = byte.MaxValue;
		array2[1].alpha = byte.MaxValue;
		array2[2].alpha = byte.MaxValue;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < depth; i++)
			{
				for (int j = 0; j < height; j += 4)
				{
					for (int k = 0; k < width; k += 4)
					{
						ushort num4 = *(ushort*)ptr2;
						ushort num5 = ((ushort*)ptr2)[1];
						DxtcReadColor(num4, ref array2[0]);
						DxtcReadColor(num5, ref array2[1]);
						uint num6 = ((uint*)ptr2)[1];
						ptr2 += 8;
						if (num4 > num5)
						{
							array2[2].blue = (byte)((2 * array2[0].blue + array2[1].blue + 1) / 3);
							array2[2].green = (byte)((2 * array2[0].green + array2[1].green + 1) / 3);
							array2[2].red = (byte)((2 * array2[0].red + array2[1].red + 1) / 3);
							array2[3].blue = (byte)((array2[0].blue + 2 * array2[1].blue + 1) / 3);
							array2[3].green = (byte)((array2[0].green + 2 * array2[1].green + 1) / 3);
							array2[3].red = (byte)((array2[0].red + 2 * array2[1].red + 1) / 3);
							array2[3].alpha = byte.MaxValue;
						}
						else
						{
							array2[2].blue = (byte)((array2[0].blue + array2[1].blue) / 2);
							array2[2].green = (byte)((array2[0].green + array2[1].green) / 2);
							array2[2].red = (byte)((array2[0].red + array2[1].red) / 2);
							array2[3].blue = (byte)((array2[0].blue + 2 * array2[1].blue + 1) / 3);
							array2[3].green = (byte)((array2[0].green + 2 * array2[1].green + 1) / 3);
							array2[3].red = (byte)((array2[0].red + 2 * array2[1].red + 1) / 3);
							array2[3].alpha = 0;
						}
						int l = 0;
						int num7 = 0;
						for (; l < 4; l++)
						{
							int num8 = 0;
							while (num8 < 4)
							{
								int num9 = (int)((num6 & (3 << num7 * 2)) >> num7 * 2);
								Colour8888 colour = array2[num9];
								if (k + num8 < width && j + l < height)
								{
									uint num10 = (uint)(i * num3 + (j + l) * num2 + (k + num8) * num);
									array[num10] = colour.red;
									array[num10 + 1] = colour.green;
									array[num10 + 2] = colour.blue;
									array[num10 + 3] = colour.alpha;
								}
								num8++;
								num7++;
							}
						}
					}
				}
			}
		}
		return array;
	}

	private byte[] DecompressDXT2(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] buffer = DecompressDXT3(header, data, pixelFormat);
		CorrectPremult((uint)(width * height * depth), ref buffer);
		return buffer;
	}

	private unsafe byte[] DecompressDXT3(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		Colour8888[] op = new Colour8888[4];
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < depth; i++)
			{
				for (int j = 0; j < height; j += 4)
				{
					for (int k = 0; k < width; k += 4)
					{
						byte* ptr3 = ptr2;
						ptr2 += 8;
						DxtcReadColors(ptr2, ref op);
						ptr2 += 4;
						uint num4 = *(uint*)ptr2;
						ptr2 += 4;
						op[2].blue = (byte)((2 * op[0].blue + op[1].blue + 1) / 3);
						op[2].green = (byte)((2 * op[0].green + op[1].green + 1) / 3);
						op[2].red = (byte)((2 * op[0].red + op[1].red + 1) / 3);
						op[3].blue = (byte)((op[0].blue + 2 * op[1].blue + 1) / 3);
						op[3].green = (byte)((op[0].green + 2 * op[1].green + 1) / 3);
						op[3].red = (byte)((op[0].red + 2 * op[1].red + 1) / 3);
						int l = 0;
						int num5 = 0;
						for (; l < 4; l++)
						{
							for (int m = 0; m < 4; m++)
							{
								int num6 = (int)((num4 & (3 << num5 * 2)) >> num5 * 2);
								if (k + m < width && j + l < height)
								{
									uint num7 = (uint)(i * num3 + (j + l) * num2 + (k + m) * num);
									array[num7] = op[num6].red;
									array[num7 + 1] = op[num6].green;
									array[num7 + 2] = op[num6].blue;
								}
								num5++;
							}
						}
						for (int n = 0; n < 4; n++)
						{
							ushort num8 = (ushort)(ptr3[2 * n] | (ptr3[2 * n + 1] << 8));
							for (int num9 = 0; num9 < 4; num9++)
							{
								if (k + num9 < width && j + n < height)
								{
									uint num10 = (uint)(i * num3 + (j + n) * num2 + (k + num9) * num + 3);
									array[num10] = (byte)(num8 & 0xF);
									array[num10] = (byte)(array[num10] | (array[num10] << 4));
								}
								num8 >>= 4;
							}
						}
					}
				}
			}
		}
		return array;
	}

	private byte[] DecompressDXT4(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] buffer = DecompressDXT5(header, data, pixelFormat);
		CorrectPremult((uint)(width * height * depth), ref buffer);
		return buffer;
	}

	private unsafe byte[] DecompressDXT5(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		Colour8888[] op = new Colour8888[4];
		ushort[] array2 = new ushort[8];
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < depth; i++)
			{
				for (int j = 0; j < height; j += 4)
				{
					for (int k = 0; k < width; k += 4)
					{
						if (j >= height)
						{
							break;
						}
						if (k >= width)
						{
							break;
						}
						array2[0] = *ptr2;
						array2[1] = ptr2[1];
						byte* ptr3 = ptr2 + 2;
						ptr2 += 8;
						DxtcReadColors(ptr2, ref op);
						uint num4 = ((uint*)ptr2)[1];
						ptr2 += 8;
						op[2].blue = (byte)((2 * op[0].blue + op[1].blue + 1) / 3);
						op[2].green = (byte)((2 * op[0].green + op[1].green + 1) / 3);
						op[2].red = (byte)((2 * op[0].red + op[1].red + 1) / 3);
						op[3].blue = (byte)((op[0].blue + 2 * op[1].blue + 1) / 3);
						op[3].green = (byte)((op[0].green + 2 * op[1].green + 1) / 3);
						op[3].red = (byte)((op[0].red + 2 * op[1].red + 1) / 3);
						int num5 = 0;
						for (int l = 0; l < 4; l++)
						{
							for (int m = 0; m < 4; m++)
							{
								int num6 = (int)((num4 & (3 << num5 * 2)) >> num5 * 2);
								Colour8888 colour = op[num6];
								if (k + m < width && j + l < height)
								{
									uint num7 = (uint)(i * num3 + (j + l) * num2 + (k + m) * num);
									array[num7] = colour.red;
									array[num7 + 1] = colour.green;
									array[num7 + 2] = colour.blue;
								}
								num5++;
							}
						}
						if (array2[0] > array2[1])
						{
							array2[2] = (ushort)((6 * array2[0] + array2[1] + 3) / 7);
							array2[3] = (ushort)((5 * array2[0] + 2 * array2[1] + 3) / 7);
							array2[4] = (ushort)((4 * array2[0] + 3 * array2[1] + 3) / 7);
							array2[5] = (ushort)((3 * array2[0] + 4 * array2[1] + 3) / 7);
							array2[6] = (ushort)((2 * array2[0] + 5 * array2[1] + 3) / 7);
							array2[7] = (ushort)((array2[0] + 6 * array2[1] + 3) / 7);
						}
						else
						{
							array2[2] = (ushort)((4 * array2[0] + array2[1] + 2) / 5);
							array2[3] = (ushort)((3 * array2[0] + 2 * array2[1] + 2) / 5);
							array2[4] = (ushort)((2 * array2[0] + 3 * array2[1] + 2) / 5);
							array2[5] = (ushort)((array2[0] + 4 * array2[1] + 2) / 5);
							array2[6] = 0;
							array2[7] = 255;
						}
						uint num8 = (uint)(*ptr3 | (ptr3[1] << 8) | (ptr3[2] << 16));
						for (int n = 0; n < 2; n++)
						{
							for (int num9 = 0; num9 < 4; num9++)
							{
								if (k + num9 < width && j + n < height)
								{
									uint num10 = (uint)(i * num3 + (j + n) * num2 + (k + num9) * num + 3);
									array[num10] = (byte)array2[num8 & 7];
								}
								num8 >>= 3;
							}
						}
						num8 = (uint)(ptr3[3] | (ptr3[4] << 8) | (ptr3[5] << 16));
						for (int num11 = 2; num11 < 4; num11++)
						{
							for (int num12 = 0; num12 < 4; num12++)
							{
								if (k + num12 < width && j + num11 < height)
								{
									uint num13 = (uint)(i * num3 + (j + num11) * num2 + (k + num12) * num + 3);
									array[num13] = (byte)array2[num8 & 7];
								}
								num8 >>= 3;
							}
						}
					}
				}
			}
		}
		return array;
	}

	private unsafe byte[] DecompressRGB(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		uint num4 = ((header.pixelformat.rgbbitcount == 32) ? uint.MaxValue : ((uint)((1 << (int)header.pixelformat.rgbbitcount) - 1)));
		uint num5 = (uint)((int)(header.pixelformat.rgbbitcount + 7) / 8);
		int shift = 0;
		int mul = 0;
		int shift2 = 0;
		ComputeMaskParams(header.pixelformat.rbitmask, ref shift, ref mul, ref shift2);
		int shift3 = 0;
		int mul2 = 0;
		int shift4 = 0;
		ComputeMaskParams(header.pixelformat.gbitmask, ref shift3, ref mul2, ref shift4);
		int shift5 = 0;
		int mul3 = 0;
		int shift6 = 0;
		ComputeMaskParams(header.pixelformat.bbitmask, ref shift5, ref mul3, ref shift6);
		int num6 = 0;
		int num7 = width * height * depth;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			while (num7-- > 0)
			{
				uint num8 = *(uint*)ptr2 & num4;
				ptr2 += num5;
				uint num9 = num8 & header.pixelformat.rbitmask;
				array[num6] = (byte)((num9 >> shift) * mul >> shift2);
				num9 = num8 & header.pixelformat.gbitmask;
				array[num6 + 1] = (byte)((num9 >> shift3) * mul2 >> shift4);
				num9 = num8 & header.pixelformat.bbitmask;
				array[num6 + 2] = (byte)((num9 >> shift5) * mul3 >> shift6);
				array[num6 + 3] = byte.MaxValue;
				num6 += 4;
			}
		}
		return array;
	}

	private unsafe byte[] DecompressRGBA(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		uint num4 = ((header.pixelformat.rgbbitcount == 32) ? uint.MaxValue : ((uint)((1 << (int)header.pixelformat.rgbbitcount) - 1)));
		uint num5 = (header.pixelformat.rgbbitcount + 7) / 8;
		int shift = 0;
		int mul = 0;
		int shift2 = 0;
		ComputeMaskParams(header.pixelformat.rbitmask, ref shift, ref mul, ref shift2);
		int shift3 = 0;
		int mul2 = 0;
		int shift4 = 0;
		ComputeMaskParams(header.pixelformat.gbitmask, ref shift3, ref mul2, ref shift4);
		int shift5 = 0;
		int mul3 = 0;
		int shift6 = 0;
		ComputeMaskParams(header.pixelformat.bbitmask, ref shift5, ref mul3, ref shift6);
		int shift7 = 0;
		int mul4 = 0;
		int shift8 = 0;
		ComputeMaskParams(header.pixelformat.alphabitmask, ref shift7, ref mul4, ref shift8);
		int num6 = 0;
		int num7 = width * height * depth;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			while (num7-- > 0)
			{
				uint num8 = *(uint*)ptr2 & num4;
				ptr2 += num5;
				uint num9 = num8 & header.pixelformat.rbitmask;
				array[num6] = (byte)((num9 >> shift) * mul >> shift2);
				num9 = num8 & header.pixelformat.gbitmask;
				array[num6 + 1] = (byte)((num9 >> shift3) * mul2 >> shift4);
				num9 = num8 & header.pixelformat.bbitmask;
				array[num6 + 2] = (byte)((num9 >> shift5) * mul3 >> shift6);
				num9 = num8 & header.pixelformat.alphabitmask;
				array[num6 + 3] = (byte)((num9 >> shift7) * mul4 >> shift8);
				num6 += 4;
			}
		}
		return array;
	}

	private unsafe byte[] Decompress3Dc(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		byte[] array2 = new byte[8];
		byte[] array3 = new byte[8];
		int num4 = 0;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < depth; i++)
			{
				for (int j = 0; j < height; j += 4)
				{
					for (int k = 0; k < width; k += 4)
					{
						byte* ptr3 = ptr2 + 8;
						int num5 = (array2[0] = *ptr2);
						int num6 = (array2[1] = ptr2[1]);
						ptr2 += 2;
						if (num5 > num6)
						{
							for (int l = 2; l < 8; l++)
							{
								array2[l] = (byte)(num5 + (num6 - num5) * (l - 1) / 7);
							}
						}
						else
						{
							for (int m = 2; m < 6; m++)
							{
								array2[m] = (byte)(num5 + (num6 - num5) * (m - 1) / 5);
							}
							array2[6] = 0;
							array2[7] = byte.MaxValue;
						}
						num5 = (array3[0] = *ptr3);
						num6 = (array3[1] = ptr3[1]);
						ptr3 += 2;
						if (num5 > num6)
						{
							for (int n = 2; n < 8; n++)
							{
								array3[n] = (byte)(num5 + (num6 - num5) * (n - 1) / 7);
							}
						}
						else
						{
							for (int num7 = 2; num7 < 6; num7++)
							{
								array3[num7] = (byte)(num5 + (num6 - num5) * (num7 - 1) / 5);
							}
							array3[6] = 0;
							array3[7] = byte.MaxValue;
						}
						int num8 = num4;
						for (int num9 = 0; num9 < 4; num9 += 2)
						{
							uint num10 = (uint)(*ptr2 | (ptr2[1] << 8) | (ptr2[2] << 16));
							uint num11 = (uint)(*ptr3 | (ptr3[1] << 8) | (ptr3[2] << 16));
							for (int num12 = 0; num12 < 2; num12++)
							{
								if (j + num9 + num12 >= height)
								{
									continue;
								}
								for (int num13 = 0; num13 < 4; num13++)
								{
									if (k + num13 < width)
									{
										num5 = num8 + (k + num13) * 3;
										byte b = (array[num5 + 1] = array2[num10 & 7]);
										byte b2 = (array[num5] = array3[num11 & 7]);
										int num14 = 16256 - (b2 - 127) * (b2 - 128) - (b - 127) * (b - 128);
										if (num14 > 0)
										{
											array[num5 + 2] = (byte)(Math.Sqrt(num14) + 128.0);
										}
										else
										{
											array[num5 + 2] = 127;
										}
									}
									num10 >>= 3;
									num11 >>= 3;
								}
								num8 += num2;
							}
							ptr2 += 3;
							ptr3 += 3;
						}
						ptr2 += 8;
					}
					num4 += num2 * 4;
				}
			}
		}
		return array;
	}

	private unsafe byte[] DecompressAti1n(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		byte[] array2 = new byte[8];
		uint num4 = 0u;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < depth; i++)
			{
				for (int j = 0; j < height; j += 4)
				{
					for (int k = 0; k < width; k += 4)
					{
						int num5 = (array2[0] = *ptr2);
						int num6 = (array2[1] = ptr2[1]);
						ptr2 += 2;
						if (num5 > num6)
						{
							for (int l = 2; l < 8; l++)
							{
								array2[l] = (byte)(num5 + (num6 - num5) * (l - 1) / 7);
							}
						}
						else
						{
							for (int m = 2; m < 6; m++)
							{
								array2[m] = (byte)(num5 + (num6 - num5) * (m - 1) / 5);
							}
							array2[6] = 0;
							array2[7] = byte.MaxValue;
						}
						uint num7 = num4;
						for (int n = 0; n < 4; n += 2)
						{
							uint num8 = (uint)(*ptr2 | (ptr2[1] << 8) | (ptr2[2] << 16));
							for (int num9 = 0; num9 < 2; num9++)
							{
								if (j + n + num9 >= height)
								{
									continue;
								}
								for (int num10 = 0; num10 < 4; num10++)
								{
									if (k + num10 < width)
									{
										num5 = (int)(num7 + (k + num10));
										array[num5] = array2[num8 & 7];
									}
									num8 >>= 3;
								}
								num7 += (uint)num2;
							}
							ptr2 += 3;
						}
					}
					num4 += (uint)(num2 * 4);
				}
			}
		}
		return array;
	}

	private unsafe byte[] DecompressLum(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		int shift = 0;
		int mul = 0;
		int shift2 = 0;
		ComputeMaskParams(header.pixelformat.rbitmask, ref shift, ref mul, ref shift2);
		int num4 = 0;
		int num5 = width * height * depth;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			while (num5-- > 0)
			{
				byte b = *(ptr2++);
				array[num4] = (byte)((b >> shift) * mul >> shift2);
				array[num4 + 1] = (byte)((b >> shift) * mul >> shift2);
				array[num4 + 2] = (byte)((b >> shift) * mul >> shift2);
				array[num4 + 3] = (byte)((b >> shift) * mul >> shift2);
				num4 += 4;
			}
		}
		return array;
	}

	private unsafe byte[] DecompressRXGB(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		Colour565 color_ = default(Colour565);
		Colour565 color_2 = default(Colour565);
		Colour8888[] array2 = new Colour8888[4];
		byte[] array3 = new byte[8];
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < depth; i++)
			{
				for (int j = 0; j < height; j += 4)
				{
					for (int k = 0; k < width; k += 4)
					{
						if (j >= height)
						{
							break;
						}
						if (k >= width)
						{
							break;
						}
						array3[0] = *ptr2;
						array3[1] = ptr2[1];
						byte* ptr3 = ptr2 + 2;
						ptr2 += 8;
						DxtcReadColors(ptr2, ref color_, ref color_2);
						ptr2 += 4;
						uint num4 = ((uint*)ptr2)[1];
						ptr2 += 4;
						array2[0].red = (byte)(color_.red << 3);
						array2[0].green = (byte)(color_.green << 2);
						array2[0].blue = (byte)(color_.blue << 3);
						array2[0].alpha = byte.MaxValue;
						array2[1].red = (byte)(color_2.red << 3);
						array2[1].green = (byte)(color_2.green << 2);
						array2[1].blue = (byte)(color_2.blue << 3);
						array2[1].alpha = byte.MaxValue;
						array2[2].blue = (byte)((2 * array2[0].blue + array2[1].blue + 1) / 3);
						array2[2].green = (byte)((2 * array2[0].green + array2[1].green + 1) / 3);
						array2[2].red = (byte)((2 * array2[0].red + array2[1].red + 1) / 3);
						array2[2].alpha = byte.MaxValue;
						array2[3].blue = (byte)((array2[0].blue + 2 * array2[1].blue + 1) / 3);
						array2[3].green = (byte)((array2[0].green + 2 * array2[1].green + 1) / 3);
						array2[3].red = (byte)((array2[0].red + 2 * array2[1].red + 1) / 3);
						array2[3].alpha = byte.MaxValue;
						int num5 = 0;
						for (int l = 0; l < 4; l++)
						{
							int num6 = 0;
							while (num6 < 4)
							{
								int num7 = (int)((num4 & (3 << num5 * 2)) >> num5 * 2);
								Colour8888 colour = array2[num7];
								if (k + num6 < width && j + l < height)
								{
									uint num8 = (uint)(i * num3 + (j + l) * num2 + (k + num6) * num);
									array[num8] = colour.red;
									array[num8 + 1] = colour.green;
									array[num8 + 2] = colour.blue;
								}
								num6++;
								num5++;
							}
						}
						if (array3[0] > array3[1])
						{
							array3[2] = (byte)((6 * array3[0] + array3[1] + 3) / 7);
							array3[3] = (byte)((5 * array3[0] + 2 * array3[1] + 3) / 7);
							array3[4] = (byte)((4 * array3[0] + 3 * array3[1] + 3) / 7);
							array3[5] = (byte)((3 * array3[0] + 4 * array3[1] + 3) / 7);
							array3[6] = (byte)((2 * array3[0] + 5 * array3[1] + 3) / 7);
							array3[7] = (byte)((array3[0] + 6 * array3[1] + 3) / 7);
						}
						else
						{
							array3[2] = (byte)((4 * array3[0] + array3[1] + 2) / 5);
							array3[3] = (byte)((3 * array3[0] + 2 * array3[1] + 2) / 5);
							array3[4] = (byte)((2 * array3[0] + 3 * array3[1] + 2) / 5);
							array3[5] = (byte)((array3[0] + 4 * array3[1] + 2) / 5);
							array3[6] = 0;
							array3[7] = byte.MaxValue;
						}
						uint num9 = *(uint*)ptr3;
						for (int m = 0; m < 2; m++)
						{
							for (int n = 0; n < 4; n++)
							{
								if (k + n < width && j + m < height)
								{
									uint num10 = (uint)(i * num3 + (j + m) * num2 + (k + n) * num + 3);
									array[num10] = array3[num9 & 7];
								}
								num9 >>= 3;
							}
						}
						num9 = *(uint*)(ptr3 + 3);
						for (int num11 = 2; num11 < 4; num11++)
						{
							for (int num12 = 0; num12 < 4; num12++)
							{
								if (k + num12 < width && j + num11 < height)
								{
									uint num13 = (uint)(i * num3 + (j + num11) * num2 + (k + num12) * num + 3);
									array[num13] = array3[num9 & 7];
								}
								num9 >>= 3;
							}
						}
					}
				}
			}
		}
		return array;
	}

	private unsafe byte[] DecompressFloat(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		int num4 = 0;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			fixed (byte* ptr3 = array)
			{
				byte* ptr4 = ptr3;
				switch (pixelFormat)
				{
				case PixelFormat.R32F:
				{
					num4 = width * height * depth * 3;
					int num7 = 0;
					int num8 = 0;
					while (num7 < num4)
					{
						((float*)ptr4)[num7] = ((float*)ptr2)[num8];
						((float*)ptr4)[num7 + 1] = 1f;
						((float*)ptr4)[num7 + 2] = 1f;
						num7 += 3;
						num8++;
					}
					break;
				}
				case PixelFormat.A32B32G32R32F:
					Array.Copy(data, array, data.Length);
					break;
				case PixelFormat.G32R32F:
				{
					num4 = width * height * depth * 3;
					int num5 = 0;
					int num6 = 0;
					while (num5 < num4)
					{
						((float*)ptr4)[num5] = ((float*)ptr2)[num6];
						((float*)ptr4)[num5 + 1] = ((float*)ptr2)[num6 + 1];
						((float*)ptr4)[num5 + 2] = 1f;
						num5 += 3;
						num6 += 2;
					}
					break;
				}
				case PixelFormat.R16F:
					num4 = width * height * depth * num;
					ConvR16ToFloat32((uint*)ptr4, (ushort*)ptr2, (uint)num4);
					break;
				case PixelFormat.A16B16G16R16F:
					num4 = width * height * depth * num;
					ConvFloat16ToFloat32((uint*)ptr4, (ushort*)ptr2, (uint)num4);
					break;
				case PixelFormat.G16R16F:
					num4 = width * height * depth * num;
					ConvG16R16ToFloat32((uint*)ptr4, (ushort*)ptr2, (uint)num4);
					break;
				}
			}
		}
		return array;
	}

	private unsafe byte[] DecompressARGB(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		int depth = (int)header.depth;
		if (Check16BitComponents(header))
		{
			return DecompressARGB16(header, data, pixelFormat);
		}
		int num4 = (int)(header.width * header.pixelformat.rgbbitcount / 8 * header.height * header.depth);
		byte[] array = new byte[depth * num3 + height * num2 + width * num];
		if (pixelFormat == PixelFormat.LUMINANCE && header.pixelformat.rgbbitcount == 16 && header.pixelformat.rbitmask == 65535)
		{
			Array.Copy(data, array, data.Length);
			return array;
		}
		uint num5 = 0u;
		uint shiftLeft = 0u;
		uint shiftRight = 0u;
		uint shiftLeft2 = 0u;
		uint shiftRight2 = 0u;
		uint shiftLeft3 = 0u;
		uint shiftRight3 = 0u;
		uint shiftLeft4 = 0u;
		uint shiftRight4 = 0u;
		GetBitsFromMask(header.pixelformat.rbitmask, ref shiftLeft, ref shiftRight);
		GetBitsFromMask(header.pixelformat.gbitmask, ref shiftLeft2, ref shiftRight2);
		GetBitsFromMask(header.pixelformat.bbitmask, ref shiftLeft3, ref shiftRight3);
		GetBitsFromMask(header.pixelformat.alphabitmask, ref shiftLeft4, ref shiftRight4);
		uint num6 = header.pixelformat.rgbbitcount / 8;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			for (int i = 0; i < num4; i += num)
			{
				if (num4 - i < 4)
				{
					switch (num6)
					{
					case 3u:
						num5 = (uint)(*ptr2 | (ptr2[1] << 8) | (ptr2[2] << 16));
						break;
					case 1u:
						num5 = *ptr2;
						break;
					case 2u:
						num5 = (uint)(*ptr2 | (ptr2[1] << 8));
						break;
					}
				}
				else
				{
					num5 = (uint)(*ptr2 | (ptr2[1] << 8) | (ptr2[2] << 16) | (ptr2[3] << 24));
				}
				ptr2 += num6;
				array[i] = (byte)((int)(num5 & header.pixelformat.rbitmask) >> (int)shiftRight << (int)shiftLeft);
				if (num >= 3)
				{
					array[i + 1] = (byte)((int)(num5 & header.pixelformat.gbitmask) >> (int)shiftRight2 << (int)shiftLeft2);
					array[i + 2] = (byte)(((int)num5 & header.pixelformat.bbitmask) >> (int)shiftRight3 << (int)shiftLeft3);
					if (num == 4)
					{
						array[i + 3] = (byte)((int)(num5 & header.pixelformat.alphabitmask) >> (int)shiftRight4 << (int)shiftLeft4);
						switch (shiftLeft4)
						{
						default:
							array[i + 3] = (byte)((array[i + 3] != 0) ? 255u : 0u);
							break;
						case 4u:
						case 5u:
						case 6u:
							array[i + 3] = (byte)(array[i + 3] | (array[i + 3] >> 4));
							break;
						case 0u:
						case 1u:
						case 2u:
						case 3u:
							break;
						}
					}
				}
				else if (num == 2)
				{
					array[i + 1] = (byte)((int)(num5 & header.pixelformat.alphabitmask) >> (int)shiftRight4 << (int)shiftLeft4);
					switch (shiftLeft4)
					{
					default:
						array[i + 1] = (byte)((array[i + 1] != 0) ? 255u : 0u);
						break;
					case 4u:
					case 5u:
					case 6u:
						array[i + 1] = (byte)(array[i + 1] | (array[i + 3] >> 4));
						break;
					case 0u:
					case 1u:
					case 2u:
					case 3u:
						break;
					}
				}
			}
		}
		return array;
	}

	private unsafe byte[] DecompressARGB16(DDSStruct header, byte[] data, PixelFormat pixelFormat)
	{
		int num = (int)PixelFormatToBpp(pixelFormat, header.pixelformat.rgbbitcount);
		int num2 = (int)(header.width * num * PixelFormatToBpc(pixelFormat));
		int num3 = (int)(num2 * header.height);
		int width = (int)header.width;
		int height = (int)header.height;
		uint depth = header.depth;
		int num4 = (int)(header.width * header.pixelformat.rgbbitcount / 8 * header.height * header.depth);
		byte[] array = new byte[(int)depth * num3 + height * num2 + width * num];
		uint num5 = 0u;
		uint num6 = 0u;
		uint shiftLeft = 0u;
		uint shiftRight = 0u;
		uint shiftLeft2 = 0u;
		uint shiftRight2 = 0u;
		uint shiftLeft3 = 0u;
		uint shiftRight3 = 0u;
		uint shiftLeft4 = 0u;
		uint shiftRight4 = 0u;
		uint num7 = 0u;
		uint num8 = 0u;
		uint num9 = 0u;
		uint num10 = 0u;
		GetBitsFromMask(header.pixelformat.rbitmask, ref shiftLeft, ref shiftRight);
		GetBitsFromMask(header.pixelformat.gbitmask, ref shiftLeft2, ref shiftRight2);
		GetBitsFromMask(header.pixelformat.bbitmask, ref shiftLeft3, ref shiftRight3);
		GetBitsFromMask(header.pixelformat.alphabitmask, ref shiftLeft4, ref shiftRight4);
		num7 = 16 - CountBitsFromMask(header.pixelformat.rbitmask);
		num8 = 16 - CountBitsFromMask(header.pixelformat.gbitmask);
		num9 = 16 - CountBitsFromMask(header.pixelformat.bbitmask);
		num10 = 16 - CountBitsFromMask(header.pixelformat.alphabitmask);
		shiftLeft += num7;
		shiftLeft2 += num8;
		shiftLeft3 += num9;
		shiftLeft4 += num10;
		num6 = header.pixelformat.rgbbitcount / 8;
		fixed (byte* ptr = data)
		{
			byte* ptr2 = ptr;
			fixed (byte* ptr3 = array)
			{
				byte* ptr4 = ptr3;
				for (int i = 0; i < num4 / 2; i += num)
				{
					if (num4 - i < 4)
					{
						switch (num6)
						{
						case 3u:
							num5 = (uint)(*ptr2 | (ptr2[1] << 8) | (ptr2[2] << 16));
							break;
						case 1u:
							num5 = *ptr2;
							break;
						case 2u:
							num5 = (uint)(*ptr2 | (ptr2[1] << 8));
							break;
						}
					}
					else
					{
						num5 = (uint)(*ptr2 | (ptr2[1] << 8) | (ptr2[2] << 16) | (ptr2[3] << 24));
					}
					ptr2 += num6;
					((short*)ptr4)[i + 2] = (short)(ushort)((int)(num5 & header.pixelformat.rbitmask) >> (int)shiftRight << (int)shiftLeft);
					if (num >= 3)
					{
						((short*)ptr4)[i + 1] = (short)(ushort)((int)(num5 & header.pixelformat.gbitmask) >> (int)shiftRight2 << (int)shiftLeft2);
						((short*)ptr4)[i] = (short)(ushort)((int)(num5 & header.pixelformat.bbitmask) >> (int)shiftRight3 << (int)shiftLeft3);
						if (num == 4)
						{
							((short*)ptr4)[i + 3] = (short)(ushort)((int)(num5 & header.pixelformat.alphabitmask) >> (int)shiftRight4 << (int)shiftLeft4);
							switch (shiftLeft4)
							{
							default:
								((short*)ptr4)[i + 3] = (short)(ushort)((((ushort*)ptr4)[i + 3] != 0) ? 255 : 0);
								break;
							case 4u:
							case 5u:
							case 6u:
								((short*)ptr4)[i + 3] = (short)(ushort)(((ushort*)ptr4)[i + 3] | (((ushort*)ptr4)[i + 3] >> 4));
								break;
							case 0u:
							case 1u:
							case 2u:
							case 3u:
								break;
							}
						}
					}
					else if (num == 2)
					{
						((short*)ptr4)[i + 1] = (short)(ushort)((int)(num5 & header.pixelformat.alphabitmask) >> (int)shiftRight4 << (int)shiftLeft4);
						switch (shiftLeft4)
						{
						default:
							((short*)ptr4)[i + 1] = (short)(ushort)((((ushort*)ptr4)[i + 1] != 0) ? 255 : 0);
							break;
						case 4u:
						case 5u:
						case 6u:
							((short*)ptr4)[i + 1] = (short)(ushort)(((ushort*)ptr4)[i + 1] | (array[i + 3] >> 4));
							break;
						case 0u:
						case 1u:
						case 2u:
						case 3u:
							break;
						}
					}
				}
			}
		}
		return array;
	}

	public void Dispose()
	{
		if (m_bitmap != null)
		{
			m_bitmap.Dispose();
			m_bitmap = null;
		}
	}

	public static implicit operator DDSImage(Bitmap value)
	{
		return new DDSImage(value);
	}

	public static explicit operator Bitmap(DDSImage value)
	{
		return value.BitmapImage;
	}
}
