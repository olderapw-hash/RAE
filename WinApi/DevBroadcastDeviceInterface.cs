using System;
using System.Runtime.InteropServices;

namespace WinApi;

[StructLayout(LayoutKind.Sequential)]
internal class DevBroadcastDeviceInterface
{
	public int Size;

	public int DeviceType;

	public int Reserved;

	public Guid ClassGuid;

	public short Name;
}
