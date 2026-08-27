using System;
using System.Collections.Generic;
using RAE;
using RSGlobal;

public class SHOP_CATEGORY_FW
{
	public string Name;

	public List<int> Items;

	public List<SHOP_CATEGORY_FW> SubCategories;

	public bool IsItems;

	public string VariableName;

	public static SHOP_CATEGORY_FW Create(string Name)
	{
		SHOP_CATEGORY_FW sHOP_CATEGORY_FW = new SHOP_CATEGORY_FW();
		sHOP_CATEGORY_FW.Name = Name;
		sHOP_CATEGORY_FW.IsItems = true;
		return sHOP_CATEGORY_FW;
	}

	public SHOP_CATEGORY_FW(string sCategory)
	{
		IsItems = false;
		SubCategories = new List<SHOP_CATEGORY_FW>();
		Items = new List<int>();
		int num = 0;
		if (0 < sCategory.Length - 9)
		{
			do
			{
				string text = "[\"name\"]";
				if (!(sCategory.Substring(num, 8) == text))
				{
					string text2 = "name";
					if (sCategory.Substring(num, 4) == text2)
					{
						Name = ParseName(sCategory.Substring(num, sCategory.IndexOf(",", num) - num));
						num = sCategory.IndexOf(",", num) + 1;
						IsItems = true;
					}
				}
				else
				{
					num += 8;
					Name = ParseName(sCategory.Substring(num, sCategory.IndexOf(",", num) - num));
					num = sCategory.IndexOf(",", num) + 1;
				}
				string text3 = "items";
				if (sCategory.Substring(num, 5) == text3)
				{
					int num2 = sCategory.IndexOf("{", num) + 1;
					int num3 = sCategory.IndexOf("}", num2);
					string sItems = sCategory.Substring(num2, num3 - num2);
					ParseItems(sItems);
					num = num3;
				}
				string text4 = "[";
				if (sCategory.Substring(num, 1) == text4)
				{
					int num4 = sCategory.IndexOf("{", num) + 1;
					int num5 = RAE.RSGlobal.FindCloseSymbolIndex(sCategory, "{", "}", num4);
					string sCategory2 = sCategory.Substring(num4, num5 - num4);
					SubCategories.Add(new SHOP_CATEGORY_FW(sCategory2));
					num = num5;
				}
				num++;
			}
			while (num < sCategory.Length - 9);
		}
		GC.KeepAlive(this);
	}

	public SHOP_CATEGORY_FW()
	{
		SubCategories = new List<SHOP_CATEGORY_FW>();
		IsItems = false;
		Items = new List<int>();
	}

	public void AddCategory(string Name)
	{
		SubCategories.Add(Create(Name));
		if (IsItems)
		{
			ref List<int> items = ref SubCategories[0].Items;
			items = Items;
			SubCategories[0].IsItems = true;
			IsItems = false;
			Items = new List<int>();
		}
	}

