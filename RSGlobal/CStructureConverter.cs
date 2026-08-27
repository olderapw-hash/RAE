#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NCalc;
using RAE;

namespace RSGlobal;

public class CStructureConverter
{
	public CSC_ACTION action;

	public string currentListName;

	public HashSet<string> EnumsAndMasks;

	public GAMES Game;

	private static HashSet<string> knownTypes = new HashSet<string>(new string[11]
	{
		"int", "uint", "int16", "uint16", "int64", "uint64", "float", "double", "byte:1", "string",
		"wstring"
	});

	private Dictionary<string, List<string>> EnumsCollection = new Dictionary<string, List<string>>();

	public CStructureConverter(CSC_ACTION action, string src_fn, string dest_fn, GAMES Game, int default_offset)
	{
		this.action = action;
		this.Game = Game;
		ParseStructs(src_fn, dest_fn, default_offset);
	}

	public CStructureConverter()
	{
	}

	public static void ParseOrderAndConvertStructToNormal(GAMES Game, string sCStructPath, string sListOrderPath, short version)
	{
		string text = "\\";
		string text2 = string.Concat(Path.GetDirectoryName(sCStructPath) + text, Path.GetFileNameWithoutExtension(sCStructPath));
		string text3 = text2 + "_orig.cfg";
		int default_offset = ((Game != GAMES.SW && Game != GAMES.ROG && Game != GAMES.TOS) ? 4 : 0);
		new CStructureConverter(CSC_ACTION.UNKNOWN, sCStructPath, text3, Game, default_offset);
		if (File.Exists(sListOrderPath))
		{
			RAE.RSGlobal.OrderConfig(text3, text3, sListOrderPath, Game, version);
		}
		RAE.RSGlobal.ConvertStructureToNormalEnglish(text3, text2 + ".cfg", Game, bPreserveUniversalFields: false);
	}

