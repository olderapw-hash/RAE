using System;
using System.IO;

namespace package;

public class Package : IDisposable
{
	protected BufferedStream pck = null;

	protected BufferedStream pkx = null;

	protected BufferedStream pkx1 = null;

	private string path = "";

	public long Position = 0L;

	public Keys key = new Keys();

	private const uint PCK_MAX_SIZE = 2147483392u;

	private const int BUFFER_SIZE = 33554432;

	public Package(string path, Keys key = null)
	{
		this.path = path;
		if (key != null)
		{
			this.key = key;
		}
		pck = new BufferedStream(new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite), 33554432);
		if (File.Exists(path.Replace(".pck", ".pkx")) && Path.GetExtension(path) != ".cup")
		{
			pkx = new BufferedStream(new FileStream(path.Replace(".pck", ".pkx"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite), 33554432);
			if (File.Exists(path.Replace(".pck", ".pkx1")) && Path.GetExtension(path) != ".cup")
			{
				pkx1 = new BufferedStream(new FileStream(path.Replace(".pck", ".pkx1"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite), 33554432);
			}
		}
	}

	public void Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			Position = offset;
			break;
		case SeekOrigin.Current:
			Position += offset;
			break;
		case SeekOrigin.End:
			Position = GetLenght() + offset;
			break;
		}
		if (Position < pck.Length)
		{
			pck.Seek(Position, SeekOrigin.Begin);
		}
		else if (Position < pck.Length + pkx.Length)
		{
			pkx.Seek(Position - pck.Length, SeekOrigin.Begin);
		}
		else
		{
			pkx1.Seek(Position - (pck.Length + pkx.Length), SeekOrigin.Begin);
		}
	}

	public long GetLenght()
	{
		if (pkx1 != null)
		{
			return pck.Length + pkx.Length + pkx1.Length;
		}
		if (pkx != null)
		{
			return pck.Length + pkx.Length;
		}
		return pck.Length;
	}

	public static int GetFilesCount(Package package)
	{
		package.Seek(-8L, SeekOrigin.End);
		return package.ReadInt32();
	}

	public byte[] ReadBytes(int count)
	{
		byte[] array = new byte[count];
		int num = 0;
		if (Position < pck.Length)
		{
			num = pck.Read(array, 0, count);
			if (num < count && pkx != null)
			{
				pkx.Seek(0L, SeekOrigin.Begin);
				num += pkx.Read(array, num, count - num);
				if (num < count && pkx1 != null)
				{
					pkx1.Seek(0L, SeekOrigin.Begin);
					num += pkx1.Read(array, num, count - num);
				}
			}
		}
		else if (Position > pck.Length && pkx != null)
		{
			if (Position > pck.Length + pkx.Length && pkx1 != null)
			{
				num = pkx1.Read(array, 0, count);
			}
			else
			{
				num = pkx.Read(array, 0, count);
			}
		}
		Position += count;
		return array;
	}

	public void WriteBytes(byte[] array)
	{
		if (Position + array.Length < 2147483392)
		{
			pck.Write(array, 0, array.Length);
		}
		else if (Position + array.Length > 4294966784u)
		{
			if (pkx1 == null)
			{
				pkx1 = new BufferedStream(new FileStream(path.Replace(".pck", ".pkx1"), FileMode.Create, FileAccess.ReadWrite), 33554432);
			}
			if (Position > 4294966784u)
			{
				pkx1.Write(array, 0, array.Length);
			}
			else
			{
				if (pkx1 == null)
				{
					pkx1 = new BufferedStream(new FileStream(path.Replace(".pck", ".pkx1"), FileMode.Create, FileAccess.ReadWrite), 33554432);
				}
				pkx.Write(array, 0, (int)(4294966784u - Position));
				pkx1.Write(array, (int)(4294966784u - Position), array.Length - (int)(4294966784u - Position));
			}
		}
		else if (Position + array.Length > 2147483392)
		{
			if (pkx == null)
			{
				pkx = new BufferedStream(new FileStream(path.Replace(".pck", ".pkx"), FileMode.Create, FileAccess.ReadWrite), 33554432);
			}
			if (Position > 2147483392)
			{
				pkx.Write(array, 0, array.Length);
			}
			else
			{
				if (pkx == null)
				{
					pkx = new BufferedStream(new FileStream(path.Replace(".pck", ".pkx"), FileMode.Create, FileAccess.ReadWrite), 33554432);
				}
				pck.Write(array, 0, (int)(2147483392 - Position));
				pkx.Write(array, (int)(2147483392 - Position), array.Length - (int)(2147483392 - Position));
			}
		}
		Position += array.Length;
	}

	public uint ReadUInt32()
	{
		return BitConverter.ToUInt32(ReadBytes(4), 0);
	}

	public int ReadInt32()
	{
		return BitConverter.ToInt32(ReadBytes(4), 0);
	}

	public long ReadInt64()
	{
		return BitConverter.ToInt64(ReadBytes(8), 0);
	}

	public void WriteInt16(short value)
	{
		WriteBytes(BitConverter.GetBytes(value));
	}

	public void WriteInt32(int value)
	{
		WriteBytes(BitConverter.GetBytes(value));
	}

	public void WriteUInt32(uint value)
	{
		WriteBytes(BitConverter.GetBytes(value));
	}

	public void WriteInt64(long value)
	{
		WriteBytes(BitConverter.GetBytes(value));
	}

	public void Dispose()
	{
		pck?.Close();
		pkx?.Close();
		pkx1?.Close();
	}
}
