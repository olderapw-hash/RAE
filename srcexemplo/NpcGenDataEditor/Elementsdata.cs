using System.Collections.Generic;
using UdE;

namespace NpcGenDataEditor;

internal class Elementsdata
{
	public List<NpcMonster> ExistenceLists = new List<NpcMonster>();

	public int MonsterdAmount = 0;

	public int NpcsAmount = 0;

	public List<NpcMonster> ResourcesList = new List<NpcMonster>();

	public static string GetMineName(int id)
	{
		if (API.IsElementsEditorRunning)
		{
			string result;
			if (id != 0)
			{
				try
				{
					result = API.GetItemNameByID(ItemType.NpcOrMobOrMine, id);
				}
				catch
				{
					result = "Unknown";
				}
			}
			else
			{
				result = "Unknown";
			}
			return result;
		}
		return "Unknown";
	}

	public static string GetMobName(int id)
	{
		if (API.IsElementsEditorRunning)
		{
			string result;
			if (id != 0)
			{
				try
				{
					result = API.GetItemNameByID(ItemType.NpcOrMobOrMine, id);
				}
				catch
				{
					result = "Unknown";
				}
			}
			else
			{
				result = "Unknown";
			}
			return result;
		}
		return "Unknown";
	}

	public static string GetNpcName(int id)
	{
		if (API.IsElementsEditorRunning)
		{
			string result;
			if (id != 0)
			{
				try
				{
					result = API.GetItemNameByID(ItemType.NpcOrMobOrMine, id);
				}
				catch
				{
					result = "Unknown";
				}
			}
			else
			{
				result = "Unknown";
			}
			return result;
		}
		return "Unknown";
	}
}
