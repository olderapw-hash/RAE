using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using RAE;
using tasks;
using UdE;

namespace sTASKedit;

public class GlobalProgramData
{
	public static bool Debug = false;

	public static bool ConfigsPCKIsLoaded = false;

	public static bool InterfacesIsLoaded = false;

	public static string ValueFormat;

	public static string ProbValueFormat;

	public static int ElementIconWidth = 19;

	public static int ElementIconHeight = 19;

	public static IniFile ConfigINI;

	public static Image UnknownItemIcon;

	public static ArrayList clientOffsets;

	public static List<int> itemlists;

	public static Dictionary<int, string> LocalizationText;

	public static Dictionary<int, string> InstanceList;

	public static Dictionary<int, string> buff_str;

	public static Dictionary<int, string> item_ext_desc;

	public static Dictionary<int, string> skillstr;

	public static Dictionary<int, string> taskdescriptions;

	public static Dictionary<int, string> world_targets;

	public static Dictionary<int, string> items;

	public static Dictionary<int, string> items_icon_name;

	public static Dictionary<int, string> monsters_npcs_mines;

	public static Dictionary<int, string> forces;

	public static Dictionary<int, string> titles;

	public static Dictionary<int, string> homeitems;

	public static Dictionary<int, string> homeitems_icon_name;

	public static Dictionary<int, string> factiontargets;

	public static Dictionary<int, string> crossservers;

	public static Dictionary<string, int> addonslist;

	public static Dictionary<int, int> transformedformslist;

	public static Dictionary<int, int> gfxtypeslist;

	public static Dictionary<int, int> emotionslist;

	public static ImageList imageList1;

	public static ImageList imageList2;

	public static IconList iconlist_ivtr;

	[CLSCompliant(false)]
	public static Dictionary<int, ELEMENTS_ITEM> ItemsCache;

	private static readonly Queue<int> ItemsCacheOrder = new Queue<int>();

	private const int ItemsCacheLimit = 2048;

	[CLSCompliant(false)]
	public static ATaskTempl[] Tasks;

	[CLSCompliant(false)]
	public static eListCollection eLC;

	public static PrivateFontCollection PWUIFont;

	public static int SelectId = 0;

	public static int SelectItemIdWindow_SelectedListIndex = 0;

	public static int SelectItemIdWindow_SelectedItemIndex = 0;

	public static int SelectBuffIdWindow_SelectedItemIndex = 0;

	public static int SelectWorldIdWindow_SelectedItemIndex = 0;

	public static int SelectSkillIdWindow_SelectedItemIndex = 0;

	public static int SelectTaskDescriptionIdWindow_SelectedItemIndex = 0;

	public static int SelectRelayStationIdWindow_SelectedItemIndex = 0;

	public static int SelectTransformedFormIdWindow_SelectedItemIndex = 0;

