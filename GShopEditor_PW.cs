using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using FastImageSelector;
using RAE;
using RSGlobal;

public class GShopEditor_PW : Form
{
	public enum FILTER_MODE
	{
		None,
		Search,
		NotFoundedItems,
		WithCount0,
		NotFoundedIcons,
		WithVeryLongName,
		WithFullDescription,
		WithBuggedPileNum,
		WithEqualsItemID,
		WithEqualsItemName,
		ShowFashionSubCat9
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct MCOLUMNS
	{
		public static int uid = 0;

		public static int id = 1;

		public static int icon = 2;

		public static int name = 3;

		public static int count = 4;

		public static int price = 5;

		public static int n = 6;
	}

	public enum CONTROL_TYPE
	{
		Client = -1,
		Server
	}

	public PCK_LIST PCKs;

	public bool OriginalOrderChanged;

	public int GoodsCounter;

	public int FocusedCatDeep;

	public FILTER_MODE FilterMode;

	public List<int> SearchResults;

	public SettingsClass Profile;

	public bool LoadingComplete;

	public Form ElementsWindow;

	public ItemsToolTip ItemsToolTip1;

	public bool bSurfacesLoaded;

	public ICONS ShopIcons;

	public IconsWindow ShopIconsWindow;

	public bool IsFileChanged;

	public bool DontChange;

	public eListCollection eLC;

	public ItemsWindow ItemsWindow1;

	public TasksWindow TasksWindow1;

	public CommonStorage CStorage;

	public int SelectedItemIndex;

	public GSHOP_ITEM_PW pwGItem;

	public int RowIndexUnderCursor;

	public int SelectedCatIndex;

	public int SelectedSubCatIndex;

	public bool bFashionSubCat9Exists = false;

	public bool WindowLoaded = false;

	public string FileName;

	private Button cmdAddItem;

	private Button cmdSearch;

	private TextBox txtSearch;

	private ToolTip bmToolTip;

	private DataGridViewEx dgwItems1;

	private Button cmdDeleteItem;

	private ToolStripSeparator toolStripMenuItem2;

	private ToolStripMenuItem mnuExit;

	private Panel Content;

	private GroupBox grpData;

	private PictureBox ItemIcon;

	private TextBox sName;

	private PictureBox ShopItemIcon;

	private NumericUpDownEx ItemID;

	private Button cmdPasteColorTag;

	private TextBox sDescription;

	private BackgroundWorker bwLoadShopIcons;

	private TextBox sIconPath;

	private Label lblIcon;

	private CheckBox IsHide;

	private GroupBox grpGoods;

	private NumericUpDownEx Price;

	private Label lblPrice;

	private Label lblItem;

	private TextBox ItemName;

	private NumericUpDownEx Count;

	private Label lblAmount;

	private Label lblDuration;

	private GroupBox grpDescription;

	private GroupBox grpAdvanced;

	private GroupBox grpGift;

	private PictureBox GiftIcon;

	private NumericUpDownEx GiftID;

	private ToolTip toolTip;

	private Label lblSellEnd;

	private DateTimePicker ExpireDate;

	private DateTimePicker StartDate;

	private Label lblSellStart;

	private Timer tmrItemsToolTip;

	private ColorDialog colordialog;

	private StatusStrip statusStrip1;

	private ToolStripProgressBar progress;

	private ToolStripStatusLabel staItemsCount;

	private ContextMenuStrip contextMenuStrip_Items;

	private ToolStripMenuItem mnuClone;

	private ToolStripMenuItem mnuDelete;

	private ToolStripSeparator toolStripMenuItem3;

	private ToolStripMenuItem mnuGoTo;

	private TextBox Duration;

	private Button cmdForever;

	private Button cmdMonth;

	private Button cmdDay;

	private Button cmdHour;

	private ComboBox Status;

	private Label lblStatus;

	private GroupBox grpCat;

	private Button cmdChangeCat;

	private TextBox txtCat;

	private NumericUpDownEx LogPrice;

	private Label lblGiftPrice;

	private NumericUpDownEx GiftCount;

	private Label lblGiftCount;

	private TextBox GiftDuration;

	private ComboBox ControlType;

	private Label label3;

	private ToolStripMenuItem mnuSaveToGshopSev;

	private ToolStripMenuItem mnuEdit;

	private NumericUpDownEx Flags;

	private Label label4;

	private NumericUpDownEx Day;

	private Label label5;

	private TableLayoutPanel tblCats;

	private RadioButton optAllSubCats;

	private RadioButton optSubCat7;

	private RadioButton optSubCat6;

	private RadioButton optSubCat5;

	private RadioButton optSubCat4;

	private RadioButton optSubCat3;

	private RadioButton optSubCat2;

	private RadioButton optSubCat1;

	private RadioButton optSubCat0;

	private RadioButton optAllCats;

	private RadioButton optCat7;

	private RadioButton optCat6;

	private RadioButton optCat5;

	private RadioButton optCat4;

	private RadioButton optCat3;

	private RadioButton optCat2;

	private RadioButton optCat1;

	private RadioButton optCat0;

	private ToolStripMenuItem mnuSearch;

	private CheckBox chkEnabeOrder;

	private ToolStripMenuItem mnuActiveSaleOption;

	private ToolStripMenuItem mnuSaleOption0;

	private ToolStripMenuItem mnuView;

	private ToolStripMenuItem mnuShowExtraOptions;

	private GroupBox grpParamsInElements;

	private Button cmdGoToItem;

	private NumericUpDownEx PileNumMax;

	private Label lblPileNumMax;

	private NumericUpDownEx BuyPrice;

	private Label lblBuyPrice;

	private NumericUpDownEx SellPrice;

	private Label lblSellPrice;

	private ToolStripSeparator toolStripMenuItem5;

	private ToolStripSeparator toolStripMenuItem4;

	private ToolStripMenuItem mnuExportSelectedItems;

	private ToolStripMenuItem mnuExport;

	private ToolStripMenuItem mnuImport;

	private ToolStripMenuItem mnuSaleOption1;

	private ToolStripMenuItem mnuSaleOption2;

	private ToolStripMenuItem mnuSaleOption3;

	private ToolStripMenuItem mnuUndo;

	private ToolStripMenuItem mnuRedo;

	private ToolStripSeparator toolStripMenuItem6;

	private ToolStripSeparator toolStripMenuItem7;

	private ToolStripMenuItem mnuChangeCat;

	private ToolStripSeparator toolStripMenuItem8;

	private ToolStripMenuItem mnuSetNamesByGoodsNames;

	private ToolStripMenuItem mnuSettings;

	private ToolStripMenuItem mnuAutoSetName;

	private ToolStripMenuItem mnuAutoSetDescription;

	private ToolStripMenuItem mnuSetItemDescriptionByGoodsDescription;

	private ToolStripSeparator toolStripMenuItem9;

	private Button cmdDefault;

	private ToolStripSeparator toolStripMenuItem10;

	private ToolStripMenuItem mnuAddFromElements;

	private Button cmdAddFromElements;

	private Button cmdRefreshItems;

	private ToolStripMenuItem mnuAdvancedPriceChanger;

	private ToolStripMenuItem mnuAnalysis;

	private ToolStripMenuItem mnuShowJustNotFoundedItems;

	private ToolStripMenuItem mnuShowItemsWithCount0;

	private ToolStripMenuItem mnuShowNotFoundIcons;

	private ToolStripMenuItem mnuShowItemsWithVeryLongName;

	private ToolStripMenuItem mnuShowItemWithFullDescription;

	private ToolStripMenuItem mnuShowItemsWithBuggedPileNum;

	private ToolStripMenuItem mnuAutoRecalculatePrice;

	private ToolStripSeparator toolStripMenuItem11;

	private ToolStripSeparator toolStripMenuItem12;

	private ToolStripSeparator toolStripMenuItem13;

	private ToolStripMenuItem mnuShowPileNumBuyCount;

	private ToolStripMenuItem mnuGoToItemCat;

	private ToolStripMenuItem mnuAutoFixAllBugs;

	private ToolStripSeparator toolStripMenuItem14;

	private ToolStripMenuItem mnuAutoSetCatForImportedStyles;

	private Button cmdGoToItemCat;

	private RadioButton optFilter;

	private ToolStripSeparator toolStripMenuItem15;

	private ToolStripMenuItem mnuSetDiscount10;

	private ToolStripMenuItem mnuSetDiscount20;

	private ToolStripMenuItem mnuSetDiscount30;

	private ToolStripMenuItem mnuSetDiscount50;

	private ToolStripMenuItem mnuSetDiscount90;

	private ToolStripSeparator toolStripMenuItem16;

	private ToolStripMenuItem mnuAAutoFixAllBugs;

	private ContextMenuStrip contextMenuStrip_Cats;

	private ToolStripMenuItem mnuRenameCat;

	private TextBox txtCatName;

	private ContextMenuStrip contextMenuStrip_SubCats;

	private ToolStripMenuItem mnuRenameSubCat;

	private ToolStripSeparator csep1;

	private Timer tmrDoubleClickTimeOut;

	private ToolStripSeparator toolStripMenuItem17;

	private ToolStripMenuItem mnuRemoveAllSubCatsAndItems;

	private ToolStripMenuItem mnuRemoveSubCatAndItems;

	private ToolStripMenuItem mnuShowItemsWithEqualsID;

	private ToolStripMenuItem mnuDeleteSubCat;

	private ToolStripMenuItem mnuExportGShop;

	private ToolStripMenuItem mnuExportTo1_4_4;

	private ToolStripMenuItem mnuExportTo1_4_2;

	private ToolStripMenuItem mnuExportTo1_2_6;

	private ToolStripMenuItem mnuOpenAs;

	private ToolStripMenuItem mnuOpenAs_1_2_6;

	private ToolStripSeparator toolStripMenuItem1;

	private ToolStripMenuItem mnuOpenAs_1_4_2_v27;

	private ToolStripMenuItem mnuOpenAs_1_4_2_v29;

	private ToolStripSeparator toolStripMenuItem20;

	private ToolStripMenuItem mnuOpenAs_1_4_4;

	private ToolStripMenuItem mnuShowItemsWithEqualsName;

	private Timer tmrItemsDragDrop;

	private ToolStrip ToolBar;

	private ToolStripButton mbBack;

	private ToolStripButton mbForward;

	private ToolStripSeparator toolStripSeparator6;

	private ToolStripButton mbOpen;

	private ToolStripButton mbSave;

	private ToolStripSeparator toolStripSeparator10;

	private ToolStripButton mbImport;

	private ToolStripSeparator toolStripSeparator14;

	private ToolStripSplitButton mbUndo;

	private ToolStripSplitButton mbRedo;

	private ToolStripSeparator toolStripSeparator12;

	private ToolStripButton mbSettings;

	private ToolStripButton mbExport;

	private ToolStripMenuItem mnuMoveItems;

	private ToolStripMenuItem mnuMoveToFirstPlace;

	private ToolStripMenuItem mnuMoveToEnd;

	private ToolStripSeparator toolStripMenuItem18;

	private ToolStripMenuItem mnuAdvancedMoving;

	private TableLayoutPanel tblItems;

	private DataGridViewEx dgwItems2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private DataGridViewImageColumn dataGridViewImageColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

	private Button cmdselectlast;

	private ToolStripMenuItem mnuSetNamesByGoodsNamesWithCount;

	private ToolStripButton mbReload;

	private ToolStripButton mbTimestamp;

	private ToolStripMenuItem mnuSelectSurfacesPck;

	private ToolStripSeparator toolStripMenuItem19;

	private ToolStripMenuItem mnuOpenAs_1_5_3;

	private ToolStripMenuItem mnuExportTo1_5_3;

	private ToolStripMenuItem mnuExportTo1_4_2_v27;

	private ToolStripMenuItem mnuSaveAs;

	private ToolStripButton mbApplyOrdering;

	private ToolStripMenuItem mnuOpenAs_1_5_4;

	private ToolStripMenuItem mnuExportTo1_5_4;

	private NumericUpDownEx MinVipLevel;

	private Label lblMinVipLevel;

	private NumericUpDownEx BuyTimesLimit;

	private Label lblBuyTimesLimit;

	private ComboBox BuyTimesLimitMode;

	private TextBox textBox1;

	private GroupBox grpOwnerNPCs;

	private DataGridViewEx dgvOwnerNPCs;

	private DataGridViewTextBoxColumn clmNpcID;

	private DataGridViewTextBoxColumn clmNpcName;

	private ToolStripMenuItem mnuShowFashionSubCat9;

	private ToolStripMenuItem mnuOpenAs_1_7_6;

	private ToolStripMenuItem mnuOpenAs_1_6_0;

	private ToolStripMenuItem mnuOpenAs_1_5_5;

	private ToolStripMenuItem mnuExportTo1_5_5;

	private ToolStripMenuItem mnuExportTo1_6_0;

	private ToolStripMenuItem mnuExportTo1_7_6;

	private ToolStripMenuItem mnuFixItems;

	private ToolStripMenuItem mnuShowItemCountInList;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewTextBoxColumn clmIID;

	private DataGridViewImageColumn clm;

	private DataGridViewTextBoxColumn clmName;

	private DataGridViewTextBoxColumn clmCount;

	private DataGridViewTextBoxColumn clmPrice;

	private DataGridViewTextBoxColumn clmn;

	private ToolStripSeparator sepShowSubCat9;

	private ToolStripButton mbShowSubCat9;

	private Label lblBuyPriceTotal;

	private Label lblSellPriceTotal;

	private NumericUpDownEx TaskSpace;

	private Label label6;

	private NumericUpDownEx TaskID;

	private Label lblOccupation;

	private NumericUpDownEx Occupation;

	private TextBox lblOccupationText;

	private ToolStripSeparator toolStripSeparator1;

	private MenuStrip menuStrip_mainMenu;

	private ToolStripMenuItem mnuFile;

	private ToolStripMenuItem mnuOpen;

	private ToolStripMenuItem mnuSave;

	private IContainer components;

	private Dictionary<int, DataGridViewRow> _rowsCache = new Dictionary<int, DataGridViewRow>();

	private Random rnd = new Random();

	private PfimImageReader imageReader = new PfimImageReader();

	private bool _badIconExceptionShown = false;

	private int vIconsCount;

	private int hIconsCount = 0;

	private Color PrevColorTag;

	private bool SubCatMousePressed;

	private bool SubCatDragActive;

	private int DraggedSubCat_RootCatIndex;

	private int DraggedSubCat_Index;

	private bool CatMousePressed;

	private bool CatDragActive;

	private bool CursorIsUnderItems;

	private int[] DraggedItems;

	private int drag_Y;

	private GroupBox groupBox1;

	private GroupBox groupBox2;

	private TextBox TaskName;

	private Label label2;

	private NumericUpDownEx reserved1;

	private Label reserved1lbl;

	private NumericUpDownEx reserved4;

	private Label label8;

	private NumericUpDownEx reserved3;

	private Label label7;

	private NumericUpDownEx reserved2;

	private Label label1;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private TabPage tabPage2;

	private Point MouseDownPos;

	private GroupBox groupBox3;

	private NumericUpDownEx reserved6;

	private Label label9;

	private NumericUpDownEx add_trade_time;

	private Label label10;

	private NumericUpDownEx reserved5;

	private Label label11;

	private NumericUpDownEx special_server_forbid;

	private Label label12;

	private NumericUpDownEx numericUpDown_Status176More;

	private ToolStripMenuItem toolStripMenuItem22;

	private ToolStripMenuItem toolStripMenuItem21;

	private ToolStripMenuItem toolStripMenuItem24;

	private ToolStripMenuItem toolStripMenuItem23;

	private void SetBackColor(Control.ControlCollection Controls, Color color)
	{
		foreach (Control Control in Controls)
		{
			Color color2 = Color.FromArgb(255, 255, 128);
			if (!(Control.BackColor == color2))
			{
				string value = "NumericUpDown";
				if (Control.GetType().ToString().Contains(value))
				{
					Control.BackColor = color;
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwItems1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			bool flag = !DontChange;
			DontChange = true;
			dgwItems1.ClearSelection();
			if (flag)
			{
				DontChange = false;
			}
			dgwItems1_SelectionChanged(null, null);
			e.Handled = true;
		}
		GC.KeepAlive(this);
	}

	private static void SetNumericValueSafe(NumericUpDown control, decimal value)
	{
		if (control == null)
		{
			return;
		}
		control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, value));
	}

	private void dgwItems1_SelectionChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		byte b = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		byte b2 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		contextMenuStrip_Items.Enabled = b2 != 0;
		byte b3 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpData.Enabled = b3 != 0;
		if (dgwItems1.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		object[] vars = new object[3]
		{
			dgwItems1.SelectedRows[0].Index,
			dgwItems1.SelectedRows.Count,
			dgwItems1.RowCount
		};
		string headerText = TextStorage.TEXTS._GetText(162, 0, vars);
		clmName.HeaderText = headerText;
		if (dgwItems1.SelectedRows.Count > 1)
		{
			Color white = Color.White;
			GC.KeepAlive(this);
			return;
		}
		Color white2 = Color.White;
		int num = (SelectedItemIndex = (int)dgwItems1.SelectedRows[0].Tag);
		GSHOP_ITEM_PW gSHOP_ITEM_PW = (pwGItem = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num]);
		bool flag = !DontChange;
		DontChange = true;
		decimal num2 = gSHOP_ITEM_PW.ID;
		sName.Text = pwGItem.sName;
		sIconPath.Text = pwGItem.sIconPath;
		decimal value = pwGItem.ItemID;
		SetNumericValueSafe(ItemID, value);
		decimal value2 = pwGItem.Count;
		SetNumericValueSafe(Count, value2);
		decimal value3 = (decimal)pwGItem.Price;
		SetNumericValueSafe(Price, value3);
		sDescription.Text = global::RSGlobal.RSGlobal.rn2CrLF(pwGItem.sDescription);
		int status = (int)pwGItem.Status;
		status = ((status <= 19) ? status : 0);
		Status.SelectedIndex = status;
		Duration.Text = SecondsToString(pwGItem.Duration);
		int selectedItemIndex = SelectedItemIndex;
		txtCat.Text = DataFiles.GShop.GetItemCategory(selectedItemIndex);
		decimal value4 = pwGItem.GiftID;
		SetNumericValueSafe(GiftID, value4);
		decimal value5 = pwGItem.GiftCount;
		SetNumericValueSafe(GiftCount, value5);
		decimal value6 = pwGItem.LogPrice;
		SetNumericValueSafe(LogPrice, value6);
		GiftDuration.Text = SecondsToString(pwGItem.GiftDuration);
		DateTime value7 = global::RSGlobal.RSGlobal.Timestamp2DateTime(pwGItem.StartDate);
		StartDate.Value = value7;
		DateTime value8 = global::RSGlobal.RSGlobal.Timestamp2DateTime(pwGItem.ExpireDate);
		ExpireDate.Value = value8;
		int num3 = pwGItem.ControlType + 1;
		num3 = ((num3 > 1) ? 1 : num3);
		ControlType.SelectedIndex = num3;
		decimal value9 = pwGItem.Day;
		SetNumericValueSafe(Day, value9);
		decimal value10 = pwGItem.Flags;
		SetNumericValueSafe(Flags, value10);
		decimal value11 = pwGItem.MinVipLevel;
		SetNumericValueSafe(MinVipLevel, value11);
		decimal value12 = pwGItem.BuyTimesLimit;
		SetNumericValueSafe(BuyTimesLimit, value12);
		BuyTimesLimitMode.SelectedIndex = pwGItem.BuyTimesLimitMode;
		decimal value13 = pwGItem.Occupation;
		SetNumericValueSafe(Occupation, value13);
		decimal value14 = pwGItem.tasks_id;
		SetNumericValueSafe(TaskID, value14);
		decimal value15 = pwGItem.tasks_space;
		SetNumericValueSafe(TaskSpace, value15);
		decimal value16 = pwGItem.reserved1;
		SetNumericValueSafe(reserved1, value16);
		decimal value17 = pwGItem.reserved2;
		SetNumericValueSafe(reserved2, value17);
		decimal value18 = pwGItem.reserved3;
		SetNumericValueSafe(reserved3, value18);
		decimal value19 = pwGItem.reserved4;
		SetNumericValueSafe(reserved4, value19);
		decimal value20 = pwGItem.special_server_forbid;
		SetNumericValueSafe(special_server_forbid, value20);
		decimal value21 = pwGItem.in_green_shop;
		SetNumericValueSafe(reserved5, value21);
		decimal value22 = pwGItem.add_trade_time;
		SetNumericValueSafe(add_trade_time, value22);
		decimal value23 = pwGItem.reserved6;
		SetNumericValueSafe(reserved6, value23);
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
		{
			int num4 = 0;
			do
			{
				int num5 = pwGItem.owner_npcs[num4];
				dgvOwnerNPCs[0, num4].Value = num5.ToString();
				num4++;
			}
			while (num4 < 8);
		}
		if (flag)
		{
			DontChange = false;
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
		{
			decimal value24 = pwGItem.Status;
			SetNumericValueSafe(numericUpDown_Status176More, value24);
		}
		else
		{
			int status2 = (int)pwGItem.Status;
			status2 = ((status2 <= 19) ? status2 : 0);
			Status.SelectedIndex = status2;
		}
		UpdateTaskName();
		UpdatePropsInElements(bOnlyRecalculate: false);
		RefreshStatus();
	}

	private void RefreshItems()
	{
		int num = 0;
		if (0 < dgwItems1.RowCount)
		{
			do
			{
				RefreshRow(num);
				num++;
			}
			while (num < dgwItems1.RowCount);
		}
	}

	private void RefreshSelectedItems()
	{
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				RefreshRow(dgwItems1.SelectedRows[num].Index);
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		GC.KeepAlive(this);
	}

	private void cmdAddItem_Click(object sender, EventArgs e)
	{
		AddItem();
	}

	private void AddItem()
	{
		if (DataFiles.GShop == null || DataFiles.GShop.Categories == null)
		{
			MessageBox.Show("Gshop data is not loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		FilterMode = FILTER_MODE.None;
		if (SelectedSubCatIndex > -1)
		{
			int selectedCatIndex = SelectedCatIndex;
			if (selectedCatIndex < 0 || selectedCatIndex >= DataFiles.GShop.Categories.Length)
			{
				MessageBox.Show("Please select a valid category before adding an item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			Category[] categories = DataFiles.GShop.Categories;
			if ((uint)SelectedSubCatIndex >= categories[selectedCatIndex].SubCatsCount)
			{
				string subCatName = TextStorage.TEXTS._GetText(231, 0, null);
				DataFiles.GShop.Categories[selectedCatIndex].AddSubCat(SelectedSubCatIndex, subCatName);
				RefreshSubCategories();
			}
		}
		else
		{
			int selectedCatIndex2 = SelectedCatIndex;
			if (selectedCatIndex2 > -1 && DataFiles.GShop.Categories[selectedCatIndex2].SubCatsCount == 0)
			{
				string subCatName2 = TextStorage.TEXTS._GetText(231, 0, null);
				DataFiles.GShop.Categories[selectedCatIndex2].AddSubCat(0, subCatName2);
				RefreshSubCategories();
			}
		}
		int count = dgwItems1.SelectedRows.Count;
		if (count > 0)
		{
			int[] array = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					array[num] = num2;
					num++;
				}
				while (num < count);
			}
			Array.Sort(array);
			int num3 = 0;
			if (0 < count)
			{
				do
				{
					int sourceIndex = array[num3];
					DataFiles.GShop.AddItem(sourceIndex);
					int itemIndex = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
					dgwItems1.Rows.Add(CreateRow(itemIndex, enableCache: false));
					num3++;
				}
				while (num3 < count);
			}
			bool flag = !DontChange;
			DontChange = true;
			dgwItems1.ClearSelection();
			if (flag)
			{
				DontChange = false;
			}
			int rowIndex = dgwItems1.RowCount - 1;
			DataGridViewEx dataGridViewEx = dgwItems1;
			dgwItems1.CurrentCell = dataGridViewEx[MCOLUMNS.id, rowIndex];
			int num4 = dgwItems1.RowCount - count;
			if (num4 < dgwItems1.RowCount)
			{
				do
				{
					dgwItems1.Rows[num4].Selected = true;
					num4++;
				}
				while (num4 < dgwItems1.RowCount);
			}
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
			byte b = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
			cmdDeleteItem.Enabled = b != 0;
			byte b2 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
			contextMenuStrip_Items.Enabled = b2 != 0;
			byte b3 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
			grpData.Enabled = b3 != 0;
			RefreshSubCategories();
			FileChanged();
		}
		else
		{
			AddFromElements();
		}
	}

	private void cmdDeleteItem_Click(object sender, EventArgs e)
	{
		DeleteSelectedItems();
	}

	private void DeleteSelectedItems()
	{
		if (dgwItems1.SelectedRows.Count <= 0)
		{
			throw new InvalidOperationException("No rows are selected for deletion.");
		}
		int count = dgwItems1.SelectedRows.Count;
		if (count <= 0)
		{
			GC.KeepAlive(this);
			return;
		}
		int[] array = new int[count];
		int num = 0;
		if (0 < count)
		{
			do
			{
				array[num] = dgwItems1.SelectedRows[num].Index;
				num++;
			}
			while (num < count);
		}
		bool flag = !DontChange;
		DontChange = true;
		Array.Sort(array);
		int num2 = count - 1;
		if (num2 >= 0)
		{
			while ((nint)DataFiles.GShop.Items.LongLength != 1)
			{
				int index = array[num2];
				int num3 = (int)dgwItems1.Rows[index].Tag;
				int key = DataFiles.GShop.DeleteItem(num3);
				int index2 = array[num2];
				dgwItems1.Rows.RemoveAt(index2);
				_rowsCache.Remove(key);
				int num4 = 0;
				if (0 < dgwItems1.RowCount)
				{
					do
					{
						if ((int)dgwItems1.Rows[num4].Tag >= num3)
						{
							int num5 = (int)dgwItems1.Rows[num4].Tag;
							dgwItems1.Rows[num4].Tag = num5 - 1;
						}
						num4++;
					}
					while (num4 < dgwItems1.RowCount);
				}
				num2--;
				if (num2 < 0)
				{
					break;
				}
			}
		}
		if (flag)
		{
			DontChange = false;
		}
		dgwItems1_SelectionChanged(null, null);
		RefreshSubCategories();
		FileChanged();
		global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		GC.KeepAlive(this);
	}

	private void Save()
	{
		DataFiles.GShop.Save();
		IsFileChanged = false;
		UpdateTitle();
		RefreshStatus();
		GC.KeepAlive(this);
	}

	private void cmdSave_Click(object sender, EventArgs e)
	{
		Save();
	}

	private void mnuSave_Click(object sender, EventArgs e)
	{
		Save();
	}

	private void FileChanged()
	{
		IsFileChanged = true;
		UpdateTitle();
		RefreshStatus();
	}

	private void cmdDefault_Click(object sender, EventArgs e)
	{
		dgwItems1.Focus();
		GC.KeepAlive(this);
	}

	private void cmdOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void Open(PW_GSHOP_VERSION Version)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "GShop file|*gshop*.data|data files (*.data)|*.data|All files (*.*)|*.*";
		openFileDialog.FileName = "gshop.data";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			ReadGShop(openFileDialog.FileName, Version, bReload: false);
		}
		GC.KeepAlive(this);
	}

	private void Open()
	{
		Open(PW_GSHOP_VERSION.AUTO);
	}

	private void txtSearch_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdSearch;
	}

	private void txtSearch_Leave(object sender, EventArgs e)
	{
		base.AcceptButton = cmdDefault;
	}

	private void txtSearch_Click(object sender, EventArgs e)
	{
		string text = TextStorage.TEXTS._GetText(1, 0, null);
		if (txtSearch.Text == text)
		{
			txtSearch.SelectAll();
		}
		GC.KeepAlive(this);
	}

	private void txtSearch_DoubleClick(object sender, EventArgs e)
	{
		txtSearch.SelectAll();
		GC.KeepAlive(this);
	}

	private void txtSearch_TextChanged(object sender, EventArgs e)
	{
		if (LoadingComplete)
		{
			base.AcceptButton = cmdSearch;
			string text = "";
			if (txtSearch.Text == text)
			{
				SelectCat(-1);
			}
			if (txtSearch.TextLength < 3)
			{
				Color backColor = Color.FromArgb(220, 255, 255);
				txtSearch.BackColor = backColor;
			}
			if (txtSearch.TextLength > 2 || global::RSGlobal.RSGlobal.IsUIntFast(txtSearch.Text))
			{
				FindItem();
			}
		}
	}

	private void FindItem()
	{
		if (RAE.RSGlobal.antirecurse_FindItem)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_FindItem = true;
		try
		{
			if (txtSearch?.Text == null)
			{
				MessageBox.Show("Search text box is not initialized.", "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			string text = "";
			if (txtSearch.Text == text)
			{
				try
				{
					SelectCat(-1);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error selecting category: " + ex.Message, "Category Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				RAE.RSGlobal.antirecurse_FindItem = false;
				return;
			}
			if (DataFiles.GShop?.Items == null)
			{
				MessageBox.Show("Shop data is not loaded. Cannot perform search.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				RAE.RSGlobal.antirecurse_FindItem = false;
				return;
			}
			SearchResults = new List<int>();
			string text2 = txtSearch.Text.ToLowerInvariant();
			bool flag = false;
			int num = 0;
			try
			{
				if (global::RSGlobal.RSGlobal.IsUIntFast(text2))
				{
					flag = true;
					num = Convert.ToInt32(text2);
				}
			}
			catch (OverflowException ex2)
			{
				MessageBox.Show("Search number is too large: " + ex2.Message, "Number Format Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				RAE.RSGlobal.antirecurse_FindItem = false;
				return;
			}
			catch (FormatException ex3)
			{
				MessageBox.Show("Invalid number format in search: " + ex3.Message, "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				RAE.RSGlobal.antirecurse_FindItem = false;
				return;
			}
			int num2 = 0;
			if (0 < (nint)DataFiles.GShop.Items.LongLength)
			{
				do
				{
					bool flag2 = false;
					GSHOP_ITEM_PW gSHOP_ITEM_PW = null;
					try
					{
						gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num2];
						if (gSHOP_ITEM_PW == null)
						{
							num2++;
							continue;
						}
					}
					catch (IndexOutOfRangeException ex4)
					{
						MessageBox.Show($"Item index {num2} is out of range: {ex4.Message}", "Index Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						break;
					}
					catch (InvalidCastException ex5)
					{
						MessageBox.Show($"Error casting item at index {num2}: {ex5.Message}", "Cast Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						num2++;
						continue;
					}
					catch (Exception ex6)
					{
						MessageBox.Show($"Error accessing item at index {num2}: {ex6.Message}", "Item Access Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						num2++;
						continue;
					}
					try
					{
						if (!flag)
						{
							if (!string.IsNullOrEmpty(gSHOP_ITEM_PW.sName))
							{
								flag2 = RAE.RSGlobal.ContainsIgnoreCase(gSHOP_ITEM_PW.sName, text2) || flag2;
							}
							ITEMINFO itemInfo = gSHOP_ITEM_PW.ItemInfo;
							if (itemInfo != null && eLC != null && eLC.IsItemExist(itemInfo.pos) && !string.IsNullOrEmpty(gSHOP_ITEM_PW.ItemInfo.name) && RAE.RSGlobal.ContainsIgnoreCase(gSHOP_ITEM_PW.ItemInfo.name, text2))
							{
								flag2 = true;
							}
							if (!flag2)
							{
								goto IL_03af;
							}
						}
						else if (num2 + 1 != num && gSHOP_ITEM_PW.ID != num && gSHOP_ITEM_PW.ItemID != num && gSHOP_ITEM_PW.GiftID != num)
						{
							goto IL_03af;
						}
					}
					catch (Exception ex7)
					{
						MessageBox.Show($"Error during search comparison for item {num2}: {ex7.Message}", "Search Comparison Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						num2++;
						continue;
					}
					try
					{
						SearchResults.Add(num2);
					}
					catch (Exception ex8)
					{
						MessageBox.Show($"Error adding item {num2} to search results: {ex8.Message}", "Search Results Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					goto IL_03af;
					IL_03af:
					num2++;
				}
				while (num2 < (nint)DataFiles.GShop.Items.LongLength);
			}
			try
			{
				if (SearchResults.Count > 0)
				{
					Color backColor = Color.FromArgb(220, 255, 255);
					txtSearch.BackColor = backColor;
					FilterItems(FILTER_MODE.Search);
				}
				else
				{
					Color backColor2 = Color.FromArgb(255, 100, 100);
					txtSearch.BackColor = backColor2;
				}
			}
			catch (Exception ex9)
			{
				MessageBox.Show("Error updating search interface: " + ex9.Message, "Interface Update Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception ex10)
		{
			MessageBox.Show("Unexpected error during search operation: " + ex10.Message, "Search Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			RAE.RSGlobal.antirecurse_FindItem = false;
			GC.KeepAlive(this);
		}
	}

	private void SelectItem(int ItemIndex, bool ClearSelection, bool AutoSelectCat)
	{
		if (DataFiles.GShop?.Items == null)
		{
			MessageBox.Show("Shop data is not loaded. Cannot select item.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (ItemIndex < 0)
		{
			MessageBox.Show("Item index cannot be negative.", "Invalid Index", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (ItemIndex >= DataFiles.GShop.Items.Length)
		{
			MessageBox.Show($"Item index {ItemIndex} is out of range. Maximum allowed index is {DataFiles.GShop.Items.Length - 1}.", "Index Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		GSHOP_ITEM_PW gSHOP_ITEM_PW;
		try
		{
			gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[ItemIndex];
			if (gSHOP_ITEM_PW == null)
			{
				MessageBox.Show($"Item at index {ItemIndex} is null.", "Item Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show($"Error accessing item at index {ItemIndex}: {ex.Message}", "Item Access Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (AutoSelectCat)
		{
			uint catIndex = gSHOP_ITEM_PW.CatIndex;
			if (catIndex <= 8)
			{
				uint subCatIndex = gSHOP_ITEM_PW.SubCatIndex;
				if (subCatIndex <= 8)
				{
					try
					{
						SelectSubCat((int)catIndex, (int)subCatIndex);
					}
					catch (Exception ex2)
					{
						MessageBox.Show("Error selecting subcategory: " + ex2.Message, "Category Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
						return;
					}
					goto IL_0185;
				}
			}
			GC.KeepAlive(this);
			return;
		}
		goto IL_0185;
		IL_0185:
		try
		{
			int itemRowIndex = GetItemRowIndex(ItemIndex);
			if (itemRowIndex > -1)
			{
				SelectRow(itemRowIndex, ClearSelection);
			}
			else
			{
				MessageBox.Show($"Item at index {ItemIndex} is not visible in the current view.", "Item Not Visible", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (Exception ex3)
		{
			MessageBox.Show("Error selecting item row: " + ex3.Message, "Row Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void mnuMoveToEnd_Click(object sender, EventArgs e)
	{
		MoveToEnd(bForceRestoreOrder: false);
	}

	private void dgwItems1_Sorted(object sender, EventArgs e)
	{
		OriginalOrderChanged = true;
		mbApplyOrdering.Enabled = true;
		string toolTipText = TextStorage.TEXTS._GetText(837, 0, null);
		mbApplyOrdering.ToolTipText = toolTipText;
		GC.KeepAlive(this);
	}

	private void mnuSetNamesByGoodsNamesWithCount_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
					SetItemNameByGoodsName(items2[num2], bPlusItemCount: true);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		bool flag = !DontChange;
		DontChange = true;
		sName.Text = pwGItem.sName;
		if (flag)
		{
			DontChange = false;
		}
		FileChanged();
		RefreshSelectedItems();
	}

	private void mbReload_Click(object sender, EventArgs e)
	{
		mbReload.Enabled = false;
		PW_GSHOP_VERSION versionPW = DataFiles.GShop.VersionPW;
		ReadGShop(DataFiles.GShop.FileName, versionPW, bReload: true);
		mbReload.Enabled = true;
		GC.KeepAlive(this);
	}

	public void ReadGShop(string FileName, PW_GSHOP_VERSION Version, [MarshalAs(UnmanagedType.U1)] bool bReload)
	{
		try
		{
			if (string.IsNullOrEmpty(FileName))
			{
				MessageBox.Show("No GShop file specified.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			if (!File.Exists(FileName))
			{
				MessageBox.Show("The specified GShop file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			DATA_FILES_ENUM currentGShop = DataFiles.CurrentGShop;
			string fileBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(FileName);
			if (!bReload && DataFiles.TrySetGShop(FileName) && (Version == PW_GSHOP_VERSION.AUTO || DataFiles.GShop == null || DataFiles.GShop.VersionPW == Version))
			{
				if (DataFiles.CurrentGShop != currentGShop)
				{
					CheckFileRelevance();
				}
			}
			else
			{
				GSHOP gSHOP = new GSHOP(FileName, Version);
				if (gSHOP != null && gSHOP.FileLoaded)
				{
					DataFiles.SetGShop(fileBaseName);
					if (DataFiles.GShop.FileChanged)
					{
						object[] vars = new object[1] { fileBaseName };
						switch (TextStorage.TEXTS.ShowMessage(867, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, vars))
						{
						case DialogResult.Yes:
							DataFiles.GShop.Save();
							break;
						case DialogResult.Cancel:
							DataFiles.SetGShop(currentGShop);
							GC.KeepAlive(this);
							return;
						}
					}
					DataFiles.GShop = gSHOP;
					eListCollection eListCollection2 = eLC;
					if (eListCollection2 != null)
					{
						ELEMENTS_REFERENCES references = eListCollection2.References;
						DataFiles.GShop.UpdateReferences(references);
					}
					LoadingComplete = false;
					LoadGShop();
					eLC.Params.GShopPath = FileName;
					SettingsClass profile = Profile;
					profile.SaveSetting(profile.DefaultSection, "GShopPath", eLC.Params.GShopPath);
					IsFileChanged = false;
					UpdateTitle();
					RefreshStatus();
				}
			}
			bool fileLoaded = DataFiles.GShop.FileLoaded;
			Content.Enabled = fileLoaded;
			GC.KeepAlive(this);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error reading GShop file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void mbTimestamp_Click(object sender, EventArgs e)
	{
		try
		{
			if (DataFiles.GShop == null)
			{
				MessageBox.Show("Gshop not loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			DateTime utcNow = DateTime.UtcNow;
			ref uint timeStamp = ref DataFiles.GShop.TimeStamp;
			timeStamp = global::RSGlobal.RSGlobal.DateTime2Timestamp(utcNow);
			uint timeStamp2 = DataFiles.GShop.TimeStamp;
			mbTimestamp.Text = CommonStorage.Timestamp2String(timeStamp2, ShowSeconds: true);
			FileChanged();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Erro update timestamp: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void mnuExportTo1_4_2_v27_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_4_2_v27);
	}

	private void mnuExportTo1_5_3_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_5_3);
	}

	private void mnuSaveAs_Click(object sender, EventArgs e)
	{
		SaveAs();
	}

	private void MoveToEnd([MarshalAs(UnmanagedType.U1)] bool bForceRestoreOrder)
	{
		int[] selectedRows = GetSelectedRows();
		int[] selectedItems = GetSelectedItems();
		if (OriginalOrderChanged)
		{
			if (!bForceRestoreOrder && TextStorage.TEXTS.ShowQuestionMessage(339) != DialogResult.Yes)
			{
				return;
			}
			FilterItems();
			SelectItems(selectedItems);
		}
		int index = dgwItems1.RowCount - 1;
		int lastItemIndex = (int)dgwItems1.Rows[index].Tag;
		DataFiles.GShop.MoveItemsToLastPlace(selectedItems, lastItemIndex);
		FilterItems();
		bool flag = !DontChange;
		DontChange = true;
		int num = dgwItems1.RowCount - 1;
		int num2 = selectedRows.Length;
		if (num >= dgwItems1.RowCount - num2)
		{
			int num3;
			do
			{
				byte b = (byte)((num == dgwItems1.RowCount - 1) ? 1 : 0);
				SelectRow(num, b != 0);
				num--;
				num3 = selectedRows.Length;
			}
			while (num >= dgwItems1.RowCount - num3);
		}
		if (flag)
		{
			DontChange = false;
		}
		RowIndexUnderCursor = dgwItems1.RowCount - 1;
		FileChanged();
	}

	private void mbApplyOrdering_Click(object sender, EventArgs e)
	{
		try
		{
			if (dgwItems1?.Rows == null || DataFiles.GShop?.Items == null)
			{
				MessageBox.Show("Data is not properly loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			int[] array = new int[dgwItems1.RowCount];
			int num = 0;
			if (0 < dgwItems1.RowCount)
			{
				do
				{
					int num2 = (int)dgwItems1.Rows[num].Tag;
					array[num] = num2;
					num++;
				}
				while (num < dgwItems1.RowCount);
			}
			DataFiles.GShop.ReorderItems(array);
			Array.Sort(array);
			int num3 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					int num4 = array[num3];
					dgwItems1.Rows[num3].Tag = num4;
					num3++;
				}
				while (num3 < (nint)array.LongLength);
			}
			string toolTipText = TextStorage.TEXTS._GetText(837, 1, null);
			mbApplyOrdering.ToolTipText = toolTipText;
			mbApplyOrdering.Enabled = false;
			OriginalOrderChanged = false;
			FileChanged();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Erro apply ordering: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void mnuExportTo1_5_4_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_5_5_v156);
	}

	private void MinVipLevel_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = MinVipLevel.Value;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).MinVipLevel = (int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void BuyTimesLimit_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = BuyTimesLimit.Value;
				ref int buyTimesLimit = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).BuyTimesLimit;
				buyTimesLimit = (int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void BuyTimesLimitMode_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				int selectedIndex = BuyTimesLimitMode.SelectedIndex;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).BuyTimesLimitMode = selectedIndex;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void dgvOwnerNPCs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 1 && e.RowIndex > -1)
		{
			int id = global::RSGlobal.RSGlobal.UIntParseFast((string)dgvOwnerNPCs[0, e.RowIndex].Value);
			int num = DataFiles.LI("NPC_ESSENCE");
			eListCollection eListCollection2 = eLC;
			ITEMPOS iTEMPOS = null;
			int num2 = eListCollection2.FindItemIndexByID(num, id);
			if (num2 > -1)
			{
				iTEMPOS = new ITEMPOS(num, num2);
			}
			if (iTEMPOS != null)
			{
				ItemsWindow1.newitemlist = iTEMPOS.l;
				ItemsWindow1.newitemindex = iTEMPOS.e;
			}
			int num3 = DataFiles.LI("NPC_ESSENCE");
			int[] newlistsindices = new int[1] { num3 };
			ItemsWindow1.newlistsindices = newlistsindices;
			ItemsWindow1.bMultiSelect = false;
			CStorage.ResetBuffer();
			if (ItemsWindow1.ShowDialog() == DialogResult.OK)
			{
				dgvOwnerNPCs[0, e.RowIndex].Value = CommonStorage.sData;
			}
		}
		GC.KeepAlive(this);
	}

	private void dgvOwnerNPCs_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 0 && e.RowIndex > -1)
		{
			string text = (string)dgvOwnerNPCs[0, e.RowIndex].Value;
			if (global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				int num = global::RSGlobal.RSGlobal.UIntParseFast(text);
				if (num == 0)
				{
					string value = TextStorage.TEXTS._GetText(10, 1, null);
					dgvOwnerNPCs[1, e.RowIndex].Value = value;
					Color white = Color.White;
					dgvOwnerNPCs[1, e.RowIndex].Style.ForeColor = white;
				}
				else
				{
					int num2 = DataFiles.LI("NPC_ESSENCE");
					eListCollection eListCollection2 = eLC;
					ITEMPOS iTEMPOS = null;
					int num3 = eListCollection2.FindItemIndexByID(num2, num);
					if (num3 > -1)
					{
						iTEMPOS = new ITEMPOS(num2, num3);
					}
					if (iTEMPOS != null)
					{
						eListCollection eListCollection3 = eLC;
						dgvOwnerNPCs[1, e.RowIndex].Value = eListCollection3.GetParsedItemName(iTEMPOS);
						Color itemColor = eLC.GetItemColor(iTEMPOS.l, iTEMPOS.e);
						dgvOwnerNPCs[1, e.RowIndex].Style.ForeColor = itemColor;
					}
					else
					{
						string value2 = TextStorage.TEXTS._GetText(151, 0, null);
						dgvOwnerNPCs[1, e.RowIndex].Value = value2;
						Color red = Color.Red;
						dgvOwnerNPCs[1, e.RowIndex].Style.ForeColor = red;
					}
				}
				if (!DontChange)
				{
					int num4 = 0;
					if (0 < dgwItems1.SelectedRows.Count)
					{
						do
						{
							int num5 = (int)dgwItems1.SelectedRows[num4].Tag;
							((GSHOP_ITEM_PW)DataFiles.GShop.Items[num5]).owner_npcs[e.RowIndex] = num;
							num4++;
						}
						while (num4 < dgwItems1.SelectedRows.Count);
					}
					FileChanged();
					RefreshStatus();
				}
			}
			else
			{
				dgvOwnerNPCs.CancelEdit();
				int num6 = pwGItem.owner_npcs[e.RowIndex];
				dgvOwnerNPCs[0, e.RowIndex].Value = num6.ToString();
			}
		}
		GC.KeepAlive(this);
	}

	private void mnuOpenAs_1_5_3_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_5_3);
	}

	private void mnuOpenAs_1_5_4_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_5_5_v156);
	}

	private void mnuShowFashionSubCat9_Click(object sender, EventArgs e)
	{
		FilterItems(FILTER_MODE.ShowFashionSubCat9);
	}

	private void dgvOwnerNPCs_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void dgvOwnerNPCs_KeyUp(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Delete && dgvOwnerNPCs.SelectedRows.Count > 0 && pwGItem?.owner_npcs != null && pwGItem.owner_npcs.Length != 0)
			{
				int index = dgvOwnerNPCs.SelectedRows[0].Index;
				if (index >= 0 && index < pwGItem.owner_npcs.Length)
				{
					dgvOwnerNPCs[0, index].Value = "0";
				}
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Erro process key up: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		finally
		{
			GC.KeepAlive(this);
		}
	}

	private void mnuOpenAs_1_5_5_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_5_5_v181);
	}

	private void mnuOpenAs_1_6_0_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_6_0);
	}

	private void mnuOpenAs_1_7_6_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_7_6);
	}

	private void mnuExportTo1_5_5_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_5_5_v181);
	}

	private void mnuExportTo1_6_0_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_6_0);
	}

	private void mnuExportTo1_7_6_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_7_6);
	}

	private void mnuExportTo1_8_4_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.GSHOP_VERSION_9);
	}

	private void mnuExportTo1_8_6_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.GSHOP_VERSION_10);
	}

	private void mnuOpenAs_1_8_4_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.GSHOP_VERSION_9);
	}

	private void mnuOpenAs_1_8_6_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.GSHOP_VERSION_10);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool FixItem(GSHOP_ITEM_PW Item, ref List<string> ItemLog)
	{
		int itemID = Item.ItemID;
		eListCollection eListCollection2 = eLC;
		int[] mattersLists = eListCollection2.MattersLists;
		eListCollection eListCollection3 = eListCollection2;
		ITEMPOS itemPos = eListCollection3.FindItemPos(mattersLists, itemID);
		ITEMINFO info = (Item.ItemInfo = eListCollection3.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true));
		if (eLC.IsItemExist(info))
		{
			int valueByFieldNameI = eLC.GetValueByFieldNameI(Item.ItemInfo.pos, "pile_num_max", 1);
			int count = Item.Count;
			if (count > valueByFieldNameI)
			{
				ItemLog.Add("Count > PileNumMax " + count);
				Item.Count = valueByFieldNameI;
			}
			uint catIndex = Item.CatIndex;
			if (catIndex > 8)
			{
				ItemLog.Add("CatIndex " + catIndex);
				Item.CatIndex = 0u;
			}
			uint catIndex2 = Item.CatIndex;
			Category[] categories = DataFiles.GShop.Categories;
			uint subCatIndex = Item.SubCatIndex;
			if (subCatIndex >= categories[catIndex2].SubCatsCount)
			{
				ItemLog.Add("SubCatIndex " + subCatIndex);
				Item.SubCatIndex = 0u;
			}
			int num = ((DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156) ? 19 : 12);
			if (Item.Status > (uint)num)
			{
				string text = "Status ";
				ItemLog.Add(text + Item.Status);
				Item.Status = 0u;
			}
			if (Item.Price == 0.0)
			{
				string text2 = "Price ";
				ItemLog.Add(text2 + Item.Price);
				Item.Price = 1.0;
			}
			if (bSurfacesLoaded)
			{
				string iconName = Item.sIconPath;
				if (!ShopIcons.Exists(iconName, IsTga: false))
				{
					string text3 = "BadSurface ";
					ItemLog.Add(text3 + Item.sIconPath);
					Item.sIconPath = "surfaces\\百宝阁\\完美大礼包2大.dds";
				}
			}
			int giftID = Item.GiftID;
			if (giftID != 0)
			{
				int id = giftID;
				eListCollection eListCollection4 = eLC;
				int[] mattersLists2 = eListCollection4.MattersLists;
				eListCollection eListCollection5 = eListCollection4;
				ITEMPOS itemPos2 = eListCollection5.FindItemPos(mattersLists2, id);
				if (eListCollection5.GetItemInfo(itemPos2, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true) != null)
				{
					if (Item.GiftCount == 0)
					{
						ItemLog.Add("GiftCount " + 0);
						Item.GiftCount = 1;
					}
				}
				else
				{
					ItemLog.Add("GiftID " + Item.GiftID);
					Item.GiftID = 0;
					Item.GiftCount = 0;
				}
			}
			if (Item.Duration != 0 && valueByFieldNameI > 1)
			{
				string text4 = "PileNumMax > 1 And Duration ";
				ItemLog.Add(text4 + Item.Duration);
				Item.Duration = 0u;
			}
			if (Item.ControlType != -1)
			{
				string text5 = "ControlType ";
				ItemLog.Add(text5 + Item.ControlType);
				Item.ControlType = -1;
			}
			int num2 = 1;
			do
			{
				Item.SaleOptions[num2] = null;
				Item.SaleOptions[num2].ControlType = -1;
				num2++;
			}
			while (num2 < 4);
			if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
			{
				int num3 = 0;
				do
				{
					int num4 = Item.owner_npcs[num3];
					if (num4 > 0)
					{
						int num5 = DataFiles.LI("NPC_ESSENCE");
						eListCollection eListCollection6 = eLC;
						ITEMPOS iTEMPOS = null;
						int num6 = eListCollection6.FindItemIndexByID(num5, num4);
						if (num6 > -1)
						{
							iTEMPOS = new ITEMPOS(num5, num6);
						}
						if (iTEMPOS == null)
						{
							ItemLog.Add("owner_npcs " + num4);
							Item.owner_npcs[num3] = 0;
						}
					}
					num3++;
				}
				while (num3 < 8);
			}
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	private void mnuFixItems_Click(object sender, EventArgs e)
	{
		List<string> list = null;
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		int count = dgwItems1.SelectedRows.Count;
		int[] array = new int[count];
		int num = 0;
		if (0 < count)
		{
			do
			{
				array[num] = dgwItems1.SelectedRows[num].Index;
				num++;
			}
			while (num < count);
		}
		Array.Sort(array);
		List<string> list2 = new List<string>();
		int num2 = count - 1;
		if (num2 >= 0)
		{
			while ((nint)DataFiles.GShop.Items.LongLength != 1)
			{
				int index = array[num2];
				int num3 = (int)dgwItems1.Rows[index].Tag;
				list = new List<string>();
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num3];
				if (!FixItem(gSHOP_ITEM_PW, ref list))
				{
					list.Add("Item not found " + gSHOP_ITEM_PW.ItemID);
					dgwItems1.Rows.RemoveAt(index);
					DataFiles.GShop.DeleteItem(num3);
				}
				if (list.Count > 0)
				{
					int num4 = num3;
					string separator = "; ";
					string text = ": ";
					string text2 = "Item ";
					list2.Add(string.Concat(string.Concat(text2 + num4, text), string.Join(separator, list)));
				}
				num2--;
				if (num2 < 0)
				{
					break;
				}
			}
		}
		RefreshSubCategories();
		RefreshSelectedItems();
		FileChanged();
		object[] vars = new object[1] { list2.Count };
		if (TextStorage.TEXTS.ShowMessage(266, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars) == DialogResult.Yes)
		{
			string text3 = "\\RAE_GShopAutoFixingLog.txt";
			string text4 = Path.GetTempPath() + text3;
			string separator2 = "\r\n";
			File.WriteAllText(text4, string.Join(separator2, list2), Encoding.UTF8);
			if (File.Exists(text4))
			{
				string text5 = "\"";
				string arguments = string.Concat(text5 + text4, text5);
				global::RSGlobal.RSGlobal.ShellP("notepad.exe", arguments, waitForExit: false);
			}
		}
		GC.KeepAlive(this);
	}

	private void ItemName_Leave(object sender, EventArgs e)
	{
		ChangeItemName();
	}

	private void ChangeItemName()
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					ref ITEMPOS pos = ref DataFiles.GShop.Items[num2].ItemInfo.pos;
					string name = ItemName.Text;
					DataFiles.GShop.Items[num2].ItemInfo.name = name;
					string value = ItemName.Text;
					ITEMPOS iTEMPOS = pos;
					int l = iTEMPOS.l;
					eListCollection eListCollection2 = eLC;
					eListCollection2.SetValue(l, iTEMPOS.e, eListCollection2.Lists[l].NameFieldIndex, value, AutoSaveStage: true);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_CURRENT_ITEM, 0, 0);
		global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
		GC.KeepAlive(this);
	}

	private void ItemName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			ChangeItemName();
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckFileRelevance()
	{
		string fileName = FileName;
		if (DataFiles.GShop.FileName != fileName)
		{
			LoadGShop();
			return true;
		}
		return false;
	}

	private void UpdateLanguage()
	{
		if (RAE.RSGlobal.FormLang_UpdateLanguage != CommonStorage.Texts.LangIndex)
		{
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			string text = TextStorage.TEXTS._GetText(1, 0, null);
			txtSearch.Text = text;
			RAE.RSGlobal.FormLang_UpdateLanguage = CommonStorage.Texts.LangIndex;
		}
		GC.KeepAlive(this);
	}

	private void mnuShowItemCountInList_Click(object sender, EventArgs e)
	{
	}

	private void mnuShowItemCountInList_CheckedChanged(object sender, EventArgs e)
	{
		ToolStripMenuItem toolStripMenuItem = mnuShowItemCountInList;
		CommonStorage.AParams.ShowItemAmountInGshop = toolStripMenuItem.Checked;
		clmCount.Visible = mnuShowItemCountInList.Checked;
		GC.KeepAlive(this);
	}

	private void mbShowSubCat9_Click(object sender, EventArgs e)
	{
		mnuShowFashionSubCat9_Click(null, null);
	}

	private void SelectSaleOption_Click(object sender, EventArgs e)
	{
		string name = ((ToolStripMenuItem)sender).Name;
		int saleOption = global::RSGlobal.RSGlobal.UIntParseFast(name.Substring(name.Length - 1));
		SetSaleOption(saleOption);
	}

	public void SetSaleOption(int index)
	{
		int num = 0;
		do
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)mnuActiveSaleOption.DropDownItems[num];
			byte b = (byte)((num == index) ? 1 : 0);
			toolStripMenuItem.Checked = b != 0;
			num++;
		}
		while (num <= 3);
		CommonStorage.AParams.CurrentGShopSaleOption = (uint)index;
		if (dgwItems1.SelectedRows.Count > 0)
		{
			RefreshItems();
			RefreshItem();
		}
	}

	public void UpdatePropsInElements([MarshalAs(UnmanagedType.U1)] bool bOnlyRecalculate)
	{
		ITEMINFO itemInfo = pwGItem.ItemInfo;
		if (itemInfo != null)
		{
			ItemName.Text = itemInfo.name;
			ItemName.ForeColor = pwGItem.ItemInfo.color;
			ItemIcon.Image = eLC.Icons.GetIcon(pwGItem.ItemInfo.IconName, IsTga: false);
			grpParamsInElements.Enabled = true;
			bool flag = !DontChange;
			DontChange = true;
			if (!bOnlyRecalculate)
			{
				FIELDPOS fIELDPOS = eLC.FindFieldPos(pwGItem.ItemInfo.pos, "pile_num_max");
				if (fIELDPOS != null)
				{
					PileNumMax.Enabled = true;
					decimal value = eLC.GetValueI(fIELDPOS);
					PileNumMax.Value = value;
				}
				else
				{
					decimal value2 = 1m;
					PileNumMax.Value = value2;
					PileNumMax.Enabled = false;
				}
				FIELDPOS fIELDPOS2 = eLC.FindFieldPos(pwGItem.ItemInfo.pos, "price");
				if (fIELDPOS2 != null)
				{
					SellPrice.Enabled = true;
					decimal value3 = eLC.GetValueI(fIELDPOS2);
					SellPrice.Value = value3;
				}
				else
				{
					decimal value4 = 1m;
					SellPrice.Value = value4;
					SellPrice.Enabled = false;
				}
				FIELDPOS fIELDPOS3 = eLC.FindFieldPos(pwGItem.ItemInfo.pos, "shop_price");
				if (fIELDPOS3 != null)
				{
					BuyPrice.Enabled = true;
					decimal value5 = CStorage.GetGamePricePW(eLC.GetValueI(fIELDPOS3));
					BuyPrice.Value = value5;
				}
				else
				{
					decimal value6 = 1m;
					BuyPrice.Value = value6;
					BuyPrice.Enabled = false;
				}
			}
			if (flag)
			{
				DontChange = false;
			}
			int count = pwGItem.Count;
			int num = ((count <= 0) ? 1 : count);
			decimal d = num;
			decimal num2 = decimal.Multiply(BuyPrice.Value, d);
			object[] array = new object[2];
			string pieces = CommonStorage.GetPieces(num);
			array[0] = pieces;
			array[1] = num2.ToString("N0");
			string text = TextStorage.TEXTS._GetText(906, 0, array);
			lblBuyPriceTotal.Text = text;
			NumericUpDownEx buyPrice = BuyPrice;
			toolTip.SetToolTip(buyPrice, lblBuyPriceTotal.Text);
			decimal d2 = num;
			decimal num3 = decimal.Multiply(SellPrice.Value, d2);
			object[] array2 = new object[2];
			string pieces2 = CommonStorage.GetPieces(num);
			array2[0] = pieces2;
			array2[1] = num3.ToString("N0");
			string text2 = TextStorage.TEXTS._GetText(906, 0, array2);
			lblSellPriceTotal.Text = text2;
			NumericUpDownEx sellPrice = SellPrice;
			toolTip.SetToolTip(sellPrice, lblSellPriceTotal.Text);
		}
		else
		{
			ItemIcon.Image = null;
			string text3 = "0";
			if (ItemID.Text == text3)
			{
				string text4 = TextStorage.TEXTS._GetText(151, 1, null);
				ItemName.Text = text4;
				Color white = Color.White;
				ItemName.ForeColor = white;
			}
			else
			{
				string text5 = TextStorage.TEXTS._GetText(151, 0, null);
				ItemName.Text = text5;
				Color red = Color.Red;
				ItemName.ForeColor = red;
			}
			grpParamsInElements.Enabled = false;
			PileNumMax.Value = default(decimal);
			SellPrice.Value = default(decimal);
			BuyPrice.Value = default(decimal);
		}
		GC.KeepAlive(this);
	}

	public void ShowBackgroundMessage(string message, [MarshalAs(UnmanagedType.U1)] bool IsAlert, int ShowTime, [MarshalAs(UnmanagedType.U1)] bool IsOutside)
	{
		if (!RAE.RSGlobal.antirecurse_ShowBackgroundMessage)
		{
			RAE.RSGlobal.antirecurse_ShowBackgroundMessage = true;
			if (IsOutside)
			{
				string toolTipTitle = TextStorage.TEXTS._GetText(914, 0, null);
				bmToolTip.ToolTipTitle = toolTipTitle;
			}
			else
			{
				int index = (IsAlert ? 1 : 0);
				string toolTipTitle2 = TextStorage.TEXTS._GetText(688, index, null);
				bmToolTip.ToolTipTitle = toolTipTitle2;
			}
			ToolTipIcon toolTipIcon = ((!IsAlert) ? ToolTipIcon.Info : ToolTipIcon.Warning);
			bmToolTip.ToolTipIcon = toolTipIcon;
			int num = TextRenderer.MeasureText(message, Font).Width;
			int num2 = base.Height - 50;
			int num3 = Content.Left + (base.Width / 2 - num / 2);
			bmToolTip.Show(message, this, num3, num2, ShowTime);
			Application.DoEvents();
			RAE.RSGlobal.antirecurse_ShowBackgroundMessage = false;
			GC.KeepAlive(this);
		}
	}

	public void ShowBackgroundMessage(string message, [MarshalAs(UnmanagedType.U1)] bool IsAlert, int ShowTime)
	{
		ShowBackgroundMessage(message, IsAlert, ShowTime, IsOutside: false);
	}

	public void ShowBackgroundMessage(string message, [MarshalAs(UnmanagedType.U1)] bool IsAlert)
	{
		ShowBackgroundMessage(message, IsAlert, 5000, IsOutside: false);
	}

	public void ShowBackgroundMessage(string message)
	{
		ShowBackgroundMessage(message, IsAlert: false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckControlTypeAndStatus(CONTROL_TYPE control, int status)
	{
		int num = ((control == CONTROL_TYPE.Client || status < 4) ? 1 : 0);
		return (byte)num != 0;
	}

	private void Occupation_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					decimal value = Occupation.Value;
					ref int occupation = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Occupation;
					occupation = (int)value;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		decimal value2 = (int)Occupation.Value;
		string text = eLC.DecodedValues.DecodeValue(57, value2);
		lblOccupationText.Text = text;
		GC.KeepAlive(this);
	}

	private void Unk2_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = TaskSpace.Value;
				ref int tasks_space = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).tasks_space;
				tasks_space = (int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void ChangeOccupation()
	{
		string[] decodedValuesArray = eLC.DecodedValues.GetDecodedValuesArray(57);
		decimal mask = Convert.ToDecimal(pwGItem.Occupation);
		if (new ListBoxWindow(base.Size, decodedValuesArray, pwGItem.Occupation + 1, IsMask: false, mask, bMultiplieSelection: false).ShowDialog(this) == DialogResult.OK)
		{
			ref decimal reference = ref eLC.DecodedValues.GetRealValuesArray(57)[CommonStorage.iData];
			pwGItem.Occupation = (int)reference;
			decimal value = pwGItem.Occupation;
			Occupation.Value = value;
		}
		GC.KeepAlive(this);
	}

	private void Occupation_DoubleClick(object sender, EventArgs e)
	{
		ChangeOccupation();
	}

	private void Occupation_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void Occupation_MouseMove(object sender, MouseEventArgs e)
	{
	}

	private void lblOccupationText_DoubleClick(object sender, EventArgs e)
	{
		ChangeOccupation();
	}

	[HandleProcessCorruptedStateExceptions]
	protected override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				method_0();
				return;
			}
			finally
			{
				base.Dispose(true);
			}
		}
		base.Dispose(false);
	}

	private void TaskID_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = TaskID.Value;
				ref int tasks_id = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).tasks_id;
				tasks_id = (int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		UpdateTaskName();
		FileChanged();
		RefreshStatus();
	}

	private int ShowSelectTask(int id)
	{
		TASKS tASKS = eLC?.Tasks;
		if (tASKS != null && tASKS.quests != null)
		{
			TasksWindow1 = new TasksWindow(tASKS, CStorage, id.ToString());
			CStorage.ResetBuffer();
			if (TasksWindow1 != null && TasksWindow1.ShowDialog() == DialogResult.OK)
			{
				int result = Convert.ToInt32(CommonStorage.sData);
				GC.KeepAlive(this);
				return result;
			}
			GC.KeepAlive(this);
			return 0;
		}
		MessageBox.Show("Task.data not loaded", TextStorage.TEXTS._GetText(1, 0, null), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		return 0;
	}

	private void UpdateTaskName()
	{
		int num = (int)TaskID.Value;
		if (num > 0 && eLC?.Tasks != null)
		{
			string taskName = eLC.Tasks.GetTaskName(num);
			TaskName.Text = taskName;
		}
		else
		{
			TaskName.Text = "...";
		}
	}

	private void TaskID_DoubleClick(object sender, EventArgs e)
	{
		decimal value = TaskID.Value;
		int num = ShowSelectTask((int)value);
		if (num > 0)
		{
			decimal value2 = num;
			TaskID.Value = value2;
			UpdateTaskName();
		}
		GC.KeepAlive(this);
	}

	private void TaskSpace_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = TaskSpace.Value;
				ref int tasks_space = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).tasks_space;
				tasks_space = (int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		UpdateTaskName();
		FileChanged();
		RefreshStatus();
	}

	private void reserved1_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(reserved1, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).reserved1 = (int)reserved1.Value;
		});
	}

	private void reserved2_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(reserved2, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).reserved2 = (int)reserved2.Value;
		});
	}

	private void reserved3_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(reserved3, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).reserved3 = (int)reserved3.Value;
		});
	}

	private void reserved4_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(reserved4, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).reserved4 = (int)reserved4.Value;
		});
	}

	private void special_server_forbid_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(special_server_forbid, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).special_server_forbid = (int)special_server_forbid.Value;
		});
	}

	private void reserved5_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(reserved5, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).in_green_shop = (byte)reserved5.Value;
		});
	}

	private void add_trade_time_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(add_trade_time, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).add_trade_time = (int)add_trade_time.Value;
		});
	}

	private void reserved6_ValueChanged(object sender, EventArgs e)
	{
		HandleReservedValueChanged(reserved6, delegate(int i)
		{
			((GSHOP_ITEM_PW)DataFiles.GShop.Items[i]).reserved6 = (int)reserved6.Value;
		});
	}

	private void HandleReservedValueChanged(Control control, Action<int> setValue)
	{
		if (!DontChange)
		{
			for (int i = 0; i < dgwItems1.SelectedRows.Count; i++)
			{
				int obj = (int)dgwItems1.SelectedRows[i].Tag;
				setValue(obj);
			}
			FileChanged();
			RefreshStatus();
		}
	}

	private void SelectItem(int ItemIndex)
	{
		SelectItem(ItemIndex, ClearSelection: true, AutoSelectCat: true);
	}

	private void SelectRow(int RowIndex, bool ClearSelection)
	{
		if (RowIndex < 0)
		{
			MessageBox.Show("Row index cannot be negative. Please provide a valid row index.", "Invalid Row Index", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (dgwItems1?.Rows == null)
		{
			MessageBox.Show("Data grid is not initialized. Cannot select row.", "Grid Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (RowIndex >= dgwItems1.Rows.Count)
		{
			MessageBox.Show($"Row index {RowIndex} is out of range. Maximum allowed index is {dgwItems1.Rows.Count - 1}.", "Row Index Out of Range", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (ClearSelection)
		{
			bool flag = !DontChange;
			DontChange = true;
			try
			{
				dgwItems1.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error clearing grid selection: " + ex.Message, "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			if (flag)
			{
				DontChange = false;
			}
			try
			{
				DataGridViewEx dataGridViewEx = dgwItems1;
				dgwItems1.CurrentCell = dataGridViewEx[MCOLUMNS.id, RowIndex];
			}
			catch (ArgumentOutOfRangeException ex2)
			{
				MessageBox.Show($"Invalid cell coordinates for row {RowIndex}: {ex2.Message}", "Cell Access Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			catch (Exception ex3)
			{
				MessageBox.Show("Error setting current cell: " + ex3.Message, "Cell Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
		try
		{
			dgwItems1.Rows[RowIndex].Selected = true;
		}
		catch (Exception ex4)
		{
			MessageBox.Show($"Error selecting row {RowIndex}: {ex4.Message}", "Row Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		GC.KeepAlive(this);
	}

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		FindItem();
	}

	private void GShopEditor_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (IsFileChanged && !ElementsWindow.Visible)
		{
			switch (TextStorage.TEXTS.ShowMessage(246, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, null))
			{
			case DialogResult.Yes:
				Save();
				break;
			case DialogResult.Cancel:
				e.Cancel = true;
				GC.KeepAlive(this);
				return;
			}
		}
		SaveSettings();
		Hide();
		if (!ElementsWindow.Visible)
		{
			RAE.RSGlobal.End(null, null);
		}
		else
		{
			e.Cancel = true;
		}
		GC.KeepAlive(this);
	}

	private void cmdOpenOtherFiles_Click(object sender, EventArgs e)
	{
		if (new SettingsWindow(CStorage, "files").ShowDialog(this) == DialogResult.OK)
		{
			object surfacesPckDir = eLC.Params.SurfacesPckDir;
			string settingName = "SurfacesPckDir";
			SettingsClass profile = CommonStorage.Profile;
			profile.SaveSetting(profile.DefaultSection, settingName, surfacesPckDir);
			object gShopPath = eLC.Params.GShopPath;
			string settingName2 = "GShopPath";
			SettingsClass profile2 = CommonStorage.Profile;
			profile2.SaveSetting(profile2.DefaultSection, settingName2, gShopPath);
			LoadShopIcons();
		}
	}

	private void LoadShopIcons()
	{
		if (bwLoadShopIcons.IsBusy)
		{
			GC.KeepAlive(this);
			return;
		}
		bSurfacesLoaded = false;
		mnuSelectSurfacesPck.Visible = true;
		mnuSelectSurfacesPck.Enabled = false;
		GetHIconsCount();
		bwLoadShopIcons.RunWorkerAsync();
		GC.KeepAlive(this);
	}

	private unsafe void LoadIconsFromDir(string RootDir, int* IconsCount)
	{
		Bitmap bitmap = null;
		if (string.IsNullOrEmpty(RootDir))
		{
			MessageBox.Show("Root directory path is null or empty. Unable to load icons.", "Directory Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		if (!Directory.Exists(RootDir))
		{
			MessageBox.Show("The directory '" + RootDir + "' does not exist. Please check the path and try again.", "Directory Not Found", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (imageReader is IDisposable disposable)
		{
			disposable.Dispose();
		}
		imageReader = new PfimImageReader();
		string[] files;
		try
		{
			files = Directory.GetFiles(RootDir, "*.dds", SearchOption.AllDirectories);
		}
		catch (UnauthorizedAccessException ex)
		{
			MessageBox.Show("Access denied to directory '" + RootDir + "': " + ex.Message, "Access Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		catch (DirectoryNotFoundException ex2)
		{
			MessageBox.Show("Directory not found: " + ex2.Message, "Directory Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		catch (Exception ex3)
		{
			MessageBox.Show("Error accessing directory '" + RootDir + "': " + ex3.Message, "File System Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		int num = 0;
		string[] array = files;
		for (int i = 0; i < (nint)array.LongLength; i++)
		{
			string text = array[i];
			num++;
			if (text.Contains("\\background\\"))
			{
				continue;
			}
			int num2 = num;
			if (num2 - num2 / 500 * 500 == 0)
			{
				bwLoadShopIcons.ReportProgress((int)((double)num / (double)(nint)files.LongLength * 100.0));
			}
			FileInfo fileInfo;
			try
			{
				fileInfo = new FileInfo(text);
			}
			catch (Exception ex4)
			{
				MessageBox.Show("Error accessing file '" + text + "': " + ex4.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				continue;
			}
			if (fileInfo.Length > 30720)
			{
				continue;
			}
			FileStream fileStream = null;
			try
			{
				fileStream = File.OpenRead(text);
				bitmap = null;
				if (imageReader.TryReadShopIcon(fileStream, 128, out bitmap))
				{
					string text2 = null;
					if (eLC.Params.SurfacesPckDir.Contains(".pck.files"))
					{
						int startIndex = text.LastIndexOf("\\surfaces\\", StringComparison.OrdinalIgnoreCase) + 9;
						text2 = "surfaces\\" + text.Substring(startIndex);
					}
					else
					{
						text2 = "surfaces\\" + text.Substring(eLC.Params.SurfacesPckDir.Length);
					}
					text2 = text2.ToLowerInvariant();
					if (ShopIcons.TryAddIcon(text2, bitmap))
					{
						(*IconsCount)++;
					}
				}
			}
			catch (UnauthorizedAccessException ex5)
			{
				MessageBox.Show("Access denied to file '" + text + "': " + ex5.Message, "File Access Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			catch (IOException ex6)
			{
				MessageBox.Show("I/O error reading file '" + text + "': " + ex6.Message, "File I/O Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			catch (Exception ex7)
			{
				MessageBox.Show("Error processing file '" + text + "': " + ex7.Message, "File Processing Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			finally
			{
				try
				{
					fileStream?.Close();
				}
				catch (Exception ex8)
				{
					MessageBox.Show("Error closing file stream for '" + text + "': " + ex8.Message, "Stream Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
		}
		GC.KeepAlive(this);
	}

	private int LoadIconsFromPck()
	{
		Bitmap bitmap = null;
		imageReader = new PfimImageReader();
		int num = 0;
		foreach (KeyValuePair<string, int> fileTableIndex in PCKs["surfaces"].FileTableIndices)
		{
			ValueType valueType = fileTableIndex;
			num++;
			int num2 = num;
			if (num2 - num2 / 500 * 500 == 0)
			{
				PCK pCK = PCKs["surfaces"];
				int percentProgress = (int)((double)num / (double)pCK.FileTableIndices.Count * 100.0);
				bwLoadShopIcons.ReportProgress(percentProgress);
			}
			string key = ((KeyValuePair<string, int>)(object)valueType).Key;
			if (!key.EndsWith(".dds") || key.Contains("iconset") || key.Contains("window") || key.Contains("ingame"))
			{
				continue;
			}
			uint value = (uint)((KeyValuePair<string, int>)(object)valueType).Value;
			if ((int)PCKs["surfaces"].Pck.FileTable[value].OriginalSize > 30720)
			{
				continue;
			}
			byte[] fileContent = PCKs["surfaces"].Pck.GetFileContent((int)value);
			try
			{
				bitmap = null;
				MemoryStream memoryStream = new MemoryStream(fileContent);
				if (imageReader.TryReadShopIcon(memoryStream, 128, out bitmap))
				{
					ShopIcons.TryAddIcon(key, bitmap);
				}
				memoryStream.Close();
			}
			catch (Exception ex)
			{
				if (!_badIconExceptionShown)
				{
					string text = ".\r\n";
					string text2 = string.Concat(string.Concat("Error during opening file " + key, text), ex.Message);
					object[] args = new object[1] { text2 };
					Invoke(new Action<string>(ShowError), args);
					_badIconExceptionShown = true;
				}
			}
		}
		PCKs["surfaces"].Close();
		int iconNamesCount = ShopIcons.IconNamesCount;
		GC.KeepAlive(this);
		return iconNamesCount;
	}

	private void ShowError(string message)
	{
		MessageBox.Show(this, message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
	}

	private int GetVIconsCount()
	{
		if (vIconsCount == 0)
		{
			SetHVIconsCount();
		}
		return vIconsCount;
	}

	private int GetHIconsCount()
	{
		if (hIconsCount == 0)
		{
			SetHVIconsCount();
		}
		return hIconsCount;
	}

	private void SetHVIconsCount()
	{
		int num = 0;
		int num2 = 0;
		CommonStorage.GetWindowDisplayLogicalResolution(base.Handle, ref num, ref num2);
		vIconsCount = (int)((double)num2 * (1.0 / 128.0) - 1.0);
		hIconsCount = (int)((double)num * (1.0 / 128.0) - 1.0);
	}

	private unsafe void bwLoadShopIcons_DoWork(object sender, DoWorkEventArgs e)
	{
		(ShopIcons = new ICONS(CStorage)).IsGShop = true;
		ShopIcons.icon_width = 128;
		ShopIcons.icon_height = 128;
		ShopIcons.SortedImage = null;
		int num = 0;
		ParamsClass paramsClass = eLC.Params;
		if (paramsClass.UsePck)
		{
			if (!PCKs.LoadIfNotLoaded("surfaces"))
			{
				TextStorage.TEXTS.ShowErrorMessage(597);
				ShopIcons = null;
				return;
			}
			if (!PCKs["surfaces"].Pck.OpenRead())
			{
				TextStorage.TEXTS.ShowErrorMessage(597);
				ShopIcons = null;
				return;
			}
			num = LoadIconsFromPck();
		}
		else
		{
			string surfacesPckDir = paramsClass.SurfacesPckDir;
			if (string.IsNullOrWhiteSpace(surfacesPckDir) || !surfacesPckDir.Contains("\\surfaces") || !Directory.Exists(surfacesPckDir))
			{
				TextStorage.TEXTS.ShowErrorMessage(596);
				((IDisposable)ShopIcons)?.Dispose();
				GC.KeepAlive(this);
				return;
			}
			LoadIconsFromDir(eLC.Params.SurfacesPckDir, &num);
		}
		ShopIcons.icons_count = num;
		int num2 = ((CommonStorage.AParams.ExperimentalIcons || num > 2500 || CommonStorage.GetMemoryUsageMb() > 2000.0) ? 1 : 0);
		if (CommonStorage.AParams.DisableNewIconsWindow || (byte)num2 == 0)
		{
			int num3 = GetHIconsCount();
			ShopIcons.icons_per_line = num3;
			double num4 = num;
			int lines_count = (int)Math.Ceiling(num4 / (double)GetVIconsCount());
			ShopIcons.lines_count = lines_count;
			ShopIcons.SortedImage = ShopIcons.CreateScreenAdaptedImage(num3);
			(ShopIconsWindow = new IconsWindow(CStorage, ShopIcons)).PathData = eLC.PathData;
			ShopIconsWindow.VIconsCount = GetVIconsCount();
			ShopIconsWindow.IsShopPW = true;
			ShopIconsWindow.SortedIconsLoaded(num3);
		}
		GC.KeepAlive(this);
	}

	private void bwLoadShopIcons_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		ICONS shopIcons = ShopIcons;
		if (shopIcons != null && shopIcons.icons_count > 0)
		{
			bSurfacesLoaded = true;
			mnuSelectSurfacesPck.Visible = false;
		}
		else
		{
			bSurfacesLoaded = false;
			mnuSelectSurfacesPck.Visible = true;
			mnuSelectSurfacesPck.Enabled = true;
			string text = TextStorage.TEXTS._GetText(965, 0, null);
			mnuSelectSurfacesPck.Text = text;
		}
		RefreshIcon();
		RefreshStatus();
	}

	private void ShopItemIcon_Click(object sender, EventArgs e)
	{
		SelectIcon();
	}

	private void SelectIcon()
	{
		if (!bSurfacesLoaded || ShopIcons == null)
		{
			if (!bwLoadShopIcons.IsBusy && TextStorage.TEXTS.ShowQuestionMessage(280) == DialogResult.Yes)
			{
				LoadShopIcons();
			}
			return;
		}
		ICONS shopIcons = ShopIcons;
		if (shopIcons.SortedImage != null)
		{
			if (ShopIconsWindow != null)
			{
				CStorage.ResetBuffer();
				ShopIconsWindow.CurrentIconName = pwGItem.sIconPath;
				try
				{
					ShopIconsWindow.ShowDialog(this);
				}
				catch (Exception)
				{
				}
				if (CommonStorage.sData != null)
				{
					sIconPath.Text = CommonStorage.sData;
				}
			}
		}
		else if (shopIcons.Icons != null)
		{
			int? vImageCount = null;
			int? hImageCount = null;
			Size imageSize = new Size(shopIcons.icon_width, shopIcons.icon_height);
			ICONS shopIcons2 = ShopIcons;
			ICONS shopIcons3 = ShopIcons;
			ImageSelectorConfig config = new ImageSelectorConfig(imageSize, shopIcons3.IconNamesCount, hImageCount, vImageCount, shopIcons2.GetIconByIndex);
			ICONS shopIcons4 = ShopIcons;
			int? currentImageIndex = shopIcons4.GetIconIndexInFile(pwGItem.sIconPath);
			FastImageSelectorWindow fastImageSelectorWindow = new FastImageSelectorWindow(config, currentImageIndex);
			if (fastImageSelectorWindow.ShowDialog(this) == DialogResult.OK)
			{
				string iconName = ShopIcons.GetIconName(fastImageSelectorWindow.ResultImageIndex);
				if (iconName != null)
				{
					sIconPath.Text = iconName;
				}
			}
		}
		else if (TextStorage.TEXTS.ShowQuestionMessage(280) == DialogResult.Yes)
		{
			mnuSelectSurfacesPck_Click(null, null);
		}
	}

	private void RefreshIcon()
	{
		GSHOP_ITEM_PW gSHOP_ITEM_PW = pwGItem;
		if (gSHOP_ITEM_PW != null)
		{
			string text = gSHOP_ITEM_PW.sIconPath;
			if (text != null && text.StartsWith("Surfaces\\", StringComparison.OrdinalIgnoreCase))
			{
				text = "surfaces\\" + text.Substring(9);
			}
			Image image = bSurfacesLoaded && ShopIcons != null
				? ShopIcons.GetIcon(text, IsTga: false)
				: LoadSingleShopIcon(text);
			if (image != null)
			{
				ShopItemIcon.Image = image;
				GC.KeepAlive(this);
			}
		}
	}

	private Image LoadSingleShopIcon(string iconName)
	{
		if (string.IsNullOrWhiteSpace(iconName)) return null;
		string normalized = iconName.Replace('/', '\\').ToLowerInvariant();
		if (!normalized.StartsWith("surfaces\\", StringComparison.OrdinalIgnoreCase)) normalized = "surfaces\\" + normalized.TrimStart('\\');
		if (ShopIcons == null)
		{
			(ShopIcons = new ICONS(CStorage)).IsGShop = true;
			ShopIcons.icon_width = 128;
			ShopIcons.icon_height = 128;
		}
		Image cached = ShopIcons.GetIcon(normalized, IsTga: false);
		if (cached != null) return cached;

		Bitmap bitmap = null;
		try
		{
			if (eLC.Params.UsePck)
			{
				if (PCKs == null || !PCKs.LoadIfNotLoaded("surfaces") || !PCKs["surfaces"].Pck.OpenRead()) return null;
				try
				{
					int index;
					if (!PCKs["surfaces"].FileTableIndices.TryGetValue(normalized, out index)) return null;
					byte[] content = PCKs["surfaces"].Pck.GetFileContent(index);
					using (var stream = new MemoryStream(content, false))
					{
						var reader = new PfimImageReader();
						try
						{
							if (!reader.TryReadShopIcon(stream, 128, out bitmap)) return null;
						}
						finally
						{
							(reader as IDisposable)?.Dispose();
						}
					}
				}
				finally
				{
					PCKs["surfaces"].Close();
				}
			}
			else
			{
				string root = eLC.Params.SurfacesPckDir;
				if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root)) return null;
				string relative = normalized.Substring("surfaces\\".Length);
				string file = Path.Combine(root, relative);
				if (!File.Exists(file)) return null;
				using (var stream = File.OpenRead(file))
				{
					var reader = new PfimImageReader();
					try
					{
						if (!reader.TryReadShopIcon(stream, 128, out bitmap)) return null;
					}
					finally
					{
						(reader as IDisposable)?.Dispose();
					}
				}
			}
			if (bitmap != null && ShopIcons.TryAddIcon(normalized, bitmap))
			{
				ShopIcons.icons_count = ShopIcons.IconNamesCount;
				return ShopIcons.GetIcon(normalized, IsTga: false);
			}
		}
		catch
		{
			// A ausência de uma miniatura não deve impedir a edição do GShop.
		}
		bitmap?.Dispose();
		return null;
	}

	private void dgwItems1_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		if (e.Column.Index == MCOLUMNS.price)
		{
			double num = Convert.ToDouble((string)e.CellValue1);
			double num2 = Convert.ToDouble((string)e.CellValue2);
			if (num > num2)
			{
				e.SortResult = 1;
			}
			else if (num < num2)
			{
				e.SortResult = -1;
			}
			else
			{
				e.SortResult = 0;
			}
			e.Handled = true;
		}
		else if (e.Column.Index == MCOLUMNS.name)
		{
			e.SortResult = global::RSGlobal.RSGlobal.StrCmpLogical((string)e.CellValue1, (string)e.CellValue2);
			e.Handled = true;
		}
		GC.KeepAlive(this);
	}

	private void sDescription_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void sDescription_MouseMove(object sender, MouseEventArgs e)
	{
		string text = sDescription.Text;
		IntPtr handle = ((Control)sender).Handle;
		ItemsToolTip1.ShowToolTip(handle, string.Join("\r\n", global::RSGlobal.RSGlobal.SplitTextWithLines(text, 60)));
		GC.KeepAlive(this);
	}

	private void dgwItems1_MouseLeave(object sender, EventArgs e)
	{
		CursorIsUnderItems = false;
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void dgwItems1_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		CursorIsUnderItems = false;
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void tmrItemsToolTip_Tick(object sender, EventArgs e)
	{
		tmrItemsToolTip.Enabled = false;
		if (RowIndexUnderCursor >= 0)
		{
			int rowIndexUnderCursor = RowIndexUnderCursor;
			if (rowIndexUnderCursor < dgwItems1.RowCount)
			{
				int num = (int)dgwItems1.Rows[rowIndexUnderCursor].Tag;
				if (CursorIsUnderItems && num < (nint)DataFiles.GShop.Items.LongLength && DataFiles.GShop.Items[num].ItemInfo != null)
				{
					GSHOP_ITEM[] items = DataFiles.GShop.Items;
					if (eLC.IsItemExist(items[num].ItemInfo.pos))
					{
						if (HINTS.ToolTipWindow != null)
						{
							IntPtr handle = dgwItems1.Handle;
							GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
							HINTS.ShowElementToolTip(handle, items2[num].ItemInfo.pos, IsShopPrice: false, bUnlimited: false, null);
						}
						goto IL_0143;
					}
				}
				if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
				{
					HINTS.ToolTipWindow.SmoothHide();
				}
				goto IL_0143;
			}
		}
		GC.KeepAlive(this);
		return;
		IL_0143:
		GC.KeepAlive(this);
	}

	private void dgwItems1_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		CursorIsUnderItems = true;
	}

	private void sName_TextChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					TextBox textBox = sName;
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).sName = textBox.Text;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedItems();
		}
	}

	private void Status176_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					decimal value = numericUpDown_Status176More.Value;
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Status = (uint)value;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (DataFiles.GShop.VersionPW < PW_GSHOP_VERSION.PW_1_7_6)
		{
			decimal value2 = numericUpDown_Status176More.Value;
			if (value2 > 19m)
			{
				numericUpDown_Status176More.Value = 19m;
			}
		}
	}

	private void ItemID_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					decimal value = ItemID.Value;
					ref int itemID = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).ItemID;
					itemID = (int)value;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			int itemID2 = pwGItem.ItemID;
			eListCollection eListCollection2 = eLC;
			int[] mattersLists = eListCollection2.MattersLists;
			eListCollection eListCollection3 = eListCollection2;
			ITEMPOS itemPos = eListCollection3.FindItemPos(mattersLists, itemID2);
			ITEMINFO itemInfo = eListCollection3.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
			pwGItem.ItemInfo = itemInfo;
			if (pwGItem.ItemInfo != null)
			{
				if (mnuAutoSetName.Checked)
				{
					mnuSetNamesByGoodsNames_Click(null, null);
				}
				if (mnuAutoSetDescription.Checked)
				{
					mnuSetItemDescriptionByGoodsDescription_Click(null, null);
				}
			}
			RefreshSelectedItems();
			UpdatePropsInElements(bOnlyRecalculate: true);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		}
		GC.KeepAlive(this);
	}

	private void Count_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange && mnuAutoRecalculatePrice.Checked)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num2];
					if (gSHOP_ITEM_PW.Count >= 1)
					{
						decimal value = Count.Value;
						double num3 = gSHOP_ITEM_PW.Count;
						double num4 = gSHOP_ITEM_PW.Price / num3;
						double num5 = (double)value * num4;
						if (Math.Abs(gSHOP_ITEM_PW.Price - num5) > 0.01)
						{
							gSHOP_ITEM_PW.Price = num5;
						}
					}
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			bool flag = !DontChange;
			DontChange = true;
			decimal value2 = (decimal)pwGItem.Price;
			Price.Value = value2;
			if (flag)
			{
				DontChange = false;
			}
		}
		if (!DontChange)
		{
			int num6 = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num7 = (int)dgwItems1.SelectedRows[num6].Tag;
					decimal value3 = Count.Value;
					ref int count = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num7]).Count;
					count = (int)value3;
					num6++;
				}
				while (num6 < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedItems();
			UpdatePropsInElements(bOnlyRecalculate: true);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		}
		GC.KeepAlive(this);
	}

	private void Price_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					decimal value = Price.Value;
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Price = (double)value;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedItems();
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		}
		GC.KeepAlive(this);
	}

	private void IsHide_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void GiftID_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					decimal value = GiftID.Value;
					ref int giftID = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).GiftID;
					giftID = (int)value;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		int giftID2 = pwGItem.GiftID;
		eListCollection eListCollection2 = eLC;
		int[] mattersLists = eListCollection2.MattersLists;
		eListCollection eListCollection3 = eListCollection2;
		ITEMPOS itemPos = eListCollection3.FindItemPos(mattersLists, giftID2);
		ITEMINFO itemInfo = eListCollection3.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		if (itemInfo != null)
		{
			GiftIcon.Image = eLC.Icons.GetIcon(itemInfo.IconName, IsTga: false);
		}
		else
		{
			GiftIcon.Image = null;
		}
		GC.KeepAlive(this);
	}

	private void SellBeginTime_ValueChanged(object sender, EventArgs e)
	{
	}

	private void SellEndTime_ValueChanged(object sender, EventArgs e)
	{
	}

	private void sDescription_TextChanged(object sender, EventArgs e)
	{
		if (sDescription.Focused)
		{
			string text = sDescription.Text;
			IntPtr handle = ((Control)sender).Handle;
			ItemsToolTip1.ShowToolTip(handle, string.Join("\r\n", global::RSGlobal.RSGlobal.SplitTextWithLines(text, 60)));
		}
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				TextBox textBox = sDescription;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).sDescription = global::RSGlobal.RSGlobal.CrLF2rn(textBox.Text);
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void RefreshItem()
	{
		dgwItems1_SelectionChanged(null, null);
	}

	private void FileIcon_DoubleClick(object sender, EventArgs e)
	{
		SelectIcon();
	}

	private void ShopIconPath_DoubleClick(object sender, EventArgs e)
	{
		SelectIcon();
	}

	private void ItemID_DoubleClick(object sender, EventArgs e)
	{
		decimal value = ItemID.Value;
		int num = ShowSelectItem((int)value);
		if (num > 0)
		{
			decimal value2 = num;
			ItemID.Value = value2;
		}
		GC.KeepAlive(this);
	}

	private void GiftID_DoubleClick(object sender, EventArgs e)
	{
		decimal value = GiftID.Value;
		int num = ShowSelectItem((int)value);
		if (num > 0)
		{
			decimal value2 = num;
			GiftID.Value = value2;
		}
		GC.KeepAlive(this);
	}

	private void cmdPasteColorTag_Click(object sender, EventArgs e)
	{
		colordialog.Color = PrevColorTag;
		if (colordialog.ShowDialog(this) == DialogResult.OK)
		{
			string value = RSCommon.Color2ColorTag(colordialog.Color);
			int selectionStart = sDescription.SelectionStart;
			string text = sDescription.Text;
			sDescription.Text = text.Insert(sDescription.SelectionStart, value);
			sDescription.SelectionStart = selectionStart + 7;
			sDescription.Focus();
			Color color = colordialog.Color;
			PrevColorTag = color;
		}
		GC.KeepAlive(this);
	}

	private void RefreshStatus()
	{
		object[] vars = new object[1] { dgwItems1.RowCount };
		string text = TextStorage.TEXTS._GetText(66, 0, vars);
		staItemsCount.Text = text;
		mnuSave.Enabled = IsFileChanged;
		mbSave.Enabled = IsFileChanged;
		byte b = (byte)((DataFiles.GShop != null && DataFiles.GShop.FileLoaded) ? 1u : 0u);
		mbImport.Enabled = b != 0;
		byte b2 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mbExport.Enabled = b2 != 0;
		byte b3 = (byte)((DataFiles.GShop != null && DataFiles.GShop.FileLoaded) ? 1u : 0u);
		mbReload.Enabled = b3 != 0;
		byte b4 = (byte)((DataFiles.GShop != null && DataFiles.GShop.FileLoaded) ? 1u : 0u);
		mbTimestamp.Enabled = b4 != 0;
		GC.KeepAlive(this);
	}

	private int ShowSelectItem(int id)
	{
		eListCollection eListCollection2 = eLC;
		ITEMPOS iTEMPOS = eListCollection2.FindItemPos(eListCollection2.MattersLists, id);
		if (iTEMPOS != null)
		{
			ItemsWindow1.newitemlist = iTEMPOS.l;
			ItemsWindow1.newitemindex = iTEMPOS.e;
		}
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.bMultiSelect = false;
		CStorage.ResetBuffer();
		if (ItemsWindow1.ShowDialog() == DialogResult.OK)
		{
			int result = Convert.ToInt32(CommonStorage.sData);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return 0;
	}

	private void ItemIcon_Click(object sender, EventArgs e)
	{
		decimal value = ItemID.Value;
		int num = ShowSelectItem((int)value);
		if (num > 0)
		{
			decimal value2 = num;
			ItemID.Value = value2;
		}
		GC.KeepAlive(this);
	}

	private void GiftIcon_Click(object sender, EventArgs e)
	{
		decimal value = GiftID.Value;
		int num = ShowSelectItem((int)value);
		if (num > 0)
		{
			decimal value2 = num;
			GiftID.Value = value2;
		}
		GC.KeepAlive(this);
	}

	private void mnuClone_Click(object sender, EventArgs e)
	{
		AddItem();
	}

	private void mnuDelete_Click(object sender, EventArgs e)
	{
		DeleteSelectedItems();
	}

	private void mnuGoTo_Click(object sender, EventArgs e)
	{
		GoToSelectedItems();
	}

	private int GetItemRowIndex(int ItemIndex)
	{
		int num = 0;
		if (0 < dgwItems1.RowCount)
		{
			do
			{
				if ((int)dgwItems1.Rows[num].Tag != ItemIndex)
				{
					num++;
					continue;
				}
				return num;
			}
			while (num < dgwItems1.RowCount);
		}
		GC.KeepAlive(this);
		return -1;
	}

	private int GetItemIndex(int RowIndex)
	{
		int result = (int)dgwItems1.Rows[RowIndex].Tag;
		GC.KeepAlive(this);
		return result;
	}

	private void mnuSelectSurfacesPck_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(605, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void UpdateTitle()
	{
		if (DataFiles.GShop != null)
		{
			string text = DataFiles.GShop.VersionPW switch
			{
				PW_GSHOP_VERSION.PW_1_2_6 => "1.2.6", 
				PW_GSHOP_VERSION.PW_1_4_2_v27 => "1.4.2 (v27)", 
				PW_GSHOP_VERSION.PW_1_4_2_v29 => "1.4.2 (v29)", 
				PW_GSHOP_VERSION.PW_1_4_4 => "1.4.4+", 
				PW_GSHOP_VERSION.PW_1_5_3 => "1.5.3 (v145)", 
				PW_GSHOP_VERSION.PW_1_5_5_v156 => "1.5.5 (v156)", 
				PW_GSHOP_VERSION.PW_1_5_5_v181 => "1.5.5+ (v181)", 
				PW_GSHOP_VERSION.PW_1_6_0 => "1.6.0+", 
				PW_GSHOP_VERSION.PW_1_7_4 => "1.7.4 (server v352)", 
				PW_GSHOP_VERSION.PW_1_7_6 => "1.7.6+", 
				PW_GSHOP_VERSION.GSHOP_VERSION_9 => "1.8.3+", 
				PW_GSHOP_VERSION.GSHOP_VERSION_10 => "1.8.6+", 
				_ => "*", 
			};
			string fileName = DataFiles.GShop.FileName;
			string text2 = (IsFileChanged ? "*" : "");
			Text = text2 + fileName + " - " + text;
		}
	}

	private void RefreshCategories()
	{
		int num = 0;
		do
		{
			string text = "optCat";
			RadioButton radioButton = (RadioButton)tblCats.Controls[text + num];
			Category[] categories = DataFiles.GShop.Categories;
			radioButton.Text = categories[num].name;
			num++;
		}
		while (num < 8);
		GC.KeepAlive(this);
	}

	private void RefreshSubCategories()
	{
		int num = 0;
		do
		{
			string text = "optSubCat";
			RadioButton radioButton = (RadioButton)tblCats.Controls[text + num];
			int selectedCatIndex = SelectedCatIndex;
			if (selectedCatIndex > -1)
			{
				Category[] categories = DataFiles.GShop.Categories;
				if (num < (nint)categories[selectedCatIndex].SubCats.LongLength)
				{
					string text2 = ")";
					int selectedCatIndex2 = SelectedCatIndex;
					string text3 = " (";
					int selectedCatIndex3 = SelectedCatIndex;
					string text4 = DataFiles.GShop.Categories[selectedCatIndex3].SubCats[num];
					radioButton.Text = string.Concat(string.Concat(text4 + text3, DataFiles.GShop.GetCatItemsCount((uint)selectedCatIndex2, (uint)num)), text2);
					radioButton.Image = optAllSubCats.Image;
					goto IL_00fa;
				}
			}
			radioButton.Text = "";
			radioButton.Image = null;
			goto IL_00fa;
			IL_00fa:
			byte b = ((SelectedCatIndex > -1) ? ((byte)1) : ((byte)0));
			radioButton.Enabled = b != 0;
			int selectedSubCatIndex = SelectedSubCatIndex;
			if (selectedSubCatIndex > -1)
			{
				byte b2 = (byte)((num == selectedSubCatIndex) ? 1 : 0);
				radioButton.Checked = b2 != 0;
			}
			else
			{
				radioButton.Checked = false;
			}
			num++;
		}
		while (num < 8);
		byte b3 = ((SelectedSubCatIndex == -1) ? ((byte)1) : ((byte)0));
		optAllSubCats.Checked = b3 != 0;
		int selectedCatIndex4 = SelectedCatIndex;
		if (selectedCatIndex4 > -1)
		{
			if ((nint)DataFiles.GShop.Categories[selectedCatIndex4].SubCats.LongLength > 8)
			{
				int selectedCatIndex5 = SelectedCatIndex;
				Category[] categories2 = DataFiles.GShop.Categories;
				mbShowSubCat9.Text = categories2[selectedCatIndex5].SubCats[8];
				mbShowSubCat9.Visible = true;
				sepShowSubCat9.Visible = true;
			}
			else
			{
				mbShowSubCat9.Visible = false;
				sepShowSubCat9.Visible = false;
			}
		}
		GC.KeepAlive(this);
	}

	private void LoadGShop()
	{
		dgwItems1.Rows.Clear();
		_rowsCache.Clear();
		IsFileChanged = false;
		mnuSave.Enabled = false;
		if (!DataFiles.GShop.FileLoaded)
		{
			FileName = DataFiles.GShop.FileName;
			GC.KeepAlive(this);
			return;
		}
		byte b = ((DataFiles.GShop.VersionPW > PW_GSHOP_VERSION.PW_1_2_6) ? ((byte)1) : ((byte)0));
		mnuSaveToGshopSev.Visible = b != 0;
		byte b2 = ((DataFiles.GShop.VersionPW > PW_GSHOP_VERSION.PW_1_2_6) ? ((byte)1) : ((byte)0));
		mbTimestamp.Visible = b2 != 0;
		byte b3 = ((DataFiles.GShop.VersionPW > PW_GSHOP_VERSION.PW_1_2_6) ? ((byte)1) : ((byte)0));
		toolStripSeparator1.Visible = b3 != 0;
		uint timeStamp = DataFiles.GShop.TimeStamp;
		mbTimestamp.Text = CommonStorage.Timestamp2String(timeStamp, ShowSeconds: true);
		// Os ícones completos do surfaces ocupam centenas de MB. A abertura do
		// GShop usa miniaturas sob demanda e só carrega o catálogo quando o
		// usuário abre explicitamente o seletor de ícones.
		switch (DataFiles.GShop.VersionPW)
		{
		default:
			StartDate.Enabled = true;
			ControlType.Enabled = true;
			Day.Enabled = true;
			Flags.Enabled = true;
			grpGift.Enabled = true;
			break;
		case PW_GSHOP_VERSION.PW_1_4_2_v27:
		case PW_GSHOP_VERSION.PW_1_4_2_v29:
			StartDate.Enabled = true;
			ControlType.Enabled = true;
			Day.Enabled = true;
			Flags.Enabled = true;
			grpGift.Enabled = false;
			break;
		case PW_GSHOP_VERSION.PW_1_2_6:
			StartDate.Enabled = false;
			ControlType.Enabled = false;
			Day.Enabled = false;
			Flags.Enabled = false;
			grpGift.Enabled = false;
			break;
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
		{
			dgvOwnerNPCs.Rows.Clear();
			uint num = 8u;
			do
			{
				string[] array = new string[2] { "0", null };
				string text = TextStorage.TEXTS._GetText(10, 1, null);
				array[1] = text;
				DataGridViewRowCollection rows = dgvOwnerNPCs.Rows;
				object[] values = array;
				rows.Add(values);
				num--;
			}
			while (num != 0);
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v156)
		{
			MinVipLevel.Enabled = true;
			BuyTimesLimit.Enabled = true;
			BuyTimesLimitMode.Enabled = true;
			lblMinVipLevel.Enabled = true;
			lblBuyTimesLimit.Enabled = true;
		}
		else
		{
			MinVipLevel.Enabled = false;
			BuyTimesLimit.Enabled = false;
			BuyTimesLimitMode.Enabled = false;
			lblMinVipLevel.Enabled = false;
			lblBuyTimesLimit.Enabled = false;
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_5_v181)
		{
			Occupation.Enabled = true;
			lblOccupationText.Enabled = true;
		}
		else
		{
			Occupation.Enabled = false;
			lblOccupationText.Enabled = false;
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_6_0 && DataFiles.GShop.VersionPW != PW_GSHOP_VERSION.PW_1_7_4)
		{
			TaskID.Enabled = true;
			TaskSpace.Enabled = true;
		}
		else
		{
			TaskID.Enabled = false;
			TaskSpace.Enabled = false;
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_7_6 || DataFiles.GShop.VersionPW == PW_GSHOP_VERSION.PW_1_7_4)
		{
			reserved1.Enabled = true;
			reserved2.Enabled = true;
			reserved3.Enabled = DataFiles.GShop.VersionPW != PW_GSHOP_VERSION.PW_1_7_4;
			reserved4.Enabled = DataFiles.GShop.VersionPW != PW_GSHOP_VERSION.PW_1_7_4;
		}
		else
		{
			reserved1.Enabled = false;
			reserved2.Enabled = false;
			reserved3.Enabled = false;
			reserved4.Enabled = false;
		}
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
		{
			Status.Visible = false;
			numericUpDown_Status176More.Visible = true;
			numericUpDown_Status176More.Enabled = true;
		}
		else
		{
			Status.Visible = true;
			numericUpDown_Status176More.Visible = false;
			numericUpDown_Status176More.Enabled = false;
		}
		if ((nint)DataFiles.GShop.Categories.LongLength > 1 && DataFiles.GShop.Categories[1].SubCatsCount > 8)
		{
			bFashionSubCat9Exists = true;
		}
		else
		{
			bFashionSubCat9Exists = false;
		}
		mnuShowFashionSubCat9.Visible = bFashionSubCat9Exists;
		LoadingComplete = true;
		SelectedCatIndex = -3;
		SelectedSubCatIndex = -3;
		FileName = DataFiles.GShop.FileName;
		RefreshCategories();
		if (DataFiles.GShop.ItemsCount < 500)
		{
			SelectCat(-1);
		}
		else
		{
			int num2 = (int)(DataFiles.GShop.ItemsCount - 1);
			SelectItems(new int[1] { num2 });
		}
		UpdateTitle();
		RefreshStatus();
		RefreshExtraOptions();
	}

	private void dgwItems1_MouseHover(object sender, EventArgs e)
	{
		if (dgwItems1.RowCount > 20)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		GC.KeepAlive(this);
	}

	private void optCat_MouseDown(object sender, MouseEventArgs e)
	{
		CatMousePressed = true;
		RadioButton radioButton = (RadioButton)sender;
		int index = -1;
		string text = "optAllCats";
		if (radioButton.Name != text)
		{
			int startIndex = radioButton.Name.Length - 1;
			index = Convert.ToInt32(radioButton.Name.Substring(startIndex));
		}
		SelectCat(index);
		CatMousePressed = false;
	}

	private void optSubCat_MouseDown(object sender, MouseEventArgs e)
	{
		SubCatMousePressed = true;
		RadioButton radioButton = (RadioButton)sender;
		int index = -1;
		string text = "optAllSubCats";
		if (radioButton.Name != text)
		{
			int startIndex = radioButton.Name.Length - 1;
			index = Convert.ToInt32(radioButton.Name.Substring(startIndex));
		}
		SelectSubCat(index);
		SubCatMousePressed = false;
	}

	private void SelectCat(int Index, [MarshalAs(UnmanagedType.U1)] bool AutoSelectAllSubCats)
	{
		if (Index == SelectedCatIndex)
		{
			return;
		}
		SelectedCatIndex = Index;
		RadioButton radioButton;
		switch (Index)
		{
		case -2:
			radioButton = optFilter;
			optAllSubCats.Enabled = false;
			break;
		case -1:
			FilterMode = FILTER_MODE.None;
			optAllSubCats.Enabled = true;
			radioButton = optAllCats;
			break;
		default:
		{
			FilterMode = FILTER_MODE.None;
			optAllSubCats.Enabled = true;
			string text = "optCat";
			radioButton = (RadioButton)tblCats.Controls[text + Index];
			break;
		}
		}
		int num = 0;
		do
		{
			string text2 = "optCat";
			RadioButton radioButton2 = (RadioButton)tblCats.Controls[text2 + num];
			if (radioButton2 != radioButton)
			{
				radioButton2.Checked = false;
			}
			num++;
		}
		while (num < 8);
		radioButton.Checked = true;
		RefreshSubCategories();
		string text3 = "optAllCats";
		optAllCats.Checked = radioButton.Name == text3;
		string text4 = "optFilter";
		optFilter.Checked = radioButton.Name == text4;
		if (AutoSelectAllSubCats || Index < 0)
		{
			SelectedSubCatIndex = -3;
			SelectSubCat(-1);
		}
		if (Index > -1)
		{
			string text5 = TextStorage.TEXTS._GetText(272, 0, null);
			mnuImport.Text = text5;
		}
		else
		{
			string text6 = TextStorage.TEXTS._GetText(272, 1, null);
			mnuImport.Text = text6;
		}
		GC.KeepAlive(this);
	}

	private void SelectCat(int Index)
	{
		SelectCat(Index, AutoSelectAllSubCats: true);
	}

	private void SelectSubCat(int Index)
	{
		if (Index == SelectedSubCatIndex)
		{
			return;
		}
		if (Index > 7)
		{
			if (SelectedCatIndex == 1 && Index == 8)
			{
				mnuShowFashionSubCat9_Click(null, null);
			}
			else
			{
				object[] vars = new object[1] { Index + 1 };
				TextStorage.TEXTS.ShowMessage(517, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
			GC.KeepAlive(this);
			return;
		}
		RadioButton radioButton = optAllSubCats;
		if (Index > -1)
		{
			string text = "optSubCat";
			radioButton = (RadioButton)tblCats.Controls[text + Index];
		}
		string text2 = "optAllSubCats";
		bool flag = radioButton.Name == text2;
		int num = 0;
		do
		{
			string text3 = "optSubCat";
			RadioButton radioButton2 = (RadioButton)tblCats.Controls[text3 + num];
			if (radioButton2 != radioButton)
			{
				radioButton2.Checked = false;
			}
			num++;
		}
		while (num < 8);
		radioButton.Checked = true;
		optAllSubCats.Checked = flag;
		SelectedSubCatIndex = Index;
		FilterItems();
	}

	private void SelectSubCat(int CatIndex, int SubCatIndex)
	{
		SelectCat(CatIndex, AutoSelectAllSubCats: false);
		SelectSubCat(SubCatIndex);
	}

	private void sDescription_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control && e.KeyCode == Keys.A)
		{
			((TextBox)sender).SelectAll();
			e.Handled = true;
		}
		GC.KeepAlive(this);
	}

	private void sIconPath_TextChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					TextBox textBox = sIconPath;
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).sIconPath = textBox.Text;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		RefreshIcon();
	}

	private string SecondsToString(uint time)
	{
		string result = CommonStorage.SecondsToString(time);
		GC.KeepAlive(this);
		return result;
	}

	private void Duration_TextChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				TextBox duration = Duration;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Duration = CommonStorage.StringToSeconds(duration.Text);
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void cmdHour_Click(object sender, EventArgs e)
	{
		object[] vars = new object[1] { 1 };
		string text = TextStorage.TEXTS._GetText(228, 0, vars);
		Duration.Text = text;
		GC.KeepAlive(this);
	}

	private void cmdDay_Click(object sender, EventArgs e)
	{
		object[] vars = new object[1] { 1 };
		string text = TextStorage.TEXTS._GetText(227, 0, vars);
		Duration.Text = text;
		GC.KeepAlive(this);
	}

	private void cmdMonth_Click(object sender, EventArgs e)
	{
		object[] vars = new object[1] { 30 };
		string text = TextStorage.TEXTS._GetText(227, 2, vars);
		Duration.Text = text;
		GC.KeepAlive(this);
	}

	private void cmdForever_Click(object sender, EventArgs e)
	{
		string text = TextStorage.TEXTS._GetText(170, 0, null);
		Duration.Text = text;
		GC.KeepAlive(this);
	}

	private void Duration_Leave(object sender, EventArgs e)
	{
		Duration.Text = SecondsToString(pwGItem.Duration);
		if (!DontChange && LoadingComplete && pwGItem.Duration != 0)
		{
			decimal num = 1m;
			if (PileNumMax.Value > num && PileNumMax.Enabled && TextStorage.TEXTS.ShowQuestionMessage(388) == DialogResult.Yes)
			{
				decimal value = 1m;
				PileNumMax.Value = value;
			}
		}
		GC.KeepAlive(this);
	}

	private void Status_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
		{
			return;
		}
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					ComboBox status = Status;
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Status = (uint)status.SelectedIndex;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		ComboBox status2 = Status;
		int control = ControlType.SelectedIndex - 1;
		if (!CheckControlTypeAndStatus((CONTROL_TYPE)control, status2.SelectedIndex))
		{
			ControlType.SelectedIndex = 0;
		}
		GC.KeepAlive(this);
	}

	private void StartDate_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				DateTime value = StartDate.Value;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).StartDate = global::RSGlobal.RSGlobal.DateTime2Timestamp(value);
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void ExpireDate_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				DateTime value = ExpireDate.Value;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).ExpireDate = global::RSGlobal.RSGlobal.DateTime2Timestamp(value);
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void ControlType_SelectedIndexChanged(object sender, EventArgs e)
	{
		CONTROL_TYPE controlType = (CONTROL_TYPE)(ControlType.SelectedIndex - 1);
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems1.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems1.SelectedRows[num].Tag;
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).ControlType = (int)controlType;
					num++;
				}
				while (num < dgwItems1.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		ComboBox status = Status;
		int control = ControlType.SelectedIndex - 1;
		if (!CheckControlTypeAndStatus((CONTROL_TYPE)control, status.SelectedIndex))
		{
			Status.SelectedIndex = 0;
		}
		GC.KeepAlive(this);
	}

	private void Day_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = Day.Value;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Day = (uint)(int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void Flags_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = Flags.Value;
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Flags = (uint)(int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void GiftCount_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = GiftCount.Value;
				ref int giftCount = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).GiftCount;
				giftCount = (int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void LogPrice_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				decimal value = LogPrice.Value;
				ref uint logPrice = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).LogPrice;
				logPrice = (uint)(int)value;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void GiftDuration_TextChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				TextBox giftDuration = GiftDuration;
				ref uint giftDuration2 = ref ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).GiftDuration;
				giftDuration2 = CommonStorage.StringToSeconds(giftDuration.Text);
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void GiftDuration_Leave(object sender, EventArgs e)
	{
		GiftDuration.Text = SecondsToString(pwGItem.GiftDuration);
		GC.KeepAlive(this);
	}

	private void ItemIcon_MouseMove(object sender, MouseEventArgs e)
	{
		ShowItemToolTipForIcon(pwGItem?.ItemInfo, sender);
	}

	private void GiftIcon_MouseMove(object sender, MouseEventArgs e)
	{
		ShowItemToolTipForIcon(pwGItem?.ItemInfo, sender, isGift: true);
	}

	private void ItemIcon_MouseLeave(object sender, EventArgs e)
	{
		HideItemToolTip();
	}

	private void GiftIcon_MouseLeave(object sender, EventArgs e)
	{
		HideItemToolTip();
	}

	private void ShowItemToolTipForIcon(ITEMINFO itemInfo, object sender, bool isGift = false)
	{
		if (HINTS.ToolTipWindow == null)
		{
			GC.KeepAlive(this);
			return;
		}
		if (isGift)
		{
			if (pwGItem == null || pwGItem.GiftID == 0)
			{
				GC.KeepAlive(this);
				return;
			}
			ITEMPOS iTEMPOS = eLC.FindItemPos(eLC.MattersLists, pwGItem.GiftID);
			if (iTEMPOS != null && eLC.IsItemExist(iTEMPOS))
			{
				HINTS.ShowElementToolTip(((Control)sender).Handle, iTEMPOS, IsShopPrice: false, bUnlimited: false, null);
			}
		}
		else if (itemInfo != null && eLC.IsItemExist(itemInfo.pos))
		{
			HINTS.ShowElementToolTip(((Control)sender).Handle, itemInfo.pos, IsShopPrice: false, bUnlimited: false, null);
		}
		GC.KeepAlive(this);
	}

	private void HideItemToolTip()
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void ChangeCat()
	{
		GSHOP_ITEM_PW gSHOP_ITEM_PW = pwGItem;
		uint subCatIndex = gSHOP_ITEM_PW.SubCatIndex;
		uint catIndex = gSHOP_ITEM_PW.CatIndex;
		if (new CategorySelector_PW(CStorage, DataFiles.GShop, (int)catIndex, (int)subCatIndex).ShowDialog(this) == DialogResult.OK)
		{
			if (!DontChange)
			{
				int num = 0;
				if (0 < dgwItems1.SelectedRows.Count)
				{
					do
					{
						int num2 = (int)dgwItems1.SelectedRows[num].Tag;
						ref int reference = ref CommonStorage.iarr1[0];
						((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).CatIndex = (uint)reference;
						num++;
					}
					while (num < dgwItems1.SelectedRows.Count);
				}
				FileChanged();
				RefreshStatus();
			}
			if (!DontChange)
			{
				int num3 = 0;
				if (0 < dgwItems1.SelectedRows.Count)
				{
					do
					{
						int num4 = (int)dgwItems1.SelectedRows[num3].Tag;
						ref int reference2 = ref CommonStorage.iarr1[1];
						((GSHOP_ITEM_PW)DataFiles.GShop.Items[num4]).SubCatIndex = (uint)reference2;
						num3++;
					}
					while (num3 < dgwItems1.SelectedRows.Count);
				}
				FileChanged();
				RefreshStatus();
			}
			int selectedItemIndex = SelectedItemIndex;
			txtCat.Text = DataFiles.GShop.GetItemCategory(selectedItemIndex);
			FileChanged();
			RefreshCategories();
			if (SelectedCatIndex > -1)
			{
				RefreshSubCategories();
				int[] array = new int[dgwItems1.SelectedRows.Count];
				int num5 = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						array[num5] = GetItemIndex(dgwItems1.SelectedRows[num5].Index);
						num5++;
					}
					while (num5 < (nint)array.LongLength);
				}
				int num6 = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						bool clearSelection = num6 == 0;
						SelectItem(array[num6], clearSelection, AutoSelectCat: true);
						num6++;
					}
					while (num6 < (nint)array.LongLength);
				}
			}
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		}
		GC.KeepAlive(this);
	}

	private void cmdChangeCat_Click(object sender, EventArgs e)
	{
		ChangeCat();
	}

	private void txtCat_DoubleClick(object sender, EventArgs e)
	{
		ChangeCat();
	}

	private void PileNumMax_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					decimal value = PileNumMax.Value;
					string fieldUName = "pile_num_max";
					ITEMPOS pos = DataFiles.GShop.Items[num2].ItemInfo.pos;
					eLC.SetValue(pos, fieldUName, value.ToString());
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_CURRENT_ITEM, 0, 0);
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		RefreshSelectedItems();
		RAE.RSGlobal.replaced = true;
	}

	private void SellPrice_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					decimal value = SellPrice.Value;
					string fieldUName = "price";
					ITEMPOS pos = DataFiles.GShop.Items[num2].ItemInfo.pos;
					eLC.SetValue(pos, fieldUName, value.ToString());
					UpdatePropsInElements(bOnlyRecalculate: true);
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_CURRENT_ITEM, 0, 0);
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		RAE.RSGlobal.replaced = true;
		GC.KeepAlive(this);
	}

	private void BuyPrice_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					decimal value = BuyPrice.Value;
					string fieldUName = "shop_price";
					ITEMPOS pos = DataFiles.GShop.Items[num2].ItemInfo.pos;
					eLC.SetValue(pos, fieldUName, value.ToString());
					UpdatePropsInElements(bOnlyRecalculate: true);
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_CURRENT_ITEM, 0, 0);
					global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		RAE.RSGlobal.replaced = true;
		GC.KeepAlive(this);
	}

	private void bwLoadShopIcons_ProgressChanged(object sender, ProgressChangedEventArgs e)
	{
		object[] vars = new object[1] { e.ProgressPercentage };
		string text = TextStorage.TEXTS._GetText(234, 0, vars);
		mnuSelectSurfacesPck.Text = text;
		GC.KeepAlive(this);
	}

	private void mnuSearch_Click(object sender, EventArgs e)
	{
		txtSearch.Focus();
		txtSearch.SelectAll();
		GC.KeepAlive(this);
	}

	private void mnuChangeCat_Click(object sender, EventArgs e)
	{
		ChangeCat();
	}

	private void cmdGoToItem_Click(object sender, EventArgs e)
	{
		GoToSelectedItems();
	}

	private void GoToSelectedItems()
	{
		int num = -1;
		List<int> list = new List<int>();
		int num2 = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num3 = (int)dgwItems1.SelectedRows[num2].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num3].ItemInfo))
				{
					if (num == -1)
					{
						num = DataFiles.GShop.Items[num3].ItemInfo.pos.l;
					}
					int e = DataFiles.GShop.Items[num3].ItemInfo.pos.e;
					if (DataFiles.GShop.Items[num3].ItemInfo.pos.l == num && !list.Contains(e))
					{
						list.Add(e);
					}
				}
				num2++;
			}
			while (num2 < dgwItems1.SelectedRows.Count);
		}
		int[] array = list.ToArray();
		Array.Sort(array);
		if (list.Count != 0)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_LIST, num, 0);
			IntPtr objectPointer = global::RSGlobal.RSGlobal.GetObjectPointer(array);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_ITEMS, array.Length, objectPointer);
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(257);
		}
		GC.KeepAlive(this);
	}

	private void mnuSetNamesByGoodsNames_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
					SetItemNameByGoodsName(items2[num2], bPlusItemCount: false);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		bool flag = !DontChange;
		DontChange = true;
		sName.Text = pwGItem.sName;
		if (flag)
		{
			DontChange = false;
		}
		FileChanged();
		RefreshSelectedItems();
	}

	private void SetItemNameByGoodsName(GSHOP_ITEM Item, [MarshalAs(UnmanagedType.U1)] bool bPlusItemCount)
	{
		string text = Item.ItemInfo.name;
		if (bPlusItemCount)
		{
			int count = Item.Count;
			if (count > 1)
			{
				int num = count;
				if (text.Length + num.ToString().Length + 3 <= 32)
				{
					string text2 = ")";
					text = string.Concat(text, string.Concat(" (" + Item.Count, text2));
				}
			}
		}
		Item.sName = text;
		GC.KeepAlive(this);
	}

	private void SetItemDescriptionByGoodsDescription(GSHOP_ITEM Item)
	{
		eListCollection eListCollection2 = eLC;
		ITEM_EXT_DESC descriptions = eListCollection2.Descriptions;
		if (descriptions != null && descriptions.Descriptions != null)
		{
			if (eListCollection2.IsDescExist(Item.ItemInfo.id))
			{
				string text = eLC.Descriptions.Descriptions[Item.ItemInfo.id];
				((GSHOP_ITEM_PW)Item).sDescription = text;
			}
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(247);
		}
		GC.KeepAlive(this);
	}

	private void mnuShowExtraOptions_Click(object sender, EventArgs e)
	{
		RefreshExtraOptions();
	}

	private void SaveSettings()
	{
		Profile.DefaultSection = "GShopEditor";
		object value = (int)base.WindowState;
		SettingsClass profile = Profile;
		profile.SaveSetting(profile.DefaultSection, "WindowState", value);
		object value2 = base.Left;
		SettingsClass profile2 = Profile;
		profile2.SaveSetting(profile2.DefaultSection, "Left", value2);
		object value3 = base.Top;
		SettingsClass profile3 = Profile;
		profile3.SaveSetting(profile3.DefaultSection, "Top", value3);
		object value4 = base.Width;
		SettingsClass profile4 = Profile;
		profile4.SaveSetting(profile4.DefaultSection, "Width", value4);
		object value5 = base.Height;
		SettingsClass profile5 = Profile;
		profile5.SaveSetting(profile5.DefaultSection, "Height", value5);
		object value6 = mnuShowExtraOptions.Checked;
		SettingsClass profile6 = Profile;
		profile6.SaveSetting(profile6.DefaultSection, "mnuShowExtraOptions", value6);
		object value7 = mnuShowPileNumBuyCount.Checked;
		SettingsClass profile7 = Profile;
		profile7.SaveSetting(profile7.DefaultSection, "mnuShowPileNumBuyCount", value7);
		object value8 = mnuAutoSetName.Checked;
		SettingsClass profile8 = Profile;
		profile8.SaveSetting(profile8.DefaultSection, "mnuAutoSetName", value8);
		object value9 = mnuAutoSetDescription.Checked;
		SettingsClass profile9 = Profile;
		profile9.SaveSetting(profile9.DefaultSection, "mnuAutoSetDescription", value9);
		object value10 = mnuAutoRecalculatePrice.Checked;
		SettingsClass profile10 = Profile;
		profile10.SaveSetting(profile10.DefaultSection, "mnuAutoRecalculatePrice", value10);
		object value11 = mnuAutoSetCatForImportedStyles.Checked;
		SettingsClass profile11 = Profile;
		profile11.SaveSetting(profile11.DefaultSection, "mnuAutoSetCatForImportedStyles", value11);
		Profile.DefaultSection = "Main";
	}

	private void LoadSettings()
	{
		Profile.DefaultSection = "GShopEditor";
		string setting = Profile.GetSetting("WindowState");
		if (setting == "0" || setting == "2")
		{
			base.WindowState = (FormWindowState)Convert.ToInt32(setting);
		}
		if (setting == "0")
		{
			string settingName = "Left";
			SettingsClass profile = Profile;
			base.Left = profile.GetSetting(settingName, base.Left, 0, 1000);
			string settingName2 = "Top";
			SettingsClass profile2 = Profile;
			base.Top = profile2.GetSetting(settingName2, base.Top, 0, 500);
			Size minimumSize = MinimumSize;
			string settingName3 = "Width";
			SettingsClass profile3 = Profile;
			base.Width = profile3.GetSetting(settingName3, base.Width, minimumSize.Width, 5000);
			Size minimumSize2 = MinimumSize;
			string settingName4 = "Height";
			SettingsClass profile4 = Profile;
			base.Height = profile4.GetSetting(settingName4, base.Height, minimumSize2.Height, 5000);
		}
		mnuShowExtraOptions.Checked = Profile.GetSetting("mnuShowExtraOptions", Default: true);
		mnuShowPileNumBuyCount.Checked = Profile.GetSetting("mnuShowPileNumBuyCount", Default: false);
		mnuAutoSetName.Checked = Profile.GetSetting("mnuAutoSetName", Default: true);
		mnuAutoSetDescription.Checked = Profile.GetSetting("mnuAutoSetDescription", Default: true);
		mnuAutoRecalculatePrice.Checked = Profile.GetSetting("mnuAutoRecalculatePrice", Default: true);
		mnuAutoSetCatForImportedStyles.Checked = Profile.GetSetting("mnuAutoSetCatForImportedStyles", Default: false);
		mnuShowItemCountInList.Checked = CommonStorage.AParams.ShowItemAmountInGshop;
		SetSaleOption((int)CommonStorage.AParams.CurrentGShopSaleOption);
		Profile.DefaultSection = "Main";
	}

	private void RefreshExtraOptions()
	{
		grpAdvanced.Visible = mnuShowExtraOptions.Checked;
		grpGift.Visible = mnuShowExtraOptions.Checked;
		int num = ((!mnuShowExtraOptions.Checked) ? grpParamsInElements.Top : grpAdvanced.Top) - grpDescription.Top - 3;
		grpDescription.Height = num;
		int num3;
		if (mnuShowExtraOptions.Checked && DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_5_3)
		{
			int num2 = -3 - grpOwnerNPCs.Width;
			num3 = grpGift.Width + num2;
		}
		else
		{
			num3 = grpGift.Width;
		}
		grpDescription.Width = num3;
		GC.KeepAlive(this);
	}

	private void mnuSetItemDescriptionByGoodsDescription_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num2].ItemInfo))
				{
					GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
					SetItemDescriptionByGoodsDescription(items2[num2]);
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		bool flag = !DontChange;
		DontChange = true;
		sDescription.Text = global::RSGlobal.RSGlobal.rn2CrLF(pwGItem.sDescription);
		if (flag)
		{
			DontChange = false;
		}
		FileChanged();
	}

	private void mnuAddFromElements_Click(object sender, EventArgs e)
	{
		AddFromElements();
	}

	public void SelectItemsByID(List<int> IDs)
	{
		List<int> list = new List<int>();
		List<int>.Enumerator enumerator = IDs.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				int current = enumerator.Current;
				int num = 0;
				if (0 >= (nint)DataFiles.GShop.Items.LongLength)
				{
					continue;
				}
				do
				{
					if (DataFiles.GShop.Items[num].ItemID == current)
					{
						list.Add(num);
					}
					num++;
				}
				while (num < (nint)DataFiles.GShop.Items.LongLength);
			}
			while (enumerator.MoveNext());
		}
		if (list.Count != 0)
		{
			SelectItems(list.ToArray());
		}
		else
		{
			TextStorage.TEXTS.ShowMessage(257, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		}
		GC.KeepAlive(this);
	}

	public void SelectItems(int[] ItemsIndices)
	{
		bool autoSelectCat = true;
		int num = ItemsIndices[0];
		if (num >= (nint)DataFiles.GShop.Items.LongLength)
		{
			GC.KeepAlive(this);
			return;
		}
		int catIndex = (int)((GSHOP_ITEM_PW)DataFiles.GShop.Items[num]).CatIndex;
		int subCatIndex = (int)((GSHOP_ITEM_PW)DataFiles.GShop.Items[num]).SubCatIndex;
		int num2 = 0;
		if (0 < (nint)ItemsIndices.LongLength)
		{
			while (true)
			{
				int num3 = ItemsIndices[num2];
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (catIndex == (int)((GSHOP_ITEM_PW)items[num3]).CatIndex)
				{
					GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
					if (subCatIndex == (int)((GSHOP_ITEM_PW)items2[num3]).SubCatIndex)
					{
						num2++;
						if (num2 >= (nint)ItemsIndices.LongLength)
						{
							break;
						}
						continue;
					}
				}
				autoSelectCat = false;
				SelectCat(-1);
				break;
			}
		}
		int num4 = 0;
		if (0 < (nint)ItemsIndices.LongLength)
		{
			do
			{
				bool clearSelection = num4 == 0;
				SelectItem(ItemsIndices[num4], clearSelection, autoSelectCat);
				num4++;
			}
			while (num4 < (nint)ItemsIndices.LongLength);
		}
	}

	public void SelectItems(int l, int[] indices)
	{
		List<int> list = new List<int>();
		int num = 0;
		if (0 < (nint)indices.LongLength)
		{
			do
			{
				int num2 = eLC.getid(l, indices[num]);
				int num3 = 0;
				if (0 < (nint)DataFiles.GShop.Items.LongLength)
				{
					do
					{
						if (DataFiles.GShop.Items[num3].ItemID == num2)
						{
							list.Add(num3);
						}
						num3++;
					}
					while (num3 < (nint)DataFiles.GShop.Items.LongLength);
				}
				num++;
			}
			while (num < (nint)indices.LongLength);
		}
		if (list.Count != 0)
		{
			SelectItems(list.ToArray());
		}
		else
		{
			TextStorage.TEXTS.ShowMessage(257, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		}
		GC.KeepAlive(this);
	}

	private void AddFromElements()
	{
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.bMultiSelect = true;
		CStorage.ResetBuffer();
		if (ItemsWindow1.ShowDialog() == DialogResult.OK && CommonStorage.sarr1 != null)
		{
			eList eList2 = eLC.Lists[ItemsWindow1.itemlist];
			string text = "FASHION_ESSENCE";
			string uListName = eList2.uListName;
			AddFromElements(global::RSGlobal.RSGlobal.StringArray2IntArray(CommonStorage.sarr1), uListName == text);
		}
		GC.KeepAlive(this);
	}

	public void AddFromElements(int[] ids, [MarshalAs(UnmanagedType.U1)] bool IsFashion)
	{
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		FilterMode = FILTER_MODE.None;
		if (DataFiles.GShop.VersionPW < PW_GSHOP_VERSION.PW_1_4_2_v27)
		{
			string text = "Стиль";
			IsFashion = !(DataFiles.GShop.Categories[1].name != text) && IsFashion;
		}
		IsFashion = mnuAutoSetCatForImportedStyles.Checked && IsFashion;
		if (SelectedSubCatIndex > -1)
		{
			int selectedCatIndex = SelectedCatIndex;
			Category[] categories = DataFiles.GShop.Categories;
			if ((uint)SelectedSubCatIndex >= categories[selectedCatIndex].SubCatsCount)
			{
				string subCatName = TextStorage.TEXTS._GetText(231, 0, null);
				int selectedSubCatIndex = SelectedSubCatIndex;
				selectedCatIndex = SelectedCatIndex;
				DataFiles.GShop.Categories[selectedCatIndex].AddSubCat(selectedSubCatIndex, subCatName);
				RefreshSubCategories();
			}
		}
		else
		{
			int selectedCatIndex2 = SelectedCatIndex;
			if (selectedCatIndex2 > -1 && DataFiles.GShop.Categories[selectedCatIndex2].SubCatsCount == 0)
			{
				string subCatName2 = TextStorage.TEXTS._GetText(231, 0, null);
				selectedCatIndex2 = SelectedCatIndex;
				DataFiles.GShop.Categories[selectedCatIndex2].AddSubCat(0, subCatName2);
				RefreshSubCategories();
			}
		}
		if (IsFashion)
		{
			int selectedCatIndex3 = SelectedCatIndex;
			if (selectedCatIndex3 != -1 && (selectedCatIndex3 != 1 || SelectedSubCatIndex != -1))
			{
				SelectedCatIndex = -3;
				SelectCat(1);
			}
		}
		int num = 0;
		if (0 < (nint)ids.LongLength)
		{
			do
			{
				int itemID = ids[num];
				DataFiles.GShop.AddNewItem(itemID);
				int id = ids[num];
				eListCollection eListCollection2 = eLC;
				int[] mattersLists = eListCollection2.MattersLists;
				eListCollection eListCollection3 = eListCollection2;
				ITEMPOS itemPos = eListCollection3.FindItemPos(mattersLists, id);
				ITEMINFO itemInfo = eListCollection3.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
				int num2 = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
				DataFiles.GShop.Items[num2].ItemInfo = itemInfo;
				int num3 = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
				ref ITEMINFO itemInfo2 = ref DataFiles.GShop.Items[num3].ItemInfo;
				if (itemInfo2 != null)
				{
					int num4 = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
					GSHOP_ITEM[] items = DataFiles.GShop.Items;
					SetItemNameByGoodsName(items[num4], bPlusItemCount: true);
					int num5 = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
					GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
					SetItemDescriptionByGoodsDescription(items2[num5]);
				}
				int num6 = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num6];
				if (IsFashion && itemInfo2 != null)
				{
					gSHOP_ITEM_PW.CatIndex = 1u;
					ref ITEMPOS pos = ref itemInfo2.pos;
					int valueI = eLC.GetValueI(pos, "equip_location");
					int valueI2 = eLC.GetValueI(pos, "gender");
					switch (valueI)
					{
					default:
					{
						int selectedCatIndex5 = SelectedCatIndex;
						if (selectedCatIndex5 > -1)
						{
							gSHOP_ITEM_PW.CatIndex = (uint)selectedCatIndex5;
							int selectedSubCatIndex2 = SelectedSubCatIndex;
							if (selectedSubCatIndex2 > -1)
							{
								gSHOP_ITEM_PW.SubCatIndex = (uint)selectedSubCatIndex2;
							}
						}
						break;
					}
					case 1:
						if (valueI2 == 0)
						{
							gSHOP_ITEM_PW.SubCatIndex = 0u;
						}
						else
						{
							gSHOP_ITEM_PW.SubCatIndex = 3u;
						}
						break;
					case 2:
						gSHOP_ITEM_PW.SubCatIndex = 4u;
						break;
					case 3:
						if (valueI2 == 0)
						{
							gSHOP_ITEM_PW.SubCatIndex = 1u;
						}
						else
						{
							gSHOP_ITEM_PW.SubCatIndex = 5u;
						}
						break;
					case 4:
						if (valueI2 == 0)
						{
							gSHOP_ITEM_PW.SubCatIndex = 2u;
						}
						else
						{
							gSHOP_ITEM_PW.SubCatIndex = 6u;
						}
						break;
					case 5:
					case 7:
						gSHOP_ITEM_PW.SubCatIndex = 5u;
						break;
					case 6:
					case 8:
						if (valueI2 == 0)
						{
							gSHOP_ITEM_PW.SubCatIndex = 0u;
						}
						else
						{
							gSHOP_ITEM_PW.SubCatIndex = 5u;
						}
						break;
					case 9:
						gSHOP_ITEM_PW.SubCatIndex = 7u;
						break;
					case 10:
					{
						if (bFashionSubCat9Exists)
						{
							gSHOP_ITEM_PW.SubCatIndex = 8u;
							break;
						}
						int selectedCatIndex4 = SelectedCatIndex;
						if (selectedCatIndex4 < 0 || selectedCatIndex4 == 0 || selectedCatIndex4 == 1)
						{
							gSHOP_ITEM_PW.CatIndex = 0u;
							gSHOP_ITEM_PW.SubCatIndex = 6u;
						}
						break;
					}
					}
				}
				else
				{
					int selectedCatIndex6 = SelectedCatIndex;
					if (selectedCatIndex6 > -1)
					{
						gSHOP_ITEM_PW.CatIndex = (uint)selectedCatIndex6;
						int selectedSubCatIndex3 = SelectedSubCatIndex;
						if (selectedSubCatIndex3 > -1)
						{
							gSHOP_ITEM_PW.SubCatIndex = (uint)selectedSubCatIndex3;
						}
					}
				}
				DataGridViewRow dataGridViewRow = CreateRow((int)((nint)DataFiles.GShop.Items.LongLength - 1), enableCache: false);
				if (dataGridViewRow != null)
				{
					dgwItems1.Rows.Add(dataGridViewRow);
				}
				num++;
			}
			while (num < (nint)ids.LongLength);
		}
		bool flag = !DontChange;
		DontChange = true;
		dgwItems1.ClearSelection();
		if (flag)
		{
			DontChange = false;
		}
		int rowIndex = dgwItems1.RowCount - 1;
		DataGridViewEx dataGridViewEx = dgwItems1;
		dgwItems1.CurrentCell = dataGridViewEx[MCOLUMNS.id, rowIndex];
		int num7 = ids.Length;
		int num8 = dgwItems1.RowCount - num7;
		if (num8 < dgwItems1.RowCount)
		{
			do
			{
				dgwItems1.Rows[num8].Selected = true;
				num8++;
			}
			while (num8 < dgwItems1.RowCount);
		}
		byte b = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		byte b2 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		contextMenuStrip_Items.Enabled = b2 != 0;
		byte b3 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpData.Enabled = b3 != 0;
		FileChanged();
		if (SelectedSubCatIndex < 0 && !IsFashion)
		{
			ChangeCat();
		}
		RefreshSubCategories();
		global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		GC.KeepAlive(this);
	}

	public void AddFromElements(int l, int[] ItemIndices)
	{
		int[] array = new int[(nint)ItemIndices.LongLength];
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				array[num] = eLC.getid(l, ItemIndices[num]);
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		eList eList2 = eLC.Lists[l];
		AddFromElements(array, eList2.uListName == "FASHION_ESSENCE");
		GC.KeepAlive(this);
	}

	private void cmdAddFromElements_Click(object sender, EventArgs e)
	{
		AddFromElements();
	}

	private void cmdRefreshItems_Click(object sender, EventArgs e)
	{
		RefreshAllItems();
	}

	public void RefreshAllItems()
	{
		FilterItems();
	}

	private void mnuAdvancedPriceChanger_Click(object sender, EventArgs e)
	{
		string[] array = new string[dgwItems1.SelectedRows.Count];
		int[] selectedItems = GetSelectedItems();
		int num = 0;
		if (0 < (nint)selectedItems.LongLength)
		{
			do
			{
				int num2 = selectedItems[num];
				array[num] = ((GSHOP_ITEM_PW)DataFiles.GShop.Items[num2]).Price.ToString();
				num++;
			}
			while (num < (nint)selectedItems.LongLength);
		}
		CommonStorage.sarr1 = array;
		if (new ChangeValuesWindow(array[0], CStorage, IsFloat: true, IsInt: false).ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		string[] sarr = CommonStorage.sarr1;
		int num3 = 0;
		if (0 < (nint)selectedItems.LongLength)
		{
			do
			{
				string value = sarr[num3];
				int num4 = selectedItems[num3];
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[num4]).Price = Convert.ToDouble(value);
				num3++;
			}
			while (num3 < (nint)selectedItems.LongLength);
		}
		RefreshSelectedItems();
		bool flag = !DontChange;
		DontChange = true;
		decimal value2 = (decimal)pwGItem.Price;
		Price.Value = value2;
		if (flag)
		{
			DontChange = false;
		}
		FileChanged();
	}

	private void mnuShowPileNumBuyCount_Click(object sender, EventArgs e)
	{
		Refresh_n_Column();
	}

	private void Refresh_n_Column()
	{
		clmn.Visible = mnuShowPileNumBuyCount.Checked;
		GC.KeepAlive(this);
	}

	private void mnuGoToItemCat_Click(object sender, EventArgs e)
	{
		SelectItem((int)dgwItems1.SelectedRows[0].Tag);
		GC.KeepAlive(this);
	}

	private void cmdGoToItemCat_Click(object sender, EventArgs e)
	{
		SelectItem((int)dgwItems1.SelectedRows[0].Tag);
		GC.KeepAlive(this);
	}

	private void mnuSaveToGshopSev_Click(object sender, EventArgs e)
	{
		string fn_sev = null;
		if (!CommonStorage.AParams.SaveGshopSevIntoCurrentDir)
		{
			string fileBaseName = global::RSGlobal.RSGlobal.GetFileBaseName(DataFiles.GShop.FileName);
			switch (fileBaseName.Substring(fileBaseName.Length - 1))
			{
			case "1":
				fn_sev = CommonStorage.Params.GShopSev1Path;
				break;
			case "2":
				fn_sev = CommonStorage.Params.GShopSev2Path;
				break;
			case "3":
				fn_sev = CommonStorage.Params.GShopSev3Path;
				break;
			}
		}
		fn_sev = DataFiles.GShop.SaveToSev(fn_sev);
		object[] vars = new object[1] { fn_sev };
		string message = TextStorage.TEXTS._GetText(918, 0, vars);
		ShowBackgroundMessage(message);
		GC.KeepAlive(this);
	}

	private void mnuExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void mnuShowJustNotFoundedItems_Click(object sender, EventArgs e)
	{
		_rowsCache.Clear();
		FilterItems(FILTER_MODE.NotFoundedItems);
	}

	private void mnuShowItemsWithCount0_Click(object sender, EventArgs e)
	{
		FilterItems(FILTER_MODE.WithCount0);
	}

	private void mnuShowNotFoundIcons_Click(object sender, EventArgs e)
	{
		if (bSurfacesLoaded)
		{
			FilterItems(FILTER_MODE.NotFoundedIcons);
		}
		else if (TextStorage.TEXTS.ShowQuestionMessage(280) == DialogResult.Yes)
		{
			mnuSelectSurfacesPck_Click(null, null);
		}
	}

	private void mnuShowItemsWithVeryLongName_Click(object sender, EventArgs e)
	{
		FilterItems(FILTER_MODE.WithVeryLongName);
	}

	private void mnuShowItemWithFullDescription_Click(object sender, EventArgs e)
	{
		FilterItems(FILTER_MODE.WithFullDescription);
	}

	private void mnuShowItemsWithBuggedPileNum_Click(object sender, EventArgs e)
	{
		_rowsCache.Clear();
		FilterItems(FILTER_MODE.WithBuggedPileNum);
	}

	private void mnuAbout_Click(object sender, EventArgs e)
	{
		object[] vars = new object[1] { "5.0" };
		TextStorage.TEXTS.ShowMessage(265, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
		GC.KeepAlive(this);
	}

	private void optFilter_Click(object sender, EventArgs e)
	{
		if (!optFilter.Checked)
		{
			txtSearch.Focus();
			txtSearch.SelectAll();
			FindItem();
		}
	}

	private void mnuAutoFixAllBugs_Click(object sender, EventArgs e)
	{
		AutoFixAllBugs();
	}

	private void AutoFixAllBugs()
	{
		List<string> list = null;
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		List<string> list2 = new List<string>();
		int num = 0;
		if (0 < (nint)DataFiles.GShop.Items.LongLength)
		{
			do
			{
				list = new List<string>();
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num];
				if (!FixItem(gSHOP_ITEM_PW, ref list))
				{
					list.Add("Item not found " + gSHOP_ITEM_PW.ItemID);
					DataFiles.GShop.DeleteItem(num);
					num--;
				}
				if (list.Count > 0)
				{
					int num2 = num;
					string separator = "; ";
					string text = ": ";
					string text2 = "Item ";
					list2.Add(string.Concat(string.Concat(text2 + num2, text), string.Join(separator, list)));
				}
				num++;
			}
			while (num < (nint)DataFiles.GShop.Items.LongLength);
		}
		FileChanged();
		SelectedCatIndex = -3;
		SelectCat(-1);
		object[] vars = new object[1] { list2.Count };
		if (TextStorage.TEXTS.ShowMessage(266, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars) == DialogResult.Yes)
		{
			string text3 = "\\RAE_GShopAutoFixingLog.txt";
			string text4 = Path.GetTempPath() + text3;
			FileStream fileStream = File.Create(text4);
			StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
			streamWriter.Write(string.Join("\r\n", list2));
			streamWriter.Close();
			fileStream.Close();
			if (File.Exists(text4))
			{
				string text5 = "\"";
				string arguments = string.Concat(text5 + text4, text5);
				global::RSGlobal.RSGlobal.ShellP("notepad.exe", arguments, waitForExit: false);
			}
		}
		GC.KeepAlive(this);
	}

	private void mnuSetDiscount10_Click(object sender, EventArgs e)
	{
		SetDiscount(10);
	}

	private void mnuSetDiscount20_Click(object sender, EventArgs e)
	{
		SetDiscount(20);
	}

	private void mnuSetDiscount30_Click(object sender, EventArgs e)
	{
		SetDiscount(30);
	}

	private void mnuSetDiscount50_Click(object sender, EventArgs e)
	{
		SetDiscount(50);
	}

	private void mnuSetDiscount90_Click(object sender, EventArgs e)
	{
		SetDiscount(90);
	}

	private void SetDiscount(int Percent)
	{
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			double num2 = 1.0 - (double)Percent / 100.0;
			do
			{
				int num3 = (int)dgwItems1.SelectedRows[num].Tag;
				GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[num3];
				double num4 = gSHOP_ITEM_PW.Price * num2;
				if (Math.Abs(gSHOP_ITEM_PW.Price - num4) > 0.01)
				{
					gSHOP_ITEM_PW.Price = num4;
					if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
					{
						switch (Percent)
						{
						case 10:
							gSHOP_ITEM_PW.Status = 16u;
							break;
						case 20:
							gSHOP_ITEM_PW.Status = 32u;
							break;
						case 30:
							gSHOP_ITEM_PW.Status = 64u;
							break;
						case 50:
							gSHOP_ITEM_PW.Status = 256u;
							break;
						case 90:
							gSHOP_ITEM_PW.Status = 2048u;
							break;
						default:
							gSHOP_ITEM_PW.Status = 16u;
							break;
						}
					}
					else
					{
						switch (Percent)
						{
						case 10:
						case 20:
						case 30:
						case 50:
						case 90:
							gSHOP_ITEM_PW.Status = 4u;
							break;
						default:
							gSHOP_ITEM_PW.Status = 4u;
							break;
						}
					}
				}
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		bool flag = !DontChange;
		DontChange = true;
		decimal value = (decimal)pwGItem.Price;
		Price.Value = value;
		if (DataFiles.GShop.VersionPW >= PW_GSHOP_VERSION.PW_1_7_6)
		{
			numericUpDown_Status176More.Value = pwGItem.Status;
		}
		else
		{
			Status.SelectedIndex = (int)pwGItem.Status;
		}
		if (flag)
		{
			DontChange = false;
		}
		RefreshSelectedItems();
		FileChanged();
	}

	private void mnuAAutoFixAllBugs_Click(object sender, EventArgs e)
	{
		AutoFixAllBugs();
	}

	private void mnuExportSelectedItems_Click(object sender, EventArgs e)
	{
		ExportItems();
	}

	private void mnuExport_Click(object sender, EventArgs e)
	{
		ExportItems();
	}

	private void mnuImport_Click(object sender, EventArgs e)
	{
		ImportItems();
	}

	private void ExportItems()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		int[] array = new int[dgwItems1.SelectedRows.Count];
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				array[num] = num2;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		Array.Sort(array);
		if ((nint)array.LongLength == 1)
		{
			object[] vars = new object[1] { array[0] };
			string fileName = TextStorage.TEXTS._GetText(270, 0, vars);
			saveFileDialog.FileName = fileName;
		}
		else
		{
			object[] array2 = new object[2]
			{
				array[0],
				null
			};
			array2[1] = array[(nint)array.LongLength - 1];
			string fileName2 = TextStorage.TEXTS._GetText(270, 1, array2);
			saveFileDialog.FileName = fileName2;
		}
		saveFileDialog.Filter = "Files UdEditor GShop (*.udegshop)|*.udegshop";
		if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			string text = "";
			if (saveFileDialog.FileName != text)
			{
				FileStream fileStream = new FileStream(saveFileDialog.FileName, FileMode.Create, FileAccess.Write);
				BinaryWriter binaryWriter = new BinaryWriter(fileStream);
				binaryWriter.Write(2);
				binaryWriter.Write((int)DataFiles.GShop.Game);
				binaryWriter.Write((int)DataFiles.GShop.VersionPW);
				binaryWriter.Write(array.Length);
				int num3 = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						int num4 = array[num3];
						PW_GSHOP_VERSION versionPW = DataFiles.GShop.VersionPW;
						GSHOP_ITEM[] items = DataFiles.GShop.Items;
						GSHOP.WriteItem_PW(binaryWriter, (GSHOP_ITEM_PW)items[num4], versionPW);
						num3++;
					}
					while (num3 < (nint)array.LongLength);
				}
				binaryWriter.Close();
				fileStream.Close();
				TextStorage.TEXTS.ShowMessage(271, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			}
		}
		GC.KeepAlive(this);
	}

	private void ImportItems()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Files UdEditor GShop (*.udegshop)|*.udegshop|GShop (*gshop*.data)|*gshop*.data";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			FilterMode = FILTER_MODE.None;
			GSHOP gSHOP = new GSHOP(openFileDialog.FileName);
			ref GAMES game = ref DataFiles.GShop.Game;
			GAMES game2 = gSHOP.Game;
			if (game2 != game)
			{
				object[] vars = new object[1] { RAE.RSGlobal.GetGamePrefix(game2) };
				TextStorage.TEXTS.ShowMessage(481, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
				GC.KeepAlive(this);
				return;
			}
			uint num = 0u;
			if (0 < gSHOP.ItemsCount)
			{
				do
				{
					GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)gSHOP.Items[num];
					int selectedCatIndex = SelectedCatIndex;
					if (selectedCatIndex <= -1)
					{
						if (gSHOP_ITEM_PW.CatIndex > 8)
						{
							gSHOP_ITEM_PW.CatIndex = 0u;
						}
						uint catIndex = gSHOP_ITEM_PW.CatIndex;
						Category[] categories = DataFiles.GShop.Categories;
						if (gSHOP_ITEM_PW.SubCatIndex >= categories[catIndex].SubCatsCount)
						{
							string subCatName = TextStorage.TEXTS._GetText(231, 0, null);
							uint subCatIndex = gSHOP_ITEM_PW.SubCatIndex;
							catIndex = gSHOP_ITEM_PW.CatIndex;
							DataFiles.GShop.Categories[catIndex].AddSubCat((int)subCatIndex, subCatName);
						}
					}
					else
					{
						gSHOP_ITEM_PW.CatIndex = (uint)selectedCatIndex;
						int selectedSubCatIndex = SelectedSubCatIndex;
						if (selectedSubCatIndex > -1)
						{
							gSHOP_ITEM_PW.SubCatIndex = (uint)selectedSubCatIndex;
						}
						else
						{
							Category[] categories2 = DataFiles.GShop.Categories;
							if (gSHOP_ITEM_PW.SubCatIndex >= categories2[selectedCatIndex].SubCatsCount)
							{
								string subCatName2 = TextStorage.TEXTS._GetText(231, 0, null);
								uint subCatIndex2 = gSHOP_ITEM_PW.SubCatIndex;
								uint catIndex2 = gSHOP_ITEM_PW.CatIndex;
								DataFiles.GShop.Categories[catIndex2].AddSubCat((int)subCatIndex2, subCatName2);
							}
						}
					}
					DataFiles.GShop.AddItem(gSHOP_ITEM_PW);
					int itemIndex = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
					dgwItems1.Rows.Add(CreateRow(itemIndex, enableCache: false));
					num++;
				}
				while (num < gSHOP.ItemsCount);
			}
			bool flag = !DontChange;
			DontChange = true;
			dgwItems1.ClearSelection();
			if (flag)
			{
				DontChange = false;
			}
			int rowIndex = dgwItems1.RowCount - 1;
			DataGridViewEx dataGridViewEx = dgwItems1;
			dgwItems1.CurrentCell = dataGridViewEx[MCOLUMNS.id, rowIndex];
			uint itemsCount = gSHOP.ItemsCount;
			int num2 = dgwItems1.RowCount - (int)itemsCount;
			if (num2 < dgwItems1.RowCount)
			{
				do
				{
					dgwItems1.Rows[num2].Selected = true;
					num2++;
				}
				while (num2 < dgwItems1.RowCount);
			}
			byte b = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
			cmdDeleteItem.Enabled = b != 0;
			byte b2 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
			contextMenuStrip_Items.Enabled = b2 != 0;
			byte b3 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
			grpData.Enabled = b3 != 0;
			RefreshSubCategories();
			FileChanged();
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_REFERENCES, (int)DataFiles.CurrentGShop, 0);
		}
		GC.KeepAlive(this);
	}

	private void Status176More_DoubleClick(object sender, EventArgs e)
	{
		StoreStatusWindow storeStatusWindow = new StoreStatusWindow(numericUpDown_Status176More.Value.ToString(), CStorage);
		if (storeStatusWindow.ShowDialog(this) == DialogResult.OK && decimal.TryParse(CommonStorage.sData, out var result))
		{
			numericUpDown_Status176More.Value = result;
		}
		GC.KeepAlive(this);
	}

	private void txtCatName_Leave(object sender, EventArgs e)
	{
		txtCatName.Visible = false;
		if (FocusedCatDeep == 1)
		{
			string name = txtCatName.Text;
			int selectedCatIndex = SelectedCatIndex;
			DataFiles.GShop.Categories[selectedCatIndex].name = name;
			RefreshCategories();
			FileChanged();
		}
		else
		{
			string text = txtCatName.Text;
			int selectedSubCatIndex = SelectedSubCatIndex;
			int selectedCatIndex2 = SelectedCatIndex;
			DataFiles.GShop.Categories[selectedCatIndex2].SubCats[selectedSubCatIndex] = text;
			FileChanged();
			RefreshSubCategories();
		}
	}

	private void txtCatName_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCatName_Leave(null, null);
		}
	}

	private void mnuRenameCat_Click(object sender, EventArgs e)
	{
		FocusedCatDeep = 1;
		RenameCat();
	}

	private void mnuRenameSubCat_Click(object sender, EventArgs e)
	{
		FocusedCatDeep = 2;
		RenameCat();
	}

	private void mnuDeleteSubCat_Click(object sender, EventArgs e)
	{
		if (SelectedSubCatIndex == 0)
		{
			int selectedCatIndex = SelectedCatIndex;
			if (DataFiles.GShop.Categories[selectedCatIndex].SubCatsCount == 1)
			{
				if (TextStorage.TEXTS.ShowQuestionMessage(274) == DialogResult.Yes)
				{
					mnuRemoveSubCatAndItems_Click(null, null);
				}
				return;
			}
		}
		int selectedSubCatIndex = SelectedSubCatIndex;
		int selectedCatIndex2 = SelectedCatIndex;
		DataFiles.GShop.DeleteSubCat((uint)selectedCatIndex2, (uint)selectedSubCatIndex);
		int num = 0;
		if (0 < dgwItems1.RowCount)
		{
			do
			{
				int itemIndex = GetItemIndex(num);
				((GSHOP_ITEM_PW)DataFiles.GShop.Items[itemIndex]).SubCatIndex = 0u;
				num++;
			}
			while (num < dgwItems1.RowCount);
		}
		RefreshSubCategories();
		FilterItems();
		FileChanged();
	}

	private void optCats_Click(object sender, EventArgs e)
	{
		if (tmrDoubleClickTimeOut.Enabled && RAE.RSGlobal.prevsenderhash_optscatsclick == sender.GetHashCode())
		{
			tmrDoubleClickTimeOut.Enabled = false;
			FocusedCatDeep = 1;
			RenameCat();
		}
		else
		{
			RAE.RSGlobal.prevsenderhash_optscatsclick = sender.GetHashCode();
			tmrDoubleClickTimeOut.Enabled = false;
			tmrDoubleClickTimeOut.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private void tmrDoubleClickTimeOut_Tick(object sender, EventArgs e)
	{
		tmrDoubleClickTimeOut.Enabled = false;
		GC.KeepAlive(this);
	}

	private void RenameCat()
	{
		int selectedCatIndex = SelectedCatIndex;
		if (selectedCatIndex < 0)
		{
			return;
		}
		RadioButton radioButton;
		if (FocusedCatDeep == 1)
		{
			string text = "optCat";
			radioButton = (RadioButton)tblCats.Controls[text + selectedCatIndex];
			int selectedCatIndex2 = SelectedCatIndex;
			Category[] categories = DataFiles.GShop.Categories;
			txtCatName.Text = categories[selectedCatIndex2].name;
		}
		else
		{
			int selectedSubCatIndex = SelectedSubCatIndex;
			string text2 = "optSubCat";
			radioButton = (RadioButton)tblCats.Controls[text2 + selectedSubCatIndex];
			int selectedCatIndex3 = SelectedCatIndex;
			Category[] categories2 = DataFiles.GShop.Categories;
			if ((uint)SelectedSubCatIndex >= categories2[selectedCatIndex3].SubCatsCount)
			{
				string subCatName = TextStorage.TEXTS._GetText(231, 0, null);
				int selectedSubCatIndex2 = SelectedSubCatIndex;
				int selectedCatIndex4 = SelectedCatIndex;
				DataFiles.GShop.Categories[selectedCatIndex4].AddSubCat(selectedSubCatIndex2, subCatName);
				RefreshSubCategories();
				FileChanged();
			}
			int selectedSubCatIndex3 = SelectedSubCatIndex;
			int selectedCatIndex5 = SelectedCatIndex;
			Category[] categories3 = DataFiles.GShop.Categories;
			txtCatName.Text = categories3[selectedCatIndex5].SubCats[selectedSubCatIndex3];
		}
		txtCatName.Width = radioButton.Width;
		txtCatName.Left = radioButton.Left;
		int num = txtCatName.Height;
		int top = (radioButton.Height - num) / 2 + radioButton.Top;
		txtCatName.Top = top;
		txtCatName.Visible = true;
		txtCatName.Focus();
		txtCatName.SelectAll();
		GC.KeepAlive(this);
	}

	private void dgwItems1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex > -1)
		{
			GoToSelectedItems();
		}
	}

	private void mnuRemoveAllSubCatsAndItems_Click(object sender, EventArgs e)
	{
		if (TextStorage.TEXTS.ShowQuestionMessage(275) != DialogResult.Yes)
		{
			return;
		}
		int num = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
		if (num >= 0)
		{
			do
			{
				if (((GSHOP_ITEM_PW)DataFiles.GShop.Items[num]).CatIndex == (uint)SelectedCatIndex)
				{
					DataFiles.GShop.DeleteItem(num);
				}
				num--;
			}
			while (num >= 0);
		}
		int selectedCatIndex = SelectedCatIndex;
		DataFiles.GShop.Categories[selectedCatIndex].SubCats = new string[0];
		int selectedCatIndex2 = SelectedCatIndex;
		DataFiles.GShop.Categories[selectedCatIndex2].SubCatsCount = 0u;
		RefreshSubCategories();
		SelectedSubCatIndex = -3;
		SelectSubCat(-1);
		FileChanged();
	}

	private void optSubCats_Click(object sender, EventArgs e)
	{
		if (tmrDoubleClickTimeOut.Enabled && RAE.RSGlobal.prevsenderhash_optsubcatsclick == sender.GetHashCode())
		{
			tmrDoubleClickTimeOut.Enabled = false;
			FocusedCatDeep = 2;
			RenameCat();
		}
		else
		{
			RAE.RSGlobal.prevsenderhash_optsubcatsclick = sender.GetHashCode();
			tmrDoubleClickTimeOut.Enabled = false;
			tmrDoubleClickTimeOut.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private void mnuRemoveSubCatAndItems_Click(object sender, EventArgs e)
	{
		int selectedSubCatIndex = SelectedSubCatIndex;
		int selectedCatIndex = SelectedCatIndex;
		DataFiles.GShop.DeleteSubCat((uint)selectedCatIndex, (uint)selectedSubCatIndex);
		int[] array = new int[dgwItems1.RowCount];
		int num = 0;
		if (0 < dgwItems1.RowCount)
		{
			do
			{
				int num2 = (int)dgwItems1.Rows[num].Tag;
				array[num] = num2;
				num++;
			}
			while (num < dgwItems1.RowCount);
		}
		Array.Sort(array);
		int num3 = (int)((nint)array.LongLength - 1);
		if (num3 >= 0)
		{
			do
			{
				int index = array[num3];
				DataFiles.GShop.DeleteItem(index);
				num3--;
			}
			while (num3 >= 0);
		}
		RefreshSubCategories();
		int selectedSubCatIndex2 = SelectedSubCatIndex;
		if (selectedSubCatIndex2 > 0)
		{
			SelectSubCat(selectedSubCatIndex2 - 1);
		}
		else
		{
			dgwItems1.Rows.Clear();
			dgwItems1_SelectionChanged(null, null);
		}
		FileChanged();
	}

	private void contextMenuStrip_SubCats_Opening(object sender, CancelEventArgs e)
	{
		int selectedCatIndex = SelectedCatIndex;
		if (DataFiles.GShop.Categories[selectedCatIndex].SubCatsCount > (uint)SelectedSubCatIndex)
		{
			string text = TextStorage.TEXTS._GetText(273, 0, null);
			mnuRenameSubCat.Text = text;
			csep1.Visible = true;
			mnuDeleteSubCat.Visible = true;
			mnuRemoveSubCatAndItems.Visible = true;
		}
		else
		{
			string text2 = TextStorage.TEXTS._GetText(273, 1, null);
			mnuRenameSubCat.Text = text2;
			csep1.Visible = false;
			mnuDeleteSubCat.Visible = false;
			mnuRemoveSubCatAndItems.Visible = false;
		}
		GC.KeepAlive(this);
	}

	private void optSubCats_MouseMove(object sender, MouseEventArgs e)
	{
		if (!SubCatMousePressed && e.Button == MouseButtons.Left)
		{
			RadioButton radioButton = (RadioButton)sender;
			if (radioButton.Image != null)
			{
				SubCatDragActive = true;
				DraggedSubCat_RootCatIndex = SelectedCatIndex;
				DraggedSubCat_Index = SelectedSubCatIndex;
				radioButton.DoDragDrop(radioButton.Text, DragDropEffects.Move);
			}
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void optSubCats_DragDrop(object sender, DragEventArgs e)
	{
		SubCatDragActive = false;
		RadioButton radioButton = (RadioButton)sender;
		string text = "shop_items";
		if (!((string)e.Data.GetData(typeof(string)) == text))
		{
			return;
		}
		int startIndex = radioButton.Name.Length - 1;
		int subCatIndex = Convert.ToInt32(radioButton.Name.Substring(startIndex));
		if (radioButton.Image == null)
		{
			string subCatName = TextStorage.TEXTS._GetText(231, 0, null);
			int selectedCatIndex = SelectedCatIndex;
			DataFiles.GShop.Categories[selectedCatIndex].AddSubCat(subCatIndex, subCatName);
		}
		if (e.Effect == DragDropEffects.Copy)
		{
			int[] draggedItems = DraggedItems;
			int num = 0;
			if (0 < (nint)draggedItems.LongLength)
			{
				do
				{
					int sourceIndex = draggedItems[num];
					((GSHOP_ITEM_PW)DataFiles.GShop.AddItem(sourceIndex)).SubCatIndex = (uint)subCatIndex;
					num++;
				}
				while (num < (nint)draggedItems.LongLength);
			}
			int endval = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
			int[] itemsIndices = global::RSGlobal.RSGlobal.IntArray((int)((nint)DataFiles.GShop.Items.LongLength - (nint)DraggedItems.LongLength), endval, 1);
			SelectItems(itemsIndices);
		}
		else
		{
			int[] draggedItems2 = DraggedItems;
			int num2 = 0;
			if (0 < (nint)draggedItems2.LongLength)
			{
				do
				{
					int num3 = draggedItems2[num2];
					((GSHOP_ITEM_PW)DataFiles.GShop.Items[num3]).SubCatIndex = (uint)subCatIndex;
					num2++;
				}
				while (num2 < (nint)draggedItems2.LongLength);
			}
			SelectItems(DraggedItems);
		}
		RefreshSubCategories();
	}

	private void optSubCats_DragEnter(object sender, DragEventArgs e)
	{
		if (RAE.RSGlobal.antirecurse_optscats_dragenter)
		{
			return;
		}
		RadioButton radioButton = (RadioButton)sender;
		if (SubCatDragActive && radioButton.Image != null)
		{
			e.Effect = DragDropEffects.Move;
			int startIndex = radioButton.Name.Length - 1;
			int num = Convert.ToInt32(radioButton.Name.Substring(startIndex));
			if (DraggedSubCat_RootCatIndex == SelectedCatIndex && SelectedSubCatIndex == num)
			{
				return;
			}
			RAE.RSGlobal.antirecurse_optscats_dragenter = true;
			int selectedCatIndex = SelectedCatIndex;
			int draggedSubCat_Index = DraggedSubCat_Index;
			int draggedSubCat_RootCatIndex = DraggedSubCat_RootCatIndex;
			DataFiles.GShop.ExchangeSubCats((uint)draggedSubCat_RootCatIndex, (uint)draggedSubCat_Index, (uint)selectedCatIndex, (uint)num, IsExchange: true);
			DraggedSubCat_RootCatIndex = SelectedCatIndex;
			DraggedSubCat_Index = num;
			SelectedSubCatIndex = num;
			RefreshSubCategories();
			if (DataFiles.GShop.VersionPW <= PW_GSHOP_VERSION.PW_1_2_6 || SelectedCatIndex != 1)
			{
				string text = "Стиль";
				int selectedCatIndex2 = SelectedCatIndex;
				if (!(DataFiles.GShop.Categories[selectedCatIndex2].name == text))
				{
					goto IL_016a;
				}
			}
			if (HINTS.ToolTipWindow != null)
			{
				HINTS.ToolTipWindow.ShowToolTip((Control)sender, 277, 3000);
			}
		}
		else
		{
			e.Effect = DragDropEffects.None;
		}
		goto IL_016a;
		IL_016a:
		RAE.RSGlobal.antirecurse_optscats_dragenter = false;
		GC.KeepAlive(this);
	}

	private void optCat_MouseMove(object sender, MouseEventArgs e)
	{
		if (!CatMousePressed && e.Button == MouseButtons.Left)
		{
			RadioButton radioButton = (RadioButton)sender;
			CatDragActive = true;
			radioButton.DoDragDrop(radioButton.Text, DragDropEffects.Move);
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void optCat_DragDrop(object sender, DragEventArgs e)
	{
		RadioButton radioButton = (RadioButton)sender;
		int startIndex = radioButton.Name.Length - 1;
		int num = Convert.ToInt32(radioButton.Name.Substring(startIndex));
		if (SubCatDragActive && DraggedSubCat_RootCatIndex != num && DataFiles.GShop.Categories[num].SubCatsCount < 8)
		{
			int draggedSubCat_Index = DraggedSubCat_Index;
			int draggedSubCat_RootCatIndex = DraggedSubCat_RootCatIndex;
			string subCatName = DataFiles.GShop.Categories[draggedSubCat_RootCatIndex].SubCats[draggedSubCat_Index];
			uint subCatsCount = DataFiles.GShop.Categories[num].SubCatsCount;
			DataFiles.GShop.Categories[num].AddSubCat((int)subCatsCount, subCatName);
			uint subCat = DataFiles.GShop.Categories[num].SubCatsCount - 1;
			int draggedSubCat_Index2 = DraggedSubCat_Index;
			int draggedSubCat_RootCatIndex2 = DraggedSubCat_RootCatIndex;
			DataFiles.GShop.ExchangeSubCats((uint)draggedSubCat_RootCatIndex2, (uint)draggedSubCat_Index2, (uint)num, subCat, IsExchange: false);
			Category[] categories = DataFiles.GShop.Categories;
			SelectSubCat(num, (int)(categories[num].SubCatsCount - 1));
			if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
			{
				HINTS.ToolTipWindow.SmoothHide();
			}
			FileChanged();
		}
		CatDragActive = false;
		SubCatDragActive = false;
	}

	private void optCat_DragEnter(object sender, DragEventArgs e)
	{
		RadioButton radioButton = (RadioButton)sender;
		if (SelectedCatIndex < 0)
		{
			return;
		}
		int startIndex = radioButton.Name.Length - 1;
		int num = Convert.ToInt32(radioButton.Name.Substring(startIndex));
		if (SubCatDragActive && DraggedSubCat_RootCatIndex != num)
		{
			if (DataFiles.GShop.Categories[num].SubCatsCount < 8)
			{
				e.Effect = DragDropEffects.Move;
				if (HINTS.ToolTipWindow != null)
				{
					HINTS.ToolTipWindow.ShowToolTip((Control)sender, 276, 3000);
				}
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}
		else if (CatDragActive)
		{
			e.Effect = DragDropEffects.Move;
			int selectedCatIndex = SelectedCatIndex;
			if (selectedCatIndex != num)
			{
				DataFiles.GShop.ExchangeCats((uint)selectedCatIndex, (uint)num);
				RefreshCategories();
				SelectCat(num, AutoSelectAllSubCats: false);
				FileChanged();
				if (HINTS.ToolTipWindow != null)
				{
					HINTS.ToolTipWindow.ShowToolTip((Control)sender, 279, 3000);
				}
			}
		}
		else
		{
			e.Effect = DragDropEffects.None;
		}
		GC.KeepAlive(this);
	}

	private void mnuShowItemsWithEqualsID_Click(object sender, EventArgs e)
	{
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		SearchResults = new List<int>();
		List<int> list = new List<int>(DataFiles.GShop.Items.Length);
		int num = 0;
		if (0 < (nint)DataFiles.GShop.Items.LongLength)
		{
			do
			{
				int itemID = DataFiles.GShop.Items[num].ItemID;
				if (list.Contains(itemID))
				{
					if (!SearchResults.Contains(list.IndexOf(itemID)))
					{
						SearchResults.Add(list.IndexOf(itemID));
					}
					SearchResults.Add(num);
				}
				list.Add(itemID);
				num++;
			}
			while (num < (nint)DataFiles.GShop.Items.LongLength);
		}
		FilterItems(FILTER_MODE.WithEqualsItemID);
		if (dgwItems1.RowCount > 0)
		{
			ItemsToolTip1.ShowToolTip(dgwItems1, 278, 5000);
		}
		GC.KeepAlive(this);
	}

	private void GShopEditor_PW_Load(object sender, EventArgs e)
	{
		if (eLC == null)
		{
			Close();
			return;
		}
		UpdateLanguage();
		LoadSettings();
		Refresh_n_Column();
		if (!DataFiles.GShop.FileLoaded)
		{
			string text = eLC.Params.GShopPath;
			if (text == "")
			{
				string settingName = "LastGShopFN";
				string section = "GShopEditor_PW";
				text = Profile.GetSetting(section, settingName, "");
			}
			try
			{
				DataFiles.GShop.Load(text, PW_GSHOP_VERSION.AUTO, 0);
			}
			catch (Exception ex)
			{
				object[] vars = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(326, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
			bool fileLoaded = DataFiles.GShop.FileLoaded;
			Content.Enabled = fileLoaded;
		}
		bool fileLoaded2 = DataFiles.GShop.FileLoaded;
		Content.Enabled = fileLoaded2;
		if (DataFiles.GShop.FileLoaded)
		{
			LoadGShop();
		}
		WindowLoaded = true;
	}

	private void mnuExportTo1_4_2_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_4_2_v29);
	}

	private void mnuExportTo1_2_6_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_2_6);
	}

	private void mnuExportTo1_4_4_Click(object sender, EventArgs e)
	{
		ExportGShop(PW_GSHOP_VERSION.PW_1_4_4);
	}

	private void SaveAs()
	{
		ExportGShop(DataFiles.GShop.VersionPW, bSaveAs: true);
		GC.KeepAlive(this);
	}

	private void ExportGShop(PW_GSHOP_VERSION ToVersion, [MarshalAs(UnmanagedType.U1)] bool bSaveAs)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "GShop file (*.data)|*.data|All files (*.*)|*.*";
		saveFileDialog.FileName = "gshop.data";
		if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			string text = "";
			if (saveFileDialog.FileName != text)
			{
				DataFiles.GShop.Save(saveFileDialog.FileName, ToVersion);
				if (bSaveAs)
				{
					LoadingComplete = false;
					DataFiles.GShop.Load(saveFileDialog.FileName, ToVersion, 0);
					LoadGShop();
					eLC.Params.GShopPath = saveFileDialog.FileName;
					SettingsClass profile = Profile;
					profile.SaveSetting(profile.DefaultSection, "GShopPath", eLC.Params.GShopPath);
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void ExportGShop(PW_GSHOP_VERSION ToVersion)
	{
		ExportGShop(ToVersion, bSaveAs: false);
	}

	private void mnuOpenAs_1_2_6_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_2_6);
	}

	private void mnuOpenAs_1_4_2_v27_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_4_2_v27);
	}

	private void mnuOpenAs1_4_2_v29_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_4_2_v29);
	}

	private void mnuOpenAs_1_4_4_Click(object sender, EventArgs e)
	{
		Open(PW_GSHOP_VERSION.PW_1_4_4);
	}

	private void mnuShowItemsWithEqualsName_Click(object sender, EventArgs e)
	{
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		SearchResults = new List<int>();
		List<string> list = new List<string>(DataFiles.GShop.Items.Length);
		int num = 0;
		if (0 < (nint)DataFiles.GShop.Items.LongLength)
		{
			do
			{
				string item = DataFiles.GShop.Items[num].sName.ToLowerInvariant();
				if (list.Contains(item))
				{
					if (!SearchResults.Contains(list.IndexOf(item)))
					{
						SearchResults.Add(list.IndexOf(item));
					}
					SearchResults.Add(num);
				}
				list.Add(item);
				num++;
			}
			while (num < (nint)DataFiles.GShop.Items.LongLength);
		}
		FilterItems(FILTER_MODE.WithEqualsItemName);
		if (dgwItems1.RowCount > 0)
		{
			ItemsToolTip1.ShowToolTip(dgwItems1, 284, 5000);
		}
		GC.KeepAlive(this);
	}

	private void dgwItems1_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
	{
		tmrItemsToolTip.Enabled = false;
		CursorIsUnderItems = true;
		RowIndexUnderCursor = e.RowIndex;
		tmrItemsToolTip.Enabled = true;
		tmrItemsDragDrop.Enabled = false;
		if (e.Button == MouseButtons.Left)
		{
			if (Math.Abs(e.Location.Y - MouseDownPos.Y) < 5)
			{
				Point location = e.Location;
				if (Math.Abs(MouseDownPos.X - location.X) > 20)
				{
					tmrItemsDragDrop.Enabled = true;
					goto IL_00be;
				}
			}
			tmrItemsDragDrop.Enabled = false;
		}
		goto IL_00be;
		IL_00be:
		GC.KeepAlive(this);
	}

	private void tmrItemsDragDrop_Tick(object sender, EventArgs e)
	{
		StartDragItems();
	}

	private void dgwItems1_MouseUp(object sender, MouseEventArgs e)
	{
		tmrItemsDragDrop.Enabled = false;
		GC.KeepAlive(this);
	}

	private void dgwItems1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
	{
		tmrItemsToolTip.Enabled = false;
		if (e.RowIndex > -1 && e.Button == MouseButtons.Left)
		{
			Point location = e.Location;
			MouseDownPos = location;
			tmrItemsDragDrop.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private int[] GetSelectedItems()
	{
		int[] array = new int[dgwItems1.SelectedRows.Count];
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems1.SelectedRows[num].Tag;
				array[num] = num2;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		Array.Sort(array);
		GC.KeepAlive(this);
		return array;
	}

	private int[] GetSelectedRows()
	{
		int[] array = new int[dgwItems1.SelectedRows.Count];
		int num = 0;
		if (0 < dgwItems1.SelectedRows.Count)
		{
			do
			{
				array[num] = dgwItems1.SelectedRows[num].Index;
				num++;
			}
			while (num < dgwItems1.SelectedRows.Count);
		}
		Array.Sort(array);
		GC.KeepAlive(this);
		return array;
	}

	private void dgwItems1_DragOver(object sender, DragEventArgs e)
	{
		if (RAE.RSGlobal.antirecurse_dgwItems1_dragover)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_dgwItems1_dragover = true;
		try
		{
			string text = "shop_items";
			if ((string)e.Data.GetData(typeof(string)) == text)
			{
				e.Effect = DragDropEffects.Move;
				_ = Cursor;
				Point position = Cursor.Position;
				DataGridViewEx dataGridViewEx = dgwItems1;
				int num = drag_Y;
				int num2 = (position.Y - num) / dataGridViewEx.RowTemplate.Height;
				int num3 = RowIndexUnderCursor + num2;
				int num4 = ((num3 > 0) ? num3 : 0);
				num3 = num4;
				int num5 = ((num4 >= dgwItems1.RowCount - 1) ? (dgwItems1.RowCount - 1) : num4);
				num3 = num5;
				int num6 = num5 - RowIndexUnderCursor;
				if (num6 != 0)
				{
					int[] selectedRows = GetSelectedRows();
					if (selectedRows[0] + num6 < 0 || num6 + selectedRows[(nint)selectedRows.LongLength - 1] >= dgwItems1.RowCount)
					{
						e.Effect = DragDropEffects.None;
						RAE.RSGlobal.antirecurse_dgwItems1_dragover = false;
						return;
					}
					DataGridViewEx dataGridViewEx2 = dgwItems1;
					DraggedItems = DataFiles.GShop.MoveItems(selectedRows, num6, dataGridViewEx2.Rows);
					bool flag = !DontChange;
					DontChange = true;
					int num7 = 0;
					while (true)
					{
						int[] draggedItems = DraggedItems;
						if (num7 >= (nint)draggedItems.LongLength)
						{
							break;
						}
						byte b = ((num7 == 0) ? ((byte)1) : ((byte)0));
						SelectItem(draggedItems[num7], b != 0, AutoSelectCat: false);
						num7++;
					}
					if (flag)
					{
						DontChange = false;
					}
					int[] selectedRows2 = GetSelectedRows();
					int num8 = selectedRows[0];
					int num9 = selectedRows2[0];
					int num10 = ((num8 < num9) ? num8 : num9);
					int num11 = selectedRows[(nint)selectedRows.LongLength - 1];
					int num12 = selectedRows2[(nint)selectedRows2.LongLength - 1];
					int num13 = ((num11 > num12) ? num11 : num12);
					for (int i = num10; i <= num13; i++)
					{
						RefreshRow(i);
					}
					RowIndexUnderCursor = num3;
					_ = Cursor;
					drag_Y = Cursor.Position.Y;
					FileChanged();
				}
			}
			else
			{
				e.Effect = DragDropEffects.None;
			}
		}
		catch (Exception)
		{
		}
		RAE.RSGlobal.antirecurse_dgwItems1_dragover = false;
		GC.KeepAlive(this);
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
	}

	private void GShopEditor_PW_Activated(object sender, EventArgs e)
	{
		Settings.ProductName = "GShop PW";
		UpdateLanguage();
	}

	private void mbSettings_Click(object sender, EventArgs e)
	{
		mnuSettings.ShowDropDown();
		GC.KeepAlive(this);
	}

	private void mbOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void mbSave_Click(object sender, EventArgs e)
	{
		Save();
	}

	private void mbImport_Click(object sender, EventArgs e)
	{
		ImportItems();
	}

	private void mbExport_Click(object sender, EventArgs e)
	{
		ExportItems();
	}

	private void dgwItems1_MouseDown(object sender, MouseEventArgs e)
	{
	}

	private void StartDragItems()
	{
		tmrItemsDragDrop.Enabled = false;
		if (!CursorIsUnderItems)
		{
			return;
		}
		DraggedItems = GetSelectedItems();
		if (OriginalOrderChanged)
		{
			if (TextStorage.TEXTS.ShowQuestionMessage(339) == DialogResult.Yes)
			{
				FilterItems();
				SelectItems(DraggedItems);
			}
		}
		else
		{
			_ = Cursor;
			drag_Y = Cursor.Position.Y;
			dgwItems1.DoDragDrop("shop_items", DragDropEffects.Copy | DragDropEffects.Move);
			GC.KeepAlive(this);
		}
	}

	private void dgwItems1_DragStart(object sender, EventArgs e)
	{
		StartDragItems();
		int mouseDownTime = dgwItems1.MouseDownTime;
		if ((int)global::RSGlobal.RSGlobal.GetTickCount() - mouseDownTime < 150)
		{
		}
		dgwItems1.MouseDownTime = 0;
	}

	private void mnuAdvancedMoving_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(325, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void optSubCats_DragOver(object sender, DragEventArgs e)
	{
		string text = "shop_items";
		if ((string)e.Data.GetData(typeof(string)) == text)
		{
			if (e.KeyState == 9)
			{
				e.Effect = DragDropEffects.Copy;
			}
			else
			{
				e.Effect = DragDropEffects.Move;
			}
		}
		GC.KeepAlive(this);
	}

	private void mnuMoveToFirstPlace_Click(object sender, EventArgs e)
	{
		GetSelectedRows();
		int[] selectedItems = GetSelectedItems();
		if (OriginalOrderChanged)
		{
			if (TextStorage.TEXTS.ShowQuestionMessage(339) != DialogResult.Yes)
			{
				return;
			}
			FilterItems();
			SelectItems(selectedItems);
		}
		int firstItemIndex = (int)dgwItems1.Rows[0].Tag;
		DataFiles.GShop.MoveItemsToFirstPlace(selectedItems, firstItemIndex);
		FilterItems();
		bool flag = !DontChange;
		DontChange = true;
		int num = 0;
		if (0 < (nint)selectedItems.LongLength)
		{
			do
			{
				byte b = ((num == 0) ? ((byte)1) : ((byte)0));
				SelectRow(num, b != 0);
				num++;
			}
			while (num < (nint)selectedItems.LongLength);
		}
		if (flag)
		{
			DontChange = false;
		}
		RowIndexUnderCursor = 0;
		FileChanged();
	}

	public void BindEventsToOccupation()
	{
		Occupation.Controls[1].MouseLeave += Occupation_MouseLeave;
		Occupation.Controls[1].MouseMove += Occupation_MouseMove;
		GC.KeepAlive(this);
	}

	public GShopEditor_PW(eListCollection eLC, ItemsWindow ItemsWindow1, CommonStorage CStorage, Form ElementsWindow, ItemsToolTip ItemsToolTip1, PCK_LIST PCKs)
	{
		try
		{
			InitializeComponent();
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgwItems1, value: true);
			BindEventsToOccupation();
			this.CStorage = CStorage;
			Profile = CommonStorage.Profile;
			this.eLC = eLC;
			this.ItemsWindow1 = ItemsWindow1;
			this.ElementsWindow = ElementsWindow;
			this.ItemsToolTip1 = ItemsToolTip1;
			this.PCKs = PCKs;
			bSurfacesLoaded = false;
			DontChange = false;
			RowIndexUnderCursor = -1;
			LoadingComplete = false;
			OriginalOrderChanged = false;
			dgwItems1.Cursor = RAE.RSGlobal.LoadPWCursor();
			dgwItems1.DragStart += dgwItems1_DragStart;
			dgwItems1.KeyDown += dgwItems1_KeyDown;
			GC.KeepAlive(this);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void mnuOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void GShopEditor_Shown(object sender, EventArgs e)
	{
		eListCollection eListCollection2 = eLC;
		if (eListCollection2 != null && eListCollection2.Game == GAMES.PW)
		{
			if (!CommonStorage.License.Licenses.PW.GShop)
			{
				TextStorage.TEXTS.ShowMessage(201, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			}
			GC.KeepAlive(this);
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(200);
			Close();
		}
	}

	private void FilterItems(FILTER_MODE mode)
	{
		FilterMode = mode;
		SelectCat(-2);
		FilterItems();
	}

	private void FilterItems()
	{
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		bool flag = !DontChange;
		DontChange = true;
		dgwItems1.Rows.Clear();
		DataGridViewColumn sortedColumn = dgwItems1.SortedColumn;
		if (sortedColumn != null)
		{
			sortedColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
			sortedColumn.SortMode = DataGridViewColumnSortMode.Automatic;
		}
		if (flag)
		{
			DontChange = false;
		}
		int selectedSubCatIndex = SelectedSubCatIndex;
		int selectedCatIndex = SelectedCatIndex;
		int catItemsCount = DataFiles.GShop.GetCatItemsCount((uint)selectedCatIndex, (uint)selectedSubCatIndex);
		if (catItemsCount > 500)
		{
			dgwItems1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		}
		else
		{
			dgwItems1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		}
		List<DataGridViewRow> list = new List<DataGridViewRow>(catItemsCount);
		GoodsCounter = 1;
		int num = 0;
		if (0 < (nint)DataFiles.GShop.Items.LongLength)
		{
			do
			{
				DataGridViewRow dataGridViewRow = CreateRow(num, enableCache: true);
				if (dataGridViewRow != null)
				{
					list.Add(dataGridViewRow);
				}
				GoodsCounter++;
				num++;
			}
			while (num < (nint)DataFiles.GShop.Items.LongLength);
		}
		dgwItems1.Rows.AddRange(list.ToArray());
		RefreshStatus();
		Cursor = Cursors.Default;
		byte b = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		byte b2 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		contextMenuStrip_Items.Enabled = b2 != 0;
		byte b3 = ((dgwItems1.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpData.Enabled = b3 != 0;
		OriginalOrderChanged = false;
		string toolTipText = TextStorage.TEXTS._GetText(837, 1, null);
		mbApplyOrdering.ToolTipText = toolTipText;
		mbApplyOrdering.Enabled = false;
		if (catItemsCount > 500)
		{
			dgwItems1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
		}
		GC.KeepAlive(this);
	}

	private void RefreshRow(int RowIndex)
	{
		if (RowIndex < 0 || RowIndex >= dgwItems1.Rows.Count)
		{
			throw new ArgumentOutOfRangeException("RowIndex", "The row index must be between 0 and the total number of rows.");
		}
		DataGridViewRow Row = dgwItems1.Rows[RowIndex];
		if (Row.Tag == null || !int.TryParse(Row.Tag.ToString(), out var _))
		{
			throw new InvalidOperationException("The Tag property of the row does not contain a valid integer value.");
		}
		SetRowData(ref Row, (int)dgwItems1.Rows[RowIndex].Tag, enableCache: false);
		GC.KeepAlive(this);
	}

	private DataGridViewRow CreateRow(int ItemIndex, [MarshalAs(UnmanagedType.U1)] bool enableCache)
	{
		DataGridViewRow Row = null;
		return (!SetRowData(ref Row, ItemIndex, enableCache)) ? null : Row;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool SetRowData(ref DataGridViewRow Row, int ItemIndex, [MarshalAs(UnmanagedType.U1)] bool enableCache)
	{
		try
		{
			if (DataFiles.GShop?.Items == null)
			{
				return false;
			}
			if (ItemIndex < 0 || ItemIndex >= DataFiles.GShop.Items.Length)
			{
				return false;
			}
			GSHOP_ITEM_PW gSHOP_ITEM_PW = (GSHOP_ITEM_PW)DataFiles.GShop.Items[ItemIndex];
			if (gSHOP_ITEM_PW == null)
			{
				return false;
			}
			string text;
			Color foreColor;
			Image value;
			int itemID;
			int num2;
			int[] mattersLists;
			eListCollection eListCollection3;
			ITEMPOS itemPos;
			ITEMINFO itemInfo;
			eListCollection eListCollection2;
			int iD;
			int count2;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
			DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
			switch (FilterMode)
			{
			case FILTER_MODE.WithCount0:
				if (gSHOP_ITEM_PW.Count != 0)
				{
					GC.KeepAlive(this);
					return false;
				}
				goto IL_0285;
			case FILTER_MODE.NotFoundedIcons:
				if (bSurfacesLoaded)
				{
					string iconName = gSHOP_ITEM_PW.sIconPath;
					if (ShopIcons.Exists(iconName, IsTga: false))
					{
						GC.KeepAlive(this);
						return false;
					}
				}
				goto IL_0285;
			case FILTER_MODE.WithVeryLongName:
				if (gSHOP_ITEM_PW.sName.Length <= 16)
				{
					GC.KeepAlive(this);
					return false;
				}
				goto IL_0285;
			case FILTER_MODE.WithFullDescription:
				if (gSHOP_ITEM_PW.sDescription.Length != 512)
				{
					GC.KeepAlive(this);
					return false;
				}
				goto IL_0285;
			default:
				if (!optAllCats.Checked && !optFilter.Checked)
				{
					if (gSHOP_ITEM_PW.CatIndex != (uint)SelectedCatIndex)
					{
						GC.KeepAlive(this);
						return false;
					}
					if (!optAllSubCats.Checked && gSHOP_ITEM_PW.SubCatIndex != (uint)SelectedSubCatIndex)
					{
						GC.KeepAlive(this);
						return false;
					}
				}
				goto IL_0285;
			case FILTER_MODE.Search:
			case FILTER_MODE.WithEqualsItemID:
			case FILTER_MODE.WithEqualsItemName:
			{
				List<int> searchResults = SearchResults;
				if (searchResults == null || !searchResults.Contains(ItemIndex))
				{
					GC.KeepAlive(this);
					return false;
				}
				goto IL_0285;
			}
			case FILTER_MODE.ShowFashionSubCat9:
				{
					int selectedCatIndex = SelectedCatIndex;
					int num = ((selectedCatIndex <= -1 || DataFiles.GShop.Categories[selectedCatIndex].SubCatsCount <= 8) ? 1 : SelectedCatIndex);
					if (gSHOP_ITEM_PW.CatIndex != (uint)num || gSHOP_ITEM_PW.SubCatIndex != 8)
					{
						break;
					}
					goto IL_0285;
				}
				IL_0285:
				if (enableCache && _rowsCache.TryGetValue(gSHOP_ITEM_PW.ID, out Row))
				{
					Row.Tag = ItemIndex;
					GC.KeepAlive(this);
					return true;
				}
				_rowsCache.Remove(gSHOP_ITEM_PW.ID);
				text = gSHOP_ITEM_PW.sName;
				foreColor = Color.White;
				value = eLC.Icons.GetIcon("", IsTga: false, 20);
				itemID = gSHOP_ITEM_PW.ItemID;
				num2 = 0;
				eListCollection2 = eLC;
				mattersLists = eListCollection2.MattersLists;
				eListCollection3 = eListCollection2;
				itemPos = eListCollection3.FindItemPos(mattersLists, itemID);
				itemInfo = eListCollection3.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
				DataFiles.GShop.Items[ItemIndex].ItemInfo = itemInfo;
				switch (FilterMode)
				{
				case FILTER_MODE.NotFoundedItems:
				{
					if (itemInfo != null)
					{
						return false;
					}
					int giftID = gSHOP_ITEM_PW.GiftID;
					if (giftID > 0)
					{
						int id = giftID;
						eListCollection2 = eLC;
						int[] mattersLists2 = eListCollection2.MattersLists;
						eListCollection eListCollection4 = eListCollection2;
						ITEMPOS itemPos2 = eListCollection4.FindItemPos(mattersLists2, id);
						if (eListCollection4.GetItemInfo(itemPos2, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true) != null)
						{
							GC.KeepAlive(this);
							return false;
						}
					}
					break;
				}
				case FILTER_MODE.WithBuggedPileNum:
				{
					if (itemInfo == null)
					{
						return false;
					}
					int valueByFieldNameI = eLC.GetValueByFieldNameI(itemInfo.pos, "pile_num_max", 1);
					if (gSHOP_ITEM_PW.Count <= valueByFieldNameI)
					{
						GC.KeepAlive(this);
						return false;
					}
					break;
				}
				}
				if (itemInfo != null)
				{
					Color white = Color.White;
					if (itemInfo.color != white)
					{
						foreColor = itemInfo.color;
					}
					value = eLC.Icons.GetIcon(itemInfo.IconName, IsTga: false, 20);
					if (gSHOP_ITEM_PW.Count > 0)
					{
						int count = gSHOP_ITEM_PW.Count;
						num2 = eLC.GetValueByFieldNameI(itemInfo.pos, "pile_num_max", 1) / count;
					}
				}
				else
				{
					string text2;
					if (itemID != 0)
					{
						text2 = TextStorage.TEXTS._GetText(151, 0, null);
						foreColor = Color.Red;
					}
					else
					{
						text2 = TextStorage.TEXTS._GetText(151, 1, null);
						foreColor = Color.Red;
					}
					string text3 = "]";
					text = string.Concat(text, string.Concat(" [" + text2, text3));
				}
				if (Row == null)
				{
					(Row = new DataGridViewRow()).Resizable = DataGridViewTriState.False;
					Row.CreateCells(dgwItems1);
				}
				iD = gSHOP_ITEM_PW.ID;
				Row.Cells[MCOLUMNS.uid].Value = iD;
				Row.Cells[MCOLUMNS.id].Value = itemID;
				Row.Cells[MCOLUMNS.icon].Value = value;
				Row.Cells[MCOLUMNS.name].Value = text;
				count2 = gSHOP_ITEM_PW.Count;
				Row.Cells[MCOLUMNS.count].Value = count2;
				Row.Cells[MCOLUMNS.price].Value = global::RSGlobal.RSGlobal.DoubleToString(gSHOP_ITEM_PW.Price);
				Row.Cells[MCOLUMNS.n].Value = num2;
				dataGridViewTextBoxColumn = clmName;
				Row.Cells[MCOLUMNS.name].Style.Font = dataGridViewTextBoxColumn.DefaultCellStyle.Font;
				Row.Cells[MCOLUMNS.name].Style.ForeColor = foreColor;
				dataGridViewTextBoxColumn2 = clmPrice;
				Row.Cells[MCOLUMNS.price].Style.Font = dataGridViewTextBoxColumn2.DefaultCellStyle.Font;
				dataGridViewTextBoxColumn3 = clmn;
				Row.Cells[MCOLUMNS.n].Style.Font = dataGridViewTextBoxColumn3.DefaultCellStyle.Font;
				dataGridViewTextBoxColumn4 = clmn;
				Row.Cells[MCOLUMNS.count].Style.Font = dataGridViewTextBoxColumn4.DefaultCellStyle.Font;
				Row.Tag = ItemIndex;
				_rowsCache.Add(gSHOP_ITEM_PW.ID, Row);
				GC.KeepAlive(this);
				return true;
			}
			GC.KeepAlive(this);
			return false;
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error in SetRowData: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GShopEditor_PW));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
		this.menuStrip_mainMenu = new System.Windows.Forms.MenuStrip();
		this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_2_6 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuOpenAs_1_4_2_v27 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_4_2_v29 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem20 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuOpenAs_1_4_4 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_5_3 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_5_4 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_5_5 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_6_0 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem24 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem23 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpenAs_1_7_6 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSaveAs = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSaveToGshopSev = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportGShop = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem22 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem21 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_7_6 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_6_0 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_5_5 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_5_4 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_5_3 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_4_4 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem19 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExportTo1_4_2 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_4_2_v27 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuExportTo1_2_6 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSelectSurfacesPck = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuEdit = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuUndo = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuRedo = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAutoFixAllBugs = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSearch = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuActiveSaleOption = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSaleOption0 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSaleOption1 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSaleOption2 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSaleOption3 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExportSelectedItems = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuImport = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuView = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowExtraOptions = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowItemCountInList = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowPileNumBuyCount = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAnalysis = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowJustNotFoundedItems = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowItemsWithCount0 = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem11 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuShowNotFoundIcons = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem12 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuShowFashionSubCat9 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowItemsWithVeryLongName = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowItemWithFullDescription = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowItemsWithEqualsID = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuShowItemsWithEqualsName = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem13 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuShowItemsWithBuggedPileNum = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem16 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAAutoFixAllBugs = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSettings = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAutoSetName = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAutoSetDescription = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAutoRecalculatePrice = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem14 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAutoSetCatForImportedStyles = new System.Windows.Forms.ToolStripMenuItem();
		this.cmdDeleteItem = new System.Windows.Forms.Button();
		this.cmdSearch = new System.Windows.Forms.Button();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.bmToolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdAddItem = new System.Windows.Forms.Button();
		this.contextMenuStrip_Items = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuClone = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem10 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAddFromElements = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem7 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuMoveItems = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuMoveToFirstPlace = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuMoveToEnd = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem18 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAdvancedMoving = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuChangeCat = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem15 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuSetDiscount10 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSetDiscount20 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSetDiscount30 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSetDiscount50 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSetDiscount90 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAdvancedPriceChanger = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem8 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuSetNamesByGoodsNames = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSetNamesByGoodsNamesWithCount = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSetItemDescriptionByGoodsDescription = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuFixItems = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem9 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuGoToItemCat = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuGoTo = new System.Windows.Forms.ToolStripMenuItem();
		this.Content = new System.Windows.Forms.Panel();
		this.tblItems = new System.Windows.Forms.TableLayoutPanel();
		this.dgwItems1 = new RSGlobal.DataGridViewEx();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmIID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clm = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmn = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmdAddFromElements = new System.Windows.Forms.Button();
		this.txtCatName = new System.Windows.Forms.TextBox();
		this.cmdRefreshItems = new System.Windows.Forms.Button();
		this.tblCats = new System.Windows.Forms.TableLayoutPanel();
		this.optFilter = new System.Windows.Forms.RadioButton();
		this.optCat0 = new System.Windows.Forms.RadioButton();
		this.contextMenuStrip_Cats = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuRenameCat = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem17 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuRemoveAllSubCatsAndItems = new System.Windows.Forms.ToolStripMenuItem();
		this.optAllSubCats = new System.Windows.Forms.RadioButton();
		this.optSubCat7 = new System.Windows.Forms.RadioButton();
		this.contextMenuStrip_SubCats = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuRenameSubCat = new System.Windows.Forms.ToolStripMenuItem();
		this.csep1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuDeleteSubCat = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuRemoveSubCatAndItems = new System.Windows.Forms.ToolStripMenuItem();
		this.optSubCat6 = new System.Windows.Forms.RadioButton();
		this.optSubCat5 = new System.Windows.Forms.RadioButton();
		this.optSubCat4 = new System.Windows.Forms.RadioButton();
		this.optSubCat3 = new System.Windows.Forms.RadioButton();
		this.optSubCat2 = new System.Windows.Forms.RadioButton();
		this.optSubCat1 = new System.Windows.Forms.RadioButton();
		this.optSubCat0 = new System.Windows.Forms.RadioButton();
		this.optAllCats = new System.Windows.Forms.RadioButton();
		this.optCat7 = new System.Windows.Forms.RadioButton();
		this.optCat6 = new System.Windows.Forms.RadioButton();
		this.optCat5 = new System.Windows.Forms.RadioButton();
		this.optCat4 = new System.Windows.Forms.RadioButton();
		this.optCat3 = new System.Windows.Forms.RadioButton();
		this.optCat2 = new System.Windows.Forms.RadioButton();
		this.optCat1 = new System.Windows.Forms.RadioButton();
		this.grpData = new System.Windows.Forms.GroupBox();
		this.tabControl1 = new System.Windows.Forms.TabControl();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.grpAdvanced = new System.Windows.Forms.GroupBox();
		this.lblOccupationText = new System.Windows.Forms.TextBox();
		this.lblOccupation = new System.Windows.Forms.Label();
		this.Occupation = new RSGlobal.NumericUpDownEx();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.BuyTimesLimitMode = new System.Windows.Forms.ComboBox();
		this.BuyTimesLimit = new RSGlobal.NumericUpDownEx();
		this.lblBuyTimesLimit = new System.Windows.Forms.Label();
		this.MinVipLevel = new RSGlobal.NumericUpDownEx();
		this.Flags = new RSGlobal.NumericUpDownEx();
		this.Day = new RSGlobal.NumericUpDownEx();
		this.label5 = new System.Windows.Forms.Label();
		this.ControlType = new System.Windows.Forms.ComboBox();
		this.label3 = new System.Windows.Forms.Label();
		this.lblSellEnd = new System.Windows.Forms.Label();
		this.ExpireDate = new System.Windows.Forms.DateTimePicker();
		this.StartDate = new System.Windows.Forms.DateTimePicker();
		this.lblSellStart = new System.Windows.Forms.Label();
		this.label4 = new System.Windows.Forms.Label();
		this.lblMinVipLevel = new System.Windows.Forms.Label();
		this.grpCat = new System.Windows.Forms.GroupBox();
		this.cmdGoToItemCat = new System.Windows.Forms.Button();
		this.cmdChangeCat = new System.Windows.Forms.Button();
		this.txtCat = new System.Windows.Forms.TextBox();
		this.grpDescription = new System.Windows.Forms.GroupBox();
		this.cmdselectlast = new System.Windows.Forms.Button();
		this.dgwItems2 = new RSGlobal.DataGridViewEx();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewImageColumn1 = new System.Windows.Forms.DataGridViewImageColumn();
		this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmdPasteColorTag = new System.Windows.Forms.Button();
		this.sDescription = new System.Windows.Forms.TextBox();
		this.grpParamsInElements = new System.Windows.Forms.GroupBox();
		this.lblSellPriceTotal = new System.Windows.Forms.Label();
		this.lblBuyPriceTotal = new System.Windows.Forms.Label();
		this.cmdGoToItem = new System.Windows.Forms.Button();
		this.PileNumMax = new RSGlobal.NumericUpDownEx();
		this.lblPileNumMax = new System.Windows.Forms.Label();
		this.BuyPrice = new RSGlobal.NumericUpDownEx();
		this.lblBuyPrice = new System.Windows.Forms.Label();
		this.SellPrice = new RSGlobal.NumericUpDownEx();
		this.lblSellPrice = new System.Windows.Forms.Label();
		this.grpOwnerNPCs = new System.Windows.Forms.GroupBox();
		this.dgvOwnerNPCs = new RSGlobal.DataGridViewEx();
		this.clmNpcID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmNpcName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.reserved6 = new RSGlobal.NumericUpDownEx();
		this.label9 = new System.Windows.Forms.Label();
		this.add_trade_time = new RSGlobal.NumericUpDownEx();
		this.label10 = new System.Windows.Forms.Label();
		this.reserved5 = new RSGlobal.NumericUpDownEx();
		this.label11 = new System.Windows.Forms.Label();
		this.special_server_forbid = new RSGlobal.NumericUpDownEx();
		this.label12 = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.TaskName = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.TaskSpace = new RSGlobal.NumericUpDownEx();
		this.TaskID = new RSGlobal.NumericUpDownEx();
		this.label6 = new System.Windows.Forms.Label();
		this.grpGift = new System.Windows.Forms.GroupBox();
		this.GiftDuration = new System.Windows.Forms.TextBox();
		this.LogPrice = new RSGlobal.NumericUpDownEx();
		this.lblGiftPrice = new System.Windows.Forms.Label();
		this.GiftCount = new RSGlobal.NumericUpDownEx();
		this.lblGiftCount = new System.Windows.Forms.Label();
		this.GiftIcon = new System.Windows.Forms.PictureBox();
		this.GiftID = new RSGlobal.NumericUpDownEx();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.reserved4 = new RSGlobal.NumericUpDownEx();
		this.label8 = new System.Windows.Forms.Label();
		this.reserved3 = new RSGlobal.NumericUpDownEx();
		this.label7 = new System.Windows.Forms.Label();
		this.reserved2 = new RSGlobal.NumericUpDownEx();
		this.label1 = new System.Windows.Forms.Label();
		this.reserved1 = new RSGlobal.NumericUpDownEx();
		this.reserved1lbl = new System.Windows.Forms.Label();
		this.grpGoods = new System.Windows.Forms.GroupBox();
		this.numericUpDown_Status176More = new RSGlobal.NumericUpDownEx();
		this.cmdForever = new System.Windows.Forms.Button();
		this.cmdMonth = new System.Windows.Forms.Button();
		this.cmdDay = new System.Windows.Forms.Button();
		this.cmdHour = new System.Windows.Forms.Button();
		this.Status = new System.Windows.Forms.ComboBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.Duration = new System.Windows.Forms.TextBox();
		this.lblDuration = new System.Windows.Forms.Label();
		this.Price = new RSGlobal.NumericUpDownEx();
		this.lblPrice = new System.Windows.Forms.Label();
		this.lblItem = new System.Windows.Forms.Label();
		this.ItemName = new System.Windows.Forms.TextBox();
		this.ItemIcon = new System.Windows.Forms.PictureBox();
		this.Count = new RSGlobal.NumericUpDownEx();
		this.ItemID = new RSGlobal.NumericUpDownEx();
		this.lblAmount = new System.Windows.Forms.Label();
		this.sIconPath = new System.Windows.Forms.TextBox();
		this.lblIcon = new System.Windows.Forms.Label();
		this.ShopItemIcon = new System.Windows.Forms.PictureBox();
		this.sName = new System.Windows.Forms.TextBox();
		this.IsHide = new System.Windows.Forms.CheckBox();
		this.cmdDefault = new System.Windows.Forms.Button();
		this.chkEnabeOrder = new System.Windows.Forms.CheckBox();
		this.bwLoadShopIcons = new System.ComponentModel.BackgroundWorker();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.tmrItemsToolTip = new System.Windows.Forms.Timer(this.components);
		this.colordialog = new System.Windows.Forms.ColorDialog();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.progress = new System.Windows.Forms.ToolStripProgressBar();
		this.staItemsCount = new System.Windows.Forms.ToolStripStatusLabel();
		this.tmrDoubleClickTimeOut = new System.Windows.Forms.Timer(this.components);
		this.tmrItemsDragDrop = new System.Windows.Forms.Timer(this.components);
		this.ToolBar = new System.Windows.Forms.ToolStrip();
		this.mbBack = new System.Windows.Forms.ToolStripButton();
		this.mbForward = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
		this.mbOpen = new System.Windows.Forms.ToolStripButton();
		this.mbSave = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
		this.mbImport = new System.Windows.Forms.ToolStripButton();
		this.mbExport = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator14 = new System.Windows.Forms.ToolStripSeparator();
		this.mbApplyOrdering = new System.Windows.Forms.ToolStripButton();
		this.mbUndo = new System.Windows.Forms.ToolStripSplitButton();
		this.mbRedo = new System.Windows.Forms.ToolStripSplitButton();
		this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
		this.mbTimestamp = new System.Windows.Forms.ToolStripButton();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.mbSettings = new System.Windows.Forms.ToolStripButton();
		this.mbReload = new System.Windows.Forms.ToolStripButton();
		this.sepShowSubCat9 = new System.Windows.Forms.ToolStripSeparator();
		this.mbShowSubCat9 = new System.Windows.Forms.ToolStripButton();
		this.menuStrip_mainMenu.SuspendLayout();
		this.contextMenuStrip_Items.SuspendLayout();
		this.Content.SuspendLayout();
		this.tblItems.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwItems1).BeginInit();
		this.tblCats.SuspendLayout();
		this.contextMenuStrip_Cats.SuspendLayout();
		this.contextMenuStrip_SubCats.SuspendLayout();
		this.grpData.SuspendLayout();
		this.tabControl1.SuspendLayout();
		this.tabPage1.SuspendLayout();
		this.grpAdvanced.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Occupation).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BuyTimesLimit).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.MinVipLevel).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Flags).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Day).BeginInit();
		this.grpCat.SuspendLayout();
		this.grpDescription.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwItems2).BeginInit();
		this.grpParamsInElements.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PileNumMax).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.BuyPrice).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SellPrice).BeginInit();
		this.grpOwnerNPCs.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvOwnerNPCs).BeginInit();
		this.tabPage2.SuspendLayout();
		this.groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.reserved6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.add_trade_time).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.reserved5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.special_server_forbid).BeginInit();
		this.groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.TaskSpace).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.TaskID).BeginInit();
		this.grpGift.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.LogPrice).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GiftCount).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GiftIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GiftID).BeginInit();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.reserved4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.reserved3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.reserved2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.reserved1).BeginInit();
		this.grpGoods.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_Status176More).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Price).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ItemIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Count).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ItemID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ShopItemIcon).BeginInit();
		this.statusStrip1.SuspendLayout();
		this.ToolBar.SuspendLayout();
		base.SuspendLayout();
		this.menuStrip_mainMenu.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.menuStrip_mainMenu.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.menuStrip_mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[6] { this.mnuFile, this.mnuSelectSurfacesPck, this.mnuEdit, this.mnuView, this.mnuAnalysis, this.mnuSettings });
		this.menuStrip_mainMenu.Location = new System.Drawing.Point(0, 0);
		this.menuStrip_mainMenu.Name = "menuStrip_mainMenu";
		this.menuStrip_mainMenu.Padding = new System.Windows.Forms.Padding(0, 2, 2, 2);
		this.menuStrip_mainMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
		this.menuStrip_mainMenu.Size = new System.Drawing.Size(1174, 24);
		this.menuStrip_mainMenu.TabIndex = 0;
		this.menuStrip_mainMenu.Text = "The main menu";
		this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this.mnuOpen, this.mnuOpenAs, this.mnuSave, this.mnuSaveAs, this.mnuSaveToGshopSev, this.mnuExportGShop, this.toolStripMenuItem2, this.mnuExit });
		this.mnuFile.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.mnuFile.Name = "mnuFile";
		this.mnuFile.Padding = new System.Windows.Forms.Padding(0);
		this.mnuFile.Size = new System.Drawing.Size(29, 20);
		this.mnuFile.Text = "File";
		this.mnuFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.mnuOpen.Image = (System.Drawing.Image)resources.GetObject("mnuOpen.Image");
		this.mnuOpen.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Name = "mnuOpen";
		this.mnuOpen.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		this.mnuOpen.Size = new System.Drawing.Size(206, 22);
		this.mnuOpen.Text = "Open";
		this.mnuOpen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Click += new System.EventHandler(mnuOpen_Click);
		this.mnuOpenAs.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[13]
		{
			this.mnuOpenAs_1_2_6, this.toolStripMenuItem1, this.mnuOpenAs_1_4_2_v27, this.mnuOpenAs_1_4_2_v29, this.toolStripMenuItem20, this.mnuOpenAs_1_4_4, this.mnuOpenAs_1_5_3, this.mnuOpenAs_1_5_4, this.mnuOpenAs_1_5_5, this.mnuOpenAs_1_6_0,
			this.toolStripMenuItem24, this.toolStripMenuItem23, this.mnuOpenAs_1_7_6
		});
		this.mnuOpenAs.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs.Image");
		this.mnuOpenAs.Name = "mnuOpenAs";
		this.mnuOpenAs.Size = new System.Drawing.Size(206, 22);
		this.mnuOpenAs.Text = "Open as";
		this.mnuOpenAs_1_2_6.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_2_6.Image");
		this.mnuOpenAs_1_2_6.Name = "mnuOpenAs_1_2_6";
		this.mnuOpenAs_1_2_6.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_2_6.Text = "Version 1.2.6 (1.3.4)";
		this.mnuOpenAs_1_2_6.Click += new System.EventHandler(mnuOpenAs_1_2_6_Click);
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new System.Drawing.Size(177, 6);
		this.mnuOpenAs_1_4_2_v27.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_4_2_v27.Image");
		this.mnuOpenAs_1_4_2_v27.Name = "mnuOpenAs_1_4_2_v27";
		this.mnuOpenAs_1_4_2_v27.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_4_2_v27.Text = "Version 1.4.2 (v27)";
		this.mnuOpenAs_1_4_2_v27.Click += new System.EventHandler(mnuOpenAs_1_4_2_v27_Click);
		this.mnuOpenAs_1_4_2_v29.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.mnuOpenAs_1_4_2_v29.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_4_2_v29.Image");
		this.mnuOpenAs_1_4_2_v29.Name = "mnuOpenAs_1_4_2_v29";
		this.mnuOpenAs_1_4_2_v29.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_4_2_v29.Text = "Version 1.4.2 (v29)";
		this.mnuOpenAs_1_4_2_v29.Click += new System.EventHandler(mnuOpenAs1_4_2_v29_Click);
		this.toolStripMenuItem20.Name = "toolStripMenuItem20";
		this.toolStripMenuItem20.Size = new System.Drawing.Size(177, 6);
		this.mnuOpenAs_1_4_4.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.mnuOpenAs_1_4_4.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_4_4.Image");
		this.mnuOpenAs_1_4_4.Name = "mnuOpenAs_1_4_4";
		this.mnuOpenAs_1_4_4.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_4_4.Text = "Version 1.4.4 - 1.5.1";
		this.mnuOpenAs_1_4_4.Click += new System.EventHandler(mnuOpenAs_1_4_4_Click);
		this.mnuOpenAs_1_5_3.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_5_3.Image");
		this.mnuOpenAs_1_5_3.Name = "mnuOpenAs_1_5_3";
		this.mnuOpenAs_1_5_3.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_5_3.Text = "Version 1.5.3 (v145)";
		this.mnuOpenAs_1_5_3.Click += new System.EventHandler(mnuOpenAs_1_5_3_Click);
		this.mnuOpenAs_1_5_4.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_5_4.Image");
		this.mnuOpenAs_1_5_4.Name = "mnuOpenAs_1_5_4";
		this.mnuOpenAs_1_5_4.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_5_4.Text = "Version 1.5.5 (v156)";
		this.mnuOpenAs_1_5_4.Click += new System.EventHandler(mnuOpenAs_1_5_4_Click);
		this.mnuOpenAs_1_5_5.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_5_5.Image");
		this.mnuOpenAs_1_5_5.Name = "mnuOpenAs_1_5_5";
		this.mnuOpenAs_1_5_5.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_5_5.Text = "Version 1.5.5 (v181)";
		this.mnuOpenAs_1_5_5.Click += new System.EventHandler(mnuOpenAs_1_5_5_Click);
		this.mnuOpenAs_1_6_0.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_6_0.Image");
		this.mnuOpenAs_1_6_0.Name = "mnuOpenAs_1_6_0";
		this.mnuOpenAs_1_6_0.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_6_0.Text = "Version 1.6.0";
		this.mnuOpenAs_1_6_0.Click += new System.EventHandler(mnuOpenAs_1_6_0_Click);
		this.toolStripMenuItem24.Image = (System.Drawing.Image)resources.GetObject("toolStripMenuItem24.Image");
		this.toolStripMenuItem24.Name = "toolStripMenuItem24";
		this.toolStripMenuItem24.Size = new System.Drawing.Size(180, 22);
		this.toolStripMenuItem24.Text = "Version 1.7.6";
		this.toolStripMenuItem24.Click += new System.EventHandler(mnuExportTo1_7_6_Click);
		this.toolStripMenuItem23.Image = (System.Drawing.Image)resources.GetObject("toolStripMenuItem23.Image");
		this.toolStripMenuItem23.Name = "toolStripMenuItem23";
		this.toolStripMenuItem23.Size = new System.Drawing.Size(180, 22);
		this.toolStripMenuItem23.Text = "Version 1.8.4";
		this.toolStripMenuItem23.Click += new System.EventHandler(mnuExportTo1_8_4_Click);
		this.mnuOpenAs_1_7_6.Image = (System.Drawing.Image)resources.GetObject("mnuOpenAs_1_7_6.Image");
		this.mnuOpenAs_1_7_6.Name = "mnuOpenAs_1_7_6";
		this.mnuOpenAs_1_7_6.Size = new System.Drawing.Size(180, 22);
		this.mnuOpenAs_1_7_6.Text = "Version 1.8.6+";
		this.mnuOpenAs_1_7_6.Click += new System.EventHandler(mnuOpenAs_1_8_6_Click);
		this.mnuSave.Image = (System.Drawing.Image)resources.GetObject("mnuSave.Image");
		this.mnuSave.Name = "mnuSave";
		this.mnuSave.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.mnuSave.Size = new System.Drawing.Size(206, 22);
		this.mnuSave.Text = "Save";
		this.mnuSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuSave.Click += new System.EventHandler(mnuSave_Click);
		this.mnuSaveAs.Image = (System.Drawing.Image)resources.GetObject("mnuSaveAs.Image");
		this.mnuSaveAs.Name = "mnuSaveAs";
		this.mnuSaveAs.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.Control;
		this.mnuSaveAs.Size = new System.Drawing.Size(206, 22);
		this.mnuSaveAs.Text = "Save as";
		this.mnuSaveAs.Click += new System.EventHandler(mnuSaveAs_Click);
		this.mnuSaveToGshopSev.Image = (System.Drawing.Image)resources.GetObject("mnuSaveToGshopSev.Image");
		this.mnuSaveToGshopSev.Name = "mnuSaveToGshopSev";
		this.mnuSaveToGshopSev.Size = new System.Drawing.Size(206, 22);
		this.mnuSaveToGshopSev.Text = "Save to gshopsev(n).data";
		this.mnuSaveToGshopSev.Click += new System.EventHandler(mnuSaveToGshopSev_Click);
		this.mnuExportGShop.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.toolStripMenuItem22, this.toolStripMenuItem21, this.mnuExportTo1_7_6, this.mnuExportTo1_6_0, this.mnuExportTo1_5_5, this.mnuExportTo1_5_4, this.mnuExportTo1_5_3, this.mnuExportTo1_4_4, this.toolStripMenuItem19, this.mnuExportTo1_4_2,
			this.mnuExportTo1_4_2_v27, this.mnuExportTo1_2_6
		});
		this.mnuExportGShop.Image = (System.Drawing.Image)resources.GetObject("mnuExportGShop.Image");
		this.mnuExportGShop.Name = "mnuExportGShop";
		this.mnuExportGShop.Size = new System.Drawing.Size(206, 22);
		this.mnuExportGShop.Text = "Export";
		this.toolStripMenuItem22.Name = "toolStripMenuItem22";
		this.toolStripMenuItem22.Size = new System.Drawing.Size(180, 22);
		this.toolStripMenuItem22.Text = "Version 1.8.6+";
		this.toolStripMenuItem22.Click += new System.EventHandler(mnuExportTo1_8_6_Click);
		this.toolStripMenuItem21.Name = "toolStripMenuItem21";
		this.toolStripMenuItem21.Size = new System.Drawing.Size(180, 22);
		this.toolStripMenuItem21.Text = "Version 1.8.4";
		this.toolStripMenuItem21.Click += new System.EventHandler(mnuOpenAs_1_8_4_Click);
		this.mnuExportTo1_7_6.Name = "mnuExportTo1_7_6";
		this.mnuExportTo1_7_6.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_7_6.Text = "Version 1.7.6";
		this.mnuExportTo1_7_6.Click += new System.EventHandler(mnuExportTo1_7_6_Click);
		this.mnuExportTo1_6_0.Name = "mnuExportTo1_6_0";
		this.mnuExportTo1_6_0.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_6_0.Text = "Version 1.6.0";
		this.mnuExportTo1_6_0.Click += new System.EventHandler(mnuExportTo1_6_0_Click);
		this.mnuExportTo1_5_5.Name = "mnuExportTo1_5_5";
		this.mnuExportTo1_5_5.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_5_5.Text = "Version 1.5.5 (v181)";
		this.mnuExportTo1_5_5.Click += new System.EventHandler(mnuExportTo1_5_5_Click);
		this.mnuExportTo1_5_4.Name = "mnuExportTo1_5_4";
		this.mnuExportTo1_5_4.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_5_4.Text = "Version 1.5.5 (v156)";
		this.mnuExportTo1_5_4.Click += new System.EventHandler(mnuExportTo1_5_4_Click);
		this.mnuExportTo1_5_3.Name = "mnuExportTo1_5_3";
		this.mnuExportTo1_5_3.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_5_3.Text = "Version 1.5.3 (v145)";
		this.mnuExportTo1_5_3.Click += new System.EventHandler(mnuExportTo1_5_3_Click);
		this.mnuExportTo1_4_4.Name = "mnuExportTo1_4_4";
		this.mnuExportTo1_4_4.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_4_4.Text = "Version 1.4.4 - 1.5.2";
		this.mnuExportTo1_4_4.Click += new System.EventHandler(mnuExportTo1_4_4_Click);
		this.toolStripMenuItem19.Name = "toolStripMenuItem19";
		this.toolStripMenuItem19.Size = new System.Drawing.Size(177, 6);
		this.mnuExportTo1_4_2.Name = "mnuExportTo1_4_2";
		this.mnuExportTo1_4_2.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_4_2.Text = "Version 1.4.2";
		this.mnuExportTo1_4_2.Click += new System.EventHandler(mnuExportTo1_4_2_Click);
		this.mnuExportTo1_4_2_v27.Name = "mnuExportTo1_4_2_v27";
		this.mnuExportTo1_4_2_v27.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_4_2_v27.Text = "Version 1.4.2 (v27)";
		this.mnuExportTo1_4_2_v27.Click += new System.EventHandler(mnuExportTo1_4_2_v27_Click);
		this.mnuExportTo1_2_6.Name = "mnuExportTo1_2_6";
		this.mnuExportTo1_2_6.Size = new System.Drawing.Size(180, 22);
		this.mnuExportTo1_2_6.Text = "Version 1.2.6";
		this.mnuExportTo1_2_6.Click += new System.EventHandler(mnuExportTo1_2_6_Click);
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		this.toolStripMenuItem2.Size = new System.Drawing.Size(203, 6);
		this.mnuExit.Image = (System.Drawing.Image)resources.GetObject("mnuExit.Image");
		this.mnuExit.Name = "mnuExit";
		this.mnuExit.Size = new System.Drawing.Size(206, 22);
		this.mnuExit.Text = "Exit";
		this.mnuExit.Click += new System.EventHandler(mnuExit_Click);
		this.mnuSelectSurfacesPck.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
		this.mnuSelectSurfacesPck.Image = (System.Drawing.Image)resources.GetObject("mnuSelectSurfacesPck.Image");
		this.mnuSelectSurfacesPck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuSelectSurfacesPck.Name = "mnuSelectSurfacesPck";
		this.mnuSelectSurfacesPck.Size = new System.Drawing.Size(134, 20);
		this.mnuSelectSurfacesPck.Text = "Select surfaces.pck";
		this.mnuSelectSurfacesPck.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
		this.mnuSelectSurfacesPck.Click += new System.EventHandler(mnuSelectSurfacesPck_Click);
		this.mnuEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.mnuUndo, this.mnuRedo, this.toolStripMenuItem6, this.mnuAutoFixAllBugs, this.mnuSearch, this.toolStripMenuItem5, this.mnuActiveSaleOption, this.toolStripMenuItem4, this.mnuExportSelectedItems, this.mnuImport });
		this.mnuEdit.Name = "mnuEdit";
		this.mnuEdit.Size = new System.Drawing.Size(39, 20);
		this.mnuEdit.Text = "Edit";
		this.mnuUndo.Enabled = false;
		this.mnuUndo.Image = (System.Drawing.Image)resources.GetObject("mnuUndo.Image");
		this.mnuUndo.Name = "mnuUndo";
		this.mnuUndo.ShortcutKeys = System.Windows.Forms.Keys.Z | System.Windows.Forms.Keys.Control;
		this.mnuUndo.Size = new System.Drawing.Size(294, 22);
		this.mnuUndo.Text = "Undo";
		this.mnuUndo.Visible = false;
		this.mnuRedo.Enabled = false;
		this.mnuRedo.Image = (System.Drawing.Image)resources.GetObject("mnuRedo.Image");
		this.mnuRedo.Name = "mnuRedo";
		this.mnuRedo.ShortcutKeys = System.Windows.Forms.Keys.Y | System.Windows.Forms.Keys.Control;
		this.mnuRedo.Size = new System.Drawing.Size(294, 22);
		this.mnuRedo.Text = "Redo";
		this.mnuRedo.Visible = false;
		this.toolStripMenuItem6.Name = "toolStripMenuItem6";
		this.toolStripMenuItem6.Size = new System.Drawing.Size(291, 6);
		this.toolStripMenuItem6.Visible = false;
		this.mnuAutoFixAllBugs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.mnuAutoFixAllBugs.Image = (System.Drawing.Image)resources.GetObject("mnuAutoFixAllBugs.Image");
		this.mnuAutoFixAllBugs.Name = "mnuAutoFixAllBugs";
		this.mnuAutoFixAllBugs.Size = new System.Drawing.Size(294, 22);
		this.mnuAutoFixAllBugs.Text = "Automatically fix all bugs";
		this.mnuAutoFixAllBugs.Click += new System.EventHandler(mnuAutoFixAllBugs_Click);
		this.mnuSearch.Image = (System.Drawing.Image)resources.GetObject("mnuSearch.Image");
		this.mnuSearch.Name = "mnuSearch";
		this.mnuSearch.ShortcutKeys = System.Windows.Forms.Keys.F | System.Windows.Forms.Keys.Control;
		this.mnuSearch.Size = new System.Drawing.Size(294, 22);
		this.mnuSearch.Text = "Search";
		this.mnuSearch.Click += new System.EventHandler(mnuSearch_Click);
		this.toolStripMenuItem5.Name = "toolStripMenuItem5";
		this.toolStripMenuItem5.Size = new System.Drawing.Size(291, 6);
		this.mnuActiveSaleOption.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuSaleOption0, this.mnuSaleOption1, this.mnuSaleOption2, this.mnuSaleOption3 });
		this.mnuActiveSaleOption.Image = (System.Drawing.Image)resources.GetObject("mnuActiveSaleOption.Image");
		this.mnuActiveSaleOption.Name = "mnuActiveSaleOption";
		this.mnuActiveSaleOption.Size = new System.Drawing.Size(294, 22);
		this.mnuActiveSaleOption.Text = "Active sale option";
		this.mnuSaleOption0.Checked = true;
		this.mnuSaleOption0.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuSaleOption0.Name = "mnuSaleOption0";
		this.mnuSaleOption0.Size = new System.Drawing.Size(168, 22);
		this.mnuSaleOption0.Text = "Option 0 (default)";
		this.mnuSaleOption0.Click += new System.EventHandler(SelectSaleOption_Click);
		this.mnuSaleOption1.Name = "mnuSaleOption1";
		this.mnuSaleOption1.Size = new System.Drawing.Size(168, 22);
		this.mnuSaleOption1.Text = "Option 1";
		this.mnuSaleOption1.Click += new System.EventHandler(SelectSaleOption_Click);
		this.mnuSaleOption2.Name = "mnuSaleOption2";
		this.mnuSaleOption2.Size = new System.Drawing.Size(168, 22);
		this.mnuSaleOption2.Text = "Option 2";
		this.mnuSaleOption2.Click += new System.EventHandler(SelectSaleOption_Click);
		this.mnuSaleOption3.Name = "mnuSaleOption3";
		this.mnuSaleOption3.Size = new System.Drawing.Size(168, 22);
		this.mnuSaleOption3.Text = "Option 3";
		this.mnuSaleOption3.Click += new System.EventHandler(SelectSaleOption_Click);
		this.toolStripMenuItem4.Name = "toolStripMenuItem4";
		this.toolStripMenuItem4.Size = new System.Drawing.Size(291, 6);
		this.mnuExportSelectedItems.Image = (System.Drawing.Image)resources.GetObject("mnuExportSelectedItems.Image");
		this.mnuExportSelectedItems.Name = "mnuExportSelectedItems";
		this.mnuExportSelectedItems.Size = new System.Drawing.Size(294, 22);
		this.mnuExportSelectedItems.Text = "Export selected items";
		this.mnuExportSelectedItems.Click += new System.EventHandler(mnuExportSelectedItems_Click);
		this.mnuImport.Image = (System.Drawing.Image)resources.GetObject("mnuImport.Image");
		this.mnuImport.Name = "mnuImport";
		this.mnuImport.Size = new System.Drawing.Size(294, 22);
		this.mnuImport.Text = "Import items from file to current category";
		this.mnuImport.Click += new System.EventHandler(mnuImport_Click);
		this.mnuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.mnuShowExtraOptions, this.mnuShowItemCountInList, this.mnuShowPileNumBuyCount });
		this.mnuView.Name = "mnuView";
		this.mnuView.Size = new System.Drawing.Size(44, 20);
		this.mnuView.Text = "View";
		this.mnuShowExtraOptions.Checked = true;
		this.mnuShowExtraOptions.CheckOnClick = true;
		this.mnuShowExtraOptions.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuShowExtraOptions.Name = "mnuShowExtraOptions";
		this.mnuShowExtraOptions.Size = new System.Drawing.Size(327, 22);
		this.mnuShowExtraOptions.Text = "Advanced mode";
		this.mnuShowExtraOptions.Click += new System.EventHandler(mnuShowExtraOptions_Click);
		this.mnuShowItemCountInList.Checked = true;
		this.mnuShowItemCountInList.CheckOnClick = true;
		this.mnuShowItemCountInList.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuShowItemCountInList.Name = "mnuShowItemCountInList";
		this.mnuShowItemCountInList.Size = new System.Drawing.Size(327, 22);
		this.mnuShowItemCountInList.Text = "Show item count in list";
		this.mnuShowItemCountInList.CheckedChanged += new System.EventHandler(mnuShowItemCountInList_CheckedChanged);
		this.mnuShowItemCountInList.Click += new System.EventHandler(mnuShowItemCountInList_Click);
		this.mnuShowPileNumBuyCount.CheckOnClick = true;
		this.mnuShowPileNumBuyCount.Name = "mnuShowPileNumBuyCount";
		this.mnuShowPileNumBuyCount.Size = new System.Drawing.Size(327, 22);
		this.mnuShowPileNumBuyCount.Text = "Show how many times to buy item to fill cell (n)";
		this.mnuShowPileNumBuyCount.Click += new System.EventHandler(mnuShowPileNumBuyCount_Click);
		this.mnuAnalysis.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[14]
		{
			this.mnuShowJustNotFoundedItems, this.mnuShowItemsWithCount0, this.toolStripMenuItem11, this.mnuShowNotFoundIcons, this.toolStripMenuItem12, this.mnuShowFashionSubCat9, this.mnuShowItemsWithVeryLongName, this.mnuShowItemWithFullDescription, this.mnuShowItemsWithEqualsID, this.mnuShowItemsWithEqualsName,
			this.toolStripMenuItem13, this.mnuShowItemsWithBuggedPileNum, this.toolStripMenuItem16, this.mnuAAutoFixAllBugs
		});
		this.mnuAnalysis.Name = "mnuAnalysis";
		this.mnuAnalysis.Size = new System.Drawing.Size(62, 20);
		this.mnuAnalysis.Text = "Analysis";
		this.mnuShowJustNotFoundedItems.Image = (System.Drawing.Image)resources.GetObject("mnuShowJustNotFoundedItems.Image");
		this.mnuShowJustNotFoundedItems.Name = "mnuShowJustNotFoundedItems";
		this.mnuShowJustNotFoundedItems.Size = new System.Drawing.Size(336, 22);
		this.mnuShowJustNotFoundedItems.Text = "Show items with not found item";
		this.mnuShowJustNotFoundedItems.Click += new System.EventHandler(mnuShowJustNotFoundedItems_Click);
		this.mnuShowItemsWithCount0.Image = (System.Drawing.Image)resources.GetObject("mnuShowItemsWithCount0.Image");
		this.mnuShowItemsWithCount0.Name = "mnuShowItemsWithCount0";
		this.mnuShowItemsWithCount0.Size = new System.Drawing.Size(336, 22);
		this.mnuShowItemsWithCount0.Text = "Show items with count 0";
		this.mnuShowItemsWithCount0.Click += new System.EventHandler(mnuShowItemsWithCount0_Click);
		this.toolStripMenuItem11.Name = "toolStripMenuItem11";
		this.toolStripMenuItem11.Size = new System.Drawing.Size(333, 6);
		this.mnuShowNotFoundIcons.Image = (System.Drawing.Image)resources.GetObject("mnuShowNotFoundIcons.Image");
		this.mnuShowNotFoundIcons.Name = "mnuShowNotFoundIcons";
		this.mnuShowNotFoundIcons.Size = new System.Drawing.Size(336, 22);
		this.mnuShowNotFoundIcons.Text = "Show items with not found icon";
		this.mnuShowNotFoundIcons.Click += new System.EventHandler(mnuShowNotFoundIcons_Click);
		this.toolStripMenuItem12.Name = "toolStripMenuItem12";
		this.toolStripMenuItem12.Size = new System.Drawing.Size(333, 6);
		this.mnuShowFashionSubCat9.Image = (System.Drawing.Image)resources.GetObject("mnuShowFashionSubCat9.Image");
		this.mnuShowFashionSubCat9.Name = "mnuShowFashionSubCat9";
		this.mnuShowFashionSubCat9.Size = new System.Drawing.Size(336, 22);
		this.mnuShowFashionSubCat9.Text = "Show styles from subcategory № 9";
		this.mnuShowFashionSubCat9.Visible = false;
		this.mnuShowFashionSubCat9.Click += new System.EventHandler(mnuShowFashionSubCat9_Click);
		this.mnuShowItemsWithVeryLongName.Image = (System.Drawing.Image)resources.GetObject("mnuShowItemsWithVeryLongName.Image");
		this.mnuShowItemsWithVeryLongName.Name = "mnuShowItemsWithVeryLongName";
		this.mnuShowItemsWithVeryLongName.Size = new System.Drawing.Size(336, 22);
		this.mnuShowItemsWithVeryLongName.Text = "Show items with name more than 16 characters";
		this.mnuShowItemsWithVeryLongName.Click += new System.EventHandler(mnuShowItemsWithVeryLongName_Click);
		this.mnuShowItemWithFullDescription.Image = (System.Drawing.Image)resources.GetObject("mnuShowItemWithFullDescription.Image");
		this.mnuShowItemWithFullDescription.Name = "mnuShowItemWithFullDescription";
		this.mnuShowItemWithFullDescription.Size = new System.Drawing.Size(336, 22);
		this.mnuShowItemWithFullDescription.Text = "Show items with 100% filled description";
		this.mnuShowItemWithFullDescription.Click += new System.EventHandler(mnuShowItemWithFullDescription_Click);
		this.mnuShowItemsWithEqualsID.Image = (System.Drawing.Image)resources.GetObject("mnuShowItemsWithEqualsID.Image");
		this.mnuShowItemsWithEqualsID.Name = "mnuShowItemsWithEqualsID";
		this.mnuShowItemsWithEqualsID.Size = new System.Drawing.Size(336, 22);
		this.mnuShowItemsWithEqualsID.Text = "Show items with same item ID";
		this.mnuShowItemsWithEqualsID.Click += new System.EventHandler(mnuShowItemsWithEqualsID_Click);
		this.mnuShowItemsWithEqualsName.Image = (System.Drawing.Image)resources.GetObject("mnuShowItemsWithEqualsName.Image");
		this.mnuShowItemsWithEqualsName.Name = "mnuShowItemsWithEqualsName";
		this.mnuShowItemsWithEqualsName.Size = new System.Drawing.Size(336, 22);
		this.mnuShowItemsWithEqualsName.Text = "Show items with same name";
		this.mnuShowItemsWithEqualsName.Click += new System.EventHandler(mnuShowItemsWithEqualsName_Click);
		this.toolStripMenuItem13.Name = "toolStripMenuItem13";
		this.toolStripMenuItem13.Size = new System.Drawing.Size(333, 6);
		this.mnuShowItemsWithBuggedPileNum.Image = (System.Drawing.Image)resources.GetObject("mnuShowItemsWithBuggedPileNum.Image");
		this.mnuShowItemsWithBuggedPileNum.Name = "mnuShowItemsWithBuggedPileNum";
		this.mnuShowItemsWithBuggedPileNum.Size = new System.Drawing.Size(336, 22);
		this.mnuShowItemsWithBuggedPileNum.Text = "Show items exceeding the maximum count in cell";
		this.mnuShowItemsWithBuggedPileNum.Click += new System.EventHandler(mnuShowItemsWithBuggedPileNum_Click);
		this.toolStripMenuItem16.Name = "toolStripMenuItem16";
		this.toolStripMenuItem16.Size = new System.Drawing.Size(333, 6);
		this.mnuAAutoFixAllBugs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.mnuAAutoFixAllBugs.Image = (System.Drawing.Image)resources.GetObject("mnuAAutoFixAllBugs.Image");
		this.mnuAAutoFixAllBugs.Name = "mnuAAutoFixAllBugs";
		this.mnuAAutoFixAllBugs.Size = new System.Drawing.Size(336, 22);
		this.mnuAAutoFixAllBugs.Text = "Automatically fix all bugs";
		this.mnuAAutoFixAllBugs.Click += new System.EventHandler(mnuAAutoFixAllBugs_Click);
		this.mnuSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.mnuAutoSetName, this.mnuAutoSetDescription, this.mnuAutoRecalculatePrice, this.toolStripMenuItem14, this.mnuAutoSetCatForImportedStyles });
		this.mnuSettings.Name = "mnuSettings";
		this.mnuSettings.Size = new System.Drawing.Size(61, 20);
		this.mnuSettings.Text = "Settings";
		this.mnuAutoSetName.Checked = true;
		this.mnuAutoSetName.CheckOnClick = true;
		this.mnuAutoSetName.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuAutoSetName.Name = "mnuAutoSetName";
		this.mnuAutoSetName.Size = new System.Drawing.Size(367, 22);
		this.mnuAutoSetName.Text = "Automatically set item name when changing item";
		this.mnuAutoSetDescription.Checked = true;
		this.mnuAutoSetDescription.CheckOnClick = true;
		this.mnuAutoSetDescription.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuAutoSetDescription.Name = "mnuAutoSetDescription";
		this.mnuAutoSetDescription.Size = new System.Drawing.Size(367, 22);
		this.mnuAutoSetDescription.Text = "Automatically set item description when changing item";
		this.mnuAutoRecalculatePrice.Checked = true;
		this.mnuAutoRecalculatePrice.CheckOnClick = true;
		this.mnuAutoRecalculatePrice.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuAutoRecalculatePrice.Name = "mnuAutoRecalculatePrice";
		this.mnuAutoRecalculatePrice.Size = new System.Drawing.Size(367, 22);
		this.mnuAutoRecalculatePrice.Text = "Recalculate price when changing item count";
		this.toolStripMenuItem14.Name = "toolStripMenuItem14";
		this.toolStripMenuItem14.Size = new System.Drawing.Size(364, 6);
		this.mnuAutoSetCatForImportedStyles.Checked = true;
		this.mnuAutoSetCatForImportedStyles.CheckOnClick = true;
		this.mnuAutoSetCatForImportedStyles.CheckState = System.Windows.Forms.CheckState.Checked;
		this.mnuAutoSetCatForImportedStyles.Name = "mnuAutoSetCatForImportedStyles";
		this.mnuAutoSetCatForImportedStyles.Size = new System.Drawing.Size(367, 22);
		this.mnuAutoSetCatForImportedStyles.Text = "Automatically set categories for imported styles";
		this.cmdDeleteItem.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdDeleteItem.Enabled = false;
		this.cmdDeleteItem.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdDeleteItem.Image = (System.Drawing.Image)resources.GetObject("cmdDeleteItem.Image");
		this.cmdDeleteItem.Location = new System.Drawing.Point(270, 601);
		this.cmdDeleteItem.Name = "cmdDeleteItem";
		this.cmdDeleteItem.Size = new System.Drawing.Size(231, 24);
		this.cmdDeleteItem.TabIndex = 71;
		this.cmdDeleteItem.Text = "Delete";
		this.cmdDeleteItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteItem.UseVisualStyleBackColor = true;
		this.cmdDeleteItem.Click += new System.EventHandler(cmdDeleteItem_Click);
		this.cmdSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSearch.Image = (System.Drawing.Image)resources.GetObject("cmdSearch.Image");
		this.cmdSearch.Location = new System.Drawing.Point(477, 69);
		this.cmdSearch.Name = "cmdSearch";
		this.cmdSearch.Size = new System.Drawing.Size(30, 25);
		this.cmdSearch.TabIndex = 35;
		this.cmdSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSearch.UseVisualStyleBackColor = true;
		this.cmdSearch.Click += new System.EventHandler(cmdSearch_Click);
		this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSearch.BackColor = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtSearch.Location = new System.Drawing.Point(31, 70);
		this.txtSearch.Name = "txtSearch";
		this.txtSearch.Size = new System.Drawing.Size(443, 22);
		this.txtSearch.TabIndex = 34;
		this.txtSearch.Text = "Search: ID or Name";
		this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtSearch.Click += new System.EventHandler(txtSearch_Click);
		this.txtSearch.TextChanged += new System.EventHandler(txtSearch_TextChanged);
		this.txtSearch.DoubleClick += new System.EventHandler(txtSearch_DoubleClick);
		this.txtSearch.Enter += new System.EventHandler(txtSearch_Enter);
		this.txtSearch.Leave += new System.EventHandler(txtSearch_Leave);
		this.bmToolTip.AutomaticDelay = 5000;
		this.bmToolTip.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
		this.cmdAddItem.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdAddItem.Image = (System.Drawing.Image)resources.GetObject("cmdAddItem.Image");
		this.cmdAddItem.Location = new System.Drawing.Point(3, 601);
		this.cmdAddItem.Name = "cmdAddItem";
		this.cmdAddItem.Size = new System.Drawing.Size(231, 24);
		this.cmdAddItem.TabIndex = 33;
		this.cmdAddItem.Text = "Clone";
		this.cmdAddItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddItem.UseVisualStyleBackColor = true;
		this.cmdAddItem.Click += new System.EventHandler(cmdAddItem_Click);
		this.contextMenuStrip_Items.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.contextMenuStrip_Items.Items.AddRange(new System.Windows.Forms.ToolStripItem[24]
		{
			this.mnuClone, this.mnuDelete, this.toolStripMenuItem10, this.mnuAddFromElements, this.toolStripMenuItem7, this.mnuMoveItems, this.mnuChangeCat, this.toolStripMenuItem15, this.mnuSetDiscount10, this.mnuSetDiscount20,
			this.mnuSetDiscount30, this.mnuSetDiscount50, this.mnuSetDiscount90, this.mnuAdvancedPriceChanger, this.toolStripMenuItem8, this.mnuExport, this.toolStripMenuItem3, this.mnuSetNamesByGoodsNames, this.mnuSetNamesByGoodsNamesWithCount, this.mnuSetItemDescriptionByGoodsDescription,
			this.mnuFixItems, this.toolStripMenuItem9, this.mnuGoToItemCat, this.mnuGoTo
		});
		this.contextMenuStrip_Items.Name = "contextMenuStrip_Items";
		this.contextMenuStrip_Items.Size = new System.Drawing.Size(284, 436);
		this.mnuClone.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.mnuClone.Image = (System.Drawing.Image)resources.GetObject("mnuClone.Image");
		this.mnuClone.Name = "mnuClone";
		this.mnuClone.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
		this.mnuClone.Size = new System.Drawing.Size(283, 22);
		this.mnuClone.Text = "Clone";
		this.mnuClone.Click += new System.EventHandler(mnuClone_Click);
		this.mnuDelete.Image = (System.Drawing.Image)resources.GetObject("mnuDelete.Image");
		this.mnuDelete.Name = "mnuDelete";
		this.mnuDelete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
		this.mnuDelete.Size = new System.Drawing.Size(283, 22);
		this.mnuDelete.Text = "Delete";
		this.mnuDelete.Click += new System.EventHandler(mnuDelete_Click);
		this.toolStripMenuItem10.Name = "toolStripMenuItem10";
		this.toolStripMenuItem10.Size = new System.Drawing.Size(280, 6);
		this.mnuAddFromElements.Image = (System.Drawing.Image)resources.GetObject("mnuAddFromElements.Image");
		this.mnuAddFromElements.Name = "mnuAddFromElements";
		this.mnuAddFromElements.Size = new System.Drawing.Size(283, 22);
		this.mnuAddFromElements.Text = "Add items from elements.data";
		this.mnuAddFromElements.Click += new System.EventHandler(mnuAddFromElements_Click);
		this.toolStripMenuItem7.Name = "toolStripMenuItem7";
		this.toolStripMenuItem7.Size = new System.Drawing.Size(280, 6);
		this.mnuMoveItems.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuMoveToFirstPlace, this.mnuMoveToEnd, this.toolStripMenuItem18, this.mnuAdvancedMoving });
		this.mnuMoveItems.Image = (System.Drawing.Image)resources.GetObject("mnuMoveItems.Image");
		this.mnuMoveItems.Name = "mnuMoveItems";
		this.mnuMoveItems.Size = new System.Drawing.Size(283, 22);
		this.mnuMoveItems.Text = "Move items";
		this.mnuMoveToFirstPlace.Image = (System.Drawing.Image)resources.GetObject("mnuMoveToFirstPlace.Image");
		this.mnuMoveToFirstPlace.Name = "mnuMoveToFirstPlace";
		this.mnuMoveToFirstPlace.ShortcutKeys = System.Windows.Forms.Keys.Up | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.mnuMoveToFirstPlace.Size = new System.Drawing.Size(340, 22);
		this.mnuMoveToFirstPlace.Text = "To the beginning";
		this.mnuMoveToFirstPlace.Click += new System.EventHandler(mnuMoveToFirstPlace_Click);
		this.mnuMoveToEnd.Image = (System.Drawing.Image)resources.GetObject("mnuMoveToEnd.Image");
		this.mnuMoveToEnd.Name = "mnuMoveToEnd";
		this.mnuMoveToEnd.ShortcutKeys = System.Windows.Forms.Keys.Down | System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt;
		this.mnuMoveToEnd.Size = new System.Drawing.Size(340, 22);
		this.mnuMoveToEnd.Text = "To the end";
		this.mnuMoveToEnd.Click += new System.EventHandler(mnuMoveToEnd_Click);
		this.toolStripMenuItem18.Name = "toolStripMenuItem18";
		this.toolStripMenuItem18.Size = new System.Drawing.Size(337, 6);
		this.mnuAdvancedMoving.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuAdvancedMoving.Image = (System.Drawing.Image)resources.GetObject("mnuAdvancedMoving.Image");
		this.mnuAdvancedMoving.Name = "mnuAdvancedMoving";
		this.mnuAdvancedMoving.Size = new System.Drawing.Size(340, 22);
		this.mnuAdvancedMoving.Text = "For manual movement, press the left mouse button";
		this.mnuAdvancedMoving.Click += new System.EventHandler(mnuAdvancedMoving_Click);
		this.mnuChangeCat.Image = (System.Drawing.Image)resources.GetObject("mnuChangeCat.Image");
		this.mnuChangeCat.Name = "mnuChangeCat";
		this.mnuChangeCat.Size = new System.Drawing.Size(283, 22);
		this.mnuChangeCat.Text = "Change category";
		this.mnuChangeCat.Click += new System.EventHandler(mnuChangeCat_Click);
		this.toolStripMenuItem15.Name = "toolStripMenuItem15";
		this.toolStripMenuItem15.Size = new System.Drawing.Size(280, 6);
		this.mnuSetDiscount10.Image = (System.Drawing.Image)resources.GetObject("mnuSetDiscount10.Image");
		this.mnuSetDiscount10.Name = "mnuSetDiscount10";
		this.mnuSetDiscount10.Size = new System.Drawing.Size(283, 22);
		this.mnuSetDiscount10.Text = "Subtract 10% from price";
		this.mnuSetDiscount10.Click += new System.EventHandler(mnuSetDiscount10_Click);
		this.mnuSetDiscount20.Image = (System.Drawing.Image)resources.GetObject("mnuSetDiscount20.Image");
		this.mnuSetDiscount20.Name = "mnuSetDiscount20";
		this.mnuSetDiscount20.Size = new System.Drawing.Size(283, 22);
		this.mnuSetDiscount20.Text = "Subtract 20% from price";
		this.mnuSetDiscount20.Click += new System.EventHandler(mnuSetDiscount20_Click);
		this.mnuSetDiscount30.Image = (System.Drawing.Image)resources.GetObject("mnuSetDiscount30.Image");
		this.mnuSetDiscount30.Name = "mnuSetDiscount30";
		this.mnuSetDiscount30.Size = new System.Drawing.Size(283, 22);
		this.mnuSetDiscount30.Text = "Subtract 30% from price";
		this.mnuSetDiscount30.Click += new System.EventHandler(mnuSetDiscount30_Click);
		this.mnuSetDiscount50.Image = (System.Drawing.Image)resources.GetObject("mnuSetDiscount50.Image");
		this.mnuSetDiscount50.Name = "mnuSetDiscount50";
		this.mnuSetDiscount50.Size = new System.Drawing.Size(283, 22);
		this.mnuSetDiscount50.Text = "Subtract 30% from price";
		this.mnuSetDiscount50.Click += new System.EventHandler(mnuSetDiscount50_Click);
		this.mnuSetDiscount90.Image = (System.Drawing.Image)resources.GetObject("mnuSetDiscount90.Image");
		this.mnuSetDiscount90.Name = "mnuSetDiscount90";
		this.mnuSetDiscount90.Size = new System.Drawing.Size(283, 22);
		this.mnuSetDiscount90.Text = "Subtract 30% from price";
		this.mnuSetDiscount90.Click += new System.EventHandler(mnuSetDiscount90_Click);
		this.mnuAdvancedPriceChanger.Image = (System.Drawing.Image)resources.GetObject("mnuAdvancedPriceChanger.Image");
		this.mnuAdvancedPriceChanger.Name = "mnuAdvancedPriceChanger";
		this.mnuAdvancedPriceChanger.Size = new System.Drawing.Size(283, 22);
		this.mnuAdvancedPriceChanger.Text = "Advanced price changer";
		this.mnuAdvancedPriceChanger.Click += new System.EventHandler(mnuAdvancedPriceChanger_Click);
		this.toolStripMenuItem8.Name = "toolStripMenuItem8";
		this.toolStripMenuItem8.Size = new System.Drawing.Size(280, 6);
		this.mnuExport.Image = (System.Drawing.Image)resources.GetObject("mnuExport.Image");
		this.mnuExport.Name = "mnuExport";
		this.mnuExport.Size = new System.Drawing.Size(283, 22);
		this.mnuExport.Text = "Export items";
		this.mnuExport.Click += new System.EventHandler(mnuExport_Click);
		this.toolStripMenuItem3.Name = "toolStripMenuItem3";
		this.toolStripMenuItem3.Size = new System.Drawing.Size(280, 6);
		this.mnuSetNamesByGoodsNames.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuSetNamesByGoodsNames.Image = (System.Drawing.Image)resources.GetObject("mnuSetNamesByGoodsNames.Image");
		this.mnuSetNamesByGoodsNames.Name = "mnuSetNamesByGoodsNames";
		this.mnuSetNamesByGoodsNames.Size = new System.Drawing.Size(283, 22);
		this.mnuSetNamesByGoodsNames.Text = "Set name from item name";
		this.mnuSetNamesByGoodsNames.Click += new System.EventHandler(mnuSetNamesByGoodsNames_Click);
		this.mnuSetNamesByGoodsNamesWithCount.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuSetNamesByGoodsNamesWithCount.Image = (System.Drawing.Image)resources.GetObject("mnuSetNamesByGoodsNamesWithCount.Image");
		this.mnuSetNamesByGoodsNamesWithCount.Name = "mnuSetNamesByGoodsNamesWithCount";
		this.mnuSetNamesByGoodsNamesWithCount.Size = new System.Drawing.Size(283, 22);
		this.mnuSetNamesByGoodsNamesWithCount.Text = "Name from item name (with count)";
		this.mnuSetNamesByGoodsNamesWithCount.Click += new System.EventHandler(mnuSetNamesByGoodsNamesWithCount_Click);
		this.mnuSetItemDescriptionByGoodsDescription.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuSetItemDescriptionByGoodsDescription.Image = (System.Drawing.Image)resources.GetObject("mnuSetItemDescriptionByGoodsDescription.Image");
		this.mnuSetItemDescriptionByGoodsDescription.Name = "mnuSetItemDescriptionByGoodsDescription";
		this.mnuSetItemDescriptionByGoodsDescription.Size = new System.Drawing.Size(283, 22);
		this.mnuSetItemDescriptionByGoodsDescription.Text = "Set description from item description";
		this.mnuSetItemDescriptionByGoodsDescription.Click += new System.EventHandler(mnuSetItemDescriptionByGoodsDescription_Click);
		this.mnuFixItems.Image = (System.Drawing.Image)resources.GetObject("mnuFixItems.Image");
		this.mnuFixItems.Name = "mnuFixItems";
		this.mnuFixItems.Size = new System.Drawing.Size(283, 22);
		this.mnuFixItems.Text = "Fix errors in selected items";
		this.mnuFixItems.Click += new System.EventHandler(mnuFixItems_Click);
		this.toolStripMenuItem9.Name = "toolStripMenuItem9";
		this.toolStripMenuItem9.Size = new System.Drawing.Size(280, 6);
		this.mnuGoToItemCat.Image = (System.Drawing.Image)resources.GetObject("mnuGoToItemCat.Image");
		this.mnuGoToItemCat.Name = "mnuGoToItemCat";
		this.mnuGoToItemCat.Size = new System.Drawing.Size(283, 22);
		this.mnuGoToItemCat.Text = "Go to this category";
		this.mnuGoToItemCat.Click += new System.EventHandler(mnuGoToItemCat_Click);
		this.mnuGoTo.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuGoTo.Image = (System.Drawing.Image)resources.GetObject("mnuGoTo.Image");
		this.mnuGoTo.Name = "mnuGoTo";
		this.mnuGoTo.ShortcutKeys = System.Windows.Forms.Keys.G | System.Windows.Forms.Keys.Control;
		this.mnuGoTo.Size = new System.Drawing.Size(283, 22);
		this.mnuGoTo.Text = "Go to selected items";
		this.mnuGoTo.Click += new System.EventHandler(mnuGoTo_Click);
		this.Content.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Content.Controls.Add(this.tblItems);
		this.Content.Controls.Add(this.txtCatName);
		this.Content.Controls.Add(this.cmdRefreshItems);
		this.Content.Controls.Add(this.tblCats);
		this.Content.Controls.Add(this.cmdSearch);
		this.Content.Controls.Add(this.txtSearch);
		this.Content.Controls.Add(this.grpData);
		this.Content.Controls.Add(this.cmdDefault);
		this.Content.Controls.Add(this.chkEnabeOrder);
		this.Content.Location = new System.Drawing.Point(3, 52);
		this.Content.Name = "Content";
		this.Content.Size = new System.Drawing.Size(1169, 724);
		this.Content.TabIndex = 81;
		this.tblItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tblItems.ColumnCount = 3;
		this.tblItems.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tblItems.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tblItems.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tblItems.Controls.Add(this.dgwItems1, 0, 0);
		this.tblItems.Controls.Add(this.cmdAddItem, 0, 1);
		this.tblItems.Controls.Add(this.cmdDeleteItem, 2, 1);
		this.tblItems.Controls.Add(this.cmdAddFromElements, 1, 1);
		this.tblItems.Location = new System.Drawing.Point(3, 96);
		this.tblItems.Name = "tblItems";
		this.tblItems.RowCount = 2;
		this.tblItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tblItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tblItems.Size = new System.Drawing.Size(504, 628);
		this.tblItems.TabIndex = 113;
		this.dgwItems1.AllowDrop = true;
		this.dgwItems1.AllowUserToAddRows = false;
		this.dgwItems1.AllowUserToDeleteRows = false;
		this.dgwItems1.BackgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwItems1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwItems1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwItems1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwItems1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwItems1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwItems1.Columns.AddRange(this.clmID, this.clmIID, this.clm, this.clmName, this.clmCount, this.clmPrice, this.clmn);
		this.tblItems.SetColumnSpan(this.dgwItems1, 3);
		this.dgwItems1.ContextMenuStrip = this.contextMenuStrip_Items;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems1.DefaultCellStyle = dataGridViewCellStyle;
		this.dgwItems1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgwItems1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		this.dgwItems1.GridColor = System.Drawing.Color.Silver;
		this.dgwItems1.Location = new System.Drawing.Point(3, 4);
		this.dgwItems1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwItems1.Name = "dgwItems1";
		this.dgwItems1.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems1.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwItems1.RowHeadersVisible = false;
		this.dgwItems1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.dgwItems1.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this.dgwItems1.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwItems1.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwItems1.ShowCellToolTips = false;
		this.dgwItems1.Size = new System.Drawing.Size(498, 590);
		this.dgwItems1.TabIndex = 0;
		this.dgwItems1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwItems1_CellDoubleClick);
		this.dgwItems1.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgwItems1_CellMouseDown);
		this.dgwItems1.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgwItems1_CellMouseEnter);
		this.dgwItems1.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgwItems1_CellMouseLeave);
		this.dgwItems1.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgwItems1_CellMouseMove);
		this.dgwItems1.SelectionChanged += new System.EventHandler(dgwItems1_SelectionChanged);
		this.dgwItems1.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgwItems1_SortCompare);
		this.dgwItems1.Sorted += new System.EventHandler(dgwItems1_Sorted);
		this.dgwItems1.DragOver += new System.Windows.Forms.DragEventHandler(dgwItems1_DragOver);
		this.dgwItems1.MouseDown += new System.Windows.Forms.MouseEventHandler(dgwItems1_MouseDown);
		this.dgwItems1.MouseLeave += new System.EventHandler(dgwItems1_MouseLeave);
		this.dgwItems1.MouseHover += new System.EventHandler(dgwItems1_MouseHover);
		this.dgwItems1.MouseUp += new System.Windows.Forms.MouseEventHandler(dgwItems1_MouseUp);
		this.clmID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Silver;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmID.Frozen = true;
		this.clmID.HeaderText = "[uid]";
		this.clmID.Name = "clmID";
		this.clmID.ReadOnly = true;
		this.clmID.Width = 40;
		this.clmIID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.clmIID.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmIID.Frozen = true;
		this.clmIID.HeaderText = "ID";
		this.clmIID.Name = "clmIID";
		this.clmIID.ReadOnly = true;
		this.clmIID.Width = 60;
		this.clm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clm.Frozen = true;
		this.clm.HeaderText = "";
		this.clm.Name = "clm";
		this.clm.ReadOnly = true;
		this.clm.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clm.Width = 20;
		this.clmName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.clmName.DefaultCellStyle = dataGridViewCellStyle6;
		this.clmName.HeaderText = "Name";
		this.clmName.Name = "clmName";
		this.clmName.ReadOnly = true;
		this.clmName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmCount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 7.8f);
		this.clmCount.DefaultCellStyle = dataGridViewCellStyle7;
		this.clmCount.HeaderText = "Count";
		this.clmCount.Name = "clmCount";
		this.clmCount.ReadOnly = true;
		this.clmCount.Width = 60;
		this.clmPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Gold;
		this.clmPrice.DefaultCellStyle = dataGridViewCellStyle8;
		this.clmPrice.HeaderText = "Price";
		this.clmPrice.Name = "clmPrice";
		this.clmPrice.ReadOnly = true;
		this.clmPrice.Width = 80;
		this.clmn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 7.8f);
		this.clmn.DefaultCellStyle = dataGridViewCellStyle9;
		this.clmn.HeaderText = "n";
		this.clmn.Name = "clmn";
		this.clmn.ReadOnly = true;
		this.clmn.ToolTipText = "How many times to buy item to fill cell";
		this.clmn.Width = 45;
		this.cmdAddFromElements.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdAddFromElements.Image = (System.Drawing.Image)resources.GetObject("cmdAddFromElements.Image");
		this.cmdAddFromElements.Location = new System.Drawing.Point(240, 601);
		this.cmdAddFromElements.Name = "cmdAddFromElements";
		this.cmdAddFromElements.Size = new System.Drawing.Size(24, 24);
		this.cmdAddFromElements.TabIndex = 110;
		this.cmdAddFromElements.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdAddFromElements, "Add items from elements.data");
		this.cmdAddFromElements.UseVisualStyleBackColor = true;
		this.cmdAddFromElements.Click += new System.EventHandler(cmdAddFromElements_Click);
		this.txtCatName.Location = new System.Drawing.Point(31, 83);
		this.txtCatName.MaxLength = 10;
		this.txtCatName.Name = "txtCatName";
		this.txtCatName.Size = new System.Drawing.Size(124, 22);
		this.txtCatName.TabIndex = 112;
		this.txtCatName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCatName.Visible = false;
		this.txtCatName.KeyUp += new System.Windows.Forms.KeyEventHandler(txtCatName_KeyUp);
		this.txtCatName.Leave += new System.EventHandler(txtCatName_Leave);
		this.cmdRefreshItems.Image = (System.Drawing.Image)resources.GetObject("cmdRefreshItems.Image");
		this.cmdRefreshItems.Location = new System.Drawing.Point(5, 70);
		this.cmdRefreshItems.Name = "cmdRefreshItems";
		this.cmdRefreshItems.Size = new System.Drawing.Size(24, 22);
		this.cmdRefreshItems.TabIndex = 111;
		this.cmdRefreshItems.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdRefreshItems, "Refresh items");
		this.cmdRefreshItems.UseVisualStyleBackColor = true;
		this.cmdRefreshItems.Click += new System.EventHandler(cmdRefreshItems_Click);
		this.tblCats.ColumnCount = 10;
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 11.46658f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.267387f));
		this.tblCats.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
		this.tblCats.Controls.Add(this.optFilter, 9, 0);
		this.tblCats.Controls.Add(this.optCat0, 0, 0);
		this.tblCats.Controls.Add(this.optAllSubCats, 8, 1);
		this.tblCats.Controls.Add(this.optSubCat7, 7, 1);
		this.tblCats.Controls.Add(this.optSubCat6, 6, 1);
		this.tblCats.Controls.Add(this.optSubCat5, 5, 1);
		this.tblCats.Controls.Add(this.optSubCat4, 4, 1);
		this.tblCats.Controls.Add(this.optSubCat3, 3, 1);
		this.tblCats.Controls.Add(this.optSubCat2, 2, 1);
		this.tblCats.Controls.Add(this.optSubCat1, 1, 1);
		this.tblCats.Controls.Add(this.optSubCat0, 0, 1);
		this.tblCats.Controls.Add(this.optAllCats, 8, 0);
		this.tblCats.Controls.Add(this.optCat7, 7, 0);
		this.tblCats.Controls.Add(this.optCat6, 6, 0);
		this.tblCats.Controls.Add(this.optCat5, 5, 0);
		this.tblCats.Controls.Add(this.optCat4, 4, 0);
		this.tblCats.Controls.Add(this.optCat3, 3, 0);
		this.tblCats.Controls.Add(this.optCat2, 2, 0);
		this.tblCats.Controls.Add(this.optCat1, 1, 0);
		this.tblCats.Dock = System.Windows.Forms.DockStyle.Top;
		this.tblCats.Location = new System.Drawing.Point(0, 0);
		this.tblCats.Name = "tblCats";
		this.tblCats.RowCount = 2;
		this.tblCats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55f));
		this.tblCats.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45f));
		this.tblCats.Size = new System.Drawing.Size(1169, 65);
		this.tblCats.TabIndex = 76;
		this.optFilter.Appearance = System.Windows.Forms.Appearance.Button;
		this.optFilter.AutoCheck = false;
		this.optFilter.AutoSize = true;
		this.optFilter.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optFilter.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optFilter.Image = (System.Drawing.Image)resources.GetObject("optFilter.Image");
		this.optFilter.Location = new System.Drawing.Point(1120, 3);
		this.optFilter.Name = "optFilter";
		this.tblCats.SetRowSpan(this.optFilter, 2);
		this.optFilter.Size = new System.Drawing.Size(46, 59);
		this.optFilter.TabIndex = 94;
		this.optFilter.TabStop = true;
		this.optFilter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optFilter.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optFilter, "Filter");
		this.optFilter.UseVisualStyleBackColor = true;
		this.optFilter.Click += new System.EventHandler(optFilter_Click);
		this.optCat0.AllowDrop = true;
		this.optCat0.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat0.AutoCheck = false;
		this.optCat0.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat0.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat0.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat0.Image = (System.Drawing.Image)resources.GetObject("optCat0.Image");
		this.optCat0.Location = new System.Drawing.Point(3, 3);
		this.optCat0.Name = "optCat0";
		this.optCat0.Size = new System.Drawing.Size(122, 29);
		this.optCat0.TabIndex = 93;
		this.optCat0.TabStop = true;
		this.optCat0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat0, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat0.UseVisualStyleBackColor = true;
		this.optCat0.Click += new System.EventHandler(optCats_Click);
		this.optCat0.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat0.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat0.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat0.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.contextMenuStrip_Cats.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.contextMenuStrip_Cats.Items.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.mnuRenameCat, this.toolStripMenuItem17, this.mnuRemoveAllSubCatsAndItems });
		this.contextMenuStrip_Cats.Name = "contextMenuStrip_Items";
		this.contextMenuStrip_Cats.Size = new System.Drawing.Size(251, 54);
		this.mnuRenameCat.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuRenameCat.Image = (System.Drawing.Image)resources.GetObject("mnuRenameCat.Image");
		this.mnuRenameCat.Name = "mnuRenameCat";
		this.mnuRenameCat.Size = new System.Drawing.Size(250, 22);
		this.mnuRenameCat.Text = "Rename";
		this.mnuRenameCat.Click += new System.EventHandler(mnuRenameCat_Click);
		this.toolStripMenuItem17.Name = "toolStripMenuItem17";
		this.toolStripMenuItem17.Size = new System.Drawing.Size(247, 6);
		this.mnuRemoveAllSubCatsAndItems.ForeColor = System.Drawing.Color.Black;
		this.mnuRemoveAllSubCatsAndItems.Image = (System.Drawing.Image)resources.GetObject("mnuRemoveAllSubCatsAndItems.Image");
		this.mnuRemoveAllSubCatsAndItems.Name = "mnuRemoveAllSubCatsAndItems";
		this.mnuRemoveAllSubCatsAndItems.Size = new System.Drawing.Size(250, 22);
		this.mnuRemoveAllSubCatsAndItems.Text = "Delete all subcategories and items";
		this.mnuRemoveAllSubCatsAndItems.Click += new System.EventHandler(mnuRemoveAllSubCatsAndItems_Click);
		this.optAllSubCats.Appearance = System.Windows.Forms.Appearance.Button;
		this.optAllSubCats.AutoCheck = false;
		this.optAllSubCats.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optAllSubCats.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optAllSubCats.Image = (System.Drawing.Image)resources.GetObject("optAllSubCats.Image");
		this.optAllSubCats.Location = new System.Drawing.Point(1027, 38);
		this.optAllSubCats.Name = "optAllSubCats";
		this.optAllSubCats.Size = new System.Drawing.Size(87, 24);
		this.optAllSubCats.TabIndex = 92;
		this.optAllSubCats.TabStop = true;
		this.optAllSubCats.Text = "[ All ]";
		this.optAllSubCats.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optAllSubCats.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.optAllSubCats.UseVisualStyleBackColor = true;
		this.optAllSubCats.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat7.AllowDrop = true;
		this.optSubCat7.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat7.AutoCheck = false;
		this.optSubCat7.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat7.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat7.Image = (System.Drawing.Image)resources.GetObject("optSubCat7.Image");
		this.optSubCat7.Location = new System.Drawing.Point(899, 38);
		this.optSubCat7.Name = "optSubCat7";
		this.optSubCat7.Size = new System.Drawing.Size(122, 24);
		this.optSubCat7.TabIndex = 91;
		this.optSubCat7.TabStop = true;
		this.optSubCat7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat7.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat7, "Hold left mouse button to move categories");
		this.optSubCat7.UseVisualStyleBackColor = true;
		this.optSubCat7.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat7.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat7.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat7.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat7.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat7.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.contextMenuStrip_SubCats.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.contextMenuStrip_SubCats.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuRenameSubCat, this.csep1, this.mnuDeleteSubCat, this.mnuRemoveSubCatAndItems });
		this.contextMenuStrip_SubCats.Name = "contextMenuStrip_Items";
		this.contextMenuStrip_SubCats.Size = new System.Drawing.Size(211, 76);
		this.contextMenuStrip_SubCats.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip_SubCats_Opening);
		this.mnuRenameSubCat.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.mnuRenameSubCat.Image = (System.Drawing.Image)resources.GetObject("mnuRenameSubCat.Image");
		this.mnuRenameSubCat.Name = "mnuRenameSubCat";
		this.mnuRenameSubCat.Size = new System.Drawing.Size(210, 22);
		this.mnuRenameSubCat.Text = "Rename";
		this.mnuRenameSubCat.Click += new System.EventHandler(mnuRenameSubCat_Click);
		this.csep1.Name = "csep1";
		this.csep1.Size = new System.Drawing.Size(207, 6);
		this.mnuDeleteSubCat.Image = (System.Drawing.Image)resources.GetObject("mnuDeleteSubCat.Image");
		this.mnuDeleteSubCat.Name = "mnuDeleteSubCat";
		this.mnuDeleteSubCat.Size = new System.Drawing.Size(210, 22);
		this.mnuDeleteSubCat.Text = "Delete only category";
		this.mnuDeleteSubCat.Click += new System.EventHandler(mnuDeleteSubCat_Click);
		this.mnuRemoveSubCatAndItems.ForeColor = System.Drawing.Color.Black;
		this.mnuRemoveSubCatAndItems.Image = (System.Drawing.Image)resources.GetObject("mnuRemoveSubCatAndItems.Image");
		this.mnuRemoveSubCatAndItems.Name = "mnuRemoveSubCatAndItems";
		this.mnuRemoveSubCatAndItems.Size = new System.Drawing.Size(210, 22);
		this.mnuRemoveSubCatAndItems.Text = "Delete category with items";
		this.mnuRemoveSubCatAndItems.Click += new System.EventHandler(mnuRemoveSubCatAndItems_Click);
		this.optSubCat6.AllowDrop = true;
		this.optSubCat6.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat6.AutoCheck = false;
		this.optSubCat6.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat6.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat6.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat6.Image = (System.Drawing.Image)resources.GetObject("optSubCat6.Image");
		this.optSubCat6.Location = new System.Drawing.Point(771, 38);
		this.optSubCat6.Name = "optSubCat6";
		this.optSubCat6.Size = new System.Drawing.Size(122, 24);
		this.optSubCat6.TabIndex = 90;
		this.optSubCat6.TabStop = true;
		this.optSubCat6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat6.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat6, "Hold left mouse button to move categories");
		this.optSubCat6.UseVisualStyleBackColor = true;
		this.optSubCat6.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat6.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat6.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat6.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat6.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat6.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optSubCat5.AllowDrop = true;
		this.optSubCat5.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat5.AutoCheck = false;
		this.optSubCat5.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat5.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat5.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat5.Image = (System.Drawing.Image)resources.GetObject("optSubCat5.Image");
		this.optSubCat5.Location = new System.Drawing.Point(643, 38);
		this.optSubCat5.Name = "optSubCat5";
		this.optSubCat5.Size = new System.Drawing.Size(122, 24);
		this.optSubCat5.TabIndex = 89;
		this.optSubCat5.TabStop = true;
		this.optSubCat5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat5, "Hold left mouse button to move categories");
		this.optSubCat5.UseVisualStyleBackColor = true;
		this.optSubCat5.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat5.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat5.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat5.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat5.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat5.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optSubCat4.AllowDrop = true;
		this.optSubCat4.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat4.AutoCheck = false;
		this.optSubCat4.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat4.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat4.Image = (System.Drawing.Image)resources.GetObject("optSubCat4.Image");
		this.optSubCat4.Location = new System.Drawing.Point(515, 38);
		this.optSubCat4.Name = "optSubCat4";
		this.optSubCat4.Size = new System.Drawing.Size(122, 24);
		this.optSubCat4.TabIndex = 88;
		this.optSubCat4.TabStop = true;
		this.optSubCat4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat4, "Hold left mouse button to move categories");
		this.optSubCat4.UseVisualStyleBackColor = true;
		this.optSubCat4.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat4.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat4.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat4.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat4.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat4.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optSubCat3.AllowDrop = true;
		this.optSubCat3.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat3.AutoCheck = false;
		this.optSubCat3.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat3.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat3.Image = (System.Drawing.Image)resources.GetObject("optSubCat3.Image");
		this.optSubCat3.Location = new System.Drawing.Point(387, 38);
		this.optSubCat3.Name = "optSubCat3";
		this.optSubCat3.Size = new System.Drawing.Size(122, 24);
		this.optSubCat3.TabIndex = 87;
		this.optSubCat3.TabStop = true;
		this.optSubCat3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat3, "Hold left mouse button to move categories");
		this.optSubCat3.UseVisualStyleBackColor = true;
		this.optSubCat3.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat3.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat3.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat3.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat3.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat3.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optSubCat2.AllowDrop = true;
		this.optSubCat2.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat2.AutoCheck = false;
		this.optSubCat2.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat2.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat2.Image = (System.Drawing.Image)resources.GetObject("optSubCat2.Image");
		this.optSubCat2.Location = new System.Drawing.Point(259, 38);
		this.optSubCat2.Name = "optSubCat2";
		this.optSubCat2.Size = new System.Drawing.Size(122, 24);
		this.optSubCat2.TabIndex = 86;
		this.optSubCat2.TabStop = true;
		this.optSubCat2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat2, "Hold left mouse button to move categories");
		this.optSubCat2.UseVisualStyleBackColor = true;
		this.optSubCat2.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat2.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat2.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat2.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat2.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat2.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optSubCat1.AllowDrop = true;
		this.optSubCat1.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat1.AutoCheck = false;
		this.optSubCat1.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat1.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat1.Image = (System.Drawing.Image)resources.GetObject("optSubCat1.Image");
		this.optSubCat1.Location = new System.Drawing.Point(131, 38);
		this.optSubCat1.Name = "optSubCat1";
		this.optSubCat1.Size = new System.Drawing.Size(122, 24);
		this.optSubCat1.TabIndex = 85;
		this.optSubCat1.TabStop = true;
		this.optSubCat1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat1, "Hold left mouse button to move categories");
		this.optSubCat1.UseVisualStyleBackColor = true;
		this.optSubCat1.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat1.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat1.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat1.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat1.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat1.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optSubCat0.AllowDrop = true;
		this.optSubCat0.Appearance = System.Windows.Forms.Appearance.Button;
		this.optSubCat0.AutoCheck = false;
		this.optSubCat0.ContextMenuStrip = this.contextMenuStrip_SubCats;
		this.optSubCat0.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optSubCat0.Font = new System.Drawing.Font("Segoe UI", 8.8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSubCat0.Image = (System.Drawing.Image)resources.GetObject("optSubCat0.Image");
		this.optSubCat0.Location = new System.Drawing.Point(3, 38);
		this.optSubCat0.Name = "optSubCat0";
		this.optSubCat0.Size = new System.Drawing.Size(122, 24);
		this.optSubCat0.TabIndex = 84;
		this.optSubCat0.TabStop = true;
		this.optSubCat0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optSubCat0.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optSubCat0, "Hold left mouse button to move categories");
		this.optSubCat0.UseVisualStyleBackColor = true;
		this.optSubCat0.Click += new System.EventHandler(optSubCats_Click);
		this.optSubCat0.DragDrop += new System.Windows.Forms.DragEventHandler(optSubCats_DragDrop);
		this.optSubCat0.DragEnter += new System.Windows.Forms.DragEventHandler(optSubCats_DragEnter);
		this.optSubCat0.DragOver += new System.Windows.Forms.DragEventHandler(optSubCats_DragOver);
		this.optSubCat0.MouseDown += new System.Windows.Forms.MouseEventHandler(optSubCat_MouseDown);
		this.optSubCat0.MouseMove += new System.Windows.Forms.MouseEventHandler(optSubCats_MouseMove);
		this.optAllCats.Appearance = System.Windows.Forms.Appearance.Button;
		this.optAllCats.AutoCheck = false;
		this.optAllCats.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optAllCats.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optAllCats.Image = (System.Drawing.Image)resources.GetObject("optAllCats.Image");
		this.optAllCats.Location = new System.Drawing.Point(1027, 3);
		this.optAllCats.Name = "optAllCats";
		this.optAllCats.Size = new System.Drawing.Size(87, 29);
		this.optAllCats.TabIndex = 83;
		this.optAllCats.TabStop = true;
		this.optAllCats.Text = "[ All ]";
		this.optAllCats.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optAllCats.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.optAllCats.UseVisualStyleBackColor = true;
		this.optAllCats.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat7.AllowDrop = true;
		this.optCat7.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat7.AutoCheck = false;
		this.optCat7.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat7.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat7.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat7.Image = (System.Drawing.Image)resources.GetObject("optCat7.Image");
		this.optCat7.Location = new System.Drawing.Point(899, 3);
		this.optCat7.Name = "optCat7";
		this.optCat7.Size = new System.Drawing.Size(122, 29);
		this.optCat7.TabIndex = 82;
		this.optCat7.TabStop = true;
		this.optCat7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat7.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat7, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat7.UseVisualStyleBackColor = true;
		this.optCat7.Click += new System.EventHandler(optCats_Click);
		this.optCat7.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat7.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat7.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat7.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.optCat6.AllowDrop = true;
		this.optCat6.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat6.AutoCheck = false;
		this.optCat6.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat6.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat6.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat6.Image = (System.Drawing.Image)resources.GetObject("optCat6.Image");
		this.optCat6.Location = new System.Drawing.Point(771, 3);
		this.optCat6.Name = "optCat6";
		this.optCat6.Size = new System.Drawing.Size(122, 29);
		this.optCat6.TabIndex = 81;
		this.optCat6.TabStop = true;
		this.optCat6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat6.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat6, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat6.UseVisualStyleBackColor = true;
		this.optCat6.Click += new System.EventHandler(optCats_Click);
		this.optCat6.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat6.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat6.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat6.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.optCat5.AllowDrop = true;
		this.optCat5.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat5.AutoCheck = false;
		this.optCat5.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat5.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat5.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat5.Image = (System.Drawing.Image)resources.GetObject("optCat5.Image");
		this.optCat5.Location = new System.Drawing.Point(643, 3);
		this.optCat5.Name = "optCat5";
		this.optCat5.Size = new System.Drawing.Size(122, 29);
		this.optCat5.TabIndex = 80;
		this.optCat5.TabStop = true;
		this.optCat5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat5.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat5, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat5.UseVisualStyleBackColor = true;
		this.optCat5.Click += new System.EventHandler(optCats_Click);
		this.optCat5.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat5.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat5.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat5.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.optCat4.AllowDrop = true;
		this.optCat4.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat4.AutoCheck = false;
		this.optCat4.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat4.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat4.Image = (System.Drawing.Image)resources.GetObject("optCat4.Image");
		this.optCat4.Location = new System.Drawing.Point(515, 3);
		this.optCat4.Name = "optCat4";
		this.optCat4.Size = new System.Drawing.Size(122, 29);
		this.optCat4.TabIndex = 79;
		this.optCat4.TabStop = true;
		this.optCat4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat4.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat4, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat4.UseVisualStyleBackColor = true;
		this.optCat4.Click += new System.EventHandler(optCats_Click);
		this.optCat4.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat4.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat4.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat4.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.optCat3.AllowDrop = true;
		this.optCat3.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat3.AutoCheck = false;
		this.optCat3.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat3.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat3.Image = (System.Drawing.Image)resources.GetObject("optCat3.Image");
		this.optCat3.Location = new System.Drawing.Point(387, 3);
		this.optCat3.Name = "optCat3";
		this.optCat3.Size = new System.Drawing.Size(122, 29);
		this.optCat3.TabIndex = 78;
		this.optCat3.TabStop = true;
		this.optCat3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat3, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat3.UseVisualStyleBackColor = true;
		this.optCat3.Click += new System.EventHandler(optCats_Click);
		this.optCat3.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat3.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat3.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat3.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.optCat2.AllowDrop = true;
		this.optCat2.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat2.AutoCheck = false;
		this.optCat2.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat2.Image = (System.Drawing.Image)resources.GetObject("optCat2.Image");
		this.optCat2.Location = new System.Drawing.Point(259, 3);
		this.optCat2.Name = "optCat2";
		this.optCat2.Size = new System.Drawing.Size(122, 29);
		this.optCat2.TabIndex = 77;
		this.optCat2.TabStop = true;
		this.optCat2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat2, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat2.UseVisualStyleBackColor = true;
		this.optCat2.Click += new System.EventHandler(optCats_Click);
		this.optCat2.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat2.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat2.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat2.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.optCat1.AllowDrop = true;
		this.optCat1.Appearance = System.Windows.Forms.Appearance.Button;
		this.optCat1.AutoCheck = false;
		this.optCat1.ContextMenuStrip = this.contextMenuStrip_Cats;
		this.optCat1.Dock = System.Windows.Forms.DockStyle.Fill;
		this.optCat1.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optCat1.Image = (System.Drawing.Image)resources.GetObject("optCat1.Image");
		this.optCat1.Location = new System.Drawing.Point(131, 3);
		this.optCat1.Name = "optCat1";
		this.optCat1.Size = new System.Drawing.Size(122, 29);
		this.optCat1.TabIndex = 76;
		this.optCat1.TabStop = true;
		this.optCat1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.optCat1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.optCat1, "Click 2 times to rename category\r\nClick right mouse button to show context menu");
		this.optCat1.UseVisualStyleBackColor = true;
		this.optCat1.Click += new System.EventHandler(optCats_Click);
		this.optCat1.DragDrop += new System.Windows.Forms.DragEventHandler(optCat_DragDrop);
		this.optCat1.DragEnter += new System.Windows.Forms.DragEventHandler(optCat_DragEnter);
		this.optCat1.MouseDown += new System.Windows.Forms.MouseEventHandler(optCat_MouseDown);
		this.optCat1.MouseMove += new System.Windows.Forms.MouseEventHandler(optCat_MouseMove);
		this.grpData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpData.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.grpData.Controls.Add(this.tabControl1);
		this.grpData.Controls.Add(this.grpGoods);
		this.grpData.Controls.Add(this.sIconPath);
		this.grpData.Controls.Add(this.lblIcon);
		this.grpData.Controls.Add(this.ShopItemIcon);
		this.grpData.Controls.Add(this.sName);
		this.grpData.Controls.Add(this.IsHide);
		this.grpData.Location = new System.Drawing.Point(513, 60);
		this.grpData.Name = "grpData";
		this.grpData.Size = new System.Drawing.Size(653, 688);
		this.grpData.TabIndex = 73;
		this.grpData.TabStop = false;
		this.tabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabControl1.Controls.Add(this.tabPage1);
		this.tabControl1.Controls.Add(this.tabPage2);
		this.tabControl1.Location = new System.Drawing.Point(0, 174);
		this.tabControl1.Name = "tabControl1";
		this.tabControl1.SelectedIndex = 0;
		this.tabControl1.Size = new System.Drawing.Size(651, 490);
		this.tabControl1.TabIndex = 113;
		this.tabPage1.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.tabPage1.Controls.Add(this.grpAdvanced);
		this.tabPage1.Controls.Add(this.grpCat);
		this.tabPage1.Controls.Add(this.grpDescription);
		this.tabPage1.Controls.Add(this.grpParamsInElements);
		this.tabPage1.Controls.Add(this.grpOwnerNPCs);
		this.tabPage1.Location = new System.Drawing.Point(4, 22);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage1.Size = new System.Drawing.Size(643, 464);
		this.tabPage1.TabIndex = 0;
		this.tabPage1.Text = "Tab I";
		this.grpAdvanced.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpAdvanced.Controls.Add(this.lblOccupationText);
		this.grpAdvanced.Controls.Add(this.lblOccupation);
		this.grpAdvanced.Controls.Add(this.Occupation);
		this.grpAdvanced.Controls.Add(this.textBox1);
		this.grpAdvanced.Controls.Add(this.BuyTimesLimitMode);
		this.grpAdvanced.Controls.Add(this.BuyTimesLimit);
		this.grpAdvanced.Controls.Add(this.lblBuyTimesLimit);
		this.grpAdvanced.Controls.Add(this.MinVipLevel);
		this.grpAdvanced.Controls.Add(this.Flags);
		this.grpAdvanced.Controls.Add(this.Day);
		this.grpAdvanced.Controls.Add(this.label5);
		this.grpAdvanced.Controls.Add(this.ControlType);
		this.grpAdvanced.Controls.Add(this.label3);
		this.grpAdvanced.Controls.Add(this.lblSellEnd);
		this.grpAdvanced.Controls.Add(this.ExpireDate);
		this.grpAdvanced.Controls.Add(this.StartDate);
		this.grpAdvanced.Controls.Add(this.lblSellStart);
		this.grpAdvanced.Controls.Add(this.label4);
		this.grpAdvanced.Controls.Add(this.lblMinVipLevel);
		this.grpAdvanced.Location = new System.Drawing.Point(2, 270);
		this.grpAdvanced.Name = "grpAdvanced";
		this.grpAdvanced.Size = new System.Drawing.Size(640, 129);
		this.grpAdvanced.TabIndex = 118;
		this.grpAdvanced.TabStop = false;
		this.grpAdvanced.Text = "Advanced";
		this.lblOccupationText.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this.lblOccupationText.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.lblOccupationText.Location = new System.Drawing.Point(167, 101);
		this.lblOccupationText.Name = "lblOccupationText";
		this.lblOccupationText.ReadOnly = true;
		this.lblOccupationText.Size = new System.Drawing.Size(142, 22);
		this.lblOccupationText.TabIndex = 162;
		this.lblOccupationText.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblOccupationText.DoubleClick += new System.EventHandler(lblOccupationText_DoubleClick);
		this.lblOccupation.Location = new System.Drawing.Point(2, 103);
		this.lblOccupation.Name = "lblOccupation";
		this.lblOccupation.Size = new System.Drawing.Size(165, 16);
		this.lblOccupation.TabIndex = 157;
		this.lblOccupation.Text = "Available for classes:";
		this.lblOccupation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Occupation.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this.Occupation.Enabled = false;
		this.Occupation.ForeColor = System.Drawing.Color.Black;
		this.Occupation.Location = new System.Drawing.Point(315, 102);
		this.Occupation.Maximum = new decimal(new int[4] { 20, 0, 0, 0 });
		this.Occupation.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this.Occupation.Name = "Occupation";
		this.Occupation.Size = new System.Drawing.Size(38, 22);
		this.Occupation.TabIndex = 156;
		this.Occupation.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Occupation.ThousandsSeparator = true;
		this.Occupation.Value = new decimal(new int[4] { 10, 0, 0, 0 });
		this.Occupation.ValueChanged += new System.EventHandler(Occupation_ValueChanged);
		this.Occupation.DoubleClick += new System.EventHandler(Occupation_DoubleClick);
		this.textBox1.Enabled = false;
		this.textBox1.Location = new System.Drawing.Point(359, 73);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(276, 22);
		this.textBox1.TabIndex = 155;
		this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.BuyTimesLimitMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BuyTimesLimitMode.FormattingEnabled = true;
		this.BuyTimesLimitMode.Items.AddRange(new object[2] { "Client", "Server" });
		this.BuyTimesLimitMode.Location = new System.Drawing.Point(252, 74);
		this.BuyTimesLimitMode.Name = "BuyTimesLimitMode";
		this.BuyTimesLimitMode.Size = new System.Drawing.Size(101, 21);
		this.BuyTimesLimitMode.TabIndex = 154;
		this.BuyTimesLimitMode.SelectedIndexChanged += new System.EventHandler(BuyTimesLimitMode_SelectedIndexChanged);
		this.BuyTimesLimit.BackColor = System.Drawing.SystemColors.Window;
		this.BuyTimesLimit.Enabled = false;
		this.BuyTimesLimit.ForeColor = System.Drawing.Color.Black;
		this.BuyTimesLimit.Location = new System.Drawing.Point(167, 73);
		this.BuyTimesLimit.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.BuyTimesLimit.Name = "BuyTimesLimit";
		this.BuyTimesLimit.Size = new System.Drawing.Size(79, 22);
		this.BuyTimesLimit.TabIndex = 151;
		this.BuyTimesLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.BuyTimesLimit.ThousandsSeparator = true;
		this.BuyTimesLimit.ValueChanged += new System.EventHandler(BuyTimesLimit_ValueChanged);
		this.lblBuyTimesLimit.Enabled = false;
		this.lblBuyTimesLimit.Location = new System.Drawing.Point(2, 75);
		this.lblBuyTimesLimit.Name = "lblBuyTimesLimit";
		this.lblBuyTimesLimit.Size = new System.Drawing.Size(165, 16);
		this.lblBuyTimesLimit.TabIndex = 150;
		this.lblBuyTimesLimit.Text = "Limit by amount of purchases:";
		this.lblBuyTimesLimit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.MinVipLevel.BackColor = System.Drawing.SystemColors.Window;
		this.MinVipLevel.Enabled = false;
		this.MinVipLevel.ForeColor = System.Drawing.Color.Black;
		this.MinVipLevel.Location = new System.Drawing.Point(448, 48);
		this.MinVipLevel.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.MinVipLevel.Name = "MinVipLevel";
		this.MinVipLevel.Size = new System.Drawing.Size(94, 22);
		this.MinVipLevel.TabIndex = 149;
		this.MinVipLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.MinVipLevel.ThousandsSeparator = true;
		this.MinVipLevel.ValueChanged += new System.EventHandler(MinVipLevel_ValueChanged);
		this.Flags.BackColor = System.Drawing.SystemColors.Window;
		this.Flags.ForeColor = System.Drawing.Color.Black;
		this.Flags.Location = new System.Drawing.Point(590, 18);
		this.Flags.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		this.Flags.Name = "Flags";
		this.Flags.Size = new System.Drawing.Size(45, 22);
		this.Flags.TabIndex = 147;
		this.Flags.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Flags.ThousandsSeparator = true;
		this.Flags.ValueChanged += new System.EventHandler(Flags_ValueChanged);
		this.Day.BackColor = System.Drawing.SystemColors.Window;
		this.Day.ForeColor = System.Drawing.Color.Black;
		this.Day.Location = new System.Drawing.Point(590, 46);
		this.Day.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.Day.Name = "Day";
		this.Day.Size = new System.Drawing.Size(45, 22);
		this.Day.TabIndex = 145;
		this.Day.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Day.ThousandsSeparator = true;
		this.Day.ValueChanged += new System.EventHandler(Day_ValueChanged);
		this.label5.Location = new System.Drawing.Point(544, 48);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(45, 16);
		this.label5.TabIndex = 144;
		this.label5.Text = "Day:";
		this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ControlType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ControlType.FormattingEnabled = true;
		this.ControlType.Items.AddRange(new object[2] { "Client", "Server" });
		this.ControlType.Location = new System.Drawing.Point(448, 18);
		this.ControlType.Name = "ControlType";
		this.ControlType.Size = new System.Drawing.Size(94, 21);
		this.ControlType.TabIndex = 143;
		this.ControlType.SelectedIndexChanged += new System.EventHandler(ControlType_SelectedIndexChanged);
		this.label3.Location = new System.Drawing.Point(379, 21);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(68, 16);
		this.label3.TabIndex = 142;
		this.label3.Text = "Control:";
		this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblSellEnd.Location = new System.Drawing.Point(6, 48);
		this.lblSellEnd.Name = "lblSellEnd";
		this.lblSellEnd.Size = new System.Drawing.Size(112, 16);
		this.lblSellEnd.TabIndex = 140;
		this.lblSellEnd.Text = "Sell end date:";
		this.lblSellEnd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ExpireDate.Location = new System.Drawing.Point(124, 46);
		this.ExpireDate.MaxDate = new System.DateTime(2110, 12, 31, 0, 0, 0, 0);
		this.ExpireDate.MinDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.ExpireDate.Name = "ExpireDate";
		this.ExpireDate.Size = new System.Drawing.Size(229, 22);
		this.ExpireDate.TabIndex = 139;
		this.ExpireDate.Value = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.ExpireDate.ValueChanged += new System.EventHandler(ExpireDate_ValueChanged);
		this.StartDate.Location = new System.Drawing.Point(124, 18);
		this.StartDate.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.StartDate.MinDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.StartDate.Name = "StartDate";
		this.StartDate.Size = new System.Drawing.Size(229, 22);
		this.StartDate.TabIndex = 138;
		this.StartDate.Value = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.StartDate.ValueChanged += new System.EventHandler(StartDate_ValueChanged);
		this.lblSellStart.Location = new System.Drawing.Point(8, 20);
		this.lblSellStart.Name = "lblSellStart";
		this.lblSellStart.Size = new System.Drawing.Size(110, 16);
		this.lblSellStart.TabIndex = 137;
		this.lblSellStart.Text = "Sell start date:";
		this.lblSellStart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.label4.Location = new System.Drawing.Point(541, 20);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(48, 16);
		this.label4.TabIndex = 146;
		this.label4.Text = "Flags:";
		this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblMinVipLevel.Enabled = false;
		this.lblMinVipLevel.Location = new System.Drawing.Point(350, 48);
		this.lblMinVipLevel.Name = "lblMinVipLevel";
		this.lblMinVipLevel.Size = new System.Drawing.Size(96, 16);
		this.lblMinVipLevel.TabIndex = 148;
		this.lblMinVipLevel.Text = "Min. VIP points:";
		this.lblMinVipLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpCat.Controls.Add(this.cmdGoToItemCat);
		this.grpCat.Controls.Add(this.cmdChangeCat);
		this.grpCat.Controls.Add(this.txtCat);
		this.grpCat.Location = new System.Drawing.Point(1, 3);
		this.grpCat.Name = "grpCat";
		this.grpCat.Size = new System.Drawing.Size(640, 51);
		this.grpCat.TabIndex = 120;
		this.grpCat.TabStop = false;
		this.grpCat.Text = "Category";
		this.cmdGoToItemCat.Image = (System.Drawing.Image)resources.GetObject("cmdGoToItemCat.Image");
		this.cmdGoToItemCat.Location = new System.Drawing.Point(432, 18);
		this.cmdGoToItemCat.Name = "cmdGoToItemCat";
		this.cmdGoToItemCat.Size = new System.Drawing.Size(24, 24);
		this.cmdGoToItemCat.TabIndex = 144;
		this.cmdGoToItemCat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdGoToItemCat, "Go to this category");
		this.cmdGoToItemCat.UseVisualStyleBackColor = true;
		this.cmdGoToItemCat.Click += new System.EventHandler(cmdGoToItemCat_Click);
		this.cmdChangeCat.Image = (System.Drawing.Image)resources.GetObject("cmdChangeCat.Image");
		this.cmdChangeCat.Location = new System.Drawing.Point(458, 18);
		this.cmdChangeCat.Name = "cmdChangeCat";
		this.cmdChangeCat.Size = new System.Drawing.Size(177, 24);
		this.cmdChangeCat.TabIndex = 143;
		this.cmdChangeCat.Text = "Change category";
		this.cmdChangeCat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdChangeCat.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdChangeCat.UseVisualStyleBackColor = true;
		this.cmdChangeCat.Click += new System.EventHandler(cmdChangeCat_Click);
		this.txtCat.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this.txtCat.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.txtCat.Location = new System.Drawing.Point(9, 19);
		this.txtCat.Name = "txtCat";
		this.txtCat.ReadOnly = true;
		this.txtCat.Size = new System.Drawing.Size(421, 22);
		this.txtCat.TabIndex = 0;
		this.txtCat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCat.DoubleClick += new System.EventHandler(txtCat_DoubleClick);
		this.grpDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpDescription.Controls.Add(this.cmdselectlast);
		this.grpDescription.Controls.Add(this.dgwItems2);
		this.grpDescription.Controls.Add(this.cmdPasteColorTag);
		this.grpDescription.Controls.Add(this.sDescription);
		this.grpDescription.Location = new System.Drawing.Point(1, 60);
		this.grpDescription.Name = "grpDescription";
		this.grpDescription.Size = new System.Drawing.Size(430, 207);
		this.grpDescription.TabIndex = 117;
		this.grpDescription.TabStop = false;
		this.grpDescription.Text = "Description";
		this.cmdselectlast.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdselectlast.AutoSize = true;
		this.cmdselectlast.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdselectlast.Image = (System.Drawing.Image)resources.GetObject("cmdselectlast.Image");
		this.cmdselectlast.Location = new System.Drawing.Point(51, 45);
		this.cmdselectlast.Name = "cmdselectlast";
		this.cmdselectlast.Size = new System.Drawing.Size(24, 24);
		this.cmdselectlast.TabIndex = 111;
		this.cmdselectlast.TabStop = false;
		this.cmdselectlast.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.cmdselectlast.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdselectlast.UseVisualStyleBackColor = true;
		this.cmdselectlast.Visible = false;
		this.dgwItems2.AllowDrop = true;
		this.dgwItems2.AllowUserToAddRows = false;
		this.dgwItems2.AllowUserToDeleteRows = false;
		this.dgwItems2.BackgroundColor = System.Drawing.Color.FromArgb(64, 64, 64);
		this.dgwItems2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwItems2.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwItems2.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwItems2.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwItems2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwItems2.Columns.AddRange(this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewImageColumn1, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn5);
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle10.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems2.DefaultCellStyle = dataGridViewCellStyle10;
		this.dgwItems2.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		this.dgwItems2.GridColor = System.Drawing.Color.Silver;
		this.dgwItems2.Location = new System.Drawing.Point(18, 47);
		this.dgwItems2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwItems2.Name = "dgwItems2";
		this.dgwItems2.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems2.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
		this.dgwItems2.RowHeadersVisible = false;
		this.dgwItems2.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.dgwItems2.RowsDefaultCellStyle = dataGridViewCellStyle12;
		this.dgwItems2.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwItems2.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwItems2.ShowCellToolTips = false;
		this.dgwItems2.Size = new System.Drawing.Size(24, 22);
		this.dgwItems2.TabIndex = 112;
		this.dgwItems2.Visible = false;
		this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Silver;
		this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle13;
		this.dataGridViewTextBoxColumn1.Frozen = true;
		this.dataGridViewTextBoxColumn1.HeaderText = "#";
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.dataGridViewTextBoxColumn1.ReadOnly = true;
		this.dataGridViewTextBoxColumn1.Width = 40;
		this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle14;
		this.dataGridViewTextBoxColumn2.Frozen = true;
		this.dataGridViewTextBoxColumn2.HeaderText = "ID";
		this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		this.dataGridViewTextBoxColumn2.ReadOnly = true;
		this.dataGridViewTextBoxColumn2.Width = 60;
		this.dataGridViewImageColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.dataGridViewImageColumn1.Frozen = true;
		this.dataGridViewImageColumn1.HeaderText = "";
		this.dataGridViewImageColumn1.Name = "dataGridViewImageColumn1";
		this.dataGridViewImageColumn1.ReadOnly = true;
		this.dataGridViewImageColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridViewImageColumn1.Width = 20;
		this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle15;
		this.dataGridViewTextBoxColumn3.HeaderText = "Name";
		this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
		this.dataGridViewTextBoxColumn3.ReadOnly = true;
		this.dataGridViewTextBoxColumn3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		dataGridViewCellStyle16.ForeColor = System.Drawing.Color.Gold;
		this.dataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle16;
		this.dataGridViewTextBoxColumn4.HeaderText = "Price";
		this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		this.dataGridViewTextBoxColumn4.ReadOnly = true;
		this.dataGridViewTextBoxColumn4.Width = 80;
		this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 7.8f);
		this.dataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle17;
		this.dataGridViewTextBoxColumn5.HeaderText = "n";
		this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
		this.dataGridViewTextBoxColumn5.ReadOnly = true;
		this.dataGridViewTextBoxColumn5.ToolTipText = "How many times to buy the item in one inventory cell";
		this.dataGridViewTextBoxColumn5.Width = 45;
		this.cmdPasteColorTag.Dock = System.Windows.Forms.DockStyle.Top;
		this.cmdPasteColorTag.Image = (System.Drawing.Image)resources.GetObject("cmdPasteColorTag.Image");
		this.cmdPasteColorTag.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdPasteColorTag.Location = new System.Drawing.Point(3, 18);
		this.cmdPasteColorTag.Name = "cmdPasteColorTag";
		this.cmdPasteColorTag.Size = new System.Drawing.Size(424, 23);
		this.cmdPasteColorTag.TabIndex = 108;
		this.cmdPasteColorTag.Text = "Insert color tag";
		this.cmdPasteColorTag.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdPasteColorTag.UseVisualStyleBackColor = true;
		this.cmdPasteColorTag.Click += new System.EventHandler(cmdPasteColorTag_Click);
		this.sDescription.AcceptsReturn = true;
		this.sDescription.AcceptsTab = true;
		this.sDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.sDescription.BackColor = System.Drawing.SystemColors.Window;
		this.sDescription.Location = new System.Drawing.Point(6, 45);
		this.sDescription.Multiline = true;
		this.sDescription.Name = "sDescription";
		this.sDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.sDescription.Size = new System.Drawing.Size(421, 159);
		this.sDescription.TabIndex = 106;
		this.sDescription.TextChanged += new System.EventHandler(sDescription_TextChanged);
		this.sDescription.KeyDown += new System.Windows.Forms.KeyEventHandler(sDescription_KeyDown);
		this.sDescription.MouseLeave += new System.EventHandler(sDescription_MouseLeave);
		this.sDescription.MouseMove += new System.Windows.Forms.MouseEventHandler(sDescription_MouseMove);
		this.grpParamsInElements.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpParamsInElements.Controls.Add(this.lblSellPriceTotal);
		this.grpParamsInElements.Controls.Add(this.lblBuyPriceTotal);
		this.grpParamsInElements.Controls.Add(this.cmdGoToItem);
		this.grpParamsInElements.Controls.Add(this.PileNumMax);
		this.grpParamsInElements.Controls.Add(this.lblPileNumMax);
		this.grpParamsInElements.Controls.Add(this.BuyPrice);
		this.grpParamsInElements.Controls.Add(this.lblBuyPrice);
		this.grpParamsInElements.Controls.Add(this.SellPrice);
		this.grpParamsInElements.Controls.Add(this.lblSellPrice);
		this.grpParamsInElements.Location = new System.Drawing.Point(1, 407);
		this.grpParamsInElements.Name = "grpParamsInElements";
		this.grpParamsInElements.Size = new System.Drawing.Size(641, 56);
		this.grpParamsInElements.TabIndex = 121;
		this.grpParamsInElements.TabStop = false;
		this.grpParamsInElements.Text = "Values in elements.data";
		this.lblSellPriceTotal.Location = new System.Drawing.Point(235, 11);
		this.lblSellPriceTotal.Name = "lblSellPriceTotal";
		this.lblSellPriceTotal.Size = new System.Drawing.Size(170, 16);
		this.lblSellPriceTotal.TabIndex = 126;
		this.lblSellPriceTotal.Text = "...";
		this.lblSellPriceTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblBuyPriceTotal.Location = new System.Drawing.Point(425, 11);
		this.lblBuyPriceTotal.Name = "lblBuyPriceTotal";
		this.lblBuyPriceTotal.Size = new System.Drawing.Size(165, 16);
		this.lblBuyPriceTotal.TabIndex = 125;
		this.lblBuyPriceTotal.Text = "...";
		this.lblBuyPriceTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.cmdGoToItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdGoToItem.Image = (System.Drawing.Image)resources.GetObject("cmdGoToItem.Image");
		this.cmdGoToItem.Location = new System.Drawing.Point(591, 13);
		this.cmdGoToItem.Name = "cmdGoToItem";
		this.cmdGoToItem.Size = new System.Drawing.Size(43, 39);
		this.cmdGoToItem.TabIndex = 109;
		this.cmdGoToItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdGoToItem, "Go to selected items in elements.data editor");
		this.cmdGoToItem.UseVisualStyleBackColor = true;
		this.cmdGoToItem.Click += new System.EventHandler(cmdGoToItem_Click);
		this.PileNumMax.BackColor = System.Drawing.SystemColors.Window;
		this.PileNumMax.ForeColor = System.Drawing.Color.Black;
		this.PileNumMax.Location = new System.Drawing.Point(137, 24);
		this.PileNumMax.Maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.PileNumMax.Name = "PileNumMax";
		this.PileNumMax.Size = new System.Drawing.Size(82, 22);
		this.PileNumMax.TabIndex = 124;
		this.PileNumMax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PileNumMax.ThousandsSeparator = true;
		this.PileNumMax.ValueChanged += new System.EventHandler(PileNumMax_ValueChanged);
		this.lblPileNumMax.Location = new System.Drawing.Point(3, 26);
		this.lblPileNumMax.Name = "lblPileNumMax";
		this.lblPileNumMax.Size = new System.Drawing.Size(135, 16);
		this.lblPileNumMax.TabIndex = 123;
		this.lblPileNumMax.Text = "Amount in cell:";
		this.lblPileNumMax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.BuyPrice.BackColor = System.Drawing.SystemColors.Window;
		this.BuyPrice.ForeColor = System.Drawing.Color.Black;
		this.BuyPrice.Location = new System.Drawing.Point(508, 29);
		this.BuyPrice.Maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.BuyPrice.Name = "BuyPrice";
		this.BuyPrice.Size = new System.Drawing.Size(82, 22);
		this.BuyPrice.TabIndex = 122;
		this.BuyPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.BuyPrice.ThousandsSeparator = true;
		this.BuyPrice.ValueChanged += new System.EventHandler(BuyPrice_ValueChanged);
		this.lblBuyPrice.Location = new System.Drawing.Point(408, 31);
		this.lblBuyPrice.Name = "lblBuyPrice";
		this.lblBuyPrice.Size = new System.Drawing.Size(99, 16);
		this.lblBuyPrice.TabIndex = 121;
		this.lblBuyPrice.Text = "Buy price:";
		this.lblBuyPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.SellPrice.BackColor = System.Drawing.SystemColors.Window;
		this.SellPrice.ForeColor = System.Drawing.Color.Black;
		this.SellPrice.Location = new System.Drawing.Point(323, 30);
		this.SellPrice.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.SellPrice.Name = "SellPrice";
		this.SellPrice.Size = new System.Drawing.Size(82, 22);
		this.SellPrice.TabIndex = 120;
		this.SellPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.SellPrice.ThousandsSeparator = true;
		this.SellPrice.ValueChanged += new System.EventHandler(SellPrice_ValueChanged);
		this.lblSellPrice.Location = new System.Drawing.Point(224, 32);
		this.lblSellPrice.Name = "lblSellPrice";
		this.lblSellPrice.Size = new System.Drawing.Size(97, 16);
		this.lblSellPrice.TabIndex = 119;
		this.lblSellPrice.Text = "Sell price:";
		this.lblSellPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpOwnerNPCs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpOwnerNPCs.Controls.Add(this.dgvOwnerNPCs);
		this.grpOwnerNPCs.Location = new System.Drawing.Point(437, 60);
		this.grpOwnerNPCs.Name = "grpOwnerNPCs";
		this.grpOwnerNPCs.Size = new System.Drawing.Size(205, 207);
		this.grpOwnerNPCs.TabIndex = 123;
		this.grpOwnerNPCs.TabStop = false;
		this.grpOwnerNPCs.Text = "Activating NPCs";
		this.dgvOwnerNPCs.AllowDrop = true;
		this.dgvOwnerNPCs.AllowUserToAddRows = false;
		this.dgvOwnerNPCs.AllowUserToDeleteRows = false;
		this.dgvOwnerNPCs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.dgvOwnerNPCs.BackgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgvOwnerNPCs.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgvOwnerNPCs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgvOwnerNPCs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvOwnerNPCs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvOwnerNPCs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvOwnerNPCs.ColumnHeadersVisible = false;
		this.dgvOwnerNPCs.Columns.AddRange(this.clmNpcID, this.clmNpcName);
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle18.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle18.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvOwnerNPCs.DefaultCellStyle = dataGridViewCellStyle18;
		this.dgvOwnerNPCs.GridColor = System.Drawing.Color.Silver;
		this.dgvOwnerNPCs.Location = new System.Drawing.Point(3, 18);
		this.dgvOwnerNPCs.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvOwnerNPCs.MultiSelect = false;
		this.dgvOwnerNPCs.Name = "dgvOwnerNPCs";
		this.dgvOwnerNPCs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle19.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvOwnerNPCs.RowHeadersDefaultCellStyle = dataGridViewCellStyle19;
		this.dgvOwnerNPCs.RowHeadersVisible = false;
		this.dgvOwnerNPCs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		dataGridViewCellStyle20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.dgvOwnerNPCs.RowsDefaultCellStyle = dataGridViewCellStyle20;
		this.dgvOwnerNPCs.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 7.25f);
		this.dgvOwnerNPCs.RowTemplate.Height = 20;
		this.dgvOwnerNPCs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvOwnerNPCs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvOwnerNPCs.ShowCellToolTips = false;
		this.dgvOwnerNPCs.Size = new System.Drawing.Size(199, 186);
		this.dgvOwnerNPCs.TabIndex = 1;
		this.toolTip.SetToolTip(this.dgvOwnerNPCs, "Hidden shop in NPCs\r\nDouble click - Change\r\nPress Delete - Delete");
		this.dgvOwnerNPCs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvOwnerNPCs_CellDoubleClick);
		this.dgvOwnerNPCs.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgvOwnerNPCs_CellValueChanged);
		this.dgvOwnerNPCs.KeyPress += new System.Windows.Forms.KeyPressEventHandler(dgvOwnerNPCs_KeyPress);
		this.dgvOwnerNPCs.KeyUp += new System.Windows.Forms.KeyEventHandler(dgvOwnerNPCs_KeyUp);
		this.clmNpcID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle21.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.clmNpcID.DefaultCellStyle = dataGridViewCellStyle21;
		this.clmNpcID.Frozen = true;
		this.clmNpcID.HeaderText = "ID";
		this.clmNpcID.Name = "clmNpcID";
		this.clmNpcID.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clmNpcID.Width = 50;
		this.clmNpcName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle22.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.clmNpcName.DefaultCellStyle = dataGridViewCellStyle22;
		this.clmNpcName.HeaderText = "Name";
		this.clmNpcName.Name = "clmNpcName";
		this.clmNpcName.ReadOnly = true;
		this.clmNpcName.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.tabPage2.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.tabPage2.Controls.Add(this.groupBox3);
		this.tabPage2.Controls.Add(this.groupBox2);
		this.tabPage2.Controls.Add(this.grpGift);
		this.tabPage2.Controls.Add(this.groupBox1);
		this.tabPage2.Location = new System.Drawing.Point(4, 22);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new System.Drawing.Size(643, 464);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "Tab II";
		this.groupBox3.Controls.Add(this.reserved6);
		this.groupBox3.Controls.Add(this.label9);
		this.groupBox3.Controls.Add(this.add_trade_time);
		this.groupBox3.Controls.Add(this.label10);
		this.groupBox3.Controls.Add(this.reserved5);
		this.groupBox3.Controls.Add(this.label11);
		this.groupBox3.Controls.Add(this.special_server_forbid);
		this.groupBox3.Controls.Add(this.label12);
		this.groupBox3.Location = new System.Drawing.Point(1, 148);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(371, 82);
		this.groupBox3.TabIndex = 154;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "1.8.6";
		this.reserved6.BackColor = System.Drawing.SystemColors.Window;
		this.reserved6.ForeColor = System.Drawing.Color.Black;
		this.reserved6.Location = new System.Drawing.Point(271, 42);
		this.reserved6.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.reserved6.Name = "reserved6";
		this.reserved6.Size = new System.Drawing.Size(79, 22);
		this.reserved6.TabIndex = 153;
		this.reserved6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.reserved6.ThousandsSeparator = true;
		this.reserved6.ValueChanged += new System.EventHandler(reserved6_ValueChanged);
		this.label9.Location = new System.Drawing.Point(274, 23);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(67, 16);
		this.label9.TabIndex = 152;
		this.label9.Text = "Reserved6:";
		this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.add_trade_time.BackColor = System.Drawing.SystemColors.Window;
		this.add_trade_time.ForeColor = System.Drawing.Color.Black;
		this.add_trade_time.Location = new System.Drawing.Point(186, 42);
		this.add_trade_time.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.add_trade_time.Name = "add_trade_time";
		this.add_trade_time.Size = new System.Drawing.Size(79, 22);
		this.add_trade_time.TabIndex = 151;
		this.add_trade_time.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.add_trade_time.ThousandsSeparator = true;
		this.add_trade_time.ValueChanged += new System.EventHandler(add_trade_time_ValueChanged);
		this.label10.Location = new System.Drawing.Point(177, 23);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(95, 16);
		this.label10.TabIndex = 150;
		this.label10.Text = "add_trade_time:";
		this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.reserved5.BackColor = System.Drawing.SystemColors.Window;
		this.reserved5.ForeColor = System.Drawing.Color.Black;
		this.reserved5.Location = new System.Drawing.Point(99, 42);
		this.reserved5.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.reserved5.Name = "reserved5";
		this.reserved5.Size = new System.Drawing.Size(79, 22);
		this.reserved5.TabIndex = 149;
		this.reserved5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.reserved5.ThousandsSeparator = true;
		this.reserved5.ValueChanged += new System.EventHandler(reserved5_ValueChanged);
		this.label11.Location = new System.Drawing.Point(102, 23);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(67, 16);
		this.label11.TabIndex = 148;
		this.label11.Text = "Reserved5:";
		this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.special_server_forbid.BackColor = System.Drawing.SystemColors.Window;
		this.special_server_forbid.ForeColor = System.Drawing.Color.Black;
		this.special_server_forbid.Location = new System.Drawing.Point(6, 42);
		this.special_server_forbid.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.special_server_forbid.Name = "special_server_forbid";
		this.special_server_forbid.Size = new System.Drawing.Size(79, 22);
		this.special_server_forbid.TabIndex = 147;
		this.special_server_forbid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.special_server_forbid.ThousandsSeparator = true;
		this.special_server_forbid.ValueChanged += new System.EventHandler(special_server_forbid_ValueChanged);
		this.label12.Location = new System.Drawing.Point(2, 23);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(87, 16);
		this.label12.TabIndex = 146;
		this.label12.Text = "special_sv_forbid:";
		this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.groupBox2.Controls.Add(this.TaskName);
		this.groupBox2.Controls.Add(this.label2);
		this.groupBox2.Controls.Add(this.TaskSpace);
		this.groupBox2.Controls.Add(this.TaskID);
		this.groupBox2.Controls.Add(this.label6);
		this.groupBox2.Location = new System.Drawing.Point(2, 3);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(226, 78);
		this.groupBox2.TabIndex = 162;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Tasks";
		this.TaskName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TaskName.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.TaskName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TaskName.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.TaskName.ForeColor = System.Drawing.Color.White;
		this.TaskName.Location = new System.Drawing.Point(6, 43);
		this.TaskName.MaxLength = 32;
		this.TaskName.Name = "TaskName";
		this.TaskName.Size = new System.Drawing.Size(213, 23);
		this.TaskName.TabIndex = 146;
		this.TaskName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.TaskName, "Item name in elements.data");
		this.label2.Location = new System.Drawing.Point(6, 16);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(25, 22);
		this.label2.TabIndex = 158;
		this.label2.Text = "ID:";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.TaskSpace.BackColor = System.Drawing.SystemColors.Window;
		this.TaskSpace.Enabled = false;
		this.TaskSpace.ForeColor = System.Drawing.Color.Black;
		this.TaskSpace.Location = new System.Drawing.Point(160, 16);
		this.TaskSpace.Maximum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.TaskSpace.Name = "TaskSpace";
		this.TaskSpace.Size = new System.Drawing.Size(50, 22);
		this.TaskSpace.TabIndex = 161;
		this.TaskSpace.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TaskSpace.ValueChanged += new System.EventHandler(TaskSpace_ValueChanged);
		this.TaskID.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.TaskID.Enabled = false;
		this.TaskID.ForeColor = System.Drawing.Color.Black;
		this.TaskID.Location = new System.Drawing.Point(34, 16);
		this.TaskID.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.TaskID.Name = "TaskID";
		this.TaskID.Size = new System.Drawing.Size(78, 22);
		this.TaskID.TabIndex = 159;
		this.TaskID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TaskID.ValueChanged += new System.EventHandler(TaskID_ValueChanged);
		this.TaskID.DoubleClick += new System.EventHandler(TaskID_DoubleClick);
		this.label6.Location = new System.Drawing.Point(113, 15);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(45, 22);
		this.label6.TabIndex = 160;
		this.label6.Text = "Space:";
		this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpGift.Controls.Add(this.GiftDuration);
		this.grpGift.Controls.Add(this.LogPrice);
		this.grpGift.Controls.Add(this.lblGiftPrice);
		this.grpGift.Controls.Add(this.GiftCount);
		this.grpGift.Controls.Add(this.lblGiftCount);
		this.grpGift.Controls.Add(this.GiftIcon);
		this.grpGift.Controls.Add(this.GiftID);
		this.grpGift.Location = new System.Drawing.Point(1, 86);
		this.grpGift.Name = "grpGift";
		this.grpGift.Size = new System.Drawing.Size(641, 56);
		this.grpGift.TabIndex = 116;
		this.grpGift.TabStop = false;
		this.grpGift.Text = "Gift";
		this.GiftDuration.Location = new System.Drawing.Point(423, 23);
		this.GiftDuration.Name = "GiftDuration";
		this.GiftDuration.Size = new System.Drawing.Size(211, 22);
		this.GiftDuration.TabIndex = 124;
		this.GiftDuration.Text = "Forever";
		this.GiftDuration.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.GiftDuration.TextChanged += new System.EventHandler(GiftDuration_TextChanged);
		this.GiftDuration.Leave += new System.EventHandler(GiftDuration_Leave);
		this.LogPrice.BackColor = System.Drawing.SystemColors.Window;
		this.LogPrice.ForeColor = System.Drawing.Color.Black;
		this.LogPrice.Location = new System.Drawing.Point(330, 23);
		this.LogPrice.Maximum = new decimal(new int[4] { 10000000, 0, 0, 0 });
		this.LogPrice.Name = "LogPrice";
		this.LogPrice.Size = new System.Drawing.Size(82, 22);
		this.LogPrice.TabIndex = 122;
		this.LogPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LogPrice.ThousandsSeparator = true;
		this.LogPrice.ValueChanged += new System.EventHandler(LogPrice_ValueChanged);
		this.lblGiftPrice.Location = new System.Drawing.Point(288, 25);
		this.lblGiftPrice.Name = "lblGiftPrice";
		this.lblGiftPrice.Size = new System.Drawing.Size(41, 16);
		this.lblGiftPrice.TabIndex = 121;
		this.lblGiftPrice.Text = "Price:";
		this.lblGiftPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.GiftCount.BackColor = System.Drawing.SystemColors.Window;
		this.GiftCount.ForeColor = System.Drawing.Color.Black;
		this.GiftCount.Location = new System.Drawing.Point(191, 23);
		this.GiftCount.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.GiftCount.Name = "GiftCount";
		this.GiftCount.Size = new System.Drawing.Size(82, 22);
		this.GiftCount.TabIndex = 120;
		this.GiftCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.GiftCount.ThousandsSeparator = true;
		this.GiftCount.ValueChanged += new System.EventHandler(GiftCount_ValueChanged);
		this.lblGiftCount.Location = new System.Drawing.Point(134, 25);
		this.lblGiftCount.Name = "lblGiftCount";
		this.lblGiftCount.Size = new System.Drawing.Size(56, 16);
		this.lblGiftCount.TabIndex = 119;
		this.lblGiftCount.Text = "Amount:";
		this.lblGiftCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.GiftIcon.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.GiftIcon.Cursor = System.Windows.Forms.Cursors.Hand;
		this.GiftIcon.Image = (System.Drawing.Image)resources.GetObject("GiftIcon.Image");
		this.GiftIcon.Location = new System.Drawing.Point(11, 18);
		this.GiftIcon.Name = "GiftIcon";
		this.GiftIcon.Size = new System.Drawing.Size(32, 32);
		this.GiftIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.GiftIcon.TabIndex = 100;
		this.GiftIcon.TabStop = false;
		this.GiftIcon.Click += new System.EventHandler(GiftIcon_Click);
		this.GiftIcon.MouseLeave += new System.EventHandler(GiftIcon_MouseLeave);
		this.GiftIcon.MouseMove += new System.Windows.Forms.MouseEventHandler(GiftIcon_MouseMove);
		this.GiftID.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.GiftID.ForeColor = System.Drawing.Color.Black;
		this.GiftID.Location = new System.Drawing.Point(49, 23);
		this.GiftID.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.GiftID.Name = "GiftID";
		this.GiftID.Size = new System.Drawing.Size(82, 22);
		this.GiftID.TabIndex = 96;
		this.GiftID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.GiftID.ValueChanged += new System.EventHandler(GiftID_ValueChanged);
		this.GiftID.DoubleClick += new System.EventHandler(GiftID_DoubleClick);
		this.groupBox1.Controls.Add(this.reserved4);
		this.groupBox1.Controls.Add(this.label8);
		this.groupBox1.Controls.Add(this.reserved3);
		this.groupBox1.Controls.Add(this.label7);
		this.groupBox1.Controls.Add(this.reserved2);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Controls.Add(this.reserved1);
		this.groupBox1.Controls.Add(this.reserved1lbl);
		this.groupBox1.Location = new System.Drawing.Point(236, 5);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(403, 78);
		this.groupBox1.TabIndex = 124;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Others";
		this.reserved4.BackColor = System.Drawing.SystemColors.Window;
		this.reserved4.ForeColor = System.Drawing.Color.Black;
		this.reserved4.Location = new System.Drawing.Point(271, 42);
		this.reserved4.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.reserved4.Name = "reserved4";
		this.reserved4.Size = new System.Drawing.Size(79, 22);
		this.reserved4.TabIndex = 153;
		this.reserved4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.reserved4.ThousandsSeparator = true;
		this.reserved4.ValueChanged += new System.EventHandler(reserved4_ValueChanged);
		this.label8.Location = new System.Drawing.Point(274, 23);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(67, 16);
		this.label8.TabIndex = 152;
		this.label8.Text = "Reserved4:";
		this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.reserved3.BackColor = System.Drawing.SystemColors.Window;
		this.reserved3.ForeColor = System.Drawing.Color.Black;
		this.reserved3.Location = new System.Drawing.Point(186, 42);
		this.reserved3.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.reserved3.Name = "reserved3";
		this.reserved3.Size = new System.Drawing.Size(79, 22);
		this.reserved3.TabIndex = 151;
		this.reserved3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.reserved3.ThousandsSeparator = true;
		this.reserved3.ValueChanged += new System.EventHandler(reserved3_ValueChanged);
		this.label7.Location = new System.Drawing.Point(189, 23);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(67, 16);
		this.label7.TabIndex = 150;
		this.label7.Text = "Reserved3:";
		this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.reserved2.BackColor = System.Drawing.SystemColors.Window;
		this.reserved2.ForeColor = System.Drawing.Color.Black;
		this.reserved2.Location = new System.Drawing.Point(99, 42);
		this.reserved2.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.reserved2.Name = "reserved2";
		this.reserved2.Size = new System.Drawing.Size(79, 22);
		this.reserved2.TabIndex = 149;
		this.reserved2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.reserved2.ThousandsSeparator = true;
		this.reserved2.ValueChanged += new System.EventHandler(reserved2_ValueChanged);
		this.label1.Location = new System.Drawing.Point(102, 23);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(67, 16);
		this.label1.TabIndex = 148;
		this.label1.Text = "Reserved2:";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.reserved1.BackColor = System.Drawing.SystemColors.Window;
		this.reserved1.ForeColor = System.Drawing.Color.Black;
		this.reserved1.Location = new System.Drawing.Point(6, 42);
		this.reserved1.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.reserved1.Name = "reserved1";
		this.reserved1.Size = new System.Drawing.Size(79, 22);
		this.reserved1.TabIndex = 147;
		this.reserved1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.reserved1.ThousandsSeparator = true;
		this.reserved1.ValueChanged += new System.EventHandler(reserved1_ValueChanged);
		this.reserved1lbl.Location = new System.Drawing.Point(9, 23);
		this.reserved1lbl.Name = "reserved1lbl";
		this.reserved1lbl.Size = new System.Drawing.Size(67, 16);
		this.reserved1lbl.TabIndex = 146;
		this.reserved1lbl.Text = "Reserved1:";
		this.reserved1lbl.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpGoods.Controls.Add(this.numericUpDown_Status176More);
		this.grpGoods.Controls.Add(this.cmdForever);
		this.grpGoods.Controls.Add(this.cmdMonth);
		this.grpGoods.Controls.Add(this.cmdDay);
		this.grpGoods.Controls.Add(this.cmdHour);
		this.grpGoods.Controls.Add(this.Status);
		this.grpGoods.Controls.Add(this.lblStatus);
		this.grpGoods.Controls.Add(this.Duration);
		this.grpGoods.Controls.Add(this.lblDuration);
		this.grpGoods.Controls.Add(this.Price);
		this.grpGoods.Controls.Add(this.lblPrice);
		this.grpGoods.Controls.Add(this.lblItem);
		this.grpGoods.Controls.Add(this.ItemName);
		this.grpGoods.Controls.Add(this.ItemIcon);
		this.grpGoods.Controls.Add(this.Count);
		this.grpGoods.Controls.Add(this.ItemID);
		this.grpGoods.Controls.Add(this.lblAmount);
		this.grpGoods.Location = new System.Drawing.Point(6, 67);
		this.grpGoods.Name = "grpGoods";
		this.grpGoods.Size = new System.Drawing.Size(502, 101);
		this.grpGoods.TabIndex = 115;
		this.grpGoods.TabStop = false;
		this.grpGoods.Text = "Item";
		this.numericUpDown_Status176More.BackColor = System.Drawing.SystemColors.Window;
		this.numericUpDown_Status176More.ForeColor = System.Drawing.Color.Black;
		this.numericUpDown_Status176More.Location = new System.Drawing.Point(369, 42);
		this.numericUpDown_Status176More.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.numericUpDown_Status176More.Name = "numericUpDown_Status176More";
		this.numericUpDown_Status176More.Size = new System.Drawing.Size(127, 22);
		this.numericUpDown_Status176More.TabIndex = 146;
		this.numericUpDown_Status176More.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_Status176More.ThousandsSeparator = true;
		this.numericUpDown_Status176More.ValueChanged += new System.EventHandler(Status176_ValueChanged);
		this.numericUpDown_Status176More.DoubleClick += new System.EventHandler(Status176More_DoubleClick);
		this.cmdForever.Location = new System.Drawing.Point(469, 73);
		this.cmdForever.Name = "cmdForever";
		this.cmdForever.Size = new System.Drawing.Size(27, 23);
		this.cmdForever.TabIndex = 145;
		this.cmdForever.Text = "∞";
		this.toolTip.SetToolTip(this.cmdForever, "Навсегда");
		this.cmdForever.UseVisualStyleBackColor = true;
		this.cmdForever.Click += new System.EventHandler(cmdForever_Click);
		this.cmdMonth.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdMonth.Location = new System.Drawing.Point(419, 73);
		this.cmdMonth.Name = "cmdMonth";
		this.cmdMonth.Size = new System.Drawing.Size(50, 23);
		this.cmdMonth.TabIndex = 144;
		this.cmdMonth.Text = "Month";
		this.cmdMonth.UseVisualStyleBackColor = true;
		this.cmdMonth.Click += new System.EventHandler(cmdMonth_Click);
		this.cmdDay.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdDay.Location = new System.Drawing.Point(369, 73);
		this.cmdDay.Name = "cmdDay";
		this.cmdDay.Size = new System.Drawing.Size(50, 23);
		this.cmdDay.TabIndex = 143;
		this.cmdDay.Text = "Day";
		this.cmdDay.UseVisualStyleBackColor = true;
		this.cmdDay.Click += new System.EventHandler(cmdDay_Click);
		this.cmdHour.Location = new System.Drawing.Point(319, 73);
		this.cmdHour.Name = "cmdHour";
		this.cmdHour.Size = new System.Drawing.Size(50, 23);
		this.cmdHour.TabIndex = 142;
		this.cmdHour.Text = "Hour";
		this.cmdHour.UseVisualStyleBackColor = true;
		this.cmdHour.Click += new System.EventHandler(cmdHour_Click);
		this.Status.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.Status.FormattingEnabled = true;
		this.Status.Items.AddRange(new object[5] { "Normal", "New", "Popular", "Sellable", "Sale" });
		this.Status.Location = new System.Drawing.Point(369, 43);
		this.Status.Name = "Status";
		this.Status.Size = new System.Drawing.Size(127, 21);
		this.Status.TabIndex = 141;
		this.Status.SelectedIndexChanged += new System.EventHandler(Status_SelectedIndexChanged);
		this.lblStatus.Location = new System.Drawing.Point(319, 46);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(50, 16);
		this.lblStatus.TabIndex = 122;
		this.lblStatus.Text = "Status:";
		this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Duration.Location = new System.Drawing.Point(106, 73);
		this.Duration.Name = "Duration";
		this.Duration.Size = new System.Drawing.Size(211, 22);
		this.Duration.TabIndex = 121;
		this.Duration.Text = "Forever";
		this.Duration.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Duration.TextChanged += new System.EventHandler(Duration_TextChanged);
		this.Duration.Leave += new System.EventHandler(Duration_Leave);
		this.lblDuration.Location = new System.Drawing.Point(8, 76);
		this.lblDuration.Name = "lblDuration";
		this.lblDuration.Size = new System.Drawing.Size(96, 16);
		this.lblDuration.TabIndex = 119;
		this.lblDuration.Text = "Duration:";
		this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Price.BackColor = System.Drawing.SystemColors.Window;
		this.Price.DecimalPlaces = 2;
		this.Price.ForeColor = System.Drawing.Color.Black;
		this.Price.Location = new System.Drawing.Point(235, 45);
		this.Price.Maximum = new decimal(new int[4] { 42949672, 0, 0, 0 });
		this.Price.Name = "Price";
		this.Price.Size = new System.Drawing.Size(82, 22);
		this.Price.TabIndex = 118;
		this.Price.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Price.ThousandsSeparator = true;
		this.Price.ValueChanged += new System.EventHandler(Price_ValueChanged);
		this.lblPrice.Location = new System.Drawing.Point(192, 47);
		this.lblPrice.Name = "lblPrice";
		this.lblPrice.Size = new System.Drawing.Size(41, 16);
		this.lblPrice.TabIndex = 117;
		this.lblPrice.Text = "Price:";
		this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblItem.Location = new System.Drawing.Point(45, 19);
		this.lblItem.Name = "lblItem";
		this.lblItem.Size = new System.Drawing.Size(61, 16);
		this.lblItem.TabIndex = 116;
		this.lblItem.Text = "Item:";
		this.lblItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ItemName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ItemName.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.ItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.ItemName.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.ItemName.ForeColor = System.Drawing.Color.White;
		this.ItemName.Location = new System.Drawing.Point(194, 17);
		this.ItemName.MaxLength = 32;
		this.ItemName.Name = "ItemName";
		this.ItemName.Size = new System.Drawing.Size(302, 23);
		this.ItemName.TabIndex = 115;
		this.ItemName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.ItemName, "Item name in elements.data");
		this.ItemName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(ItemName_KeyPress);
		this.ItemName.Leave += new System.EventHandler(ItemName_Leave);
		this.ItemIcon.BackColor = System.Drawing.Color.Transparent;
		this.ItemIcon.Cursor = System.Windows.Forms.Cursors.Hand;
		this.ItemIcon.Image = (System.Drawing.Image)resources.GetObject("ItemIcon.Image");
		this.ItemIcon.Location = new System.Drawing.Point(11, 27);
		this.ItemIcon.Name = "ItemIcon";
		this.ItemIcon.Size = new System.Drawing.Size(32, 32);
		this.ItemIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.ItemIcon.TabIndex = 100;
		this.ItemIcon.TabStop = false;
		this.ItemIcon.Click += new System.EventHandler(ItemIcon_Click);
		this.ItemIcon.MouseLeave += new System.EventHandler(ItemIcon_MouseLeave);
		this.ItemIcon.MouseMove += new System.Windows.Forms.MouseEventHandler(ItemIcon_MouseMove);
		this.Count.BackColor = System.Drawing.SystemColors.Window;
		this.Count.ForeColor = System.Drawing.Color.Black;
		this.Count.Location = new System.Drawing.Point(106, 45);
		this.Count.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.Count.Name = "Count";
		this.Count.Size = new System.Drawing.Size(82, 22);
		this.Count.TabIndex = 114;
		this.Count.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Count.ThousandsSeparator = true;
		this.Count.ValueChanged += new System.EventHandler(Count_ValueChanged);
		this.ItemID.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.ItemID.ForeColor = System.Drawing.Color.Black;
		this.ItemID.Location = new System.Drawing.Point(106, 17);
		this.ItemID.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.ItemID.Name = "ItemID";
		this.ItemID.Size = new System.Drawing.Size(82, 22);
		this.ItemID.TabIndex = 96;
		this.ItemID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ItemID.ValueChanged += new System.EventHandler(ItemID_ValueChanged);
		this.ItemID.DoubleClick += new System.EventHandler(ItemID_DoubleClick);
		this.lblAmount.Location = new System.Drawing.Point(48, 47);
		this.lblAmount.Name = "lblAmount";
		this.lblAmount.Size = new System.Drawing.Size(56, 16);
		this.lblAmount.TabIndex = 113;
		this.lblAmount.Text = "Amount:";
		this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.sIconPath.BackColor = System.Drawing.Color.FromArgb(192, 255, 192);
		this.sIconPath.Cursor = System.Windows.Forms.Cursors.IBeam;
		this.sIconPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.sIconPath.Location = new System.Drawing.Point(78, 41);
		this.sIconPath.Name = "sIconPath";
		this.sIconPath.Size = new System.Drawing.Size(430, 20);
		this.sIconPath.TabIndex = 111;
		this.sIconPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.sIconPath.TextChanged += new System.EventHandler(sIconPath_TextChanged);
		this.sIconPath.DoubleClick += new System.EventHandler(ShopIconPath_DoubleClick);
		this.lblIcon.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.lblIcon.Location = new System.Drawing.Point(8, 42);
		this.lblIcon.Name = "lblIcon";
		this.lblIcon.Size = new System.Drawing.Size(64, 18);
		this.lblIcon.TabIndex = 110;
		this.lblIcon.Text = "Icon:";
		this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ShopItemIcon.BackColor = System.Drawing.Color.FromArgb(18, 26, 28);
		this.ShopItemIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.ShopItemIcon.Cursor = System.Windows.Forms.Cursors.Hand;
		this.ShopItemIcon.Image = (System.Drawing.Image)resources.GetObject("ShopItemIcon.Image");
		this.ShopItemIcon.Location = new System.Drawing.Point(518, 40);
		this.ShopItemIcon.Name = "ShopItemIcon";
		this.ShopItemIcon.Size = new System.Drawing.Size(128, 128);
		this.ShopItemIcon.TabIndex = 102;
		this.ShopItemIcon.TabStop = false;
		this.ShopItemIcon.Click += new System.EventHandler(ShopItemIcon_Click);
		this.sName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.sName.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.sName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.sName.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
		this.sName.ForeColor = System.Drawing.Color.FromArgb(255, 203, 74);
		this.sName.Location = new System.Drawing.Point(6, 10);
		this.sName.MaxLength = 32;
		this.sName.Name = "sName";
		this.sName.Size = new System.Drawing.Size(640, 27);
		this.sName.TabIndex = 99;
		this.sName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.sName, "Item name");
		this.sName.TextChanged += new System.EventHandler(sName_TextChanged);
		this.IsHide.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		this.IsHide.ForeColor = System.Drawing.Color.Red;
		this.IsHide.Location = new System.Drawing.Point(560, 13);
		this.IsHide.Name = "IsHide";
		this.IsHide.Size = new System.Drawing.Size(86, 20);
		this.IsHide.TabIndex = 116;
		this.IsHide.Text = "Disabled";
		this.IsHide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.IsHide.UseVisualStyleBackColor = true;
		this.IsHide.Visible = false;
		this.IsHide.CheckedChanged += new System.EventHandler(IsHide_CheckedChanged);
		this.cmdDefault.Location = new System.Drawing.Point(231, 307);
		this.cmdDefault.Name = "cmdDefault";
		this.cmdDefault.Size = new System.Drawing.Size(75, 23);
		this.cmdDefault.TabIndex = 83;
		this.cmdDefault.Text = "Default";
		this.cmdDefault.UseVisualStyleBackColor = true;
		this.cmdDefault.Click += new System.EventHandler(cmdDefault_Click);
		this.chkEnabeOrder.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkEnabeOrder.AutoSize = true;
		this.chkEnabeOrder.Image = (System.Drawing.Image)resources.GetObject("chkEnabeOrder.Image");
		this.chkEnabeOrder.Location = new System.Drawing.Point(31, 70);
		this.chkEnabeOrder.Name = "chkEnabeOrder";
		this.chkEnabeOrder.Size = new System.Drawing.Size(22, 22);
		this.chkEnabeOrder.TabIndex = 77;
		this.toolTip.SetToolTip(this.chkEnabeOrder, "Activate real sorting");
		this.chkEnabeOrder.UseVisualStyleBackColor = true;
		this.chkEnabeOrder.Visible = false;
		this.bwLoadShopIcons.WorkerReportsProgress = true;
		this.bwLoadShopIcons.WorkerSupportsCancellation = true;
		this.bwLoadShopIcons.DoWork += new System.ComponentModel.DoWorkEventHandler(bwLoadShopIcons_DoWork);
		this.bwLoadShopIcons.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(bwLoadShopIcons_ProgressChanged);
		this.bwLoadShopIcons.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(bwLoadShopIcons_RunWorkerCompleted);
		this.tmrItemsToolTip.Interval = 200;
		this.tmrItemsToolTip.Tick += new System.EventHandler(tmrItemsToolTip_Tick);
		this.statusStrip1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.statusStrip1.AutoSize = false;
		this.statusStrip1.Dock = System.Windows.Forms.DockStyle.None;
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.progress, this.staItemsCount });
		this.statusStrip1.Location = new System.Drawing.Point(3, 779);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(1167, 22);
		this.statusStrip1.TabIndex = 82;
		this.statusStrip1.Text = "statusStrip1";
		this.progress.AutoSize = false;
		this.progress.Name = "progress";
		this.progress.Size = new System.Drawing.Size(1040, 16);
		this.staItemsCount.AutoSize = false;
		this.staItemsCount.Name = "staItemsCount";
		this.staItemsCount.Size = new System.Drawing.Size(110, 17);
		this.staItemsCount.Spring = true;
		this.staItemsCount.Text = "Total items: 0";
		this.tmrDoubleClickTimeOut.Interval = 300;
		this.tmrDoubleClickTimeOut.Tick += new System.EventHandler(tmrDoubleClickTimeOut_Tick);
		this.tmrItemsDragDrop.Interval = 200;
		this.tmrItemsDragDrop.Tick += new System.EventHandler(tmrItemsDragDrop_Tick);
		this.ToolBar.BackColor = System.Drawing.Color.Transparent;
		this.ToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[19]
		{
			this.mbBack, this.mbForward, this.toolStripSeparator6, this.mbOpen, this.mbSave, this.toolStripSeparator10, this.mbImport, this.mbExport, this.toolStripSeparator14, this.mbApplyOrdering,
			this.mbUndo, this.mbRedo, this.toolStripSeparator12, this.mbTimestamp, this.toolStripSeparator1, this.mbSettings, this.mbReload, this.sepShowSubCat9, this.mbShowSubCat9
		});
		this.ToolBar.Location = new System.Drawing.Point(0, 24);
		this.ToolBar.Name = "ToolBar";
		this.ToolBar.Size = new System.Drawing.Size(1174, 25);
		this.ToolBar.TabIndex = 83;
		this.ToolBar.Text = "ToolBar";
		this.mbBack.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbBack.Enabled = false;
		this.mbBack.Image = (System.Drawing.Image)resources.GetObject("mbBack.Image");
		this.mbBack.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbBack.Name = "mbBack";
		this.mbBack.Size = new System.Drawing.Size(23, 22);
		this.mbBack.Text = "Back to previous item";
		this.mbBack.Visible = false;
		this.mbForward.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbForward.Enabled = false;
		this.mbForward.Image = (System.Drawing.Image)resources.GetObject("mbForward.Image");
		this.mbForward.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbForward.Name = "mbForward";
		this.mbForward.Size = new System.Drawing.Size(23, 22);
		this.mbForward.Text = "Forward";
		this.mbForward.Visible = false;
		this.toolStripSeparator6.Name = "toolStripSeparator6";
		this.toolStripSeparator6.Size = new System.Drawing.Size(6, 25);
		this.toolStripSeparator6.Visible = false;
		this.mbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbOpen.Image = (System.Drawing.Image)resources.GetObject("mbOpen.Image");
		this.mbOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbOpen.Name = "mbOpen";
		this.mbOpen.Size = new System.Drawing.Size(23, 22);
		this.mbOpen.Text = "Select elements.data";
		this.mbOpen.Click += new System.EventHandler(mbOpen_Click);
		this.mbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbSave.Enabled = false;
		this.mbSave.Image = (System.Drawing.Image)resources.GetObject("mbSave.Image");
		this.mbSave.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbSave.Name = "mbSave";
		this.mbSave.Size = new System.Drawing.Size(23, 22);
		this.mbSave.Text = "Save all";
		this.mbSave.Click += new System.EventHandler(mbSave_Click);
		this.toolStripSeparator10.Name = "toolStripSeparator10";
		this.toolStripSeparator10.Size = new System.Drawing.Size(6, 25);
		this.mbImport.Enabled = false;
		this.mbImport.Image = (System.Drawing.Image)resources.GetObject("mbImport.Image");
		this.mbImport.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbImport.Name = "mbImport";
		this.mbImport.Size = new System.Drawing.Size(63, 22);
		this.mbImport.Text = "Import";
		this.mbImport.Click += new System.EventHandler(mbImport_Click);
		this.mbExport.Enabled = false;
		this.mbExport.Image = (System.Drawing.Image)resources.GetObject("mbExport.Image");
		this.mbExport.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbExport.Name = "mbExport";
		this.mbExport.Size = new System.Drawing.Size(60, 22);
		this.mbExport.Text = "Export";
		this.mbExport.Click += new System.EventHandler(mbExport_Click);
		this.toolStripSeparator14.Name = "toolStripSeparator14";
		this.toolStripSeparator14.Size = new System.Drawing.Size(6, 25);
		this.mbApplyOrdering.Enabled = false;
		this.mbApplyOrdering.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		this.mbApplyOrdering.Image = (System.Drawing.Image)resources.GetObject("mbApplyOrdering.Image");
		this.mbApplyOrdering.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbApplyOrdering.Name = "mbApplyOrdering";
		this.mbApplyOrdering.Size = new System.Drawing.Size(100, 22);
		this.mbApplyOrdering.Text = "Apply sorting";
		this.mbApplyOrdering.Click += new System.EventHandler(mbApplyOrdering_Click);
		this.mbUndo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbUndo.Enabled = false;
		this.mbUndo.Image = (System.Drawing.Image)resources.GetObject("mbUndo.Image");
		this.mbUndo.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbUndo.Name = "mbUndo";
		this.mbUndo.Size = new System.Drawing.Size(32, 22);
		this.mbUndo.Text = "Undo (Ctrl+Z)";
		this.mbUndo.Visible = false;
		this.mbRedo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbRedo.Enabled = false;
		this.mbRedo.Image = (System.Drawing.Image)resources.GetObject("mbRedo.Image");
		this.mbRedo.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbRedo.Name = "mbRedo";
		this.mbRedo.Size = new System.Drawing.Size(32, 22);
		this.mbRedo.Text = "Redo (Ctrl+Y)";
		this.mbRedo.Visible = false;
		this.toolStripSeparator12.Name = "toolStripSeparator12";
		this.toolStripSeparator12.Size = new System.Drawing.Size(6, 25);
		this.mbTimestamp.Enabled = false;
		this.mbTimestamp.Image = (System.Drawing.Image)resources.GetObject("mbTimestamp.Image");
		this.mbTimestamp.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbTimestamp.Name = "mbTimestamp";
		this.mbTimestamp.Size = new System.Drawing.Size(87, 22);
		this.mbTimestamp.Text = "Timestamp";
		this.mbTimestamp.ToolTipText = "Click to set current date and time";
		this.mbTimestamp.Click += new System.EventHandler(mbTimestamp_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
		this.mbSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbSettings.Image = (System.Drawing.Image)resources.GetObject("mbSettings.Image");
		this.mbSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbSettings.Name = "mbSettings";
		this.mbSettings.Size = new System.Drawing.Size(23, 22);
		this.mbSettings.Text = "Settings";
		this.mbSettings.Click += new System.EventHandler(mbSettings_Click);
		this.mbReload.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
		this.mbReload.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.mbReload.Enabled = false;
		this.mbReload.Image = (System.Drawing.Image)resources.GetObject("mbReload.Image");
		this.mbReload.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbReload.Name = "mbReload";
		this.mbReload.Size = new System.Drawing.Size(23, 22);
		this.mbReload.Text = "Reload file";
		this.mbReload.Click += new System.EventHandler(mbReload_Click);
		this.sepShowSubCat9.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
		this.sepShowSubCat9.Name = "sepShowSubCat9";
		this.sepShowSubCat9.Size = new System.Drawing.Size(6, 25);
		this.sepShowSubCat9.Visible = false;
		this.mbShowSubCat9.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
		this.mbShowSubCat9.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.mbShowSubCat9.Image = (System.Drawing.Image)resources.GetObject("mbShowSubCat9.Image");
		this.mbShowSubCat9.ImageTransparentColor = System.Drawing.Color.Magenta;
		this.mbShowSubCat9.Name = "mbShowSubCat9";
		this.mbShowSubCat9.Size = new System.Drawing.Size(204, 22);
		this.mbShowSubCat9.Text = "Show styles from subcategory 9";
		this.mbShowSubCat9.Visible = false;
		this.mbShowSubCat9.Click += new System.EventHandler(mbShowSubCat9_Click);
		base.AcceptButton = this.cmdDefault;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(1174, 801);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.Content);
		base.Controls.Add(this.ToolBar);
		base.Controls.Add(this.menuStrip_mainMenu);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MainMenuStrip = this.menuStrip_mainMenu;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.MinimumSize = new System.Drawing.Size(1100, 700);
		base.Name = "GShopEditor_PW";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Orphea Core :: GShop";
		base.Activated += new System.EventHandler(GShopEditor_PW_Activated);
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(GShopEditor_FormClosing);
		base.Load += new System.EventHandler(GShopEditor_PW_Load);
		base.Shown += new System.EventHandler(GShopEditor_Shown);
		this.menuStrip_mainMenu.ResumeLayout(false);
		this.menuStrip_mainMenu.PerformLayout();
		this.contextMenuStrip_Items.ResumeLayout(false);
		this.Content.ResumeLayout(false);
		this.Content.PerformLayout();
		this.tblItems.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgwItems1).EndInit();
		this.tblCats.ResumeLayout(false);
		this.tblCats.PerformLayout();
		this.contextMenuStrip_Cats.ResumeLayout(false);
		this.contextMenuStrip_SubCats.ResumeLayout(false);
		this.grpData.ResumeLayout(false);
		this.grpData.PerformLayout();
		this.tabControl1.ResumeLayout(false);
		this.tabPage1.ResumeLayout(false);
		this.grpAdvanced.ResumeLayout(false);
		this.grpAdvanced.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Occupation).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BuyTimesLimit).EndInit();
		((System.ComponentModel.ISupportInitialize)this.MinVipLevel).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Flags).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Day).EndInit();
		this.grpCat.ResumeLayout(false);
		this.grpCat.PerformLayout();
		this.grpDescription.ResumeLayout(false);
		this.grpDescription.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwItems2).EndInit();
		this.grpParamsInElements.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PileNumMax).EndInit();
		((System.ComponentModel.ISupportInitialize)this.BuyPrice).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SellPrice).EndInit();
		this.grpOwnerNPCs.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvOwnerNPCs).EndInit();
		this.tabPage2.ResumeLayout(false);
		this.groupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.reserved6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.add_trade_time).EndInit();
		((System.ComponentModel.ISupportInitialize)this.reserved5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.special_server_forbid).EndInit();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.TaskSpace).EndInit();
		((System.ComponentModel.ISupportInitialize)this.TaskID).EndInit();
		this.grpGift.ResumeLayout(false);
		this.grpGift.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.LogPrice).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GiftCount).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GiftIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GiftID).EndInit();
		this.groupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.reserved4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.reserved3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.reserved2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.reserved1).EndInit();
		this.grpGoods.ResumeLayout(false);
		this.grpGoods.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_Status176More).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Price).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ItemIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Count).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ItemID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ShopItemIcon).EndInit();
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		this.ToolBar.ResumeLayout(false);
		this.ToolBar.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
