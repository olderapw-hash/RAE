using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using UdE;
using WinApi;

public class MODEL_VIEWER
{
	public static CommonStorage CStorage;

	public static RSWindow SKIPreview;

	public static Process process;

	public static Point Pos = default(Point);

	public static PCK_LIST PCKs;

	public static Form ParentWindow;

	public static IntPtr ParentHandle = default(IntPtr);

	public static IDictionary<string, List<vITEMPOS>> ModelsCache;

	public static PCK CurrentPck;

	public static IDictionary<int, List<int>> ModelFields;

	public static string sMALE = "��";

	public static string sFEMALE = "Ů";

	public static string[] ClassPrefixes = new string[3] { "ͨ��", "����", "����" };

	public string pck_name = null;

	public int ItemCount = 0;

	public GENDER gender = GENDER.MALE;

	public MODEL_TYPE model_type;

	public List<string> Paths;

	public static bool bWinPosHidden = false;

	private static int previewRequestId;

	public string LastShowedModel;

	public bool bLocalFile = false;

	public string sGender => (gender != GENDER.MALE) ? sFEMALE : sMALE;

	public string ArmorPath => (gender != GENDER.MALE) ? FemalePath : MalePath;

	public string FemalePath
	{
		get
		{
			string text = "\\";
			string text2 = "\\";
			string result = string.Concat(string.Concat(ModelsPath + text2, sFEMALE), text);
			GC.KeepAlive(this);
			return result;
		}
	}

	public string MalePath
	{
		get
		{
			string text = "\\";
			string text2 = "\\";
			string result = string.Concat(string.Concat(ModelsPath + text2, sMALE), text);
			GC.KeepAlive(this);
			return result;
		}
	}

