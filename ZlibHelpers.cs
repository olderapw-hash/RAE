using ICSharpCode.SharpZipLib.Zip.Compression;
using ZLibNet;

public class ZlibHelpers
{
	public static byte[] CompressDataZlib(byte[] data)
	{
		return DeflateCompressor.CompressZlib(data);
	}

	public static byte[] Uncompress_SharpZipLib(byte[] packed, int resultSize)
	{
		Inflater inflater = new Inflater(noHeader: false);
		inflater.SetInput(packed);
		byte[] array = new byte[resultSize];
		inflater.Inflate(array);
		return array;
	}
}
