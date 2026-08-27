using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RAE;

public class RSExeModifier
{
	public static CommonStorage CStorage;

	public string FileName;

	public bool FileLoaded = false;

	public string AllText;

	public byte[] AllBytes;

	public FileStream fs;

	public BinaryWriter bw;

	public RSExeModifier(string FileName)
	{
		this.FileName = FileName;
		FileLoaded = Open();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Open()
	{
		try
		{
			AllBytes = File.ReadAllBytes(FileName);
			bw = new BinaryWriter(fs = File.OpenWrite(FileName));
			fs.Position = 0L;
			return true;
		}
		catch (Exception ex)
		{
			object[] vars = new object[2] { ex.Message, FileName };
			if (TextStorage.TEXTS.ShowMessage(631, MessageBoxButtons.RetryCancel, MessageBoxIcon.Exclamation, vars) == DialogResult.Retry)
			{
				return Open();
			}
			return false;
		}
	}

	public void Close()
	{
		bw.Close();
		fs.Close();
		AllText = null;
		AllBytes = null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SeekToMarker(byte[] marker, int position, [MarshalAs(UnmanagedType.U1)] bool IsMask, byte MaskChar)
	{
		int num = BinarySearch(AllBytes, marker, position, IsMask, MaskChar);
		if (num > -1)
		{
			fs.Seek((nint)marker.LongLength + num, SeekOrigin.Begin);
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SeekToMarker(byte[] marker, int position, [MarshalAs(UnmanagedType.U1)] bool IsMask)
	{
		return SeekToMarker(marker, position, IsMask, 173);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SeekToMarker(byte[] marker, [MarshalAs(UnmanagedType.U1)] bool IsMask)
	{
		return SeekToMarker(marker, 0, IsMask, 173);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SeekToMarker(byte[] marker, int position)
	{
		return SeekToMarker(marker, position, IsMask: false, 0);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool SeekToMarker(byte[] marker)
	{
		return SeekToMarker(marker, 0, IsMask: false, 0);
	}

	public int BinarySearch(byte[] arr, byte[] needle, int start_index, [MarshalAs(UnmanagedType.U1)] bool IsMask, byte MaskChar)
	{
		int num = arr.Length;
		int num2 = num;
		int num3 = needle.Length;
		int num4 = start_index;
		int num5 = num;
		if (start_index < num5)
		{
			byte b = needle[0];
			do
			{
				if (arr[num4] == b || (IsMask && b == MaskChar))
				{
					int num6 = 1;
					if (1 < num3)
					{
						while (num4 + num6 < num2)
						{
							byte b2 = needle[num6];
							if (arr[num4 + num6] != b2 && (!IsMask || b2 != MaskChar))
							{
								break;
							}
							num6++;
							if (num6 >= num3)
							{
								break;
							}
						}
					}
					if (num6 == num3)
					{
						return num4;
					}
				}
				num4++;
			}
			while (num4 < num5);
		}
		return -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool Write(byte[] marker, int value)
	{
		if (SeekToMarker(marker, 0, IsMask: false, 0))
		{
			bw.Write(value);
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ReplaceASCII(string oldValue, string newValue)
	{
		bool flag = false;
		bool result = false;
		while (true)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(oldValue);
			byte[] buffer = ((newValue.Length < oldValue.Length) ? RAE.RSGlobal.ToBytesA(newValue, oldValue.Length) : Encoding.ASCII.GetBytes(newValue));
			fs.Position = 0L;
			int position = (int)fs.Position;
			if (!SeekToMarker(bytes, position, IsMask: false, 0))
			{
				if (flag)
				{
					break;
				}
				flag = true;
				oldValue = RAE.RSGlobal.WithCapitalLetter(oldValue);
				continue;
			}
			result = true;
			int position3;
			do
			{
				long num = bytes.LongLength;
				long position2 = fs.Position - num;
				fs.Position = position2;
				bw.Write(buffer);
				position3 = (int)fs.Position;
			}
			while (SeekToMarker(bytes, position3, IsMask: false, 0));
			break;
		}
		GC.KeepAlive(this);
		return result;
	}

	public byte[] ReadBytes(int count)
	{
		byte[] array = new byte[count];
		int sourceIndex = (int)fs.Position;
		Array.Copy(AllBytes, sourceIndex, array, 0, count);
		GC.KeepAlive(this);
		return array;
	}
}