	public string ModelsPath
	{
		get
		{
			string text = CommonStorage.AParams.ModelsPath;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "players\\װ��";
			}
			string text2 = "\\";
			string result = string.Concat(CommonStorage.AParams.ModelsPckBaseName + text2, text);
			GC.KeepAlive(this);
			return result;
		}
	}

	public MODEL_VIEWER(Form ParentWindow)
	{
		SetPackage(pck_name);
		InitViewerWindow();
		SetOwner(ParentWindow);
		int x = ParentWindow.Width + ParentWindow.Left;
		Pos.X = x;
		Pos.Y = -1;
		GC.KeepAlive(this);
	}

	public MODEL_VIEWER()
	{
		InitViewerWindow();
	}

	public void InitViewerWindow()
	{
		SKIPreview = new RSWindow("FMTfrmSKIPreview", null);
	}

	public void SetOwner(Form owner)
	{
		ParentWindow = owner;
		ParentHandle = owner.Handle;
		IntPtr handle = owner.Handle;
		SKIPreview.ownerHwnd = handle;
		GC.KeepAlive(this);
	}

	public void ResetPaths()
	{
		SetModelType(model_type);
	}

	public void SetGender(GENDER gender, [MarshalAs(UnmanagedType.U1)] bool bUpdateCache)
	{
		if (CurrentPck != null)
		{
			if (this.gender != gender)
			{
				this.gender = gender;
				SetModelType(model_type);
			}
			if (bUpdateCache)
			{
				UpdateElementsModelsCache();
			}
			LastShowedModel = null;
		}
	}

	public void SetPackage(string pck_name)
	{
		if (this.pck_name == pck_name)
		{
			GC.KeepAlive(this);
			return;
		}
		this.pck_name = pck_name;
		CurrentPck = PCKs[pck_name];
		if (CurrentPck == null)
		{
			GC.KeepAlive(this);
			return;
		}
		if (CurrentPck.Paths == null)
		{
			CurrentPck.CreatePathsArray();
		}
		if (CommonStorage.License.Special.ModelSelection)
		{
			UpdateElementsModelsCache();
			SetModelType(model_type);
		}
	}

	public void UpdateDictionaries()
	{
		CreateSkiDictionary();
		CreateEcmDictionary();
		if (DataFiles.Game == GAMES.PW)
		{
			CreateArmorDictionary();
		}
		else
		{
			CreateSkiAndEcmDictionary();
		}
	}

	public void CreateSkiAndEcmDictionary()
	{
		if (CurrentPck == null)
		{
			return;
		}
		PCK currentPck = CurrentPck;
		currentPck.SkiAndEcmPaths = new List<string>(currentPck.Paths.Length);
		string[] paths = CurrentPck.Paths;
		int num = 0;
		if (0 < (nint)paths.LongLength)
		{
			do
			{
				ref string reference = ref paths[num];
				if (!string.IsNullOrWhiteSpace(reference) && (reference.EndsWith(".ski") || reference.EndsWith(".ecm")))
				{
					CurrentPck.SkiAndEcmPaths.Add(MakePath(ref reference));
				}
				num++;
			}
			while (num < (nint)paths.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void CreateSkiDictionary()
	{
		if (CurrentPck == null)
		{
			return;
		}
		CurrentPck.SkiPaths = new List<string>();
		string[] paths = CurrentPck.Paths;
		int num = 0;
		if (0 < (nint)paths.LongLength)
		{
			do
			{
				ref string reference = ref paths[num];
				if (!string.IsNullOrWhiteSpace(reference) && reference.EndsWith(".ski"))
				{
					CurrentPck.SkiPaths.Add(MakePath(ref reference));
				}
				num++;
			}
			while (num < (nint)paths.LongLength);
		}
		GC.KeepAlive(this);
	}

	public void CreateArmorDictionary(string ArmorPath, ref List<string> dict)
	{
		if (CurrentPck == null)
		{
			return;
		}
		int length = ArmorPath.Length;
		int num = CurrentPck.Paths.Length;
		int num2 = 0;
		if (0 < num)
		{
			do
			{
				ref string reference = ref CurrentPck.Paths[num2];
				if (!string.IsNullOrEmpty(reference) && reference.StartsWith(ArmorPath))
				{
					int num3 = reference.IndexOf("\\", length);
					if (num3 < 0)
					{
						num2++;
						continue;
					}
					int length2 = num3 + 1;
					string text = reference.Substring(0, length2);
					int length3 = num3 - length;
					if (length3 <= 0)
					{
						num2++;
						continue;
					}
					string item = reference.Substring(length, length3);
					if (!dict.Contains(item))
					{
						dict.Add(item);
					}
					num2++;
					if (num2 < num && CurrentPck.Paths[num2].StartsWith(text))
					{
						while (num2 + 1 < num)
						{
							if (!CurrentPck.Paths[num2 + 1].StartsWith(text))
							{
								break;
							}
							num2++;
						}
					}
					num2--;
				}
				num2++;
			}
			while (num2 < num);
		}
		GC.KeepAlive(this);
	}

	public void CreateArmorDictionary()
	{
		if (CurrentPck != null)
		{
			CurrentPck.MalePaths = new List<string>();
			CurrentPck.FemalePaths = new List<string>();
			if (pck_name.StartsWith("models"))
			{
				CreateArmorDictionary(MalePath, ref CurrentPck.MalePaths);
				CreateArmorDictionary(FemalePath, ref CurrentPck.FemalePaths);
			}
		}
	}

	public void CreateEcmDictionary()
	{
		if (CurrentPck != null)
		{
			CurrentPck.EcmPaths = new List<string>();
			string[] paths = CurrentPck.Paths;
			int num = 0;
			if (0 < (nint)paths.LongLength)
			{
				do
				{
					ref string reference = ref paths[num];
					if (reference.EndsWith(".ecm"))
					{
						CurrentPck.EcmPaths.Add(MakePath(ref reference));
					}
					num++;
				}
				while (num < (nint)paths.LongLength);
			}
		}
		GC.KeepAlive(this);
	}

	public string MakePath(ref string path)
	{
		if (DataFiles.Game == GAMES.FW)
		{
			string text = path;
			string result = string.Concat(CurrentPck.BaseName + "\\", text);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return path;
	}

	public void RunInBackground()
	{
		Thread thread = new Thread(_RunAsync);
		IntPtr intPtr = default(IntPtr);
		if (ParentWindow != null)
		{
			intPtr = ParentWindow.Handle;
		}
		thread.Start(new object[3] { ParentWindow, SKIPreview, intPtr });
		GC.KeepAlive(this);
	}

	private static void _RunAsync(object data)
	{
		object[] array = (object[])data;
		object obj = null;
		object obj2 = array[0];
		if (obj2 != null)
		{
			obj = (Form)obj2;
		}
		RSWindow sKIPreview = (RSWindow)array[1];
		IntPtr parentHandle = (IntPtr)array[2];
		RunViewer((Form)obj, sKIPreview, bHideWindow: true, parentHandle);
	}

	public void HidePreviewWindow([MarshalAs(UnmanagedType.U1)] bool bCloseWindow)
	{
		if (SKIPreview != null)
		{
			if (bCloseWindow)
			{
				SKIPreview.Hide();
			}
			else
			{
				ShowModelPreview(null, IsDir: false, "");
			}
		}
	}

	public void Show()
	{
		SKIPreview.Show();
		if (ParentHandle != IntPtr.Zero)
		{
			global::RSGlobal.RSGlobal.SetForegroundWindow(ParentHandle);
		}
		SKIPreview.IsWindowVisible();
		GC.KeepAlive(this);
	}

	private unsafe static void _Show(object data)
	{
		byte* ptr = null;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			object[] array = (object[])data;
			byte[] array2 = (byte[])array[0];
			string text = (string)array[1];
			CopyDataStruct copyDataStruct = new CopyDataStruct();
			copyDataStruct.dwData = IntPtr.Zero;
			copyDataStruct.cbData = array2.Length;
			ptr = RAE.RSGlobal.Array2Char(array2);
			IntPtr lpData = (IntPtr)ptr;
			copyDataStruct.lpData = lpData;
			intPtr = Marshal.AllocHGlobal(Marshal.SizeOf<CopyDataStruct>());
			Marshal.StructureToPtr(copyDataStruct, intPtr, fDeleteOld: true);
			if (!RSWindow.IsWindowAvailable(SKIPreview))
			{
				RunViewer(bHideWindow: false);
			}
			else if (bWinPosHidden || !SKIPreview.IsWindowOnScreen())
			{
				SKIPreview.SetPosition(Pos.X, Pos.Y, bCheckBorders: true, 685, 528);
				global::RSGlobal.RSGlobal.SetForegroundWindow(ParentHandle);
				bWinPosHidden = false;
			}
			if (text != null)
			{
				RAE.RSGlobal.SetWindowTextW(SKIPreview.hWnd, text + " �� 2019 ? JoLan");
			}
			SKIPreview.SendMessage(74, ParentHandle, intPtr);
			SKIPreview.ShowWithoutActivation();
			IntPtr parentHandle = ParentHandle;
			IntPtr hWnd = SKIPreview.hWnd;
			RAE.RSGlobal.SetWindowLongA(hWnd, -8, parentHandle);
		}
		finally
		{
			if (ptr != null)
			{
				Marshal.FreeHGlobal((IntPtr)ptr);
			}
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
	}

	public void SaveWindowPos([MarshalAs(UnmanagedType.U1)] bool writeSettings)
	{
		if (!bWinPosHidden && SKIPreview != null && SKIPreview.IsWindowOnScreen())
		{
			Pos = SKIPreview.GetWindowPos();
			if (writeSettings)
			{
				string settingName = "ModelViewerPos";
				CommonStorage.Profile.SaveSetting(settingName, Pos);
			}
		}
		GC.KeepAlive(this);
	}

	public static void RunViewer([MarshalAs(UnmanagedType.U1)] bool bHideWindow)
	{
		RunViewer(ParentWindow, SKIPreview, bHideWindow: false, ParentHandle);
		SKIPreview.SetPosition(Pos.X, Pos.Y, bCheckBorders: true, 685, 528);
		global::RSGlobal.RSGlobal.SetForegroundWindow(ParentHandle);
	}

	public static void RunViewer(Form ParentWindow, RSWindow SKIPreview, [MarshalAs(UnmanagedType.U1)] bool bHideWindow, IntPtr ParentHandle)
	{
		if (RSWindow.IsWindowAvailable(SKIPreview))
		{
			return;
		}
		string text = "\\SKIPreview_RAE.exe";
		string text2 = Application.StartupPath + text;
		if (File.Exists(text2))
		{
			string arguments = "/ude";
			process = global::RSGlobal.RSGlobal.ShellP(text2, arguments, waitForExit: false);
			SKIPreview.WaitForHandleCreation();
			int dwNewLong = global::RSGlobal.RSGlobal.GetWindowLongW(SKIPreview.hWnd, -16) & -196609;
			global::RSGlobal.RSGlobal.SetWindowLong(SKIPreview.hWnd, -16, dwNewLong);
			if (bHideWindow)
			{
				Rectangle virtualScreen = SystemInformation.VirtualScreen;
				Rectangle virtualScreen2 = SystemInformation.VirtualScreen;
				int height = virtualScreen.Height;
				int width = virtualScreen2.Width;
				SKIPreview.SetPosition(width, height, bCheckBorders: false, -1, -1);
				bWinPosHidden = true;
				if (ParentHandle != IntPtr.Zero)
				{
					global::RSGlobal.RSGlobal.SetForegroundWindow(ParentHandle);
				}
			}
			else
			{
				SKIPreview.WaitForWindowCreation();
			}
			if (ParentHandle != IntPtr.Zero)
			{
				IntPtr hWnd = SKIPreview.hWnd;
				RAE.RSGlobal.SetWindowLongA(hWnd, -8, ParentHandle);
			}
		}
		else
		{
			MessageBox.Show("SKIPreview_RAE.exe not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	public void ShowModelPreview(string ModelName, [MarshalAs(UnmanagedType.U1)] bool IsDir, string Caption)
	{
		if (!bLocalFile)
		{
			if (!CommonStorage.License.Special.ModelPreview)
			{
				return;
			}
			if (LastShowedModel == ModelName && SKIPreview.IsWindowVisible())
			{
				GC.KeepAlive(this);
				return;
			}
		}
		if (RAE.RSGlobal.antirecurse_ModelViewer_Show)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_ModelViewer_Show = true;
		try
		{
			int num = Interlocked.Increment(ref previewRequestId);
			string modelName = ModelName;
			bool isDir = IsDir;
			string caption = Caption;
			Thread thread = new Thread(() =>
			{
				try
				{
					string text = null;
					string text2 = null;
					string value = null;
					string text3 = caption;
					if (!string.IsNullOrWhiteSpace(modelName))
					{
						GENDER model_gender = GENDER.MALE;
						value = GetModelSkiPath(modelName, isDir, ref text, ref text2, ref model_gender);
					}
					else
					{
						text3 = TextStorage.TEXTS._GetText(505, 0, null);
					}
					if (num != previewRequestId)
					{
						return;
					}
					byte[] array = ((!string.IsNullOrWhiteSpace(value)) ? MakeModelStream(text, text2) : MakeModelStream(SKI.emptySki, null, null));
					byte[] array2 = array;
					if (array == null)
					{
						array2 = MakeModelStream(SKI.emptySki, null, null);
						text3 = TextStorage.TEXTS._GetText(151, 0, null);
					}
					if (num != previewRequestId)
					{
						return;
					}
					LastShowedModel = modelName;
					_Show(new object[2] { array2, text3 });
				}
				catch
				{
				}
			});
			thread.IsBackground = true;
			thread.Start();
		}
		finally
		{
			RAE.RSGlobal.antirecurse_ModelViewer_Show = false;
		}
	}

	public void ShowModelPreview(string ModelName, [MarshalAs(UnmanagedType.U1)] bool IsDir, ITEMPOS ItemPos)
	{
		string caption = ModelName;
		if (ItemPos != null)
		{
			caption = DataFiles.Elements.GetParsedItemName(ItemPos);
		}
		ShowModelPreview(ModelName, IsDir, caption);
	}

	public void ShowModelPreview(string ModelName, ITEMPOS ItemPos, int index)
	{
		string text = ModelName;
		string text2 = null;
		if (ItemPos != null)
		{
			text2 = DataFiles.Elements.GetParsedItemName(ItemPos);
		}
		if (!string.IsNullOrWhiteSpace(text2))
		{
			text = text2;
		}
		if (index > -1)
		{
			string text3 = "] ";
			text = string.Concat(string.Concat("[" + index, text3), text);
		}
		byte b = ((model_type == MODEL_TYPE.FASHION) ? ((byte)1) : ((byte)0));
		ShowModelPreview(ModelName, b != 0, text);
	}

	public void ShowModelPreview(string ModelName, ITEMPOS ItemPos)
	{
		string caption = ModelName;
		if (ItemPos != null)
		{
			caption = DataFiles.Elements.GetParsedItemName(ItemPos);
		}
		byte b = ((model_type == MODEL_TYPE.FASHION) ? ((byte)1) : ((byte)0));
		ShowModelPreview(ModelName, b != 0, caption);
	}

	public unsafe void ShowModelPreview(ITEMPOS ip, int f)
	{
		bLocalFile = false;
		if (f != -1 && DataFiles.Elements.GetFieldType(ip.l, ip.e, f) == (FIELDTYPE)92)
		{
			int e = ip.e;
			int l = ip.l;
			bool flag = default(bool);
			string text = DataFiles.Elements.GetFilePath(l, e, f, &flag);
			bool isDir = false;
			if (DataFiles.Elements.Game == GAMES.PW)
			{
				int l2 = ip.l;
				ItemType listType = DataFiles.Elements.Lists[l2].ListType;
				int l3 = ip.l;
				string text2 = DataFiles.Elements.Lists[l3].elementFields[f];
				isDir = IsDirModel(listType, text2);
				if ((listType == ItemType.PW_FASHION_ESSENCE || listType == ItemType.PW_FASHION2_ESSENCE) && text2 == "realname")
				{
					string field_name = "equip_location";
					switch (DataFiles.Elements.GetValueI(ip, field_name))
					{
					default:
					{
						string field_name2 = "gender";
						SetGender((GENDER)DataFiles.Elements.GetValueI(ip, field_name2), bUpdateCache: false);
						break;
					}
					case 10:
					{
						isDir = false;
						string fieldUName2 = "file_model_right";
						int e2 = ip.e;
						int l5 = ip.l;
						text = DataFiles.Elements.GetValue(l5, e2, fieldUName2);
						if (string.IsNullOrWhiteSpace(text))
						{
							string fieldUName3 = "file_model_left";
							int e3 = ip.e;
							int l6 = ip.l;
							text = DataFiles.Elements.GetValue(l6, e3, fieldUName3);
						}
						break;
					}
					case 9:
					{
						string fieldUName = "id_hair";
						ip = DataFiles.Elements.FindItemPos(ip, fieldUName);
						if (ip != null)
						{
							int l4 = ip.l;
							eListCollection elements = DataFiles.Elements;
							ShowModelPreview(ip, elements.Lists[l4].ModelFieldIndex);
						}
						else
						{
							HidePreviewWindow(bCloseWindow: false);
						}
						GC.KeepAlive(this);
						return;
					}
					}
				}
			}
			text = PCK.FixPath(text);
			string caption = text;
			if (ip != null)
			{
				caption = DataFiles.Elements.GetParsedItemName(ip);
			}
			ShowModelPreview(text, isDir, caption);
		}
		else
		{
			ShowModelPreview(ip);
		}
	}

	public void ShowModelPreview(ITEMPOS ip)
	{
		if (ip != null && DataFiles.Elements.Lists[ip.l].ModelFieldIndex > 0)
		{
			int itemModelIndex = DataFiles.Elements.GetItemModelIndex(ip.l, ip.e);
			ShowModelPreview(ip, itemModelIndex);
		}
		GC.KeepAlive(this);
	}

	public unsafe string GetModelFilePath(int l, int e, int f)
	{
		string text = null;
		string text2 = null;
		bool flag = default(bool);
		string filePath = DataFiles.Elements.GetFilePath(l, e, f, &flag);
		filePath = PCK.FixPath(filePath);
		bool isDir;
		if (!(isDir = IsDirModel(l, f)))
		{
			return filePath;
		}
		text = null;
		text2 = null;
		GENDER model_gender = (GENDER)(-1);
		object obj = null;
		if (!string.IsNullOrWhiteSpace(filePath))
		{
			obj = GetModelSkiPath(filePath, isDir, ref text, ref text2, ref model_gender);
		}
		return (string)obj;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsDirModel(ItemType listType, string field)
	{
		int num = ((field == "realname" && (listType == ItemType.PW_ARMOR_ESSENCE || listType == ItemType.PW_NEW_ARMOR_ESSENCE || listType == ItemType.PW_FASHION_ESSENCE || listType == ItemType.PW_FASHION2_ESSENCE)) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsDirModel(int l, int f)
	{
		if (DataFiles.Elements.Game == GAMES.PW)
		{
			ItemType listType = DataFiles.Elements.Lists[l].ListType;
			string field = DataFiles.Elements.Lists[l].elementFields[f];
			bool result = IsDirModel(listType, field);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return false;
	}

	public GENDER GetModelGender(string ModelName)
	{
		string text = null;
		string ModelDir = null;
		text = global::RSGlobal.RSGlobal.GetFileBaseName(ModelName);
		GENDER model_gender = (GENDER)(-1);
		if (ModelName != null)
		{
			byte b = ((!ModelName.Contains("\\")) ? ((byte)1) : ((byte)0));
			GetModelSkiPath(ModelName, b != 0, ref ModelDir, ref text, ref model_gender);
		}
		GC.KeepAlive(this);
		return model_gender;
	}

	public unsafe string GetModelSkiPath(string ModelName, [MarshalAs(UnmanagedType.U1)] bool IsDir, ref string ModelDir, ref string ModelBaseName, ref GENDER model_gender)
	{
		string text = null;
		if (ModelName.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
		{
			GC.KeepAlive(this);
			return null;
		}
		ModelBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(ModelName);
		string text2 = null;
		if (!bLocalFile)
		{
			string package = CommonStorage.AParams.ModelsPckBaseName;
			if (ModelName.Contains("\\"))
			{
				package = global::RSGlobal.RSGlobal.GetPathRoot(ModelName);
			}
			SetPackage(package);
		}
		if (!string.IsNullOrWhiteSpace(ModelName) && (CurrentPck != null || bLocalFile))
		{
			if (IsDir)
			{
				GENDER gENDER = gender;
				int num = 0;
				if (0 < (nint)ClassPrefixes.LongLength)
				{
					do
					{
						string text3 = ClassPrefixes[num];
						switch (num)
						{
						case 2:
							gender = GENDER.FEMALE;
							break;
						case 0:
							text3 = sGender + text3;
							break;
						}
						string text4 = "һ��";
						ModelBaseName = string.Concat(text3 + ModelName, text4);
						string text5 = (ModelDir = ArmorPath + ModelName);
						string text6 = ".ski";
						string text7 = ModelBaseName;
						text2 = string.Concat(string.Concat(text5 + "\\", text7), text6);
						text = text2;
						PCK currentPck = CurrentPck;
						int num2 = -1;
						if (currentPck.TryGetFileIndex(ref text, &num2))
						{
							break;
						}
						num++;
					}
					while (num < (nint)ClassPrefixes.LongLength);
				}
				model_gender = gender;
				gender = gENDER;
			}
			else
			{
				model_gender = gender;
				if (!bLocalFile && !ModelName.StartsWith(pck_name))
				{
					ModelName = string.Concat(pck_name + "\\", ModelName);
				}
				ModelDir = Path.GetDirectoryName(ModelName);
				if (ModelName.EndsWith(".ski"))
				{
					FileExists(ModelName);
					text2 = ModelName;
				}
				else
				{
					string text8 = ".ski";
					string text9 = ModelBaseName;
					text2 = string.Concat(string.Concat(ModelDir + "\\", text9), text8);
					bool flag;
					if (!(flag = FileExists(text2)))
					{
						string text10 = (ModelBaseName += "a");
						string text11 = ".ski";
						text2 = string.Concat(string.Concat(ModelDir + "\\", text10), text11);
						flag = FileExists(text2);
					}
					byte[] array = null;
					if (!flag)
					{
						array = GetFileB(ModelName);
					}
					if (array != null && (nint)array.LongLength > 0)
					{
						string name = "GB2312";
						StreamReader streamReader = new StreamReader(new MemoryStream(array), Encoding.GetEncoding(name));
						string text12 = null;
						text2 = null;
						string text13 = streamReader.ReadLine();
						if (text13 != null)
						{
							do
							{
								if (!text13.StartsWith("SkinModelPath:"))
								{
									if (text13.StartsWith("AddiSkinPath:"))
									{
										string text14 = text13;
										text2 = text14.Substring(text14.IndexOf(":") + 1).Trim().ToLowerInvariant();
									}
								}
								else
								{
									string text15 = text13;
									text12 = text15.Substring(text15.IndexOf(":") + 1).Trim().ToLowerInvariant();
								}
								text13 = streamReader.ReadLine();
							}
							while (text13 != null);
						}
						streamReader.Close();
						if (text12 != null)
						{
							byte[] fileB = GetFileB(text12);
							if (fileB != null && !string.IsNullOrWhiteSpace(ModelBaseName = SMD.GetSkiName(fileB)))
							{
								if (ModelBaseName.EndsWith(".ski"))
								{
									int length = ModelBaseName.Length - 4;
									ModelBaseName = ModelBaseName.Substring(0, length);
								}
								string text16 = ".ski";
								string text17 = ModelBaseName;
								flag = FileExists(string.Concat(string.Concat(ModelDir + "\\", text17), text16));
							}
						}
						if (!flag && text2 != null)
						{
							FileExists(text2);
							ModelBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(text2);
						}
					}
				}
			}
		}
		GC.KeepAlive(this);
		return text2;
	}

	public void ResetModel()
	{
		LastShowedModel = null;
	}

	public static void ShowModelFromFile(string fn)
	{
		new MODEL_VIEWER().ShowModelPreviewLocal(fn);
	}

	public void ShowModelPreviewLocal(string fn)
	{
		bLocalFile = true;
		ShowModelPreview(fn, IsDir: false, fn);
		SKIPreview.Show();
		global::RSGlobal.RSGlobal.Sleep(100u);
		bLocalFile = false;
	}

	private byte[] MakeEmptyModelStream()
	{
		return MakeModelStream(SKI.emptySki, null, null);
	}

	private byte[] MakeModelStream(byte[] bytes_ski, string ModelDir, string ModelBaseName)
	{
		if (bytes_ski != null && bytes_ski.Length != 0)
		{
			SKI sKI = new SKI(bytes_ski);
			if (!sKI.Loaded)
			{
				return null;
			}
			List<byte[]> list = new List<byte[]>(sKI.metadata.textCount);
			if (sKI.metadata.textCount > 0)
			{
				byte[][] textures = sKI.Textures;
				int num = 0;
				if (0 < (nint)textures.LongLength)
				{
					do
					{
						byte[] array = textures[num];
						if (array != null)
						{
							string text = RAE.RSGlobal.ToStringGBK(array);
							int num2 = text.IndexOf('\0');
							string text2 = ((num2 >= 0) ? text.Substring(0, num2) : text).ToLowerInvariant();
							if (!string.IsNullOrWhiteSpace(text2))
							{
								string[] array2 = new string[2];
								string text3 = "\\";
								array2[0] = string.Concat(string.Concat(string.Concat(ModelDir + "\\tex_", ModelBaseName), text3), text2);
								array2[1] = string.Concat(ModelDir + "\\textures\\", text2);
								byte[] array3 = null;
								int num3 = 0;
								if (0 < (nint)array2.LongLength)
								{
									do
									{
										string fn = array2[num3];
										array3 = GetFileB(fn);
										if (array3 != null)
										{
											break;
										}
										num3++;
									}
									while (num3 < (nint)array2.LongLength);
								}
								list.Add(array3);
							}
						}
						num++;
					}
					while (num < (nint)textures.LongLength);
				}
			}
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(0);
			binaryWriter.Write(bytes_ski.Length);
			binaryWriter.Write(bytes_ski);
			binaryWriter.Write(list.Count);
			int num4 = 0;
			if (0 < list.Count)
			{
				do
				{
					if (list[num4] == null)
					{
						binaryWriter.Write((byte)0);
					}
					else
					{
						binaryWriter.Write((byte)1);
						binaryWriter.Write(list[num4].Length);
						binaryWriter.Write(list[num4]);
					}
					num4++;
				}
				while (num4 < list.Count);
			}
			binaryWriter.Close();
			memoryStream.Close();
			byte[] result = memoryStream.ToArray();
			GC.KeepAlive(this);
			return result;
		}
		return null;
	}

	private byte[] MakeModelStream(string ModelDir, string ModelBaseName)
	{
		string text = ".ski";
		byte[] fileB = GetFileB(string.Concat(string.Concat(ModelDir + "\\", ModelBaseName), text));
		GC.KeepAlive(this);
		return MakeModelStream(fileB, ModelDir, ModelBaseName);
	}

	public byte[] GetFileB(string fn)
	{
		byte[] result = null;
		if (bLocalFile)
		{
			if (File.Exists(fn))
			{
				result = File.ReadAllBytes(fn);
			}
		}
		else if (CurrentPck != null)
		{
			result = CurrentPck.GetFileB(fn);
		}
		GC.KeepAlive(this);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool FileExists(string fn)
	{
		string text = null;
		bool result;
		if (bLocalFile)
		{
			result = File.Exists(fn);
			goto IL_004e;
		}
		int num2;
		if (CurrentPck != null)
		{
			text = fn;
			PCK currentPck = CurrentPck;
			int num = -1;
			if (currentPck.TryGetFileIndex(ref text, &num))
			{
				num2 = 1;
				goto IL_005b;
			}
		}
		num2 = 0;
		goto IL_005b;
		IL_004e:
		GC.KeepAlive(this);
		return result;
		IL_005b:
		result = (byte)num2 != 0;
		goto IL_004e;
	}

	public void Close()
	{
		if (process != null)
		{
			process.Close();
		}
		SKIPreview.PostMessage(16, 0, 0);
		GC.KeepAlive(this);
	}

	public void SetSource(int l, int e, int f)
	{
		string text = DataFiles.LN(l);
		string text2 = DataFiles.Elements.Lists[l].elementFields[f];
		if (DataFiles.Game == GAMES.PW)
		{
			if (text == "WEAPON_ESSENCE")
			{
				SetModelType(MODEL_TYPE.WEAPON);
				return;
			}
			if (global::RSGlobal.RSGlobal.IsStringContainsAnyStringInArray(text, new string[4] { "ARMOR_ESSENCE", "FASHION_ESSENCE", "NEW_ARMOR_ESSENCE", "FASHION2_ESSENCE" }))
			{
				if (text2 == "realname")
				{
					SetModelType(MODEL_TYPE.FASHION);
				}
				else
				{
					SetModelType(MODEL_TYPE.ITEM);
				}
				return;
			}
			if (global::RSGlobal.RSGlobal.IsStringContainsAnyStringInArray(text, new string[4] { "NPC_ESSENCE", "MONSTER_ESSENCE", "MINE_ESSENCE", "PET_ESSENCE" }))
			{
				SetModelType(MODEL_TYPE.NPC);
				return;
			}
			string text3 = "FACE_FALING_ESSENCE";
			string text4 = "FACE_MOUSTACHE_ESSENCE";
			string text5 = "FACE_HAIR_ESSENCE";
			int num = ((text == text5 || text == text4 || text == text3) ? 1 : 0);
			if ((byte)num != 0)
			{
				SetModelType(MODEL_TYPE.UNKNOWN);
			}
			else
			{
				SetModelType(MODEL_TYPE.ITEM);
			}
		}
		else
		{
			MODEL_TYPE modelType = MODEL_TYPE.ITEM;
			if (text == "BABY_ESSENCE" || (text == "EQUIPMENT_ESSENCE" && text2 != "file_matter"))
			{
				modelType = MODEL_TYPE.EQUIPMENT;
			}
			SetModelType(modelType);
		}
	}

	public void SetModelType(MODEL_TYPE mt)
	{
		if (CurrentPck == null)
		{
			return;
		}
		model_type = mt;
		switch (mt)
		{
		case MODEL_TYPE.UNKNOWN:
			if (CurrentPck.SkiPaths == null)
			{
				CreateSkiDictionary();
			}
			Paths = CurrentPck.SkiPaths;
			break;
		case MODEL_TYPE.EQUIPMENT:
			if (CurrentPck.SkiAndEcmPaths == null)
			{
				CreateSkiAndEcmDictionary();
			}
			Paths = CurrentPck.SkiAndEcmPaths;
			break;
		case MODEL_TYPE.FASHION:
			if (CurrentPck.MalePaths == null)
			{
				CreateArmorDictionary();
			}
			if (gender == GENDER.FEMALE)
			{
				Paths = CurrentPck.FemalePaths;
			}
			else
			{
				Paths = CurrentPck.MalePaths;
			}
			break;
		case MODEL_TYPE.ITEM:
		case MODEL_TYPE.WEAPON:
		case MODEL_TYPE.NPC:
			if (CurrentPck.EcmPaths == null)
			{
				CreateEcmDictionary();
			}
			Paths = CurrentPck.EcmPaths;
			break;
		}
		if (ItemCount != DataFiles.Elements.ItemCount)
		{
			UpdateElementsModelsCache();
		}
	}

	public int GetModelsCount()
	{
		if (CurrentPck != null && CurrentPck.FileLoaded)
		{
			List<string> paths = Paths;
			if (paths != null)
			{
				int count = paths.Count;
				GC.KeepAlive(this);
				return count;
			}
		}
		GC.KeepAlive(this);
		return -1;
	}

	public unsafe void UpdateElementsModelsCache()
	{
		List<vITEMPOS> list = null;
		if (RAE.RSGlobal.antirecurse_ModelViewer_UpdateCache)
		{
			GC.KeepAlive(this);
			return;
		}
		RAE.RSGlobal.antirecurse_ModelViewer_UpdateCache = true;
		try
		{
			if (ModelFields == null)
			{
				ModelFields = new Dictionary<int, List<int>>();
				if (DataFiles.Elements == null)
				{
					do
					{
						Application.DoEvents();
					}
					while (DataFiles.Elements == null);
				}
				int num = 1;
				if (1 < DataFiles.Elements.ListCount)
				{
					do
					{
						int modelFieldIndex = DataFiles.Elements.Lists[num].ModelFieldIndex;
						if (modelFieldIndex > 0)
						{
							List<int> list2 = new List<int>();
							list2.Add(modelFieldIndex);
							int num2 = DataFiles.Elements.Lists[num].elementTypes.Length;
							int num3 = modelFieldIndex + 1;
							if (num3 < num2)
							{
								do
								{
									if (DataFiles.Elements.GetFieldType(num, num3) == (FIELDTYPE)92)
									{
										list2.Add(num3);
									}
									num3++;
								}
								while (num3 < num2);
							}
							if (ModelFields == null)
							{
								GC.KeepAlive(this);
								return;
							}
							ModelFields.Add(num, list2);
						}
						num++;
					}
					while (num < DataFiles.Elements.ListCount);
				}
			}
			ModelsCache = new Dictionary<string, List<vITEMPOS>>();
			vITEMPOS item = default(vITEMPOS);
			bool flag = default(bool);
			foreach (KeyValuePair<int, List<int>> modelField in ModelFields)
			{
				ValueType valueType = modelField;
				int key = ((KeyValuePair<int, List<int>>)(object)valueType).Key;
				List<int> value = ((KeyValuePair<int, List<int>>)(object)valueType).Value;
				int itemsCount = DataFiles.Elements.GetItemsCount(key);
				List<int>.Enumerator enumerator2 = value.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					int current2 = enumerator2.Current;
					for (int i = 0; i < itemsCount; i++)
					{
						string text = PCK.FixPath(DataFiles.Elements.GetFilePath(key, i, current2, &flag));
						if (!string.IsNullOrWhiteSpace(text))
						{
							list = null;
							if (!ModelsCache.TryGetValue(text, out list))
							{
								list = new List<vITEMPOS>(1);
								ModelsCache.Add(text, list);
							}
							item.l = key;
							item.e = i;
							list.Add(item);
						}
					}
				}
			}
			ItemCount = DataFiles.Elements.ItemCount;
		}
		finally
		{
			RAE.RSGlobal.antirecurse_ModelViewer_UpdateCache = false;
		}
	}

	public unsafe ListViewItem CreateListViewItem(int index, int l)
	{
		List<vITEMPOS> list = null;
		ListViewItem listViewItem = new ListViewItem();
		if (ModelsCache == null)
		{
			UpdateElementsModelsCache();
		}
		listViewItem.UseItemStyleForSubItems = false;
		string text = "";
		List<string> paths = Paths;
		if (paths != null && index < paths.Count)
		{
			text = Paths[index];
		}
		int num = 0;
		int imageIndex = 0;
		list = null;
		string text2 = null;
		if (model_type == MODEL_TYPE.FASHION)
		{
			text2 = text;
		}
		else if (!string.IsNullOrWhiteSpace(text) && text.Contains("\\"))
		{
			string text3 = text;
			text2 = text3.Substring(global::RSGlobal.RSGlobal.GetPathRoot(text3).Length + 1);
		}
		int num2 = index;
		listViewItem.SubItems.Add(num2.ToString());
		listViewItem.SubItems.Add(text2);
		if (ModelsCache.TryGetValue(text, out list))
		{
			num = list.Count;
			vITEMPOS vITEMPOS2 = list[0];
			ITEMPOS iTEMPOS = new ITEMPOS(vITEMPOS2.l, vITEMPOS2.e);
			ListViewItem.ListViewSubItem[] subItems = DataFiles.Elements.GetSubItems(listViewItem, iTEMPOS, &imageIndex);
			listViewItem.Text = subItems[0].Text;
			Color foreColor = subItems[0].ForeColor;
			listViewItem.ForeColor = foreColor;
			listViewItem.Tag = iTEMPOS;
			ListViewItem.ListViewSubItem item = subItems[1];
			listViewItem.SubItems.Add(item);
			int num3 = num;
			listViewItem.SubItems.Add(num3.ToString());
			Color cyan = Color.Cyan;
			listViewItem.SubItems[4].ForeColor = cyan;
			if (num > 1)
			{
				int num4 = ((num < 20) ? num : 20);
				List<string> list2 = new List<string>(num4 - 1);
				string item2 = TextStorage.TEXTS._GetText(678, 0, null);
				list2.Add(item2);
				int num5 = 0;
				int num6 = 1;
				if (1 < num4)
				{
					do
					{
						vITEMPOS vITEMPOS3 = list[num6];
						ITEMPOS pos = new ITEMPOS(vITEMPOS3.l, vITEMPOS3.e);
						string parsedItemName = DataFiles.Elements.GetParsedItemName(pos);
						if (!string.IsNullOrWhiteSpace(parsedItemName))
						{
							num5++;
							int num7 = num5;
							string text4 = ") ";
							list2.Add(string.Concat(num7 + text4, parsedItemName));
						}
						num6++;
					}
					while (num6 < num4);
				}
				if (num > 20)
				{
					list2.Add("...");
				}
				listViewItem.ToolTipText = string.Join("\r\n", list2);
			}
		}
		else
		{
			string text5 = TextStorage.TEXTS._GetText(679, 0, null);
			listViewItem.Text = text5;
			Color green = Color.Green;
			listViewItem.ForeColor = green;
			listViewItem.Font = new Font(listViewItem.Font, FontStyle.Bold);
			string[] items = new string[3] { "��", "��", "0" };
			listViewItem.SubItems.AddRange(items);
		}
		if (!string.IsNullOrWhiteSpace(text2))
		{
			switch (model_type)
			{
			case MODEL_TYPE.NPC:
				if (text2.StartsWith("npcs\\"))
				{
					Color lightGreen3 = Color.LightGreen;
					listViewItem.SubItems[2].ForeColor = lightGreen3;
				}
				break;
			case MODEL_TYPE.WEAPON:
				if (text2.StartsWith("weapons\\"))
				{
					Color lightGreen2 = Color.LightGreen;
					listViewItem.SubItems[2].ForeColor = lightGreen2;
				}
				break;
			case MODEL_TYPE.FASHION:
			{
				Color lightGreen = Color.LightGreen;
				listViewItem.SubItems[2].ForeColor = lightGreen;
				break;
			}
			}
		}
		if (num > 0)
		{
			listViewItem.ImageIndex = imageIndex;
		}
		else
		{
			listViewItem.ImageIndex = 2;
		}
		GC.KeepAlive(this);
		return listViewItem;
	}

	public string GetModelName(int index)
	{
		List<string> paths = Paths;
		string result = ((paths == null) ? "not loaded!" : paths[index]);
		GC.KeepAlive(this);
		return result;
	}

	public int GetModelIndex(string ModelName, [MarshalAs(UnmanagedType.U1)] bool bContains, int start_index)
	{
		if (CurrentPck == null)
		{
			return -1;
		}
		if (Paths == null)
		{
			SetModelType(model_type);
		}
		if (!string.IsNullOrWhiteSpace(ModelName))
		{
			List<string> paths = Paths;
			if (paths != null)
			{
				if (bContains)
				{
					int count = paths.Count;
					int num = start_index;
					if (start_index < count)
					{
						do
						{
							if (!RAE.RSGlobal.ContainsIgnoreCase(Paths[num], ModelName))
							{
								num++;
								continue;
							}
							GC.KeepAlive(this);
							return num;
						}
						while (num < count);
					}
					return -1;
				}
				int result = paths.IndexOf(ModelName);
				GC.KeepAlive(this);
				return result;
			}
		}
		return -1;
	}

	public void FilterPaths()
	{
		UpdateElementsModelsCache();
		List<string> list = new List<string>();
		List<string>.Enumerator enumerator = Paths.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				string current = enumerator.Current;
				if (!ModelsCache.ContainsKey(current))
				{
					list.Add(current);
				}
			}
			while (enumerator.MoveNext());
		}
		Paths = list;
	}

	private int ScanList(int l, string path, ref ITEMPOS ip)
	{
		int num = 0;
		int modelFieldIndex = DataFiles.Elements.Lists[l].ModelFieldIndex;
		int itemsCount = DataFiles.Elements.GetItemsCount(l);
		int num2 = 0;
		if (0 < itemsCount)
		{
			do
			{
				if (DataFiles.Elements.GetValue(l, num2, modelFieldIndex).ToLowerInvariant() == path)
				{
					num++;
					if (ip == null)
					{
						ip = new ITEMPOS(l, num2);
					}
				}
				num2++;
			}
			while (num2 < itemsCount);
		}
		GC.KeepAlive(this);
		return num;
	}

	public void Reset()
	{
		ModelFields = null;
		ModelsCache = null;
		CurrentPck = null;
		Paths = null;
		pck_name = null;
		if (PCKs.IsPckLoaded(CommonStorage.AParams.ModelsPckBaseName))
		{
			SetPackage(CommonStorage.AParams.ModelsPckBaseName);
		}
		GC.KeepAlive(this);
	}
}
