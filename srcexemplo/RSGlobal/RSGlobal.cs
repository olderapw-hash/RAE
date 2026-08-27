using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using tasks;
using WinApi;

namespace RSGlobal;

public class RSGlobal
{
	public static bool SHOW_UNIVERSAL_NAMES;

	public static int WM_UDE_UNDO_SUBACTION = 50109;

	public static int WM_SELECT_ITEM_BY_ID = 50090;

	public static int WM_UDE_EXPORT_TO_TABLE = 50111;

	public static int WM_UDE_SHOW_NPCGEN = 50114;

	public static bool UpdateEditText;

	public static int WM_UDE_SID_SHOW_BYID = 50086;

	public static int WM_UDE_SHOW_AI = 50116;

	public static int WM_RAE_OPEN_FILE = 50133;

	public static int WM_SELECT_ITEMS_SET_LIST = 50092;

	public static int WM_UDE_COPYOCTET_TOCLIPBOARD = 50125;

	public static int WM_GENERATE_OCTETS = 50102;

	public static int WM_RAE_SHOWMODEL = 50143;

	public static int WM_UDE_SHOW_WINDOW = 50112;

	public static int WM_TOOLTIP_HIDE = 50101;

	public static int WM_TOOLTIP_SHOW = 50098;

	public static int WM_REFRESH_CURRENT_ITEM = 50105;

	public static int WM_RAE_UPDATE_REFERENCES = 50127;

	public static int WM_RAE_SHOWBACKGROUNDMESSAGE = 50134;

	public static int WM_PQE_SELECTTASK = 50140;

	public static int WM_RAE_HINTS_DISABLED = 50132;

	public static int WM_UDE_REDO_ACTION = 50108;

	public static uint BenchMarkCounter;

	public static int WM_UDE_TASKS_TOOLTIP_SHOW = 50126;

	public static int WM_RAE_GETITEMNAME_BYID_MULTI = 50123;

	public static int WM_SELECT_FIELD_SET_ITEM = 50094;

	public static int WM_REFRESH_UNDO_REDO = 50106;

	public static int WM_UDE_SET_SETTING = 50118;

	public static int WM_SELECT_FIELD_SET_FIELD = 50095;

	public static int WM_RAE_GETITEMNAME_BYID = 50119;

	public static int WM_RAE_UPDATE_ELEMENTS_REFERENCES = 50128;

	public static int WM_UDE_SID_SHOW_BYLIST = 50088;

	public static int WM_REFRESH_FIELD = 50104;

	public static int WM_UDE_UNDO_ACTION = 50107;

	public static bool ShowTaskToolTip;

	public static int WM_UDE_ELEMENTS_LOADING_COMPLETE = 50137;

	public static int WM_UDE_SHOW_GSHOP = 50113;

	public static int WM_SELECT_ITEMS_SET_ITEMS = 50093;

	public static int WM_UDE_SHOW_PCK_PROTECTOR = 50117;

	public static int WM_UDE_SID_ITEMSELECTED = 50141;

	public static int WM_RAE_WINDOW_SHOWED = 50139;

	public static int WM_RAE_UPDATE_GSHOP_REFERENCES = 50129;

	public static int WM_UDE_SID_CREATE = 50084;

	public static int WM_TOOLTIP_SHOW_BY_ID = 50099;

	public static int WM_UDE_REDO_SUBACTION = 50110;

	public static int WM_UDE_SID_DESTROY = 50089;

	public static int WM_TOOLTIP_SHOW_BY_LIST = 50100;

	public static int WM_SELECT_TAB = 50103;

	public static int WM_UDE_SELECTTASK = 50142;

	public static int WM_TOOLTIP_SET_OWNER = 50097;

	public static int WM_UDE_NOT_REGISTERED = 50135;

	public static int WM_RAE_SAVESETTINGS = 50131;

	public static int WM_SELECT_ITEM = 50091;

	public static int WM_RAE_GETITEM_BYID = 50120;

	public static int WM_RAE_GETITEM_BYID_NATIVE = 50121;

	public static int WM_RAE_GETITEM_BYID_SET_SIZE = 50122;

	public static int WM_UDE_SELECT_ITEM_BY_ID = 50096;

	public unsafe static sbyte* alpha;

	public static int ElementskillVAShift;

	public static IntPtr notificationHandle;

	public static int WM_UDE_LOADING_COMPLETE = 50136;

	public static int WM_UDE_SHOW_TASKS = 50115;

	public static int WM_UDE_SID_SET_CALLBACK = 50085;

	public static int WM_UDE_ELEMENTS_NOT_LOADED = 50138;

	public static int WM_UDE_SID_SHOW_BYID_MULTI = 50087;

	public static bool locker_GetElementsWindowHandleSafe;

	public static int WM_RAE_RESTART = 50130;

	public static int WM_RAE_GETCLASSNAME = 50124;

	public static bool SELECT_DISK;

	public unsafe static void InitVariables()
	{
		alpha = (sbyte*)597;
		WM_UDE_SID_CREATE_INITIALIZER();
		WM_UDE_SID_SET_CALLBACK_INITIALIZER();
		UDE_SID_SHOW_BYID_INITIALIZER();
		UDE_SID_SHOW_BYID_MULTI_INITIALIZER();
		UDE_SID_SHOW_BYLIST_INITIALIZER();
		UDE_SID_DESTROY_INITIALIZER();
		SELECT_ITEM_BY_ID_INITIALIZER();
		SELECT_ITEM_INITIALIZER();
		SELECT_ITEMS_SET_LIST_INITIALIZER();
		SELECT_ITEMS_SET_ITEMS_INITIALIZER();
		SELECT_FIELD_SET_ITEM_INITIALIZER();
		SELECT_FIELD_SET_FIELD_INITIALIZER();
		UDE_SELECT_ITEM_BY_ID_INITIALIZER();
		TOOLTIP_SET_OWNER_INITIALIZER();
		TOOLTIP_SHOW_INITIALIZER();
		TOOLTIP_SHOW_BY_ID_INITIALIZER();
		TOOLTIP_SHOW_BY_LIST_INITIALIZER();
		TOOLTIP_HIDE_INITIALIZER();
		GENERATE_OCTETS_INITIALIZER();
		SELECT_TAB_INITIALIZER();
		REFRESH_FIELD_INITIALIZER();
		REFRESH_CURRENT_ITEM_INITIALIZER();
		REFRESH_UNDO_REDO_INITIALIZER();
		UDE_UNDO_ACTION_INITIALIZER();
		UDE_REDO_ACTION_INITIALIZER();
		UDE_UNDO_SUBACTION_INITIALIZER();
		UDE_REDO_SUBACTION_INITIALIZER();
		UDE_EXPORT_TO_TABLE_INITIALIZER();
		UDE_SHOW_WINDOW_INITIALIZER();
		UDE_SHOW_GSHOP_INITIALIZER();
		UDE_SHOW_NPCGEN_INITIALIZER();
		UDE_SHOW_TASKS_INITIALIZER();
		UDE_SHOW_AI_INITIALIZER();
		UDE_SHOW_PCK_PROTECTOR_INITIALIZER();
		UDE_SET_SETTING_INITIALIZER();
		RAE_GETITEMNAME_BYID_INITIALIZER();
		RAE_GETITEM_BYID_INITIALIZER();
		RAE_GETITEM_BYID_NATIVE_INITIALIZER();
		RAE_GETITEM_BYID_SET_SIZE_INITIALIZER();
		RAE_GETITEMNAME_BYID_MULTI_INITIALIZER();
		RAE_GETCLASSNAME_INITIALIZER();
		UDE_COPYOCTET_TOCLIPBOARD_INITIALIZER();
		UDE_TASKS_TOOLTIP_SHOW_INITIALIZER();
		RAE_UPDATE_REFERENCES_INITIALIZER();
		RAE_UPDATE_ELEMENTS_REFERENCES_INITIALIZER();
		RAE_UPDATE_GSHOP_REFERENCES_INITIALIZER();
		RAE_RESTART_INITIALIZER();
		RAE_SAVESETTINGS_INITIALIZER();
		RAE_HINTS_DISABLED_INITIALIZER();
		RAE_OPEN_FILE_INITIALIZER();
		RAE_SHOWBACKGROUNDMESSAGE_INITIALIZER();
		UDE_NOT_REGISTERED_INITIALIZER();
		UDE_LOADING_COMPLETE_INITIALIZER();
		UDE_ELEMENTS_LOADING_COMPLETE_INITIALIZER();
		UDE_ELEMENTS_NOT_LOADED_INITIALIZER();
		RAE_WINDOW_SHOWED_INITIALIZER();
		PQE_SELECTTASK_INITIALIZER();
		UDE_SID_ITEMSELECTED_INITIALIZER();
		UDE_SELECTTASK_INITIALIZER();
		RAE_SHOWMODEL_INITIALIZER();
	}

	public static void ShowWindow(IntPtr hWnd, FormWindowState CurrentState)
	{
		if (CurrentState == FormWindowState.Minimized)
		{
			ShowWindow(hWnd, 9);
		}
		SetWindowPos(hWnd, (IntPtr)(-1), 0, 0, 0, 0, 67u);
		SetWindowPos(hWnd, (IntPtr)(-2), 0, 0, 0, 0, 67u);
		SetForegroundWindow(hWnd);
		SetActiveWindow(hWnd);
		SetFocus(hWnd);
	}

	public unsafe static IntPtr CreateMap(string MapName, int MapSize, IntPtr* hFile)
	{
		IntPtr hFile2 = new IntPtr(-1);
		IntPtr lpAttributes = new IntPtr(0);
		IntPtr intPtr = CreateFileMapping(hFile2, lpAttributes, 4, 0, MapSize, MapName);
		*hFile = intPtr;
		IntPtr result = IntPtr.Zero;
		if (*hFile != IntPtr.Zero)
		{
			result = MapViewOfFile(*hFile, 983071, 0, 0, MapSize);
		}
		return result;
	}

