using System.Text.RegularExpressions;

namespace RSGlobal;

public class NamesConverter
{
	private static Regex indexReplacer1 = new Regex("([A-z]+)(\\d+)", RegexOptions.Compiled);

	private static Regex indexReplacer2 = new Regex("(\\d+) (\\d+) (\\d+)", RegexOptions.Compiled);

	private static Regex indexReplacer3 = new Regex("(\\d+) (\\d+)", RegexOptions.Compiled);

	public static string RemoveIndices(string field)
	{
		field = Regex.Replace(field, "\\d+", "");
		field = Regex.Replace(field, "(\\[|\\])", "");
		field = field.Replace(" -", " ");
		field = field.Replace("  ", " ");
		return field.Trim();
	}

	public static string GetFieldFriendlyName(string field)
	{
		switch (field)
		{
		case "id_sub_type":
			return "Subtype";
		case "file_icon":
			return "Icon";
		case "defence_low":
			return "Defence (min)";
		case "defence_hight":
			return "Defence (max)";
		case "enhance_low":
			return "Enhance (min)";
		case "enhance_hight":
			return "Enhance (max)";
		case "dp":
			return "DP";
		case "mp":
			return "MP";
		case "hp":
			return "HP";
		case "sp":
			return "SP";
		case "vp":
			return "VP";
		default:
			field = field.Replace("_", " ");
			field = field.Replace("gfx", "GFX");
			field = field.Replace("sfx", "SFX");
			field = field.Replace("itemid", "item id");
			field = field.Replace("iteminfo", "item info");
			field = field.Replace("awardinfo", "award info");
			field = RSGlobal.ToTitleCase(field);
			field = field.Replace("npc", "NPC");
			field = field.Replace("Hp", "HP");
			field = field.Replace("Mp", "MP");
			field = field.Replace("Vp", "VP");
			field = field.Replace("Sp ", "SP ");
			if (field.IndexOf(" ") > -1)
			{
				field = field.Replace(" Hp", " HP");
				field = field.Replace(" Mp", " MP");
				field = field.Replace(" Vp", " VP");
				field = field.Replace("Id ", "ID ");
				if (field.EndsWith(" Id"))
				{
					field = field.Replace(" Id", " ID");
				}
				if (field.EndsWith(" Min"))
				{
					field = field.Replace(" Min", " (min)");
				}
				if (field.EndsWith(" Max"))
				{
					field = field.Replace(" Max", " (max)");
				}
				field = field.Replace(" Ai", " AI");
				int num = 0;
				if (0 < field.Length)
				{
					do
					{
						char c = field[num];
						if ((uint)c > 57u || (uint)c < 48u)
						{
							num++;
							continue;
						}
						field = indexReplacer1.Replace(field, "$1 $2");
						field = indexReplacer2.Replace(field, "$1-$2-$3");
						field = indexReplacer3.Replace(field, "$1-$2");
						break;
					}
					while (num < field.Length);
				}
			}
			return field;
		case "id_major_type":
		case "id_type":
			return "Type";
		}
	}
}
