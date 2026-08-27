using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace RAE;

public class NativeImageResizer : IImageResizer
{
	private readonly Bitmap _image;

	public NativeImageResizer(Bitmap image)
	{
		_image = image;
	}

	public Bitmap Resize(int width, int height)
	{
		Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.SmoothingMode = SmoothingMode.HighQuality;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.DrawImage(_image, 0, 0, width, height);
		return bitmap;
	}
}