	public void ParseStructs(string structs_fn, string dest_fn, int default_offset)
	{
		string text = null;
		string text2 = "\\enums_list.txt";
		string path = Path.GetDirectoryName(structs_fn) + text2;
		if (File.Exists(path))
		{
			EnumsAndMasks = new HashSet<string>(File.ReadAllLines(path));
		}
		string input = File.ReadAllText(structs_fn);
		input = RSCommon.RemoveComments(input);
		input = input.Replace("\r\n", "\n");
		input = input.Replace("\t", " ");
		if (input.Contains("  "))
		{
			do
			{
				input = input.Replace("  ", " ");
			}
			while (input.Contains("  "));
		}
		input = input.Replace("; ", ";");
		input = input.Replace("\n ", "\n");
		if (input.Contains("\n\n"))
		{
			do
			{
				input = input.Replace("\n\n", "\n");
			}
			while (input.Contains("\n\n"));
		}
		input = input.Replace("type = struct", "struct");
		input = input.Replace(" struct ", "struct ");
		int num = input.LastIndexOf("---\n") - 1;
		string text3 = "";
		if (num > 1)
		{
			text3 = input.Substring(num + 5);
			input = input.Substring(0, num);
		}
		input = "\n\n" + input;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(300);
		int num2 = input.IndexOf("\nstruct ", 0);
		if (num2 > 0)
		{
			do
			{
				int start_index = input.IndexOf("{", num2) + 1;
				int num3 = RSGlobal.FindCloseSymbolIndex(input, "{", "}", start_index);
				string text4 = input.Substring(num2 + 1, num3 - num2).Trim();
				if (!text4.Contains("ElementDataExportInfo"))
				{
					string value = Regex.Match(text4, "struct\\s*(\\S+)\\s*[{:]", RegexOptions.Multiline).Groups[1].Value;
					value = value.Trim();
					Match match = Regex.Match(text4, "struct\\s*[\\S]+\\s*:\\s*public\\s*(\\S+)");
					int num4 = text4.IndexOf("{") + 1;
					int num5 = text4.LastIndexOf("}") - 1;
					text4 = text4.Substring(num4, num5 - num4).Trim();
					if (match.Success)
					{
						if (Game == GAMES.FW)
						{
							Debug.WriteLine("Missing sheet: " + value);
							goto IL_02dd;
						}
						string value2 = match.Groups[1].Value;
						text = null;
						if (!dictionary.TryGetValue(value2, out text))
						{
							throw new Exception("Base structure not found: " + value2);
						}
						text4 = string.Concat(text + "\n", text4);
					}
					dictionary.Add(value, text4.Trim());
				}
				goto IL_02dd;
				IL_02dd:
				num2 = input.IndexOf("\nstruct ", num3);
			}
			while (num2 > 0);
		}
		string[] array = new string[dictionary.Count];
		int num6 = 0;
		Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				currentListName = ((KeyValuePair<string, string>)(object)valueType).Key;
				string text5 = ((KeyValuePair<string, string>)(object)valueType).Value;
				array[num6] = currentListName;
				string text6 = string.Concat(array[num6], "\r\n" + default_offset);
				array[num6] = text6;
				if (!(currentListName != "talk_proc"))
				{
					array[num6] += "\r\nROW\r\nAUTO";
				}
				else
				{
					if (text3 != null)
					{
						text5 = ReplaceExtraTypes(text5, text3);
					}
					string text7 = "\r\n";
					string text8 = string.Concat(array[num6], text7 + ParseCStructure(text5));
					array[num6] = text8;
				}
				num6++;
			}
			while (enumerator.MoveNext());
		}
		switch (action)
		{
		case CSC_ACTION.ENUM_AND_MASKS:
		{
			HashSet<string> enumsAndMasks = EnumsAndMasks;
			string separator = "\r\n";
			File.WriteAllText(dest_fn, string.Join(separator, enumsAndMasks), Encoding.UTF8);
			break;
		}
		case CSC_ACTION.UNKNOWN:
		{
			string arg = string.Join("\r\n\r\n", array);
			string contents = $"{array.Length}\r\n{999}\r\n\r\n{arg}";
			File.WriteAllText(dest_fn, contents, Encoding.UTF8);
			break;
		}
		}
		if (EnumsCollection.Count > 0)
		{
			string text9 = "\\enums_gen.csv";
			string text10 = Path.GetDirectoryName(structs_fn) + text9;
			RSGlobal.DeleteIfExists(text10);
			StreamWriter streamWriter = new StreamWriter(File.OpenWrite(text10));
			Dictionary<string, List<string>>.Enumerator enumerator2 = EnumsCollection.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				do
				{
					ValueType valueType2 = enumerator2.Current;
					string key = ((KeyValuePair<string, List<string>>)(object)valueType2).Key;
					List<string> value3 = ((KeyValuePair<string, List<string>>)(object)valueType2).Value;
					streamWriter.WriteLine("#" + key);
					List<string>.Enumerator enumerator3 = value3.GetEnumerator();
					if (enumerator3.MoveNext())
					{
						do
						{
							string current = enumerator3.Current;
							streamWriter.WriteLine(current);
						}
						while (enumerator3.MoveNext());
					}
					streamWriter.WriteLine("");
				}
				while (enumerator2.MoveNext());
			}
			streamWriter.Close();
		}
		GC.KeepAlive(this);
	}

	private static int ParseCount(string text)
	{
		if (!text.Contains("*") && !text.Contains("+"))
		{
			return Convert.ToInt32(text);
		}
		return (int)new Expression(text).Evaluate();
	}

	private void AddEnumType(string fieldName, string enumName)
	{
		List<string> value = null;
		bool flag;
		if (!(flag = EnumsCollection.TryGetValue(currentListName, out value)))
		{
			value = new List<string>();
		}
		value.Add(string.Concat(fieldName + ";@", enumName));
		if (!flag)
		{
			EnumsCollection.Add(currentListName, value);
		}
		GC.KeepAlive(this);
	}

	private unsafe void AddField(string name, string type, string[]* names, string[]* types, string enumName)
	{
		Array.Resize(ref *names, (int)((nint)names->LongLength + 1));
		Array.Resize(ref *types, (int)((nint)types->LongLength + 1));
		string[] array = *names;
		array[(nint)array.LongLength - 1] = name;
		string[] array2 = *types;
		array2[(nint)array2.LongLength - 1] = type;
		if (enumName != null)
		{
			AddEnumType(name, enumName);
		}
	}

	private string GetExtraTypeStruct(string struct_name, string structs)
	{
		int num = structs.IndexOf("struct " + struct_name);
		if (num == -1)
		{
			GC.KeepAlive(this);
			return null;
		}
		int num2 = structs.IndexOf("{", num) + 1;
		int num3 = RSGlobal.FindCloseSymbolIndex(structs, "{", "}", num2);
		string text = structs.Substring(num2, num3 - num2).Trim();
		string text2 = "\n}";
		string result = string.Concat("struct {\n" + text, text2);
		GC.KeepAlive(this);
		return result;
	}

	private unsafe string ParseCStructure(string _struct)
	{
		string[] value = null;
		string[] value2 = null;
		if (_struct.Contains("struct {...}"))
		{
			throw new Exception("An undisassembled substructure was found: " + _struct);
		}
		string[] array = new string[0];
		value = new string[0];
		value2 = new string[0];
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				string text = array[num];
				int num2 = text.LastIndexOf(" ") + 1;
				string text2 = text.Substring(0, num2 - 1);
				string input = text.Substring(num2);
				int num3 = 0;
				int num4 = 1;
				if (text.EndsWith("]"))
				{
					int num5 = text.IndexOf("[");
					int num6 = text.IndexOf("]", num5);
					num3 = ParseCount(text.Substring(num5 + 1, num6 - num5 - 1));
					int num7 = text.IndexOf("[", num6);
					if (num7 > 0)
					{
						int num8 = text.IndexOf("]", num7);
						num4 = ParseCount(text.Substring(num7 + 1, num8 - num7 - 1));
					}
				}
				input = Regex.Replace(input, "\\[\\d+\\]", "");
				if (input == "id")
				{
					input = "ID";
					text2 = "int";
				}
				if (input == "name")
				{
					input = "Name";
				}
				if (input == "id_type" || input == "id_major_type")
				{
					text2 = "int";
				}
				if (input == "id_sub_type")
				{
					text2 = "int";
				}
				if (text2.Contains("__attribute__"))
				{
					int num9 = text2.LastIndexOf(")");
					text2 = text2.Substring(num9 + 2, text2.Length + (-2 - num9));
				}
				if (text2 == "bool")
				{
					GAMES game = Game;
					string text3 = ((game == GAMES.SW || game == GAMES.ROG || game == GAMES.TOS) ? "int" : "byte:1");
					text2 = text3;
				}
				if (text2 == "__int8")
				{
					text2 = "byte:1";
				}
				if (text2 == "namechar")
				{
					text2 = "wstring";
				}
				if (text2 == "unsigned __int16")
				{
					text2 = "wstring";
				}
				if (text2 == "char")
				{
					text2 = "string";
				}
				if (text2 == "unsigned")
				{
					text2 = "uint";
				}
				if (text2 == "__int64")
				{
					text2 = "int64";
				}
				text2 = text2.Replace("unsigned ", "u");
				if (text2 == "ulong")
				{
					text2 = "uint";
				}
				if (text2 == "u__int64")
				{
					text2 = "uint64";
				}
				if (text2 == "INT64")
				{
					text2 = "int64";
				}
				if (text2 == "UINT64")
				{
					text2 = "uint64";
				}
				if (text2 == "u64")
				{
					text2 = "uint64";
				}
				text2 = text2.Replace("long long", "int64");
				text2 = text2.Replace("int64_t", "int64");
				text2 = text2.Replace("uint64_ed", "uint64");
				text2 = text2.Replace("int64_ed", "int64");
				HashSet<string> enumsAndMasks = EnumsAndMasks;
				int num10 = ((enumsAndMasks != null && enumsAndMasks.Contains(text2)) ? 1 : 0);
				bool flag = (byte)num10 != 0;
				string enumName = null;
				if (flag)
				{
					if (action == CSC_ACTION.ENUM_AND_MASKS)
					{
						EnumsAndMasks.Add(text2);
					}
					enumName = text2;
					text2 = "int";
				}
				else if (text2.Substring(0, 1) != text2.Substring(0, 1).ToLower())
				{
					RSGlobal.msgbox("Possibly unrecognized enum: " + text2);
				}
				if (knownTypes.Contains(text2))
				{
					if (num3 == 0)
					{
						AddField(input, text2, &value, &value2, enumName);
					}
					else if (!(text2 == "string") && !(text2 == "wstring"))
					{
						int num11 = 1;
						if (1 <= num3)
						{
							do
							{
								int num12 = 1;
								if (1 <= num4)
								{
									do
									{
										string text4 = string.Concat(input + "_", num11);
										if (num4 > 1)
										{
											text4 = string.Concat(text4, "_" + num12);
										}
										AddField(text4, text2, &value, &value2, enumName);
										num12++;
									}
									while (num12 <= num4);
								}
								num11++;
							}
							while (num11 <= num3);
						}
					}
					else if (num4 == 1)
					{
						if (text2 == "wstring")
						{
							num3 <<= 1;
						}
						text2 = string.Concat(text2, ":" + num3);
						AddField(input, text2, &value, &value2, enumName);
					}
					else
					{
						if (text2 == "wstring")
						{
							num4 <<= 1;
						}
						text2 = string.Concat(text2, ":" + num4);
						int num13 = 1;
						if (1 <= num3)
						{
							do
							{
								string name = string.Concat(input + "_", num13);
								AddField(name, text2, &value, &value2, enumName);
								num13++;
							}
							while (num13 <= num3);
						}
					}
					num++;
					continue;
				}
				throw new Exception("Неизвестный тип: " + text2);
			}
			while (num < (nint)array.LongLength);
		}
		string separator = ";";
		string text5 = "\r\n";
		string result = string.Concat(string.Join(";", value) + text5, string.Join(separator, value2));
		GC.KeepAlive(this);
		return result;
	}

	private string ReplaceExtraTypes(string sStruct, string structs)
	{
		int num = sStruct.IndexOf("::");
		if (num != 0)
		{
			while (num >= 1)
			{
				int num2 = 0;
				int num3 = 0;
				int num4 = num;
				if (num > 0)
				{
					while (true)
					{
						string text = " ";
						if (!(sStruct.Substring(num4, 1) == text))
						{
							string text2 = "\t";
							if (!(sStruct.Substring(num4, 1) == text2))
							{
								string text3 = "\n";
								if (!(sStruct.Substring(num4, 1) == text3))
								{
									num4--;
									if (num4 <= 0)
									{
										break;
									}
									continue;
								}
							}
						}
						num2 = num4 + 1;
						break;
					}
				}
				int num5 = num;
				if (num < sStruct.Length)
				{
					while (true)
					{
						string text4 = " ";
						if (!(sStruct.Substring(num5, 1) == text4))
						{
							string text5 = "\t";
							if (!(sStruct.Substring(num5, 1) == text5))
							{
								num5++;
								if (num5 >= sStruct.Length)
								{
									break;
								}
								continue;
							}
						}
						num3 = num5;
						break;
					}
				}
				int num6 = sStruct.IndexOf(";", num3);
				string text6 = "];";
				if (sStruct.Substring(num6 - 1, 2) != text6)
				{
					sStruct = sStruct.Insert(num6, "[1]");
				}
				string text7 = sStruct.Substring(num2, num3 - num2);
				string extraTypeStruct = GetExtraTypeStruct(text7, structs);
				if (!string.IsNullOrEmpty(extraTypeStruct))
				{
					sStruct = string.Concat(sStruct.Substring(0, num2) + extraTypeStruct, sStruct.Substring(num3));
					num = sStruct.IndexOf("::");
					if (num == 0)
					{
						break;
					}
					continue;
				}
				throw new Exception("Structure type not found: " + text7);
			}
		}
		int num7 = sStruct.IndexOf("ITEM_COMMON_PROP");
		if (num7 > -1)
		{
			string text8 = "ITEM_COMMON_PROP";
			int num8 = text8.Length + num7;
			if (num8 < sStruct.Length)
			{
				do
				{
					string text9 = " ";
					if (sStruct.Substring(num8, 1) == text9)
					{
						break;
					}
					string text10 = "\t";
					if (sStruct.Substring(num8, 1) == text10)
					{
						break;
					}
					num8++;
				}
				while (num8 < sStruct.Length);
			}
			string extraTypeStruct2 = GetExtraTypeStruct(text8, structs);
			if (string.IsNullOrEmpty(extraTypeStruct2))
			{
				throw new Exception("Structure type not found: " + text8);
			}
			int startIndex = sStruct.IndexOf(";", num7) + 1;
			int num9 = extraTypeStruct2.IndexOf("{");
			int num10 = extraTypeStruct2.LastIndexOf("}");
			extraTypeStruct2 = extraTypeStruct2.Substring(num9 + 1, num10 - num9 - 1);
			sStruct = string.Concat(sStruct.Substring(0, num7) + extraTypeStruct2, sStruct.Substring(startIndex));
		}
		GC.KeepAlive(this);
		return sStruct;
	}

	private string ReplaceInheritedStructs(string source)
	{
		if (!source.Contains(" : public "))
		{
			GC.KeepAlive(this);
			return source;
		}
		return source;
	}
}