	public static string GetItemName(int id)
	{
		if (id != 0 && MainEditor.LoadedElements && eLC != null)
		{
			try
			{
				return eLC.FindItemName(eLC.GetLists(ItemType.Matter), id, IsDefinitelyID: true);
			}
			catch
			{
				return TX(404);
			}
		}
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			if (id != 0)
			{
				try
				{
					return API.GetItemNameByID(ItemType.Matter, id);
				}
				catch
				{
					return TX(404);
				}
			}
			return TX(402);
		}
		if (id != 0 && MainEditor.LoadedElements)
		{
			if (items != null && items.ContainsKey(id))
			{
				return items[id].ToString();
			}
			return TX(404);
		}
		return TX(402);
	}

	[CLSCompliant(false)]
	public static string GetItemProps(int Id, uint Period)
	{
		string text = "";
		try
		{
			return text + GetItemDesc(Id);
		}
		catch
		{
			return "";
		}
	}

	public static string GetItemDesc(int id)
	{
		string text = ((id == 0) ? TX(402) : ((item_ext_desc == null || !item_ext_desc.ContainsKey(id)) ? "" : item_ext_desc[id]));
		return text.Replace("\\r", Environment.NewLine).Replace("\\t", "\t");
	}

	public static Image GetItemIcon(int ItemId)
	{
		Image result = UnknownItemIcon;
		if (ItemId != 0 && ItemId < 1000000)
		{
			if (MainEditor.LoadedElements && eLC != null)
			{
				try
				{
					ITEMPOS itemPos = eLC.FindMatter(ItemId);
					if (itemPos != null)
					{
						result = eLC.GetIcon(itemPos, bRealSize: false, Math.Max(ElementIconWidth, ElementIconHeight));
					}
				}
				catch
				{
				}
			}
			else if (API.bActivateAPI && API.IsElementsEditorRunning)
			{
				try
				{
					if (ItemsCache == null)
					{
						ItemsCache = new Dictionary<int, ELEMENTS_ITEM>();
					}
					if (!ItemsCache.TryGetValue(ItemId, out var value))
					{
						value = API.GetItemByID(ItemType.Matter, ItemId, ElementIconWidth, ElementIconHeight);
						// Cache missing items as null as well. Without a negative cache,
						// every DataGridView repaint performs the same synchronous
						// cross-window SendMessage again and can starve the UI thread.
						CacheItem(ItemId, value);
						if (value != null)
						{
							result = value.ItemIcon;
						}
						else
						{
							Extensions.WriteLog($"ItemId {ItemId} retornou null em UdE.API.GetItemByID.");
						}
					}
					else if (value != null)
					{
						result = value.ItemIcon;
					}
				}
				catch (Exception ex)
				{
					Extensions.WriteLog($"Erro ao obter ícone do item {ItemId}: {ex.Message}");
				}
			}
			else if (items_icon_name != null && iconlist_ivtr != null && items_icon_name.ContainsKey(ItemId))
			{
				string key = items_icon_name[ItemId];
				if (iconlist_ivtr.Icons.ContainsKey(key))
				{
					result = iconlist_ivtr.Icons[key];
				}
			}
		}
		return result;
	}

	private static void CacheItem(int itemId, ELEMENTS_ITEM value)
	{
		ItemsCache[itemId] = value;
		ItemsCacheOrder.Enqueue(itemId);
		while (ItemsCache.Count > ItemsCacheLimit && ItemsCacheOrder.Count > 0)
		{
			int oldest = ItemsCacheOrder.Dequeue();
			if (oldest != itemId) ItemsCache.Remove(oldest);
		}
	}

	internal static int TrimRuntimeCaches()
	{
		int removed = ItemsCache == null ? 0 : ItemsCache.Count;
		ItemsCache?.Clear();
		ItemsCacheOrder.Clear();
		return removed;
	}

	public static Image GetItemIcon(string IconName)
	{
		string text = IconName.ToLower().Replace("//", "\\");
		text = text.Substring(text.LastIndexOf("\\") + 1);
		if (iconlist_ivtr != null && iconlist_ivtr.Icons.ContainsKey(text))
		{
			return iconlist_ivtr.Icons[text];
		}
		return UnknownItemIcon;
	}

	[CLSCompliant(false)]
	public static string GetItemPrice(eListCollection eLC, int ListIndex, int ItemIndex)
	{
		string elParamValue = Extensions.GetElParamValue(eLC, ListIndex, ItemIndex, "ID");
		string elParamValue2 = Extensions.GetElParamValue(eLC, ListIndex, ItemIndex, "price");
		if (elParamValue != null && elParamValue2 != "0" && elParamValue2 != null)
		{
			string text = Convert.ToInt32(elParamValue2).ToString("N0", CultureInfo.CreateSpecificCulture("zh-CN"));
			if (eLC.Version >= 235)
			{
				bool flag = false;
				for (int i = 2; i < 258; i++)
				{
					if (eLC.GetValue(311, 0, i) == elParamValue)
					{
						flag = true;
						break;
					}
					if (eLC.GetValue(311, 0, i) == "0")
					{
						break;
					}
				}
				text = ((!flag) ? string.Format(TX(7147), text) : string.Format(TX(7146), text));
			}
			else
			{
				text = " " + text;
			}
			return TX(7024) + text + "\n";
		}
		return "";
	}

	public static string GetMonsterNPCMineName(int id)
	{
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			if (id != 0)
			{
				try
				{
					return API.GetItemNameByID(ItemType.NpcOrMobOrMine, id);
				}
				catch
				{
					return TX(404);
				}
			}
			return TX(402);
		}
		if (id != 0 && MainEditor.LoadedElements)
		{
			if (monsters_npcs_mines != null && monsters_npcs_mines.ContainsKey(id))
			{
				return monsters_npcs_mines[id].ToString();
			}
			return TX(404);
		}
		return TX(402);
	}

	public static string GetMonsterNPCMineText(int Id)
	{
		string text = "";
		try
		{
			text = GetMonsterNPCMineName(Id) + "\n";
			text += GetMonsterNPCMineProps(Id);
		}
		catch
		{
		}
		return text;
	}

	public static string GetMonsterNPCMineProps(int Id)
	{
		string result = "";
		int num = 0;
		int num2 = -1;
		bool flag = false;
		try
		{
			for (int i = 0; i < Lists.monster_npc_minelists.Count; i++)
			{
				num = Lists.monster_npc_minelists[i];
				if (eLC.Version >= 191 && num >= 58)
				{
					num--;
				}
				for (int j = 0; j < eLC.Lists[num].elementValues.Length; j++)
				{
					if (Convert.ToInt32(eLC.GetValue(num, j, 0)) == Id)
					{
						num2 = j;
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (num2 > -1 && eLC.Version >= 191 && num >= 58)
			{
				num++;
			}
		}
		catch
		{
			result = "";
		}
		return result;
	}

	public static string GetForceName(int id)
	{
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			switch (id)
			{
			case -1:
				return TX(2531);
			default:
				try
				{
					return API.GetItemNameByID(ItemType.PW_FORCE_CONFIG, id);
				}
				catch
				{
					return TX(404);
				}
			case 0:
				return TX(402);
			}
		}
		switch (id)
		{
		case -1:
			return TX(2531);
		default:
			if (MainEditor.LoadedElements)
			{
				if (forces != null && forces.ContainsKey(id))
				{
					return forces[id].ToString();
				}
				return TX(404);
			}
			break;
		case 0:
			break;
		}
		return TX(402);
	}

	public static string GetTitleName(int id)
	{
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			if (id != 0)
			{
				try
				{
					return API.GetItemNameByID(ItemType.PW_TITLE_CONFIG, id);
				}
				catch
				{
					return TX(404);
				}
			}
			return TX(402);
		}
		if (id != 0 && MainEditor.LoadedElements)
		{
			if (titles != null && titles.ContainsKey(id))
			{
				return titles[id].ToString();
			}
			return TX(404);
		}
		return TX(402);
	}

	public static string GetTitleText(int Id)
	{
		string text = "";
		try
		{
			text = GetTitleName(Id) + "\n";
			text += GetTitleProps(Id);
		}
		catch
		{
		}
		return text;
	}

	public static string GetTitleProps(int Id)
	{
		string result = "";
		int num = 0;
		try
		{
			num = 169;
			if (eLC.Version >= 191 && num >= 58)
			{
				num--;
			}
		}
		catch
		{
			result = "";
		}
		return result;
	}

	public static string GetCrossServerName(int id)
	{
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			if (id != 0)
			{
				try
				{
					return API.GetItemNameByID(ItemType.PW_NPC_CROSS_SERVER_SERVICE, id);
				}
				catch
				{
					return TX(404);
				}
			}
			return TX(402);
		}
		if (id != 0 && MainEditor.LoadedElements)
		{
			if (crossservers != null && crossservers.ContainsKey(id))
			{
				return crossservers[id].ToString();
			}
			return TX(404);
		}
		return TX(402);
	}

	public static string GetHomeItemName(int id)
	{
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			if (id != 0)
			{
				try
				{
					return API.GetItemNameByID(ItemType.PW_HOME_ITEM_ENTITY, id);
				}
				catch
				{
					return TX(404);
				}
			}
			return TX(402);
		}
		if (id != 0 && MainEditor.LoadedElements)
		{
			if (homeitems != null && homeitems.ContainsKey(id))
			{
				return homeitems[id].ToString();
			}
			return TX(404);
		}
		return TX(402);
	}

	public static string GetHomeItemText(int Id)
	{
		string text = "";
		try
		{
			text = GetHomeItemName(Id) + "\n";
			text += GetHomeItemProps(Id);
		}
		catch
		{
		}
		return text;
	}

	public static string GetHomeItemProps(int Id)
	{
		string result = "";
		int num = 0;
		try
		{
			num = 223;
			if (eLC.Version >= 191 && num >= 58)
			{
				num--;
			}
		}
		catch
		{
			result = "";
		}
		return result;
	}

	public static Image GetHomeItemIcon(int HomeItemId)
	{
		Image result = UnknownItemIcon;
		if (HomeItemId != 0)
		{
			if (API.bActivateAPI && API.IsElementsEditorRunning)
			{
				try
				{
					ELEMENTS_ITEM itemByID = API.GetItemByID(ItemType.PW_HOME_ITEM_ENTITY, HomeItemId, ElementIconWidth, ElementIconHeight);
					result = itemByID.ItemIcon;
				}
				catch
				{
				}
			}
			else if (homeitems_icon_name != null && iconlist_ivtr != null && homeitems_icon_name.ContainsKey(HomeItemId))
			{
				string key = homeitems_icon_name[HomeItemId];
				if (iconlist_ivtr.Icons.ContainsKey(key))
				{
					result = iconlist_ivtr.Icons[key];
				}
			}
		}
		return result;
	}

	public static string GetFactionTargetName(int id)
	{
		if (API.bActivateAPI && API.IsElementsEditorRunning)
		{
			if (id != 0)
			{
				try
				{
					return API.GetItemNameByID(ItemType.PW_FACTION_TARGET_CONFIG, id);
				}
				catch
				{
					return TX(404);
				}
			}
			return TX(402);
		}
		if (id != 0 && MainEditor.LoadedElements)
		{
			if (factiontargets != null && factiontargets.ContainsKey(id))
			{
				return factiontargets[id].ToString();
			}
			return TX(404);
		}
		return TX(402);
	}

	public static string GetInstanceName(int id, int string_count = 0)
	{
		string text = ((InstanceList == null || !InstanceList.ContainsKey(id)) ? TX(404) : InstanceList[id]);
		if (string_count > 0)
		{
			string[] array = Regex.Split(text, "\r\n");
			text = array[0].TrimEnd(' ');
			if (array.Length > string_count)
			{
				text += " ...";
			}
		}
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetBuffDesc(int id, int string_count = 0)
	{
		string text = ((id == 0) ? TX(402) : ((buff_str == null || !buff_str.ContainsKey(id)) ? TX(404) : buff_str[id]));
		if (string_count > 0)
		{
			string[] array = Regex.Split(text, "\r\n");
			text = array[0];
			if (array.Length > string_count)
			{
				text += " ...";
			}
		}
		return text.Replace("\\r", Environment.NewLine).Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetSkillName(int id)
	{
		int key = id * 10;
		string text = ((skillstr == null || !skillstr.ContainsKey(key)) ? TX(404) : skillstr[key]);
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetSkillDesc(int id)
	{
		int key = id * 10 + 1;
		string text = ((skillstr == null || !skillstr.ContainsKey(key)) ? TX(404) : skillstr[key]);
		return text.Replace("%%", "%").Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetSkillText(int id)
	{
		if (id != 0)
		{
			try
			{
				string skillName = GetSkillName(id);
				string skillDesc = GetSkillDesc(id);
				if (skillName != TX(404) && skillDesc != TX(404))
				{
					if (skillName != "")
					{
						if (skillDesc != "")
						{
							return skillName + "\n\n" + GlobalFunctions.ColorClean(skillDesc);
						}
						return skillName;
					}
					return GlobalFunctions.ColorClean(skillDesc);
				}
				return TX(404);
			}
			catch
			{
				return TX(404);
			}
		}
		return TX(402);
	}

	public static string GetTaskDescriptionDesc(int id)
	{
		string text = ((id == 0) ? TX(402) : ((taskdescriptions == null || !taskdescriptions.ContainsKey(id)) ? TX(404) : taskdescriptions[id]));
		return text.Replace("\\r", Environment.NewLine).Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetRelayStationName(int id)
	{
		string text = "";
		text = ((id == 0) ? TX(402) : ((world_targets == null || !world_targets.ContainsKey(id)) ? TX(404) : world_targets[id]));
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetTransformedFormName(int id)
	{
		string text = ((id == 0) ? TX(402) : ((transformedformslist == null || !transformedformslist.ContainsKey(id)) ? TX(404) : TX(transformedformslist[id])));
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetGfxTypeName(int id)
	{
		string text = ((gfxtypeslist == null || !gfxtypeslist.ContainsKey(id)) ? (TX(404) + " (" + id + ")") : TX(gfxtypeslist[id]));
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string GetEmotionName(int id)
	{
		string text = ((emotionslist == null || !emotionslist.ContainsKey(id)) ? (TX(404) + " (" + id + ")") : TX(emotionslist[id]));
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static string TX(int key, bool appendsymbols = false)
	{
		string text;
		if (LocalizationText != null && LocalizationText.ContainsKey(key))
		{
			text = LocalizationText[key];
			if (appendsymbols)
			{
				text += ":";
			}
		}
		else
		{
			text = "NOT FOUND KEY " + key;
			if (Debug)
			{
				Extensions.WriteLog("ERROR: Language: " + Settings.Fields.Language + ", Not Found Key: " + key);
			}
		}
		return text.Replace("\\n", Environment.NewLine).Replace("\\t", "\t");
	}

	public static int GetElementListIndex(int ListIndex)
	{
		if (eLC.Version >= 191 && ListIndex >= 58)
		{
			return ListIndex - 1;
		}
		return ListIndex;
	}
}
