using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using RSGlobal;

public class HDD
{
	public string InterfaceType;

	public string Model;

	public ulong Size;

	public string SerialNumber_DiskDrive;

	public string SerialNumber;

	public string real_sn;

	public string DeviceID;

	public string PNPDeviceID;

	public uint Signature;

	public uint Index;

	public bool IsPrimary;

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator ==(HDD left, HDD right)
	{
		if ((object)left == right)
		{
			return true;
		}
		if ((object)left == null || (object)right == null)
		{
			return false;
		}
		return left.InterfaceType == right.InterfaceType && RemoveModelTrash(left.Model) == RemoveModelTrash(right.Model) && left.Size == right.Size && left.SerialNumber == right.SerialNumber;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool operator !=(HDD left, HDD right)
	{
		return !(left == right);
	}

	public override bool Equals(object obj)
	{
		if (obj is HDD hDD)
		{
			return this == hDD;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(InterfaceType, RemoveModelTrash(Model), Size, SerialNumber);
	}

	public static string RemoveModelTrash(string model)
	{
		model = model.Replace(" ATA Device", "");
		model = model.Replace(" USB Device", "");
		model = model.Replace(" SATA Disk Device", "");
		return model.Replace(" SCSI Disk Device", "");
	}

	public static string GetRealSN(string clean_sn)
	{
		if (string.IsNullOrWhiteSpace(clean_sn))
		{
			return clean_sn;
		}
		string text = clean_sn;
		if (clean_sn.Contains("2020"))
		{
			if (clean_sn.Length % 2 == 0 && global::RSGlobal.RSGlobal.IsHexString(clean_sn))
			{
				List<byte> list = new List<byte>();
				int num = 0;
				if (0 < clean_sn.Length)
				{
					do
					{
						byte item = Convert.ToByte(clean_sn.Substring(num, 2), 16);
						if (num + 2 + 1 < clean_sn.Length)
						{
							byte item2 = Convert.ToByte(clean_sn.Substring(num + 2, 2), 16);
							list.Add(item2);
						}
						list.Add(item);
						num += 4;
					}
					while (num < clean_sn.Length);
				}
				text = Encoding.UTF8.GetString(list.ToArray());
			}
			else
			{
				text = clean_sn;
			}
		}
		if (text.StartsWith("-"))
		{
			text = text.Substring(1);
		}
		return text;
	}
}
