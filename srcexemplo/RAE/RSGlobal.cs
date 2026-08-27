using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using mshtml;
using RAE_Extra;
using RSGlobal;
using tasks;
using UdE;

namespace RAE;

public class RSGlobal
{
	private struct POINT
	{
		public int x;

		public int y;
	}

	public static byte[] ACTKEY_KEY;

	public static bool antirecurse_AddDescription = false;

	public static bool antirecurse_AddShortcut = false;

	public static bool antirecurse_ChangeList = false;

	public static bool antirecurse_ChangeValues = false;

	public static bool antirecurse_cmdFind_Click = false;

	public static bool antirecurse_dgwItems1_dragover = false;

	public static bool antirecurse_FieldsBox_CellMouseMove = false;

	public static bool antirecurse_FillEntries = false;

	public static bool antirecurse_FindItem = false;

	public static bool antirecurse_FindNPC = false;

	public static bool antirecurse_GetElementToolTip = false;

	public static bool antirecurse_GetIconName = false;

	public static bool antirecurse_ImportData = false;

	public static bool antirecurse_LiveSearch = false;

	public static bool antirecurse_LoadDataBase = false;

	public static bool antirecurse_MainWindowActivate = false;

	public static bool antirecurse_ModelViewer_Show = false;

	public static bool antirecurse_ModelViewer_UpdateCache = false;

	public static bool antirecurse_MoveItems = false;

	public static bool antirecurse_optscats_dragenter = false;

	public static bool antirecurse_picIcons_MouseMove = false;

	public static bool antirecurse_QuickSearch = false;

	public static bool antirecurse_RecipesPreview_MouseMove = false;

	public static bool antirecurse_Redo = false;

	public static bool antirecurse_RefinePreview = false;

	public static bool antirecurse_refreshtooltip = false;

	public static bool antirecurse_SaveHistoryAsync = false;

	public static bool antirecurse_SelectedSuiteChanged = false;

	public static bool antirecurse_SelectItemDialog_WndProc = false;

	public static bool antirecurse_SelectStage = false;

	public static bool antirecurse_SendFilesViaSSH = false;

	public static bool antirecurse_SetActionsDateRange = false;

	public static bool antirecurse_SetFilePrecinct = false;

	public static bool antirecurse_SetReferencesTabs = false;

	public static bool antirecurse_ShowBackgroundMessage = false;

	public static bool antirecurse_ShowPCKorCPKProtectionWindow = false;

	public static bool antirecurse_ShowSettings = false;

	public static bool antirecurse_ShowTooltip = false;

	public static bool antirecurse_ShowTooltip_MouseEnter = false;

	public static bool antirecurse_TryGetIconFromField = false;

	public static bool antirecurse_UpdatePckSettings = false;

	public static bool antirecurse_wndProc = false;

	public static bool bDontChangeValues = false;

	public static bool bFirstShowing = false;

	public static int CachedNameStageIndex = 0;

	public static bool debug_show_listindex = false;

	public static bool ELEMENTS_DEBUG = false;

	public static int FormLang_UpdateLanguage = 0;

	public static bool IsClear = false;

	public static int LatestItemIndex = 0;

	public static byte[] LICENSE_FILE_KEY;

	public static int MAX_SUPPORTED_PROTECTION_VERSION = 9999;

	public static int prevsenderhash_optscatsclick = 0;

	public static int prevsenderhash_optsubcatsclick = 0;

	public static int prevx_refreshtooltip = 0;

	public static int prevy_refreshtooltip = 0;

	public static byte[] PROTECTED_STRINGS_KEY;

	public static byte[] pSbyte_0;

	public static int recentTabIndex = 0;

	public static int recurse_level_UpdateGraphicalProbs = 0;

	public static bool replaced = false;

	public static int selected_list = 0;

	public static bool selectfield = false;

	public static char[] SETTINGS_CONST = "defaultsettingskey1234567890".ToCharArray();

	public static byte[] STATIC_LICENSE_KEY;

	public static int valid_recurse_level_UpdateGraphicalProbs = 0;

	public static bool ValuesInChangeMode = false;

	public static void AddElementToArray(ref PCK.PCK_FILE_TABLE_ENTRY[] Arr, PCK.PCK_FILE_TABLE_ENTRY Value, [MarshalAs(UnmanagedType.U1)] bool bToBegin)
	{
		if (bToBegin)
		{
			PCK.PCK_FILE_TABLE_ENTRY[] array = new PCK.PCK_FILE_TABLE_ENTRY[Arr.Length + 1];
			array[0] = Value;
			PCK.PCK_FILE_TABLE_ENTRY[] array2 = Arr;
			Array.Copy(array2, 0, array, 1, array2.Length);
			Arr = array;
		}
		else
		{
			Array.Resize(ref Arr, Arr.Length + 1);
			PCK.PCK_FILE_TABLE_ENTRY[] array3 = Arr;
			array3[array3.Length - 1] = Value;
		}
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

	public unsafe static byte* Array2Char(byte[] Arr)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(Arr.Length);
		Marshal.Copy(Arr, 0, intPtr, Arr.Length);
		return (byte*)(void*)intPtr;
	}

	public static string Bytes2StringW(byte[] bytes)
	{
		int num = 0;
		int num2 = 0;
		int num3 = (int)((nint)bytes.LongLength - 1);
		if (0 < num3)
		{
			do
			{
				if (bytes[num2] != 0 || bytes[num2 + 1] != 0)
				{
					num2 += 2;
					continue;
				}
				num = num2;
				break;
			}
			while (num2 < num3);
		}
		object obj = "";
		if (num > 0)
		{
			obj = Encoding.Unicode.GetString(bytes, 0, num);
		}
		return (string)obj;
	}

