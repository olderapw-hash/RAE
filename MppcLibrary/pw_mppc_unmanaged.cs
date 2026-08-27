using System;
using System.Runtime.InteropServices;

namespace MppcLibrary;

public class pw_mppc_unmanaged : pw_mppc
{
	public static uint compressBound(uint sourcelen)
	{
		return sourcelen * 9 / 8 + 1 + 2 + 3;
	}

	public byte[] compress(byte[] buffer)
	{
		throw new Exception();
	}

	public unsafe byte[] decompress(byte[] buffer, int dataSize)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(16384);
		IntPtr intPtr2 = Marshal.AllocHGlobal(102400);
		Marshal.Copy(buffer, 0, intPtr, buffer.Length);
		int sourceLen = buffer.Length;
		int num = dataSize;
		int num2 = ((num <= 8192) ? mppc_cpp.uncompress((byte*)(void*)intPtr2, &num, (byte*)(void*)intPtr, sourceLen) : mppc_cpp.uncompress2((byte*)(void*)intPtr2, &num, (byte*)(void*)intPtr, sourceLen));
		Marshal.FreeHGlobal(intPtr);
		if (num2 == -1)
		{
			Marshal.FreeHGlobal(intPtr2);
			return null;
		}
		byte[] array = new byte[num];
		Marshal.Copy(intPtr2, array, 0, array.Length);
		Marshal.FreeHGlobal(intPtr2);
		return array;
	}
}
