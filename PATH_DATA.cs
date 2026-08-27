using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using RAE;
using RSGlobal;

public class PATH_DATA
{
	public uint TimeStamp;

	public int Count;

	public IDictionary<uint, string> Paths;

	public string fn;

	public bool FileChanged;

	public uint last_id;

	public PATH_DATA(string fn)
	{
		FileChanged = false;
		Load(fn);
	}

	public void Load(string fn)
	{
		if (fn != null && File.Exists(fn))
		{
			this.fn = fn;
			FileStream fileStream = File.OpenRead(fn);
			BinaryReader binaryReader = new BinaryReader(fileStream);
			TimeStamp = binaryReader.ReadUInt32();
			Paths = new Dictionary<uint, string>(Count = binaryReader.ReadInt32());
			int num = 0;
			if (0 < Count)
			{
				int count2;
				do
				{
					uint key = binaryReader.ReadUInt32();
					int count = binaryReader.ReadInt32();
					byte[] bytes = binaryReader.ReadBytes(count);
					Paths.Add(key, RAE.RSGlobal.ToStringGBK(bytes));
					count2 = Count;
					if (num == count2 - 1)
					{
						last_id = key;
					}
					num++;
				}
				while (num < count2);
			}
			binaryReader.Close();
			fileStream.Close();
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public void Save()
	{
		if (!FileChanged)
		{
			return;
		}
		if (File.Exists(fn))
		{
			File.Copy(fn, fn + ".bak", overwrite: true);
		}
		FileStream fileStream = File.OpenWrite(fn);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		binaryWriter.Write(TimeStamp);
		binaryWriter.Write(CommonStorage.ValidateValue(Paths.Count));
		foreach (KeyValuePair<uint, string> path in Paths)
		{
			ValueType valueType = path;
			binaryWriter.Write(((KeyValuePair<uint, string>)(object)valueType).Key);
			byte[] array = global::RSGlobal.RSGlobal.ToBytesGBK(((KeyValuePair<uint, string>)(object)valueType).Value);
			binaryWriter.Write(array.Length);
			binaryWriter.Write(array);
		}
		binaryWriter.Close();
		fileStream.Close();
		FileChanged = false;
	}

	public unsafe string GetPath(uint id, bool* path_found)
	{
		string text = null;
		*path_found = false;
		if (id == 0)
		{
			return "";
		}
		IDictionary<uint, string> paths = Paths;
		if (paths == null)
		{
			string result = id + " [path.data not loaded]";
			GC.KeepAlive(this);
			return result;
		}
		text = null;
		if (paths.TryGetValue(id, out text))
		{
			*path_found = true;
		}
		else
		{
			text = id + " [NOT FOUND]";
		}
		GC.KeepAlive(this);
		return text;
	}

	public unsafe string GetPath(uint id)
	{
		bool flag = default(bool);
		return GetPath(id, &flag);
	}

	public uint GetPathID(string path, [MarshalAs(UnmanagedType.U1)] bool bContains)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			IDictionary<uint, string> paths = Paths;
			if (paths != null)
			{
				foreach (KeyValuePair<uint, string> item in paths)
				{
					ValueType valueType = item;
					if (((KeyValuePair<uint, string>)(object)valueType).Value != null)
					{
						int num = ((path == ((KeyValuePair<uint, string>)(object)valueType).Value || (bContains && ((KeyValuePair<uint, string>)(object)valueType).Value.Contains(path))) ? 1 : 0);
						if ((byte)num != 0)
						{
							uint key = ((KeyValuePair<uint, string>)(object)valueType).Key;
							GC.KeepAlive(this);
							return key;
						}
					}
				}
				GC.KeepAlive(this);
				return AddNew(GetUniqueID(), path);
			}
		}
		return 0u;
	}

	public uint GetPathID(string path)
	{
		return GetPathID(path, bContains: false);
	}

	public uint AddNew(uint id, string path)
	{
		Paths.Add(id, path);
		Count++;
		FileChanged = true;
		return id;
	}

	public uint AddNew(string path)
	{
		return AddNew(GetUniqueID(), path);
	}

	public uint GetUniqueID()
	{
		uint num = ++last_id;
		if (Paths.ContainsKey(num))
		{
			do
			{
				num = ++last_id;
			}
			while (Paths.ContainsKey(num));
		}
		return num;
	}
}
