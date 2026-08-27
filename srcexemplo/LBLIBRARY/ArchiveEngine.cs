using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LBLIBRARY;

public class ArchiveEngine : IDisposable
{
	public List<PCKFileEntry> Files;

	public PCKStream PckFile;

	private int _CompressionLevel = 9;

	private bool disposed;

	public int CompressionLevel
	{
		get
		{
			return _CompressionLevel;
		}
		set
		{
			if (_CompressionLevel != value)
			{
				_CompressionLevel = value;
			}
		}
	}

	public ArchiveEngine(string path)
	{
		PckFile = new PCKStream(path);
		Files = ReadFileTable(PckFile).ToList();
	}

	~ArchiveEngine()
	{
		CleanUp(clean: true);
	}

	public void Dispose()
	{
		Files = null;
		PckFile.Dispose();
		GC.SuppressFinalize(this);
	}

	public int GetFilesCount(PCKStream stream)
	{
		stream.Seek(-8L, SeekOrigin.End);
		return stream.ReadInt32();
	}

	public byte[] ReadFile(PCKStream stream, PCKFileEntry file)
	{
		if (file != null)
		{
			stream.Seek(file.Offset, SeekOrigin.Begin);
			byte[] array = stream.ReadBytes(file.CompressedSize);
			if (file.CompressedSize >= file.Size)
			{
				return array;
			}
			return PCKZlib.Decompress(array, file.Size);
		}
		return new byte[0];
	}

	public PCKFileEntry[] ReadFileTable(PCKStream stream)
	{
		stream.Seek(-8L, SeekOrigin.End);
		int num = stream.ReadInt32();
		stream.Seek(-272L, SeekOrigin.End);
		long offset = (uint)(stream.ReadUInt32() ^ stream.key.KEY_1);
		PCKFileEntry[] array = new PCKFileEntry[num];
		stream.Seek(offset, SeekOrigin.Begin);
		for (int i = 0; i < array.Length; i++)
		{
			int count = stream.ReadInt32() ^ stream.key.KEY_1;
			stream.ReadInt32();
			array[i] = new PCKFileEntry(stream.ReadBytes(count));
		}
		return array;
	}

	private void CleanUp(bool clean)
	{
		if (!disposed && clean)
		{
			PckFile.Dispose();
		}
		disposed = true;
	}
}
