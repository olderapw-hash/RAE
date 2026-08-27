using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using tasks;
using UdE;

public class TASKS_HINT
{
	public static CommonStorage CStorage;

	public static ItemsToolTip ToolTipWindow;

	public static int LatestID;

	public static string ShowedText;

	public static bool bUseLevCo;

	public static void ShowTaskToolTip(Control control, ATaskTempl quest, int version, ITEMPOS HighlightItem)
	{
		if (!CommonStorage.AParams.DisableAllHints)
		{
			if (quest.ID != LatestID)
			{
				string toolTipText = GetToolTipText(quest, version, HighlightItem);
				toolTipText += "</span>";
				toolTipText += "\n<br/>";
				LatestID = quest.ID;
				ShowedText = toolTipText;
			}
			ToolTipWindow.ShowToolTip(control, ShowedText);
			ToolTipWindow.IsItemOrTaskToolTip = true;
		}
	}

	public static void ShowTaskToolTip(Control control, int task_id, ITEMPOS HighlightItem)
	{
		ATaskTempl aTaskTempl = null;
		if (task_id <= 0 || CommonStorage.AParams.TasksHintItemsLimit <= 0)
		{
			return;
		}
		TASKS tasks = DataFiles.Tasks;
		if (tasks != null && tasks.quests != null)
		{
			aTaskTempl = null;
			if (tasks.quests.TryGetValue(task_id, out aTaskTempl))
			{
				ShowTaskToolTip(control, aTaskTempl, DataFiles.Tasks.version, HighlightItem);
			}
		}
	}