	[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr calloc(UIntPtr num, UIntPtr size);

	public static IntPtr calloc(uint num, uint size)
	{
		return calloc(new UIntPtr(num), new UIntPtr(size));
	}

	public static bool CheckAll(bool bAccepted, object state)
	{
		return bAccepted;
	}

	public static string Color2HTML(Color c)
	{
		byte b = c.B;
		byte g = c.G;
		byte r = c.R;
		string text = "X2";
		string text2 = "X2";
		string text3 = "X2";
		return ("#" + r.ToString(text3) + g.ToString(text2) + b.ToString(text)).ToLowerInvariant();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ContainsIgnoreCase(string str, string value)
	{
		int num = ((str != null && value != null && str.IndexOf(value, StringComparison.OrdinalIgnoreCase) > -1) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ContainsIgnoreCase(string str, string variation1, string variation2)
	{
		if (str == null)
		{
			return false;
		}
		int num = ((str.IndexOf(variation1, StringComparison.OrdinalIgnoreCase) > -1 || str.IndexOf(variation2, StringComparison.OrdinalIgnoreCase) > -1) ? 1 : 0);
		return (byte)num != 0;
	}

	public static void ConvertStructureToNormalEnglish(string source_config, string dest_config, GAMES Game, [MarshalAs(UnmanagedType.U1)] bool bPreserveUniversalFields)
	{
		eListCollection eListCollection2 = new eListCollection(Game);
		StreamReader sr = new StreamReader(source_config);
		eListCollection2.LoadConfig(sr, null, null, null, null, bSetMainFieldsTypes: false);
		eList[] lists = eListCollection2.Lists;
		int num = 0;
		if (lists.Length == 0)
		{
			return;
		}
		do
		{
			lists[num].ListName = global::RSGlobal.RSGlobal.GetListFriendlyName(lists[num].ListName);
			lists[num].ListName = lists[num].ListName.Replace("  ", " ");
			int num2 = 0;
			string[] elementFields = lists[num].elementFields;
			if (elementFields.Length != 0)
			{
				do
				{
					string text = elementFields[num2];
					if (!(text == "—"))
					{
						text = NamesConverter.GetFieldFriendlyName(text);
						lists[num].elementFields[num2] = text;
					}
					num2++;
					elementFields = lists[num].elementFields;
				}
				while (num2 < elementFields.Length);
			}
			num++;
		}
		while (num < lists.Length);
	}

	public static byte CryptChar(byte byte_0, byte byte_1, int int_82)
	{
		return (byte)(byte_0 ^ byte_1 ^ (int_82 & 0xFF));
	}

	public unsafe static int CryptHashBuffer(int hashType, sbyte* buffer, int bufferSize, sbyte* hashResult)
	{
		try
		{
			byte[] array = new byte[bufferSize];
			for (int i = 0; i < bufferSize; i++)
			{
				array[i] = (byte)buffer[i];
			}
			using (SHA256 sHA = SHA256.Create())
			{
				byte[] array2 = sHA.ComputeHash(array);
				for (int j = 0; j < Math.Min(array2.Length, 32); j++)
				{
					hashResult[j] = (sbyte)array2[j];
				}
			}
			return 1;
		}
		catch
		{
			return 0;
		}
	}

	public unsafe static int CryptHashFileW(string filePath, sbyte* hashResult)
	{
		try
		{
			if (!File.Exists(filePath))
			{
				return 0;
			}
			byte[] buffer = File.ReadAllBytes(filePath);
			using (SHA256 sHA = SHA256.Create())
			{
				byte[] array = sHA.ComputeHash(buffer);
				for (int i = 0; i < Math.Min(array.Length, 32); i++)
				{
					hashResult[i] = (sbyte)array[i];
				}
			}
			return 1;
		}
		catch
		{
			return 0;
		}
	}

	public static string CutString(string input, int length)
	{
		int count = Regex.Matches(input, "\\^([A-Fa-f0-9]{6})").Count;
		if (Regex.Replace(input, "\\^([A-Fa-f0-9]{6})", "").Length - 3 <= length)
		{
			return input;
		}
		string text = "...";
		return input.Substring(0, count * 7 + length) + text;
	}

	public static uint DateTime2Timestamp(DateTime date)
	{
		DateTime value = new DateTime(1970, 1, 1, 0, 0, 0, 0);
		return Convert.ToUInt32(date.Subtract(value).TotalSeconds);
	}

	public static decimal[] DecimalArray(int startval, int endval)
	{
		int num = endval - startval;
		decimal[] array = new decimal[num + 1];
		int num2 = 0;
		if (0 <= num)
		{
			do
			{
				decimal num3 = num2 + startval;
				array[num2] = num3;
				num2++;
			}
			while (num2 <= num);
		}
		return array;
	}

	public static void End(string reason, Exception e)
	{
		if (reason != null)
		{
			RLogger.Fatal(e, reason);
		}
		RLogger.CloseAndFlush();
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

	[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern void free(IntPtr ptr);

	public static byte[] GenerateMapKey(int min_len, int max_len)
	{
		byte[] array = new byte[RND.GenerateRnd(min_len, max_len)];
		int num = 0;
		if (array.Length != 0)
		{
			do
			{
				byte b = (byte)RND.GenerateRnd(1, 254);
				array[num] = b;
				num++;
			}
			while (num < array.Length);
		}
		return array;
	}

	[DllImport("user32.dll")]
	public static extern int GetAsyncKeyState(int vKey);

	public static bool GetCursorPos(out Point lpPoint)
	{
		POINT lpPoint2;
		bool cursorPos_Win = GetCursorPos_Win32(out lpPoint2);
		lpPoint = new Point(lpPoint2.x, lpPoint2.y);
		return cursorPos_Win;
	}

	public unsafe static bool GetCursorPos(tagPOINT* lpPoint)
	{
		if (lpPoint == null)
		{
			return false;
		}
		POINT lpPoint2;
		bool cursorPos_Win = GetCursorPos_Win32(out lpPoint2);
		if (cursorPos_Win)
		{
			lpPoint->x = lpPoint2.x;
			lpPoint->y = lpPoint2.y;
		}
		return cursorPos_Win;
	}

	public static Color GetDynamicColor(int level, int max_level, [MarshalAs(UnmanagedType.U1)] bool IsStrict)
	{
		if (level > max_level)
		{
			return Color.Red;
		}
		if (level == max_level)
		{
			return SpecialColors.MonsterMaxLevelColor;
		}
		double num = level;
		double num2 = max_level;
		if (num / num2 > 0.6)
		{
			int num3 = (int)(num2 * 0.6);
			double num4 = (double)(level - num3) / (double)(max_level - num3);
			return Color.FromArgb(255, 255 - (int)(num4 * 115.0), 255 - (int)(num4 * 255.0));
		}
		double num5 = num / (double)(int)(num2 * 0.6);
		return Color.FromArgb(95 - (int)(num5 * -160.0), 130 - (int)(num5 * -125.0), 40 - (int)(num5 * -215.0));
	}

	public static long GetFileSize(string FileName)
	{
		long result = -1L;
		if (File.Exists(FileName))
		{
			result = new FileInfo(FileName).Length;
		}
		return result;
	}

	public static string GetGamePrefix(GAMES Game)
	{
		string result = null;
		switch (Game)
		{
		case GAMES.PW:
			result = "PW";
			break;
		case GAMES.FW:
			result = "FW";
			break;
		case GAMES.JD:
			result = "JD";
			break;
		case GAMES.ESO:
			result = "ESO";
			break;
		case GAMES.Chibi:
			result = "Chibi";
			break;
		case GAMES.SW:
			result = "SW";
			break;
		case GAMES.ROG:
			result = "ttcz";
			break;
		case GAMES.TOS:
			result = "TOS";
			break;
		}
		return result;
	}

	public static ReferenceType[] GetItemRefSections(ItemType item_type)
	{
		ReferenceType[] result = null;
		if (item_type <= ItemType.PW_MINE_ESSENCE)
		{
			switch (item_type)
			{
			case ItemType.PW_NPC_ESSENCE:
				result = new ReferenceType[7]
				{
					ReferenceType.TASKS_NPCS,
					ReferenceType.GSHOP_NPCS,
					ReferenceType.GSHOP1_NPCS,
					ReferenceType.GSHOP2_NPCS,
					ReferenceType.GSHOP3_NPCS,
					ReferenceType.NPCGEN_NPCS,
					ReferenceType.NPCGEN_MONSTERS
				};
				break;
			case ItemType.PW_MONSTER_ESSENCE:
				result = new ReferenceType[4]
				{
					ReferenceType.TASKS_MONSTERS,
					ReferenceType.NPCGEN_MONSTERS,
					ReferenceType.NPCGEN_NPCS,
					ReferenceType.EXTRA_DROPS_MONSTERS
				};
				break;
			case ItemType.Matter:
				result = new ReferenceType[6]
				{
					ReferenceType.GSHOP_MATTERS,
					ReferenceType.GSHOP1_MATTERS,
					ReferenceType.GSHOP2_MATTERS,
					ReferenceType.GSHOP3_MATTERS,
					ReferenceType.TASKS_MATTERS,
					ReferenceType.EXTRA_DROPS_MATTERS
				};
				break;
			case ItemType.PW_MINE_ESSENCE:
				result = new ReferenceType[2]
				{
					ReferenceType.TASKS_MINES,
					ReferenceType.NPCGEN_MINES
				};
				break;
			}
		}
		else if (item_type != ItemType.PW_TITLE_CONFIG && item_type != ItemType.PW_COMPLEX_TITLE_CONFIG)
		{
			if (item_type == ItemType.PW_HOME_ITEM_ENTITY)
			{
				result = new ReferenceType[1] { ReferenceType.TASKS_HOME_ITEMS };
			}
		}
		else
		{
			result = new ReferenceType[1] { ReferenceType.TASKS_TITLES };
		}
		return result;
	}

	public unsafe static string GetPSByKeyE(sbyte* Key)
	{
		return new string(Key);
	}

	public unsafe static string GetPSByKeyE(string Key)
	{
		sbyte* ptr = (sbyte*)Marshal.StringToHGlobalAnsi(Key).ToPointer();
		string pSByKeyE = GetPSByKeyE(ptr);
		Marshal.FreeHGlobal((IntPtr)ptr);
		int num = pSByKeyE.IndexOf('\0');
		return (num >= 0) ? pSByKeyE.Substring(0, num) : pSByKeyE;
	}

	public static int GetValueIndexByBaseVersion150_JD(int l, int BaseValueIndex, ushort version)
	{
		int num = 0;
		if (version == 150)
		{
			return BaseValueIndex;
		}
		switch (l)
		{
		case 21:
			if (version >= 156)
			{
				num = ((BaseValueIndex >= 16) ? 2 : num);
				if (BaseValueIndex >= 87)
				{
					num += 2;
				}
			}
			break;
		case 3:
			if (version >= 156)
			{
				num = ((BaseValueIndex >= 14) ? 3 : num);
				if (BaseValueIndex >= 116)
				{
					num++;
				}
				if (version >= 158)
				{
					if (num + BaseValueIndex >= 17)
					{
						num += 2;
					}
					if (num + BaseValueIndex >= 24)
					{
						num += 12;
					}
					if (num + BaseValueIndex >= 142)
					{
						num += 2;
					}
				}
			}
			if (version == 112 && BaseValueIndex > 5)
			{
				num -= 15;
			}
			break;
		}
		return num + BaseValueIndex;
	}

	public static int GetValueIndexByBaseVersion547_FW(int l, int BaseValueIndex, ushort version)
	{
		int num = 0;
		if (version <= 547)
		{
			return BaseValueIndex;
		}
		switch (l)
		{
		case 19:
			if (version >= 643 && BaseValueIndex >= 11)
			{
				num = 1;
			}
			break;
		case 1:
			if (version >= 595)
			{
				num = ((BaseValueIndex >= 4) ? 2 : num);
				if (BaseValueIndex >= 76)
				{
					num++;
				}
			}
			if (version >= 615 && BaseValueIndex >= 112)
			{
				num++;
			}
			break;
		}
		return num + BaseValueIndex;
	}

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindowLongW(IntPtr hWnd, int nIndex);

	[DllImport("MPPCLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern uint GNET__mppc__compressBound(uint sourceLen);

	public static int[] iarr(int val1, int val2)
	{
		return new int[2] { val1, val2 };
	}

	public static int[] iarr(int val1, int val2, int val3)
	{
		return new int[3] { val1, val2, val3 };
	}

	public static void InitVariables()
	{
		global::RSGlobal.RSGlobal.InitVariables();
	}

	public static T[] InsertToArray<T>(T[] array, T item)
	{
		if (array == null)
		{
			return new T[1] { item };
		}
		T[] array2 = new T[array.Length + 1];
		Array.Copy(array, array2, array.Length);
		array2[array.Length] = item;
		return array2;
	}

	public static T[] InsertToArray<T>(T[] array, T item, int index)
	{
		if (array == null)
		{
			return new T[1] { item };
		}
		T[] array2 = new T[array.Length + 1];
		if (index >= 0 && index < array.Length)
		{
			Array.Copy(array, 0, array2, 0, index);
			array2[index] = item;
			Array.Copy(array, index, array2, index + 1, array.Length - index);
		}
		else
		{
			Array.Copy(array, array2, array.Length);
			array2[array.Length] = item;
		}
		return array2;
	}

	public static string[] InsertToArray(string[] array, string item, int index)
	{
		return RSGlobal.InsertToArray<string>(array, item, index);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsAltPressed()
	{
		return (Control.ModifierKeys & Keys.Alt) == Keys.Alt;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsArraysEquals(int[] array1, int[] array2)
	{
		if (array1 == null || array2 == null)
		{
			return false;
		}
		int num = array1.Length;
		if (num != array2.Length)
		{
			return false;
		}
		int num2 = 0;
		int num3 = num;
		if (0 < num3)
		{
			while (array1[num2] == array2[num2])
			{
				num2++;
				if (num2 >= num3)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsArraysEquals(byte[] array1, byte[] array2)
	{
		if (array1 == null || array2 == null)
		{
			return false;
		}
		int num = array1.Length;
		if (num != array2.Length)
		{
			return false;
		}
		int num2 = 0;
		int num3 = num;
		if (0 < num3)
		{
			while (array1[num2] == array2[num2])
			{
				num2++;
				if (num2 >= num3)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsArraysEquals(string[] array1, string[] array2)
	{
		if (array1 == null || array2 == null)
		{
			return false;
		}
		int num = array1.Length;
		if (num != array2.Length)
		{
			return false;
		}
		int num2 = 0;
		if (0 < num)
		{
			while (!(array1[num2] != array2[num2]))
			{
				num2++;
				if (num2 >= array1.Length)
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsControlPressed()
	{
		return (Control.ModifierKeys & Keys.Control) == Keys.Control;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsCtrlPressed()
	{
		return (Control.ModifierKeys & Keys.Control) == Keys.Control;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsFileExist(string FileName)
	{
		int num = ((IsValidPath(FileName) && File.Exists(FileName)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsFileExist(string FileName, [MarshalAs(UnmanagedType.U1)] bool bCheckFileEmptyTrue)
	{
		int num = ((IsValidPath(FileName) && File.Exists(FileName) && new FileInfo(FileName).Length > 0) ? 1 : 0);
		return (byte)num != 0;
	}

	public static bool IsFlagExist(int flags, int flag)
	{
		return (flags & flag) == flag;
	}

	public static bool IsFlagExist(ulong flags, ulong flag)
	{
		return (flags & flag) == flag;
	}

	public static bool IsFlagExistP(int flags, int flag)
	{
		return (flags & flag) != 0;
	}

	public static bool IsFlagExistP(ulong flags, ulong flag)
	{
		return (flags & flag) != 0;
	}

	public static bool IsFlagExistP(ulong flags, int flag)
	{
		return (flags & (ulong)flag) != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsFlagsExists(ulong mask, ulong flags)
	{
		if (mask != 0)
		{
			List<ulong> list = new List<ulong>();
			int num = 63;
			do
			{
				ulong num2 = (ulong)num;
				ulong num3 = num2;
				ulong num4;
				if (num3 == 0)
				{
					num4 = 1uL;
				}
				else
				{
					ulong num5 = 2uL;
					int num6 = 1;
					if (1 < num3)
					{
						do
						{
							num5 *= 2;
							num6++;
						}
						while ((long)num6 < (long)num3);
					}
					num4 = num5;
				}
				if (flags / num4 != 0)
				{
					ulong num7 = num2;
					ulong item;
					if (num7 == 0)
					{
						item = 1uL;
					}
					else
					{
						ulong num8 = 2uL;
						int num9 = 1;
						if (1 < num7)
						{
							do
							{
								num8 *= 2;
								num9++;
							}
							while ((long)num9 < (long)num7);
						}
						item = num8;
					}
					list.Add(item);
					ulong num10 = num2;
					ulong num11;
					if (num10 == 0)
					{
						num11 = 1uL;
					}
					else
					{
						ulong num12 = 2uL;
						int num13 = 1;
						if (1 < num10)
						{
							do
							{
								num12 *= 2;
								num13++;
							}
							while ((long)num13 < (long)num10);
						}
						num11 = num12;
					}
					flags %= num11;
				}
				num--;
			}
			while (num >= 0);
			int num14 = 0;
			if (0 < list.Count)
			{
				while (IsFlagExist(mask, list[num14]))
				{
					num14++;
					if (num14 >= list.Count)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}
		if (flags == 0)
		{
			return false;
		}
		return false;
	}

	public static bool IsOneBit(ulong value)
	{
		return value != 0L && (value & (value - 1)) == 0;
	}

	public static bool IsPointOnPlane(int x1, int x2, int y1, int y2, int x, int y)
	{
		int num = ((x - x1 > -20 && x2 - x > -20) ? 1 : 0);
		bool flag = (byte)num != 0;
		int num2 = ((y - y1 > -20 && y2 - y > -20) ? 1 : 0);
		int num3 = ((flag && (byte)num2 != 0) ? 1 : 0);
		return (byte)num3 != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsRegex(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return false;
		}
		int num = ((s[0] == '^' || s.Contains("$") || s.Contains(".*") || s.Contains("\\")) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsShiftPressed()
	{
		return (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsSpecialLongChar(string c)
	{
		int num = 14;
		if (14 < CHARS.SpecialChars.Length)
		{
			while (!(CHARS.SpecialChars[num] == c))
			{
				num++;
				if (num >= CHARS.SpecialChars.Length)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsValidPath(string path)
	{
		int num = ((!string.IsNullOrWhiteSpace(path) && path.IndexOfAny(Path.GetInvalidPathChars()) == -1) ? 1 : 0);
		return (byte)num != 0;
	}

	public static ITEMDATA ITEMDATA()
	{
		return default(ITEMDATA);
	}

	public static ITEMDATA ITEMDATA(object param)
	{
		return default(ITEMDATA);
	}

	public unsafe static ITEMDATA ITEMDATA(ITEMDATA* itemPtr)
	{
		return default(ITEMDATA);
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

	public static void KeepOnlyUniqueValues(ref vITEMPOS[] arr)
	{
		vITEMPOS[] array = arr;
		if (array == null)
		{
			return;
		}
		int num = array.Length;
		if (num == 0)
		{
			return;
		}
		List<vITEMPOS> list = new List<vITEMPOS>(num);
		vITEMPOS[] array2 = arr;
		int num2 = 0;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				vITEMPOS item = array2[num2];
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

	public static Cursor LoadCursorFromAniFile(string CursorFN)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(CursorFN) || !File.Exists(CursorFN))
			{
				return Cursors.Default;
			}
			IntPtr intPtr = LoadCursorFromFileW(CursorFN);
			if (intPtr != IntPtr.Zero)
			{
				return new Cursor(intPtr);
			}
			return new Cursor(CursorFN);
		}
		catch
		{
			return Cursors.Default;
		}
	}

	public static Cursor LoadFWCursor()
	{
		string text = "\\Pictures\\FWCursor1.ani";
		return LoadCursorFromAniFile(Application.StartupPath + text);
	}

	public static Cursor LoadPWCursor()
	{
		string text = "\\Pictures\\PWCursor1.ani";
		return LoadCursorFromAniFile(Application.StartupPath + text);
	}

	public unsafe static byte[] MapDecrypt(byte[] input, byte[] key)
	{
		int num = input.Length;
		int num2 = key.Length;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		Marshal.Copy(input, 0, intPtr, num);
		IntPtr intPtr2 = Marshal.AllocHGlobal(num2);
		Marshal.Copy(key, 0, intPtr2, num2);
		try
		{
			byte* ptr = default(byte*);
			MapDecrypt((byte*)(void*)intPtr, &ptr, num, (byte*)(void*)intPtr2, num2);
			byte[] array = new byte[num];
			Marshal.Copy((IntPtr)ptr, array, 0, num);
			Marshal.FreeHGlobal((IntPtr)ptr);
			return array;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			Marshal.FreeHGlobal(intPtr2);
		}
	}

	public unsafe static byte[] MapEncrypt(byte[] input, byte[] key)
	{
		int num = input.Length;
		int num2 = key.Length;
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		Marshal.Copy(input, 0, intPtr, num);
		IntPtr intPtr2 = Marshal.AllocHGlobal(num2);
		Marshal.Copy(key, 0, intPtr2, num2);
		try
		{
			byte* ptr = default(byte*);
			MapEncrypt((byte*)(void*)intPtr, &ptr, num, (byte*)(void*)intPtr2, num2, 1000);
			byte[] array = new byte[num];
			Marshal.Copy((IntPtr)ptr, array, 0, num);
			Marshal.FreeHGlobal((IntPtr)ptr);
			return array;
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
			Marshal.FreeHGlobal(intPtr2);
		}
	}

	public unsafe static byte[] MPPCCompress(byte[] src)
	{
		uint num = (uint)src.Length;
		byte* ptr = (byte*)(void*)calloc(num, 1u);
		IntPtr destination = (IntPtr)ptr;
		Marshal.Copy(src, 0, destination, (int)num);
		int num2 = (int)GNET__mppc__compressBound(num);
		byte* ptr2 = (byte*)(void*)calloc((uint)num2, 1u);
		if (((num <= 8192) ? GNET__mppc__compress(ptr2, &num2, ptr, (int)num) : GNET__mppc__compress2(ptr2, &num2, ptr, (int)num)) == -1)
		{
			throw new ApplicationException("MPPC Compression error!");
		}
		byte[] array = new byte[num2];
		Marshal.Copy((IntPtr)ptr2, array, 0, num2);
		free((IntPtr)ptr2);
		free((IntPtr)ptr);
		return array;
	}

	public unsafe static byte[] MPPCDecompress(byte[] src, int* dest_len)
	{
		uint num = (uint)src.Length;
		byte* ptr = (byte*)(void*)calloc(num, 1u);
		IntPtr destination = (IntPtr)ptr;
		Marshal.Copy(src, 0, destination, (int)num);
		byte* ptr2 = (byte*)(void*)calloc((uint)(*dest_len), 1u);
		if (((*dest_len <= 8192) ? GNET__mppc__uncompress(ptr2, dest_len, ptr, (int)num) : GNET__mppc__uncompress2(ptr2, dest_len, ptr, (int)num)) == -1)
		{
			throw new ApplicationException("MPPC Decompression error!\r\nBad data!");
		}
		byte[] array = new byte[*dest_len];
		Marshal.Copy((IntPtr)ptr2, array, 0, *dest_len);
		free((IntPtr)ptr2);
		free((IntPtr)ptr);
		return array;
	}

	public static void OrderConfig(string source_config, string dest_config, string sListOrderPath, GAMES Game, short version)
	{
		eListCollection eListCollection2 = new eListCollection(Game);
		StreamReader sr = new StreamReader(source_config);
		eListCollection2.LoadConfig(sr, null, null, null, null, bSetMainFieldsTypes: false);
		eListCollection eListCollection3 = new eListCollection(Game);
		StreamReader sr2 = new StreamReader(source_config);
		eListCollection3.LoadConfig(sr2, null, null, null, null, bSetMainFieldsTypes: false);
		StreamReader streamReader = File.OpenText(sListOrderPath);
		bool flag = false;
		int num = 0;
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				string[] array = text.Split(':');
				string text2 = array[0];
				int num2 = eListCollection2.get_LI(text2);
				if (num2 == -1)
				{
					if (!flag)
					{
						string text3 = "\n(shown once)";
						MessageBox.Show("List not found: " + text2 + text3, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						flag = true;
					}
				}
				else
				{
					if (array.Length > 1)
					{
						string text4 = array[1];
						if (global::RSGlobal.RSGlobal.IsNumber(text4))
						{
							eListCollection2.Lists[num2].sAutoOffset = "AUTO";
						}
						else
						{
							eListCollection2.Lists[num2].listOffsetData = new byte[global::RSGlobal.RSGlobal.UIntParseFast(text4)];
						}
					}
					else if (Game == GAMES.PW)
					{
						eListCollection2.Lists[num2].listOffsetData = new byte[0];
					}
					eListCollection3.Lists[num] = eListCollection2.Lists[num2];
					num++;
				}
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		if (num != eListCollection2.ListCount)
		{
			int num3 = 0;
			if (eListCollection2.Lists.Length != 0)
			{
				do
				{
					int num4 = 0;
					if (0 >= num)
					{
						goto IL_0226;
					}
					while (true)
					{
						eList eList2 = eListCollection2.Lists[num3];
						if (eListCollection3.Lists[num4].uListName == eList2.uListName)
						{
							break;
						}
						num4++;
						if (num4 >= num)
						{
							goto IL_0226;
						}
					}
					goto IL_0205;
					IL_0205:
					num3++;
					continue;
					IL_0226:
					eList eList3 = eListCollection2.Lists[num3];
					MessageBox.Show("Unable to find sheet: " + eList3.uListName, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					goto IL_0205;
				}
				while (num3 < eListCollection2.Lists.Length);
			}
			string text5 = "\nMost likely the list is out of date.";
			MessageBox.Show("Not all sheets could be found in " + sListOrderPath + text5, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		streamReader.Close();
		int conversationListIndex = ((Game != GAMES.PW || version >= 191) ? 999 : 58);
		eListCollection3.ConversationListIndex = conversationListIndex;
	}

	public static int pow(int a, int b)
	{
		return (int)Math.Pow(a, b);
	}

	public static Time ReadStruct(BinaryReader br)
	{
		int count = Marshal.SizeOf(typeof(Time));
		ValueType valueType = GCHandle.Alloc(br.ReadBytes(count), GCHandleType.Pinned);
		Time result = (Time)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(Time));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static PCK_PROTECTION_SETTINGS ReadStruct(byte[] bytes)
	{
		ValueType valueType = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		PCK_PROTECTION_SETTINGS result = (PCK_PROTECTION_SETTINGS)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(PCK_PROTECTION_SETTINGS));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static ExportInfo ReadStructExport(BinaryReader br)
	{
		int count = Marshal.SizeOf(typeof(ExportInfo));
		ValueType valueType = GCHandle.Alloc(br.ReadBytes(count), GCHandleType.Pinned);
		ExportInfo result = (ExportInfo)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(ExportInfo));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static NPCGENFILERES ReadStructNpcFileRes(BinaryReader br)
	{
		int count = Marshal.SizeOf(typeof(NPCGENFILERES));
		ValueType valueType = GCHandle.Alloc(br.ReadBytes(count), GCHandleType.Pinned);
		NPCGENFILERES result = (NPCGENFILERES)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(NPCGENFILERES));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static NPCGENFILEAIGEN ReadStructNpcGenAiGen(BinaryReader br)
	{
		int count = Marshal.SizeOf(typeof(NPCGENFILEAIGEN));
		ValueType valueType = GCHandle.Alloc(br.ReadBytes(count), GCHandleType.Pinned);
		NPCGENFILEAIGEN result = (NPCGENFILEAIGEN)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(NPCGENFILEAIGEN));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static PCK.PCK_STRUCT.PCK_METADATA ReadStructPckMetaData(byte[] bytes)
	{
		ValueType valueType = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		PCK.PCK_STRUCT.PCK_METADATA result = (PCK.PCK_STRUCT.PCK_METADATA)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(PCK.PCK_STRUCT.PCK_METADATA));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static PCK.PCK_FILE_TABLE_ENTRY ReadStructPckTable(byte[] bytes)
	{
		ValueType valueType = GCHandle.Alloc(bytes, GCHandleType.Pinned);
		PCK.PCK_FILE_TABLE_ENTRY result = (PCK.PCK_FILE_TABLE_ENTRY)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(PCK.PCK_FILE_TABLE_ENTRY));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static SALE_OPTION ReadStructSaleOption(BinaryReader br)
	{
		int count = Marshal.SizeOf(typeof(SALE_OPTION));
		ValueType valueType = GCHandle.Alloc(br.ReadBytes(count), GCHandleType.Pinned);
		SALE_OPTION result = (SALE_OPTION)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(SALE_OPTION));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static SKI.SKI_METADATA ReadStructSki(BinaryReader br)
	{
		int count = Marshal.SizeOf(typeof(SKI.SKI_METADATA));
		ValueType valueType = GCHandle.Alloc(br.ReadBytes(count), GCHandleType.Pinned);
		SKI.SKI_METADATA result = (SKI.SKI_METADATA)Marshal.PtrToStructure(((GCHandle)(object)valueType).AddrOfPinnedObject(), typeof(SKI.SKI_METADATA));
		((GCHandle)(object)valueType).Free();
		return result;
	}

	public static void RemoveArrayElement(ref PCK.PCK_FILE_TABLE_ENTRY[] Arr, int Index)
	{
		PCK.PCK_FILE_TABLE_ENTRY[] array = Arr;
		PCK.PCK_FILE_TABLE_ENTRY[] array2 = new PCK.PCK_FILE_TABLE_ENTRY[array.Length - 1];
		Array.Copy(array, 0, array2, 0, Index);
		PCK.PCK_FILE_TABLE_ENTRY[] array3 = Arr;
		Array.Copy(array3, Index + 1, array2, Index, array3.Length - Index - 1);
		Arr = array2;
	}

	public static T[] RemoveArrayElement<T>(T[] array, int index)
	{
		if (array == null || index < 0 || index >= array.Length)
		{
			return array;
		}
		T[] array2 = new T[array.Length - 1];
		if (index > 0)
		{
			Array.Copy(array, 0, array2, 0, index);
		}
		if (index < array.Length - 1)
		{
			Array.Copy(array, index + 1, array2, index, array.Length - index - 1);
		}
		return array2;
	}

	public static void RemoveArrayElement(ref vITEMPOS[] Arr, int Index)
	{
		vITEMPOS[] array = Arr;
		vITEMPOS[] array2 = new vITEMPOS[array.Length - 1];
		Array.Copy(array, 0, array2, 0, Index);
		vITEMPOS[] array3 = Arr;
		Array.Copy(array3, Index + 1, array2, Index, array3.Length - Index - 1);
		Arr = array2;
	}

	public static void RemoveArrayLastElement(ref string[] Arr)
	{
		string[] array = Arr;
		int num = array.Length - 1;
		int num2 = num;
		string[] array2 = new string[num];
		Array.Copy(array, 0, array2, 0, num2);
		string[] array3 = Arr;
		Array.Copy(array3, num2 + 1, array2, num2, array3.Length - num2 - 1);
		Arr = array2;
	}

	public static string ReplaceIgnoreCase(string str, string search, string replacement)
	{
		string newValue = "$$";
		string oldValue = "$";
		return Regex.Replace(str, Regex.Escape(search), replacement.Replace(oldValue, newValue), RegexOptions.IgnoreCase);
	}

	[DllImport("user32.dll")]
	public static extern IntPtr SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern IntPtr SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("user32.dll")]
	public static extern IntPtr SetWindowLongA(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

	[DllImport("user32.dll")]
	public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll")]
	public static extern int SetWindowTextW(IntPtr hWnd, string lpString);

	public static void ShowHandledException(Exception e, string message)
	{
		string key = "message";
		e.Data.Add(key, message);
		MessageBox.Show(e.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	public static void ShowHandledException(Exception e)
	{
		MessageBox.Show(e.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	[DllImport("user32.dll")]
	public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	public static void Static3()
	{
	}

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode, EntryPoint = "StrCmpLogicalW", ExactSpelling = true)]
	public static extern int StrCmpLogical(string x, string y);

	public static int String2Int32(string Value)
	{
		int result = 0;
		int.TryParse(Value, out result);
		return result;
	}

	public static DateTime Timestamp2DateTime(uint timestamp)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, 0).AddSeconds(timestamp);
	}

	public static byte[] ToBytesA(string s, int length)
	{
		byte[] array = new byte[length];
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		int num = bytes.Length;
		length = ((num < length) ? num : length);
		Array.Copy(bytes, array, length);
		return array;
	}

	public static byte[] ToBytesW(string s, int length)
	{
		length <<= 1;
		byte[] array = new byte[length];
		byte[] bytes = Encoding.Unicode.GetBytes(s);
		int num = bytes.Length;
		length = ((num < length) ? num : length);
		Array.Copy(bytes, array, length);
		return array;
	}

	public static decimal ToDecimalSafe(float value)
	{
		if (float.IsNaN(value) || float.IsInfinity(value))
		{
			return 0m;
		}
		if ((double)value < -7.922816251426434E+28)
		{
			return decimal.MinValue;
		}
		if ((double)value > 7.922816251426434E+28)
		{
			return decimal.MaxValue;
		}
		return new decimal(value);
	}

	public static decimal ToDecimalSafe(double value)
	{
		if (double.IsNaN(value) || double.IsInfinity(value))
		{
			return 0m;
		}
		if (value < -7.922816251426434E+28)
		{
			return decimal.MinValue;
		}
		if (value > 7.922816251426434E+28)
		{
			return decimal.MaxValue;
		}
		return new decimal(value);
	}

	public static string ToStringGBK(byte[] bytes)
	{
		string text = Encoding.GetEncoding("GBK").GetString(bytes);
		int num = text.IndexOf('\0');
		return (num >= 0) ? text.Substring(0, num) : text;
	}

	public static string ToStringW(byte[] bytes)
	{
		string text = Encoding.Unicode.GetString(bytes);
		int num = text.IndexOf('\0');
		return (num >= 0) ? text.Substring(0, num) : text;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool TryParseUIntFast(string value, ref uint result)
	{
		if (value != null && value.Length != 0)
		{
			char[] array = value.ToCharArray();
			int num = 0;
			if (array.Length != 0)
			{
				do
				{
					char c = array[num];
					if ((ushort)(c + 65488) > 9)
					{
						return false;
					}
					result = c + result * 10 - 48;
					num++;
				}
				while (num < array.Length);
				return true;
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool TryParseUIntFastAsInt(string value, ref int result)
	{
		if (value != null && value.Length != 0)
		{
			char[] array = value.ToCharArray();
			int num = 0;
			if (array.Length != 0)
			{
				do
				{
					char c = array[num];
					if ((ushort)(c + 65488) > 9)
					{
						return false;
					}
					result = c + result * 10 - 48;
					num++;
				}
				while (num < array.Length);
				return true;
			}
			return true;
		}
		return false;
	}

	public static ulong UInt64ParseFast(string value)
	{
		if (value == null)
		{
			return 0uL;
		}
		ulong num = 0uL;
		int length = value.Length;
		int num2 = 0;
		if (0 < length)
		{
			do
			{
				num = (ulong)(value[num2] - 48) + num * 10;
				num2++;
			}
			while (num2 < length);
		}
		return num;
	}

	public static IntPtr WindowFromPoint(tagPOINT point)
	{
		return WindowFromPoint_Internal(point);
	}

	public static string WithCapitalLetter(string input)
	{
		if (string.IsNullOrWhiteSpace(input))
		{
			return "";
		}
		return input.Substring(0, 1).ToUpper() + input.Substring(1).ToLowerInvariant();
	}

	[DllImport("MPPCLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
	internal unsafe static extern int GNET__mppc__compress(byte* dest, int* destLen, byte* source, int sourceLen);

	[DllImport("MPPCLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
	internal unsafe static extern int GNET__mppc__compress2(byte* dest, int* destLen, byte* source, int sourceLen);

	[DllImport("MPPCLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
	internal unsafe static extern int GNET__mppc__uncompress(byte* dest, int* destLen, byte* source, int sourceLen);

	[DllImport("MPPCLibrary.dll", CallingConvention = CallingConvention.Cdecl)]
	internal unsafe static extern int GNET__mppc__uncompress2(byte* dest, int* destLen, byte* source, int sourceLen);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern IntPtr LoadCursorFromFileW(string lpFileName);

	internal unsafe static char* RegHardwareIDW()
	{
		string text = Environment.MachineName + "-" + Environment.UserName;
		byte[] bytes = Encoding.Unicode.GetBytes(text + "\0");
		char* ptr = (char*)(void*)Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, (IntPtr)ptr, bytes.Length);
		return ptr;
	}

	[DllImport("user32.dll", EntryPoint = "GetCursorPos")]
	private static extern bool GetCursorPos_Win32(out POINT lpPoint);

	private unsafe static void MapDecrypt(byte* ptr, byte** v, int num, byte* ptr2, int num2)
	{
		*v = (byte*)(void*)Marshal.AllocHGlobal(num);
		for (int i = 0; i < num; i++)
		{
			(*v)[i] = (byte)(ptr[i] ^ ptr2[i % num2] ^ 0xE8);
		}
	}

	private unsafe static void MapEncrypt(byte* ptr, byte** v1, int num, byte* ptr2, int num2, int v2)
	{
		*v1 = (byte*)(void*)Marshal.AllocHGlobal(num);
		for (int i = 0; i < num; i++)
		{
			(*v1)[i] = (byte)(ptr[i] ^ ptr2[i % num2] ^ (v2 & 0xFF));
		}
	}

	[DllImport("user32.dll", EntryPoint = "WindowFromPoint")]
	private static extern IntPtr WindowFromPoint_Internal(tagPOINT Point);
}
