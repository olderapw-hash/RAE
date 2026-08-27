using System.Runtime.InteropServices;

namespace PCKManager;

public static class ExtensionsX
{
	public static T ReadStruct<T>(this byte[] bytes)
	{
		GCHandle gCHandle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		T result = (T)Marshal.PtrToStructure(gCHandle.AddrOfPinnedObject(), typeof(T));
		gCHandle.Free();
		return result;
	}
}
