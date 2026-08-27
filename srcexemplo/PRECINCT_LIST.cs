using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using RAE;

public class PRECINCT_LIST
{
	public static Dictionary<string, PRECINCT> Precincts;

	public static bool FilesLoaded;

	public static void SetFiles(string[] Files)
	{
		if (Files != null && Files.Length != 0)
		{
			if (RAE.RSGlobal.antirecurse_SetFilePrecinct)
			{
				return;
			}
			RAE.RSGlobal.antirecurse_SetFilePrecinct = true;
			Precincts = new Dictionary<string, PRECINCT>(Files.Length);
			int num = 0;
			if (0 < (nint)Files.LongLength)
			{
				do
				{
					string text = Files[num];
					if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Path.GetDirectoryName(text));
						if (!Precincts.ContainsKey(fileNameWithoutExtension))
						{
							PRECINCT pRECINCT = new PRECINCT(text);
							if (pRECINCT.FileLoaded)
							{
								pRECINCT.SortAreas();
								pRECINCT.MapTag = fileNameWithoutExtension;
								Precincts.Add(fileNameWithoutExtension, pRECINCT);
							}
						}
					}
					num++;
				}
				while (num < (nint)Files.LongLength);
			}
			FilesLoaded = Precincts.Count > 0;
			RAE.RSGlobal.antirecurse_SetFilePrecinct = false;
		}
		else
		{
			FilesLoaded = false;
			if (Precincts != null)
			{
				Precincts.Clear();
			}
			Precincts = null;
		}
	}

	public unsafe static string GetAreaName(string ClientMapTag, int instance_id, float[] vPos, bool* IsCementry)
	{
		if (string.IsNullOrWhiteSpace(ClientMapTag))
		{
			return "";
		}
		string text;
		if (Precincts != null && Precincts.ContainsKey(ClientMapTag))
		{
			PointF pointF = new PointF(vPos[0], vPos[2]);
			PointF point = pointF;
			text = Precincts[ClientMapTag].GetAreaNameByPoint(instance_id, point, IsCementry);
			if (text == null)
			{
				text = "Unknown area!";
			}
		}
		else
		{
			text = "precinct not found!";
		}
		return text;
	}

	public unsafe static PRECINCT_AREA GetArea(string ClientMapTag, int instance_id, float[] vPos, bool* IsCementry)
	{
		if (string.IsNullOrWhiteSpace(ClientMapTag))
		{
			return null;
		}
		PRECINCT_AREA pRECINCT_AREA = null;
		if (Precincts != null && Precincts.ContainsKey(ClientMapTag))
		{
			PointF pointF = new PointF(vPos[0], vPos[2]);
			PointF point = pointF;
			pRECINCT_AREA = Precincts[ClientMapTag].GetAreaByPoint(instance_id, point, IsCementry);
			if (pRECINCT_AREA == null)
			{
				pRECINCT_AREA = new PRECINCT_AREA("Unknown area!");
			}
		}
		return pRECINCT_AREA;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool GetAreaID(string ClientMapTag, int instance_id, float[] vPos)
	{
		if (string.IsNullOrWhiteSpace(ClientMapTag))
		{
			return false;
		}
		if (Precincts != null && Precincts.ContainsKey(ClientMapTag))
		{
			PointF pointF = new PointF(vPos[0], vPos[2]);
			PointF point = pointF;
			return (Precincts[ClientMapTag].GetAreaIdByPoint(instance_id, point) != 0) ? true : false;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsPointVisible(string ClientMapTag, int area_id, float[] vPos)
	{
		if (string.IsNullOrWhiteSpace(ClientMapTag))
		{
			return false;
		}
		if (Precincts != null && Precincts.ContainsKey(ClientMapTag))
		{
			PointF pointF = new PointF(vPos[0], vPos[2]);
			PointF point = pointF;
			return Precincts[ClientMapTag].IsPointVisible(area_id, point);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsPointVisibleS(string ClientMapTag, string area_name, float[] vPos, [MarshalAs(UnmanagedType.U1)] bool bCheckContains)
	{
		if (string.IsNullOrWhiteSpace(ClientMapTag))
		{
			return false;
		}
		if (Precincts != null && Precincts.ContainsKey(ClientMapTag))
		{
			PointF pointF = new PointF(vPos[0], vPos[2]);
			PointF point = pointF;
			return Precincts[ClientMapTag].IsPointVisibleS(area_name, point, bCheckContains);
		}
		return false;
	}
}
