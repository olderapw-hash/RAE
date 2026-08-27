using System.Drawing;

namespace RAE;

public interface IImageResizer
{
	Bitmap Resize(int width, int height);
}