	public static void CtrlC(object text)
	{
		Clipboard.SetDataObject(new DataObject(DataFormats.UnicodeText, text), copy: false, 100, 100);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsValidArray(Array arr)
	{
		int num = ((arr != null && arr.Length != 0) ? 1 : 0);
		return (byte)num != 0;
	}

	public static void OpenFileLocation(string fn)
	{
		string arguments = "/select, " + fn;
		ShellP("explorer.exe", arguments, waitForExit: false);
	}

	public static int[] IntArray(int startval, int endval, int step)
	{
		int num = (endval - startval) / step;
		int[] array = new int[num + 1];
		int num2 = 0;
		if (0 <= num)
		{
			int num3 = startval;
			do
			{
				array[num2] = num3;
				num2++;
				num3 = step + num3;
			}
			while (num2 <= num);
		}
		return array;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsUIntFast(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		int length = input.Length;
		int num = 0;
		if (0 < length)
		{
			do
			{
				char c = input[num];
				if ((uint)(ushort)(c + 65488) <= 9u)
				{
					num++;
					continue;
				}
				return false;
			}
			while (num < length);
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsNumber(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return false;
		}
		if (input == "0")
		{
			return true;
		}
		double result;
		return double.TryParse(input, out result);
	}

	public unsafe static Hashtable loadRules(string file, Hashtable* rules, [MarshalAs(UnmanagedType.U1)] bool isinclude)
	{
		StreamReader streamReader = new StreamReader(file);
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				Application.DoEvents();
				if (text.StartsWith("#include"))
				{
					string text2 = text.Split('|')[1];
					loadRules(string.Concat(Application.StartupPath + "\\", text2), rules, isinclude: true);
				}
				else if (text != "" && !text.StartsWith("#"))
				{
					string text3;
					string value;
					if (text.Contains("|"))
					{
						string[] array = text.Split('|');
						text3 = array[0];
						value = array[1];
						if (isinclude)
						{
							if (text3 == "REMOVELISTSCOUNT")
							{
								int num = Convert.ToInt32((string)(*rules)["REMOVELISTSCOUNT"]) + Convert.ToInt32(value);
								(*rules)["REMOVELISTSCOUNT"] = num.ToString();
							}
							goto IL_0134;
						}
					}
					else
					{
						text3 = text;
						value = "";
					}
					rules->Add(text3, value);
				}
				goto IL_0134;
				IL_0134:
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		streamReader.Close();
		return *rules;
	}

	public static bool IsPointOnPlane(int x1, int x2, int y1, int y2, int x, int y)
	{
		int num = ((x - x1 > -20 && x2 - x > -20) ? 1 : 0);
		bool flag = (byte)num != 0;
		int num2 = ((y - y1 > -20 && y2 - y > -20) ? 1 : 0);
		int num3 = ((flag && (byte)num2 != 0) ? 1 : 0);
		return (byte)num3 != 0;
	}

	public unsafe static Hashtable loadRules(string file, Hashtable* rules)
	{
		return loadRules(file, rules, isinclude: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool ConvertItem(int l, object[]* item, short input_version, short dest_version)
	{
		Hashtable hashtable = null;
		if (input_version == dest_version)
		{
			return true;
		}
		object[] array = new object[0];
		string text = Application.StartupPath + "\\Rules";
		string[] files = Directory.GetFiles(text, string.Concat("PW_v" + input_version, " = PW_v*.rules"));
		if (files != null && files.Length != 0)
		{
			string text2 = string.Concat(string.Concat(string.Concat(string.Concat(text + "\\PW_v", input_version), " = PW_v"), dest_version), ".rules");
			if (files.Length != 0 && Array.IndexOf(files, text2) > -1)
			{
				hashtable = new Hashtable();
				loadRules(text2, &hashtable, isinclude: false);
				int num = 0;
				if (0 < (nint)item->LongLength)
				{
					do
					{
						Application.DoEvents();
						if (hashtable.ContainsKey(string.Concat(string.Concat("ADDVALUE:" + l, ":"), num)))
						{
							Array.Resize(ref array, (int)((nint)array.LongLength + 1));
							object[] array2 = array;
							array2[(nint)array2.LongLength - 1] = 0;
						}
						if (!hashtable.ContainsKey(string.Concat(string.Concat("REMOVEVALUE:" + l, ":"), num)))
						{
							Array.Resize(ref array, (int)((nint)array.LongLength + 1));
							object[] array3 = array;
							array3[(nint)array3.LongLength - 1] = (*item)[num];
						}
						num++;
					}
					while (num < (nint)item->LongLength);
				}
				Unsafe.Write(item, array);
				return true;
			}
			int num2 = dest_version;
			while (true)
			{
				text2 = string.Concat(string.Concat(string.Concat(string.Concat(text + "\\PW_v", input_version), " = PW_v"), num2), ".rules");
				if (files != null && files.Length != 0 && Array.IndexOf(files, text2) > -1)
				{
					short num3 = (short)num2;
					ConvertItem(l, item, input_version, num3);
					input_version = num3;
					if (input_version == dest_version)
					{
						return true;
					}
					num2 = dest_version;
					files = Directory.GetFiles(text, string.Concat("PW_v" + input_version, " = PW_v*.rules"));
				}
				else if (dest_version > input_version)
				{
					num2--;
					if (num2 < input_version)
					{
						return false;
					}
				}
				else
				{
					num2++;
					if (num2 > input_version)
					{
						break;
					}
				}
			}
			return false;
		}
		return false;
	}

	public static Color Bgab2Argb(byte[] byteColor)
	{
		Color result = Color.FromArgb(255, byteColor[2], byteColor[1], byteColor[0]);
		if ((uint)byteColor[3] < 85u)
		{
			return Color.Black;
		}
		return result;
	}

	public static byte[] Rgb2Bgab(Color c)
	{
		byte b = byte.MaxValue;
		if (c.B == 0 && c.G == 0)
		{
			b = (byte)((c.R != 0) ? b : 0);
		}
		return new byte[4] { c.B, c.G, c.R, b };
	}

	public static byte[] Int2Bytes(int value)
	{
		return BitConverter.GetBytes(value);
	}

	public static int String2Int_ext(string str)
	{
		return str switch
		{
			"32" => 32, 
			"64" => 64, 
			"16" => 16, 
			"128" => 128, 
			"256" => 256, 
			"512" => 512, 
			_ => UIntParseFast(str), 
		};
	}

	public static int Bytes2Int(byte[] value)
	{
		return BitConverter.ToInt32(value, 0);
	}

	public static int CountWords(string text, string search)
	{
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(search))
		{
			return (text.Length - text.Replace(search, "").Length) / search.Length;
		}
		return 0;
	}

	public static string CutLines(string text)
	{
		if (!string.IsNullOrWhiteSpace(text) && text.Length >= 100)
		{
			string[] array = text.Split('\n');
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					ref string reference = ref array[num];
					if (reference.Length > 100)
					{
						if (CountWords(reference, ". ") > 1)
						{
							reference = CutLines(reference = reference.Replace(". ", ".<space/>\n"));
						}
						else
						{
							int num2 = 80;
							if (80 < reference.Length)
							{
								string text2;
								do
								{
									if (num2 < reference.Length)
									{
										while (reference[num2 - 1] != ' ')
										{
											num2++;
											if (num2 >= reference.Length)
											{
												break;
											}
										}
									}
									if (num2 >= reference.Length)
									{
										break;
									}
									text2 = (reference = reference.Insert(num2, "<space/>\n"));
									num2 += 80;
								}
								while (num2 < text2.Length);
							}
						}
					}
					num++;
				}
				while (num < (nint)array.LongLength);
			}
			return string.Join("\n", array);
		}
		return text;
	}

	public static string RemoveTags(string s)
	{
		return Regex.Replace(s, "\\^([A-Fa-f0-9]{6})", "");
	}

	public static string RemoveSpecialTextVars(string text)
	{
		text = text.Replace("%%", "%");
		text = text.Replace("%d", "X");
		text = text.Replace("%s", "S");
		text = text.Replace("%.1f", "X");
		text = text.Replace("\v", " ");
		return text.Replace("\t", " ");
	}

	public static string ToNormalText(string text, [MarshalAs(UnmanagedType.U1)] bool bOneLine)
	{
		if (bOneLine)
		{
			text = text.Replace("\r\n", " ");
			text = text.Replace("\r", " ");
			text = text.Replace("\n", " ");
			text = text.Replace("\u3000", " ");
			if (text.Contains("  "))
			{
				do
				{
					text = text.Replace("  ", " ");
				}
				while (text.Contains("  "));
			}
			text = text.Replace("， ", "，");
		}
		if (text.Contains("^"))
		{
			text = Regex.Replace(text, "\\^([A-Fa-f0-9]{6})", "");
		}
		return text;
	}

	public static string GenerateString(string s, int count)
	{
		string text = "";
		if (0 < count)
		{
			int num = count;
			do
			{
				text += s;
				num--;
			}
			while (num != 0);
		}
		return text;
	}

	public static string ToHTML(string text, [MarshalAs(UnmanagedType.U1)] bool bCutLine)
	{
		if (text != null && text.Length >= 5)
		{
			string text2 = RemoveSpecialTextVars(text);
			text = text.Trim();
			text2 = text2.Replace("\r\n", "\n");
			text2 = text2.Replace("\r", "\n");
			if (bCutLine)
			{
				text2 = CutLines(text2);
			}
			text2 = text2.Replace(" ", "&nbsp;");
			int count = Regex.Matches(text2, "\\^([A-Fa-f0-9]{6})").Count;
			text2 = Regex.Replace(text2, "\\^([A-Fa-f0-9]{6})", "<span style='color: #$1'>");
			string text3 = "</span>";
			string text4 = "";
			if (0 < count)
			{
				int num = count;
				do
				{
					text4 += text3;
					num--;
				}
				while (num != 0);
			}
			text2 += text4;
			if (text.Contains("^O"))
			{
				bool flag = false;
				int num2 = 0;
				if (0 < text2.Length)
				{
					do
					{
						if (text2.Length - num2 > 5 && text2.Substring(num2, 1) == "^" && Regex.IsMatch(text2.Substring(num2, 5), "\\^O\\d{3}"))
						{
							if (flag)
							{
								text2 = text2.Insert(num2, "</span>");
								num2 += 7;
							}
							text2 = text2.Insert(num2, string.Concat("<span style='font-size: " + (Convert.ToInt32(text2.Substring(num2 + 2, 3)) / 2 + 100), "%'>"));
							num2 += 30;
							text2 = text2.Substring(0, num2) + text2.Substring(num2 + 5);
							flag = true;
						}
						num2++;
					}
					while (num2 < text2.Length);
					if (flag)
					{
						text2 += "</span>";
					}
				}
			}
			text2 = text2.Replace("\n", "\n<br/>");
			text2 = text2.Replace("\\r", "\n<br/>");
			return text2.Replace("\\n", "\n<br/>");
		}
		return text;
	}

	public static int UIntParseFast(string value)
	{
		if (value == null)
		{
			return 0;
		}
		int num = 0;
		int length = value.Length;
		int num2 = 0;
		if (0 < length)
		{
			do
			{
				num = num * 10 + value[num2] - 48;
				num2++;
			}
			while (num2 < length);
		}
		return num;
	}

	public static void AddToArray(int[] arr, int value, int index)
	{
		if (arr == null || arr.Length == 0 || Array.IndexOf(arr, value) <= -1)
		{
			arr[index] = value;
		}
		else
		{
			arr[index] = -1;
		}
	}

	public static string ToPercent(double value, int NumAfterDecimal)
	{
		double num = Math.Round(value * 100.0, NumAfterDecimal);
		string text = "%";
		return num.ToString("G29") + text;
	}

	public static string ToPercent(decimal value, int NumAfterDecimal)
	{
		decimal num = 999999m;
		if (value > num)
		{
			return "999999%";
		}
		decimal num2 = -999999m;
		if (value < num2)
		{
			return "-999999%";
		}
		decimal d = 100m;
		decimal d2 = decimal.Multiply(value, d);
		d2 = Math.Round(d2, NumAfterDecimal);
		string text = "%";
		return d2.ToString("G29") + text;
	}

	public static string ToPercent(float value, int NumAfterDecimal)
	{
		double num = (double)value * 100.0;
		double num2 = num;
		double num3 = num2 - (double)(int)num2;
		if ((double)value > 0.0001 && (num3 < 0.0001 || 1.0 - num3 < 0.0001))
		{
			double num4 = num;
			string text = "%";
			return num4.ToString("F0") + text;
		}
		double num5 = Math.Round(num, NumAfterDecimal);
		string text2 = "%";
		return num5 + text2;
	}

	public static string ToPercentSmart(decimal value)
	{
		int num = 2;
		decimal num2 = 0.0001m;
		num = ((value < num2) ? 4 : num);
		return ToPercent(value, num);
	}

	public static DialogResult msgbox(object message)
	{
		return MessageBox.Show(message.ToString(), "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	public static DialogResult msgbox_err(string message, string title)
	{
		return MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	public static DialogResult msgbox_err(string message)
	{
		string caption = "Error";
		return MessageBox.Show(message, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	public static DialogResult msgbox_err(Form owner, string message)
	{
		return MessageBox.Show(owner, message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
	}

	public static byte[] ToBytesGBK(string s)
	{
		return Encoding.GetEncoding("GBK").GetBytes(s);
	}

	public static byte[] ToBytesGBK(string s, int length)
	{
		byte[] array = new byte[length];
		byte[] bytes = Encoding.GetEncoding("GBK").GetBytes(s);
		int num = bytes.Length;
		length = ((num < length) ? num : length);
		Array.Copy(bytes, array, length);
		return array;
	}

	public static byte ToByte(string s)
	{
		return ToBytesGBK(s)[0];
	}

	public static string DeleteStartSpacesAndTabs(string text)
	{
		int num = 0;
		if (0 < text.Length)
		{
			while (!(text.Substring(num, 1) != " ") || !(text.Substring(num, 1) != "\t"))
			{
				num++;
				if (num >= text.Length)
				{
					break;
				}
			}
		}
		return text.Substring(num);
	}

	public static int GetMaxValueKeyInDict(IDictionary<int, int> dict)
	{
		int num = 0;
		int result = 0;
		foreach (KeyValuePair<int, int> item in dict)
		{
			ValueType valueType = item;
			int value = ((KeyValuePair<int, int>)(object)valueType).Value;
			if (value > num)
			{
				result = ((KeyValuePair<int, int>)(object)valueType).Key;
				num = value;
			}
		}
		return result;
	}

	public static int GetMaxFrequentValue(List<int> values)
	{
		if (values != null && values.Count >= 1)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num = 0;
			if (0 < values.Count)
			{
				do
				{
					int key = values[num];
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, 0);
					}
					int value = dictionary[key] + 1;
					dictionary[key] = value;
					num++;
				}
				while (num < values.Count);
			}
			return GetMaxValueKeyInDict(dictionary);
		}
		return 0;
	}

	public static FIELDTYPE_MANAGED GetMaxFrequentValue(List<FIELDTYPE_MANAGED> values)
	{
		if (values != null && values.Count != 0)
		{
			Dictionary<FIELDTYPE_MANAGED, int> dictionary = new Dictionary<FIELDTYPE_MANAGED, int>();
			int num = 0;
			if (0 < values.Count)
			{
				do
				{
					FIELDTYPE_MANAGED key = values[num];
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, 0);
					}
					int value = dictionary[key] + 1;
					dictionary[key] = value;
					num++;
				}
				while (num < values.Count);
			}
			return GetMaxValueKeyInDict(dictionary);
		}
		throw new Exception("values cannot be null or empty!");
	}

	public static FIELDTYPE_MANAGED GetMaxValueKeyInDict(Dictionary<FIELDTYPE_MANAGED, int> dict)
	{
		int num = 0;
		FIELDTYPE_MANAGED result = FIELDTYPE_MANAGED.not_set;
		Dictionary<FIELDTYPE_MANAGED, int>.Enumerator enumerator = dict.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				ValueType valueType = enumerator.Current;
				int value = ((KeyValuePair<FIELDTYPE_MANAGED, int>)(object)valueType).Value;
				if (value > num)
				{
					result = ((KeyValuePair<FIELDTYPE_MANAGED, int>)(object)valueType).Key;
					num = value;
				}
			}
			while (enumerator.MoveNext());
		}
		return result;
	}

	public static int GetMaxFrequentValue(int[] values)
	{
		if (values != null && (nint)values.LongLength >= 1)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			int num = 0;
			if (0 < (nint)values.LongLength)
			{
				do
				{
					int key = values[num];
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, 0);
					}
					int value = dictionary[key] + 1;
					dictionary[key] = value;
					num++;
				}
				while (num < (nint)values.LongLength);
			}
			return GetMaxValueKeyInDict(dictionary);
		}
		return 0;
	}

	public static float GetMaxFrequentValue(float[] values)
	{
		IDictionary<float, int> dictionary = new Dictionary<float, int>();
		int num = 0;
		if (0 < (nint)values.LongLength)
		{
			do
			{
				float key = values[num];
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, 0);
				}
				int value = dictionary[key] + 1;
				dictionary[key] = value;
				num++;
			}
			while (num < (nint)values.LongLength);
		}
		float[] array = new float[dictionary.Count];
		int[] array2 = new int[dictionary.Count];
		dictionary.Keys.CopyTo(array, 0);
		dictionary.Values.CopyTo(array2, 0);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = array2.Length;
		if (0 < num5)
		{
			do
			{
				int num6 = array2[num4];
				if (num6 > num2)
				{
					num3 = num4;
					num2 = num6;
				}
				num4++;
			}
			while (num4 < num5);
		}
		return array[num3];
	}

	public static void ClearArray(Array vArray)
	{
		if (vArray != null)
		{
			Array.Clear(vArray, 0, vArray.Length);
		}
	}

	public static int[] CloneArray(int[] iArray)
	{
		int[] array = new int[(nint)iArray.LongLength];
		iArray.CopyTo(array, 0);
		return array;
	}

	public static float[] CloneArray(float[] fArray)
	{
		float[] array = new float[(nint)fArray.LongLength];
		fArray.CopyTo(array, 0);
		return array;
	}

	public static object[] CloneArray(object[] oArray)
	{
		object[] array = new object[(nint)oArray.LongLength];
		oArray.CopyTo(array, 0);
		return array;
	}

	public static string[] CloneArray(string[] sArray)
	{
		string[] array = new string[(nint)sArray.LongLength];
		sArray.CopyTo(array, 0);
		return array;
	}

	public static byte[] CloneArray(byte[] oArray)
	{
		byte[] array = new byte[(nint)oArray.LongLength];
		oArray.CopyTo(array, 0);
		return array;
	}

	public unsafe static void AppendStringValue(string* dest, string value)
	{
		string text = *dest;
		if (text != null && text != "")
		{
			string text2 = *dest;
			Unsafe.Write(dest, text2 + ", " + value);
		}
		else
		{
			Unsafe.Write(dest, value);
		}
	}

	public static int[] RemoveArrayElement(int[] Arr, int Index)
	{
		int[] array = new int[(nint)Arr.LongLength - 1];
		Array.Copy(Arr, 0, array, 0, Index);
		Array.Copy(Arr, Index + 1, array, Index, (int)((nint)Arr.LongLength - Index - 1));
		return array;
	}

	public static string[] RemoveArrayElement(string[] Arr, int Index)
	{
		string[] array = new string[(nint)Arr.LongLength - 1];
		Array.Copy(Arr, 0, array, 0, Index);
		Array.Copy(Arr, Index + 1, array, Index, (int)((nint)Arr.LongLength - Index - 1));
		return array;
	}

	public static float[] StringArray2FloatArray(string[] source)
	{
		int num = source.Length;
		float[] array = new float[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				array[num2] = Convert.ToSingle(source[num2]);
				num2++;
			}
			while (num2 < (nint)source.LongLength);
		}
		return array;
	}

	public static int CountInList(List<int> list, int value)
	{
		int num = 0;
		int num2 = 0;
		if (0 < list.Count)
		{
			do
			{
				if (list[num2] == value)
				{
					num++;
				}
				num2++;
			}
			while (num2 < list.Count);
		}
		return num;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsSpecialLongChar(string c)
	{
		int num = 14;
		if (14 < (nint)CHARS.SpecialChars.LongLength)
		{
			do
			{
				if (!(CHARS.SpecialChars[num] == c))
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < (nint)CHARS.SpecialChars.LongLength);
		}
		return false;
	}

	public static string GetPrefix(ref string text, [MarshalAs(UnmanagedType.U1)] bool bCut)
	{
		if (text.Length < 2)
		{
			return "";
		}
		int num = 0;
		string value = text.Substring(0, 1);
		while (true)
		{
			string[] specialChars = CHARS.SpecialChars;
			if (specialChars == null || specialChars.Length == 0 || Array.IndexOf(specialChars, value) <= -1)
			{
				break;
			}
			num++;
			if (num == text.Length)
			{
				break;
			}
			value = text.Substring(num, 1);
		}
		string result = text.Substring(0, num);
		if (bCut)
		{
			text = text.Substring(num);
		}
		return result;
	}

	public static string GetPostfix(ref string text, [MarshalAs(UnmanagedType.U1)] bool bCut)
	{
		if (text.Length < 2)
		{
			return "";
		}
		int num = text.Length - 1;
		string value = text.Substring(num, 1);
		while (true)
		{
			string[] specialChars = CHARS.SpecialChars;
			if (specialChars == null || specialChars.Length == 0 || Array.IndexOf(specialChars, value) <= -1)
			{
				break;
			}
			num--;
			if (num == 0)
			{
				break;
			}
			value = text.Substring(num, 1);
		}
		num++;
		string result = text.Substring(num, text.Length - num);
		if (bCut)
		{
			text = text.Substring(0, num);
		}
		return result;
	}

	public static string ReplaceSpecialChars(string text)
	{
		if (text.Length < 2)
		{
			return text;
		}
		int num = 14;
		string[] specialChars = CHARS.SpecialChars;
		if (14 < (nint)specialChars.LongLength)
		{
			do
			{
				string text2 = specialChars[num];
				text = text.Replace(CHARS.SpecialChars[num], text2 + text2);
				num++;
				specialChars = CHARS.SpecialChars;
			}
			while (num < (nint)specialChars.LongLength);
		}
		return text;
	}

	public static string ReplaceChineseLongChars(string text)
	{
		if (text.Length < 2)
		{
			return text;
		}
		int num = 0;
		string[] chineseLongChars = CHARS.ChineseLongChars;
		if (0 < (nint)chineseLongChars.LongLength)
		{
			do
			{
				text = text.Replace(chineseLongChars[num], "00");
				num++;
				chineseLongChars = CHARS.ChineseLongChars;
			}
			while (num < (nint)chineseLongChars.LongLength);
		}
		return text;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsTallCharsExist(string text)
	{
		string[] tallChars = CHARS.TallChars;
		int num = 0;
		if (0 < (nint)tallChars.LongLength)
		{
			do
			{
				if (!text.Contains(tallChars[num]))
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < (nint)tallChars.LongLength);
		}
		return false;
	}

	public static Color GetDynamicColorGreen(float value)
	{
		if (value > 1f)
		{
			return Color.Red;
		}
		if (value < 0f)
		{
			return Color.Black;
		}
		if (value < 0.5f)
		{
			float num = (float)(1.0 - (double)value * 2.0);
			int num2 = (int)((double)num * 255.0);
			return Color.FromArgb(num2, 255, num2);
		}
		return Color.FromArgb(0, 255 - (int)((double)(float)(((double)value - 0.5) * 2.0) * 127.0), 0);
	}

	public static Image SafeCloneImage(Image image)
	{
		MemoryStream stream = new MemoryStream();
		image.Save(stream, ImageFormat.Bmp);
		return Image.FromStream(stream);
	}

	public static Image BlurImage(Image image)
	{
		Image image2 = new Bitmap(image);
		Graphics graphics = Graphics.FromImage(image2);
		SolidBrush solidBrush = new SolidBrush(Color.FromArgb(150, 200, 0, 0));
		graphics.FillRectangle(solidBrush, 0, 0, image2.Width, image2.Height);
		((IDisposable)graphics)?.Dispose();
		((IDisposable)solidBrush)?.Dispose();
		return image2;
	}

	public static Image DrawProgress(float value, int width, int height)
	{
		height -= 2;
		Image image = new Bitmap(width, height);
		Graphics graphics = Graphics.FromImage(image);
		float num = 0f;
		if (value < 0f)
		{
			value = 0f;
			num = -1f;
			goto IL_0074;
		}
		if (value > 1f)
		{
			value = 1f;
			num = 1f;
		}
		else if (!(value > 1E-06f))
		{
			goto IL_0074;
		}
		Color color = Color.LightGray;
		goto IL_007d;
		IL_0074:
		color = Color.White;
		goto IL_007d;
		IL_007d:
		Color color2 = color;
		if (num == -1f)
		{
			color2 = Color.Black;
		}
		SolidBrush solidBrush = new SolidBrush(color2);
		graphics.FillRectangle(solidBrush, 0, 0, width, height);
		Pen pen = new Pen(Color.Gray, 2f);
		graphics.DrawRectangle(pen, 0, 0, width, height);
		if (value > 1E-06f)
		{
			int num2 = (int)((double)(float)width * (double)value - 2.0);
			num2 = ((num2 < 1) ? 1 : num2);
			SolidBrush solidBrush2 = new SolidBrush(GetDynamicColorGreen((float)((double)num + (double)value)));
			graphics.FillRectangle(solidBrush2, 1, 1, num2, height - 2);
			if (value < 1f && value >= 0.01f)
			{
				Pen pen2 = new Pen(Color.Gray, 0.5f);
				graphics.DrawRectangle(pen2, num2, 0, 1, height);
				((IDisposable)pen2)?.Dispose();
			}
			((IDisposable)solidBrush2)?.Dispose();
		}
		((IDisposable)pen)?.Dispose();
		((IDisposable)solidBrush)?.Dispose();
		((IDisposable)graphics)?.Dispose();
		return image;
	}

	public static int DrawProgress_GetProgressWidth(float value, int width)
	{
		int result = 0;
		if (value > 1E-06f)
		{
			result = (int)((double)(float)width * (double)value - 2.0);
			result = ((result < 1) ? 1 : result);
		}
		return result;
	}

	public static int CountInArray(float[] arr, float value)
	{
		int num = 0;
		int num2 = 0;
		if (0 < (nint)arr.LongLength)
		{
			do
			{
				float num3 = arr[num2];
				if (Math.Abs((float)((double)num3 - (double)value)) < 1E-06f)
				{
					num++;
				}
				num2++;
			}
			while (num2 < (nint)arr.LongLength);
		}
		return num;
	}

	public static void RunAsAdmin(string aFileName, string anArguments)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo();
		processStartInfo.FileName = aFileName;
		processStartInfo.Arguments = anArguments;
		processStartInfo.UseShellExecute = true;
		processStartInfo.Verb = "runas";
		Process.Start(processStartInfo);
	}

	public static Process Cmd(string CmdLine)
	{
		Process process = new Process();
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			processStartInfo.FileName = "cmd.exe";
			processStartInfo.Arguments = "/c " + CmdLine;
			process.StartInfo = processStartInfo;
			process.Start();
		}
		catch (Exception)
		{
		}
		return process;
	}

	public static Process ShellHidden(string FileName, string Arguments)
	{
		Process process = new Process();
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			processStartInfo.FileName = FileName;
			processStartInfo.Arguments = Arguments;
			process.StartInfo = processStartInfo;
			process.Start();
		}
		catch (Exception)
		{
		}
		return process;
	}

	public static Process ShellHidden(string FileName)
	{
		return ShellHidden(FileName, "");
	}

	public static Process ShellP(string FileName)
	{
		Process result = new Process();
		try
		{
			Process.Start(FileName, "");
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static Process ShellP(string FileName, string Arguments, [MarshalAs(UnmanagedType.U1)] bool waitForExit)
	{
		Process process = null;
		try
		{
			process = Process.Start(FileName, Arguments);
			if (waitForExit && !process.HasExited)
			{
				process.WaitForExit(60000);
			}
		}
		catch (Exception)
		{
		}
		return process;
	}

	public static Process ShellP(string FileName, string Arguments)
	{
		return ShellP(FileName, Arguments, waitForExit: false);
	}

	public static void OpenWith(string ProgramPath, string FilePath, string ExtraParams)
	{
		new Process();
		if (!File.Exists(ProgramPath))
		{
			return;
		}
		try
		{
			Process.Start(ProgramPath, string.Concat(string.Concat("\"" + FilePath, "\" "), ExtraParams));
		}
		catch (Exception)
		{
		}
	}

	public static void OpenWith(string ProgramPath, string FilePath)
	{
		OpenWith(ProgramPath, FilePath, null);
	}

	public static uint StringToTimestamp(string date)
	{
		DateTime dateTime = DateTime.Parse(date);
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0, 0);
		return Convert.ToUInt32(dateTime.Subtract(value).TotalSeconds);
	}

	public static uint DateTime2Timestamp(DateTime date)
	{
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0, 0);
		return Convert.ToUInt32(date.Subtract(value).TotalSeconds);
	}

	public static DateTime Timestamp2DateTime(uint timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(timestamp);
	}

	public static string Period2String(uint time, int Type)
	{
		if (Type == 1 && time > 2147483648u)
		{
			return new DateTime((int)(((time >> 24) & 0x7F) + 2000), (int)((time >> 16) & 0xFF), (int)((time >> 8) & 0xFF), (ushort)time, 0, 0, 0).ToString("yyyy-MM-dd HH:mm:ss");
		}
		return "";
	}

	public static int DateTime2Period(DateTime dt)
	{
		int num = dt.Year - 1900;
		int num2 = dt.Month - 1;
		int day = dt.Day;
		return dt.Hour + ((num2 + num * 256 + 7169) * 256 + day) * 256;
	}

	public static int FindCloseSymbolIndex(string source, string open_symbol, string close_symbol, int start_index)
	{
		int num = 0;
		int num2 = start_index;
		if (start_index < source.Length)
		{
			do
			{
				if (source.Substring(num2, open_symbol.Length) == open_symbol)
				{
					num++;
				}
				else if (source.Substring(num2, close_symbol.Length) == close_symbol)
				{
					if (num == 0)
					{
						return num2;
					}
					num--;
				}
				num2++;
			}
			while (num2 < source.Length);
		}
		return source.Length;
	}

	public unsafe static void ExchangeValues(int* v1, int* v2)
	{
		int num = *v1;
		*v1 = *v2;
		*v2 = num;
	}

	public static void ExchangeValues(string v1, string v2)
	{
	}

	public static string ColorToString(Color c)
	{
		byte b = c.B;
		byte g = c.G;
		return string.Concat(c.R.ToString("X2") + g.ToString("X2"), b.ToString("X2"));
	}

	public static HSV Color2HSV(Color color)
	{
		HSV result = default(HSV);
		int num = Math.Max(color.R, Math.Max(color.G, color.B));
		int num2 = Math.Min(color.R, Math.Min(color.G, color.B));
		result.Hue = color.GetHue() / 360f;
		float saturation = ((num != 0) ? ((float)(1.0 - (double)(float)num2 / (double)(float)num)) : 0f);
		result.Saturation = saturation;
		result.Brightness = (float)((double)(float)num / 255.0);
		return result;
	}

	public static Color ColorFromHSV(HSV hsv)
	{
		int num = Convert.ToInt32(Math.Floor((double)(hsv.Hue *= 360f) / 60.0)) % 6;
		double num2 = (double)hsv.Hue / 60.0;
		double num3 = num2 - Math.Floor(num2);
		int num4 = Convert.ToInt32(hsv.Brightness = (float)((double)hsv.Brightness * 255.0));
		int num5 = Convert.ToInt32((float)((1.0 - (double)hsv.Saturation) * (double)hsv.Brightness));
		int num6 = Convert.ToInt32((1.0 - (double)hsv.Saturation * num3) * (double)hsv.Brightness);
		int num7 = Convert.ToInt32((1.0 - (double)hsv.Saturation * (1.0 - num3)) * (double)hsv.Brightness);
		return num switch
		{
			0 => Color.FromArgb(255, num4, num7, num5), 
			1 => Color.FromArgb(255, num6, num4, num5), 
			2 => Color.FromArgb(255, num5, num4, num7), 
			3 => Color.FromArgb(255, num5, num6, num4), 
			4 => Color.FromArgb(255, num7, num5, num4), 
			_ => Color.FromArgb(255, num4, num5, num6), 
		};
	}

	public static string GetFileDir(string FileName)
	{
		if (string.IsNullOrWhiteSpace(FileName))
		{
			return null;
		}
		int num = FileName.LastIndexOf("\\");
		return FileName.Substring(0, num + 1);
	}

	public static string GetFileBaseName(string FileName)
	{
		if (string.IsNullOrWhiteSpace(FileName))
		{
			return null;
		}
		int num = FileName.LastIndexOf("\\");
		int num2 = FileName.LastIndexOf(".");
		if (num2 < 1 || num2 < num)
		{
			num2 = FileName.Length;
		}
		if (num > 0)
		{
			return FileName.Substring(num + 1, num2 - num - 1);
		}
		return FileName.Substring(0, num2);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsEmailRegex(string email)
	{
		if (!string.IsNullOrWhiteSpace(email) && email.Length >= 5 && email.Contains("@"))
		{
			string pattern = "^(?(\")(\".+?(?<!\\\\)\\\"@)|(([0-9a-z]((\\.(?!\\.))|[-!#\\$%&'\\*\\+/=\\?\\^`\\{\\}\\|~\\w])*)(?<=[0-9a-z])@))(?(\\[)(\\[(\\d{1,3}\\.){3}\\d{1,3}\\])|(([0-9a-z][-\\w]*[0-9a-z]*\\.)+[a-z0-9][\\-a-z0-9]{0,22}[a-z0-9]))$";
			return Regex.IsMatch(email, pattern);
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsStringContainsAnyStringInArray(string str, string[] SearchedStrings)
	{
		if (str != null && !string.IsNullOrEmpty(str))
		{
			int num = 0;
			if (0 < (nint)SearchedStrings.LongLength)
			{
				do
				{
					string value = SearchedStrings[num];
					if (!str.Contains(value))
					{
						num++;
						continue;
					}
					return true;
				}
				while (num < (nint)SearchedStrings.LongLength);
			}
			return false;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsStringEqualWithRegexList(string str, string[] SearchedStrings, ref string res_regex)
	{
		if (str != null && !string.IsNullOrEmpty(str))
		{
			int num = 0;
			if (0 < (nint)SearchedStrings.LongLength)
			{
				do
				{
					string text = SearchedStrings[num];
					if (!Regex.IsMatch(str, text))
					{
						num++;
						continue;
					}
					res_regex = text;
					return true;
				}
				while (num < (nint)SearchedStrings.LongLength);
			}
			return false;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsArrayContainsAnyValuesInArray(int[] SourceArray, int[] SearhedValues)
	{
		int num = 0;
		if (0 < (nint)SearhedValues.LongLength)
		{
			do
			{
				int value = SearhedValues[num];
				if (Array.IndexOf(SourceArray, value) <= 0)
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < (nint)SearhedValues.LongLength);
		}
		return false;
	}

	public static void WriteStruct(BinaryWriter bw, object Struct)
	{
		byte[] array = new byte[Marshal.SizeOf(Struct)];
		ValueType valueType = GCHandle.Alloc(array, GCHandleType.Pinned);
		IntPtr ptr = ((GCHandle)(object)valueType).AddrOfPinnedObject();
		Marshal.StructureToPtr(Struct, ptr, fDeleteOld: false);
		bw.Write(array);
		((GCHandle)(object)valueType).Free();
	}

	public static byte[] GetStructBytes(object Struct)
	{
		byte[] array = new byte[Marshal.SizeOf(Struct)];
		ValueType valueType = GCHandle.Alloc(array, GCHandleType.Pinned);
		IntPtr ptr = ((GCHandle)(object)valueType).AddrOfPinnedObject();
		Marshal.StructureToPtr(Struct, ptr, fDeleteOld: false);
		((GCHandle)(object)valueType).Free();
		return array;
	}

	public static string SplitTextWithLines(string text, int OneLineCharsCount)
	{
		int num = 0;
		int num2 = 0;
		if (0 < text.Length - 2)
		{
			do
			{
				num = ((text.Substring(num2, 1) != "\n" && text.Substring(num2, 1) != "\r" && text.Substring(num2, 2) != "\\n" && text.Substring(num2, 2) != "\\r") ? (num + 1) : 0);
				if (num >= OneLineCharsCount && text.Substring(num2 + 1, 1) == " ")
				{
					num2++;
					text = text.Insert(num2, "\r\n");
					num = 0;
					num2 += 2;
				}
				num2++;
			}
			while (num2 < text.Length - 2);
		}
		return text;
	}

	public static string RegEx_FilterValue(string input, string pattern)
	{
		Match match = Regex.Match(input, pattern);
		if (match.Success)
		{
			if (match.Groups.Count > 1)
			{
				return match.Groups[1].Value;
			}
			return "1";
		}
		return "";
	}

	public static string rn2CrLF(string text)
	{
		if (text != null)
		{
			text = text.Replace("\\r\\n", "\r\n");
			text = text.Replace("\\r", "\r\n");
			text = text.Replace("\\n", "\r\n");
		}
		return text;
	}

	public static string CrLF2rn(string text)
	{
		if (text != null)
		{
			text = text.Replace("\r\n", "\\r");
			text = text.Replace("\\ ", "/ ");
			text = text.Replace("\"", "'");
		}
		return text;
	}

	public static int AddElementToArray(ref string[] Arr, string Value)
	{
		Array.Resize(ref Arr, (int)((nint)Arr.LongLength + 1));
		string[] array = Arr;
		array[(nint)array.LongLength - 1] = Value;
		return (int)((nint)Arr.LongLength - 1);
	}

	public static void AddElementToArray(ref int[] Arr, int Value)
	{
		int[] array = Arr;
		if (array != null)
		{
			Array.Resize(ref Arr, (int)((nint)array.LongLength + 1));
		}
		else
		{
			Arr = new int[1];
		}
		int[] array2 = Arr;
		array2[(nint)array2.LongLength - 1] = Value;
	}

	public static void AddElementToArray(ref float[] Arr, float Value)
	{
		Array.Resize(ref Arr, (int)((nint)Arr.LongLength + 1));
		float[] array = Arr;
		array[(nint)array.LongLength - 1] = Value;
	}

	public static void AddElementToArray(ref ATaskTempl[] Arr, ATaskTempl Value, [MarshalAs(UnmanagedType.U1)] bool bToBegin)
	{
		if (bToBegin)
		{
			ATaskTempl[] array = new ATaskTempl[Arr.Length + 1];
			array[0] = Value;
			ATaskTempl[] array2 = Arr;
			Array.Copy(array2, 0, array, 1, array2.Length);
			Arr = array;
		}
		else
		{
			Array.Resize(ref Arr, Arr.Length + 1);
			ATaskTempl[] array3 = Arr;
			array3[array3.Length - 1] = Value;
		}
	}

	public static void ShowWindow(Form window)
	{
		IntPtr handle = window.Handle;
		window.Show();
		window.Activate();
		ShowWindow(handle, window.WindowState);
		window.Focus();
	}

	public static string DoubleToString(double num)
	{
		if (Math.Abs(num - Math.Floor(num)) < 1E-05)
		{
			double num2 = num;
			return num2.ToString("N0");
		}
		double num3 = num;
		return num3.ToString();
	}

	public static string ImageToBase64(Image image)
	{
		MemoryStream memoryStream = new MemoryStream();
		image.Save(memoryStream, ImageFormat.Png);
		byte[] inArray = memoryStream.ToArray();
		memoryStream.Close();
		return Convert.ToBase64String(inArray);
	}

	public static int CreateProgress(int num, int length)
	{
		if (num <= 0)
		{
			return 0;
		}
		if (length <= 0)
		{
			return 100;
		}
		int num2 = 1 - (int)((double)num / (double)length * -99.0);
		return (num2 > 100) ? 100 : num2;
	}

	public static int CreateProgress(long num, long length)
	{
		if (num <= 0)
		{
			return 0;
		}
		if (length <= 0)
		{
			return 100;
		}
		int num2 = 1 - (int)((double)num / (double)length * -99.0);
		return (num2 > 100) ? 100 : num2;
	}

	public static IntPtr GetObjectPointer(object obj)
	{
		ValueType valueType = GCHandle.Alloc(obj, GCHandleType.Pinned);
		IntPtr result = ((GCHandle)(object)valueType).AddrOfPinnedObject();
		if (((GCHandle)(object)valueType).IsAllocated)
		{
			((GCHandle)(object)valueType).Free();
		}
		return result;
	}

	public static void SetDoubleBuffered(Control c, [MarshalAs(UnmanagedType.U1)] bool value)
	{
		PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty);
		if (property != null)
		{
			property.SetValue(c, value, null);
		}
	}

	public static int GetMaxValueIndex(float[] Arr)
	{
		float num = 0f;
		int result = 0;
		int num2 = Arr.Length;
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				float num4 = Arr[num3];
				if ((double)num4 > (double)num)
				{
					num = num4;
					result = num3;
				}
				num3++;
			}
			while (num3 < num2);
		}
		return result;
	}

	public static int GetMaxValueIndex(List<float> Arr)
	{
		float num = 0f;
		int result = 0;
		int count = Arr.Count;
		int num2 = 0;
		if (0 < count)
		{
			do
			{
				if ((double)Arr[num2] > (double)num)
				{
					num = Arr[num2];
					result = num2;
				}
				num2++;
			}
			while (num2 < count);
		}
		return result;
	}

	public static int GetArrayMaxValue(int[] Arr)
	{
		return Arr[GetMaxValueIndex(Arr)];
	}

	public static int GetArrayMinValue(int[] Arr)
	{
		return Arr[GetMinValueIndex(Arr)];
	}

	public static string ToBase64W(string input)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
	}

	public static string ToBase64(string input)
	{
		return Convert.ToBase64String(Encoding.UTF8.GetBytes(input));
	}

	public static string ToBase64A(string input)
	{
		return Convert.ToBase64String(Encoding.ASCII.GetBytes(input));
	}

	public static string ToBase64(byte[] input)
	{
		return Convert.ToBase64String(input);
	}

	public static string sVERSION()
	{
		string text = fVERSION().ToString(CultureInfo.InvariantCulture);
		if (text.Length == 1)
		{
			text += ".0";
		}
		if (text.Length > 6)
		{
			text = text.Insert(6, ".");
		}
		return text;
	}

	public static string sVERSION_c()
	{
		return fVERSION().ToString(CultureInfo.InvariantCulture);
	}

	public unsafe static sbyte GenerateRndChar()
	{
		int num = RND.GenerateRnd(0, 255);
		return (alpha - num / 62 * 62)[num];
	}

	public static string Size2Text(ulong size)
	{
		ulong num = size / 1000000000;
		if (num >= 1000)
		{
			return Math.Round((double)num / 1000.0, 1) + " TiB";
		}
		ulong num2 = num;
		return num2 + " GiB";
	}

	public static string FileSize2Text(ulong size)
	{
		return Math.Round((double)size * 9.313225746154785E-10, 2) + " GiB";
	}

	public static string[] IntArray2StringArray(int[] source)
	{
		int num = source.Length;
		string[] array = new string[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				int num3 = source[num2];
				array[num2] = num3.ToString();
				num2++;
			}
			while (num2 < (nint)source.LongLength);
		}
		return array;
	}

	public static int[] StringArray2IntArray(string[] source)
	{
		int num = source.Length;
		int[] array = new int[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				array[num2] = UIntParseFast(source[num2]);
				num2++;
			}
			while (num2 < (nint)source.LongLength);
		}
		return array;
	}

	public static string[] UInt64Array2StringArray(ulong[] source)
	{
		int num = source.Length;
		string[] array = new string[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				ulong num3 = source[num2];
				array[num2] = num3.ToString();
				num2++;
			}
			while (num2 < (nint)source.LongLength);
		}
		return array;
	}

	public static string[] DecimalArray2StringArray(decimal[] source)
	{
		int num = source.Length;
		string[] array = new string[num];
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				array[num2] = source[num2].ToString();
				num2++;
			}
			while (num2 < (nint)source.LongLength);
		}
		return array;
	}

	public static int[] ParseListOfInt(string SeparatedList)
	{
		char[] separator = new char[1] { ',' };
		string[] array = SeparatedList.Replace(";", ",").Split(separator);
		bool flag = true;
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				flag = IsUIntFast(array[num]) && flag;
				num++;
			}
			while (num < (nint)array.LongLength);
			if (!flag)
			{
				return null;
			}
		}
		return StringArray2IntArray(array);
	}

	public static string[] ParseListOfString(string SeparatedList)
	{
		return SeparatedList.Split(';');
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsHexString(string str)
	{
		int num = 0;
		if (0 < str.Length)
		{
			do
			{
				byte character = (byte)str[num];
				if (Uri.IsHexDigit((char)character))
				{
					num++;
					continue;
				}
				return false;
			}
			while (num < str.Length);
		}
		return true;
	}

	public static string GetUniversalSN(string real_sn)
	{
		if (string.IsNullOrWhiteSpace(real_sn))
		{
			return real_sn;
		}
		real_sn = real_sn.Trim();
		string text = real_sn;
		if (real_sn.Contains("2020"))
		{
			text = real_sn.Replace("20", "");
			text = text.ToLowerInvariant();
			if (text.Length % 2 == 0 && IsHexString(text))
			{
				List<byte> list = new List<byte>();
				int num = 0;
				if (0 < text.Length)
				{
					do
					{
						byte item = Convert.ToByte(text.Substring(num, 2), 16);
						if (num + 2 + 1 < text.Length)
						{
							byte item2 = Convert.ToByte(text.Substring(num + 2, 2), 16);
							list.Add(item2);
						}
						list.Add(item);
						num += 4;
					}
					while (num < text.Length);
				}
				text = Encoding.UTF8.GetString(list.ToArray());
			}
			else
			{
				text = real_sn;
			}
		}
		if (text.StartsWith("-"))
		{
			text = text.Substring(1);
		}
		return text.Trim();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool DeleteIfExists(string fn)
	{
		bool result = true;
		try
		{
			if (File.Exists(fn))
			{
				File.Delete(fn);
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static void ThrowExceptionG(string Message)
	{
		throw new ApplicationException(Message);
	}

	public static void ShowOpenFileDialog(ref TextBox dest, string FileTitle, string Filter)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = Filter;
		openFileDialog.FileName = FileTitle;
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			dest.Text = openFileDialog.FileName;
		}
	}

	public static string ShowOpenFileDialog(string FileTitle, string Filter)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = Filter;
		openFileDialog.FileName = FileTitle;
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			return openFileDialog.FileName;
		}
		return null;
	}

	public static byte[] GenerateTrash(int trash_len)
	{
		byte[] array = new byte[trash_len];
		int num = 0;
		if (0 < trash_len)
		{
			do
			{
				byte b = (byte)RND.GenerateRnd(0, 255);
				array[num] = b;
				num++;
			}
			while (num < trash_len);
		}
		return array;
	}

	public static byte[] GenerateTrash(int min_len, int max_len)
	{
		return GenerateTrash(RND.GenerateRnd(min_len, max_len));
	}

	public static string[] GetLines(string text)
	{
		return Regex.Split(text, "\\r\\n|\\n|\\r");
	}

	public static string Decimal2String(decimal d)
	{
		return decimal.Round(d, 7).ToString("G29");
	}

	public static int GetElementsSecretNumber(int first_value, int list_index)
	{
		return Convert.ToInt32(Math.Floor(GetSecretNumber_unmanaged(first_value, list_index)));
	}

	public static int GetTasksSecretNumber(int first_value)
	{
		return Convert.ToInt32(Math.Floor(GetSecretNumber_unmanaged(first_value, 71)));
	}

	public static string GetPathRoot(string FileName)
	{
		int num = FileName.IndexOf("\\");
		return (num <= -1) ? null : FileName.Substring(0, num);
	}

	public static Bitmap MakeGrayscale(Image original)
	{
		Bitmap bitmap = new Bitmap(original.Width, original.Height);
		Graphics graphics = Graphics.FromImage(bitmap);
		float[] array = new float[5] { 0.3f, 0.3f, 0.3f, 0f, 0f };
		float[] array2 = new float[5] { 0.59f, 0.59f, 0.59f, 0f, 0f };
		float[] array3 = new float[5] { 0.11f, 0.11f, 0.11f, 0f, 0f };
		float[] array4 = new float[5] { 0f, 0f, 0f, 1f, 0f };
		float[] array5 = new float[5] { 0f, 0f, 0f, 0f, 1f };
		ColorMatrix colorMatrix = new ColorMatrix(new float[5][] { array, array2, array3, array4, array5 });
		ImageAttributes imageAttributes = new ImageAttributes();
		imageAttributes.SetColorMatrix(colorMatrix);
		Rectangle destRect = new Rectangle(0, 0, original.Width, original.Height);
		graphics.DrawImage(original, destRect, 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, imageAttributes);
		((IDisposable)graphics)?.Dispose();
		return bitmap;
	}

	public static string GetColorName(Color toCheck)
	{
		string result = null;
		foreach (object value in Enum.GetValues(typeof(KnownColor)))
		{
			KnownColor knownColor = (KnownColor)value;
			Color color = Color.FromKnownColor(knownColor);
			if (toCheck.ToArgb() == color.ToArgb())
			{
				result = Enum.GetName(typeof(KnownColor), knownColor);
			}
		}
		return result;
	}

	public static string ToTitleCase(string text)
	{
		return Thread.CurrentThread.CurrentCulture.TextInfo.ToTitleCase(text);
	}

	public static string GetListFriendlyName(string ListName)
	{
		if (ListName == null)
		{
			return null;
		}
		ListName = Regex.Replace(ListName, "\\d+ - ", "");
		if (ListName.Contains(" "))
		{
			return ListName;
		}
		ListName = ListName.Replace("_", " ");
		ListName = ListName.Replace(" ESSENCE", "");
		ListName = ListName.Replace("MAJOR TYPE", "TYPE");
		ListName = ListName.ToLowerInvariant();
		ListName = ListName.Replace("npc", "NPC");
		ListName = ToTitleCase(ListName);
		ListName = ListName.Replace("Ai ", "AI ");
		if (ListName.EndsWith(" config"))
		{
			ListName = ListName.Replace(" config", "");
		}
		if (ListName == "NPC essence")
		{
			ListName = "NPC";
		}
		return ListName;
	}

	public static void InsertToArray(ref string[] arr, int index, string value)
	{
		string[] array = arr;
		int num = array.Length;
		if (index < num)
		{
			string[] array2 = new string[num + 1];
			Array.Copy(array, 0, array2, 0, index);
			array2[index] = value;
			array = arr;
			Array.Copy(array, index, array2, index + 1, (int)((nint)array.LongLength - index));
			arr = array2;
		}
		else
		{
			Array.Resize(ref arr, num + 1);
			arr[index] = value;
		}
	}

	public static List<int> KeepOnlyUniqueValues(List<int> arr)
	{
		if (arr == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		List<int>.Enumerator enumerator = arr.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				int current = enumerator.Current;
				if (!list.Contains(current))
				{
					list.Add(current);
				}
			}
			while (enumerator.MoveNext());
		}
		return list;
	}

	public static void KeepOnlyUniqueValues(ref string[] arr)
	{
		string[] array = arr;
		if (array == null)
		{
			return;
		}
		int num = array.Length;
		if (num == 0)
		{
			return;
		}
		List<string> list = new List<string>(num);
		string[] array2 = arr;
		int num2 = 0;
		if (array2.Length != 0)
		{
			do
			{
				string item = array2[num2];
				if (!list.Contains(item))
				{
					list.Add(item);
				}
				num2++;
			}
			while (num2 < array2.Length);
		}
		arr = list.ToArray();
	}

	public static void RemoveDuplicates(ref int[] arr)
	{
		KeepOnlyUniqueValues(ref arr);
	}

	public static void RemoveOrdDuplicates(ref int[] arr)
	{
		int[] array = arr;
		if (array == null)
		{
			return;
		}
		int num = array.Length;
		if (num == 0)
		{
			return;
		}
		List<int> list = new List<int>(num);
		list.Add(arr[0]);
		int num2 = 0;
		int[] array2 = arr;
		int num3 = 0;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				int num4 = array2[num3];
				if (list[num2] != num4)
				{
					list.Add(num4);
					num2++;
				}
				num3++;
			}
			while (num3 < (nint)array2.LongLength);
		}
		arr = list.ToArray();
	}

	public static Bitmap LoadImageW(string FileName)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(FileName) || !File.Exists(FileName))
			{
				return new Bitmap(1, 1, PixelFormat.Format32bppArgb);
			}
			using MemoryStream stream = new MemoryStream(File.ReadAllBytes(FileName));
			using Bitmap bitmap = new Bitmap(stream);
			return new Bitmap(bitmap);
		}
		catch
		{
			return new Bitmap(1, 1, PixelFormat.Format32bppArgb);
		}
	}

	public static void AddValueToStack(ref int[] arr, int val, int limit)
	{
		if (limit <= 0)
		{
			return;
		}
		int[] array = arr;
		if (array != null)
		{
			int num = array.Length;
			if (num != 0 && limit != 1)
			{
				int num2 = num + 1;
				int num3 = ((num2 < limit) ? num2 : limit);
				int[] array2 = new int[num3];
				array2[0] = val;
				Array.Copy(arr, 0, array2, 1, num3 - 1);
				arr = array2;
				return;
			}
		}
		arr = new int[1] { val };
	}

	public static void AddValueToStack(ref string[] arr, string val, int limit)
	{
		int num = arr.Length + 1;
		int num2 = ((num < limit) ? num : limit);
		string[] array = new string[num2];
		array[0] = val;
		Array.Copy(arr, 0, array, 1, num2 - 1);
		arr = array;
	}

	public static void AddValueToStack(ref string[] arr, string val, int limit, [MarshalAs(UnmanagedType.U1)] bool bReplace)
	{
		if (limit <= 0)
		{
			return;
		}
		string[] array = arr;
		if (array != null && array.Length != 0 && limit != 1)
		{
			int num = Array.IndexOf(array, val);
			if (num != 0)
			{
				if (num > 0 && bReplace)
				{
					RemoveArrayElement(ref arr, num);
				}
				AddValueToStack(ref arr, val, limit);
			}
		}
		else
		{
			arr = new string[1] { val };
		}
	}

	public static void RemoveArrayElement(ref string[] Arr, int Index)
	{
		string[] array = Arr;
		string[] array2 = new string[array.Length - 1];
		Array.Copy(array, 0, array2, 0, Index);
		string[] array3 = Arr;
		Array.Copy(array3, Index + 1, array2, Index, array3.Length - Index - 1);
		Arr = array2;
	}

	public static double CalculatePolygonArea(PointF[] polygon)
	{
		double num = 0.0;
		int num2 = 0;
		int num3 = polygon.Length;
		if (0 < num3)
		{
			do
			{
				int num4 = num2 + 1;
				int num5 = num4 % num3;
				double num6 = polygon[num5].Y;
				num = (double)polygon[num2].X * num6 + num;
				double num7 = polygon[num5].X;
				num -= (double)polygon[num2].Y * num7;
				num2 = num4;
				num3 = polygon.Length;
			}
			while (num2 < num3);
		}
		num *= 0.5;
		if (num < 0.0)
		{
			return 0.0 - num;
		}
		return num;
	}

	public static void SkipLines(StreamReader sr, int count)
	{
		if (0 < count)
		{
			int num = count;
			do
			{
				sr.ReadLine();
				num--;
			}
			while (num != 0);
		}
	}

	public static object GetPropValue(object src, string propName)
	{
		return src.GetType().GetProperty(propName).GetValue(src, null);
	}

	public static int[] TryParseInts(string text)
	{
		int[] result = null;
		if (IsStringContainsAnyStringInArray(text, new string[3] { "-", ",", ";" }))
		{
			text = text.Replace(" ", "");
		}
		if (int.TryParse(text, out var result2))
		{
			result = new int[1] { Convert.ToInt32(text) };
		}
		else if (Regex.IsMatch(text, "\\d+\\-\\d+"))
		{
			string[] array = text.Split('-');
			if (int.TryParse(array[0], out result2) && int.TryParse(array[1], out result2))
			{
				int endval = Convert.ToInt32(array[1]);
				result = IntArray(Convert.ToInt32(array[0]), endval, 1);
			}
		}
		else if (Regex.IsMatch(text, "\\d+(\\,|\\;)\\d+"))
		{
			result = ParseListOfInt(text);
		}
		return result;
	}

	public static string[] TryParseStrings(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		text = text.Trim();
		text = text.Replace(", ", ",");
		if (!IsNumber(text))
		{
			return text.Split(',', ';');
		}
		return null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsChinese(string text)
	{
		int num = 0;
		if (0 < text.Length)
		{
			do
			{
				char c = text[num];
				if (((uint)c < 19968u || (uint)c > 40959u) && (c < 177984 || c > 178207))
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < text.Length);
		}
		return false;
	}

	public static string GetFormatedListIndex(int num)
	{
		int num2 = num;
		return num2.ToString("D3");
	}

	public static string GetNextValue(string[] Arr, int CurrentIndex)
	{
		CurrentIndex++;
		CurrentIndex = ((CurrentIndex < (nint)Arr.LongLength) ? CurrentIndex : 0);
		return Arr[CurrentIndex];
	}

	public static int GetNextValue(int[] Arr, int CurrentIndex)
	{
		CurrentIndex++;
		CurrentIndex = ((CurrentIndex < (nint)Arr.LongLength) ? CurrentIndex : 0);
		return Arr[CurrentIndex];
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ContainsFast(ref string str, [MarshalAs(UnmanagedType.U2)] char value)
	{
		int length = str.Length;
		int num = 0;
		if (0 < length)
		{
			do
			{
				if (str[num] != value)
				{
					num++;
					continue;
				}
				return true;
			}
			while (num < length);
		}
		return false;
	}

	public static int[] DeleteZero(int[] arr)
	{
		List<int> list = new List<int>(arr.Length);
		int num = 0;
		if (0 < (nint)arr.LongLength)
		{
			do
			{
				int num2 = arr[num];
				if (num2 > 0)
				{
					list.Add(num2);
				}
				num++;
			}
			while (num < (nint)arr.LongLength);
		}
		return list.ToArray();
	}

	public static int CompareObjectsValues(object val1, object val2)
	{
		if (val1 == null)
		{
			if (val2 == null)
			{
				return 0;
			}
			return -1;
		}
		if (val2 == null)
		{
			return 1;
		}
		if (val1 == val2)
		{
			return 0;
		}
		Type type = val1.GetType();
		if (type == val2.GetType())
		{
			if (type == typeof(int))
			{
				return ((int)val1).CompareTo((int)val2);
			}
			if (type == typeof(float))
			{
				return ((float)val1).CompareTo((float)val2);
			}
			if (type == typeof(uint))
			{
				return ((uint)val1).CompareTo((uint)val2);
			}
			if (type == typeof(long))
			{
				return ((long)val1).CompareTo((long)val2);
			}
			if (type == typeof(ulong))
			{
				return ((ulong)val1).CompareTo((ulong)val2);
			}
			return StrCmpLogical((string)val1, (string)val2);
		}
		return StrCmpLogical(val1.ToString(), val2.ToString());
	}

	public static int[] GetSelectedRows(DataGridView dgv)
	{
		int[] array = null;
		DataGridViewSelectedRowCollection selectedRows = dgv.SelectedRows;
		if (selectedRows.Count > 0)
		{
			array = new int[selectedRows.Count];
			int num = 0;
			if (0 < selectedRows.Count)
			{
				do
				{
					array[num] = selectedRows[num].Index;
					num++;
				}
				while (num < selectedRows.Count);
			}
			Array.Sort(array);
		}
		return array;
	}

	public static string NumberString(string str, int number)
	{
		if (string.IsNullOrWhiteSpace(str))
		{
			int num = number;
			return num.ToString();
		}
		char[] trimChars = new char[11]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			' '
		};
		int num2 = number;
		return string.Concat(str.TrimEnd(trimChars) + " ", num2.ToString());
	}

	public static void OpenInNotepad(string fn, List<string> lines)
	{
		if (lines != null && lines.Count != 0)
		{
			File.WriteAllLines(fn, lines, Encoding.UTF8);
			if (File.Exists(fn))
			{
				string text = "\"";
				string arguments = string.Concat(text + fn, text);
				ShellP("notepad.exe", arguments, waitForExit: false);
			}
		}
	}

	public static void OpenInNotepad(List<string> lines)
	{
		OpenInNotepad(Path.GetTempPath() + "\\RAE Result.txt", lines);
	}

	public static void OpenInNotepad(string s)
	{
		string text = Path.GetTempPath() + "\\RAE Result.txt";
		File.WriteAllText(text, s, Encoding.UTF8);
		if (File.Exists(text))
		{
			string text2 = "\"";
			string arguments = string.Concat(text2 + text, text2);
			ShellP("notepad.exe", arguments, waitForExit: false);
		}
	}

	public static int[] IntCollectionToArray(Dictionary<int, string>.KeyCollection keys)
	{
		int[] array = new int[keys.Count];
		keys.CopyTo(array, 0);
		return array;
	}

	public static int[] IntCollectionToArray(Dictionary<int, int>.KeyCollection keys)
	{
		int[] array = new int[keys.Count];
		keys.CopyTo(array, 0);
		return array;
	}

	public static List<string> ParseSpaceHashMap(string source)
	{
		List<string> list = new List<string>();
		string pattern = "array<(.*?)>.*?(ID_.*?|0),";
		string newValue = "";
		source = source.Replace("\n", newValue).Replace("\r", newValue);
		MatchCollection matchCollection = Regex.Matches(source, pattern);
		HashSet<string> hashSet = new HashSet<string>();
		if (matchCollection.Count > 0)
		{
			foreach (Match item in matchCollection)
			{
				string value = item.Groups[1].Value;
				string value2 = item.Groups[2].Value;
				list.Add(string.Concat(value + "|", value2));
				if (!hashSet.Contains(value2))
				{
					hashSet.Add(value2);
				}
			}
		}
		list.Add("");
		list.AddRange(hashSet);
		return list;
	}

	public static string GetRelativePath(string Path)
	{
		string result = Path;
		if (Path.StartsWith(Application.StartupPath))
		{
			result = Path.Substring(Application.StartupPath.Length + 1);
		}
		return result;
	}

	public static Color GetTitleBorderColor(Color TextColor)
	{
		double num = (double)(int)TextColor.R * 0.3;
		double num2 = (double)(int)TextColor.G * 0.5 + num;
		double num3 = (double)(int)TextColor.B * 0.2 + num2;
		Color result = Color.White;
		if (num3 > 100.0)
		{
			result = Color.Black;
		}
		return result;
	}

	public static Image GenerateImage(int width, int height, Color color)
	{
		Image image = new Bitmap(width, height);
		Graphics graphics = Graphics.FromImage(image);
		SolidBrush solidBrush = new SolidBrush(color);
		graphics.FillRectangle(solidBrush, 0, 0, width, height);
		((IDisposable)graphics)?.Dispose();
		((IDisposable)solidBrush)?.Dispose();
		return image;
	}

	public static Image GenerateImage(int width, int height, byte[] byteColor)
	{
		Color color = Bgab2Argb(byteColor);
		return GenerateImage(width, height, color);
	}

	public static Image GenerateImageWithBorder(int width, int height, Color color)
	{
		Image image = new Bitmap(width, height);
		Graphics graphics = Graphics.FromImage(image);
		SolidBrush solidBrush = new SolidBrush(color);
		Pen pen = new Pen(GetTitleBorderColor(color), 3f);
		graphics.FillRectangle(solidBrush, 0, 0, width, height);
		pen.Alignment = PenAlignment.Inset;
		graphics.DrawRectangle(pen, 0, 0, width, height);
		((IDisposable)graphics)?.Dispose();
		((IDisposable)solidBrush)?.Dispose();
		((IDisposable)pen)?.Dispose();
		return image;
	}

	public static float[] ReadFloat3(BinaryReader br)
	{
		float[] array = new float[3];
		int num = 0;
		do
		{
			array[num] = br.ReadSingle();
			num++;
		}
		while (num < 3);
		return array;
	}

	public static void WriteFloat3(BinaryWriter bw, float[] farr)
	{
		bw.Write(farr[0]);
		bw.Write(farr[1]);
		bw.Write(farr[2]);
	}

	public static string ConvertPropertiesNames(string s)
	{
		string pattern = "DisplayName\\(\\\"(.*)\\\"\\)[,|].*\\r\\n\\tproperty.*[\\^| ](.*);";
		MatchCollection matchCollection = Regex.Matches(s, pattern, RegexOptions.Multiline);
		if (matchCollection.Count > 0)
		{
			foreach (Match item in matchCollection)
			{
				s = s.Replace(item.Groups[1].ToString(), item.Groups[2].ToString());
			}
		}
		return s;
	}

	public static string ConvertTitleCasedPropToNormalEnglish(string prop)
	{
		string text = prop;
		int num = 1;
		if (1 < prop.Length)
		{
			do
			{
				byte b = ToBytesGBK(text.Substring(num, 1))[0];
				if ((uint)(byte)(b + 191) <= 25u)
				{
					text = text.Insert(num, " ");
					num++;
				}
				num++;
			}
			while (num < text.Length);
		}
		text = text.Replace("_", " ");
		text = text.Replace("  ", " ");
		text = ToTitleCase(text);
		return text.Replace(" I D", " ID");
	}

	public static string ReadGBKString(ref BinaryReader br, int offset)
	{
		br.BaseStream.Seek(offset, SeekOrigin.Begin);
		List<byte> list = new List<byte>(10);
		byte b = br.ReadByte();
		if (b != 0)
		{
			while (b != 0)
			{
				list.Add(b);
				b = br.ReadByte();
				if (b == 0)
				{
					break;
				}
			}
		}
		return Encoding.GetEncoding("GBK").GetString(list.ToArray());
	}

	public static void ParseSkillIcons(string CppFileName, string DllFileName)
	{
	}

	public static void ParseSkillIcons(string CppFileName)
	{
		Regex regex = new Regex("GNET::SkillStub::SkillStub\\(\\&this\\->0\\, (.+)u", RegexOptions.Compiled);
		Regex regex2 = new Regex("this->cls = (\\d+);", RegexOptions.Compiled);
		Regex regex3 = new Regex("this->type = (\\d+);", RegexOptions.Compiled);
		Regex regex4 = new Regex("this->max_level = (\\d+);", RegexOptions.Compiled);
		List<SKILL> list = new List<SKILL>(5000);
		StringBuilder stringBuilder = new StringBuilder(256000);
		StreamReader streamReader = File.OpenText(CppFileName);
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				if (text.Length >= 10 && text.Contains("GNET::SkillStub::SkillStub") && regex.IsMatch(text))
				{
					SKILL item = default(SKILL);
					string text2 = regex.Matches(text)[0].Groups[1].ToString();
					if (text2.StartsWith("0x"))
					{
						text2 = text2.Substring(2);
					}
					if ((uint)((item.id = int.Parse(text2, NumberStyles.HexNumber)) - 1) <= 19998u)
					{
						int num = 0;
						string text3 = streamReader.ReadLine();
						if (text3 != null)
						{
							do
							{
								MatchCollection matchCollection = regex2.Matches(text3);
								if (matchCollection.Count > 0)
								{
									item.cls = UIntParseFast(matchCollection[0].Groups[1].ToString());
								}
								else
								{
									matchCollection = regex3.Matches(text3);
									if (matchCollection.Count > 0)
									{
										item.type = UIntParseFast(matchCollection[0].Groups[1].ToString());
									}
									else
									{
										matchCollection = regex4.Matches(text3);
										if (matchCollection.Count > 0)
										{
											item.max_level = UIntParseFast(matchCollection[0].Groups[1].ToString());
										}
									}
								}
								num++;
								if (num > 30)
								{
									break;
								}
								text3 = streamReader.ReadLine();
							}
							while (text3 != null);
						}
						list.Add(item);
						string text4 = ";";
						stringBuilder.AppendLine(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(item.id + text4, item.type), text4), item.cls), text4), item.max_level));
					}
				}
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		streamReader.Close();
		OpenInNotepad(stringBuilder.ToString());
	}

	public static void WM_UDE_SID_CREATE_INITIALIZER()
	{
		WM_UDE_SID_CREATE = RegisterWindowMessage("WM_UDE_SID_CREATE");
	}

	public static void WM_UDE_SID_SET_CALLBACK_INITIALIZER()
	{
		WM_UDE_SID_SET_CALLBACK = RegisterWindowMessage("WM_UDE_SID_SET_CALLBACK");
	}

	public static void UDE_SID_SHOW_BYID_INITIALIZER()
	{
		WM_UDE_SID_SHOW_BYID = RegisterWindowMessage("WM_UDE_SID_SHOW_BYID");
	}

	public static void UDE_SID_SHOW_BYID_MULTI_INITIALIZER()
	{
		WM_UDE_SID_SHOW_BYID_MULTI = RegisterWindowMessage("WM_UDE_SID_SHOW_BYID_MULTI");
	}

	public static void UDE_SID_SHOW_BYLIST_INITIALIZER()
	{
		WM_UDE_SID_SHOW_BYLIST = RegisterWindowMessage("WM_UDE_SID_SHOW_BYLIST");
	}

	public static void UDE_SID_DESTROY_INITIALIZER()
	{
		WM_UDE_SID_DESTROY = RegisterWindowMessage("WM_UDE_SID_DESTROY");
	}

	public static void SELECT_ITEM_BY_ID_INITIALIZER()
	{
		WM_SELECT_ITEM_BY_ID = RegisterWindowMessage("WM_SELECT_ITEM_BY_ID");
	}

	public static void SELECT_ITEM_INITIALIZER()
	{
		WM_SELECT_ITEM = RegisterWindowMessage("WM_SELECT_ITEM");
	}

	public static void SELECT_ITEMS_SET_LIST_INITIALIZER()
	{
		WM_SELECT_ITEMS_SET_LIST = RegisterWindowMessage("WM_SELECT_ITEMS_SET_LIST");
	}

	public static void SELECT_ITEMS_SET_ITEMS_INITIALIZER()
	{
		WM_SELECT_ITEMS_SET_ITEMS = RegisterWindowMessage("WM_SELECT_ITEMS_SET_ITEMS");
	}

	public static void SELECT_FIELD_SET_ITEM_INITIALIZER()
	{
		WM_SELECT_FIELD_SET_ITEM = RegisterWindowMessage("WM_SELECT_FIELD_SET_ITEM");
	}

	public static void SELECT_FIELD_SET_FIELD_INITIALIZER()
	{
		WM_SELECT_FIELD_SET_FIELD = RegisterWindowMessage("WM_SELECT_FIELD_SET_FIELD");
	}

	public static void UDE_SELECT_ITEM_BY_ID_INITIALIZER()
	{
		WM_UDE_SELECT_ITEM_BY_ID = RegisterWindowMessage("WM_UDE_SELECT_ITEM_BY_ID");
	}

	public static void TOOLTIP_SET_OWNER_INITIALIZER()
	{
		WM_TOOLTIP_SET_OWNER = RegisterWindowMessage("WM_TOOLTIP_SET_OWNER");
	}

	public static void TOOLTIP_SHOW_INITIALIZER()
	{
		WM_TOOLTIP_SHOW = RegisterWindowMessage("WM_TOOLTIP_SHOW");
	}

	public static void TOOLTIP_SHOW_BY_ID_INITIALIZER()
	{
		WM_TOOLTIP_SHOW_BY_ID = RegisterWindowMessage("WM_TOOLTIP_SHOW_BY_ID");
	}

	public static void TOOLTIP_SHOW_BY_LIST_INITIALIZER()
	{
		WM_TOOLTIP_SHOW_BY_LIST = RegisterWindowMessage("WM_TOOLTIP_SHOW_BY_LIST");
	}

	public static void TOOLTIP_HIDE_INITIALIZER()
	{
		WM_TOOLTIP_HIDE = RegisterWindowMessage("WM_TOOLTIP_HIDE");
	}

	public static void GENERATE_OCTETS_INITIALIZER()
	{
		WM_GENERATE_OCTETS = RegisterWindowMessage("WM_GENERATE_OCTETS");
	}

	public static void SELECT_TAB_INITIALIZER()
	{
		WM_SELECT_TAB = RegisterWindowMessage("WM_SELECT_TAB");
	}

	public static void REFRESH_FIELD_INITIALIZER()
	{
		WM_REFRESH_FIELD = RegisterWindowMessage("WM_REFRESH_FIELD");
	}

	public static void REFRESH_CURRENT_ITEM_INITIALIZER()
	{
		WM_REFRESH_CURRENT_ITEM = RegisterWindowMessage("WM_REFRESH_CURRENT_ITEM");
	}

	public static void REFRESH_UNDO_REDO_INITIALIZER()
	{
		WM_REFRESH_UNDO_REDO = RegisterWindowMessage("WM_REFRESH_UNDO_REDO");
	}

	public static void UDE_UNDO_ACTION_INITIALIZER()
	{
		WM_UDE_UNDO_ACTION = RegisterWindowMessage("WM_UNDO_ACTION");
	}

	public static void UDE_REDO_ACTION_INITIALIZER()
	{
		WM_UDE_REDO_ACTION = RegisterWindowMessage("WM_REDO_ACTION");
	}

	public static void UDE_UNDO_SUBACTION_INITIALIZER()
	{
		WM_UDE_UNDO_SUBACTION = RegisterWindowMessage("WM_UDE_UNDO_SUBACTION");
	}

	public static void UDE_REDO_SUBACTION_INITIALIZER()
	{
		WM_UDE_REDO_SUBACTION = RegisterWindowMessage("WM_UDE_REDO_SUBACTION");
	}

	public static void UDE_EXPORT_TO_TABLE_INITIALIZER()
	{
		WM_UDE_EXPORT_TO_TABLE = RegisterWindowMessage("WM_UDE_EXPORT_TO_TABLE");
	}

	public static void UDE_SHOW_WINDOW_INITIALIZER()
	{
		WM_UDE_SHOW_WINDOW = RegisterWindowMessage("WM_UDE_SHOW_WINDOW");
	}

	public static void UDE_SHOW_GSHOP_INITIALIZER()
	{
		WM_UDE_SHOW_GSHOP = RegisterWindowMessage("WM_UDE_SHOW_GSHOP");
	}

	public static void UDE_SHOW_NPCGEN_INITIALIZER()
	{
		WM_UDE_SHOW_NPCGEN = RegisterWindowMessage("WM_UDE_SHOW_NPCGEN");
	}

	public static void UDE_SHOW_TASKS_INITIALIZER()
	{
		WM_UDE_SHOW_TASKS = RegisterWindowMessage("WM_UDE_SHOW_TASKS");
	}

	public static void UDE_SHOW_AI_INITIALIZER()
	{
		WM_UDE_SHOW_AI = RegisterWindowMessage("WM_UDE_SHOW_AI");
	}

	public static void UDE_SHOW_PCK_PROTECTOR_INITIALIZER()
	{
		WM_UDE_SHOW_PCK_PROTECTOR = RegisterWindowMessage("WM_UDE_SHOW_PCK_PROTECTOR");
	}

	public static void UDE_SET_SETTING_INITIALIZER()
	{
		WM_UDE_SET_SETTING = RegisterWindowMessage("WM_UDE_SET_SETTING");
	}

	public static void RAE_GETITEMNAME_BYID_INITIALIZER()
	{
		WM_RAE_GETITEMNAME_BYID = RegisterWindowMessage("WM_RAE_GETITEMNAME_BYID");
	}

	public static void RAE_GETITEM_BYID_INITIALIZER()
	{
		WM_RAE_GETITEM_BYID = RegisterWindowMessage("WM_RAE_GETITEM_BYID");
	}

	public static void RAE_GETITEM_BYID_NATIVE_INITIALIZER()
	{
		WM_RAE_GETITEM_BYID_NATIVE = RegisterWindowMessage("WM_RAE_GETITEM_BYID_NATIVE");
	}

	public static void RAE_GETITEM_BYID_SET_SIZE_INITIALIZER()
	{
		WM_RAE_GETITEM_BYID_SET_SIZE = RegisterWindowMessage("WM_RAE_GETITEM_BYID_SET_SIZE");
	}

	public static void RAE_GETITEMNAME_BYID_MULTI_INITIALIZER()
	{
		WM_RAE_GETITEMNAME_BYID_MULTI = RegisterWindowMessage("WM_RAE_GETITEMNAME_BYID_MULTI");
	}

	public static void RAE_GETCLASSNAME_INITIALIZER()
	{
		WM_RAE_GETCLASSNAME = RegisterWindowMessage("WM_RAE_GETCLASSNAME");
	}

	public static void UDE_COPYOCTET_TOCLIPBOARD_INITIALIZER()
	{
		WM_UDE_COPYOCTET_TOCLIPBOARD = RegisterWindowMessage("WM_UDE_COPYOCTET_TOCLIPBOARD");
	}

	public static void UDE_TASKS_TOOLTIP_SHOW_INITIALIZER()
	{
		WM_UDE_TASKS_TOOLTIP_SHOW = RegisterWindowMessage("WM_UDE_TASKS_TOOLTIP_SHOW");
	}

	public static void RAE_UPDATE_REFERENCES_INITIALIZER()
	{
		WM_RAE_UPDATE_REFERENCES = RegisterWindowMessage("WM_RAE_UPDATE_REFERENCES");
	}

	public static void RAE_UPDATE_ELEMENTS_REFERENCES_INITIALIZER()
	{
		WM_RAE_UPDATE_ELEMENTS_REFERENCES = RegisterWindowMessage("WM_RAE_UPDATE_ELEMENTS_REFERENCES");
	}

	public static void RAE_UPDATE_GSHOP_REFERENCES_INITIALIZER()
	{
		WM_RAE_UPDATE_GSHOP_REFERENCES = RegisterWindowMessage("WM_RAE_UPDATE_GSHOP_REFERENCES");
	}

	public static void RAE_RESTART_INITIALIZER()
	{
		WM_RAE_RESTART = RegisterWindowMessage("WM_RAE_RESTART");
	}

	public static void RAE_SAVESETTINGS_INITIALIZER()
	{
		WM_RAE_SAVESETTINGS = RegisterWindowMessage("WM_RAE_SAVESETTINGS");
	}

	public static void RAE_HINTS_DISABLED_INITIALIZER()
	{
		WM_RAE_HINTS_DISABLED = RegisterWindowMessage("WM_RAE_HINTS_DISABLED");
	}

	public static void RAE_OPEN_FILE_INITIALIZER()
	{
		WM_RAE_OPEN_FILE = RegisterWindowMessage("WM_RAE_OPEN_FILE");
	}

	public static void RAE_SHOWBACKGROUNDMESSAGE_INITIALIZER()
	{
		WM_RAE_SHOWBACKGROUNDMESSAGE = RegisterWindowMessage("WM_RAE_SHOWBACKGROUNDMESSAGE");
	}

	public static void UDE_NOT_REGISTERED_INITIALIZER()
	{
		WM_UDE_NOT_REGISTERED = RegisterWindowMessage("WM_UDE_NOT_REGISTERED");
	}

	public static void UDE_LOADING_COMPLETE_INITIALIZER()
	{
		WM_UDE_LOADING_COMPLETE = RegisterWindowMessage("WM_UDE_LOADING_COMPLETE");
	}

	public static void UDE_ELEMENTS_LOADING_COMPLETE_INITIALIZER()
	{
		WM_UDE_ELEMENTS_LOADING_COMPLETE = RegisterWindowMessage("WM_UDE_ELEMENTS_LOADING_COMPLETE");
	}

	public static void UDE_ELEMENTS_NOT_LOADED_INITIALIZER()
	{
		WM_UDE_ELEMENTS_NOT_LOADED = RegisterWindowMessage("WM_UDE_ELEMENTS_NOT_LOADED");
	}

	public static void RAE_WINDOW_SHOWED_INITIALIZER()
	{
		WM_RAE_WINDOW_SHOWED = RegisterWindowMessage("WM_RAE_WINDOW_SHOWED");
	}

	public static void PQE_SELECTTASK_INITIALIZER()
	{
		WM_PQE_SELECTTASK = RegisterWindowMessage("WM_PQE_SELECTTASK");
	}

	public static void UDE_SID_ITEMSELECTED_INITIALIZER()
	{
		WM_UDE_SID_ITEMSELECTED = RegisterWindowMessage("WM_UDE_SID_ITEMSELECTED");
	}

	public static void UDE_SELECTTASK_INITIALIZER()
	{
		WM_UDE_SELECTTASK = RegisterWindowMessage("WM_UDE_SELECTTASK");
	}

	public static void RAE_SHOWMODEL_INITIALIZER()
	{
		WM_RAE_SHOWMODEL = RegisterWindowMessage("WM_RAE_SHOWMODEL");
	}

	public static int GetMaxValueIndex(int[] Arr)
	{
		int num = 0;
		int result = 0;
		int num2 = Arr.Length;
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				int num4 = Arr[num3];
				if (num4 > num)
				{
					num = num4;
					result = num3;
				}
				num3++;
			}
			while (num3 < num2);
		}
		return result;
	}

	public static int GetMinValueIndex(int[] Arr)
	{
		int num = 0;
		int result = 0;
		int num2 = Arr.Length;
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				int num4 = Arr[num3];
				if (num4 < num || num3 == 0)
				{
					num = num4;
					result = num3;
				}
				num3++;
			}
			while (num3 < num2);
		}
		return result;
	}

	public static int GetMinValueIndex(long[] Arr)
	{
		long num = 0L;
		int result = 0;
		int num2 = Arr.Length;
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				long num4 = Arr[num3];
				if (num4 < num || num3 == 0)
				{
					num = num4;
					result = num3;
				}
				num3++;
			}
			while (num3 < num2);
		}
		return result;
	}

	public static void KeepOnlyUniqueValues(ref int[] arr)
	{
		int[] array = arr;
		if (array == null)
		{
			return;
		}
		int num = array.Length;
		if (num == 0)
		{
			return;
		}
		List<int> list = new List<int>(num);
		int[] array2 = arr;
		int num2 = 0;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				int item = array2[num2];
				if (!list.Contains(item))
				{
					list.Add(item);
				}
				num2++;
			}
			while (num2 < (nint)array2.LongLength);
		}
		arr = list.ToArray();
	}

	public static void Sleep(int milliseconds)
	{
		Thread.Sleep(milliseconds);
	}

	public static void Sleep(uint milliseconds)
	{
		Thread.Sleep((int)milliseconds);
	}

	public static double GetSecretNumber_unmanaged(int int_82, int int_83)
	{
		long num = ((long)int_82 * 31L) ^ ((long)int_83 * 37L);
		num = num * 1103515245 + 12345;
		double num2 = (double)(num % 1000000) / 1000000.0;
		return num2 * 1000.0;
	}

	public static float fVERSION()
	{
		return 2025.54f;
	}

	[DllImport("user32.dll")]
	public static extern IntPtr GetDC(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern bool ReleaseDC(IntPtr hWnd, IntPtr hDC);

	[DllImport("gdi32.dll")]
	public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

	[DllImport("user32.dll")]
	public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

	[DllImport("user32.dll")]
	public static extern bool GetMonitorInfoW(IntPtr hMonitor, ref MONITORINFO lpmi);

	[DllImport("user32.dll")]
	public static extern bool EnumDisplaySettingsW(string lpszDeviceName, uint iModeNum, ref DEVMODE lpDevMode);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int GetWindowLongW(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongA")]
	public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("kernel32.dll")]
	public static extern int RegisterApplicationRestart(string pwzCommandline, int dwFlags);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int PostMessage(IntPtr hWnd, int Msg, int wparam, int lparam);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int PostMessage(IntPtr hWnd, int Msg, int wparam, IntPtr lparam);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int PostMessage(IntPtr hWnd, int Msg, IntPtr wparam, IntPtr lparam);

	[DllImport("user32.dll")]
	public static extern bool UnregisterHotKey(IntPtr hWnd, HOTKEY_ID id);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr MapViewOfFile(IntPtr hFileMapping, int dwDesiredAccess, int dwFileOffsetHigh, int dwFileOffsetLow, int dwNumberOfBytesToMap);

	[DllImport("user32.dll")]
	public static extern bool GetWindowRect(IntPtr hWnd, IntPtr lpRect);

	[DllImport("user32.dll")]
	public static extern bool IsWindowVisible(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll")]
	public static extern bool SetActiveWindow(IntPtr hWnd);

	[DllImport("user32.dll", EntryPoint = "RegisterDeviceNotificationA")]
	public static extern IntPtr RegisterDeviceNotification(IntPtr hRecipient, IntPtr NotificationFilter, uint Flags);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr OpenFileMapping(int dwDesiredAccess, int bInheritHandle, string lpName);

	[DllImport("user32.dll")]
	public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CloseHandle(IntPtr hFile);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, EntryPoint = "StrCmpLogicalW", ExactSpelling = true)]
	public static extern int StrCmpLogical(string x, string y);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wparam, int lparam);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int SendMessage(IntPtr hWnd, int Msg, int wparam, IntPtr lparam);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int SendMessage(IntPtr hWnd, int Msg, IntPtr wparam, IntPtr lparam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int GetWindowTextLength(IntPtr hWnd);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr CreateFileMapping(IntPtr hFile, IntPtr lpAttributes, int flProtect, int dwMaxSizeHi, int dwMaxSizeLow, string lpName);

	[DllImport("user32.dll")]
	public static extern bool RegisterHotKey(IntPtr hWnd, HOTKEY_ID id, uint fsModifiers, uint vk);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr UnmapViewOfFile(IntPtr hFileMap);

	[DllImport("user32.dll")]
	public static extern bool IsWindowEnabled(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

	[DllImport("user32.dll")]
	public static extern int GetWindowText(IntPtr hWnd, StringBuilder strText, int maxCount);

	[DllImport("user32.dll")]
	public static extern bool SetFocus(IntPtr hWnd);

	[DllImport("user32.dll", SetLastError = true)]
	public static extern int FindWindow(string lpClassName, string lpWindowName);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	public static extern bool IsUserAnAdmin();

	[DllImport("shell32.dll")]
	public static extern void SHChangeNotify(int wEventId, int uFlags, IntPtr dwItem1, IntPtr dwItem2);

	[DllImport("user32.dll")]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int RegisterWindowMessage(string strMessage);

	[DllImport("user32.dll")]
	public static extern bool EnableWindow(IntPtr hWnd, bool bEnable);

	[DllImport("KERNEL32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[SuppressUnmanagedCodeSecurity]
	public unsafe static extern void* DecodePointer(void* _Ptr);

	[DllImport("KERNEL32.dll")]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	public unsafe static extern void* EncodePointer(void* _Ptr);

	[DllImport("kernel32.dll")]
	public static extern ulong GetTickCount64();

	[DllImport("kernel32.dll")]
	public static extern uint GetTickCount();

	[DllImport("user32.dll")]
	public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);
}
