using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class INSTANCE_LIST
{
	public static string FileName;

	public static List<INSTANCE> Instances;

	public static void Load(string fn)
	{
		Instances = new List<INSTANCE>(100);
		if (!File.Exists(fn))
		{
			return;
		}
		FileName = fn;
		StreamReader streamReader = File.OpenText(fn);
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				if (!string.IsNullOrWhiteSpace(text) && text[0] != '/')
				{
					string[] array = text.Split('\t');
					if ((nint)array.LongLength >= 5)
					{
						INSTANCE item = new INSTANCE
						{
							ID = global::RSGlobal.RSGlobal.UIntParseFast(array[0])
						};
						if (array[1] == "a78, a92")
						{
							array[1] = "a92";
						}
						item.ClientMapTag = array[1];
						item.ServerMapTag = array[2];
						item.ProcName = array[3];
						item.Name = array[4];
						Instances.Add(item);
					}
				}
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		streamReader.Close();
	}

	public static int AddInstance(string text)
	{
		INSTANCE item = new INSTANCE
		{
			ID = Instances.Count + 1000,
			ClientMapTag = text,
			ServerMapTag = text,
			Name = text
		};
		Instances.Add(item);
		return item.ID;
	}

	public static string GetNameByID(int ID)
	{
		if (ID == 0)
		{
			return "None";
		}
		if (Instances != null)
		{
			int num = 0;
			if (0 < Instances.Count)
			{
				do
				{
					if (Instances[num].ID != ID)
					{
						num++;
						continue;
					}
					INSTANCE iNSTANCE = Instances[num];
					INSTANCE iNSTANCE2 = Instances[num];
					string text = "] ";
					return string.Concat(string.Concat("[" + iNSTANCE2.ServerMapTag, text), iNSTANCE.Name);
				}
				while (num < Instances.Count);
			}
		}
		return null;
	}

	public static string GetNameByServerTag(string ServerMapTag)
	{
		int num = 0;
		if (0 < Instances.Count)
		{
			do
			{
				if (!(Instances[num].ServerMapTag == ServerMapTag))
				{
					num++;
					continue;
				}
				return Instances[num].Name;
			}
			while (num < Instances.Count);
		}
		return ServerMapTag;
	}

	public static string GetClientTagByID(int ID)
	{
		int num = 0;
		if (0 < Instances.Count)
		{
			do
			{
				if (Instances[num].ID != ID)
				{
					num++;
					continue;
				}
				return Instances[num].ClientMapTag;
			}
			while (num < Instances.Count);
		}
		return null;
	}

	public static int GetIdByServerTag(string ServerMapTag)
	{
		int num = 0;
		if (0 < Instances.Count)
		{
			do
			{
				if (!(Instances[num].ServerMapTag == ServerMapTag))
				{
					num++;
					continue;
				}
				return Instances[num].ID;
			}
			while (num < Instances.Count);
		}
		return 0;
	}

	public static int GetIdByClientTag(string ClientMapTag)
	{
		int num = 0;
		if (0 < Instances.Count)
		{
			do
			{
				if (!(Instances[num].ClientMapTag == ClientMapTag))
				{
					num++;
					continue;
				}
				return Instances[num].ID;
			}
			while (num < Instances.Count);
		}
		return 0;
	}

	public static string DecodeIdAndCoords(int instance_id, float[] vPos)
	{
		if (instance_id == 0)
		{
			return "None";
		}
		if (Instances == null)
		{
			return null;
		}
		return GetPositionInfo(instance_id, vPos).DecodeAll();
	}

	public unsafe static POSITION_INFO GetPositionInfo(int instance_id, float[] vPos)
	{
		if (instance_id != 0 && Instances != null)
		{
			POSITION_INFO pOSITION_INFO = new POSITION_INFO(vPos);
			int num = 0;
			if (0 < Instances.Count)
			{
				do
				{
					if (Instances[num].ID == instance_id)
					{
						INSTANCE instance = Instances[num];
						pOSITION_INFO.instance = instance;
					}
					num++;
				}
				while (num < Instances.Count);
			}
			if (pOSITION_INFO.instance.ClientMapTag != null && PRECINCT_LIST.FilesLoaded)
			{
				bool bRIP = false;
				pOSITION_INFO.area = PRECINCT_LIST.GetArea(pOSITION_INFO.instance.ClientMapTag, instance_id, vPos, &bRIP);
				pOSITION_INFO.bRIP = bRIP;
			}
			return pOSITION_INFO;
		}
		return null;
	}

	public static int GetAreaID(int instance_id, float[] vPos)
	{
		if (Instances != null && PRECINCT_LIST.FilesLoaded)
		{
			string clientTagByID = GetClientTagByID(instance_id);
			if (clientTagByID != null)
			{
				return PRECINCT_LIST.GetAreaID(clientTagByID, instance_id, vPos) ? 1 : 0;
			}
			return 0;
		}
		return 0;
	}

	public static PRECINCT GetPrecinct(int instance_id)
	{
		PRECINCT pRECINCT = null;
		if (Instances != null && PRECINCT_LIST.FilesLoaded)
		{
			string clientTagByID = GetClientTagByID(instance_id);
			pRECINCT = null;
			if (clientTagByID != null && !PRECINCT_LIST.Precincts.TryGetValue(clientTagByID, out pRECINCT))
			{
				string text = " not found!";
				MessageBox.Show(string.Concat("Precinct " + clientTagByID, text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			return pRECINCT;
		}
		return null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsPointVisible(int instance_id, int area_id, float[] vPos)
	{
		if (Instances != null && PRECINCT_LIST.FilesLoaded)
		{
			string clientTagByID = GetClientTagByID(instance_id);
			if (clientTagByID != null)
			{
				return PRECINCT_LIST.IsPointVisible(clientTagByID, area_id, vPos);
			}
			return false;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsPointVisibleS(int instance_id, string area_name, float[] vPos, [MarshalAs(UnmanagedType.U1)] bool bCheckContains)
	{
		if (Instances != null && PRECINCT_LIST.FilesLoaded)
		{
			string clientTagByID = GetClientTagByID(instance_id);
			if (clientTagByID != null)
			{
				return PRECINCT_LIST.IsPointVisibleS(clientTagByID, area_name, vPos, bCheckContains);
			}
			return false;
		}
		return false;
	}
}
