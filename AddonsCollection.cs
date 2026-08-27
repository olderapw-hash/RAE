using System.Collections.Generic;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;
using UdE;

public class AddonsCollection
{
	private static readonly Dictionary<string, string> OrpheaAddonNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "Physical Attack", "Ataque Físico" },
		{ "Maximum Physical Attack", "Ataque Físico Máximo" },
		{ "Physical Attack +%", "Ataque Físico +%" },
		{ "Magic Attack", "Ataque Mágico" },
		{ "Maximum Magic Attack", "Ataque Mágico Máximo" },
		{ "Magic Attack +%", "Ataque Mágico +%" },
		{ "Physical Defence", "Defesa Física" },
		{ "Physical Defence +%", "Defesa Física +%" },
		{ "Magic Defence", "Defesa Mágica" },
		{ "Metal Resistance", "Defesa de Metal" },
		{ "Wood Resistance", "Defesa de Madeira" },
		{ "Water Resistance", "Defesa de Água" },
		{ "Fire Resistance", "Defesa de Fogo" },
		{ "Earth Resistance", "Defesa de Terra" },
		{ "Critical Hit Rate +%", "Crítico +%" },
		{ "Accuracy", "Precisão" },
		{ "Accuracy +%", "Precisão +%" },
		{ "Evasion", "Esquiva" },
		{ "Evasion +%", "Esquiva +%" },
		{ "Strength", "Força" },
		{ "Dexterity", "Destreza" },
		{ "Magic", "Inteligência" },
		{ "Vitality", "Constituição" },
		{ "Maximum HP +%", "HP Máximo +%" },
		{ "HP Recovery", "Recuperação de HP" },
		{ "MP Recovery", "Recuperação de MP" },
		{ "Channelling -%", "Conjuração -%" },
		{ "Interval Between Hits -", "Intervalo de Ataque -" },
		{ "Maximum Endurance", "Durabilidade Máxima" },
		{ "Soulforce", "Força da Alma" },
		{ "A_A", "Ataque Físico" },
		{ "A_N", "Ataque Mágico" },
		{ "A_I", "Intervalo de Ataque" },
		{ "A_P", "Conjuração" },
		{ "D_L", "Nível de Defesa" }
	};

	private static string LocalizeAddonCaption(string caption)
	{
		if (string.IsNullOrWhiteSpace(caption)) return caption;
		string trimmed = caption.Trim();
		string suffix = string.Empty;
		if (trimmed.EndsWith("+") || trimmed.EndsWith("-"))
		{
			suffix = " " + trimmed.Substring(trimmed.Length - 1);
			trimmed = trimmed.Substring(0, trimmed.Length - 1).TrimEnd();
		}
		string localized;
		if (OrpheaAddonNames.TryGetValue(trimmed, out localized)) return localized + suffix;
		return caption;
	}
	public AddonsParts Abilities;

	public bool bLoaded = false;

	public CommonStorage CStorage;

	public DBReaderClass DBReader;

	public ELEMENTS_DECODED_VALUES DecodedValues;

	public HashSet<int> ElementsAddons;

	public List<AddonsParts> EquipAddons;

	public Dictionary<int, List<AddonsParts>> fEquipAddons;

	public List<int> FilteredListsindices;

	public Dictionary<int, List<AddonsParts>> fRefineAddons;

	public Dictionary<int, int> LastAddons;

	public eList[] Lists;

	public AddonsParts OtherAddons;

	public List<AddonsParts> RefineAddons;

	public SkillsCollection Skills;

	private static float[] factors_pw = new float[12]
	{
		1f, 2f, 3.044f, 4.294f, 5.72f, 7.544f, 9.94f, 13f, 17.044f, 22.3f,
		29f, 37.5f
	};

	private eList list0;

	private ushort version;

	public AddonsCollection(eList[] Lists, [MarshalAs(UnmanagedType.U1)] bool bEnableFilter, DBReaderClass DBReader, Dictionary<int, int> LastAddons, ELEMENTS_DECODED_VALUES DecodedValues, SkillsCollection Skills)
	{
		CStorage = DBReader.CStorage;
		this.Lists = Lists;
		list0 = Lists[0];
		version = DBReader.file_version;
		this.DBReader = DBReader;
		this.LastAddons = LastAddons;
		this.DecodedValues = DecodedValues;
		this.Skills = Skills;
		(FilteredListsindices = new List<int>()).Add(0);
		fRefineAddons = new Dictionary<int, List<AddonsParts>>();
		fEquipAddons = new Dictionary<int, List<AddonsParts>>();
		try
		{
			CreateRefineDB();
			CreateEquipDB();
			CreateAbilitiesDB();
			CreateOtherDB();
			AddonsParts otherAddons = OtherAddons;
			int num = ((otherAddons != null && (nint)otherAddons.IDs.LongLength > 0) ? 1 : 0);
			bLoaded = (byte)num != 0;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		if (RefineAddons != null)
		{
			List<AddonsParts> value = new List<AddonsParts>(3)
			{
				RefineAddons[0],
				RefineAddons[1],
				RefineAddons[2]
			};
			fRefineAddons.Add(ListsHelper.GetListIndexByListType(Lists, ItemType.PW_WEAPON_ESSENCE), value);
			List<AddonsParts> value2 = new List<AddonsParts>(1) { RefineAddons[3] };
			fRefineAddons.Add(ListsHelper.GetListIndexByListType(Lists, ItemType.PW_ARMOR_ESSENCE), value2);
			List<AddonsParts> list = new List<AddonsParts>(4)
			{
				RefineAddons[4],
				RefineAddons[5],
				RefineAddons[6]
			};
			if ((uint)version > 62u)
			{
				list.Add(RefineAddons[7]);
			}
			fRefineAddons.Add(ListsHelper.GetListIndexByListType(Lists, ItemType.PW_DECORATION_ESSENCE), list);
		}
		GC.KeepAlive(this);
	}

	public void CreateAddonsCache(eList SourceList, int firstvalueindex, int lastvalueindex, int step)
	{
		ElementsAddons = new HashSet<int>();
		int num = SourceList.elementValues.Length;
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				int num3 = firstvalueindex;
				if (firstvalueindex <= lastvalueindex)
				{
					do
					{
						uint valueIFast = (uint)SourceList.GetValueIFast(num2, num3);
						if (valueIFast != 0)
						{
							ElementsAddons.Add((int)valueIFast);
						}
						num3 = step + num3;
					}
					while (num3 <= lastvalueindex);
				}
				num2++;
			}
			while (num2 < num);
		}
		GC.KeepAlive(this);
	}

	public string Decode_EquipAddon(string id)
	{
		if (id == "0")
		{
			GC.KeepAlive(this);
			return "...";
		}
		List<AddonsParts> equipAddons = EquipAddons;
		if (equipAddons != null)
		{
			List<AddonsParts>.Enumerator enumerator = equipAddons.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					AddonsParts current = enumerator.Current;
					int num = 0;
					string[] iDs = current.IDs;
					if (0 >= (nint)iDs.LongLength)
					{
						continue;
					}
					do
					{
						if (!(iDs[num] == id))
						{
							num++;
							iDs = current.IDs;
							continue;
						}
						GC.KeepAlive(this);
						return current.values[num];
					}
					while (num < (nint)iDs.LongLength);
				}
				while (enumerator.MoveNext());
			}
		}
		AddonsParts abilities = Abilities;
		if (abilities != null)
		{
			int num2 = 0;
			string[] iDs2 = abilities.IDs;
			if (0 < (nint)iDs2.LongLength)
			{
				do
				{
					if (!(iDs2[num2] == id))
					{
						num2++;
						iDs2 = Abilities.IDs;
						continue;
					}
					return Abilities.values[num2];
				}
				while (num2 < (nint)iDs2.LongLength);
			}
		}
		return FindInOtherAddons(id);
	}

	public string Decode_Refine(string id)
	{
		if (id == "0")
		{
			GC.KeepAlive(this);
			return "None";
		}
		List<AddonsParts> refineAddons = RefineAddons;
		if (refineAddons == null)
		{
			return "Refine DB not found!";
		}
		List<AddonsParts>.Enumerator enumerator = refineAddons.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				AddonsParts current = enumerator.Current;
				int num = 0;
				string[] iDs = current.IDs;
				if (0 >= (nint)iDs.LongLength)
				{
					continue;
				}
				do
				{
					if (!(iDs[num] == id))
					{
						num++;
						iDs = current.IDs;
						continue;
					}
					GC.KeepAlive(this);
					return current.values[num];
				}
				while (num < (nint)iDs.LongLength);
			}
			while (enumerator.MoveNext());
		}
		return FindInOtherAddons(id);
	}

	public List<AddonsParts> FilterAddons(List<AddonsParts> Source, int ListIndex, string fieldname1, string fieldname2, int step)
	{
		if (Source == null)
		{
			return new List<AddonsParts>();
		}
		eList eList2 = Lists[ListIndex];
		bool flag = false;
		int num = 0;
		int index = 0;
		int firstvalueindex = eList2.get_fields(fieldname1);
		int lastvalueindex = eList2.get_fields(fieldname2);
		List<AddonsParts> list = new List<AddonsParts>(40);
		// Every AddonsParts entry is filtered against the same source fields.
		// Rebuilding this set inside the loop rescanned the complete equipment
		// list thousands of times on PW v145, producing several GB of temporary
		// allocations and keeping the UI thread busy. Build it once per filter.
		CreateAddonsCache(eList2, firstvalueindex, lastvalueindex, step);
		List<AddonsParts>.Enumerator enumerator = Source.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				AddonsParts current = enumerator.Current;
				if (current == null)
				{
					break;
				}
				int index2 = current.Index;
				int num2 = index2;
				if (num2 == 12 || (uint)(num2 - 15) <= 19u)
				{
					continue;
				}
				int num3 = 0;
				int num4 = 0;
				string[] iDs = current.IDs;
				if (0 < (nint)iDs.LongLength)
				{
					int num5 = num - 1;
					do
					{
						int item = global::RSGlobal.RSGlobal.UIntParseFast(iDs[num4]);
						if (ElementsAddons.Contains(item))
						{
							if (!flag)
							{
								num++;
								num5++;
								index = num5;
								list.Add(new AddonsParts());
								ref string caption = ref list[num5].Caption;
								caption = current.Caption;
								ref bool bFloat = ref list[num5].bFloat;
								bFloat = current.bFloat;
								ref bool bPercent = ref list[num5].bPercent;
								bPercent = current.bPercent;
								flag = true;
							}
							num3++;
							Array.Resize(ref list[index].IDs, num3);
							Array.Resize(ref list[index].values, num3);
							string[] iDs2 = current.IDs;
							list[index].IDs[num3 - 1] = iDs2[num4];
							string[] values = current.values;
							list[index].values[num3 - 1] = values[num4];
							list[index].IdsHashes.Add(item);
						}
						num4++;
						iDs = current.IDs;
					}
					while (num4 < (nint)iDs.LongLength);
				}
				flag = false;
			}
			while (enumerator.MoveNext());
		}
		ElementsAddons.Clear();
		GC.KeepAlive(this);
		return list;
	}

	public List<AddonsParts> FilterAddons(List<AddonsParts> Source, int ListIndex, string fieldname1, string fieldname2)
	{
		return FilterAddons(Source, ListIndex, fieldname1, fieldname2, 1);
	}

	public string FindInOtherAddons(string id)
	{
		AddonsParts otherAddons = OtherAddons;
		if (otherAddons != null)
		{
			int num = 0;
			string[] iDs = otherAddons.IDs;
			if (0 < (nint)iDs.LongLength)
			{
				do
				{
					if (!(iDs[num] == id))
					{
						num++;
						iDs = OtherAddons.IDs;
						continue;
					}
					return OtherAddons.values[num];
				}
				while (num < (nint)iDs.LongLength);
			}
		}
		string result = id + " (Addon NOT FOUND)";
		GC.KeepAlive(this);
		return result;
	}

	public string GetAddonName(string id)
	{
		List<AddonsParts> equipAddons = EquipAddons;
		if (equipAddons != null)
		{
			List<AddonsParts>.Enumerator enumerator = equipAddons.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					AddonsParts current = enumerator.Current;
					int num = 0;
					string[] iDs = current.IDs;
					if (0 >= (nint)iDs.LongLength)
					{
						continue;
					}
					do
					{
						if (!(iDs[num] == id))
						{
							num++;
							iDs = current.IDs;
							continue;
						}
						GC.KeepAlive(this);
						return current.values[num];
					}
					while (num < (nint)iDs.LongLength);
				}
				while (enumerator.MoveNext());
			}
		}
		List<AddonsParts> refineAddons = RefineAddons;
		if (refineAddons != null)
		{
			List<AddonsParts>.Enumerator enumerator2 = refineAddons.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				do
				{
					AddonsParts current2 = enumerator2.Current;
					int num2 = 0;
					string[] iDs2 = current2.IDs;
					if (0 >= (nint)iDs2.LongLength)
					{
						continue;
					}
					do
					{
						if (!(iDs2[num2] == id))
						{
							num2++;
							iDs2 = current2.IDs;
							continue;
						}
						GC.KeepAlive(this);
						return current2.values[num2];
					}
					while (num2 < (nint)iDs2.LongLength);
				}
				while (enumerator2.MoveNext());
			}
		}
		AddonsParts otherAddons = OtherAddons;
		if (otherAddons != null)
		{
			int num3 = 0;
			string[] iDs3 = otherAddons.IDs;
			if (0 < (nint)iDs3.LongLength)
			{
				do
				{
					if (!(iDs3[num3] == id))
					{
						num3++;
						iDs3 = OtherAddons.IDs;
						continue;
					}
					return OtherAddons.values[num3];
				}
				while (num3 < (nint)iDs3.LongLength);
			}
		}
		AddonsParts abilities = Abilities;
		if (abilities != null)
		{
			int num4 = 0;
			string[] iDs4 = abilities.IDs;
			if (0 < (nint)iDs4.LongLength)
			{
				do
				{
					if (!(iDs4[num4] == id))
					{
						num4++;
						iDs4 = Abilities.IDs;
						continue;
					}
					return Abilities.values[num4];
				}
				while (num4 < (nint)iDs4.LongLength);
			}
		}
		string result = TextStorage.TEXTS._GetText(347, 0, null);
		GC.KeepAlive(this);
		return result;
	}

	public string GetAddonNameByID(int id)
	{
		if (DBReader.Game == GAMES.PW && id == 2311)
		{
			string result = TextStorage.TEXTS._GetText(888, 0, null);
			GC.KeepAlive(this);
			return result;
		}
		if (Abilities != null)
		{
			int num = id;
			if (Array.IndexOf(Abilities.IDs, num.ToString()) > -1)
			{
				int num2 = list0.IDs.IndexOf(id);
				if (num2 > -1)
				{
					int valueIFast = list0.GetValueIFast(num2, 3);
					if (Skills != null)
					{
						string text = Skills.GetSkillDesc(valueIFast, bNormalText: true);
						if (string.IsNullOrWhiteSpace(text))
						{
							text = Skills.GetSkillName(valueIFast, bNormalText: true);
						}
						GC.KeepAlive(this);
						return text;
					}
				}
			}
		}
		int num3 = id;
		string addonName = GetAddonName(num3.ToString());
		GC.KeepAlive(this);
		return addonName;
	}

	public string GetAddonTitle(string id)
	{
		List<AddonsParts> equipAddons = EquipAddons;
		if (equipAddons != null)
		{
			List<AddonsParts>.Enumerator enumerator = equipAddons.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					AddonsParts current = enumerator.Current;
					int num = 0;
					string[] iDs = current.IDs;
					if (0 >= (nint)iDs.LongLength)
					{
						continue;
					}
					do
					{
						if (!(iDs[num] == id))
						{
							num++;
							iDs = current.IDs;
							continue;
						}
						GC.KeepAlive(this);
						return current.Caption;
					}
					while (num < (nint)iDs.LongLength);
				}
				while (enumerator.MoveNext());
			}
		}
		List<AddonsParts> refineAddons = RefineAddons;
		if (refineAddons != null)
		{
			List<AddonsParts>.Enumerator enumerator2 = refineAddons.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				do
				{
					AddonsParts current2 = enumerator2.Current;
					int num2 = 0;
					string[] iDs2 = current2.IDs;
					if (0 >= (nint)iDs2.LongLength)
					{
						continue;
					}
					do
					{
						if (!(iDs2[num2] == id))
						{
							num2++;
							iDs2 = current2.IDs;
							continue;
						}
						GC.KeepAlive(this);
						return current2.Caption;
					}
					while (num2 < (nint)iDs2.LongLength);
				}
				while (enumerator2.MoveNext());
			}
		}
		AddonsParts otherAddons = OtherAddons;
		if (otherAddons != null)
		{
			int num3 = 0;
			string[] iDs3 = otherAddons.IDs;
			if (0 < (nint)iDs3.LongLength)
			{
				do
				{
					if (!(iDs3[num3] == id))
					{
						num3++;
						iDs3 = OtherAddons.IDs;
						continue;
					}
					return OtherAddons.captions[num3];
				}
				while (num3 < (nint)iDs3.LongLength);
			}
		}
		AddonsParts abilities = Abilities;
		if (abilities != null)
		{
			int num4 = Array.IndexOf(abilities.IDs, id);
			if (num4 > -1)
			{
				GC.KeepAlive(this);
				return Abilities.values[num4];
			}
		}
		return "Unknown +";
	}

	public string GetAddonTitleByID(int id)
	{
		if (id == 2311)
		{
			string result = TextStorage.TEXTS._GetText(888, 0, null);
			GC.KeepAlive(this);
			return result;
		}
		if (Abilities != null)
		{
			int num = id;
			if (Array.IndexOf(Abilities.IDs, num.ToString()) > -1)
			{
				int num2 = list0.IDs.IndexOf(id);
				if (num2 > -1)
				{
					int valueIFast = list0.GetValueIFast(num2, 3);
					string skillName = Skills.GetSkillName(valueIFast, bNormalText: false);
					GC.KeepAlive(this);
					return skillName;
				}
			}
		}
		int num3 = id;
		string addonTitle = GetAddonTitle(num3.ToString());
		GC.KeepAlive(this);
		return addonTitle;
	}

	public int GetRefineBonus(int refine_level, int basenum)
	{
		int result = (int)Math.Floor((double)factors_pw[refine_level - 1] * (double)(float)basenum);
		GC.KeepAlive(this);
		return result;
	}

	public int id2index(string id)
	{
		if (id == "0")
		{
			GC.KeepAlive(this);
			return -1;
		}
		object obj = Convert.ToInt32(id);
		int num = 0;
		object[][] elementValues = list0.elementValues;
		int num2 = elementValues.Length;
		if (0 < num2)
		{
			do
			{
				if ((int)obj != (int)elementValues[num][0])
				{
					num++;
					continue;
				}
				GC.KeepAlive(this);
				return num;
			}
			while (num < num2);
		}
		return -1;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsAbility(string id)
	{
		AddonsParts abilities = Abilities;
		if (abilities != null)
		{
			int num = 0;
			string[] iDs = abilities.IDs;
			if (0 < (nint)iDs.LongLength)
			{
				do
				{
					if (!(iDs[num] == id))
					{
						num++;
						iDs = Abilities.IDs;
						continue;
					}
					return true;
				}
				while (num < (nint)iDs.LongLength);
			}
		}
		GC.KeepAlive(this);
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsAbility(int id)
	{
		int num = id;
		bool result = IsAbility(num.ToString());
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsPercentAddon(string id)
	{
		List<AddonsParts> equipAddons = EquipAddons;
		if (equipAddons != null)
		{
			List<AddonsParts>.Enumerator enumerator = equipAddons.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					AddonsParts current = enumerator.Current;
					int num = 0;
					string[] iDs = current.IDs;
					if (0 >= (nint)iDs.LongLength)
					{
						continue;
					}
					do
					{
						if (!(iDs[num] == id))
						{
							num++;
							iDs = current.IDs;
							continue;
						}
						GC.KeepAlive(this);
						return current.bPercent;
					}
					while (num < (nint)iDs.LongLength);
				}
				while (enumerator.MoveNext());
			}
		}
		return false;
	}

	public unsafe void RefineArmor(string id, int refine_level, int* hp)
	{
		if (RefineAddons == null)
		{
			return;
		}
		if (!(id == "0") && (uint)(refine_level - 1) <= 11u)
		{
			List<AddonsParts>.Enumerator enumerator = RefineAddons.GetEnumerator();
			if (!enumerator.MoveNext())
			{
				return;
			}
			do
			{
				AddonsParts current = enumerator.Current;
				int num = 0;
				string[] iDs = current.IDs;
				if (0 >= (nint)iDs.LongLength)
				{
					continue;
				}
				do
				{
					if (!(iDs[num] == id))
					{
						num++;
						iDs = current.IDs;
						continue;
					}
					int refineBonus = GetRefineBonus(refine_level, current.realvalues[num]);
					*hp += refineBonus;
					GC.KeepAlive(this);
					return;
				}
				while (num < (nint)iDs.LongLength);
			}
			while (enumerator.MoveNext());
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public unsafe void RefineOrnament(string id, int refine_level, ITEMDATA* data)
	{
		if (RefineAddons == null)
		{
			return;
		}
		if (!(id == "0") && (uint)(refine_level - 1) <= 11u)
		{
			int num = 0;
			if (0 < RefineAddons.Count)
			{
				do
				{
					AddonsParts addonsParts = RefineAddons[num];
					int num2 = 0;
					string[] iDs = addonsParts.IDs;
					if (0 < (nint)iDs.LongLength)
					{
						do
						{
							if (!(iDs[num2] == id))
							{
								num2++;
								iDs = addonsParts.IDs;
								continue;
							}
							int refineBonus = GetRefineBonus(refine_level, addonsParts.realvalues[num2]);
							int length = addonsParts.Caption.IndexOf("+") - 1;
							addonsParts.Caption.Substring(0, length);
							switch (num)
							{
							case 4:
								((int*)data)[18] += refineBonus;
								break;
							case 5:
								((int*)data)[19] += refineBonus;
								((int*)data)[20] += refineBonus;
								((int*)data)[21] += refineBonus;
								((int*)data)[22] += refineBonus;
								((int*)data)[23] += refineBonus;
								break;
							case 7:
								((int*)data)[7] += refineBonus;
								break;
							default:
								((int*)data)[18] += refineBonus;
								((int*)data)[19] += refineBonus;
								((int*)data)[20] += refineBonus;
								((int*)data)[21] += refineBonus;
								((int*)data)[22] += refineBonus;
								((int*)data)[23] += refineBonus;
								break;
							}
							return;
						}
						while (num2 < (nint)iDs.LongLength);
					}
					num++;
				}
				while (num < RefineAddons.Count);
			}
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public unsafe void RefineWeapon(string id, int refine_level, int* min_fatc, int* max_fatc, int* min_matc, int* max_matc)
	{
		if (RefineAddons == null)
		{
			return;
		}
		if (!(id == "0") && (uint)(refine_level - 1) <= 11u)
		{
			int num = 0;
			if (0 < RefineAddons.Count)
			{
				do
				{
					AddonsParts addonsParts = RefineAddons[num];
					int num2 = 0;
					string[] iDs = addonsParts.IDs;
					if (0 < (nint)iDs.LongLength)
					{
						do
						{
							if (!(iDs[num2] == id))
							{
								num2++;
								iDs = addonsParts.IDs;
								continue;
							}
							int refineBonus = GetRefineBonus(refine_level, addonsParts.realvalues[num2]);
							int length = addonsParts.Caption.IndexOf("+") - 1;
							addonsParts.Caption.Substring(0, length);
							switch (num)
							{
							case 0:
								*min_fatc += refineBonus;
								*max_fatc += refineBonus;
								break;
							case 1:
								*min_matc += refineBonus;
								*max_matc += refineBonus;
								break;
							case 2:
								*min_fatc += refineBonus;
								*max_fatc += refineBonus;
								*min_matc += refineBonus;
								*max_matc += refineBonus;
								break;
							}
							return;
						}
						while (num2 < (nint)iDs.LongLength);
					}
					num++;
				}
				while (num < RefineAddons.Count);
			}
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	public void Refresh()
	{
		UpdateEquipAddons();
		UpdateRefine();
		CreateOtherDB();
	}

	public void UpdateEquipAddons()
	{
		List<AddonsParts> equipAddons = EquipAddons;
		if (equipAddons == null)
		{
			return;
		}
		List<AddonsParts>.Enumerator enumerator = equipAddons.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				AddonsParts current = enumerator.Current;
				if (current.bPercent)
				{
					current.Caption = current.Caption.Replace("%", "");
				}
				string[] iDs = current.IDs;
				current.values = new string[(nint)iDs.LongLength];
				int num = 0;
				if (0 < (nint)iDs.LongLength)
				{
					do
					{
						int num2 = id2index(current.IDs[num]);
						if (num2 >= 0)
						{
							if (!current.bFloat)
							{
								string text = ((int)list0.elementValues[num2][3]).ToString();
								string text2 = ((int)list0.elementValues[num2][4]).ToString();
								object[] array = list0.elementValues[num2];
								switch ((int)array[2])
								{
								default:
								{
									string text4 = ((int)array[5]).ToString();
									string text5 = "~";
									current.values[num] = string.Concat(string.Concat(string.Concat(string.Concat(current.Caption + text, text5), text2), text5), text4);
									break;
								}
								case 2:
									if (text != text2)
									{
										string text3 = "~";
										current.values[num] = string.Concat(string.Concat(current.Caption + text, text3), text2);
									}
									else
									{
										current.values[num] = current.Caption + text;
									}
									break;
								case 1:
									current.values[num] = current.Caption + text;
									break;
								}
							}
							else
							{
								float num3 = BitConverter.ToSingle(BitConverter.GetBytes((int)list0.elementValues[num2][3]), 0);
								GC.KeepAlive(this);
								float num4 = num3;
								float num5 = BitConverter.ToSingle(BitConverter.GetBytes((int)list0.elementValues[num2][4]), 0);
								GC.KeepAlive(this);
								float num6 = num5;
								bool bPercent;
								if (bPercent = current.bPercent)
								{
									num4 = num3 * 100f;
								}
								if (bPercent)
								{
									num6 = num5 * 100f;
								}
								float num7 = num4;
								string text6 = num7.ToString();
								float num8 = num6;
								string text7 = num8.ToString();
								switch ((int)list0.elementValues[num2][2])
								{
								case 2:
									if (text6 != text7)
									{
										string text8 = "~";
										current.values[num] = string.Concat(string.Concat(current.Caption + text6, text8), text7);
									}
									else
									{
										current.values[num] = current.Caption + text6;
									}
									break;
								case 1:
									current.values[num] = current.Caption + text6;
									break;
								}
								if (current.bPercent)
								{
									current.values[num] = current.values[num] + "%";
								}
							}
						}
						num++;
					}
					while (num < (nint)current.IDs.LongLength);
				}
				if (current.bPercent)
				{
					current.Caption += "%";
				}
			}
			while (enumerator.MoveNext());
		}
		GC.KeepAlive(this);
	}

	public void UpdateRefine()
	{
		List<AddonsParts> refineAddons = RefineAddons;
		if (refineAddons == null)
		{
			return;
		}
		List<AddonsParts>.Enumerator enumerator = refineAddons.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return;
		}
		do
		{
			AddonsParts current = enumerator.Current;
			string[] iDs = current.IDs;
			current.values = new string[(nint)iDs.LongLength];
			current.realvalues = new int[(nint)iDs.LongLength];
			int num = 0;
			if (0 >= (nint)iDs.LongLength)
			{
				continue;
			}
			do
			{
				int num2 = id2index(current.IDs[num]);
				if (num2 >= 0)
				{
					int num3 = (int)list0.elementValues[num2][3];
					string text = current.Caption + num3;
					current.values[num] = text;
					ref int reference = ref current.realvalues[num];
					reference = (int)list0.elementValues[num2][3];
				}
				num++;
			}
			while (num < (nint)current.IDs.LongLength);
		}
		while (enumerator.MoveNext());
	}

	public void ValidateFilter(int l)
	{
		List<int> filteredListsindices = FilteredListsindices;
		if (filteredListsindices != null && !filteredListsindices.Contains(l))
		{
			FilteredListsindices.Add(l);
			switch (Lists[l].uListName)
			{
			case "WEAPON_ESSENCE":
				if ((uint)version >= 153u)
				{
					fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "addons_1_id_addon", "hides_16_id_hide", 2));
				}
				else
				{
					fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "addons_1_id_addon", "uniques_16_id_unique", 2));
				}
				break;
			case "ARMOR_ESSENCE":
				fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "addons_1_id_addon", "rands_32_id_rand", 2));
				break;
			case "DECORATION_ESSENCE":
				fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "addons_1_id_addon", "rands_32_id_rand", 2));
				break;
			case "PROJECTILE_ESSENCE":
			{
				string fieldname9 = "id_addon3";
				string fieldname10 = "id_addon0";
				List<AddonsParts> equipAddons5 = EquipAddons;
				List<AddonsParts> value5 = FilterAddons(equipAddons5, l, fieldname10, fieldname9, 1);
				fEquipAddons.Add(l, value5);
				break;
			}
			case "STONE_ESSENCE":
			{
				string fieldname7 = "id_addon_defence";
				string fieldname8 = "id_addon_damage";
				List<AddonsParts> equipAddons4 = EquipAddons;
				List<AddonsParts> value4 = FilterAddons(equipAddons4, l, fieldname8, fieldname7, 1);
				fEquipAddons.Add(l, value4);
				break;
			}
			case "SUITE_ESSENCE":
			{
				string fieldname5 = "addons_11_id";
				string fieldname6 = "addons_1_id";
				List<AddonsParts> equipAddons3 = EquipAddons;
				List<AddonsParts> value3 = FilterAddons(equipAddons3, l, fieldname6, fieldname5, 1);
				fEquipAddons.Add(l, value3);
				break;
			}
			case "BIBLE_ESSENCE":
			{
				string fieldname3 = "id_addons_10";
				string fieldname4 = "id_addons_1";
				List<AddonsParts> equipAddons2 = EquipAddons;
				List<AddonsParts> value2 = FilterAddons(equipAddons2, l, fieldname4, fieldname3, 1);
				fEquipAddons.Add(l, value2);
				break;
			}
			case "SHARPENER_ESSENCE":
				fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "addon_1", "addon_3", 2));
				break;
			case "ENGRAVE_ESSENCE":
				fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "addons_1_id", "addons_32_id", 2));
				break;
			case "POKER_ESSENCE":
			{
				string fieldname = "addon_4";
				string fieldname2 = "addon_1";
				List<AddonsParts> equipAddons = EquipAddons;
				List<AddonsParts> value = FilterAddons(equipAddons, l, fieldname2, fieldname, 1);
				fEquipAddons.Add(l, value);
				break;
			}
			case "ASTROLABE_ESSENCE":
				fEquipAddons.Add(l, FilterAddons(EquipAddons, l, "rands_1_id_rand", "rands_32_id_rand", 3));
				break;
			}
		}
		GC.KeepAlive(this);
	}

	private void CreateAbilitiesDB()
	{
		string baseName = "abilities";
		DBReaderClass dBReader = DBReader;
		string fn = null;
		string[] array = dBReader.Read(baseName, bVersion2: false, ref fn);
		if (array != null && array.Length != 0)
		{
			Abilities = new AddonsParts();
			string caption = TextStorage.TEXTS._GetText(191, 0, null);
			Abilities.Caption = caption;
			Abilities.IDs = new string[(nint)array.LongLength];
			Abilities.values = new string[(nint)array.LongLength];
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					char[] separator = new char[1] { '\t' };
					string[] array2 = array[num].Split(separator);
					Abilities.IDs[num] = array2[0];
					Abilities.values[num] = array2[1];
					num++;
				}
				while (num < (nint)array.LongLength);
			}
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void CreateEquipDB()
	{
		string fn = null;
		string[] array = DBReader.Read("addons", bVersion2: false, ref fn);
		if (array != null)
		{
			int num = array.Length;
			if (num >= 2)
			{
				if (num % 2 != 0)
				{
					throw new ApplicationException("Incorrect line count: " + fn);
				}
				int num2 = num / 2;
				EquipAddons = new List<AddonsParts>(num2);
				int num3 = 0;
				if (0 < num2)
				{
					do
					{
						EquipAddons.Add(new AddonsParts());
						EquipAddons[num3].Index = num3;
						char[] separator = new char[1] { '\t' };
						string[] array2 = array[num3 * 2].Split(separator);
						if (array2[0].Contains("%"))
						{
							EquipAddons[num3].bFloat = true;
							EquipAddons[num3].bPercent = true;
						}
						if ((nint)array2.LongLength >= 2)
						{
							if (array2[1] == "1")
							{
								EquipAddons[num3].bFloat = true;
							}
							if ((nint)array2.LongLength == 3 && array2[2] == "1")
							{
								EquipAddons[num3].bPercent = true;
							}
						}
						if (!array2[0].Contains("+") && !array2[0].Contains("-"))
						{
							array2[0] += " +";
						}
						ref string caption = ref EquipAddons[num3].Caption;
						caption = LocalizeAddonCaption(array2[0]);
						char[] separator2 = new char[1] { ' ' };
						string[] iDs = array[num3 * 2 + 1].Split(separator2);
						EquipAddons[num3].IDs = iDs;
						num3++;
					}
					while (num3 < num2);
				}
				UpdateEquipAddons();
				return;
			}
		}
		GC.KeepAlive(this);
	}

	private void CreateOtherDB()
	{
		OtherAddons = new AddonsParts();
		string caption = TextStorage.TEXTS._GetText(192, 0, null);
		OtherAddons.Caption = caption;
		OtherAddons.IDs = new string[(nint)list0.elementValues.LongLength];
		OtherAddons.values = new string[(nint)list0.elementValues.LongLength];
		OtherAddons.captions = new string[(nint)list0.elementValues.LongLength];
		int num = 0;
		num = ((DBReader.GamePrefix != "PW") ? 1 : num);
		int num2 = 0;
		if (0 < (nint)OtherAddons.IDs.LongLength)
		{
			int num3 = num + 2;
			int f = num + 3;
			int f2 = num + 4;
			do
			{
				int num4 = (int)list0.elementValues[num2][0];
				OtherAddons.IDs[num2] = num4.ToString();
				string text = null;
				if (DBReader.Game == GAMES.JD)
				{
					decimal value = (int)list0.elementValues[num2][2];
					text = DecodedValues.DecodeValue(33, value);
				}
				if (text == null || text == "Unknown")
				{
					text = list0.GetValue(num2, 1).Trim();
				}
				text = LocalizeAddonCaption(text);
				int num5 = (int)list0.elementValues[num2][num3];
				string text2;
				while (true)
				{
					if (text.Contains("("))
					{
						text = text.Replace("(", "");
					}
					if (text.Contains(")"))
					{
						text = text.Replace(")", "");
					}
					bool is_percent = false;
					if (text.Contains("%"))
					{
						text = text.Replace("%", "");
						is_percent = true;
					}
					if (text.EndsWith(" sec"))
					{
						text = text.Substring(0, text.Length - 4);
					}
					else if (text.EndsWith(" с"))
					{
						text = text.Substring(0, text.Length - 2);
					}
					else if (text.EndsWith(" сек"))
					{
						text = text.Substring(0, text.Length - 4);
					}
					text2 = "+";
					if (text.Contains(" -"))
					{
						text2 = "-";
					}
					else if (text.Contains(" на "))
					{
						text2 = "";
					}
					text = text.Trim();
					int num6 = 0;
					int num7 = text.Length - 1;
					if (num7 > 0)
					{
						do
						{
							char c = text[num7];
							if ((uint)(ushort)(c + 65504) > 32u)
							{
								break;
							}
							num6++;
							num7--;
						}
						while (num7 > 0);
						if (num6 > 0)
						{
							text = text.Substring(0, text.Length - num6);
						}
					}
					string addonValue = GetAddonValue(num2, f, is_percent);
					string addonValue2 = GetAddonValue(num2, f2, is_percent);
					if (num5 != 1)
					{
						if (num5 != 2)
						{
							if (num5 > 3 && DBReader.Game == GAMES.PW)
							{
								num5 -= 3;
								int valueIFast = list0.GetValueIFast(num2, 5);
								if (valueIFast > 0)
								{
									text = GetAddonTitleByID(valueIFast);
									continue;
								}
								text = "NOT_SET";
								OtherAddons.values[num2] = text;
								break;
							}
							string text3 = "~";
							OtherAddons.values[num2] = string.Concat(string.Concat(string.Concat(string.Concat(text + " ", text2), addonValue), text3), addonValue2);
							break;
						}
						string text4 = "~";
						OtherAddons.values[num2] = string.Concat(string.Concat(string.Concat(string.Concat(text + " ", text2), addonValue), text4), addonValue2);
						break;
					}
					OtherAddons.values[num2] = string.Concat(string.Concat(text + " ", text2), addonValue);
					break;
				}
				OtherAddons.captions[num2] = string.Concat(text + " ", text2);
				num2++;
			}
			while (num2 < (nint)OtherAddons.IDs.LongLength);
		}
		GC.KeepAlive(this);
	}

	private void CreateRefineDB()
	{
		string baseName = "refine";
		DBReaderClass dBReader = DBReader;
		string fn = null;
		string[] array = dBReader.Read(baseName, bVersion2: false, ref fn);
		if (array != null)
		{
			int num = array.Length;
			if (num >= 2 && num % 2 == 0)
			{
				int num2 = num / 2;
				RefineAddons = new List<AddonsParts>(num2);
				int num3 = 0;
				if (0 < num2)
				{
					do
					{
						RefineAddons.Add(new AddonsParts());
						ref string caption = ref RefineAddons[num3].Caption;
						int num4 = num3 * 2;
						caption = array[num4];
						char[] separator = new char[1] { ' ' };
						string[] iDs = array[num4 + 1].Split(separator);
						RefineAddons[num3].IDs = iDs;
						num3++;
					}
					while (num3 < num2);
				}
				UpdateRefine();
				return;
			}
		}
		GC.KeepAlive(this);
	}

	private string GetAddonValue(int e, int f, [MarshalAs(UnmanagedType.U1)] bool is_percent)
	{
		if (IsFloatAddon(e, f, is_percent))
		{
			float num = BitConverter.ToSingle(BitConverter.GetBytes((int)list0.elementValues[e][f]), 0);
			GC.KeepAlive(this);
			if (is_percent)
			{
				string result = global::RSGlobal.RSGlobal.ToPercent(num, 4);
				GC.KeepAlive(this);
				return result;
			}
			float num2 = num;
			string result2 = num2.ToString("F2");
			GC.KeepAlive(this);
			return result2;
		}
		string result3 = ((int)list0.elementValues[e][f]).ToString();
		GC.KeepAlive(this);
		return result3;
	}

	private string GetAddonValue(int e, int f)
	{
		return GetAddonValue(e, f, is_percent: false);
	}

	private float int2float(int number)
	{
		float result = BitConverter.ToSingle(BitConverter.GetBytes(number), 0);
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsFloatAddon(int e, int f, [MarshalAs(UnmanagedType.U1)] bool is_percent)
	{
		eList eList2 = list0;
		FIELD_DATA_TYPE_ENUM customAddonType = CommonStorage.AParams.GetCustomAddonType(eList2.getid(e));
		if (customAddonType > FIELD_DATA_TYPE_ENUM.Unknown)
		{
			GC.KeepAlive(this);
			int num = ((f < 5 && customAddonType == FIELD_DATA_TYPE_ENUM.Float) ? 1 : 0);
			return (byte)num != 0;
		}
		if (!is_percent && (int)Lists[0].elementValues[e][f] <= 500000000)
		{
			return false;
		}
		return true;
	}
}
