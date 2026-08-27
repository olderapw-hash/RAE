using System;
using System.Buffers;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Pfim;

namespace RAE;

public class PfimImageReader : IImageReader
{
	private class PfimPooledAllocator : IImageAllocator
	{
		private int _rented;

		private readonly ArrayPool<byte> _pool = ArrayPool<byte>.Create();

		public int Rented => _rented;

		public byte[] Rent(int size)
		{
			Interlocked.Increment(ref _rented);
			byte[] array = _pool.Rent(size);
			Array.Clear(array, 0, array.Length);
			return array;
		}

		public void Return(byte[] data)
		{
			Interlocked.Decrement(ref _rented);
			_pool.Return(data);
		}
	}

	private readonly PfimPooledAllocator _allocator = new PfimPooledAllocator();

	private readonly PfimConfig _shopIconConfig;

	private readonly PfimConfig _tgaConfig;

	public PfimImageReader()
	{
		_shopIconConfig = new PfimConfig(32768, TargetFormat.Native, decompress: true, _allocator);
		_tgaConfig = new PfimConfig(32768, TargetFormat.Native, decompress: true, _allocator);
	}

	public Bitmap ReadDds(Stream stream)
	{
		using Dds image = Dds.Create(stream, new PfimConfig());
		return ConvertToBitmap(image);
	}

	public Bitmap ReadTga(Stream stream)
	{
		using Targa image = Targa.Create(stream, _tgaConfig);
		return ConvertToBitmap(image);
	}

	public bool TryReadShopIcon(Stream stream, int checkWidth, out Bitmap? result)
	{
		using IImage image = Pfimage.FromStream(stream, _shopIconConfig);
		if (image.Width == checkWidth)
		{
			result = ConvertToBitmap(image);
			return true;
		}
		result = null;
		return false;
	}

	internal static Bitmap ConvertToBitmap(IImage image)
	{
		PixelFormat pixelFormat = GetPixelFormat(image.Format);
		Bitmap bitmap = new Bitmap(image.Width, image.Height, pixelFormat);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
		Marshal.Copy(image.Data, 0, bitmapData.Scan0, image.DataLen);
		bitmap.UnlockBits(bitmapData);
		FixPalette(pixelFormat, bitmap);
		return bitmap;
	}

	internal static PixelFormat GetPixelFormat(Pfim.ImageFormat imageFormat)
	{
		return imageFormat switch
		{
			Pfim.ImageFormat.Rgb24 => PixelFormat.Format24bppRgb, 
			Pfim.ImageFormat.Rgba32 => PixelFormat.Format32bppArgb, 
			Pfim.ImageFormat.R5g5b5 => PixelFormat.Format16bppRgb555, 
			Pfim.ImageFormat.R5g6b5 => PixelFormat.Format16bppRgb565, 
			Pfim.ImageFormat.R5g5b5a1 => PixelFormat.Format16bppArgb1555, 
			Pfim.ImageFormat.Rgb8 => PixelFormat.Format8bppIndexed, 
			_ => throw new InvalidOperationException($"{imageFormat} is not recognized for Bitmap on Windows Forms. " + "You'd need to write a conversion function to convert the data to known format"), 
		};
	}

	private static void FixPalette(PixelFormat format, Bitmap bitmap)
	{
		if (format == PixelFormat.Format8bppIndexed)
		{
			ColorPalette palette = bitmap.Palette;
			for (int i = 0; i < 256; i++)
			{
				palette.Entries[i] = Color.FromArgb((byte)i, (byte)i, (byte)i);
			}
			bitmap.Palette = palette;
		}
	}
}
