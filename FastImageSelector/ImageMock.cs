using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace FastImageSelector;

internal class ImageMock
{
	private static Dictionary<string, Bitmap> _cache = new Dictionary<string, Bitmap>();

	internal static Bitmap Create(Size size, string text, bool useCache = true)
	{
		if (useCache && _cache.TryGetValue(text, out var value))
		{
			return value;
		}
		Bitmap bitmap = new Bitmap(size.Width, size.Height);
		Rectangle rect = new Rectangle(0, 0, size.Width, size.Height);
		RectangleF layoutRectangle = new RectangleF(0f, 0f, size.Width, size.Height);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.DrawRectangle(Pens.Azure, rect);
		graphics.DrawString(text, new Font("Tahoma", 8f), Brushes.White, layoutRectangle);
		graphics.Flush();
		if (useCache)
		{
			_cache.Add(text, bitmap);
		}
		return bitmap;
	}
}
