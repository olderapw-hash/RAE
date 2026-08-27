using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using PhotoSauce.MagicScaler;

namespace RAE;

public class SauceImageResizer
{
	public Bitmap Resize(Bitmap image, int width, int height)
	{
		ProcessImageSettings settings = new ProcessImageSettings
		{
			Width = width,
			Height = height,
			EncoderOptions = default(PngEncoderOptions)
		};
		using MemoryStream memoryStream = new MemoryStream();
		image.Save(memoryStream, ImageFormat.Png);
		memoryStream.Position = 0L;
		MemoryStream memoryStream2 = new MemoryStream();
		MagicImageProcessor.ProcessImage(memoryStream, memoryStream2, settings);
		memoryStream2.Position = 0L;
		return new Bitmap(memoryStream2);
	}
}
