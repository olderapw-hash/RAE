using System.IO;

namespace package;

public class Functions
{
	public static FileInfo[] GetFileTable(string PackagePath, string GameMode)
	{
		Package package = new Package(PackagePath, Keys.SetKeys(GameMode));
		int num = -272;
		package.Seek(-4L, SeekOrigin.End);
		int num2 = package.ReadInt32();
		if (num2 == 131075)
		{
			num = -280;
		}
		package.Seek(-8L, SeekOrigin.End);
		int num3 = package.ReadInt32();
		package.Seek(num, SeekOrigin.End);
		long num4 = ((num2 != 131075) ? ((uint)((int)package.ReadUInt32() ^ package.key.KEY_1)) : (package.ReadInt64() ^ package.key.KEY_1));
		package.Seek(num4, SeekOrigin.Begin);
		BinaryReader tableStream = new BinaryReader(new MemoryStream(package.ReadBytes((int)(package.GetLenght() - num4 - 280))));
		FileInfo[] array = new FileInfo[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = FileInfo.Read(tableStream, num2, package.key);
		}
		package.Dispose();
		return array;
	}

	public static MemoryStream GetFile(FileInfo[] FileTable, string PackagePath, string GameMode, string File)
	{
		Package package = new Package(PackagePath, Keys.SetKeys(GameMode));
		for (int i = 0; i < FileTable.Length; i++)
		{
			if (File.ToLower() == FileTable[i].Path.ToLower())
			{
				package.Seek(FileTable[i].Offset, SeekOrigin.Begin);
				byte[] array = package.ReadBytes(FileTable[i].CompressedSize);
				if (FileTable[i].CompressedSize < FileTable[i].Size)
				{
					package.Dispose();
					return new MemoryStream(Zlib.Decompress(array, FileTable[i].Size));
				}
				package.Dispose();
				return new MemoryStream(array);
			}
		}
		package.Dispose();
		return new MemoryStream();
	}
}
