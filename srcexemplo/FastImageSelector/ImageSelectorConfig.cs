using System;
using System.Drawing;

namespace FastImageSelector;

public class ImageSelectorConfig
{
	public Size ImageSize { get; set; }

	public int TotalImageCount { get; }

	public int? HImageCount { get; set; }

	public int? VImageCount { get; set; }

	public Func<int, Image> ImageGetter { get; set; }

	public ImageSelectorConfig(Size imageSize, int totalImageCount, int? hImageCount, int? vImageCount, Func<int, Image> imageGetter)
	{
		ImageSize = imageSize;
		TotalImageCount = totalImageCount;
		HImageCount = hImageCount;
		VImageCount = vImageCount;
		ImageGetter = imageGetter;
	}
}
