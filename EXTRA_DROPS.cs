using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using RAE;
using UdE;

public class EXTRA_DROPS
{
	public string FileName;

	public bool FileLoaded = false;

	public bool FileChanged = false;

	public DateTime TimeChange;

	public int version;

	public int TableCount;

	public List<EXTRADROPTABLE> Tables;

	public byte[] BytesAfterEndOfFile;

	public EXTRA_DROPS(string fn)
	{
		Load(fn);
	}

	public void Load(string fn)
	{
		if (!File.Exists(fn))
		{
			GC.KeepAlive(this);
			return;
		}
		FileName = fn;
		FileStream fileStream = null;
		BinaryReader binaryReader = null;
		try
		{
			fileStream = File.OpenRead(fn);
			binaryReader = new BinaryReader(fileStream);
			if ((version = binaryReader.ReadInt32()) != 1)
			{
				binaryReader.Close();
				int num = version;
				API.ShowBackgroundMessage("extra_drops.sev unsupported version: " + num);
				return;
			}
			Tables = new List<EXTRADROPTABLE>(TableCount = binaryReader.ReadInt32());
			for (int i = 0; i < TableCount; i++)
			{
				Tables.Add(new EXTRADROPTABLE(binaryReader));
			}
			DateTime lastWriteTime = File.GetLastWriteTime(fn);
			TimeChange = lastWriteTime;
			FileLoaded = true;
		}
		catch (Exception ex)
		{
			string key = "fn";
			ex.Data.Add(key, fn);
			if (fileStream != null)
			{
				IntPtr intPtr = fileStream.SafeFileHandle.DangerousGetHandle();
				if (intPtr != IntPtr.Zero)
				{
					string key2 = "Position";
					ex.Data.Add(key2, fileStream.Position);
				}
			}
			string key3 = "skip";
			ex.Data.Add(key3, true);
			RAE.RSGlobal.ShowHandledException(ex);
			FileLoaded = false;
		}
		finally
		{
			binaryReader?.Close();
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFileChanged()
	{
		int num = ((FileLoaded && (FileChanged || IsFileOnDiscChanged())) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsFileOnDiscChanged()
	{
		DateTime lastWriteTime = File.GetLastWriteTime(FileName);
		bool result = !TimeChange.Equals(lastWriteTime);
		GC.KeepAlive(this);
		return result;
	}

	public void Save()
	{
		File.Copy(FileName, FileName + ".bak", overwrite: true);
		FileStream fileStream = new FileStream(FileName, FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(fileStream);
		binaryWriter.Write(version);
		binaryWriter.Write(Tables.Count);
		int num = 0;
		if (0 < Tables.Count)
		{
			do
			{
				Tables[num].Save(binaryWriter);
				num++;
			}
			while (num < Tables.Count);
		}
		binaryWriter.Close();
		fileStream.Close();
		FileChanged = false;
		DateTime lastWriteTime = File.GetLastWriteTime(FileName);
		TimeChange = lastWriteTime;
		GC.KeepAlive(this);
	}

	public void CreateReferences(ELEMENTS_REFERENCES References)
	{
		if (!FileLoaded)
		{
			return;
		}
		ELEMENTS_IDS_REFERENCES eLEMENTS_IDS_REFERENCES = References.NewRefs(ReferenceType.EXTRA_DROPS_MONSTERS);
		ELEMENTS_IDS_REFERENCES eLEMENTS_IDS_REFERENCES2 = References.NewRefs(ReferenceType.EXTRA_DROPS_MATTERS);
		int num = Tables.Count - 1;
		if (num >= 0)
		{
			INDICES ind = default(INDICES);
			INDICES ind2 = default(INDICES);
			do
			{
				EXTRADROPTABLE eXTRADROPTABLE = Tables[num];
				string name = eXTRADROPTABLE.Name;
				int num2 = eXTRADROPTABLE.id_monsters.Count - 1;
				if (num2 >= 0)
				{
					do
					{
						ind.a = num;
						ind.b = num2;
						eLEMENTS_IDS_REFERENCES.AddRef(ReferenceSubType.EXTRA_DROPS_MONSTERS, null, ind, eXTRADROPTABLE, num, name, eXTRADROPTABLE.id_monsters[num2]);
						num2--;
					}
					while (num2 >= 0);
				}
				int num3 = (int)((nint)eXTRADROPTABLE.drop_items.LongLength - 1);
				if (num3 >= 0)
				{
					do
					{
						DROP_ITEMS[] drop_items = eXTRADROPTABLE.drop_items;
						int id = drop_items[num3].id;
						if (id > 0)
						{
							float probability = drop_items[num3].probability;
							ind2.a = num;
							ind2.b = num3;
							eLEMENTS_IDS_REFERENCES2.AddRef(ReferenceSubType.EXTRA_DROPS_MATTERS, null, ind2, eXTRADROPTABLE, num, name, id, probability);
						}
						num3--;
					}
					while (num3 >= 0);
				}
				num--;
			}
			while (num >= 0);
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ChangeValueFromReference(REFERENCE_TYPE_EX RefType, ref REFERENCE_ENTRY reference, int new_id, string val1, string val2)
	{
		INDICES indices = reference.indices;
		EXTRADROPTABLE eXTRADROPTABLE = Tables[indices.a];
		switch (RefType.SectionType)
		{
		case ReferenceType.EXTRA_DROPS_MONSTERS:
			if (new_id > -1)
			{
				eXTRADROPTABLE.id_monsters[indices.b] = new_id;
			}
			break;
		case ReferenceType.EXTRA_DROPS_MATTERS:
			if (new_id > -1)
			{
				eXTRADROPTABLE.drop_items[indices.b].id = new_id;
			}
			if (val1 != null)
			{
				float result = 0f;
				if (float.TryParse(val1, out result))
				{
					eXTRADROPTABLE.drop_items[indices.b].probability = result;
					reference.extra_value1 = result;
				}
			}
			break;
		}
		FileChanged = true;
		return true;
	}
}
