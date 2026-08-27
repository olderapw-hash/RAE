using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class SkillsCollection
{
	public eList[] Lists;

	public SkillsBase CommonSkills;

	public HashSet<int> PotionsSkillsIDs;

	public string Game;

	public Dictionary<int, SkillsBase> FilteredSkills;

	public SkillsCollection(eList[] ref_Lists, string Game, ref string FileContent)
	{
		this.Game = Game;
		Lists = ref_Lists;
		CommonSkills = new SkillsBase(ref FileContent, (Game == "JD") ? 2180 : 10);
		string text = "_potions.txt";
		string text2 = "\\Database\\";
		string path = string.Concat(string.Concat(Application.StartupPath + text2, Game), text);
		if (File.Exists(path))
		{
			int[] other = global::RSGlobal.RSGlobal.StringArray2IntArray(File.ReadAllLines(path));
			(PotionsSkillsIDs = new HashSet<int>()).UnionWith(other);
		}
		FilteredSkills = new Dictionary<int, SkillsBase>();
	}

	public SkillsBase GetSkills(int l, List<int> FilterIDs)
	{
		SkillsBase skillsBase = null;
		SkillInfo skillInfo = null;
		SkillInfo skillInfo2 = null;
		if (CommonSkills == null)
		{
			return null;
		}
		if (Lists[l] == null)
		{
			return null;
		}
		skillsBase = null;
		if (FilterIDs != null && FilterIDs.Count > 0 && CommonStorage.Params.UseSkillsFilter)
		{
			if (FilteredSkills.TryGetValue(l, out skillsBase))
			{
				GC.KeepAlive(this);
				return skillsBase;
			}
			skillsBase = new SkillsBase();
			eList eList2 = Lists[l];
			string name = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
			skillsBase.Name = name;
			skillsBase.Skills = new Dictionary<int, SkillInfo>(100);
			List<int>.Enumerator enumerator = FilterIDs.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					int current = enumerator.Current;
					skillInfo = null;
					if (CommonSkills.Skills.TryGetValue(current, out skillInfo))
					{
						skillsBase.Skills.Add(current, skillInfo);
					}
				}
				while (enumerator.MoveNext());
			}
			FilterIDs.Clear();
			if (Game == "PW" && Lists[l].uListName == "SKILLMATTER_ESSENCE" && PotionsSkillsIDs != null)
			{
				HashSet<int>.Enumerator enumerator2 = PotionsSkillsIDs.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					do
					{
						int current2 = enumerator2.Current;
						skillInfo2 = null;
						if (!skillsBase.Skills.ContainsKey(current2) && CommonSkills.Skills.TryGetValue(current2, out skillInfo2))
						{
							skillsBase.Skills.Add(current2, skillInfo2);
						}
					}
					while (enumerator2.MoveNext());
				}
			}
			FilteredSkills.Add(l, skillsBase);
		}
		else
		{
			skillsBase = CommonSkills;
		}
		return skillsBase;
	}

	public SkillsBase GetSkills(int l)
	{
		SkillsBase skillsBase = null;
		if (CommonSkills == null)
		{
			return null;
		}
		if (Lists[l] == null)
		{
			return null;
		}
		skillsBase = null;
		if (CommonStorage.Params.UseSkillsFilter)
		{
			FilteredSkills.TryGetValue(l, out skillsBase);
		}
		if (skillsBase == null)
		{
			skillsBase = CommonSkills;
		}
		return skillsBase;
	}

	public string GetSkillName(int id)
	{
		return GetSkillName(id, bNormalText: false);
	}

	public string GetSkillName(int id, [MarshalAs(UnmanagedType.U1)] bool bNormalText)
	{
		if (id <= 0)
		{
			return "...";
		}
		string name = CommonSkills.GetName(id);
		name = global::RSGlobal.RSGlobal.RemoveSpecialTextVars(name);
		if (bNormalText)
		{
			name = global::RSGlobal.RSGlobal.ToNormalText(name, bOneLine: true);
		}
		GC.KeepAlive(this);
		return name;
	}

	public string GetSkillDesc(int id, [MarshalAs(UnmanagedType.U1)] bool bNormalText)
	{
		if (id <= 0)
		{
			return "";
		}
		string text = CommonSkills.GetDescription(id);
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = global::RSGlobal.RSGlobal.RemoveSpecialTextVars(text);
			if (bNormalText)
			{
				text = global::RSGlobal.RSGlobal.ToNormalText(text, bOneLine: true);
			}
		}
		GC.KeepAlive(this);
		return text;
	}

	public string GetSkillNameAndDesc(int id)
	{
		if (id <= 0)
		{
			return "...";
		}
		string text = GetSkillName(id, bNormalText: true);
		string skillDesc = GetSkillDesc(id, bNormalText: true);
		if (!string.IsNullOrWhiteSpace(skillDesc))
		{
			string text2 = ")";
			text = string.Concat(text, string.Concat(" (" + skillDesc, text2));
		}
		GC.KeepAlive(this);
		return text;
	}

	public void Close()
	{
		Lists = null;
		SkillsBase commonSkills = CommonSkills;
		if (commonSkills != null)
		{
			commonSkills.Close();
			CommonSkills = null;
		}
		Dictionary<int, SkillsBase> filteredSkills = FilteredSkills;
		if (filteredSkills != null)
		{
			Dictionary<int, SkillsBase>.ValueCollection.Enumerator enumerator = filteredSkills.Values.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					enumerator.Current.Close();
				}
				while (enumerator.MoveNext());
			}
			FilteredSkills.Clear();
		}
		GC.KeepAlive(this);
	}
}
