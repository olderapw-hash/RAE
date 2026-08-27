using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SevenZip;

namespace RSGlobal;

public class RSCompression
{
	public static string ExePath;

	private static bool IsInitialized;

	private static bool IsAvailable;

	public static void Init()
	{
		if (IsInitialized)
		{
			return;
		}
		IsInitialized = true;
		IsAvailable = false;
		string[] array = new string[4]
		{
			Application.StartupPath + "\\x64\\7z.dll",
			Application.StartupPath + "\\7z.dll",
			Application.StartupPath + "\\bin\\Debug\\net481\\x64\\7z.dll",
			Application.StartupPath + "\\bin\\Debug\\net481\\7z.dll"
		};
		int num = 0;
		if (num >= array.Length)
		{
			return;
		}
		do
		{
			string text = array[num];
			if (File.Exists(text))
			{
				try
				{
					SevenZipBase.SetLibraryPath(text);
					IsAvailable = true;
					break;
				}
				catch
				{
				}
			}
			num++;
		}
		while (num < array.Length);
	}

	public static byte[] CompressData(byte[] data)
	{
		Init();
		if (!IsAvailable)
		{
			return data;
		}
		try
		{
			return SevenZipCompressor.CompressBytes(data);
		}
		catch
		{
			return data;
		}
	}

	public static byte[] DecompressData(byte[] data)
	{
		Init();
		if (!IsAvailable)
		{
			return data;
		}
		try
		{
			return SevenZipExtractor.ExtractBytes(data);
		}
		catch
		{
			return data;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool CompressFiles(string[] FileNames, string ArchiveFN)
	{
		Init();
		if (!IsAvailable)
		{
			return false;
		}
		SevenZipCompressor sevenZipCompressor = new SevenZipCompressor();
		sevenZipCompressor.ArchiveFormat = OutArchiveFormat.SevenZip;
		sevenZipCompressor.CompressionMode = CompressionMode.Create;
		sevenZipCompressor.TempFolderPath = Path.GetTempPath();
		try
		{
			if (File.Exists(ArchiveFN))
			{
				File.Delete(ArchiveFN);
			}
			sevenZipCompressor.CompressionLevel = CompressionLevel.Low;
			sevenZipCompressor.CompressFiles(ArchiveFN, FileNames);
			return File.Exists(ArchiveFN);
		}
		catch
		{
			return false;
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool CompressFile(string FileName, string ArchiveFN)
	{
		return CompressFiles(new string[1] { FileName }, ArchiveFN);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool CompressDir(string Path, string ArchiveFN)
	{
		Init();
		if (!IsAvailable)
		{
			return false;
		}
		SevenZipCompressor sevenZipCompressor = new SevenZipCompressor();
		sevenZipCompressor.ArchiveFormat = OutArchiveFormat.SevenZip;
		sevenZipCompressor.CompressionMode = CompressionMode.Create;
		sevenZipCompressor.TempFolderPath = System.IO.Path.GetTempPath();
		try
		{
			if (File.Exists(ArchiveFN))
			{
				File.Delete(ArchiveFN);
			}
			sevenZipCompressor.CompressionLevel = CompressionLevel.High;
			sevenZipCompressor.CompressDirectory(Path, ArchiveFN, "", "*", recursion: true);
			return File.Exists(ArchiveFN);
		}
		catch
		{
			return false;
		}
	}

	public static byte[] CompressDataFast(byte[] data)
	{
		Init();
		if (!IsAvailable)
		{
			return data;
		}
		SevenZipCompressor sevenZipCompressor = new SevenZipCompressor();
		try
		{
			sevenZipCompressor.CompressionMethod = CompressionMethod.Lzma;
			sevenZipCompressor.CompressionLevel = CompressionLevel.Low;
			MemoryStream memoryStream = new MemoryStream();
			string password = "";
			sevenZipCompressor.CompressStream(new MemoryStream(data), memoryStream, password);
			return memoryStream.ToArray();
		}
		catch
		{
			return data;
		}
	}

	public static byte[] DecompressDataFast(byte[] data)
	{
		Init();
		if (!IsAvailable)
		{
			return data;
		}
		try
		{
			SevenZipExtractor sevenZipExtractor = new SevenZipExtractor(new MemoryStream(data));
			MemoryStream memoryStream = new MemoryStream();
			sevenZipExtractor.ExtractFile(0, memoryStream);
			return memoryStream.ToArray();
		}
		catch
		{
			return data;
		}
	}

	public static void DecompressArchive(string archiveFN, string directory)
	{
		string format = "x \"{0}\" -aoa -o\"{1}\"";
		RSGlobal.ShellHidden(ExePath, string.Format(format, archiveFN, directory));
	}

	public static void DecompressArchive(string archiveFN)
	{
		string format = "x \"{0}\" -aoa";
		RSGlobal.ShellHidden(ExePath, string.Format(format, archiveFN));
	}

	static RSCompression()
	{
		string text = "\\7za.exe";
		ExePath = Application.StartupPath + text;
	}
}
