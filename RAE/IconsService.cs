using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Pfim;

namespace RAE;

public class IconsService
{
	public class IconsInfo
	{
		public int IconWidth { get; set; }

		public int IconHeight { get; set; }

		public int LinesCount { get; set; }

		public int IconsPerLine { get; set; }

		public int IconsCount { get; set; }

		public List<string> IconsNames { get; set; } = new List<string>();

		public Dictionary<string, int> IconsNamesDict { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
	}

	public class IconReadResult
	{
		public IconsInfo IconsInfo { get; set; }

		public int AdaptedIconsPerLine { get; set; }

		public Dictionary<string, Bitmap> Icons { get; set; }

		public Bitmap? ScreenAdapted { get; set; }

		public IconReadResult(IconsInfo iconsInfo, int adaptedIconsPerLine, Dictionary<string, Bitmap> icons, Bitmap? screenAdapted)
		{
			IconsInfo = iconsInfo;
			AdaptedIconsPerLine = adaptedIconsPerLine;
			Icons = icons;
			ScreenAdapted = screenAdapted;
		}
	}

	public IconReadResult ReadIconsAndRebuild(Stream iconListDdsStream, Stream iconListTxtStream, int preferredIconsPerLine, AdaptedImageStrategy adaptedImageStrategy, int adaptedImageIconsLimit)
	{
		IconsInfo iconsInfo = LoadIconsInfo(iconListTxtStream);
		Dictionary<string, Bitmap> icons;
		using (Dds dds = Dds.Create(iconListDdsStream, new PfimConfig()))
		{
			icons = ParseIcons(dds.Data, dds.Width, dds.Height, PfimImageReader.GetPixelFormat(dds.Format), iconsInfo.IconsNames, iconsInfo.LinesCount, iconsInfo.IconsPerLine, iconsInfo.IconsCount, iconsInfo.IconWidth, iconsInfo.IconHeight);
		}
		GC.Collect();
		if (adaptedImageStrategy == AdaptedImageStrategy.Force || (adaptedImageStrategy == AdaptedImageStrategy.Auto && iconsInfo.IconsCount < adaptedImageIconsLimit))
		{
			int num = CalculateAdaptedIconsPerLine(preferredIconsPerLine, iconsInfo);
			Bitmap screenAdapted = CreateScreenAdaptedImageUnsafe(icons, iconsInfo.IconsNames, iconsInfo.IconsCount, iconsInfo.IconWidth, iconsInfo.IconHeight, num);
			return new IconReadResult(iconsInfo, num, icons, screenAdapted);
		}
		return new IconReadResult(iconsInfo, iconsInfo.IconsPerLine, icons, null);
	}

	private static int CalculateAdaptedIconsPerLine(int preferredIconsPerLine, IconsInfo iconsInfo)
	{
		int result = preferredIconsPerLine;
		if ((iconsInfo.IconsCount / preferredIconsPerLine + ((iconsInfo.IconsCount % preferredIconsPerLine != 0) ? 1 : 0)) * iconsInfo.IconHeight > 65500)
		{
			result = CalculateMinRequiredIconsPerLine(iconsInfo.IconsCount, iconsInfo.IconWidth, iconsInfo.IconHeight);
		}
		return result;
	}

	public IconsInfo LoadIconsInfo(Stream iconListTxtStream)
	{
		using StreamReader streamReader = new StreamReader(iconListTxtStream, Encoding.GetEncoding("gb2312"));
		IconsInfo iconsInfo = new IconsInfo
		{
			IconWidth = Convert.ToInt32(streamReader.ReadLine()),
			IconHeight = Convert.ToInt32(streamReader.ReadLine()),
			LinesCount = Convert.ToInt32(streamReader.ReadLine()),
			IconsPerLine = Convert.ToInt32(streamReader.ReadLine()),
			IconsNames = new List<string>(),
			IconsNamesDict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
		};
		iconsInfo.IconsCount = iconsInfo.LinesCount * iconsInfo.IconsPerLine;
		while (true)
		{
			string text = streamReader.ReadLine();
			if (text == null)
			{
				break;
			}
			string text2 = global::ICONS.NormalizeIconName(text);
			iconsInfo.IconsNames.Add(text2);
			if (!iconsInfo.IconsNamesDict.ContainsKey(text2))
			{
				iconsInfo.IconsNamesDict.Add(text2, iconsInfo.IconsNames.Count - 1);
			}
		}
		iconsInfo.IconsCount = iconsInfo.IconsNames.Count;
		return iconsInfo;
	}

	public Dictionary<string, Bitmap> ParseIcons(byte[] pixelData, int width, int height, PixelFormat format, List<string> iconsNames, int linesCount, int iconsPerLine, int iconsCount, int iconWidth, int iconHeight)
	{
		Dictionary<string, Bitmap> dictionary = new Dictionary<string, Bitmap>(iconsNames.Count + 2, StringComparer.OrdinalIgnoreCase);
		int num = Image.GetPixelFormatSize(format) / 8;
		int stride = width * num;
		int num2 = 0;
		for (int i = 0; i < linesCount; i++)
		{
			for (int j = 0; j < iconsPerLine; j++)
			{
				if (num2 >= iconsCount)
				{
					break;
				}
				string key = iconsNames[num2];
				Bitmap value = CutImage(pixelData, stride, j * iconWidth, i * iconHeight, iconWidth, iconHeight, width, height, num);
				Bitmap previous;
				if (dictionary.TryGetValue(key, out previous) && previous != null)
				{
					previous.Dispose();
				}
				dictionary[key] = value;
				num2++;
			}
		}
		return dictionary;
	}

