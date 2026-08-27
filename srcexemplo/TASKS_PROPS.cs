using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using tasks;

public class TASKS_PROPS
{
	public static Dictionary<string, int> AwardHintFlags;

	public static Dictionary<string, string> AwardHintProps;

	public static CommonStorage CStorage;

	public static Dictionary<ReferenceSubType, TASK_PROPS_PART> CurrentTaskProps;

	public static Dictionary<string, int> HintDefaultVals;

	public static Dictionary<string, string> MainHintProps;

	public static void AddTaskItem(ReferenceType section, ReferenceSubType sub_type, int item_id, REFERENCE_ENTRY ref_info)
	{
		TASK_PROPS_PART value = null;
		if (CurrentTaskProps == null)
		{
			CurrentTaskProps = new Dictionary<ReferenceSubType, TASK_PROPS_PART>();
		}
		bool flag;
		if (!(flag = CurrentTaskProps.TryGetValue(sub_type, out value)))
		{
			value = new TASK_PROPS_PART();
			value.section = section;
			value.Items = new List<TASKS_ITEM_ENTRY>();
		}
		else if (value.Items == null)
		{
			value.Items = new List<TASKS_ITEM_ENTRY>();
		}
		TASKS_ITEM_ENTRY item = default(TASKS_ITEM_ENTRY);
		item.item_id = item_id;
		item.ref_info = ref_info;
		value.Items.Add(item);
		if (!flag)
		{
			CurrentTaskProps.Add(sub_type, value);
		}
	}

	public static TASK_PROPS_PART AddTaskProp(ReferenceSubType sub_type, string prop, int val)
	{
		TASK_PROPS_PART tASK_PROPS_PART = null;
		if (CurrentTaskProps == null)
		{
			return null;
		}
		tASK_PROPS_PART = null;
		bool flag;
		if (!(flag = CurrentTaskProps.TryGetValue(sub_type, out tASK_PROPS_PART)))
		{
			tASK_PROPS_PART = new TASK_PROPS_PART();
			tASK_PROPS_PART.Props = new Dictionary<string, int>();
		}
		else if (tASK_PROPS_PART.Props == null)
		{
			tASK_PROPS_PART.Props = new Dictionary<string, int>();
		}
		if (!tASK_PROPS_PART.Props.ContainsKey(prop))
		{
			tASK_PROPS_PART.Props.Add(prop, val);
		}
		if (!flag)
		{
			CurrentTaskProps.Add(sub_type, tASK_PROPS_PART);
		}
		return tASK_PROPS_PART;
	}

	public static void CreateTaskProps(int task_id)
	{
		CurrentTaskProps = new Dictionary<ReferenceSubType, TASK_PROPS_PART>();
	}

	public static void FillProperties(PropertyInfo[] Props, Dictionary<string, string> HintProps, Dictionary<string, int> HintFlags, [MarshalAs(UnmanagedType.U1)] bool IsMain)
	{
		int num = 0;
		if (0 >= (nint)Props.LongLength)
		{
			return;
		}
		do
		{
			PropertyInfo propertyInfo = Props[num];
			string name = propertyInfo.Name;
			bool flag;
			if (!HintProps.ContainsKey(name) && !name.EndsWith("s") && !name.EndsWith("Cnt") && !name.EndsWith("Num") && ((flag = propertyInfo.PropertyType == typeof(bool)) || !(propertyInfo.PropertyType != typeof(int))))
			{
				HintProps.Add(name, MakeTaskPropCaption(name));
				if (IsMain)
				{
					HintFlags.Add(name, 0);
				}
				else if (flag)
				{
					HintFlags.Add(name, 1);
				}
			}
			num++;
		}
		while (num < (nint)Props.LongLength);
	}

	public static void LoadHints()
	{
		MainHintProps = new Dictionary<string, string>();
		HintDefaultVals = new Dictionary<string, int>();
		AwardHintProps = new Dictionary<string, string>();
		AwardHintFlags = new Dictionary<string, int>();
		string text = "\\UserData\\PW_TASKS_HintProperties.csv";
		string path = Application.StartupPath + text;
		if (!File.Exists(path))
		{
			return;
		}
		StreamReader streamReader = File.OpenText(path);
		bool flag = false;
		string text2 = streamReader.ReadLine();
		if (text2 != null)
		{
			do
			{
				if (!string.IsNullOrWhiteSpace(text2) && text2[0] != '/')
				{
					if (text2[0] == '#')
					{
						flag = text2 == "#AWARD_DATA";
					}
					else
					{
						string[] array = text2.Split(';');
						string text3 = array[0];
						int index = CommonStorage.Texts.Lang.Index;
						index = ((index >= (nint)array.LongLength - 1) ? 1 : index);
						string value = array[index + 1];
						if (flag)
						{
							PropertyInfo property = typeof(AWARD_DATA).GetProperty(text3);
							if ((object)property != null)
							{
								AwardHintProps.Add(text3, value);
								if (property.PropertyType == typeof(bool))
								{
									AwardHintFlags.Add(text3, 1);
								}
							}
							else
							{
								string text4 = "' not found!";
								MessageBox.Show(string.Concat("AWARD_DATA property: '" + text3, text4), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							}
						}
						else
						{
							if (text3.Contains("="))
							{
								string[] array2 = text3.Split('=');
								text3 = array2[0];
								string text5 = array2[1];
								if (text5 == "true")
								{
									text5 = "1";
								}
								else if (text5 == "false")
								{
									text5 = "0";
								}
								if (int.TryParse(text5, out var result))
								{
									HintDefaultVals.Add(text3, result);
								}
							}
							if ((object)typeof(ATaskTempl).GetProperty(text3) != null)
							{
								MainHintProps.Add(text3, value);
							}
							else
							{
								string text6 = "' not found!";
								MessageBox.Show(string.Concat("Tasks property: '" + text3, text6), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							}
						}
					}
				}
				text2 = streamReader.ReadLine();
			}
			while (text2 != null);
		}
		streamReader.Close();
		FillProperties(typeof(AWARD_DATA).GetProperties(), AwardHintProps, AwardHintFlags, IsMain: false);
	}

	public static string MakeTaskPropCaption(string prop)
	{
		string newValue = "";
		string oldValue = "m_l";
		string oldValue2 = "m_n";
		string oldValue3 = "m_b";
		string oldValue4 = "m_i";
		return global::RSGlobal.RSGlobal.ConvertTitleCasedPropToNormalEnglish(prop.Replace("m_ul", newValue).Replace(oldValue4, newValue).Replace(oldValue3, newValue)
			.Replace(oldValue2, newValue)
			.Replace(oldValue, newValue));
	}
}
