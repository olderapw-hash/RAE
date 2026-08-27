using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

internal static class CustomData
{
	private static Dictionary<string, Dictionary<int, string>> Skills = new Dictionary<string, Dictionary<int, string>>();

	private static Dictionary<int, string> Mobs = new Dictionary<int, string>();

	private static Dictionary<int, string> Npcs = new Dictionary<int, string>();

	private static Dictionary<int, string> Mines = new Dictionary<int, string>();

	private static Dictionary<int, List<string>> Ai = new Dictionary<int, List<string>>();

	public static void Init()
	{
		Skills.Clear();
		string directory = Application.StartupPath + "\\Skills";
		if (!Directory.Exists(directory)) return;
		string[] files = Directory.GetFiles(directory, "*.lang");
		string[] array = files;
		foreach (string path in array)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			using (StreamReader streamReader = new StreamReader(path))
			{
				while (!streamReader.EndOfStream)
				{
					string[] array2 = streamReader.ReadLine().Split(new[] { ';' }, 2);
					if (array2.Length > 1 && int.TryParse(array2[0], out int id)) dictionary[id] = array2[1];
				}
			}
			Skills[Path.GetFileNameWithoutExtension(path)] = dictionary;
		}
	}

	public static string GetMob(int id)
	{
		return Mobs.ContainsKey(id) ? Mobs[id] : "";
	}

	public static string GetNpc(int id)
	{
		return Npcs.ContainsKey(id) ? Npcs[id] : "";
	}

	public static string GetMine(int id)
	{
		return Mines.ContainsKey(id) ? Mines[id] : "";
	}

	public static List<string> GetAi(int id)
	{
		return Ai.ContainsKey(id) ? Ai[id] : new List<string>();
	}
}
