using System;
using System.Runtime.InteropServices;

namespace MppcLibrary;

public class pw_mppc_unmanaged_dll : pw_mppc
{
	private const string _dll_file = "D:\\VisualStudio\\Files\\_OLD_2017\\exlib\\Debug\\exlib.dll";

	[DllImport("D:\\VisualStudio\\Files\\_OLD_2017\\exlib\\Debug\\exlib.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern uint CompressBound(uint sourcelen);

	[DllImport("D:\\VisualStudio\\Files\\_OLD_2017\\exlib\\Debug\\exlib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Compress2")]
	public unsafe static extern int compress2(void* dst, ref int dst_len, void* src, int src_len);

	[DllImport("D:\\VisualStudio\\Files\\_OLD_2017\\exlib\\Debug\\exlib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Compress")]
	private unsafe static extern int compress(void* dst, ref int dst_len, void* src, int src_len);

	[DllImport("D:\\VisualStudio\\Files\\_OLD_2017\\exlib\\Debug\\exlib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Decompress2")]
	private unsafe static extern int decompress2(void* dst, ref int dst_len, void* src, int src_len);

	[DllImport("D:\\VisualStudio\\Files\\_OLD_2017\\exlib\\Debug\\exlib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Decompress")]
	private unsafe static extern int decompress(void* dst, ref int dst_len, void* src, int src_len);

	public static uint compressBound(uint sourcelen)
	{
		return sourcelen * 9 / 8 + 1 + 2 + 3;
	}

	public unsafe byte[] compress(byte[] buffer)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(102400);
		IntPtr intPtr2 = Marshal.AllocHGlobal(16384);
		Marshal.Copy(buffer, 0, intPtr, buffer.Length);
		int num = buffer.Length;
		int dst_len = (int)compressBound((uint)num);
		bool flag = ((num > 8192) ? (compress2((void*)intPtr2, ref dst_len, (void*)intPtr, num) == 0) : (compress((void*)intPtr2, ref dst_len, (void*)intPtr, num) == 0));
		Marshal.FreeHGlobal(intPtr);
		if (flag)
		{
			byte[] array = new byte[dst_len];
			Marshal.Copy(intPtr2, array, 0, array.Length);
			Marshal.FreeHGlobal(intPtr2);
			return array;
		}
		Marshal.FreeHGlobal(intPtr2);
		return buffer;
	}

	public unsafe byte[] decompress(byte[] buffer, int dataSize)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(16384);
		IntPtr intPtr2 = Marshal.AllocHGlobal(102400);
		Marshal.Copy(buffer, 0, intPtr, buffer.Length);
		int src_len = buffer.Length;
		int dst_len = dataSize;
		int num = ((dst_len <= 8192) ? decompress((void*)intPtr2, ref dst_len, (void*)intPtr, src_len) : decompress2((void*)intPtr2, ref dst_len, (void*)intPtr, src_len));
		Marshal.FreeHGlobal(intPtr);
		if (num == -1)
		{
			Marshal.FreeHGlobal(intPtr2);
			return null;
		}
		byte[] array = new byte[dst_len];
		Marshal.Copy(intPtr2, array, 0, array.Length);
		Marshal.FreeHGlobal(intPtr2);
		return array;
	}
}
