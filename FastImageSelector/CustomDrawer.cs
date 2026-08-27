using System.Drawing;
using System.Drawing.Drawing2D;

namespace FastImageSelector;

public static class CustomDrawer
{
	public static Image CreateRectangle(Size size, Color color)
	{
		Bitmap bitmap = new Bitmap(size.Width, size.Height);
		Rectangle rect = new Rectangle(0, 0, size.Width, size.Height);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.FillRectangle(new SolidBrush(color), rect);
		graphics.Flush();
		return bitmap;
	}

	public static Image CreateStrokedRectangle(Size size, Color color, int width = 2)
	{
		Bitmap bitmap = new Bitmap(size.Width, size.Height);
		Rectangle rect = new Rectangle(0, 0, size.Width, size.Height);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.FillRectangle(new SolidBrush(Color.Transparent), rect);
		graphics.DrawRectangle(new Pen(color, width), rect);
		graphics.Flush();
		return bitmap;
	}

	public static Image DrawCheck(Size size, Image image)
	{
		Bitmap bitmap = new Bitmap(image);
		Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.DrawString("✓", layoutRectangle: new RectangleF(0f, 0f, size.Width, size.Height), font: new Font("Segoe UI", (float)size.Height / 2f), brush: Brushes.Black);
		graphics.DrawString("✓", layoutRectangle: new RectangleF((float)size.Width / 3f, 0f, size.Width, size.Height), font: new Font("Segoe UI", (float)size.Height / 2f), brush: Brushes.White);
		graphics.Flush();
		return bitmap;
	}
}
