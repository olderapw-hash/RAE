using System;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using RAE;
using RAE_Extra;
using RSGlobal;

namespace UdE;

public class API
{
	private static string WindowName_RAE = "Universal Data Editor";

	private static RSWindow ElementsWindow = new RSWindow(WindowName_RAE, IsRAE: true);

	private unsafe static RAE_API_CONFIGURATION* ApiConf;

	public static bool bActivateAPI = true;

	public static GAMES_ENUM Game = GAMES_ENUM.PW;

	private static bool funcFinished = false;

	public static RSWindow SelectItemDialog;

	public static IntPtr SelectItemDialog_hWnd = default(IntPtr);

	public static IntPtr SID_OwnerForm_hWnd = default(IntPtr);

	public static Form SID_OwnerForm;

	public static bool bItemSelected = false;

	public static int SID_ItemID = 0;

	public static IntPtr ElementsWindowHandle
	{
		get
		{
			IntPtr result;
			if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
			{
				result = IntPtr.Zero;
			}
			else
			{
				global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
				result = GetElementsWindowHandleFromMap();
				global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
			}
			return result;
		}
	}

	public static bool IsElementsEditorRunning
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			IntPtr intPtr;
			if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
				intPtr = GetElementsWindowHandleFromMap();
				global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
			}
			return intPtr != IntPtr.Zero;
		}
	}

	public static IntPtr GetElementsWindowHandleSafe()
	{
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			return IntPtr.Zero;
		}
		global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
		IntPtr elementsWindowHandleFromMap = GetElementsWindowHandleFromMap();
		global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		return elementsWindowHandleFromMap;
	}

	private static void GetElementsWindowHandle()
	{
		IntPtr intPtr = GetElementsWindowHandleFromMap();
		if (intPtr == IntPtr.Zero)
		{
			intPtr = RunRaeIfNotRunning();
		}
		ElementsWindow.hWnd = intPtr;
		funcFinished = true;
	}

	private static IntPtr RunRaeIfNotRunning()
	{
		_ = ElementsWindow.GetHwnd() == IntPtr.Zero;
		return ElementsWindow.hWnd;
	}

	private unsafe static IntPtr GetElementsWindowHandleFromMap()
	{
		IntPtr result = IntPtr.Zero;
		IntPtr intPtr = global::RSGlobal.RSGlobal.OpenFileMapping(4, 0, "RAE_API_CONFIGURATION");
		if (intPtr != IntPtr.Zero)
		{
			IntPtr intPtr2 = global::RSGlobal.RSGlobal.MapViewOfFile(intPtr, 4, 0, 0, 4096);
			if (intPtr2 != IntPtr.Zero)
			{
				ApiConf = (RAE_API_CONFIGURATION*)intPtr2.ToPointer();
				int num = 0;
				do
				{
					IntPtr* ptr = (IntPtr*)(num + (byte*)ApiConf + 4);
					if (*ptr != IntPtr.Zero && global::RSGlobal.RSGlobal.IsWindowVisible(*ptr))
					{
						result = *ptr;
						if (((int*)(num + (byte*)ApiConf))[2] == (int)Game)
						{
							break;
						}
					}
					num += 20;
				}
				while (num < 200);
				global::RSGlobal.RSGlobal.UnmapViewOfFile(intPtr2);
			}
		}
		return result;
	}

	public static void ShowToolTipUnderCell(object sender, DataGridViewCellMouseEventArgs e, int id_column_index_1, int id_column_index_2, ItemType type_1, ItemType type_2)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (!(intPtr != IntPtr.Zero))
		{
			return;
		}
		DataGridView dataGridView = (DataGridView)sender;
		if (dataGridView.RowCount > 0 && e.RowIndex > -1 && (e.ColumnIndex == id_column_index_1 || e.ColumnIndex == id_column_index_2))
		{
			string s = dataGridView[e.ColumnIndex, e.RowIndex].Value.ToString();
			int result = 0;
			if (int.TryParse(s, out result) && result > 0)
			{
				ItemType type = ((e.ColumnIndex == id_column_index_1) ? type_1 : type_2);
				ShowToolTip(sender, type, result);
			}
			else
			{
				fHideToolTip();
			}
		}
		else
		{
			fHideToolTip();
		}
	}

	public static void ShowToolTipUnderCell(object sender, DataGridViewCellMouseEventArgs e, int id_column_index, ItemType type)
	{
		ShowToolTipUnderCell(sender, e, id_column_index, id_column_index, type, type);
	}

	public static void ShowToolTip(ItemType item_type, int ItemID)
	{
		ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SET_OWNER, 0, 0);
		ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SHOW_BY_ID, (int)item_type, ItemID);
	}

	public static void ShowToolTip(ItemType item_type, string ItemID)
	{
		int result = 0;
		int.TryParse(ItemID, out result);
		ShowToolTip(item_type, result);
	}

	public static void ShowToolTip(object sender, int ListIndex, int ItemIndex)
	{
		IntPtr handle = ((Control)sender).Handle;
		ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SET_OWNER, handle.ToInt32(), 0);
		ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SHOW, ListIndex, ItemIndex);
	}

	public static void ShowToolTip(object sender, ItemType type, int ItemID)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			IntPtr handle = ((Control)sender).Handle;
			ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SET_OWNER, handle.ToInt32(), 0);
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SHOW_BY_ID, (int)type, ItemID);
		}
	}

	public static void ShowToolTip(object sender, int ItemID)
	{
		ShowToolTip(sender, ItemType.All, ItemID);
	}

	public static void fHideToolTip()
	{
		ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_HIDE, 0, 0);
	}

	public static void SelectItem(int l, int e)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_SELECT_ITEM, l, e);
		}
	}

	public static void SelectItem(ItemType type, int ItemID)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_SELECT_ITEM_BY_ID, (int)type, ItemID);
		}
	}

	public static void SelectItem(int ItemID)
	{
		SelectItem(ItemType.All, ItemID);
	}

	public static void SelectField(int l, int e, int f)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_SELECT_FIELD_SET_ITEM, l, e);
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_SELECT_FIELD_SET_FIELD, f, 0);
		}
	}

	public static void CopyOctetToClipboard(ItemType type, int ItemID)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_UDE_COPYOCTET_TOCLIPBOARD, (int)type, ItemID);
		}
	}

	public static void ShowGShopEditor()
	{
		ElementsWindow.RAEArguments = "-gshop";
		ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SHOW_GSHOP, 0, 0);
	}

	public static void ShowNPCGenEditor()
	{
		ElementsWindow.RAEArguments = "-npcgen";
		ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SHOW_NPCGEN, 0, 0);
	}

	public static void ShowPckProtector()
	{
		ElementsWindow.RAEArguments = "-pck";
		ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SHOW_PCK_PROTECTOR, 0, 0);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ShowElementsEditor(string sArgs, [MarshalAs(UnmanagedType.U1)] bool bNewCopy, int iWait)
	{
		ElementsWindow.RAEArguments = sArgs;
		ElementsWindow.RunNewCopy = bNewCopy;
		ElementsWindow.iWait = iWait;
		bool flag;
		if (bNewCopy)
		{
			flag = RunRaeIfNotRunning() != IntPtr.Zero;
		}
		else
		{
			IntPtr intPtr;
			if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
			{
				intPtr = IntPtr.Zero;
			}
			else
			{
				global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
				intPtr = GetElementsWindowHandleFromMap();
				global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
			}
			flag = intPtr != IntPtr.Zero;
		}
		if (flag)
		{
			if (!sArgs.Contains("-minimized") && !bNewCopy)
			{
				ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SHOW_WINDOW, 0, 0);
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ShowElementsEditor(string sArgs, [MarshalAs(UnmanagedType.U1)] bool bNewCopy)
	{
		return ShowElementsEditor(sArgs, bNewCopy, 0);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool SetSetting(UDE_SETTING_ID setting_id, int value)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			return ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SET_SETTING, (int)setting_id, value) == 1;
		}
		return false;
	}

	public static int SendMessage(IntPtr hWnd, int message)
	{
		return global::RSGlobal.RSGlobal.SendMessage(hWnd, message, 0, 0);
	}

	public static int SendMessage(int message)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			return ElementsWindow.SendMessage(message, 0, 0);
		}
		return -1;
	}

	public unsafe ValueType GenerateOctets(int ItemID)
	{
		ValueType result = null;
		ITEMOCTETS value = default(ITEMOCTETS);
		Unsafe.InitBlock(ref Unsafe.As<ITEMOCTETS, byte>(ref value), 0, 1556u);
		if (GenerateOctetsUnmanaged(ItemID, ref value))
		{
			ITEM_DATA iTEM_DATA = new ITEM_DATA
			{
				max_count = *(int*)(&value),
				proc_type = Unsafe.As<ITEMOCTETS, int>(ref Unsafe.AddByteOffset(ref value, (IntPtr)4)),
				mask = Unsafe.As<ITEMOCTETS, int>(ref Unsafe.AddByteOffset(ref value, (IntPtr)8))
			};
			int num = Unsafe.As<ITEMOCTETS, int>(ref Unsafe.AddByteOffset(ref value, (IntPtr)12));
			iTEM_DATA.octet = new byte[num];
			Marshal.Copy((IntPtr)Unsafe.AsPointer(ref Unsafe.AddByteOffset(ref value, (IntPtr)16)), iTEM_DATA.octet, 0, num);
			result = iTEM_DATA;
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private static bool GenerateOctetsUnmanaged(int ItemID, ref ITEMOCTETS ItemOctets)
	{
		if (ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_GENERATE_OCTETS, ItemID, 0) > 0)
		{
			MemoryMappedViewStream memoryMappedViewStream = MemoryMappedFile.OpenExisting("UdE_Octets").CreateViewStream();
			byte[] buffer = new byte[1556];
			memoryMappedViewStream.Read(buffer, 0, 1556);
			memoryMappedViewStream.Close();
			return true;
		}
		return false;
	}

	public static string GetItemNameByID(ItemType item_type, int ItemID)
	{
		if (ItemID == 0)
		{
			return "None";
		}
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (!(intPtr != IntPtr.Zero))
		{
			return "RAE NOT FOUND";
		}
		string result = "";
		int num = ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_RAE_GETITEMNAME_BYID, (int)item_type, ItemID);
		if (num <= 0)
		{
			result = ((num != -1) ? "Error!" : "NOT FOUND!");
		}
		else
		{
			IntPtr intPtr2 = global::RSGlobal.RSGlobal.OpenFileMapping(6, 0, "RAE_GetItemName");
			if (intPtr2 != IntPtr.Zero)
			{
				IntPtr intPtr3 = global::RSGlobal.RSGlobal.MapViewOfFile(intPtr2, 983071, 0, 0, 66);
				if (intPtr3 != IntPtr.Zero)
				{
					result = Marshal.PtrToStringUni(intPtr3);
					global::RSGlobal.RSGlobal.UnmapViewOfFile(intPtr3);
				}
				global::RSGlobal.RSGlobal.CloseHandle(intPtr2);
			}
		}
		return result;
	}

	public static string GetItemNameByID(ItemType item_type, string ItemID)
	{
		int result = 0;
		int.TryParse(ItemID, out result);
		return GetItemNameByID(item_type, result);
	}

	public static IdAndNameManaged[] GetItemNameByID_Multi(ItemType item_type, int[] IDs)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (!(intPtr != IntPtr.Zero))
		{
			return null;
		}
		MemoryMappedFile memoryMappedFile = MemoryMappedFile.CreateOrOpen("RAE_GetItemNameMulti_" + 0u, 4080002L);
		MemoryMappedViewAccessor memoryMappedViewAccessor = memoryMappedFile.CreateViewAccessor();
		int structure = IDs.Length;
		memoryMappedViewAccessor.Write(0L, ref structure);
		memoryMappedViewAccessor.WriteArray(4L, IDs, 0, IDs.Length);
		((IDisposable)memoryMappedViewAccessor).Dispose();
		IdAndNameManaged[] array = null;
		if (ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_RAE_GETITEMNAME_BYID_MULTI, (int)item_type, 0) > 0)
		{
			MemoryMappedViewStream memoryMappedViewStream = memoryMappedFile.CreateViewStream();
			BinaryReader binaryReader = new BinaryReader(memoryMappedViewStream);
			int num = binaryReader.ReadInt32();
			array = new IdAndNameManaged[num];
			int num2 = 0;
			if (0 < num)
			{
				do
				{
					array[num2].item_id = binaryReader.ReadInt32();
					array[num2].name = binaryReader.ReadBytes(64);
					num2++;
				}
				while (num2 < num);
			}
			binaryReader.Close();
			memoryMappedViewStream.Close();
		}
		return array;
	}

	public static string GetClassName(int ClassID)
	{
		if (ClassID == 0)
		{
			return "None";
		}
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (!(intPtr != IntPtr.Zero))
		{
			return "RAE NOT FOUND";
		}
		string result = "";
		if (ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_RAE_GETCLASSNAME, 0, ClassID) > 0)
		{
			IntPtr intPtr2 = global::RSGlobal.RSGlobal.OpenFileMapping(6, 0, "RAE_GetClassName");
			if (intPtr2 != IntPtr.Zero)
			{
				IntPtr intPtr3 = global::RSGlobal.RSGlobal.MapViewOfFile(intPtr2, 983071, 0, 0, 1026);
				if (intPtr3 != IntPtr.Zero)
				{
					result = Marshal.PtrToStringUni(intPtr3);
					global::RSGlobal.RSGlobal.UnmapViewOfFile(intPtr3);
				}
				global::RSGlobal.RSGlobal.CloseHandle(intPtr2);
			}
		}
		else
		{
			result = "Error!";
		}
		return result;
	}

	public static ELEMENTS_ITEM GetItemByID(ItemType item_type, int ItemID, int Width, int Height)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (!(intPtr != IntPtr.Zero))
		{
			return null;
		}
		object obj = null;
		ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_RAE_GETITEM_BYID_SET_SIZE, Width, Height);
		int num = ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_RAE_GETITEM_BYID, (int)item_type, ItemID);
		if (num > 0)
		{
			MemoryMappedViewStream memoryMappedViewStream = MemoryMappedFile.OpenExisting("RAE_GetItem").CreateViewStream();
			byte[] array = new byte[num];
			memoryMappedViewStream.Read(array, 0, num);
			obj = BinarySerializerSafe.DeserializeStruct<ELEMENTS_ITEM>(array);
			memoryMappedViewStream.Close();
		}
		return (ELEMENTS_ITEM)obj;
	}

	public static ELEMENTS_ITEM GetItemByID(ItemType item_type, int ItemID)
	{
		return GetItemByID(item_type, ItemID, 16, 16);
	}

	public static Bitmap LoadImageW(byte[] bytes)
	{
		MemoryStream memoryStream = new MemoryStream(bytes);
		Bitmap result = new Bitmap(memoryStream);
		memoryStream.Close();
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsSelectItemDialogCreated()
	{
		int num = ((SelectItemDialog_hWnd != IntPtr.Zero && global::RSGlobal.RSGlobal.IsWindowEnabled(SelectItemDialog_hWnd)) ? 1 : 0);
		return (byte)num != 0;
	}

	public static IntPtr CreateSelectItemDialog(Form OwnerForm)
	{
		SID_OwnerForm = OwnerForm;
		return CreateSelectItemDialog(OwnerForm.Handle);
	}

	public static IntPtr CreateSelectItemDialog(IntPtr OwnerHandle)
	{
		SelectItemDialog_hWnd = IntPtr.Zero;
		SID_OwnerForm_hWnd = OwnerHandle;
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			SelectItemDialog_hWnd = (IntPtr)ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SID_CREATE, (int)OwnerHandle, 1);
			if (SelectItemDialog_hWnd != IntPtr.Zero)
			{
				SelectItemDialog = new RSWindow(SelectItemDialog_hWnd);
			}
			else
			{
				MessageBox.Show("RAE bridge is unavailable!", "RAE API");
			}
		}
		else
		{
			MessageBox.Show("RAE window not found!", "RAE API");
		}
		return SelectItemDialog_hWnd;
	}

	public static int ShowSelectItemDialogByID(ItemType item_type, int current_id)
	{
		int result_l = -1;
		int[] array = ShowSelectItemDialogByID_Map(item_type, current_id, bMultiSelect: false, ref result_l);
		int result = -1;
		if (array != null)
		{
			result = array[0];
		}
		return result;
	}

	public static int[] ShowSelectItemDialogByID_Map(ItemType item_type, int current_id, [MarshalAs(UnmanagedType.U1)] bool bMultiSelect, ref int result_l)
	{
		int[] array = null;
		if (IsSelectItemDialogCreated())
		{
			if (SID_OwnerForm != null)
			{
				SID_OwnerForm.Enabled = false;
			}
			else
			{
				global::RSGlobal.RSGlobal.EnableWindow(SID_OwnerForm_hWnd, bEnable: false);
			}
			bItemSelected = false;
			SID_ItemID = 0;
			MemoryMappedFile memoryMappedFile = MemoryMappedFile.CreateOrOpen("UdE_SID_" + SelectItemDialog_hWnd, 20012L);
			MemoryMappedViewStream memoryMappedViewStream = memoryMappedFile.CreateViewStream();
			memoryMappedViewStream.Write(new byte[4], 0, 4);
			memoryMappedViewStream.Close();
			int msg = (bMultiSelect ? global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID_MULTI : global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID);
			switch (SelectItemDialog.SendMessage(msg, (int)item_type, current_id))
			{
			case 1:
			{
				if (!bItemSelected)
				{
					do
					{
						global::RSGlobal.RSGlobal.Sleep(10);
						Application.DoEvents();
					}
					while (global::RSGlobal.RSGlobal.IsWindowVisible(SelectItemDialog_hWnd) && !bItemSelected);
				}
				BinaryReader binaryReader = new BinaryReader(memoryMappedFile.CreateViewStream());
				bItemSelected = binaryReader.ReadInt32() == 1;
				if (!bItemSelected)
				{
					break;
				}
				result_l = binaryReader.ReadInt32();
				int num = binaryReader.ReadInt32();
				array = new int[num];
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						array[num2] = binaryReader.ReadInt32();
						num2++;
					}
					while (num2 < num);
				}
				binaryReader.Close();
				break;
			}
			case -1:
				MessageBox.Show("Old elemenets.data file version!", "RAE API");
				break;
			}
			((IDisposable)memoryMappedFile).Dispose();
			if (SID_OwnerForm != null)
			{
				SID_OwnerForm.Enabled = true;
			}
			else
			{
				global::RSGlobal.RSGlobal.EnableWindow(SID_OwnerForm_hWnd, bEnable: true);
			}
		}
		else
		{
			MessageBox.Show("RAE window not found!", "RAE API");
		}
		return array;
	}

	public static void ShowTaskToolTip(object sender, byte[] task_bytes, int task_version, int task_id, int id_space)
	{
		if (task_bytes == null)
		{
			return;
		}
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero && !global::RSGlobal.RSGlobal.ShowTaskToolTip)
		{
			global::RSGlobal.RSGlobal.ShowTaskToolTip = true;
			if ((nint)task_bytes.LongLength > 0)
			{
				MemoryMappedViewAccessor memoryMappedViewAccessor = MemoryMappedFile.CreateOrOpen("RAE_TaskToolTip", 64000L).CreateViewAccessor();
				memoryMappedViewAccessor.WriteArray(0L, task_bytes, 0, task_bytes.Length);
				((IDisposable)memoryMappedViewAccessor).Dispose();
				IntPtr handle = ((Control)sender).Handle;
				ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_TOOLTIP_SET_OWNER, handle.ToInt32(), 0);
				ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_TASKS_TOOLTIP_SHOW, task_version, task_bytes.Length);
			}
			else if (task_id != 0)
			{
				ShowBackgroundMessage(151, 4000);
			}
			else
			{
				fHideToolTip();
			}
			global::RSGlobal.RSGlobal.ShowTaskToolTip = false;
		}
	}

	public static void ShowTaskToolTip(object sender, byte[] task_bytes, int task_version, int task_id)
	{
		ShowTaskToolTip(sender, task_bytes, task_version, task_id, -1);
	}

	public static int ShowSelectItemDialogByID_WM(ItemType item_type, int current_id)
	{
		if (IsSelectItemDialogCreated())
		{
			if (SID_OwnerForm != null)
			{
				SID_OwnerForm.Enabled = false;
			}
			bItemSelected = false;
			SelectItemDialog.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID, (int)item_type, current_id);
			if (!bItemSelected)
			{
				do
				{
					Application.DoEvents();
				}
				while (!bItemSelected);
			}
			if (SID_OwnerForm != null)
			{
				SID_OwnerForm.Enabled = true;
			}
		}
		else
		{
			MessageBox.Show("RAE window not found!");
		}
		return SID_ItemID;
	}

	public static void DestroySelectItemDialog()
	{
		if (IsSelectItemDialogCreated())
		{
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_UDE_SID_DESTROY, (int)SelectItemDialog_hWnd, 0);
			SelectItemDialog = null;
			SelectItemDialog_hWnd = IntPtr.Zero;
		}
	}

	public static void SID_ItemSelected_Callback(int ItemID)
	{
		SID_OwnerForm.Enabled = true;
		SID_ItemID = ItemID;
		bItemSelected = true;
	}

	public static void OpenFile(string FileName)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			BinaryWriter binaryWriter = new BinaryWriter(MemoryMappedFile.CreateOrOpen("RAE_OpenFile", 1024L).CreateViewStream());
			binaryWriter.Write(FileName);
			binaryWriter.Close();
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_RAE_OPEN_FILE, 0, 0);
		}
	}

	public static void ShowBackgroundMessage(int str_id, int ShowTime)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_RAE_SHOWBACKGROUNDMESSAGE, str_id, ShowTime);
		}
	}

	public static void ShowBackgroundMessage(int str_id)
	{
		ShowBackgroundMessage(str_id, 4000);
	}

	public static void ShowBackgroundMessage(string message, [MarshalAs(UnmanagedType.U1)] bool IsAlert, int ShowTime)
	{
		IntPtr intPtr;
		if (global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe)
		{
			intPtr = IntPtr.Zero;
		}
		else
		{
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = true;
			intPtr = GetElementsWindowHandleFromMap();
			global::RSGlobal.RSGlobal.locker_GetElementsWindowHandleSafe = false;
		}
		if (intPtr != IntPtr.Zero)
		{
			BinaryWriter binaryWriter = new BinaryWriter(MemoryMappedFile.CreateOrOpen("RAE_ShowBackgroundMessage", 1024L).CreateViewStream());
			binaryWriter.Write(message);
			binaryWriter.Close();
			int wParam = (IsAlert ? 1 : 0);
			ElementsWindow.PostMessage(global::RSGlobal.RSGlobal.WM_RAE_SHOWBACKGROUNDMESSAGE, wParam, ShowTime);
		}
	}

	public static void ShowBackgroundMessage(string message)
	{
		ShowBackgroundMessage(message, IsAlert: false, 4000);
	}

	public static void ExportToTable()
	{
		if (ShowElementsEditor("", bNewCopy: false, 0))
		{
			ElementsWindow.SendMessage(global::RSGlobal.RSGlobal.WM_UDE_EXPORT_TO_TABLE, 0, 0);
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsAdmin()
	{
		return global::RSGlobal.RSGlobal.IsUserAnAdmin();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool RegisterUdeProtocol([MarshalAs(UnmanagedType.U1)] bool bRefreshAssocs)
	{
		if (!global::RSGlobal.RSGlobal.IsUserAnAdmin())
		{
			return false;
		}
		RegisterProtocol("ude");
		RegisterProtocol("rae");
		if (bRefreshAssocs)
		{
			IntPtr zero = IntPtr.Zero;
			global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero, zero);
		}
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool RegisterProtocol(string UrlProtocol)
	{
		if (Registry.ClassesRoot.OpenSubKey(UrlProtocol) != null)
		{
			Registry.ClassesRoot.DeleteSubKeyTree(UrlProtocol);
		}
		Registry.ClassesRoot.CreateSubKey(UrlProtocol);
		RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey(UrlProtocol);
		registryKey.SetValue("", "URL: RAE protocol");
		registryKey.SetValue("URL Protocol", "");
		registryKey.CreateSubKey("DefaultIcon").SetValue("", Application.ExecutablePath);
		registryKey = registryKey.CreateSubKey("shell\\open\\command");
		registryKey.SetValue("", string.Concat("\"" + Application.ExecutablePath, "\" %1"));
		registryKey.Close();
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool RegisterExtension(string ExtensionName, string Extension, string FileName, string Description, string FileIcon, string FriendlyTypeName)
	{
		if (!global::RSGlobal.RSGlobal.IsUserAnAdmin())
		{
			return false;
		}
		string text = "\"";
		FileName = string.Concat(text + FileName, text);
		if (FileIcon == null)
		{
			FileIcon = FileName + ",0";
		}
		DeleteWin7Assocs("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\FileExts\\", Extension);
		DeleteWin7Assocs("Software\\Microsoft\\Windows\\Roaming\\OpenWith\\FileExts\\", Extension);
		if (Registry.ClassesRoot.OpenSubKey(ExtensionName) != null)
		{
			Registry.ClassesRoot.DeleteSubKeyTree(ExtensionName);
		}
		if (Registry.ClassesRoot.OpenSubKey(Extension) != null)
		{
			Registry.ClassesRoot.DeleteSubKeyTree(Extension);
		}
		RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey(ExtensionName);
		registryKey.SetValue("", Description);
		registryKey.SetValue("FriendlyTypeName", FriendlyTypeName);
		registryKey.CreateSubKey("DefaultIcon").SetValue("", FileIcon);
		registryKey.CreateSubKey("shell\\open\\command").SetValue("", FileName + " \"%1\"");
		Registry.ClassesRoot.CreateSubKey(Extension).SetValue("", ExtensionName);
		return true;
	}

	public static void DeleteWin7Assocs(string rPath, string Extention)
	{
		if (Registry.CurrentUser.OpenSubKey(rPath + Extention) == null)
		{
			return;
		}
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(rPath + Extention, writable: true);
		string[] subKeyNames = registryKey.GetSubKeyNames();
		int num = 0;
		if (0 < (nint)subKeyNames.LongLength)
		{
			do
			{
				registryKey.DeleteSubKey(subKeyNames[num]);
				num++;
			}
			while (num < (nint)subKeyNames.LongLength);
		}
		Registry.CurrentUser.OpenSubKey(rPath.Substring(0, rPath.Length - 1), writable: true).DeleteSubKeyTree(Extention);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool AddContextMenu(string ExtentionName, string ContextTitle, string Command)
	{
		if (!global::RSGlobal.RSGlobal.IsUserAnAdmin())
		{
			return false;
		}
		if (!Command.Contains("\""))
		{
			Command = string.Concat("\"" + Command, "\" \"%1\"");
		}
		RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(ExtentionName);
		if (registryKey != null)
		{
			RegistryKey registryKey2 = registryKey.OpenSubKey("shell", writable: true);
			if (registryKey2 != null)
			{
				if (registryKey2.OpenSubKey(ContextTitle) != null)
				{
					registryKey2.DeleteSubKeyTree(ContextTitle);
				}
				registryKey2.CreateSubKey(ContextTitle + "\\command").SetValue("", Command);
				return true;
			}
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool AssocDataFiles([MarshalAs(UnmanagedType.U1)] bool bRefreshAssocs)
	{
		string text = "AngelicaDatabaseFile";
		string text2 = Application.StartupPath + "\\Angelica Editor.exe";
		if (RegisterExtension(text, ".data", text2, "Rody's Angelica Editor", Application.StartupPath + "\\icon.ico", "Angelica Database File") && AddContextMenu(text, "Open with Rody's Angelica Editor", text2))
		{
			if (bRefreshAssocs)
			{
				IntPtr zero = IntPtr.Zero;
				global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero, zero);
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool AssocProfileFiles([MarshalAs(UnmanagedType.U1)] bool bRefreshAssocs)
	{
		string text = "RAEProjectFile";
		string text2 = Application.StartupPath + "\\Angelica Editor.exe";
		if (RegisterExtension(text, ".raeprofile", text2, "Rody's Angelica Editor", null, "Universal Data EditorProfile File") && RegisterExtension(text, ".udeprofile", text2, "Rody's Angelica Editor", null, "Universal Data EditorProfile File") && RegisterExtension(text, ".rae", text2, "Rody's Angelica Editor", null, "Universal Data EditorProject") && AddContextMenu(text, "Open with Rody's Angelica Editor", text2))
		{
			if (bRefreshAssocs)
			{
				IntPtr zero = IntPtr.Zero;
				global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero, zero);
			}
			return true;
		}
		return false;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool AssocItemsFiles([MarshalAs(UnmanagedType.U1)] bool bRefreshAssocs)
	{
		string text = Application.StartupPath + "\\Angelica Editor.exe";
		string text2 = "Add to RAE";
		string friendlyTypeName = "Universal Data EditorData Container";
		string description = "RAE Data Container";
		string extension = ".raedata";
		string text3 = "RAEDataFile";
		if (!RegisterExtension(text3, extension, text, description, null, friendlyTypeName))
		{
			goto IL_01dc;
		}
		bool flag;
		if (text2 != null)
		{
			if (!AddContextMenu(text3, text2, text))
			{
				goto IL_01dc;
			}
			if (bRefreshAssocs)
			{
				IntPtr zero = IntPtr.Zero;
				global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero, zero);
			}
			flag = true;
		}
		else
		{
			flag = true;
		}
		goto IL_0148;
		IL_01dc:
		flag = false;
		goto IL_0148;
		IL_01f0:
		int num = 0;
		goto IL_01e5;
		IL_0148:
		string text4 = "Add to RAE";
		string friendlyTypeName2 = "Universal Data EditorItems File";
		string description2 = "RAE Items File";
		string extension2 = ".aeitems";
		string text5 = "RAEItemsFile";
		int num2;
		if (RegisterExtension(text5, extension2, text, description2, null, friendlyTypeName2))
		{
			if (text4 != null)
			{
				if (!AddContextMenu(text5, text4, text))
				{
					goto IL_013f;
				}
				if (bRefreshAssocs)
				{
					IntPtr zero2 = IntPtr.Zero;
					global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero2, zero2);
				}
			}
			if (flag)
			{
				num2 = 1;
				goto IL_00a0;
			}
		}
		goto IL_013f;
		IL_013f:
		num2 = 0;
		goto IL_00a0;
		IL_01e5:
		return (byte)num != 0;
		IL_00a0:
		bool flag2 = (byte)num2 != 0;
		string text6 = "Add to RAE";
		string friendlyTypeName3 = "Universal Data EditorItems File (old)";
		string description3 = "RAE Items Old";
		string extension3 = ".udeitems";
		string text7 = "RAEItemsFileOld";
		if (RegisterExtension(text7, extension3, text, description3, null, friendlyTypeName3))
		{
			if (text6 != null)
			{
				if (!AddContextMenu(text7, text6, text))
				{
					goto IL_01f0;
				}
				if (bRefreshAssocs)
				{
					IntPtr zero3 = IntPtr.Zero;
					global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero3, zero3);
				}
			}
			if (flag2)
			{
				num = 1;
				goto IL_01e5;
			}
		}
		goto IL_01f0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool AssocSkiAndEcmFiles([MarshalAs(UnmanagedType.U1)] bool bRefreshAssocs)
	{
		string text = Application.StartupPath + "\\Angelica Editor.exe";
		string text2 = "View in RAE";
		string friendlyTypeName = "Universal Data EditorModel Viewer by JoLan";
		string description = "RAE Model Viewer";
		string extension = ".ski";
		string text3 = "SKIModelFile";
		int num;
		if (RegisterExtension(text3, extension, text, description, null, friendlyTypeName))
		{
			if (text2 != null)
			{
				if (!AddContextMenu(text3, text2, text))
				{
					goto IL_0110;
				}
				if (bRefreshAssocs)
				{
					IntPtr zero = IntPtr.Zero;
					global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero, zero);
				}
			}
			string text4 = "View in RAE";
			string friendlyTypeName2 = "Universal Data EditorModel Viewer by JoLan";
			string description2 = "RAE Model Viewer";
			string extension2 = ".ecm";
			string text5 = "ECMModelFile";
			if (RegisterExtension(text5, extension2, text, description2, null, friendlyTypeName2))
			{
				if (text4 != null)
				{
					if (!AddContextMenu(text5, text4, text))
					{
						goto IL_0110;
					}
					if (bRefreshAssocs)
					{
						IntPtr zero2 = IntPtr.Zero;
						global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero2, zero2);
					}
				}
				num = 1;
				goto IL_0116;
			}
		}
		goto IL_0110;
		IL_0110:
		num = 0;
		goto IL_0116;
		IL_0116:
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool AssocFiles(string ExtentionName, string Extension, string ProgramPath, string Title, string Description, string ContextMenuText, [MarshalAs(UnmanagedType.U1)] bool bRefreshAssocs)
	{
		if (RegisterExtension(ExtentionName, Extension, ProgramPath, Title, null, Description))
		{
			if (ContextMenuText == null)
			{
				return true;
			}
			if (AddContextMenu(ExtentionName, ContextMenuText, ProgramPath))
			{
				if (bRefreshAssocs)
				{
					IntPtr zero = IntPtr.Zero;
					global::RSGlobal.RSGlobal.SHChangeNotify(134217728, 0, zero, zero);
				}
				return true;
			}
		}
		return false;
	}
}