	public static string GetToolTipText(ATaskTempl quest, int version, ITEMPOS HighlightItem)
	{
		string text = null;
		string text2 = "";
		QUEST_INFO questInfo = TASKS.GetQuestInfo(quest, version, addSubQuestText: true);
		HTML_HELPER hTML_HELPER = new HTML_HELPER();
		hTML_HELPER.bNameBold = true;
		hTML_HELPER.IdAfterName = true;
		hTML_HELPER.ID = questInfo.id;
		Color gray = Color.Gray;
		hTML_HELPER.IDColor = gray;
		hTML_HELPER.Name = questInfo.name;
		ref Color nameColor = ref hTML_HELPER.NameColor;
		nameColor = questInfo.color;
		hTML_HELPER.icon = questInfo.image;
		hTML_HELPER.LinkTaskID = questInfo.id;
		text2 += hTML_HELPER.GetItemHtml();
		text = quest.m_ulType.ToString();
		TASKS.TaskTypes.TryGetValue(quest.m_ulType, out text);
		string text3 = "\n<br/>";
		text2 = string.Concat(text2, text3 + AddProperty(0, text));
		if (quest.m_ulOccupations > 0)
		{
			string text4 = "";
			int num = 0;
			do
			{
				int num2 = Array.IndexOf(quest.m_Occupations, num);
				if (num2 > -1 && num2 < quest.m_ulOccupations)
				{
					string text5 = TextStorage.TEXTS._GetText(80, num, null);
					text4 = string.Concat(text4, text5 + " ");
				}
				num++;
			}
			while (num < 12);
			string text6 = "\n<br/>";
			text2 = string.Concat(text2, text6 + AddProperty(1, text4));
		}
		int ulPremise_Lev_Max = quest.m_ulPremise_Lev_Max;
		int ulPremise_Lev_Min = quest.m_ulPremise_Lev_Min;
		string text7 = "-";
		string text8 = string.Concat(ulPremise_Lev_Min + text7, ulPremise_Lev_Max.ToString());
		if (text8 != "0-0")
		{
			string text9 = "\n<br/>";
			text2 = string.Concat(text2, text9 + AddProperty(2, text8));
		}
		int ulGender = quest.m_ulGender;
		if ((uint)(ulGender - 1) <= 1u)
		{
			string value = TextStorage.TEXTS._GetText(736, ulGender, null);
			string text10 = "\n<br/>";
			text2 = string.Concat(text2, text10 + AddProperty(3, value));
		}
		text2 += AddExtraProps(quest);
		Dictionary<ReferenceSubType, TASK_PROPS_PART> taskProps = CreateTasksReferences.GetTaskProps(quest, questInfo);
		if (taskProps != null && taskProps.Count > 0)
		{
			int num3 = 0;
			Dictionary<ReferenceSubType, TASK_PROPS_PART>.Enumerator enumerator = taskProps.GetEnumerator();
			if (enumerator.MoveNext())
			{
				REFERENCE_TYPE_EX refType = default(REFERENCE_TYPE_EX);
				do
				{
					ValueType valueType = enumerator.Current;
					ReferenceSubType key = ((KeyValuePair<ReferenceSubType, TASK_PROPS_PART>)(object)valueType).Key;
					TASK_PROPS_PART value2 = ((KeyValuePair<ReferenceSubType, TASK_PROPS_PART>)(object)valueType).Value;
					ref List<TASKS_ITEM_ENTRY> items = ref value2.Items;
					int num4 = 0;
					List<TASKS_ITEM_ENTRY> list = items;
					if (list != null)
					{
						num4 = list.Count;
					}
					string text11 = ELEMENTS_REFERENCES_SUITE.GetRefCaption(DATA_FILES_ENUM.TASKS, key, IsTaskHint: true);
					if (num4 > 1)
					{
						int num5 = num4;
						string text12 = ")";
						string text13 = " (";
						text11 = string.Concat(text11, string.Concat(text13 + num5, text12));
					}
					text11 += ":";
					Color c = Color.LightSalmon;
					if (key >= ReferenceSubType.TASKS_AWARD_SUCCESS_CAND_ITEMS)
					{
						c = Color.LightGreen;
					}
					string text14 = "</span>";
					string text15 = ";'>";
					string text16 = "<span style = 'color: ";
					string text17 = "\n<br/>";
					text2 = string.Concat(text2, string.Concat(string.Concat(string.Concat(string.Concat(text17 + text16, RAE.RSGlobal.Color2HTML(c)), text15), text11), text14));
					refType.DataFileType = DATA_FILES_ENUM.TASKS;
					ReferenceType referenceType = (refType.SectionType = value2.section);
					refType.SubType = key;
					if (num4 > 0)
					{
						int num6 = ((key == ReferenceSubType.TASKS_AWARD_NPC || key == ReferenceSubType.TASKS_DELV_NPC) ? 1 : 0);
						bool bOneLine = (byte)num6 != 0;
						ItemType item_type;
						switch (referenceType)
						{
						default:
							item_type = ItemType.All;
							break;
						case ReferenceType.TASKS_MATTERS:
							item_type = ItemType.Matter;
							break;
						case ReferenceType.TASKS_TITLES:
							item_type = ItemType.PW_TITLE_CONFIG;
							break;
						case ReferenceType.TASKS_HOME_ITEMS:
							item_type = ItemType.PW_HOME_ITEM_ENTITY;
							break;
						case ReferenceType.TASKS_MONSTERS:
						case ReferenceType.TASKS_NPCS:
						case ReferenceType.TASKS_MINES:
							item_type = ItemType.NpcOrMobOrMine;
							break;
						}
						List<TASKS_ITEM_ENTRY>.Enumerator enumerator2 = items.GetEnumerator();
						if (enumerator2.MoveNext())
						{
							do
							{
								TASKS_ITEM_ENTRY current = enumerator2.Current;
								eListCollection elements = DataFiles.Elements;
								int item_id = current.item_id;
								ITEMPOS iTEMPOS = elements.FindItemPos(elements.GetLists(item_type), item_id);
								int num7 = ((iTEMPOS != null && iTEMPOS.Equals(HighlightItem)) ? 1 : 0);
								bool bUnderline = (byte)num7 != 0;
								text2 += DataFiles.Elements.EchoItem(iTEMPOS, current.ref_info, refType, bOneLine, IsTaskHint: true, item_id, bUnderline);
								num3++;
							}
							while (num3 < CommonStorage.AParams.TasksHintItemsLimit && enumerator2.MoveNext());
						}
						if (num3 >= CommonStorage.AParams.TasksHintItemsLimit)
						{
							text2 += "\n<br/>...";
							break;
						}
					}
					bUseLevCo = false;
					Dictionary<string, int> props = value2.Props;
					if (props == null)
					{
						continue;
					}
					Dictionary<string, int>.Enumerator enumerator3 = props.GetEnumerator();
					if (!enumerator3.MoveNext())
					{
						continue;
					}
					do
					{
						ValueType valueType2 = enumerator3.Current;
						string key2 = ((KeyValuePair<string, int>)(object)valueType2).Key;
						int value3 = ((KeyValuePair<string, int>)(object)valueType2).Value;
						string caption = TASKS_PROPS.AwardHintProps[key2];
						string sValue;
						if (!TASKS_PROPS.AwardHintFlags.ContainsKey(key2))
						{
							int num8 = value3;
							sValue = num8.ToString("N0");
						}
						else
						{
							sValue = TextStorage.TEXTS._GetText(14, value3, null);
						}
						string text18 = "\n<br/>";
						text2 = string.Concat(text2, text18 + AddProperty(key2, caption, value3, sValue, IsSubValue: true, value2));
					}
					while (enumerator3.MoveNext());
				}
				while (enumerator.MoveNext());
			}
		}
		return text2;
	}