	private Bitmap CutImage(byte[] pixels, int stride, int x, int y, int width, int height, int imageWidth, int imageHeight, int bytesPerPixel)
	{
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
		for (int i = 0; i < height && y + i < imageHeight; i++)
		{
			int startIndex = (y + i) * stride + x * bytesPerPixel;
			int offset = i * bitmapData.Stride;
			Marshal.Copy(pixels, startIndex, IntPtr.Add(bitmapData.Scan0, offset), width * bytesPerPixel);
		}
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	public unsafe static Bitmap CreateScreenAdaptedImageUnsafe(IDictionary<string, Bitmap> icons, List<string> iconNames, int iconCount, int iconWidth, int iconHeight, int requiredIconsPerLine)
	{
		int width = requiredIconsPerLine * iconWidth;
		int num = (iconCount / requiredIconsPerLine + ((iconCount % requiredIconsPerLine != 0) ? 1 : 0)) * iconHeight;
		if (num > 65500)
		{
			throw new ArgumentException("The resulting image height cannot exceed 65500 pixels (GDI+ limit).");
		}
		Bitmap bitmap = new Bitmap(width, num, PixelFormat.Format32bppArgb);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, num), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
		for (int i = 0; i < iconCount; i++)
		{
			if (!icons.TryGetValue(iconNames[i], out Bitmap value))
			{
				value = icons.Values.First();
			}
			BitmapData bitmapData2 = value.LockBits(new Rectangle(0, 0, iconWidth, iconHeight), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
			byte* ptr = (byte*)(void*)bitmapData.Scan0;
			byte* ptr2 = (byte*)(void*)bitmapData2.Scan0;
			int num2 = i / requiredIconsPerLine * iconHeight;
			int num3 = i % requiredIconsPerLine * iconWidth;
			for (int j = 0; j < iconHeight; j++)
			{
				for (int k = 0; k < iconWidth; k++)
				{
					int num4 = j * bitmapData2.Stride + k * 4;
					int num5 = (num2 + j) * bitmapData.Stride + (num3 + k) * 4;
					ptr[num5] = ptr2[num4];
					ptr[num5 + 1] = ptr2[num4 + 1];
					ptr[num5 + 2] = ptr2[num4 + 2];
					ptr[num5 + 3] = ptr2[num4 + 3];
				}
			}
			value.UnlockBits(bitmapData2);
		}
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	public static Bitmap CreateScreenAdaptedImageSlow(IDictionary<string, Bitmap> icons, List<string> iconNames, int iconCount, int iconWidth, int iconHeight, int requiredIconsPerLine)
	{
		int width = requiredIconsPerLine * iconWidth;
		int num = (iconCount / requiredIconsPerLine + ((iconCount % requiredIconsPerLine != 0) ? 1 : 0)) * iconHeight;
		if (num > 65500)
		{
			throw new ArgumentException("The resulting image height cannot exceed 65500 pixels (GDI+ limit).");
		}
		Bitmap bitmap = new Bitmap(width, num, PixelFormat.Format32bppArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		Rectangle srcRect = new Rectangle(0, 0, iconWidth, iconHeight);
		for (int i = 0; i < iconCount; i++)
		{
			int y = i / requiredIconsPerLine * iconHeight;
			int x = i % requiredIconsPerLine * iconWidth;
			if (!icons.TryGetValue(iconNames[i], out Bitmap value))
			{
				value = icons.Values.First();
			}
			graphics.DrawImage(value, x, y, srcRect, GraphicsUnit.Pixel);
		}
		return bitmap;
	}

	public unsafe Bitmap RebuildImage(byte[] pixelData, int width, int height, PixelFormat format, int totalIcons, int iconsPerLine, int iconWidth, int iconHeight)
	{
		int num = (int)Math.Ceiling((double)totalIcons / (double)iconsPerLine);
		int width2 = iconsPerLine * iconWidth;
		int num2 = num * iconHeight;
		Bitmap bitmap = new Bitmap(width2, num2, format);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width2, num2), ImageLockMode.WriteOnly, format);
		int num3 = Image.GetPixelFormatSize(format) / 8;
		int num4 = width * num3;
		for (int i = 0; i < totalIcons; i++)
		{
			int num5 = i / iconsPerLine;
			int num6 = i % iconsPerLine;
			int num7 = i / iconsPerLine;
			int num8 = i % iconsPerLine;
			for (int j = 0; j < iconHeight; j++)
			{
				int num9 = (num5 * iconHeight + j) * num4 + num6 * iconWidth * num3;
				int num10 = (num7 * iconHeight + j) * bitmapData.Stride + num8 * iconWidth * num3;
				if (num9 < 0 || num9 >= pixelData.Length || num10 < 0 || num10 >= bitmapData.Stride * num2)
				{
					throw new ArgumentOutOfRangeException($"srcY or destY out of range. srcY: {num9}, destY: {num10}");
				}
				Marshal.Copy(pixelData, num9, new IntPtr((byte*)(void*)bitmapData.Scan0 + num10), iconWidth * num3);
			}
		}
		bitmap.UnlockBits(bitmapData);
		return bitmap;
	}

	public static int CalculateMinRequiredIconsPerLine(int iconCount, int iconWidth, int iconHeight)
	{
		return (int)Math.Ceiling((double)iconCount / (65500.0 / (double)iconHeight));
	}
}
