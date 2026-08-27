using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Ionic.Zlib;

namespace PCKManager;

public static class Help
{
	public static string AfterFirst(this string value, char delimiter)
	{
		return value.Substring((value.Split(delimiter)[0] + delimiter).Length);
	}

	public static string AfterLast(this string value, char delimiter)
	{
		return value.Split(delimiter)[value.Split(delimiter).Length - 1];
	}

	public static string BeforeFirst(this string value, char delimiter)
	{
		return value.Split(delimiter)[0];
	}

	public static string BeforeLast(this string value, char delimiter)
	{
		return value.TrimEnd(string.Format(delimiter + value.Split(delimiter)[value.Split(delimiter).Length - 1]).ToCharArray());
	}

	public static string Append(this string value, string delimiter)
	{
		return value + delimiter;
	}

	public static string Mid(this string value, int length)
	{
		return value.Substring(length);
	}

	public static byte[] ConvertTo(this string value, Encoding encoding)
	{
		return encoding.GetBytes(value);
	}

	public static byte[] FillPath(this byte[] value)
	{
		Array.Resize(ref value, 260);
		return value;
	}

	public static byte[] ZlibCompress(byte[] buffer, CompressionLevel level)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (ZlibStream zlibStream = new ZlibStream(memoryStream, CompressionMode.Compress, level))
		{
			zlibStream.Write(buffer, 0, buffer.Length);
		}
		return memoryStream.ToArray();
	}

	public static byte[] ZlibCompress(byte[] buffer)
	{
		return ZlibCompress(buffer, CompressionLevel.BestSpeed);
	}

	public static byte[] ZlibDecompress(byte[] buffer, uint sizeDecompressed)
	{
		using MemoryStream stream = new MemoryStream(buffer);
		using ZlibStream zlibStream = new ZlibStream(stream, CompressionMode.Decompress);
		byte[] array = new byte[sizeDecompressed];
		zlibStream.Read(array, 0, (int)sizeDecompressed);
		return array;
	}

	public static void CreatePath(string rootDirectory, string subPath)
	{
		rootDirectory = rootDirectory.Append("\\");
		subPath = subPath.Replace("/", "\\");
		while (subPath.Contains("\\"))
		{
			rootDirectory = rootDirectory.Append(subPath.BeforeFirst('\\') + "\\");
			subPath = subPath.AfterFirst('\\');
			if (!Directory.Exists(rootDirectory))
			{
				Directory.CreateDirectory(rootDirectory);
			}
		}
	}

	public static IEnumerable<string> GetListFiles(string path, string pattern, SearchOption so)
	{
		try
		{
			return Directory.EnumerateDirectories(path).SelectMany((string x) => GetListFiles(x, pattern, so)).Concat(Directory.EnumerateFiles(path, pattern));
		}
		catch (UnauthorizedAccessException)
		{
			return Enumerable.Empty<string>();
		}
	}

	public static bool Compare(byte[] buffer1, byte[] buffer2, uint length)
	{
		for (uint num = 0u; num < length; num++)
		{
			if (buffer1[num] != buffer2[num])
			{
				return false;
			}
		}
		return true;
	}

	public static string EncodeBase64Entry(string decodedPath, Encoding encoding)
	{
		string text = "";
		while (decodedPath.Contains("\\"))
		{
			string value = decodedPath.AfterLast('\\');
			value = Base64Encode(value, encoding);
			text = "\\" + value + text;
			decodedPath = decodedPath.BeforeLast('\\');
		}
		return text;
	}

	public static string DecodeBase64Entry(string encodedPath, Encoding encoding)
	{
		string text = "";
		while (encodedPath.Contains("\\"))
		{
			string value = encodedPath.AfterLast('\\');
			value = Base64Decode(value, encoding);
			text = "\\" + value + text;
			encodedPath = encodedPath.BeforeLast('\\');
		}
		return text;
	}

	public static string Base64Encode(string value, Encoding encoding)
	{
		return Convert.ToBase64String(encoding.GetBytes(value));
	}

	public static string Base64Decode(string value, Encoding encoding)
	{
		return encoding.GetString(Convert.FromBase64String(value));
	}
}