	public void DeleteCategory(int cat_index)
	{
		if (cat_index >= 0 && SubCategories.Count != 0)
		{
			SubCategories.RemoveAt(cat_index);
			if (SubCategories.Count == 0)
			{
				IsItems = true;
				Items = new List<int>();
			}
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public void AddItem(int id, int pos)
	{
		if (Items == null)
		{
			Items = new List<int>();
		}
		Items.Add(id);
		ChangeItemPos(Items.Count - 1, pos);
		GC.KeepAlive(this);
	}

	public void AddItem(int id)
	{
		if (Items == null)
		{
			Items = new List<int>();
		}
		Items.Add(id);
		GC.KeepAlive(this);
	}

	public void DeleteItem(int index)
	{
		Items.RemoveAt(index);
		GC.KeepAlive(this);
	}

	public void ChangeItemPos(int current_pos, int new_pos)
	{
		if (current_pos != new_pos)
		{
			int value = Items[current_pos];
			int value2 = Items[new_pos];
			Items[new_pos] = value;
			Items[current_pos] = value2;
			GC.KeepAlive(this);
		}
	}

	public string[] GetSubCategories()
	{
		string[] array = new string[SubCategories.Count];
		int num = 0;
		if (0 < SubCategories.Count)
		{
			do
			{
				string name = SubCategories[num].Name;
				array[num] = name;
				num++;
			}
			while (num < SubCategories.Count);
		}
		GC.KeepAlive(this);
		return array;
	}

	public string GetLua(int tabs_count)
	{
		string text = "";
		string text2 = text;
		if (!IsItems)
		{
			string text3 = "\t";
			string text4 = text;
			if (0 < tabs_count)
			{
				int num = tabs_count;
				do
				{
					text4 += text3;
					num--;
				}
				while (num != 0);
			}
			string text5 = "\r\n";
			string text6 = "\",";
			string name = Name;
			text2 = string.Concat(text2, string.Concat(string.Concat(string.Concat(text4 + "[\"name\"] = \"", name), text6), text5));
			int num2 = 0;
			if (0 < SubCategories.Count)
			{
				int tabs_count2 = tabs_count + 1;
				do
				{
					string text7 = "\t";
					string text8 = "";
					if (0 < tabs_count)
					{
						int num3 = tabs_count;
						do
						{
							text8 += text7;
							num3--;
						}
						while (num3 != 0);
					}
					string text9 = "\r\n";
					string text10 = "] = {";
					text2 = string.Concat(text2, string.Concat(string.Concat(string.Concat(text8 + "[", num2 + 1), text10), text9));
					text2 += SubCategories[num2].GetLua(tabs_count2);
					string text11 = "\t";
					string text12 = "";
					if (0 < tabs_count)
					{
						int num4 = tabs_count;
						do
						{
							text12 += text11;
							num4--;
						}
						while (num4 != 0);
					}
					text2 = string.Concat(text2, text12 + "}");
					if (num2 + 1 < SubCategories.Count)
					{
						text2 += ",";
					}
					text2 += "\r\n";
					num2++;
				}
				while (num2 < SubCategories.Count);
			}
		}
		else
		{
			string text13 = "\t";
			string text14 = text;
			if (0 < tabs_count)
			{
				int num5 = tabs_count;
				do
				{
					text14 += text13;
					num5--;
				}
				while (num5 != 0);
			}
			string text15 = "\r\n";
			string text16 = "\",";
			string name2 = Name;
			text2 = string.Concat(text2, string.Concat(string.Concat(string.Concat(text14 + "name = \"", name2), text16), text15));
			string text17 = "\t";
			string text18 = "";
			if (0 < tabs_count)
			{
				int num6 = tabs_count;
				do
				{
					text18 += text17;
					num6--;
				}
				while (num6 != 0);
			}
			string text19 = "\r\n";
			text2 = string.Concat(text2, string.Concat(text18 + "items = {", text19));
			tabs_count++;
			int num7 = 0;
			if (0 < Items.Count)
			{
				do
				{
					string text20 = Items[num7].ToString();
					if (text20 == "-1")
					{
						text20 = VariableName;
					}
					if (num7 + 1 < Items.Count)
					{
						string text21 = "\t";
						string text22 = "";
						if (0 < tabs_count)
						{
							int num8 = tabs_count;
							do
							{
								text22 += text21;
								num8--;
							}
							while (num8 != 0);
						}
						string text23 = "\r\n";
						string text24 = ",";
						text2 = string.Concat(text2, string.Concat(string.Concat(text22 + text20, text24), text23));
					}
					else
					{
						string text25 = "\t";
						string text26 = "";
						if (0 < tabs_count)
						{
							int num9 = tabs_count;
							do
							{
								text26 += text25;
								num9--;
							}
							while (num9 != 0);
						}
						string text27 = "\r\n";
						text2 = string.Concat(text2, string.Concat(text26 + text20, text27));
					}
					num7++;
				}
				while (num7 < Items.Count);
			}
			tabs_count--;
			string text28 = "\t";
			string text29 = "";
			if (0 < tabs_count)
			{
				int num10 = tabs_count;
				do
				{
					text29 += text28;
					num10--;
				}
				while (num10 != 0);
			}
			string text30 = "\r\n";
			text2 = string.Concat(text2, string.Concat(text29 + "}", text30));
		}
		GC.KeepAlive(this);
		return text2;
	}

	private void ParseItems(string sItems)
	{
		sItems = sItems.Replace(" ", "");
		sItems = sItems.Replace("\t", "");
		sItems = sItems.Replace("\r", "");
		sItems = sItems.Replace("\n", "");
		if (sItems.Length > 0)
		{
			string[] array = sItems.Split(',');
			Items = new List<int>(array.Length);
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					if (!global::RSGlobal.RSGlobal.IsUIntFast(array[num]))
					{
						VariableName = array[num];
						Items.Add(-1);
					}
					else
					{
						Items.Add(Convert.ToInt32(array[num]));
					}
					num++;
				}
				while (num < (nint)array.LongLength);
			}
		}
		GC.KeepAlive(this);
	}

	private string ParseName(string DirtyName)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if (0 < DirtyName.Length)
		{
			do
			{
				if (num <= 0)
				{
					string text = "\"";
					if (DirtyName.Substring(num3, 1) == text)
					{
						num = num3 + 1;
					}
				}
				else
				{
					string text2 = "\"";
					if (DirtyName.Substring(num3, 1) == text2)
					{
						num2 = num3;
						break;
					}
				}
				num3++;
			}
			while (num3 < DirtyName.Length);
		}
		string input = DirtyName.Substring(num, num2 - num);
		input = RSCommon.DecodeLuaString(input);
		GC.KeepAlive(this);
		return input;
	}
}