	public static string GetToolTipText(ATaskTempl quest, ITEMPOS HighlightItem)
	{
		TASKS tasks = DataFiles.Tasks;
		if (tasks != null && tasks.quests != null)
		{
			return GetToolTipText(quest, tasks.version, HighlightItem);
		}
		return null;
	}

	public static string AddExtraProps(ATaskTempl quest)
	{
		string text = "";
		Dictionary<string, string>.Enumerator enumerator = TASKS_PROPS.MainHintProps.GetEnumerator();
		if (enumerator.MoveNext())
		{
			int num = 0;
			do
			{
				ValueType valueType = enumerator.Current;
				string key = ((KeyValuePair<string, string>)(object)valueType).Key;
				string value = ((KeyValuePair<string, string>)(object)valueType).Value;
				object propValue = global::RSGlobal.RSGlobal.GetPropValue(quest, key);
				bool flag = false;
				if (!(propValue.GetType() == typeof(int)))
				{
					if (propValue.GetType() == typeof(bool))
					{
						num = (((bool)propValue) ? 1 : 0);
						flag = true;
					}
				}
				else
				{
					num = (int)propValue;
				}
				if (!TASKS_PROPS.HintDefaultVals.ContainsKey(key) || num != TASKS_PROPS.HintDefaultVals[key])
				{
					string value2;
					if (flag)
					{
						value2 = TextStorage.TEXTS._GetText(14, num, null);
					}
					else
					{
						int num2 = num;
						value2 = num2.ToString("N0");
					}
					string text2 = "\n<br/>";
					text = string.Concat(text, text2 + AddProperty(value, value2, IsSubValue: false));
				}
			}
			while (enumerator.MoveNext());
		}
		return text;
	}

