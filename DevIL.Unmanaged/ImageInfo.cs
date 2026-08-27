namespace DevIL.Unmanaged;

public struct ImageInfo
{
	public int BitsPerPixel;

	public int BytesPerPixel;

	public int Channels;

	public CubeMapFace CubeFlags;

	public DataType DataType;

	public int Depth;

	public int Duration;

	public CompressedDataFormat DxtcFormat;

	public int FaceCount;

	public DataFormat Format;

	public int Height;

	public int ImageCount;

	public int LayerCount;

	public int MipMapCount;

	public int OffsetX;

	public int OffsetY;

	public OriginLocation Origin;

	public DataFormat PaletteBaseType;

	public int PaletteBytesPerPixel;

	public int PaletteColumnCount;

	public PaletteType PaletteType;

	public int PlaneSize;

	public int SizeOfData;

	public int Width;

	public bool HasDXTC => DxtcFormat != CompressedDataFormat.None;

	public bool HasPalette => PaletteType != PaletteType.None;

	public bool IsCubeMap
	{
		get
		{
			if (CubeFlags != CubeMapFace.None)
			{
				return CubeFlags != CubeMapFace.SphereMap;
			}
			return false;
		}
	}

	public bool IsSphereMap => CubeFlags == CubeMapFace.SphereMap;
}
