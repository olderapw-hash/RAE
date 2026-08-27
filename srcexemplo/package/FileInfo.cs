using System;
using System.IO;
using System.Text;

namespace package;

public class FileInfo
{
	public string Path { get; set; }

	public long Offset { get; set; }

	public int v3p1 { get; set; }

	public int Size { get; set; }

	public int CompressedSize { get; set; }

	public int v3p2 { get; set; }

	public int unk { get; set; }

	public FileInfo()
	{
	}

	public FileInfo(byte[] bytes, int version)
	{
		ReadFile(bytes, version);
	}

	public static FileInfo Read(BinaryReader TableStream, int Version, Keys Key)
	{
		int count = TableStream.ReadInt32() ^ Key.KEY_1;
		TableStream.ReadInt32();
		return new FileInfo(TableStream.ReadBytes(count), Version);
	}

	public void ReadFile(byte[] bytes, int version)
	{
		int num = 276;
		if (version == 131075)
		{
			num = 288;
		}
		if (bytes.Length < num)
		{
			bytes = Zlib.Decompress(bytes, num);
		}
		BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		Path = Encoding.GetEncoding(936).GetString(binaryReader.ReadBytes(260)).Split(new string[1] { "\0" }, StringSplitOptions.RemoveEmptyEntries)[0].Replace("/", "\\");
		if (version == 131075)
		{
			v3p1 = binaryReader.ReadInt32();
			Offset = binaryReader.ReadInt64();
		}
		else
		{
			Offset = binaryReader.ReadUInt32();
		}
		Size = binaryReader.ReadInt32();
		CompressedSize = binaryReader.ReadInt32();
		if (version == 131075)
		{
			v3p2 = binaryReader.ReadInt32();
		}
		unk = binaryReader.ReadInt32();
		binaryReader.Close();
	}

	public byte[] WriteFile(int CompressionLevel, int version)
	{
		int num = 276;
		if (version == 131075)
		{
			num = 288;
		}
		byte[] array = new byte[num];
		MemoryStream output = new MemoryStream(array);
		BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(Encoding.GetEncoding("GB2312").GetBytes(Path.Replace("/", "\\")));
		binaryWriter.BaseStream.Seek(260L, SeekOrigin.Begin);
		if (version == 131075)
		{
			binaryWriter.Write(v3p1);
			binaryWriter.Write(Offset);
		}
		else
		{
			binaryWriter.Write((uint)Offset);
		}
		binaryWriter.Write(Size);
		binaryWriter.Write(CompressedSize);
		if (version == 131075)
		{
			binaryWriter.Write(v3p2);
		}
		binaryWriter.Write(unk);
		binaryWriter.BaseStream.Seek(0L, SeekOrigin.Begin);
		binaryWriter.Close();
		byte[] array2 = Zlib.Compress(array, CompressionLevel);
		return (array2.Length < num) ? array2 : array;
	}
}