	public static string AddProperty(string caption, string value, [MarshalAs(UnmanagedType.U1)] bool IsSubValue)
	{
		Color c = Color.LightSalmon;
		string text;
		if (IsSubValue)
		{
			c = Color.LightBlue;
			text = "&nbsp;&nbsp;";
		}
		else
		{
			text = "";
		}
		string text2 = ":</span> ";
		string text3 = ";'>";
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("<span style = 'color: " + RAE.RSGlobal.Color2HTML(c), text3), text), caption), text2), value);
	}

	public static string AddProperty(int prop_index, string value)
	{
		return AddProperty(TextStorage.TEXTS._GetText(734, prop_index, null), value, IsSubValue: false);
	}

	public static string AddProperty(string prop, string caption, int val, string sValue, [MarshalAs(UnmanagedType.U1)] bool IsSubValue, TASK_PROPS_PART InfoPart)
	{
		if (TASKS_DECODED_VALUES.ValuesDictionary.ContainsKey(prop))
		{
			sValue = TASKS_DECODED_VALUES.DecodeValue(prop, val);
		}
		if (bUseLevCo && (prop == "m_ulExp" || prop == "m_ulSP"))
		{
			int num = val * 4000;
			string text = ")";
			string text2 = " (";
			sValue = string.Concat(sValue, string.Concat(text2 + num.ToString("N0"), text));
		}
		else if (prop == "m_bUseLevCo")
		{
			bUseLevCo = true;
		}
		else if (prop == "m_ulTransWldId" && INSTANCE_LIST.Instances != null)
		{
			sValue = INSTANCE_LIST.DecodeIdAndCoords(val, InfoPart.AwardTeleportPos);
			if (sValue == null)
			{
				int num2 = val;
				string text3 = TextStorage.TEXTS._GetText(10, 0, null);
				string text4 = " ";
				sValue = string.Concat(num2 + text4, text3);
			}
			else if (sValue == "None")
			{
				string text5 = TextStorage.TEXTS._GetText(10, 1, null);
				sValue = string.Concat(val + " ", text5);
			}
		}
		else if (prop == "m_ulNewTask")
		{
			sValue = GetTaskNameHtml(val);
		}
		return AddProperty(caption, sValue, IsSubValue);
	}

	public static string GetTaskNameHtml(int id)
	{
		if (DataFiles.Tasks != null && DataFiles.Tasks.FileLoaded)
		{
			QUEST_INFO questInfo = DataFiles.Tasks.GetQuestInfo(id);
			HTML_HELPER hTML_HELPER = new HTML_HELPER();
			hTML_HELPER.ID = id;
			hTML_HELPER.LinkTaskID = id;
			if (questInfo != null)
			{
				hTML_HELPER.Name = questInfo.name;
				ref Color nameColor = ref hTML_HELPER.NameColor;
				nameColor = questInfo.color;
				hTML_HELPER.icon = questInfo.image;
			}
			else
			{
				hTML_HELPER.Name = "NOT FOUND!";
				hTML_HELPER.bNameBold = true;
				Color red = Color.Red;
				hTML_HELPER.NameColor = red;
			}
			return hTML_HELPER.GetItemHtml();
		}
		int num = id;
		return num.ToString();
	}

	public static ItemType GetItemType(ReferenceType section)
	{
		switch (section)
		{
		default:
			return ItemType.All;
		case ReferenceType.TASKS_MATTERS:
			return ItemType.Matter;
		case ReferenceType.TASKS_TITLES:
			return ItemType.PW_TITLE_CONFIG;
		case ReferenceType.TASKS_HOME_ITEMS:
			return ItemType.PW_HOME_ITEM_ENTITY;
		case ReferenceType.TASKS_MONSTERS:
		case ReferenceType.TASKS_NPCS:
		case ReferenceType.TASKS_MINES:
			return ItemType.NpcOrMobOrMine;
		}
	}

	public static List<string> GetPropertiesList()
	{
		string text = null;
		PropertyInfo[] properties = typeof(ATaskTempl).GetProperties();
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(properties.Length);
		int num = 0;
		if (0 < (nint)properties.LongLength)
		{
			do
			{
				ref PropertyInfo reference = ref properties[num];
				string name = reference.Name;
				if (!name.EndsWith("s") && !name.EndsWith("Cnt") && !name.EndsWith("Num") && (!(reference.PropertyType != typeof(bool)) || !(reference.PropertyType != typeof(int))))
				{
					dictionary.Add(name, new List<string>(new string[1] { name }));
				}
				num++;
			}
			while (num < (nint)properties.LongLength);
		}
		int num2 = 0;
		do
		{
			CommonStorage.Texts.Lang.Index = num2;
			TASKS_PROPS.LoadHints();
			Dictionary<string, List<string>>.KeyCollection.Enumerator enumerator = dictionary.Keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					string current = enumerator.Current;
					List<string> list = dictionary[current];
					text = null;
					if (!TASKS_PROPS.AwardHintProps.TryGetValue(current, out text))
					{
						text = TASKS_PROPS.MakeTaskPropCaption(current);
					}
					list.Add(text);
				}
				while (enumerator.MoveNext());
			}
			num2++;
		}
		while (num2 <= 2);
		List<string> list2 = new List<string>(dictionary.Count);
		Dictionary<string, List<string>>.ValueCollection.Enumerator enumerator2 = dictionary.Values.GetEnumerator();
		if (enumerator2.MoveNext())
		{
			do
			{
				List<string> current2 = enumerator2.Current;
				list2.Add(string.Join(";", current2));
			}
			while (enumerator2.MoveNext());
		}
		return list2;
	}
}
