using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 2048)]
[UnsafeValueType]
[CLSCompliant(false)]
[NativeCppClass]
public struct ITEMDATA
{
	[StructLayout(LayoutKind.Sequential, Size = 24)]
	[CLSCompliant(false)]
	[UnsafeValueType]
	[NativeCppClass]
	public struct addon
	{
	}
}
