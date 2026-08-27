using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using sTASKedit;
using tasks;
using UdE;
using WinApi;

public class CommonStorage
{
	public static RSCrypt SecretEncoder = new RSCrypt(bGenerateKey: true);

	public static RSCrypt SecretDecoder = new RSCrypt(bGenerateKey: false);

	public static LICENSE_INFO License;

	public static SettingsClass DefaultProfile;

	public static SettingsClass Profile;

	public static TextStorage Texts;

	public static int LangIndex;

	public static Cursor PWCursor1;

	public static ParamsClass Params;

	public static ADDITIONAL_PARAMS AParams;

	public static COMMAND_LINE_FLAGS CmdFlags = default(COMMAND_LINE_FLAGS);

	public static string CmdLine;

	public static ITEMPOS CurrentItemPos;

	public static int[] SelectedElItems;

	public static List<vITEMPOS> SelectedElItemsSmart;

	public bool IsElementsBusy = false;

	public short elVersion;

	// Referência compartilhada do elements.data já carregado pela janela principal.
	// O Task Editor usa a mesma coleção em memória, evitando uma segunda leitura do
	// arquivo e o aumento expressivo de memória que isso causaria.
	public eListCollection SharedElements;

	// Ponto único de consulta para editores abertos por menus, atalhos ou referências.
	// Não é uma segunda cópia do Elements: guarda somente a mesma referência que já
	// pertence à janela principal. SetElements(null) também a limpa ao fechar o perfil.
	public static eListCollection CurrentSharedElements { get; private set; }

	public void SetSharedElements(eListCollection elements)
	{
		SharedElements = elements;
		CurrentSharedElements = elements;
	}

	private eListCollection ResolveSharedElements()
	{
		return SharedElements ?? CurrentSharedElements;
	}

	public static object oData;

	public static string sData;

	public static bool bData;

	public static int iData;

	public string[] Shortcuts;

	public static int[] iarr1;

	public static int[] iarr2;

	public static string[] sarr1;

	public Form MainWindowForm;

	public static RSWindow TasksWindow_apfilipp = new RSWindow("", "TaskEditor ver. ");

	public static RSWindow TasksWindow_JoLan = new RSWindow("TPerfectQuestEditMain", null);

	public static RSWindow TasksWindow_Rey = new RSWindow("", "sTASKedit  ");

	public static FolderBrowserDialog folderBrowserDialog;

	public static string UpdateFN
	{
		get
		{
			string text = "\\RAE_update.exe";
			return Application.StartupPath + text;
		}
	}

	public CommonStorage(string[] args)
	{
		string text = "\\Default.raeprofile";
		if (File.Exists(Application.StartupPath + text) && !File.Exists(SettingsClass.DefaultFileName))
		{
			string text2 = "\\Default.raeprofile";
			File.Move(Application.StartupPath + text2, SettingsClass.DefaultFileName);
		}
		DefaultProfile = new SettingsClass(null);
		string settingName = "LastProfilePath";
		string text3 = DefaultProfile.GetSetting(settingName);
		string text4 = "\\Default.raeprofile";
		if (text3 == Application.StartupPath + text4)
		{
			text3 = SettingsClass.DefaultFileName;
		}
		if (!string.IsNullOrEmpty(text3) && File.Exists(text3))
		{
			Profile = new SettingsClass(text3);
		}
		else
		{
			Profile = DefaultProfile;
		}
		CmdFlags.LangIndex = -1;
		ParseCmdLine(args);
		if (CmdFlags.raeProject)
		{
			Profile = new SettingsClass(CmdFlags.profileFN);
		}
		string twoLetterISOLanguageName = CultureInfo.InstalledUICulture.TwoLetterISOLanguageName;
		int num = ((twoLetterISOLanguageName == "ru" || twoLetterISOLanguageName == "uk") ? 0 : ((twoLetterISOLanguageName == "zh") ? 2 : ((twoLetterISOLanguageName == "pt") ? 3 : 1)));
		string settingName2 = "Language";
		LangIndex = DefaultProfile.GetSetting(settingName2, num, int.MinValue, int.MaxValue);
		int langIndex = CmdFlags.LangIndex;
		if (langIndex > -1)
		{
			LangIndex = langIndex;
		}
		Texts = new TextStorage(LangIndex);
		TextStorage.TEXTS = Texts;
		LCategory.Texts = Texts;
		LDisplayName.Texts = Texts;
		LDescription.Texts = Texts;
		Params = new ParamsClass();
		string settingName3 = "TasksEditor";
		string section = "OutEditorsPath";
		string setting = Profile.GetSetting(section, settingName3, "");
		Params.OutEditorsPath.TasksEditor = setting;
		string settingName4 = "NPCGenEditor";
		string section2 = "OutEditorsPath";
		string setting2 = Profile.GetSetting(section2, settingName4, "");
		Params.OutEditorsPath.NPCGenEditor = setting2;
		PWCursor1 = RAE.RSGlobal.LoadPWCursor();
		bData = false;
		License = new LICENSE_INFO(bFastCheck: true);
		GC.KeepAlive(this);
	}

	public void ParseCmdLine(string[] args)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		if (args == null || args.Length == 0)
		{
			return;
		}
		CmdLine = string.Join("", args);
		if (File.Exists(CmdLine))
		{
			CmdFlags.FN = CmdLine;
		}
		CmdFlags.bRestarted = GetParam(args, "-restarted");
		CmdFlags.bSecondCopy = GetParam(args, "-second");
		CmdFlags.bCrashed = GetParam(args, "-crashed");
		CmdFlags.bInstalled = GetParam(args, "-installed");
		CmdFlags.bTrial = GetParam(args, "-trial");
		CmdFlags.Elements = GetParam(args, "-elements", ref CmdFlags.elementsFN);
		CmdFlags.GShop = GetParam(args, "-gshop", ref CmdFlags.gshopFN);
		CmdFlags.NpcGen = GetParam(args, "-npcgen", ref CmdFlags.npcgenFN);
		CmdFlags.Domain2 = GetParam(args, "-domain2", ref CmdFlags.domain2FN);
		CmdFlags.Tasks = GetParam(args, "-tasks", ref CmdFlags.tasksFN);
		CmdFlags.AI = GetParam(args, "-aipolicy", ref CmdFlags.aipolicyFN);
		CmdFlags.raeProject = GetParam(args, "-project", ref CmdFlags.profileFN);
		CmdFlags.ImportItems = GetParam(args, "-import", ref CmdFlags.importFN);
		GetParam(args, "-list", ref CmdFlags.ListName);
		string sParam = "-itemindex";
		text3 = null;
		if (GetParam(args, sParam, ref text3) && global::RSGlobal.RSGlobal.IsUIntFast(text3))
		{
			CmdFlags.ItemIndex = global::RSGlobal.RSGlobal.UIntParseFast(text3);
			GC.KeepAlive(this);
		}
		string sParam2 = "-item";
		text2 = null;
		if (GetParam(args, sParam2, ref text2) && global::RSGlobal.RSGlobal.IsUIntFast(text2))
		{
			CmdFlags.ItemId = global::RSGlobal.RSGlobal.UIntParseFast(text2);
			GC.KeepAlive(this);
		}
		CmdFlags.Api = GetParam(args, "-api");
		CmdFlags.Minimized = GetParam(args, "-minimized");
		CmdFlags.Hidden = GetParam(args, "-hidden");
		CmdFlags.ExportToTable = GetParam(args, "-exporttotable");
		CmdFlags.PCKProtection = GetParam(args, "-pck", ref CmdFlags.pckFN);
		CmdFlags.ProtectPCK = GetParam(args, "-ppck", ref CmdFlags.pckFN);
		CmdFlags.UnprotectPCK = GetParam(args, "-upck", ref CmdFlags.pckFN);
		CmdFlags.ProtectCPK = GetParam(args, "-pcpk", ref CmdFlags.cpkFN);
		CmdFlags.UnprotectCPK = GetParam(args, "-ucpk", ref CmdFlags.cpkFN);
		text = null;
		if (GetParam(args, "-owner", ref text) && global::RSGlobal.RSGlobal.IsUIntFast(text))
		{
			IntPtr ownerHandle = (IntPtr)global::RSGlobal.RSGlobal.UIntParseFast(text);
			CmdFlags.OwnerHandle = ownerHandle;
		}
		if (GetParam(args, "-lang", ref text))
		{
			string text4 = "russian";
			if (text.ToLowerInvariant() == text4)
			{
				CmdFlags.LangIndex = 0;
			}
			else
			{
				CmdFlags.LangIndex = 1;
			}
		}
		ref string fN = ref CmdFlags.FN;
		string text5 = fN;
		if (text5 != null)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text5);
			if (!fN.EndsWith(".rae") && !fN.EndsWith(".raeprofile") && !fN.EndsWith(".udeprofile"))
			{
				if (!fN.EndsWith(".ski") && !fN.EndsWith(".ecm"))
				{
					if (!fN.EndsWith(".aeitems") && !fN.EndsWith(".udeitems") && !fN.EndsWith(".raedata"))
					{
						if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "elements"))
						{
							CmdFlags.elementsFN = fN;
							CmdFlags.Elements = true;
						}
						else if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "gshop"))
						{
							CmdFlags.gshopFN = fN;
							CmdFlags.GShop = true;
						}
						else if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "domain2"))
						{
							CmdFlags.domain2FN = fN;
							CmdFlags.Domain2 = true;
						}
						else if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "npcgen"))
						{
							CmdFlags.npcgenFN = fN;
							CmdFlags.NpcGen = true;
						}
						else if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "tasks"))
						{
							CmdFlags.tasksFN = fN;
							CmdFlags.Tasks = true;
						}
						else if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "aipolicy"))
						{
							CmdFlags.aipolicyFN = fN;
							CmdFlags.AI = true;
						}
						else if (RAE.RSGlobal.ContainsIgnoreCase(fileNameWithoutExtension, "path"))
						{
							CmdFlags.pathFN = fN;
							CmdFlags.PathData = true;
						}
						else
						{
							CmdFlags.elementsFN = fN;
							CmdFlags.Elements = true;
						}
					}
					else
					{
						CmdFlags.importFN = fN;
					}
				}
				else
				{
					CmdFlags.SkiOrEcmFN = fN;
				}
			}
			else
			{
				CmdFlags.profileFN = fN;
				CmdFlags.raeProject = true;
			}
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetParam(string[] args, string sParam, ref string ref_String)
	{
		bool result = false;
		if (args != null && args.Length != 0 && Array.IndexOf(args, sParam) > -1)
		{
			result = true;
			int num = Array.IndexOf(args, sParam) + 1;
			if (num < (nint)args.LongLength && !args[num].StartsWith("-"))
			{
				ref_String = args[num];
			}
		}
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetParam(string[] args, string sParam, ref int ref_int)
	{
		string ref_String = null;
		if (GetParam(args, sParam, ref ref_String) && global::RSGlobal.RSGlobal.IsUIntFast(ref_String))
		{
			ref_int = global::RSGlobal.RSGlobal.UIntParseFast(ref_String);
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool GetParam(string[] args, string sParam)
	{
		byte b = (byte)((args != null && args.Length != 0 && Array.IndexOf(args, sParam) > -1) ? 1 : 0);
		GC.KeepAlive(this);
		return b != 0;
	}

	public void SetLanguage(int LangIndex)
	{
		CommonStorage.LangIndex = LangIndex;
		Texts.SetLanguage(LangIndex);
		GC.KeepAlive(this);
	}

	public void ResetBuffer()
	{
		oData = null;
		sData = null;
		bData = false;
		iarr1 = null;
		iarr2 = null;
		sarr1 = null;
		iData = 0;
	}

	public string CreateBackup(string FileName, string dir)
	{
		string[] array = null;
		if (!File.Exists(FileName))
		{
			GC.KeepAlive(this);
			return null;
		}
		if (Params.MaxBackupsCount >= 1 && File.Exists(FileName))
		{
			string fileBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(FileName);
			if (string.IsNullOrWhiteSpace(dir))
			{
				dir = Path.GetDirectoryName(FileName);
			}
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
			string text = "\\";
			dir = string.Concat(dir, string.Concat("\\backup_" + fileBaseName, text));
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
			bool flag = false;
			string archiveFN;
			if (Params.CompressBackups)
			{
				DateTime now = DateTime.Now;
				string text2 = ".7z";
				string text3 = "_";
				archiveFN = string.Concat(string.Concat(string.Concat(dir + now.ToString("dd.MM.yyyy_HH-mm-ss"), text3), fileBaseName), text2);
				try
				{
					flag = RSCompression.CompressFile(FileName, archiveFN);
				}
				catch (Exception)
				{
				}
			}
			DateTime now2 = DateTime.Now;
			string text4 = ".data";
			string text5 = "_";
			archiveFN = string.Concat(string.Concat(string.Concat(dir + now2.ToString("dd.MM.yyyy_HH-mm-ss"), text5), fileBaseName), text4);
			File.Copy(FileName, archiveFN, overwrite: true);
			array = Directory.GetFiles(dir, "*.data");
			string[] files = Directory.GetFiles(dir, "*.7z");
			int num = files.Length;
			if (num > 0)
			{
				int num2 = array.Length;
				Array.Resize(ref array, num + num2);
				Array.Copy(files, 0, array, num2, files.Length);
			}
			int num3 = array.Length;
			if (num3 > Params.MaxBackupsCount)
			{
				int num4 = 0;
				if (0 < num3)
				{
					do
					{
						ulong num5 = 0uL;
						int num6 = 0;
						int num7 = num4;
						if (num4 < num3)
						{
							do
							{
								string replacement = "$3$2$1$4$5$6";
								string pattern = "(\\d{2})\\.(\\d{2})\\.(\\d{4})_(\\d{2})-(\\d{2})-(\\d{2})";
								string text6 = Regex.Replace(global::RSGlobal.RSGlobal.GetFileBaseName(array[num7]), pattern, replacement);
								ulong result = 0uL;
								if (text6.Length >= 14 && ulong.TryParse(text6.Substring(0, 14), out result))
								{
									if (num5 == 0)
									{
										num5 = result;
										num6 = num7;
									}
									else if (result > num5)
									{
										num5 = result;
										num6 = num7;
									}
								}
								else
								{
									array = global::RSGlobal.RSGlobal.RemoveArrayElement(array, num7);
								}
								num7++;
							}
							while (num7 < (nint)array.LongLength);
						}
						if (num4 != num6)
						{
							string text7 = array[num4];
							array[num4] = array[num6];
							array[num6] = text7;
						}
						num4++;
						num3 = array.Length;
					}
					while (num4 < num3);
				}
				int num8 = Params.MaxBackupsCount;
				if (num8 < (nint)array.LongLength)
				{
					do
					{
						File.Delete(array[num8]);
						num8++;
					}
					while (num8 < (nint)array.LongLength);
				}
			}
			GC.KeepAlive(this);
			return archiveFN;
		}
		GC.KeepAlive(this);
		return null;
	}

	public string CreateBackup(string FileName)
	{
		string result = CreateBackup(FileName, Path.GetDirectoryName(FileName));
		GC.KeepAlive(this);
		return result;
	}

	public static byte[] ValidateBytes(byte[] bytes)
	{
		byte[] input = SecretEncoder.EncryptBytes(bytes, bBase64: false);
		return SecretDecoder.DecryptBytes(input, bBase64: false);
	}

	public static byte[] ValidateValue(int value)
	{
		byte[] input = SecretEncoder.EncryptBytes(BitConverter.GetBytes(value), bBase64: false);
		return SecretDecoder.DecryptBytes(input, bBase64: false);
	}

	public static string NumberToString(int number, int str_index)
	{
		if (number > 0)
		{
			if (((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix) == "ru")
			{
				string text = Convert.ToString(number);
				string s = text.Substring(text.Length - 1);
				int result = 0;
				int.TryParse(s, out result);
				int num = result;
				if (text.Length >= 2)
				{
					string s2 = text.Substring(text.Length - 2);
					int result2 = 0;
					int.TryParse(s2, out result2);
					num = result2;
				}
				if (result != 0 && (num <= 9 || num >= 21) && (result < 5 || result > 9))
				{
					if (result == 1)
					{
						object[] vars = new object[1] { number };
						return TextStorage.TEXTS._GetText(str_index, 0, vars);
					}
					object[] vars2 = new object[1] { number };
					return TextStorage.TEXTS._GetText(str_index, 1, vars2);
				}
				object[] vars3 = new object[1] { number };
				return TextStorage.TEXTS._GetText(str_index, 2, vars3);
			}
			if (number == 1)
			{
				object[] vars4 = new object[1] { 1 };
				return TextStorage.TEXTS._GetText(str_index, 0, vars4);
			}
			object[] vars5 = new object[1] { number };
			return TextStorage.TEXTS._GetText(str_index, 1, vars5);
		}
		return "0";
	}

	public static string SecondsToString(uint time, [MarshalAs(UnmanagedType.U1)] bool bShowSeconds, [MarshalAs(UnmanagedType.U1)] bool bZeroIsNotForever)
	{
		if (time == 0)
		{
			return (!bZeroIsNotForever) ? TextStorage.TEXTS._GetText(170, 0, null) : "0";
		}
		uint num = time / 86400;
		time = (uint)((int)num * -86400) + time;
		uint num2 = time / 3600;
		time = (uint)((int)num2 * -3600) + time;
		uint num3 = time / 60;
		uint num4 = time - num3 * 60;
		if (num != 0 || num2 != 0)
		{
			bShowSeconds = false;
		}
		if (num3 < 2)
		{
			if (!bShowSeconds)
			{
				bShowSeconds = true;
			}
		}
		else if (!bShowSeconds && num4 > 30)
		{
			num3++;
		}
		string text = "";
		if (num != 0)
		{
			text = NumberToString((int)num, 227);
		}
		if (num2 != 0)
		{
			if (text != "")
			{
				text += " ";
			}
			text += NumberToString((int)num2, 228);
		}
		if (num3 != 0)
		{
			if (text != "")
			{
				text += " ";
			}
			text += NumberToString((int)num3, 229);
		}
		if (num4 != 0 && bShowSeconds)
		{
			if (text != "")
			{
				text += " ";
			}
			text += NumberToString((int)num4, 230);
		}
		return text;
	}

	public static string SecondsToString(uint time)
	{
		return SecondsToString(time, bShowSeconds: true, bZeroIsNotForever: false);
	}

	public static string SecondsToString(int time)
	{
		if (time < 0)
		{
			int num = time;
			return num.ToString();
		}
		return SecondsToString((uint)time, bShowSeconds: true, bZeroIsNotForever: true);
	}

	public static string Timestamp2String(uint timestamp, [MarshalAs(UnmanagedType.U1)] bool ShowSeconds)
	{
		DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(timestamp).ToLocalTime();
		if (!(Texts.Lang.Prefix == "ru"))
		{
			string text = ((!ShowSeconds) ? "" : (":" + dateTimeOffset.Second));
			return dateTimeOffset.ToString("g") + text;
		}
		string text2 = ((!ShowSeconds) ? "" : ":s");
		return dateTimeOffset.ToString("dd.MM.yyyy HH:mm" + text2);
	}

	public static string Date2String(DateTime date)
	{
		return (!(Texts.Lang.Prefix == "ru")) ? date.ToLocalTime().ToString("d") : date.ToLocalTime().ToString("dd.MM.yyyy");
	}

	public static uint StringToSeconds(string time)
	{
		try
		{
			time = time.ToLowerInvariant();
			time = time.Replace(" ", "");
			time = time.Replace(".", "");
			time = time.Replace(",", "");
			string[] texts = TextStorage.TEXTS.GetTexts(881);
			for (int i = 0; i < (nint)texts.LongLength; i++)
			{
				string oldValue = texts[i];
				time = time.Replace(oldValue, "month");
			}
			string[] texts2 = TextStorage.TEXTS.GetTexts(877);
			for (int j = 0; j < (nint)texts2.LongLength; j++)
			{
				string oldValue2 = texts2[j];
				time = time.Replace(oldValue2, "day");
			}
			string[] texts3 = TextStorage.TEXTS.GetTexts(878);
			for (int k = 0; k < (nint)texts3.LongLength; k++)
			{
				string oldValue3 = texts3[k];
				time = time.Replace(oldValue3, "hour");
			}
			string[] texts4 = TextStorage.TEXTS.GetTexts(879);
			for (int l = 0; l < (nint)texts4.LongLength; l++)
			{
				string oldValue4 = texts4[l];
				time = time.Replace(oldValue4, "min");
			}
			string[] texts5 = TextStorage.TEXTS.GetTexts(880);
			for (int m = 0; m < (nint)texts5.LongLength; m++)
			{
				string oldValue5 = texts5[m];
				time = time.Replace(oldValue5, "sec");
			}
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			text = global::RSGlobal.RSGlobal.RegEx_FilterValue(time, "(\\d+)month");
			text2 = global::RSGlobal.RSGlobal.RegEx_FilterValue(time, "(\\d+)day");
			text3 = global::RSGlobal.RSGlobal.RegEx_FilterValue(time, "(\\d+)hour");
			text4 = global::RSGlobal.RSGlobal.RegEx_FilterValue(time, "(\\d+)min");
			text5 = global::RSGlobal.RSGlobal.RegEx_FilterValue(time, "(\\d+)sec");
			if (text == "")
			{
				text = "0";
			}
			if (text2 == "")
			{
				text2 = "0";
			}
			if (text3 == "")
			{
				text3 = "0";
			}
			if (text4 == "")
			{
				text4 = "0";
			}
			if (text5 == "")
			{
				text5 = "0";
			}
			uint num = Convert.ToUInt32(text) * 30;
			uint num2 = (Convert.ToUInt32(text2) + num) * 24;
			uint num3 = (Convert.ToUInt32(text3) + num2) * 60;
			uint num4 = (Convert.ToUInt32(text4) + num3) * 60;
			return Convert.ToUInt32(text5) + num4;
		}
		catch (Exception)
		{
		}
		return 0u;
	}

	public static string GetPieces(int val)
	{
		object[] array = new object[1];
		int num = val;
		array[0] = num.ToString("N0");
		int index = ((val > 1) ? 1 : 0);
		return TextStorage.TEXTS._GetText(713, index, array);
	}

	public static string PWColor2String(int color)
	{
		if (Texts.LangIndex == 0)
		{
			switch (color)
			{
			case 0:
				return "Not set";
			case 1:
				return "Blue";
			case 2:
				return "Gold";
			case 3:
				return "Purple";
			case 4:
				return "Orange";
			case 5:
				return "White";
			case 6:
				return "Gray";
			case 7:
				return "Green";
			case 8:
				return "Red";
			case 9:
				return "Azure";
			case 10:
				return "Magenta";
			}
		}
		else
		{
			switch (color)
			{
			case 0:
				return "Not set";
			case 1:
				return "Blue";
			case 2:
				return "Gold";
			case 3:
				return "Purple";
			case 4:
				return "Orange";
			case 5:
				return "White";
			case 6:
				return "Gray";
			case 7:
				return "Green";
			case 8:
				return "Red";
			case 9:
				return "Azure";
			case 10:
				return "Magenta";
			}
		}
		int num = color;
		return num.ToString();
	}

	public void GoToTask(int TaskID, ReferenceSubType ref_type)
	{
		MainEditor mainEditor = null;
		foreach (Form openForm in Application.OpenForms)
		{
			if (openForm is MainEditor mainEditor2)
			{
				mainEditor = mainEditor2;
				break;
			}
		}
		if (mainEditor != null)
		{
			if (!mainEditor.Visible)
			{
				mainEditor.Show();
			}
			mainEditor.WindowState = FormWindowState.Normal;
			EnsureTaskEditorIsOnScreen(mainEditor);
			mainEditor.BringToFront();
			mainEditor.Activate();
			mainEditor.TopMost = true;
			mainEditor.TopMost = false;
			SelectTaskInEditor(mainEditor, TaskID);
		}
		else
		{
			ShowTasksEditor(TaskID);
		}
	}

	public void ShowTasksEditor(int TaskID)
	{
		try
		{
			foreach (Form openForm in Application.OpenForms)
			{
				if (openForm is MainEditor mainEditor)
				{
					mainEditor.AttachElements(ResolveSharedElements());
					if (!mainEditor.Visible)
					{
						mainEditor.Show();
					}
					mainEditor.WindowState = FormWindowState.Normal;
					EnsureTaskEditorIsOnScreen(mainEditor);
					mainEditor.BringToFront();
					mainEditor.Activate();
					mainEditor.TopMost = true;
					mainEditor.TopMost = false;
					if (TaskID > 0)
					{
						SelectTaskInEditor(mainEditor, TaskID);
					}
					return;
				}
			}
			string tasksPath = Params.TasksPath;
			if (!string.IsNullOrEmpty(tasksPath) && File.Exists(tasksPath))
			{
				MainEditor mainEditor2 = new MainEditor(tasksPath, 0, TaskID);
				mainEditor2.AttachElements(ResolveSharedElements());
				mainEditor2.Show();
				mainEditor2.WindowState = FormWindowState.Normal;
				EnsureTaskEditorIsOnScreen(mainEditor2);
				mainEditor2.BringToFront();
				mainEditor2.Activate();
				if (TaskID > 0)
				{
					SelectTaskInEditor(mainEditor2, TaskID);
				}
			}
			else
			{
				object[] vars = new object[1] { tasksPath ?? "tasks.data" };
				TextStorage.TEXTS.ShowMessage(410, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Erro ao abrir o editor de tasks: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		GC.KeepAlive(this);
	}

	private void SelectTaskInEditor(MainEditor editor, int taskID)
	{
		try
		{
			if (editor.Controls.Find("treeView_tasks", searchAllChildren: true).FirstOrDefault() is TreeView treeView)
			{
				SelectTaskInTreeView(treeView, taskID);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void EnsureTaskEditorIsOnScreen(Form form)
	{
		Rectangle bounds = form.Bounds;
		bool visible = false;
		foreach (Screen screen in Screen.AllScreens)
		{
			if (screen.WorkingArea.IntersectsWith(bounds))
			{
				visible = true;
				break;
			}
		}
		if (!visible)
		{
			Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
			form.StartPosition = FormStartPosition.Manual;
			form.Location = new Point(
				workingArea.Left + Math.Max(0, (workingArea.Width - form.Width) / 2),
				workingArea.Top + Math.Max(0, (workingArea.Height - form.Height) / 2));
		}
	}

	private void SelectTaskInTreeView(TreeView treeView, int taskID)
	{
		foreach (TreeNode node in treeView.Nodes)
		{
			if (FindAndSelectTaskNode(node, taskID))
			{
				break;
			}
		}
	}

	private bool FindAndSelectTaskNode(TreeNode node, int taskID)
	{
		if (node.Tag is ATaskTempl aTaskTempl && aTaskTempl.ID == taskID)
		{
			node.TreeView.SelectedNode = node;
			node.EnsureVisible();
			return true;
		}
		foreach (TreeNode node2 in node.Nodes)
		{
			if (FindAndSelectTaskNode(node2, taskID))
			{
				return true;
			}
		}
		return false;
	}

	public int GetGamePricePW(int shop_price)
	{
		if (AParams.DisableShopPriceTaxCalculation)
		{
			GC.KeepAlive(this);
			return shop_price;
		}
		double num = shop_price;
		double num2 = num * 0.05;
		num2 = ((shop_price < 10) ? Math.Round(num2) : Math.Round(num2, MidpointRounding.AwayFromZero));
		double num3 = num + num2;
		if (num3 >= 100.0 && num3 < 1000.0)
		{
			num3 = Math.Ceiling(num3 * 0.1) * 10.0;
		}
		if (num3 >= 1000.0)
		{
			num3 = Math.Ceiling(num3 * 0.01) * 100.0;
		}
		int result;
		if (!(num3 < -2147483648.0) && !(num3 > 2147483647.0))
		{
			int num4 = Convert.ToInt32(num3);
			result = num4;
			if (num4 >= 0 && num4 != int.MaxValue)
			{
				goto IL_010b;
			}
		}
		result = 0;
		goto IL_010b;
		IL_010b:
		GC.KeepAlive(this);
		return result;
	}

	public int GetElementPricePW(int price)
	{
		if (AParams.DisableShopPriceTaxCalculation)
		{
			GC.KeepAlive(this);
			return price;
		}
		int result = (int)Math.Floor((double)price * (20.0 / 21.0));
		GC.KeepAlive(this);
		return result;
	}

	public static GlobalData.TASKELEMENTS_TYPE GetTaskElementType(ReferenceSubType RefSubType)
	{
		string name = Enum.GetName(typeof(ReferenceSubType), RefSubType);
		GlobalData.TASKELEMENTS_TYPE result = GlobalData.TASKELEMENTS_TYPE.TASKS_DELV_NPC;
		Enum.TryParse<GlobalData.TASKELEMENTS_TYPE>(name, ignoreCase: true, out result);
		return result;
	}

	private static double GetWindowsScaling()
	{
		IntPtr dC = global::RSGlobal.RSGlobal.GetDC(IntPtr.Zero);
		int deviceCaps = global::RSGlobal.RSGlobal.GetDeviceCaps(dC, 8);
		int deviceCaps2 = global::RSGlobal.RSGlobal.GetDeviceCaps(dC, 118);
		global::RSGlobal.RSGlobal.ReleaseDC(IntPtr.Zero, dC);
		return (double)deviceCaps2 / (double)deviceCaps;
	}

	public static double GetWindowsScaling(IntPtr windowHandle)
	{
		IntPtr hMonitor = global::RSGlobal.RSGlobal.MonitorFromWindow(windowHandle, 1u);
		MONITORINFO lpmi = new MONITORINFO
		{
			cbSize = 40u
		};
		if (global::RSGlobal.RSGlobal.GetMonitorInfoW(hMonitor, ref lpmi))
		{
			DEVMODE lpDevMode = default(DEVMODE);
			if (global::RSGlobal.RSGlobal.EnumDisplaySettingsW(null, uint.MaxValue, ref lpDevMode))
			{
				return (double)lpDevMode.dmPelsWidth / (double)(lpmi.rcMonitor.right - lpmi.rcMonitor.left);
			}
		}
		return GetWindowsScaling();
	}

	public static void GetWindowDisplayLogicalResolution(IntPtr windowHandle, ref int width, ref int height)
	{
		IntPtr hMonitor = global::RSGlobal.RSGlobal.MonitorFromWindow(windowHandle, 2u);
		MONITORINFO lpmi = new MONITORINFO
		{
			cbSize = 40u
		};
		if (global::RSGlobal.RSGlobal.GetMonitorInfoW(hMonitor, ref lpmi))
		{
			width = lpmi.rcMonitor.right - lpmi.rcMonitor.left;
			height = lpmi.rcMonitor.bottom - lpmi.rcMonitor.top;
		}
	}

	public static void GetWindowDisplayPhysicalResolution(IntPtr windowHandle, ref int width, ref int height)
	{
		IntPtr hMonitor = global::RSGlobal.RSGlobal.MonitorFromWindow(windowHandle, 2u);
		MONITORINFO lpmi = new MONITORINFO
		{
			cbSize = 40u
		};
		if (global::RSGlobal.RSGlobal.GetMonitorInfoW(hMonitor, ref lpmi))
		{
			DEVMODE lpDevMode = default(DEVMODE);
			if (global::RSGlobal.RSGlobal.EnumDisplaySettingsW(null, uint.MaxValue, ref lpDevMode))
			{
				width = lpDevMode.dmPelsWidth;
				height = lpDevMode.dmPelsHeight;
			}
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsScreenScaled(IntPtr windowHandle)
	{
		return GetWindowsScaling(windowHandle) != 1.0;
	}

	public static string OpenDirectory(IntPtr windowHandle, string Title, string DefaultPath)
	{
		string text = null;
		if (folderBrowserDialog == null)
		{
			folderBrowserDialog = new FolderBrowserDialog();
		}
		folderBrowserDialog.Description = Title;
		if (!string.IsNullOrEmpty(DefaultPath))
		{
			folderBrowserDialog.SelectedPath = DefaultPath;
		}
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			text = folderBrowserDialog.SelectedPath;
			AParams.DialogInitialDirectory = text;
		}
		return text;
	}

	public static string OpenDirectory(IntPtr windowHandle, int title_id, string DefaultPath)
	{
		string title = TextStorage.TEXTS._GetText(title_id, 0, null);
		return OpenDirectory(windowHandle, title, DefaultPath);
	}

	public static string OpenDirectory(IntPtr windowHandle, int title_id)
	{
		string title = TextStorage.TEXTS._GetText(title_id, 0, null);
		return OpenDirectory(windowHandle, title, null);
	}

	public List<string> GeneratePcks(string path)
	{
		if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
		{
			if (Directory.Exists(path + "\\element"))
			{
				path += "\\element\\";
			}
			if (Directory.Exists(path + "\\resources"))
			{
				path += "\\resources";
			}
			else if (Directory.Exists(path + "\\package"))
			{
				path += "\\package";
			}
			string[] files = Directory.GetFiles(path, "*.pck");
			List<string> list = new List<string>(files.Length);
			int num = 0;
			if (0 < (nint)files.LongLength)
			{
				do
				{
					string text = files[num];
					if (text.EndsWith(".pck"))
					{
						list.Add(text);
					}
					num++;
				}
				while (num < (nint)files.LongLength);
			}
			GC.KeepAlive(this);
			return list;
		}
		return null;
	}

	public List<string> GenerateNpcgens(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			GC.KeepAlive(this);
			return new List<string>();
		}
		if (path.EndsWith(".data") && File.Exists(path))
		{
			string[] collection = new string[1] { path };
			GC.KeepAlive(this);
			return new List<string>(collection);
		}
		if (path.EndsWith("\\"))
		{
			path = path.Substring(0, path.Length - 1);
		}
		if (!path.EndsWith("\\config") && File.Exists(path + "\\config\\world\\npcgen.data"))
		{
			path += "\\config";
		}
		string[] directories = Directory.GetDirectories(path);
		List<string> list = new List<string>(directories.Length);
		int num = 0;
		if (0 < (nint)directories.LongLength)
		{
			do
			{
				string text = directories[num] + "\\npcgen.data";
				if (File.Exists(text))
				{
					list.Add(text);
				}
				num++;
			}
			while (num < (nint)directories.LongLength);
		}
		GC.KeepAlive(this);
		return list;
	}

	public List<string> GeneratePrecincts(string ClientPath)
	{
		if (ClientPath.EndsWith("\\"))
		{
			ClientPath = ClientPath.Substring(0, ClientPath.Length - 1);
		}
		if (!ClientPath.EndsWith("element") && Directory.Exists(ClientPath + "\\element") && Directory.Exists(ClientPath + "\\element\\data"))
		{
			ClientPath += "\\element";
		}
		if (!ClientPath.EndsWith("\\maps") && File.Exists(ClientPath + "\\maps\\world\\precinct.clt"))
		{
			ClientPath += "\\maps";
		}
		string[] directories = Directory.GetDirectories(ClientPath);
		List<string> list = new List<string>(directories.Length);
		int num = 0;
		if (0 < (nint)directories.LongLength)
		{
			do
			{
				string text = directories[num] + "\\precinct.clt";
				if (File.Exists(text))
				{
					list.Add(text);
				}
				num++;
			}
			while (num < (nint)directories.LongLength);
		}
		GC.KeepAlive(this);
		return list;
	}

	public void SetDefaultPaths(ref ParamsClass Params, ref ADDITIONAL_PARAMS AParams, string ClientPath, [MarshalAs(UnmanagedType.U1)] bool bSetPcksAndPrecincts)
	{
		if (!string.IsNullOrWhiteSpace(ClientPath))
		{
			if (ClientPath.EndsWith("\\"))
			{
				ClientPath = ClientPath.Substring(0, ClientPath.Length - 1);
			}
			if (!ClientPath.EndsWith("fwclient") && Directory.Exists(ClientPath + "\\fwclient"))
			{
				ClientPath += "\\fwclient";
			}
			if (!ClientPath.EndsWith("element") && Directory.Exists(ClientPath + "\\element") && Directory.Exists(ClientPath + "\\element\\data"))
			{
				ClientPath += "\\element";
			}
			if (ClientPath.EndsWith("\\data") && File.Exists(ClientPath + "\\elements.data"))
			{
				ClientPath = ClientPath.Substring(0, ClientPath.Length - 5);
			}
			Params.ClientPath = ClientPath;
			if (!ClientPath.EndsWith("\\"))
			{
				ClientPath += "\\";
			}
			string text = ClientPath + "data\\";
			Params.ElementsPath = text + "elements.data";
			Params.GShopPath = text + "gshop.data";
			Params.GShop1Path = text + "gshop1.data";
			Params.GShop2Path = text + "gshop2.data";
			Params.GShop3Path = text + "gshop3.data";
			Params.GShopSevPath = text + "gshopsev.data";
			Params.GShopSev1Path = text + "gshopsev1.data";
			Params.GShopSev2Path = text + "gshopsev2.data";
			Params.GShopSev3Path = text + "gshopsev3.data";
			Params.AIPolicyPath = text + "aipolicy.data";
			Params.NPCGenPath = text + "npcgen.data";
			Params.DomainSevPath = text + "domain.sev";
			Params.Domain2SevPath = text + "domain2.sev";
			Params.ExtraDropSevPath = text + "extra_drops.sev";
			Params.TasksPath = text + "tasks.data";
			Params.PathDataPath = text + "path.data";
			if (Directory.Exists(ClientPath + "resources"))
			{
				ClientPath += "resources\\";
			}
			else if (Directory.Exists(ClientPath + "package"))
			{
				ClientPath += "package\\";
			}
			Params.ConfigsPckPath = ClientPath + "configs.pck";
			Params.SurfacesPckPath = ClientPath + "surfaces.pck";
			Params.ModelsPckPath = ClientPath + "models.pck";
			AParams.WorldTargetsPath = ClientPath + "\\maps\\world\\world_targets.txt";
			if (bSetPcksAndPrecincts)
			{
				Params.UsePck = true;
				List<string> list = GeneratePcks(ClientPath);
				if (list != null)
				{
					Params.PckFiles = list.ToArray();
				}
				List<string> list2 = GeneratePrecincts(ClientPath);
				if (list2 != null)
				{
					AParams.PreinctPaths = list2.ToArray();
				}
			}
		}
		GC.KeepAlive(this);
	}

	public void OpenApi(string args)
	{
		string text = "\\rae_api.exe";
		string text2 = Application.StartupPath + text;
		if (File.Exists(text2))
		{
			global::RSGlobal.RSGlobal.ShellP(text2, args, waitForExit: false);
		}
		else
		{
			object[] vars = new object[1] { text2 };
			TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		}
		GC.KeepAlive(this);
	}

	public void Alert(int str_id, params object[] vars)
	{
		API.ShowBackgroundMessage(Texts._GetText(str_id, 0, vars), IsAlert: true, 5000);
		GC.KeepAlive(this);
	}

	public static double GetMemoryUsageMb()
	{
		return (double)Process.GetCurrentProcess().WorkingSet64 * 0.0009765625 * 0.0009765625;
	}

	private static void GetDisplayLogicalSize(ref int width, ref int height)
	{
		IntPtr dC = global::RSGlobal.RSGlobal.GetDC(IntPtr.Zero);
		width = global::RSGlobal.RSGlobal.GetDeviceCaps(dC, 8);
		height = global::RSGlobal.RSGlobal.GetDeviceCaps(dC, 10);
		global::RSGlobal.RSGlobal.ReleaseDC(IntPtr.Zero, dC);
	}

	private static void GetDisplayPhysicalSize(ref int width, ref int height)
	{
		IntPtr dC = global::RSGlobal.RSGlobal.GetDC(IntPtr.Zero);
		width = global::RSGlobal.RSGlobal.GetDeviceCaps(dC, 118);
		height = global::RSGlobal.RSGlobal.GetDeviceCaps(dC, 117);
		global::RSGlobal.RSGlobal.ReleaseDC(IntPtr.Zero, dC);
	}
}
