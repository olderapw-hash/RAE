using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class GShopEditor_FW : Form
{
	public PCK_LIST PCKs;

	public bool bGShopOpened;

	public ShopDirLua Categories;

	public bool LoadingComplete;

	public Form ElementsWindow;

	public ItemsToolTip ItemsToolTip1;

	public ITEM_EXT_DESC Descriptions;

	public bool IconsLoaded;

	public ICONS ShopIcons;

	public IconsWindow ShopIconsWindow;

	public bool IsFileChanged;

	public bool DontChange;

	public eListCollection eLC;

	public ItemsWindow ItemsWindow1;

	public CommonStorage CStorage;

	public int SelectedItem;

	public int RowIndexUnderCursor;

	public bool WindowLoaded = false;

	private Button cmdAddItem;

	private Button cmdSearch;

	private TextBox txtSearch;

	private DataGridView dgwItems;

	private Button cmdDeleteItem;

	private ToolStripSeparator toolStripMenuItem2;

	private ToolStripMenuItem mnuExit;

	private TextBox txtGShopFN;

	private Button cmdSave;

	private Button cmdOpen;

	private Label lblGshopPath;

	private Panel Content;

	private GroupBox grpData;

	private PictureBox ItemIcon;

	private TextBox sName;

	private NumericUpDown ID;

	private PictureBox ShopItemIcon;

	private NumericUpDown ItemID;

	private Button cmdPasteColorTag;

	private TextBox ItemDescription;

	private Button cmdOpenOtherFiles;

	private BackgroundWorker bwLoadShopIcons;

	private TextBox ShopIconPath;

	private Label lblIcon;

	private NumericUpDown FileIcon;

	private CheckBox IsHide;

	private GroupBox grpGoods;

	private NumericUpDown Price;

	private Label lblPrice;

	private Label lblItem;

	private TextBox ItemName;

	private NumericUpDown Count;

	private Label lblAmount;

	private Label lblDuration;

	private GroupBox grpDescription;

	private GroupBox grpAdvanced;

	private GroupBox grpGift;

	private Label lblGift;

	private PictureBox GiftIcon;

	private NumericUpDown GiftRate;

	private NumericUpDown GiftID;

	private Label lblProb;

	private CheckBox CanGetConsumeScore;

	private Label lblCurrency;

	private NumericUpDown NewItemIndex;

	private Label lblNewItemIndex;

	private TextBox sExtSearch;

	private Label lblExtSearch;

	private ToolTip toolTip;

	private GroupBox grpDiscount;

	private NumericUpDown DiscountPrice;

	private Label lblDiscountPrice;

	private Label lblEndDate;

	private DateTimePicker DiscountEndTime;

	private DateTimePicker DiscountBeginTime;

	private Label lblStartDate;

	private NumericUpDown ExpireDate;

	private NumericUpDown DiscountItemShowIndex;

	private Label lblDItemShowIndex;

	private NumericUpDown PreviewPriority;

	private Label lblPreviewPriority;

	private NumericUpDown PriorityPreviewModel;

	private Label lblPPreviewModel;

	private NumericUpDown PreviewBackgroundPic;

	private Label lblBackgroundPic;

	private Label lblExtraIcon;

	private Label lblSellEnd;

	private DateTimePicker SellEndTime;

	private DateTimePicker SellBeginTime;

	private Label lblSellStart;

	private ComboBox BuyTypeMask;

	private ComboBox LogoIcon;

	private Timer tmrItemsToolTip;

	private ColorDialog colordialog;

	private StatusStrip statusStrip1;

	private ToolStripProgressBar progress;

	private ToolStripStatusLabel staItemsCount;

	private ToolStripStatusLabel staPathChanged;

	private ToolStripStatusLabel staDescChanged;

	private ToolStripStatusLabel staShopDirLuaChanged;

	private DataGridView dgwItemCategories;

	private ContextMenuStrip contextMenuStrip_Items;

	private ToolStripMenuItem mnuClone;

	private ToolStripMenuItem mnuDelete;

	private ToolStripSeparator toolStripMenuItem3;

	private ToolStripMenuItem mnuGoTo;

	private DataGridViewTextBoxColumn column_category;

	private ContextMenuStrip contextMenuStrip_Categories;

	private ToolStripMenuItem mnuAddItemCategory;

	private ToolStripMenuItem mnuChangeItemCategory;

	private ToolStripMenuItem mnuDeleteItemCategory;

	private GroupBox grpNextCategoriesContainsThisItem;

	private ToolStripSeparator csep1;

	private ToolStripMenuItem mnuChangeCat;

	private ToolStripSeparator toolStripMenuItem4;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewTextBoxColumn clmItemID;

	private DataGridViewImageColumn clm;

	private DataGridViewTextBoxColumn clmName;

	private DataGridViewTextBoxColumn clmPrice;

	private ToolStripSeparator toolStripMenuItem5;

	private ToolStripMenuItem mnuExport;

	private ToolStripMenuItem mnuImport;

	private ToolStripMenuItem mnuSetGoodsNameByItemName;

	private Button cmdAddFromElements;

	private GroupBox groupBox1;

	private MenuStrip menuStrip_mainMenu;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem mnuOpen;

	private ToolStripMenuItem mnuSave;

	private IContainer components;

	private bool CursorIsUnderItems;

	private Color PrevColorTag;

	public GShopEditor_FW(eListCollection eLC, ItemsWindow ItemsWindow1, CommonStorage CStorage, Form ElementsWindow, ItemsToolTip ItemsToolTip1, PCK_LIST PCKs)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			this.PCKs = PCKs;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			this.eLC = eLC;
			this.ItemsWindow1 = ItemsWindow1;
			this.ElementsWindow = ElementsWindow;
			this.ItemsToolTip1 = ItemsToolTip1;
			IconsLoaded = false;
			DontChange = false;
			IsFileChanged = false;
			RowIndexUnderCursor = -1;
			LoadingComplete = false;
			string text = TextStorage.TEXTS._GetText(1, 0, null);
			txtSearch.Text = text;
			dgwItems.Cursor = RAE.RSGlobal.LoadFWCursor();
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

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GShopEditor_FW));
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
		this.menuStrip_mainMenu = new System.Windows.Forms.MenuStrip();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
		this.cmdDeleteItem = new System.Windows.Forms.Button();
		this.cmdSearch = new System.Windows.Forms.Button();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.cmdAddItem = new System.Windows.Forms.Button();
		this.dgwItems = new System.Windows.Forms.DataGridView();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clm = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip_Items = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuClone = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuSetGoodsNameByItemName = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuChangeCat = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuGoTo = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem5 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuImport = new System.Windows.Forms.ToolStripMenuItem();
		this.txtGShopFN = new System.Windows.Forms.TextBox();
		this.cmdSave = new System.Windows.Forms.Button();
		this.cmdOpen = new System.Windows.Forms.Button();
		this.lblGshopPath = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.cmdOpenOtherFiles = new System.Windows.Forms.Button();
		this.Content = new System.Windows.Forms.Panel();
		this.cmdAddFromElements = new System.Windows.Forms.Button();
		this.grpData = new System.Windows.Forms.GroupBox();
		this.grpNextCategoriesContainsThisItem = new System.Windows.Forms.GroupBox();
		this.dgwItemCategories = new System.Windows.Forms.DataGridView();
		this.column_category = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip_Categories = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuChangeItemCategory = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDeleteItemCategory = new System.Windows.Forms.ToolStripMenuItem();
		this.csep1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAddItemCategory = new System.Windows.Forms.ToolStripMenuItem();
		this.grpDiscount = new System.Windows.Forms.GroupBox();
		this.DiscountItemShowIndex = new System.Windows.Forms.NumericUpDown();
		this.lblDItemShowIndex = new System.Windows.Forms.Label();
		this.DiscountPrice = new System.Windows.Forms.NumericUpDown();
		this.lblDiscountPrice = new System.Windows.Forms.Label();
		this.lblEndDate = new System.Windows.Forms.Label();
		this.DiscountEndTime = new System.Windows.Forms.DateTimePicker();
		this.DiscountBeginTime = new System.Windows.Forms.DateTimePicker();
		this.lblStartDate = new System.Windows.Forms.Label();
		this.grpAdvanced = new System.Windows.Forms.GroupBox();
		this.LogoIcon = new System.Windows.Forms.ComboBox();
		this.BuyTypeMask = new System.Windows.Forms.ComboBox();
		this.PreviewPriority = new System.Windows.Forms.NumericUpDown();
		this.lblPreviewPriority = new System.Windows.Forms.Label();
		this.PriorityPreviewModel = new System.Windows.Forms.NumericUpDown();
		this.lblPPreviewModel = new System.Windows.Forms.Label();
		this.PreviewBackgroundPic = new System.Windows.Forms.NumericUpDown();
		this.lblBackgroundPic = new System.Windows.Forms.Label();
		this.lblExtraIcon = new System.Windows.Forms.Label();
		this.lblSellEnd = new System.Windows.Forms.Label();
		this.SellEndTime = new System.Windows.Forms.DateTimePicker();
		this.SellBeginTime = new System.Windows.Forms.DateTimePicker();
		this.lblSellStart = new System.Windows.Forms.Label();
		this.NewItemIndex = new System.Windows.Forms.NumericUpDown();
		this.lblNewItemIndex = new System.Windows.Forms.Label();
		this.sExtSearch = new System.Windows.Forms.TextBox();
		this.lblExtSearch = new System.Windows.Forms.Label();
		this.lblCurrency = new System.Windows.Forms.Label();
		this.grpDescription = new System.Windows.Forms.GroupBox();
		this.cmdPasteColorTag = new System.Windows.Forms.Button();
		this.ItemDescription = new System.Windows.Forms.TextBox();
		this.IsHide = new System.Windows.Forms.CheckBox();
		this.grpGoods = new System.Windows.Forms.GroupBox();
		this.ExpireDate = new System.Windows.Forms.NumericUpDown();
		this.lblDuration = new System.Windows.Forms.Label();
		this.Price = new System.Windows.Forms.NumericUpDown();
		this.lblPrice = new System.Windows.Forms.Label();
		this.lblItem = new System.Windows.Forms.Label();
		this.ItemName = new System.Windows.Forms.TextBox();
		this.ItemIcon = new System.Windows.Forms.PictureBox();
		this.Count = new System.Windows.Forms.NumericUpDown();
		this.ItemID = new System.Windows.Forms.NumericUpDown();
		this.lblAmount = new System.Windows.Forms.Label();
		this.FileIcon = new System.Windows.Forms.NumericUpDown();
		this.ShopIconPath = new System.Windows.Forms.TextBox();
		this.lblIcon = new System.Windows.Forms.Label();
		this.ID = new System.Windows.Forms.NumericUpDown();
		this.ShopItemIcon = new System.Windows.Forms.PictureBox();
		this.grpGift = new System.Windows.Forms.GroupBox();
		this.lblGift = new System.Windows.Forms.Label();
		this.GiftIcon = new System.Windows.Forms.PictureBox();
		this.GiftRate = new System.Windows.Forms.NumericUpDown();
		this.GiftID = new System.Windows.Forms.NumericUpDown();
		this.lblProb = new System.Windows.Forms.Label();
		this.CanGetConsumeScore = new System.Windows.Forms.CheckBox();
		this.sName = new System.Windows.Forms.TextBox();
		this.bwLoadShopIcons = new System.ComponentModel.BackgroundWorker();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.tmrItemsToolTip = new System.Windows.Forms.Timer(this.components);
		this.colordialog = new System.Windows.Forms.ColorDialog();
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.progress = new System.Windows.Forms.ToolStripProgressBar();
		this.staItemsCount = new System.Windows.Forms.ToolStripStatusLabel();
		this.staPathChanged = new System.Windows.Forms.ToolStripStatusLabel();
		this.staDescChanged = new System.Windows.Forms.ToolStripStatusLabel();
		this.staShopDirLuaChanged = new System.Windows.Forms.ToolStripStatusLabel();
		this.menuStrip_mainMenu.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwItems).BeginInit();
		this.contextMenuStrip_Items.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.Content.SuspendLayout();
		this.grpData.SuspendLayout();
		this.grpNextCategoriesContainsThisItem.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwItemCategories).BeginInit();
		this.contextMenuStrip_Categories.SuspendLayout();
		this.grpDiscount.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DiscountItemShowIndex).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DiscountPrice).BeginInit();
		this.grpAdvanced.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PreviewPriority).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PriorityPreviewModel).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.PreviewBackgroundPic).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.NewItemIndex).BeginInit();
		this.grpDescription.SuspendLayout();
		this.grpGoods.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ExpireDate).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Price).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ItemIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Count).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ItemID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.FileIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ShopItemIcon).BeginInit();
		this.grpGift.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GiftIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GiftRate).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.GiftID).BeginInit();
		this.statusStrip1.SuspendLayout();
		base.SuspendLayout();
		this.menuStrip_mainMenu.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.menuStrip_mainMenu.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.menuStrip_mainMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
		this.menuStrip_mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripMenuItem1 });
		this.menuStrip_mainMenu.Location = new System.Drawing.Point(0, 0);
		this.menuStrip_mainMenu.Name = "menuStrip_mainMenu";
		this.menuStrip_mainMenu.Padding = new System.Windows.Forms.Padding(0, 2, 2, 2);
		this.menuStrip_mainMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
		this.menuStrip_mainMenu.Size = new System.Drawing.Size(1102, 24);
		this.menuStrip_mainMenu.TabIndex = 0;
		this.menuStrip_mainMenu.Text = "Main menu";
		this.menuStrip_mainMenu.Visible = false;
		this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuOpen, this.mnuSave, this.toolStripMenuItem2, this.mnuExit });
		this.toolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Padding = new System.Windows.Forms.Padding(0);
		this.toolStripMenuItem1.Size = new System.Drawing.Size(36, 20);
		this.toolStripMenuItem1.Text = "File";
		this.toolStripMenuItem1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.mnuOpen.Image = (System.Drawing.Image)resources.GetObject("mnuOpen.Image");
		this.mnuOpen.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Name = "mnuOpen";
		this.mnuOpen.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		this.mnuOpen.Size = new System.Drawing.Size(181, 26);
		this.mnuOpen.Text = "Open";
		this.mnuOpen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Click += new System.EventHandler(mnuOpen_Click);
		this.mnuSave.Image = (System.Drawing.Image)resources.GetObject("mnuSave.Image");
		this.mnuSave.Name = "mnuSave";
		this.mnuSave.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.mnuSave.Size = new System.Drawing.Size(181, 26);
		this.mnuSave.Text = "Save";
		this.mnuSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuSave.Click += new System.EventHandler(mnuSave_Click);
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		this.toolStripMenuItem2.Size = new System.Drawing.Size(178, 6);
		this.mnuExit.Image = (System.Drawing.Image)resources.GetObject("mnuExit.Image");
		this.mnuExit.Name = "mnuExit";
		this.mnuExit.Size = new System.Drawing.Size(181, 26);
		this.mnuExit.Text = "Exit";
		this.cmdDeleteItem.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdDeleteItem.Enabled = false;
		this.cmdDeleteItem.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdDeleteItem.Image = (System.Drawing.Image)resources.GetObject("cmdDeleteItem.Image");
		this.cmdDeleteItem.Location = new System.Drawing.Point(237, 597);
		this.cmdDeleteItem.Name = "cmdDeleteItem";
		this.cmdDeleteItem.Size = new System.Drawing.Size(195, 25);
		this.cmdDeleteItem.TabIndex = 71;
		this.cmdDeleteItem.Text = "Delete";
		this.cmdDeleteItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteItem.UseVisualStyleBackColor = true;
		this.cmdDeleteItem.Click += new System.EventHandler(cmdDeleteItem_Click);
		this.cmdSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSearch.Image = (System.Drawing.Image)resources.GetObject("cmdSearch.Image");
		this.cmdSearch.Location = new System.Drawing.Point(402, 2);
		this.cmdSearch.Name = "cmdSearch";
		this.cmdSearch.Size = new System.Drawing.Size(30, 25);
		this.cmdSearch.TabIndex = 35;
		this.cmdSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSearch.UseVisualStyleBackColor = true;
		this.cmdSearch.Click += new System.EventHandler(cmdSearch_Click);
		this.txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSearch.BackColor = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtSearch.Location = new System.Drawing.Point(3, 3);
		this.txtSearch.Name = "txtSearch";
		this.txtSearch.Size = new System.Drawing.Size(396, 25);
		this.txtSearch.TabIndex = 34;
		this.txtSearch.Text = "Search: ID or Name";
		this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtSearch.Click += new System.EventHandler(txtSearch_Click);
		this.txtSearch.TextChanged += new System.EventHandler(txtSearch_TextChanged);
		this.txtSearch.DoubleClick += new System.EventHandler(txtSearch_DoubleClick);
		this.txtSearch.Enter += new System.EventHandler(txtSearch_Enter);
		this.txtSearch.Leave += new System.EventHandler(txtSearch_Leave);
		this.cmdAddItem.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdAddItem.Image = (System.Drawing.Image)resources.GetObject("cmdAddItem.Image");
		this.cmdAddItem.Location = new System.Drawing.Point(2, 597);
		this.cmdAddItem.Name = "cmdAddItem";
		this.cmdAddItem.Size = new System.Drawing.Size(206, 25);
		this.cmdAddItem.TabIndex = 33;
		this.cmdAddItem.Text = "Add";
		this.cmdAddItem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddItem.UseVisualStyleBackColor = true;
		this.cmdAddItem.Click += new System.EventHandler(cmdAddItem_Click);
		this.dgwItems.AllowUserToAddRows = false;
		this.dgwItems.AllowUserToDeleteRows = false;
		this.dgwItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgwItems.BackgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwItems.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwItems.Columns.AddRange(this.clmID, this.clmItemID, this.clm, this.clmName, this.clmPrice);
		this.dgwItems.ContextMenuStrip = this.contextMenuStrip_Items;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems.DefaultCellStyle = dataGridViewCellStyle;
		this.dgwItems.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
		this.dgwItems.GridColor = System.Drawing.Color.Silver;
		this.dgwItems.Location = new System.Drawing.Point(2, 33);
		this.dgwItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwItems.Name = "dgwItems";
		this.dgwItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwItems.RowHeadersVisible = false;
		this.dgwItems.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.dgwItems.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this.dgwItems.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwItems.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwItems.ShowCellToolTips = false;
		this.dgwItems.Size = new System.Drawing.Size(430, 562);
		this.dgwItems.TabIndex = 0;
		this.dgwItems.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgwItems_CellMouseEnter);
		this.dgwItems.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgwItems_CellMouseLeave);
		this.dgwItems.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgwItems_CellMouseMove);
		this.dgwItems.SelectionChanged += new System.EventHandler(dgwItems_SelectionChanged);
		this.dgwItems.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgwItems_SortCompare);
		this.dgwItems.MouseLeave += new System.EventHandler(dgwItems_MouseLeave);
		this.clmID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Silver;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmID.Frozen = true;
		this.clmID.HeaderText = "ID";
		this.clmID.MinimumWidth = 6;
		this.clmID.Name = "clmID";
		this.clmID.ReadOnly = true;
		this.clmID.Width = 40;
		this.clmItemID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this.clmItemID.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmItemID.Frozen = true;
		this.clmItemID.HeaderText = "ItemID";
		this.clmItemID.MinimumWidth = 6;
		this.clmItemID.Name = "clmItemID";
		this.clmItemID.ReadOnly = true;
		this.clmItemID.Width = 65;
		this.clm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clm.HeaderText = "";
		this.clm.MinimumWidth = 6;
		this.clm.Name = "clm";
		this.clm.ReadOnly = true;
		this.clm.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clm.Width = 20;
		this.clmName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.clmName.DefaultCellStyle = dataGridViewCellStyle6;
		this.clmName.HeaderText = "Name";
		this.clmName.MinimumWidth = 6;
		this.clmName.Name = "clmName";
		this.clmName.ReadOnly = true;
		this.clmName.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(0, 200, 0);
		this.clmPrice.DefaultCellStyle = dataGridViewCellStyle7;
		this.clmPrice.HeaderText = "Price";
		this.clmPrice.MinimumWidth = 6;
		this.clmPrice.Name = "clmPrice";
		this.clmPrice.ReadOnly = true;
		this.clmPrice.Width = 80;
		this.contextMenuStrip_Items.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.contextMenuStrip_Items.ImageScalingSize = new System.Drawing.Size(20, 20);
		this.contextMenuStrip_Items.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.mnuClone, this.mnuDelete, this.toolStripMenuItem3, this.mnuSetGoodsNameByItemName, this.mnuChangeCat, this.toolStripMenuItem4, this.mnuGoTo, this.toolStripMenuItem5, this.mnuExport, this.mnuImport });
		this.contextMenuStrip_Items.Name = "contextMenuStrip_Items";
		this.contextMenuStrip_Items.Size = new System.Drawing.Size(348, 204);
		this.mnuClone.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.mnuClone.Image = (System.Drawing.Image)resources.GetObject("mnuClone.Image");
		this.mnuClone.Name = "mnuClone";
		this.mnuClone.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
		this.mnuClone.Size = new System.Drawing.Size(347, 26);
		this.mnuClone.Text = "Clone";
		this.mnuClone.Click += new System.EventHandler(mnuClone_Click);
		this.mnuDelete.Image = (System.Drawing.Image)resources.GetObject("mnuDelete.Image");
		this.mnuDelete.Name = "mnuDelete";
		this.mnuDelete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
		this.mnuDelete.Size = new System.Drawing.Size(347, 26);
		this.mnuDelete.Text = "Delete";
		this.mnuDelete.Click += new System.EventHandler(mnuDelete_Click);
		this.toolStripMenuItem3.Name = "toolStripMenuItem3";
		this.toolStripMenuItem3.Size = new System.Drawing.Size(344, 6);
		this.mnuSetGoodsNameByItemName.Image = (System.Drawing.Image)resources.GetObject("mnuSetGoodsNameByItemName.Image");
		this.mnuSetGoodsNameByItemName.Name = "mnuSetGoodsNameByItemName";
		this.mnuSetGoodsNameByItemName.Size = new System.Drawing.Size(347, 26);
		this.mnuSetGoodsNameByItemName.Text = "Set goods name by item name";
		this.mnuSetGoodsNameByItemName.Click += new System.EventHandler(mnuSetGoodsNameByItemName_Click);
		this.mnuChangeCat.Image = (System.Drawing.Image)resources.GetObject("mnuChangeCat.Image");
		this.mnuChangeCat.Name = "mnuChangeCat";
		this.mnuChangeCat.Size = new System.Drawing.Size(347, 26);
		this.mnuChangeCat.Text = "Massive addition of elements in category";
		this.mnuChangeCat.Click += new System.EventHandler(mnuChangeCat_Click);
		this.toolStripMenuItem4.Name = "toolStripMenuItem4";
		this.toolStripMenuItem4.Size = new System.Drawing.Size(344, 6);
		this.mnuGoTo.Image = (System.Drawing.Image)resources.GetObject("mnuGoTo.Image");
		this.mnuGoTo.Name = "mnuGoTo";
		this.mnuGoTo.ShortcutKeys = System.Windows.Forms.Keys.G | System.Windows.Forms.Keys.Control;
		this.mnuGoTo.Size = new System.Drawing.Size(347, 26);
		this.mnuGoTo.Text = "Go to this element in main window";
		this.mnuGoTo.Click += new System.EventHandler(mnuGoTo_Click);
		this.toolStripMenuItem5.Name = "toolStripMenuItem5";
		this.toolStripMenuItem5.Size = new System.Drawing.Size(344, 6);
		this.mnuExport.Image = (System.Drawing.Image)resources.GetObject("mnuExport.Image");
		this.mnuExport.Name = "mnuExport";
		this.mnuExport.Size = new System.Drawing.Size(347, 26);
		this.mnuExport.Text = "Export";
		this.mnuExport.Click += new System.EventHandler(mnuExport_Click);
		this.mnuImport.Image = (System.Drawing.Image)resources.GetObject("mnuImport.Image");
		this.mnuImport.Name = "mnuImport";
		this.mnuImport.Size = new System.Drawing.Size(347, 26);
		this.mnuImport.Text = "Import";
		this.mnuImport.Click += new System.EventHandler(mnuImport_Click);
		this.txtGShopFN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShopFN.BackColor = System.Drawing.Color.White;
		this.txtGShopFN.Location = new System.Drawing.Point(94, 13);
		this.txtGShopFN.Name = "txtGShopFN";
		this.txtGShopFN.ReadOnly = true;
		this.txtGShopFN.Size = new System.Drawing.Size(720, 25);
		this.txtGShopFN.TabIndex = 36;
		this.txtGShopFN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmdSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSave.Enabled = false;
		this.cmdSave.Image = (System.Drawing.Image)resources.GetObject("cmdSave.Image");
		this.cmdSave.Location = new System.Drawing.Point(919, 12);
		this.cmdSave.Name = "cmdSave";
		this.cmdSave.Size = new System.Drawing.Size(144, 25);
		this.cmdSave.TabIndex = 38;
		this.cmdSave.Text = "Save all";
		this.cmdSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSave.UseVisualStyleBackColor = true;
		this.cmdSave.Click += new System.EventHandler(cmdSave_Click);
		this.cmdOpen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOpen.Image = (System.Drawing.Image)resources.GetObject("cmdOpen.Image");
		this.cmdOpen.Location = new System.Drawing.Point(816, 12);
		this.cmdOpen.Name = "cmdOpen";
		this.cmdOpen.Size = new System.Drawing.Size(102, 25);
		this.cmdOpen.TabIndex = 39;
		this.cmdOpen.Text = "Open";
		this.cmdOpen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOpen.UseVisualStyleBackColor = true;
		this.cmdOpen.Click += new System.EventHandler(cmdOpen_Click);
		this.lblGshopPath.AutoSize = true;
		this.lblGshopPath.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.lblGshopPath.Location = new System.Drawing.Point(7, 15);
		this.lblGshopPath.Name = "lblGshopPath";
		this.lblGshopPath.Size = new System.Drawing.Size(91, 20);
		this.lblGshopPath.TabIndex = 72;
		this.lblGshopPath.Text = "gshop.data:";
		this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.groupBox1.Controls.Add(this.cmdOpenOtherFiles);
		this.groupBox1.Controls.Add(this.lblGshopPath);
		this.groupBox1.Controls.Add(this.cmdOpen);
		this.groupBox1.Controls.Add(this.txtGShopFN);
		this.groupBox1.Controls.Add(this.cmdSave);
		this.groupBox1.Location = new System.Drawing.Point(3, -3);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(1097, 42);
		this.groupBox1.TabIndex = 80;
		this.groupBox1.TabStop = false;
		this.cmdOpenOtherFiles.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOpenOtherFiles.Image = (System.Drawing.Image)resources.GetObject("cmdOpenOtherFiles.Image");
		this.cmdOpenOtherFiles.Location = new System.Drawing.Point(1064, 12);
		this.cmdOpenOtherFiles.Name = "cmdOpenOtherFiles";
		this.cmdOpenOtherFiles.Size = new System.Drawing.Size(30, 25);
		this.cmdOpenOtherFiles.TabIndex = 73;
		this.cmdOpenOtherFiles.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOpenOtherFiles.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdOpenOtherFiles, "Select other files in settings");
		this.cmdOpenOtherFiles.UseVisualStyleBackColor = true;
		this.cmdOpenOtherFiles.Click += new System.EventHandler(cmdOpenOtherFiles_Click);
		this.Content.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Content.Controls.Add(this.cmdAddFromElements);
		this.Content.Controls.Add(this.grpData);
		this.Content.Controls.Add(this.dgwItems);
		this.Content.Controls.Add(this.cmdDeleteItem);
		this.Content.Controls.Add(this.cmdAddItem);
		this.Content.Controls.Add(this.cmdSearch);
		this.Content.Controls.Add(this.txtSearch);
		this.Content.Location = new System.Drawing.Point(3, 42);
		this.Content.Name = "Content";
		this.Content.Size = new System.Drawing.Size(1097, 626);
		this.Content.TabIndex = 81;
		this.cmdAddFromElements.Image = (System.Drawing.Image)resources.GetObject("cmdAddFromElements.Image");
		this.cmdAddFromElements.Location = new System.Drawing.Point(210, 597);
		this.cmdAddFromElements.Name = "cmdAddFromElements";
		this.cmdAddFromElements.Size = new System.Drawing.Size(24, 24);
		this.cmdAddFromElements.TabIndex = 111;
		this.cmdAddFromElements.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdAddFromElements, "Add goods from elements.data");
		this.cmdAddFromElements.UseVisualStyleBackColor = true;
		this.cmdAddFromElements.Click += new System.EventHandler(cmdAddFromElements_Click);
		this.grpData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpData.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.grpData.Controls.Add(this.grpNextCategoriesContainsThisItem);
		this.grpData.Controls.Add(this.grpDiscount);
		this.grpData.Controls.Add(this.grpAdvanced);
		this.grpData.Controls.Add(this.grpDescription);
		this.grpData.Controls.Add(this.IsHide);
		this.grpData.Controls.Add(this.grpGoods);
		this.grpData.Controls.Add(this.FileIcon);
		this.grpData.Controls.Add(this.ShopIconPath);
		this.grpData.Controls.Add(this.lblIcon);
		this.grpData.Controls.Add(this.ID);
		this.grpData.Controls.Add(this.ShopItemIcon);
		this.grpData.Controls.Add(this.grpGift);
		this.grpData.Controls.Add(this.CanGetConsumeScore);
		this.grpData.Controls.Add(this.sName);
		this.grpData.Location = new System.Drawing.Point(438, -7);
		this.grpData.Name = "grpData";
		this.grpData.Size = new System.Drawing.Size(653, 627);
		this.grpData.TabIndex = 73;
		this.grpData.TabStop = false;
		this.grpNextCategoriesContainsThisItem.Controls.Add(this.dgwItemCategories);
		this.grpNextCategoriesContainsThisItem.Location = new System.Drawing.Point(6, 147);
		this.grpNextCategoriesContainsThisItem.Name = "grpNextCategoriesContainsThisItem";
		this.grpNextCategoriesContainsThisItem.Size = new System.Drawing.Size(640, 94);
		this.grpNextCategoriesContainsThisItem.TabIndex = 121;
		this.grpNextCategoriesContainsThisItem.TabStop = false;
		this.grpNextCategoriesContainsThisItem.Text = "Goods is in the following categories";
		this.dgwItemCategories.AllowUserToAddRows = false;
		this.dgwItemCategories.AllowUserToDeleteRows = false;
		this.dgwItemCategories.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgwItemCategories.BackgroundColor = System.Drawing.Color.White;
		this.dgwItemCategories.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgwItemCategories.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwItemCategories.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwItemCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwItemCategories.ColumnHeadersVisible = false;
		this.dgwItemCategories.Columns.AddRange(this.column_category);
		this.dgwItemCategories.ContextMenuStrip = this.contextMenuStrip_Categories;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItemCategories.DefaultCellStyle = dataGridViewCellStyle8;
		this.dgwItemCategories.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
		this.dgwItemCategories.GridColor = System.Drawing.Color.Silver;
		this.dgwItemCategories.Location = new System.Drawing.Point(6, 18);
		this.dgwItemCategories.Margin = new System.Windows.Forms.Padding(0);
		this.dgwItemCategories.MultiSelect = false;
		this.dgwItemCategories.Name = "dgwItemCategories";
		this.dgwItemCategories.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItemCategories.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
		this.dgwItemCategories.RowHeadersVisible = false;
		this.dgwItemCategories.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwItemCategories.RowsDefaultCellStyle = dataGridViewCellStyle10;
		this.dgwItemCategories.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwItemCategories.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwItemCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwItemCategories.Size = new System.Drawing.Size(628, 69);
		this.dgwItemCategories.TabIndex = 109;
		this.dgwItemCategories.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwItemCategories_CellDoubleClick);
		this.column_category.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.column_category.DefaultCellStyle = dataGridViewCellStyle11;
		this.column_category.HeaderText = "Path to element";
		this.column_category.MinimumWidth = 6;
		this.column_category.Name = "column_category";
		this.column_category.ReadOnly = true;
		this.column_category.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.column_category.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.contextMenuStrip_Categories.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.contextMenuStrip_Categories.ImageScalingSize = new System.Drawing.Size(20, 20);
		this.contextMenuStrip_Categories.Items.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuChangeItemCategory, this.mnuDeleteItemCategory, this.csep1, this.mnuAddItemCategory });
		this.contextMenuStrip_Categories.Name = "contextMenuStrip_Items";
		this.contextMenuStrip_Categories.Size = new System.Drawing.Size(130, 88);
		this.contextMenuStrip_Categories.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip_Categories_Opening);
		this.mnuChangeItemCategory.Image = (System.Drawing.Image)resources.GetObject("mnuChangeItemCategory.Image");
		this.mnuChangeItemCategory.Name = "mnuChangeItemCategory";
		this.mnuChangeItemCategory.Size = new System.Drawing.Size(129, 26);
		this.mnuChangeItemCategory.Text = "Change";
		this.mnuChangeItemCategory.Click += new System.EventHandler(mnuChangeItemCategory_Click);
		this.mnuDeleteItemCategory.ForeColor = System.Drawing.Color.Red;
		this.mnuDeleteItemCategory.Image = (System.Drawing.Image)resources.GetObject("mnuDeleteItemCategory.Image");
		this.mnuDeleteItemCategory.Name = "mnuDeleteItemCategory";
		this.mnuDeleteItemCategory.Size = new System.Drawing.Size(129, 26);
		this.mnuDeleteItemCategory.Text = "Delete";
		this.mnuDeleteItemCategory.Click += new System.EventHandler(mnuDeleteItemCategory_Click);
		this.csep1.Name = "csep1";
		this.csep1.Size = new System.Drawing.Size(126, 6);
		this.mnuAddItemCategory.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.mnuAddItemCategory.Image = (System.Drawing.Image)resources.GetObject("mnuAddItemCategory.Image");
		this.mnuAddItemCategory.Name = "mnuAddItemCategory";
		this.mnuAddItemCategory.Size = new System.Drawing.Size(129, 26);
		this.mnuAddItemCategory.Text = "Add";
		this.mnuAddItemCategory.Click += new System.EventHandler(mnuAddItemCategory_Click);
		this.grpDiscount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpDiscount.Controls.Add(this.DiscountItemShowIndex);
		this.grpDiscount.Controls.Add(this.lblDItemShowIndex);
		this.grpDiscount.Controls.Add(this.DiscountPrice);
		this.grpDiscount.Controls.Add(this.lblDiscountPrice);
		this.grpDiscount.Controls.Add(this.lblEndDate);
		this.grpDiscount.Controls.Add(this.DiscountEndTime);
		this.grpDiscount.Controls.Add(this.DiscountBeginTime);
		this.grpDiscount.Controls.Add(this.lblStartDate);
		this.grpDiscount.Location = new System.Drawing.Point(214, 452);
		this.grpDiscount.Name = "grpDiscount";
		this.grpDiscount.Size = new System.Drawing.Size(432, 71);
		this.grpDiscount.TabIndex = 119;
		this.grpDiscount.TabStop = false;
		this.grpDiscount.Text = "Discount";
		this.DiscountItemShowIndex.BackColor = System.Drawing.SystemColors.Window;
		this.DiscountItemShowIndex.ForeColor = System.Drawing.Color.Black;
		this.DiscountItemShowIndex.Location = new System.Drawing.Point(354, 41);
		this.DiscountItemShowIndex.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.DiscountItemShowIndex.Name = "DiscountItemShowIndex";
		this.DiscountItemShowIndex.Size = new System.Drawing.Size(70, 25);
		this.DiscountItemShowIndex.TabIndex = 140;
		this.DiscountItemShowIndex.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DiscountItemShowIndex.ThousandsSeparator = true;
		this.DiscountItemShowIndex.ValueChanged += new System.EventHandler(DiscountItemShowIndex_ValueChanged);
		this.lblDItemShowIndex.Location = new System.Drawing.Point(242, 44);
		this.lblDItemShowIndex.Name = "lblDItemShowIndex";
		this.lblDItemShowIndex.Size = new System.Drawing.Size(105, 16);
		this.lblDItemShowIndex.TabIndex = 139;
		this.lblDItemShowIndex.Text = "ItemShowIndex:";
		this.lblDItemShowIndex.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.DiscountPrice.BackColor = System.Drawing.SystemColors.Window;
		this.DiscountPrice.ForeColor = System.Drawing.Color.Black;
		this.DiscountPrice.Location = new System.Drawing.Point(354, 17);
		this.DiscountPrice.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.DiscountPrice.Name = "DiscountPrice";
		this.DiscountPrice.Size = new System.Drawing.Size(70, 25);
		this.DiscountPrice.TabIndex = 138;
		this.DiscountPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DiscountPrice.ThousandsSeparator = true;
		this.DiscountPrice.ValueChanged += new System.EventHandler(DiscountPrice_ValueChanged);
		this.lblDiscountPrice.Location = new System.Drawing.Point(242, 20);
		this.lblDiscountPrice.Name = "lblDiscountPrice";
		this.lblDiscountPrice.Size = new System.Drawing.Size(108, 16);
		this.lblDiscountPrice.TabIndex = 137;
		this.lblDiscountPrice.Text = "Discount price:";
		this.lblDiscountPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblEndDate.Location = new System.Drawing.Point(9, 44);
		this.lblEndDate.Name = "lblEndDate";
		this.lblEndDate.Size = new System.Drawing.Size(65, 16);
		this.lblEndDate.TabIndex = 136;
		this.lblEndDate.Text = "To:";
		this.lblEndDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.DiscountEndTime.Location = new System.Drawing.Point(77, 42);
		this.DiscountEndTime.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.DiscountEndTime.MinDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.DiscountEndTime.Name = "DiscountEndTime";
		this.DiscountEndTime.Size = new System.Drawing.Size(154, 25);
		this.DiscountEndTime.TabIndex = 135;
		this.DiscountEndTime.Value = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.DiscountEndTime.ValueChanged += new System.EventHandler(DiscountEndTime_ValueChanged);
		this.DiscountBeginTime.Location = new System.Drawing.Point(77, 18);
		this.DiscountBeginTime.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.DiscountBeginTime.MinDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.DiscountBeginTime.Name = "DiscountBeginTime";
		this.DiscountBeginTime.Size = new System.Drawing.Size(154, 25);
		this.DiscountBeginTime.TabIndex = 134;
		this.DiscountBeginTime.Value = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.DiscountBeginTime.ValueChanged += new System.EventHandler(DiscountBeginTime_ValueChanged);
		this.lblStartDate.Location = new System.Drawing.Point(6, 21);
		this.lblStartDate.Name = "lblStartDate";
		this.lblStartDate.Size = new System.Drawing.Size(70, 16);
		this.lblStartDate.TabIndex = 128;
		this.lblStartDate.Text = "Starting from:";
		this.lblStartDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpAdvanced.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpAdvanced.Controls.Add(this.LogoIcon);
		this.grpAdvanced.Controls.Add(this.BuyTypeMask);
		this.grpAdvanced.Controls.Add(this.PreviewPriority);
		this.grpAdvanced.Controls.Add(this.lblPreviewPriority);
		this.grpAdvanced.Controls.Add(this.PriorityPreviewModel);
		this.grpAdvanced.Controls.Add(this.lblPPreviewModel);
		this.grpAdvanced.Controls.Add(this.PreviewBackgroundPic);
		this.grpAdvanced.Controls.Add(this.lblBackgroundPic);
		this.grpAdvanced.Controls.Add(this.lblExtraIcon);
		this.grpAdvanced.Controls.Add(this.lblSellEnd);
		this.grpAdvanced.Controls.Add(this.SellEndTime);
		this.grpAdvanced.Controls.Add(this.SellBeginTime);
		this.grpAdvanced.Controls.Add(this.lblSellStart);
		this.grpAdvanced.Controls.Add(this.NewItemIndex);
		this.grpAdvanced.Controls.Add(this.lblNewItemIndex);
		this.grpAdvanced.Controls.Add(this.sExtSearch);
		this.grpAdvanced.Controls.Add(this.lblExtSearch);
		this.grpAdvanced.Controls.Add(this.lblCurrency);
		this.grpAdvanced.Location = new System.Drawing.Point(6, 523);
		this.grpAdvanced.Name = "grpAdvanced";
		this.grpAdvanced.Size = new System.Drawing.Size(640, 100);
		this.grpAdvanced.TabIndex = 118;
		this.grpAdvanced.TabStop = false;
		this.grpAdvanced.Text = "Additional";
		this.LogoIcon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.LogoIcon.FormattingEnabled = true;
		this.LogoIcon.Items.AddRange(new object[5] { "No", "Adventure", "Glamour", "Masquerade", "Luxury" });
		this.LogoIcon.Location = new System.Drawing.Point(339, 45);
		this.LogoIcon.Name = "LogoIcon";
		this.LogoIcon.Size = new System.Drawing.Size(119, 25);
		this.LogoIcon.TabIndex = 150;
		this.LogoIcon.SelectedIndexChanged += new System.EventHandler(LogoIcon_SelectedIndexChanged);
		this.BuyTypeMask.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.BuyTypeMask.FormattingEnabled = true;
		this.BuyTypeMask.Items.AddRange(new object[3] { "Leaf of Ery", "Leaf of Spirit", "All leaves" });
		this.BuyTypeMask.Location = new System.Drawing.Point(339, 18);
		this.BuyTypeMask.Name = "BuyTypeMask";
		this.BuyTypeMask.Size = new System.Drawing.Size(119, 25);
		this.BuyTypeMask.TabIndex = 149;
		this.BuyTypeMask.SelectedIndexChanged += new System.EventHandler(BuyTypeMask_SelectedIndexChanged);
		this.PreviewPriority.BackColor = System.Drawing.SystemColors.Window;
		this.PreviewPriority.ForeColor = System.Drawing.Color.Black;
		this.PreviewPriority.Location = new System.Drawing.Point(567, 73);
		this.PreviewPriority.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.PreviewPriority.Name = "PreviewPriority";
		this.PreviewPriority.Size = new System.Drawing.Size(69, 25);
		this.PreviewPriority.TabIndex = 148;
		this.PreviewPriority.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PreviewPriority.ThousandsSeparator = true;
		this.PreviewPriority.ValueChanged += new System.EventHandler(PreviewPriority_ValueChanged);
		this.lblPreviewPriority.Location = new System.Drawing.Point(466, 76);
		this.lblPreviewPriority.Name = "lblPreviewPriority";
		this.lblPreviewPriority.Size = new System.Drawing.Size(99, 16);
		this.lblPreviewPriority.TabIndex = 147;
		this.lblPreviewPriority.Text = "PreviewPriority:";
		this.lblPreviewPriority.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.PriorityPreviewModel.BackColor = System.Drawing.SystemColors.Window;
		this.PriorityPreviewModel.ForeColor = System.Drawing.Color.Black;
		this.PriorityPreviewModel.Location = new System.Drawing.Point(339, 72);
		this.PriorityPreviewModel.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.PriorityPreviewModel.Name = "PriorityPreviewModel";
		this.PriorityPreviewModel.Size = new System.Drawing.Size(119, 25);
		this.PriorityPreviewModel.TabIndex = 146;
		this.PriorityPreviewModel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PriorityPreviewModel.ThousandsSeparator = true;
		this.PriorityPreviewModel.ValueChanged += new System.EventHandler(PriorityPreviewModel_ValueChanged);
		this.lblPPreviewModel.Location = new System.Drawing.Point(237, 75);
		this.lblPPreviewModel.Name = "lblPPreviewModel";
		this.lblPPreviewModel.Size = new System.Drawing.Size(98, 16);
		this.lblPPreviewModel.TabIndex = 145;
		this.lblPPreviewModel.Text = "PreviewModel:";
		this.lblPPreviewModel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.toolTip.SetToolTip(this.lblPPreviewModel, "PriorityPreviewModel");
		this.PreviewBackgroundPic.BackColor = System.Drawing.SystemColors.Window;
		this.PreviewBackgroundPic.ForeColor = System.Drawing.Color.Black;
		this.PreviewBackgroundPic.Location = new System.Drawing.Point(567, 46);
		this.PreviewBackgroundPic.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.PreviewBackgroundPic.Name = "PreviewBackgroundPic";
		this.PreviewBackgroundPic.Size = new System.Drawing.Size(69, 25);
		this.PreviewBackgroundPic.TabIndex = 144;
		this.PreviewBackgroundPic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PreviewBackgroundPic.ThousandsSeparator = true;
		this.PreviewBackgroundPic.ValueChanged += new System.EventHandler(PreviewBackgroundPic_ValueChanged);
		this.lblBackgroundPic.Location = new System.Drawing.Point(470, 48);
		this.lblBackgroundPic.Name = "lblBackgroundPic";
		this.lblBackgroundPic.Size = new System.Drawing.Size(92, 16);
		this.lblBackgroundPic.TabIndex = 143;
		this.lblBackgroundPic.Text = "BackgroundPic:";
		this.lblBackgroundPic.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.toolTip.SetToolTip(this.lblBackgroundPic, "PreviewBackgroundPic");
		this.lblExtraIcon.Location = new System.Drawing.Point(253, 48);
		this.lblExtraIcon.Name = "lblExtraIcon";
		this.lblExtraIcon.Size = new System.Drawing.Size(83, 16);
		this.lblExtraIcon.TabIndex = 141;
		this.lblExtraIcon.Text = "Additional icon:";
		this.lblExtraIcon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblSellEnd.Location = new System.Drawing.Point(6, 48);
		this.lblSellEnd.Name = "lblSellEnd";
		this.lblSellEnd.Size = new System.Drawing.Size(73, 16);
		this.lblSellEnd.TabIndex = 140;
		this.lblSellEnd.Text = "To:";
		this.lblSellEnd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.SellEndTime.Location = new System.Drawing.Point(83, 46);
		this.SellEndTime.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.SellEndTime.MinDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.SellEndTime.Name = "SellEndTime";
		this.SellEndTime.Size = new System.Drawing.Size(146, 25);
		this.SellEndTime.TabIndex = 139;
		this.SellEndTime.Value = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.SellEndTime.ValueChanged += new System.EventHandler(SellEndTime_ValueChanged);
		this.SellBeginTime.Location = new System.Drawing.Point(83, 21);
		this.SellBeginTime.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.SellBeginTime.MinDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.SellBeginTime.Name = "SellBeginTime";
		this.SellBeginTime.Size = new System.Drawing.Size(146, 25);
		this.SellBeginTime.TabIndex = 138;
		this.SellBeginTime.Value = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.SellBeginTime.ValueChanged += new System.EventHandler(SellBeginTime_ValueChanged);
		this.lblSellStart.Location = new System.Drawing.Point(3, 21);
		this.lblSellStart.Name = "lblSellStart";
		this.lblSellStart.Size = new System.Drawing.Size(78, 16);
		this.lblSellStart.TabIndex = 137;
		this.lblSellStart.Text = "In sale from:";
		this.lblSellStart.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.NewItemIndex.BackColor = System.Drawing.SystemColors.Window;
		this.NewItemIndex.ForeColor = System.Drawing.Color.Black;
		this.NewItemIndex.Location = new System.Drawing.Point(567, 19);
		this.NewItemIndex.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.NewItemIndex.Name = "NewItemIndex";
		this.NewItemIndex.Size = new System.Drawing.Size(69, 25);
		this.NewItemIndex.TabIndex = 122;
		this.NewItemIndex.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.NewItemIndex.ThousandsSeparator = true;
		this.NewItemIndex.ValueChanged += new System.EventHandler(NewItemIndex_ValueChanged);
		this.lblNewItemIndex.Location = new System.Drawing.Point(473, 21);
		this.lblNewItemIndex.Name = "lblNewItemIndex";
		this.lblNewItemIndex.Size = new System.Drawing.Size(92, 16);
		this.lblNewItemIndex.TabIndex = 121;
		this.lblNewItemIndex.Text = "NewItemIndex:";
		this.lblNewItemIndex.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.sExtSearch.Location = new System.Drawing.Point(83, 70);
		this.sExtSearch.Name = "sExtSearch";
		this.sExtSearch.Size = new System.Drawing.Size(146, 25);
		this.sExtSearch.TabIndex = 120;
		this.sExtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.sExtSearch.TextChanged += new System.EventHandler(sExtSearch_TextChanged);
		this.lblExtSearch.Location = new System.Drawing.Point(7, 73);
		this.lblExtSearch.Name = "lblExtSearch";
		this.lblExtSearch.Size = new System.Drawing.Size(72, 16);
		this.lblExtSearch.TabIndex = 119;
		this.lblExtSearch.Text = "Тег поиска:";
		this.lblExtSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblCurrency.Location = new System.Drawing.Point(258, 21);
		this.lblCurrency.Name = "lblCurrency";
		this.lblCurrency.Size = new System.Drawing.Size(76, 16);
		this.lblCurrency.TabIndex = 117;
		this.lblCurrency.Text = "Currency:";
		this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.grpDescription.Controls.Add(this.cmdPasteColorTag);
		this.grpDescription.Controls.Add(this.ItemDescription);
		this.grpDescription.Location = new System.Drawing.Point(6, 245);
		this.grpDescription.Name = "grpDescription";
		this.grpDescription.Size = new System.Drawing.Size(640, 203);
		this.grpDescription.TabIndex = 117;
		this.grpDescription.TabStop = false;
		this.grpDescription.Text = "Description";
		this.cmdPasteColorTag.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdPasteColorTag.Image = (System.Drawing.Image)resources.GetObject("cmdPasteColorTag.Image");
		this.cmdPasteColorTag.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdPasteColorTag.Location = new System.Drawing.Point(6, 17);
		this.cmdPasteColorTag.Name = "cmdPasteColorTag";
		this.cmdPasteColorTag.Size = new System.Drawing.Size(628, 23);
		this.cmdPasteColorTag.TabIndex = 108;
		this.cmdPasteColorTag.Text = "Insert color tag";
		this.cmdPasteColorTag.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdPasteColorTag.UseVisualStyleBackColor = true;
		this.cmdPasteColorTag.Click += new System.EventHandler(cmdPasteColorTag_Click);
		this.ItemDescription.AcceptsReturn = true;
		this.ItemDescription.AcceptsTab = true;
		this.ItemDescription.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ItemDescription.BackColor = System.Drawing.SystemColors.Window;
		this.ItemDescription.Location = new System.Drawing.Point(6, 42);
		this.ItemDescription.Multiline = true;
		this.ItemDescription.Name = "ItemDescription";
		this.ItemDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.ItemDescription.Size = new System.Drawing.Size(628, 155);
		this.ItemDescription.TabIndex = 106;
		this.ItemDescription.TextChanged += new System.EventHandler(ItemDescription_TextChanged);
		this.ItemDescription.MouseLeave += new System.EventHandler(ItemDescription_MouseLeave);
		this.ItemDescription.MouseMove += new System.Windows.Forms.MouseEventHandler(ItemDescription_MouseMove);
		this.IsHide.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		this.IsHide.ForeColor = System.Drawing.Color.Red;
		this.IsHide.Location = new System.Drawing.Point(564, 123);
		this.IsHide.Name = "IsHide";
		this.IsHide.Size = new System.Drawing.Size(86, 20);
		this.IsHide.TabIndex = 116;
		this.IsHide.Text = "Disabled";
		this.IsHide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.IsHide.UseVisualStyleBackColor = true;
		this.IsHide.CheckedChanged += new System.EventHandler(IsHide_CheckedChanged);
		this.grpGoods.Controls.Add(this.ExpireDate);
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
		this.grpGoods.Size = new System.Drawing.Size(554, 75);
		this.grpGoods.TabIndex = 115;
		this.grpGoods.TabStop = false;
		this.grpGoods.Text = "Goods";
		this.ExpireDate.BackColor = System.Drawing.SystemColors.Window;
		this.ExpireDate.ForeColor = System.Drawing.Color.Black;
		this.ExpireDate.Location = new System.Drawing.Point(446, 45);
		this.ExpireDate.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.ExpireDate.Name = "ExpireDate";
		this.ExpireDate.Size = new System.Drawing.Size(102, 25);
		this.ExpireDate.TabIndex = 120;
		this.ExpireDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ExpireDate.ThousandsSeparator = true;
		this.ExpireDate.ValueChanged += new System.EventHandler(ExpireDate_ValueChanged);
		this.lblDuration.Location = new System.Drawing.Point(348, 47);
		this.lblDuration.Name = "lblDuration";
		this.lblDuration.Size = new System.Drawing.Size(96, 16);
		this.lblDuration.TabIndex = 119;
		this.lblDuration.Text = "Duration:";
		this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Price.BackColor = System.Drawing.SystemColors.Window;
		this.Price.ForeColor = System.Drawing.Color.Black;
		this.Price.Location = new System.Drawing.Point(228, 45);
		this.Price.Maximum = new decimal(new int[4] { 900000000, 0, 0, 0 });
		this.Price.Name = "Price";
		this.Price.Size = new System.Drawing.Size(102, 25);
		this.Price.TabIndex = 118;
		this.Price.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Price.ThousandsSeparator = true;
		this.Price.ValueChanged += new System.EventHandler(Price_ValueChanged);
		this.lblPrice.Location = new System.Drawing.Point(183, 47);
		this.lblPrice.Name = "lblPrice";
		this.lblPrice.Size = new System.Drawing.Size(41, 16);
		this.lblPrice.TabIndex = 117;
		this.lblPrice.Text = "Price:";
		this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblItem.Location = new System.Drawing.Point(52, 19);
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
		this.ItemName.Location = new System.Drawing.Point(184, 17);
		this.ItemName.MaxLength = 32;
		this.ItemName.Name = "ItemName";
		this.ItemName.ReadOnly = true;
		this.ItemName.Size = new System.Drawing.Size(364, 27);
		this.ItemName.TabIndex = 115;
		this.ItemName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ItemIcon.BackColor = System.Drawing.Color.Transparent;
		this.ItemIcon.Cursor = System.Windows.Forms.Cursors.Hand;
		this.ItemIcon.Image = (System.Drawing.Image)resources.GetObject("ItemIcon.Image");
		this.ItemIcon.Location = new System.Drawing.Point(6, 22);
		this.ItemIcon.Name = "ItemIcon";
		this.ItemIcon.Size = new System.Drawing.Size(40, 40);
		this.ItemIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.ItemIcon.TabIndex = 100;
		this.ItemIcon.TabStop = false;
		this.ItemIcon.Click += new System.EventHandler(ItemIcon_Click);
		this.Count.BackColor = System.Drawing.SystemColors.Window;
		this.Count.ForeColor = System.Drawing.Color.Black;
		this.Count.Location = new System.Drawing.Point(113, 45);
		this.Count.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.Count.Name = "Count";
		this.Count.Size = new System.Drawing.Size(65, 25);
		this.Count.TabIndex = 114;
		this.Count.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Count.ThousandsSeparator = true;
		this.Count.ValueChanged += new System.EventHandler(Count_ValueChanged);
		this.ItemID.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.ItemID.ForeColor = System.Drawing.Color.Black;
		this.ItemID.Location = new System.Drawing.Point(113, 17);
		this.ItemID.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.ItemID.Name = "ItemID";
		this.ItemID.Size = new System.Drawing.Size(65, 25);
		this.ItemID.TabIndex = 96;
		this.ItemID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ItemID.ValueChanged += new System.EventHandler(ItemID_ValueChanged);
		this.ItemID.DoubleClick += new System.EventHandler(ItemID_DoubleClick);
		this.lblAmount.Location = new System.Drawing.Point(55, 47);
		this.lblAmount.Name = "lblAmount";
		this.lblAmount.Size = new System.Drawing.Size(56, 16);
		this.lblAmount.TabIndex = 113;
		this.lblAmount.Text = "Amount:";
		this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.FileIcon.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.FileIcon.ForeColor = System.Drawing.Color.Black;
		this.FileIcon.Location = new System.Drawing.Point(78, 39);
		this.FileIcon.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.FileIcon.Name = "FileIcon";
		this.FileIcon.Size = new System.Drawing.Size(59, 25);
		this.FileIcon.TabIndex = 112;
		this.FileIcon.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.FileIcon.ValueChanged += new System.EventHandler(FileIcon_ValueChanged);
		this.FileIcon.DoubleClick += new System.EventHandler(FileIcon_DoubleClick);
		this.ShopIconPath.Cursor = System.Windows.Forms.Cursors.Arrow;
		this.ShopIconPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.ShopIconPath.Location = new System.Drawing.Point(143, 41);
		this.ShopIconPath.Name = "ShopIconPath";
		this.ShopIconPath.ReadOnly = true;
		this.ShopIconPath.Size = new System.Drawing.Size(417, 23);
		this.ShopIconPath.TabIndex = 111;
		this.ShopIconPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ShopIconPath.DoubleClick += new System.EventHandler(ShopIconPath_DoubleClick);
		this.lblIcon.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.lblIcon.Location = new System.Drawing.Point(8, 42);
		this.lblIcon.Name = "lblIcon";
		this.lblIcon.Size = new System.Drawing.Size(64, 18);
		this.lblIcon.TabIndex = 110;
		this.lblIcon.Text = "Icon:";
		this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.ID.BackColor = System.Drawing.SystemColors.Window;
		this.ID.Font = new System.Drawing.Font("Segoe UI", 11f);
		this.ID.ForeColor = System.Drawing.Color.Black;
		this.ID.Location = new System.Drawing.Point(6, 10);
		this.ID.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.ID.Name = "ID";
		this.ID.Size = new System.Drawing.Size(66, 32);
		this.ID.TabIndex = 103;
		this.ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ID.ThousandsSeparator = true;
		this.ID.ValueChanged += new System.EventHandler(ID_ValueChanged);
		this.ShopItemIcon.BackColor = System.Drawing.Color.FromArgb(8, 16, 24);
		this.ShopItemIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.ShopItemIcon.Cursor = System.Windows.Forms.Cursors.Hand;
		this.ShopItemIcon.Location = new System.Drawing.Point(566, 40);
		this.ShopItemIcon.Name = "ShopItemIcon";
		this.ShopItemIcon.Size = new System.Drawing.Size(80, 80);
		this.ShopItemIcon.TabIndex = 102;
		this.ShopItemIcon.TabStop = false;
		this.ShopItemIcon.Click += new System.EventHandler(ShopItemIcon_Click);
		this.grpGift.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpGift.Controls.Add(this.lblGift);
		this.grpGift.Controls.Add(this.GiftIcon);
		this.grpGift.Controls.Add(this.GiftRate);
		this.grpGift.Controls.Add(this.GiftID);
		this.grpGift.Controls.Add(this.lblProb);
		this.grpGift.Location = new System.Drawing.Point(6, 452);
		this.grpGift.Name = "grpGift";
		this.grpGift.Size = new System.Drawing.Size(202, 71);
		this.grpGift.TabIndex = 116;
		this.grpGift.TabStop = false;
		this.grpGift.Text = "Gift";
		this.lblGift.Location = new System.Drawing.Point(52, 20);
		this.lblGift.Name = "lblGift";
		this.lblGift.Size = new System.Drawing.Size(61, 16);
		this.lblGift.TabIndex = 116;
		this.lblGift.Text = "Item:";
		this.lblGift.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.GiftIcon.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.GiftIcon.Cursor = System.Windows.Forms.Cursors.Hand;
		this.GiftIcon.Location = new System.Drawing.Point(6, 21);
		this.GiftIcon.Name = "GiftIcon";
		this.GiftIcon.Size = new System.Drawing.Size(40, 40);
		this.GiftIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
		this.GiftIcon.TabIndex = 100;
		this.GiftIcon.TabStop = false;
		this.GiftIcon.Click += new System.EventHandler(GiftIcon_Click);
		this.GiftRate.BackColor = System.Drawing.SystemColors.Window;
		this.GiftRate.DecimalPlaces = 5;
		this.GiftRate.ForeColor = System.Drawing.Color.Black;
		this.GiftRate.Location = new System.Drawing.Point(113, 42);
		this.GiftRate.Maximum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.GiftRate.Name = "GiftRate";
		this.GiftRate.Size = new System.Drawing.Size(82, 25);
		this.GiftRate.TabIndex = 114;
		this.GiftRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.GiftRate.ThousandsSeparator = true;
		this.GiftRate.ValueChanged += new System.EventHandler(GiftRate_ValueChanged);
		this.GiftID.BackColor = System.Drawing.Color.FromArgb(255, 255, 128);
		this.GiftID.ForeColor = System.Drawing.Color.Black;
		this.GiftID.Location = new System.Drawing.Point(113, 18);
		this.GiftID.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.GiftID.Name = "GiftID";
		this.GiftID.Size = new System.Drawing.Size(82, 25);
		this.GiftID.TabIndex = 96;
		this.GiftID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.GiftID.ValueChanged += new System.EventHandler(GiftID_ValueChanged);
		this.GiftID.DoubleClick += new System.EventHandler(GiftID_DoubleClick);
		this.lblProb.Location = new System.Drawing.Point(55, 44);
		this.lblProb.Name = "lblProb";
		this.lblProb.Size = new System.Drawing.Size(57, 16);
		this.lblProb.TabIndex = 113;
		this.lblProb.Text = "Chance:";
		this.lblProb.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CanGetConsumeScore.AutoSize = true;
		this.CanGetConsumeScore.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.CanGetConsumeScore.Location = new System.Drawing.Point(631, 18);
		this.CanGetConsumeScore.Name = "CanGetConsumeScore";
		this.CanGetConsumeScore.Size = new System.Drawing.Size(18, 17);
		this.CanGetConsumeScore.TabIndex = 109;
		this.toolTip.SetToolTip(this.CanGetConsumeScore, "CanGetConsumeScore");
		this.CanGetConsumeScore.UseVisualStyleBackColor = true;
		this.CanGetConsumeScore.CheckedChanged += new System.EventHandler(CanGetConsumeScore_CheckedChanged);
		this.sName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.sName.BackColor = System.Drawing.SystemColors.Window;
		this.sName.Font = new System.Drawing.Font("Segoe UI", 11f);
		this.sName.ForeColor = System.Drawing.Color.Black;
		this.sName.Location = new System.Drawing.Point(78, 10);
		this.sName.MaxLength = 32;
		this.sName.Name = "sName";
		this.sName.Size = new System.Drawing.Size(547, 32);
		this.sName.TabIndex = 99;
		this.sName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.sName.TextChanged += new System.EventHandler(sName_TextChanged);
		this.bwLoadShopIcons.DoWork += new System.ComponentModel.DoWorkEventHandler(bwLoadShopIcons_DoWork);
		this.bwLoadShopIcons.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(bwLoadShopIcons_RunWorkerCompleted);
		this.tmrItemsToolTip.Interval = 200;
		this.tmrItemsToolTip.Tick += new System.EventHandler(tmrItemsToolTip_Tick);
		this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
		this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.progress, this.staItemsCount, this.staPathChanged, this.staDescChanged, this.staShopDirLuaChanged });
		this.statusStrip1.Location = new System.Drawing.Point(0, 664);
		this.statusStrip1.Name = "statusStrip1";
		this.statusStrip1.Size = new System.Drawing.Size(1102, 24);
		this.statusStrip1.TabIndex = 82;
		this.statusStrip1.Text = "statusStrip1";
		this.progress.Name = "progress";
		this.progress.Size = new System.Drawing.Size(1080, 16);
		this.staItemsCount.Name = "staItemsCount";
		this.staItemsCount.Size = new System.Drawing.Size(97, 20);
		this.staItemsCount.Spring = true;
		this.staItemsCount.Text = "Total items: 0";
		this.staItemsCount.Visible = false;
		this.staPathChanged.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.staPathChanged.Name = "staPathChanged";
		this.staPathChanged.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.staPathChanged.Size = new System.Drawing.Size(160, 20);
		this.staPathChanged.Spring = true;
		this.staPathChanged.Text = "File path.data changed";
		this.staPathChanged.ToolTipText = "Click \"Save all\" to save these files";
		this.staPathChanged.Visible = false;
		this.staDescChanged.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.staDescChanged.Name = "staDescChanged";
		this.staDescChanged.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.staDescChanged.Size = new System.Drawing.Size(179, 20);
		this.staDescChanged.Spring = true;
		this.staDescChanged.Text = "File shopdesc.txt changed";
		this.staDescChanged.ToolTipText = "Click \"Save all\" to save these files";
		this.staDescChanged.Visible = false;
		this.staShopDirLuaChanged.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.staShopDirLuaChanged.Name = "staShopDirLuaChanged";
		this.staShopDirLuaChanged.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this.staShopDirLuaChanged.Size = new System.Drawing.Size(170, 20);
		this.staShopDirLuaChanged.Spring = true;
		this.staShopDirLuaChanged.Text = "File shopdir.lua changed";
		this.staShopDirLuaChanged.ToolTipText = "Click \"Save all\" to save these files";
		this.staShopDirLuaChanged.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(1102, 688);
		base.Controls.Add(this.statusStrip1);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.Content);
		base.Controls.Add(this.menuStrip_mainMenu);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip_mainMenu;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Name = "GShopEditor_FW";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Rody's Angelica Editor :: GShop";
		base.Activated += new System.EventHandler(GShopEditor_FW_Activated);
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(GShopEditor_FormClosing);
		base.Shown += new System.EventHandler(GShopEditor_Shown);
		this.menuStrip_mainMenu.ResumeLayout(false);
		this.menuStrip_mainMenu.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwItems).EndInit();
		this.contextMenuStrip_Items.ResumeLayout(false);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.Content.ResumeLayout(false);
		this.Content.PerformLayout();
		this.grpData.ResumeLayout(false);
		this.grpData.PerformLayout();
		this.grpNextCategoriesContainsThisItem.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgwItemCategories).EndInit();
		this.contextMenuStrip_Categories.ResumeLayout(false);
		this.grpDiscount.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.DiscountItemShowIndex).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DiscountPrice).EndInit();
		this.grpAdvanced.ResumeLayout(false);
		this.grpAdvanced.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PreviewPriority).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PriorityPreviewModel).EndInit();
		((System.ComponentModel.ISupportInitialize)this.PreviewBackgroundPic).EndInit();
		((System.ComponentModel.ISupportInitialize)this.NewItemIndex).EndInit();
		this.grpDescription.ResumeLayout(false);
		this.grpDescription.PerformLayout();
		this.grpGoods.ResumeLayout(false);
		this.grpGoods.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ExpireDate).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Price).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ItemIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Count).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ItemID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.FileIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ShopItemIcon).EndInit();
		this.grpGift.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GiftIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GiftRate).EndInit();
		((System.ComponentModel.ISupportInitialize)this.GiftID).EndInit();
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void mnuOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void GShopEditor_Shown(object sender, EventArgs e)
	{
		bool fileLoaded = DataFiles.GShop.FileLoaded;
		Content.Enabled = fileLoaded;
		if (!DataFiles.GShop.FileLoaded)
		{
			string text = CommonStorage.Params.GShopPath;
			if (text == "")
			{
				string settingName = "LastGShopFN";
				string section = "GShopEditor_FW";
				text = CommonStorage.Profile.GetSetting(section, settingName, "");
			}
			DataFiles.GShop.Load(text, PW_GSHOP_VERSION.AUTO, 0);
		}
		eListCollection eListCollection2 = eLC;
		if (eListCollection2 != null && eListCollection2.Game == GAMES.FW)
		{
			WindowLoaded = true;
			if (DataFiles.GShop.FileLoaded && dgwItems.RowCount == 0)
			{
				LoadItems();
				LoadDescriptions();
				LoadCategories();
				string fileName = DataFiles.GShop.FileName;
				txtGShopFN.Text = fileName;
				LoadShopIcons();
				bGShopOpened = true;
			}
			LoadingComplete = true;
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(200);
			Close();
		}
	}

	private void LoadItems()
	{
		IsFileChanged = false;
		cmdSave.Enabled = false;
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
		}
		staItemsCount.Visible = false;
		progress.Visible = true;
		dgwItems.Rows.Clear();
		DataGridViewRow[] array = new DataGridViewRow[(nint)DataFiles.GShop.Items.LongLength];
		int num = 0;
		if (0 < (nint)DataFiles.GShop.Items.LongLength)
		{
			do
			{
				array[num] = CreateRow(num);
				int value = (int)((double)(float)num / (double)(float)(nint)DataFiles.GShop.Items.LongLength * 90.0);
				progress.Value = value;
				Application.DoEvents();
				num++;
			}
			while (num < (nint)DataFiles.GShop.Items.LongLength);
		}
		dgwItems.Rows.AddRange(array);
		progress.Value = 100;
		dgwItems.Focus();
		RefreshStatus();
		progress.Visible = false;
		staItemsCount.Visible = true;
		GC.KeepAlive(this);
	}

	private void RefreshSelectedRows()
	{
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				RefreshRow(dgwItems.SelectedRows[num].Index);
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		GC.KeepAlive(this);
	}

	private void RefreshRow(int RowIndex)
	{
		int itemIndex = (int)dgwItems.Rows[RowIndex].Tag;
		SetRowData(dgwItems.Rows[RowIndex], itemIndex);
		GC.KeepAlive(this);
	}

	private DataGridViewRow CreateRow(int ItemIndex)
	{
		DataGridViewRow dataGridViewRow = new DataGridViewRow();
		dataGridViewRow.Resizable = DataGridViewTriState.False;
		SetRowData(dataGridViewRow, ItemIndex);
		return dataGridViewRow;
	}

	private void SetRowData(DataGridViewRow Row, int ItemIndex)
	{
		string text = DataFiles.GShop.Items[ItemIndex].sName;
		Color foreColor = Color.FromArgb(255, 237, 165);
		Image value = eLC.Icons.GetIcon("", IsTga: false, 20);
		GSHOP_ITEM_FW gSHOP_ITEM_FW = (GSHOP_ITEM_FW)DataFiles.GShop.Items[ItemIndex];
		int itemID = gSHOP_ITEM_FW.ItemID;
		eListCollection eListCollection2 = eLC;
		int[] mattersLists = eListCollection2.MattersLists;
		eListCollection eListCollection3 = eListCollection2;
		ITEMPOS itemPos = eListCollection3.FindItemPos(mattersLists, itemID);
		ITEMINFO itemInfo = eListCollection3.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		DataFiles.GShop.Items[ItemIndex].ItemInfo = itemInfo;
		if (itemInfo != null)
		{
			Color white = Color.White;
			if (itemInfo.color != white)
			{
				foreColor = itemInfo.color;
			}
			value = eLC.Icons.GetIcon(itemInfo.IconName, IsTga: false, 20);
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
			}
			string text3 = "]";
			text = string.Concat(text, string.Concat(" [" + text2, text3));
		}
		if (gSHOP_ITEM_FW.IsHide != 0)
		{
			foreColor = Color.Gray;
		}
		if (Row.Cells.Count == 0)
		{
			Row.CreateCells(dgwItems);
		}
		int iD = gSHOP_ITEM_FW.ID;
		Row.Cells[0].Value = iD.ToString();
		int num = itemID;
		Row.Cells[1].Value = num.ToString();
		Row.Cells[2].Value = value;
		Row.Cells[3].Value = text;
		int price = gSHOP_ITEM_FW.Price;
		string text4 = "N0";
		Row.Cells[4].Value = price.ToString(text4);
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn = clmName;
		Row.Cells[3].Style.Font = dataGridViewTextBoxColumn.DefaultCellStyle.Font;
		Row.Cells[3].Style.ForeColor = foreColor;
		DataGridViewTextBoxColumn dataGridViewTextBoxColumn2 = clmPrice;
		Row.Cells[4].Style.Font = dataGridViewTextBoxColumn2.DefaultCellStyle.Font;
		Row.Tag = ItemIndex;
		GC.KeepAlive(this);
	}

	private void SetBackColor(Control.ControlCollection Controls, Color color)
	{
		foreach (Control Control in Controls)
		{
			Color color2 = Color.FromArgb(255, 255, 128);
			if (!(Control.BackColor == color2))
			{
				string text = "System.Windows.Forms.NumericUpDown";
				if (Control.GetType().ToString() == text)
				{
					Control.BackColor = color;
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwItems_SelectionChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		byte b = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		byte b2 = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpData.Enabled = b2 != 0;
		if (dgwItems.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		object[] vars = new object[3]
		{
			dgwItems.SelectedRows[0].Index,
			dgwItems.SelectedRows.Count,
			dgwItems.RowCount
		};
		string headerText = TextStorage.TEXTS._GetText(162, 0, vars);
		clmName.HeaderText = headerText;
		DataGridView dataGridView = dgwItems;
		DataGridView dataGridView2 = dgwItems;
		SelectedItem = (int)dataGridView2.Rows[dataGridView.SelectedRows[0].Index].Tag;
		if (dgwItems.SelectedRows.Count > 1)
		{
			Color white = Color.White;
			if (ID.BackColor == white)
			{
				Color color = Color.FromArgb(220, 255, 255);
				SetBackColor(grpData.Controls, color);
			}
			mnuChangeCat.Visible = false;
			GC.KeepAlive(this);
			return;
		}
		Color white2 = Color.White;
		if (ID.BackColor != white2)
		{
			Color white3 = Color.White;
			SetBackColor(grpData.Controls, white3);
		}
		mnuChangeCat.Visible = true;
		DontChange = true;
		int selectedItem = SelectedItem;
		decimal value = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).ID;
		ID.Value = value;
		int selectedItem2 = SelectedItem;
		GSHOP_ITEM[] items = DataFiles.GShop.Items;
		sName.Text = ((GSHOP_ITEM_FW)items[selectedItem2]).sName;
		int selectedItem3 = SelectedItem;
		decimal value2 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem3]).FileIcon;
		FileIcon.Value = value2;
		int selectedItem4 = SelectedItem;
		decimal value3 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem4]).ItemID;
		ItemID.Value = value3;
		int selectedItem5 = SelectedItem;
		decimal value4 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem5]).Count;
		Count.Value = value4;
		int selectedItem6 = SelectedItem;
		byte b3 = ((((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem6]).IsHide == 1) ? ((byte)1) : ((byte)0));
		IsHide.Checked = b3 != 0;
		int selectedItem7 = SelectedItem;
		byte b4 = ((((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem7]).CanGetConsumeScore == 1) ? ((byte)1) : ((byte)0));
		CanGetConsumeScore.Checked = b4 != 0;
		int selectedItem8 = SelectedItem;
		decimal value5 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem8]).GiftID;
		GiftID.Value = value5;
		int selectedItem9 = SelectedItem;
		decimal value6 = (decimal)((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem9]).GiftRate;
		GiftRate.Value = value6;
		int selectedItem10 = SelectedItem;
		if (((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem10]).BuyTypeMask == 1)
		{
			BuyTypeMask.SelectedIndex = 0;
		}
		else
		{
			int selectedItem11 = SelectedItem;
			if (((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem11]).BuyTypeMask == 8)
			{
				BuyTypeMask.SelectedIndex = 1;
			}
			else
			{
				int selectedItem12 = SelectedItem;
				if (((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem12]).BuyTypeMask == 9)
				{
					BuyTypeMask.SelectedIndex = 2;
				}
			}
		}
		int selectedItem13 = SelectedItem;
		decimal value7 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem13]).Price;
		Price.Value = value7;
		int selectedItem14 = SelectedItem;
		decimal value8 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem14]).ExpireDate;
		ExpireDate.Value = value8;
		int selectedItem15 = SelectedItem;
		GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
		sExtSearch.Text = ((GSHOP_ITEM_FW)items2[selectedItem15]).sExtSearch;
		int selectedItem16 = SelectedItem;
		decimal value9 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem16]).NewItemIndex;
		NewItemIndex.Value = value9;
		int selectedItem17 = SelectedItem;
		DateTime value10 = RAE.RSGlobal.Timestamp2DateTime(((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem17]).SellBeginTime);
		SellBeginTime.Value = value10;
		int selectedItem18 = SelectedItem;
		DateTime value11 = RAE.RSGlobal.Timestamp2DateTime(((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem18]).SellEndTime);
		SellEndTime.Value = value11;
		int selectedItem19 = SelectedItem;
		DateTime value12 = RAE.RSGlobal.Timestamp2DateTime(((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem19]).DiscountBeginTime);
		DiscountBeginTime.Value = value12;
		int selectedItem20 = SelectedItem;
		DateTime value13 = RAE.RSGlobal.Timestamp2DateTime(((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem20]).DiscountEndTime);
		DiscountEndTime.Value = value13;
		int selectedItem21 = SelectedItem;
		decimal value14 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem21]).DiscountPrice;
		DiscountPrice.Value = value14;
		int selectedItem22 = SelectedItem;
		GSHOP_ITEM[] items3 = DataFiles.GShop.Items;
		LogoIcon.SelectedIndex = ((GSHOP_ITEM_FW)items3[selectedItem22]).LogoIcon;
		int selectedItem23 = SelectedItem;
		decimal value15 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem23]).PreviewBackgroundPic;
		PreviewBackgroundPic.Value = value15;
		int selectedItem24 = SelectedItem;
		decimal value16 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem24]).PreviewPriority;
		PreviewPriority.Value = value16;
		int selectedItem25 = SelectedItem;
		decimal value17 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem25]).DiscountItemShowIndex;
		DiscountItemShowIndex.Value = value17;
		int selectedItem26 = SelectedItem;
		decimal value18 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem26]).PriorityPreviewModel;
		PriorityPreviewModel.Value = value18;
		DontChange = false;
	}

	private void RefreshItems()
	{
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				RefreshRow(dgwItems.SelectedRows[num].Index);
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		GC.KeepAlive(this);
	}

	private void cmdAddItem_Click(object sender, EventArgs e)
	{
		AddItem();
	}

	private void AddItem()
	{
		int count = dgwItems.SelectedRows.Count;
		if (count > 0)
		{
			int[] array = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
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
					dgwItems.Rows.Add(CreateRow(itemIndex));
					num3++;
				}
				while (num3 < count);
			}
			DontChange = true;
			dgwItems.ClearSelection();
			DontChange = false;
			int rowIndex = dgwItems.RowCount - 1;
			dgwItems.CurrentCell = dgwItems[1, rowIndex];
			int num4 = dgwItems.RowCount - count;
			if (num4 < dgwItems.RowCount)
			{
				do
				{
					dgwItems.Rows[num4].Selected = true;
					num4++;
				}
				while (num4 < dgwItems.RowCount);
			}
		}
		byte b = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		FileChanged();
	}

	private void cmdDeleteItem_Click(object sender, EventArgs e)
	{
		DeleteItems();
	}

	private void DeleteItems()
	{
		int count = dgwItems.SelectedRows.Count;
		if (count <= 0)
		{
			return;
		}
		int[] array = new int[count];
		int num = 0;
		if (0 < count)
		{
			do
			{
				array[num] = dgwItems.SelectedRows[num].Index;
				num++;
			}
			while (num < count);
		}
		DontChange = true;
		Array.Sort(array);
		int num2 = count - 1;
		if (num2 >= 0)
		{
			while ((nint)DataFiles.GShop.Items.LongLength != 1)
			{
				int index = array[num2];
				int num3 = (int)dgwItems.Rows[index].Tag;
				DataFiles.GShop.DeleteItem(num3);
				int index2 = array[num2];
				dgwItems.Rows.RemoveAt(index2);
				int num4 = 0;
				if (0 < (nint)DataFiles.GShop.Items.LongLength)
				{
					do
					{
						if ((int)dgwItems.Rows[num4].Tag >= num3)
						{
							int num5 = (int)dgwItems.Rows[num4].Tag - 1;
							dgwItems.Rows[num4].Tag = num5;
						}
						num4++;
					}
					while (num4 < (nint)DataFiles.GShop.Items.LongLength);
				}
				num2--;
				if (num2 < 0)
				{
					break;
				}
			}
		}
		DontChange = false;
		dgwItems_SelectionChanged(null, null);
		FileChanged();
	}

	private void txtItemID_DoubleClick(object sender, EventArgs e)
	{
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.bMultiSelect = false;
		CStorage.ResetBuffer();
		ItemsWindow1.ShowDialog(this);
		if (CommonStorage.sData != null)
		{
			ItemID.Text = CommonStorage.sData;
		}
		GC.KeepAlive(this);
	}

	private void Save()
	{
		DataFiles.GShop.Save();
		PATH_DATA pathData = eLC.PathData;
		if (pathData.FileChanged)
		{
			pathData.Save();
		}
		ITEM_EXT_DESC descriptions = Descriptions;
		if (descriptions != null && descriptions.FileChanged)
		{
			descriptions.Save(descriptions.fn, IsSaveAs: false);
		}
		ShopDirLua categories = Categories;
		if (categories != null && categories.FileChanged)
		{
			categories.Save();
		}
		IsFileChanged = false;
		RefreshStatus();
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
		cmdSave.Enabled = true;
		IsFileChanged = true;
	}

	private void cmdDefault_Click(object sender, EventArgs e)
	{
		dgwItems.Focus();
		GC.KeepAlive(this);
	}

	private void cmdOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void Open()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "File gshop.data|gshop.data|data files (*.data)|*.data|All files (*.*)|*.*";
		openFileDialog.FileName = "gshop.data";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			LoadFile(openFileDialog.FileName);
		}
		GC.KeepAlive(this);
	}

	public void LoadFile(string fn)
	{
		txtGShopFN.Text = fn;
		LoadingComplete = false;
		DataFiles.GShop.Load(fn, PW_GSHOP_VERSION.AUTO, 0);
		bool fileLoaded = DataFiles.GShop.FileLoaded;
		Content.Enabled = fileLoaded;
		LoadItems();
		LoadDescriptions();
		LoadCategories();
		LoadShopIcons();
		LoadingComplete = true;
		if (eLC.Params.GShopPath == "")
		{
			eLC.Params.GShopPath = fn;
			object gShopPath = eLC.Params.GShopPath;
			string settingName = "GShopPath";
			SettingsClass profile = CommonStorage.Profile;
			profile.SaveSetting(profile.DefaultSection, settingName, gShopPath);
		}
		GC.KeepAlive(this);
	}

	private void txtSearch_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdSearch;
	}

	private void txtSearch_Leave(object sender, EventArgs e)
	{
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
			if (txtSearch.TextLength < 3)
			{
				Color backColor = Color.FromArgb(220, 255, 255);
				txtSearch.BackColor = backColor;
			}
			if (txtSearch.TextLength > 3 || global::RSGlobal.RSGlobal.IsUIntFast(txtSearch.Text))
			{
				FindItem(FromBegin: true);
			}
		}
	}

	private void FindItem([MarshalAs(UnmanagedType.U1)] bool FromBegin)
	{
		if (RAE.RSGlobal.antirecurse_FindItem)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_FindItem = true;
		string text = txtSearch.Text.ToLowerInvariant();
		bool flag = false;
		int num = 0;
		if (global::RSGlobal.RSGlobal.IsUIntFast(text))
		{
			flag = true;
			num = Convert.ToInt32(text);
		}
		int num2 = 0;
		if (!FromBegin)
		{
			int[] array = new int[dgwItems.SelectedRows.Count];
			int num3 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					array[num3] = dgwItems.SelectedRows[num3].Index;
					num3++;
				}
				while (num3 < (nint)array.LongLength);
			}
			Array.Sort(array);
			num2 = array[(nint)array.LongLength - 1] + 1;
		}
		int num4 = -1;
		int num5 = num2;
		if (num2 < (nint)DataFiles.GShop.Items.LongLength)
		{
			while (true)
			{
				int num6 = (int)dgwItems.Rows[num5].Tag;
				GSHOP_ITEM_FW gSHOP_ITEM_FW = (GSHOP_ITEM_FW)DataFiles.GShop.Items[num6];
				if (!flag)
				{
					if (RAE.RSGlobal.ContainsIgnoreCase(gSHOP_ITEM_FW.sName, text))
					{
						break;
					}
					ITEMINFO itemInfo = gSHOP_ITEM_FW.ItemInfo;
					if (itemInfo != null && RAE.RSGlobal.ContainsIgnoreCase(itemInfo.name, text))
					{
						goto IL_0241;
					}
					if (RAE.RSGlobal.ContainsIgnoreCase(gSHOP_ITEM_FW.sExtSearch, text))
					{
						goto IL_0248;
					}
				}
				else
				{
					if (gSHOP_ITEM_FW.ID == num)
					{
						goto IL_01f1;
					}
					ITEMINFO itemInfo2 = gSHOP_ITEM_FW.ItemInfo;
					if (itemInfo2 != null && itemInfo2.id == num)
					{
						goto IL_024f;
					}
				}
				num5++;
				if (num5 < (nint)DataFiles.GShop.Items.LongLength)
				{
					continue;
				}
				goto IL_0231;
			}
			num4 = num5;
		}
		goto IL_0256;
		IL_0241:
		num4 = num5;
		goto IL_0256;
		IL_01f8:
		if (!FromBegin)
		{
			FindItem(FromBegin: true);
		}
		else
		{
			Color backColor = Color.FromArgb(255, 100, 100);
			txtSearch.BackColor = backColor;
		}
		goto IL_029d;
		IL_0256:
		RAE.RSGlobal.antirecurse_FindItem = false;
		if (num4 <= -1)
		{
			goto IL_01f8;
		}
		SelectRow(num4);
		Color backColor2 = Color.FromArgb(220, 255, 255);
		txtSearch.BackColor = backColor2;
		goto IL_029d;
		IL_01f1:
		num4 = num5;
		goto IL_0256;
		IL_0231:
		RAE.RSGlobal.antirecurse_FindItem = false;
		goto IL_01f8;
		IL_029d:
		GC.KeepAlive(this);
		return;
		IL_024f:
		num4 = num5;
		goto IL_0256;
		IL_0248:
		num4 = num5;
		goto IL_0256;
	}

	public void SelectItem(int ItemIndex)
	{
		int itemRowIndex = GetItemRowIndex(ItemIndex);
		if (itemRowIndex > -1)
		{
			SelectRow(itemRowIndex);
		}
	}

	public void SelectRow(int RowIndex)
	{
		DontChange = true;
		dgwItems.ClearSelection();
		DontChange = false;
		dgwItems.CurrentCell = dgwItems[1, RowIndex];
		dgwItems.Rows[RowIndex].Selected = true;
		GC.KeepAlive(this);
	}

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		FindItem(FromBegin: false);
	}

	private void GShopEditor_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing)
		{
			e.Cancel = true;
		}
		Hide();
		if (!ElementsWindow.Visible)
		{
			RAE.RSGlobal.End(null, null);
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
			object shopDescPath = eLC.Params.ShopDescPath;
			string settingName2 = "ShopDescPath";
			SettingsClass profile2 = CommonStorage.Profile;
			profile2.SaveSetting(profile2.DefaultSection, settingName2, shopDescPath);
			object shopdirLua = eLC.Params.ShopdirLua;
			string settingName3 = "ShopdirLua";
			SettingsClass profile3 = CommonStorage.Profile;
			profile3.SaveSetting(profile3.DefaultSection, settingName3, shopdirLua);
			object gShopPath = eLC.Params.GShopPath;
			string settingName4 = "GShopPath";
			SettingsClass profile4 = CommonStorage.Profile;
			profile4.SaveSetting(profile4.DefaultSection, settingName4, gShopPath);
			LoadDescriptions();
			LoadCategories();
			LoadShopIcons();
		}
	}

	private void LoadShopIcons()
	{
		IconsLoaded = false;
		if (!bwLoadShopIcons.IsBusy)
		{
			bwLoadShopIcons.RunWorkerAsync();
		}
		GC.KeepAlive(this);
	}

	private unsafe void LoadIconsFromDir(string RootDir, int* IconsCount)
	{
		string[] directories = Directory.GetDirectories(RootDir);
		PfimImageReader pfimImageReader = new PfimImageReader();
		int num = 0;
		if (0 >= (nint)directories.LongLength)
		{
			return;
		}
		do
		{
			string text = directories[num];
			if (!text.EndsWith("background"))
			{
				string[] files = Directory.GetFiles(text, "*.dds");
				int num2 = 0;
				if (0 < (nint)files.LongLength)
				{
					do
					{
						string text2 = files[num2];
						if (new FileInfo(text2).Length <= 30720)
						{
							Bitmap bitmap = pfimImageReader.ReadDds(File.OpenRead(text2));
							if (bitmap != null && bitmap.Width == 80)
							{
								string iconName = "surfaces\\" + text2.Substring(text2.LastIndexOf("qshop"));
								ShopIcons.TryAddIcon(iconName, bitmap);
								(*IconsCount)++;
							}
						}
						num2++;
					}
					while (num2 < (nint)files.LongLength);
				}
				if ((nint)Directory.GetDirectories(text).LongLength > 0)
				{
					LoadIconsFromDir(text, IconsCount);
				}
			}
			num++;
		}
		while (num < (nint)directories.LongLength);
	}

	private int LoadIconsFromPck()
	{
		int num = 0;
		PfimImageReader pfimImageReader = new PfimImageReader();
		foreach (KeyValuePair<string, int> fileTableIndex in PCKs["surfaces"].FileTableIndices)
		{
			ValueType valueType = fileTableIndex;
			string key = ((KeyValuePair<string, int>)(object)valueType).Key;
			if (!key.StartsWith("qshop\\") || !key.EndsWith(".dds") || key.StartsWith("qshop\\background\\"))
			{
				continue;
			}
			uint value = (uint)((KeyValuePair<string, int>)(object)valueType).Value;
			if ((int)PCKs["surfaces"].Pck.FileTable[value].OriginalSize <= 30720)
			{
				PCK pCK = PCKs["surfaces"];
				Bitmap bitmap = pfimImageReader.ReadDds(new MemoryStream(pCK.Pck.GetFileContent((int)value)));
				if (bitmap != null && bitmap.Width == 80)
				{
					string iconName = "surfaces\\" + key.Substring(key.LastIndexOf("qshop"));
					ShopIcons.TryAddIcon(iconName, bitmap);
					num++;
				}
			}
		}
		PCKs["surfaces"].Close();
		GC.KeepAlive(this);
		return num;
	}

	private unsafe void bwLoadShopIcons_DoWork(object sender, DoWorkEventArgs e)
	{
		(ShopIcons = new ICONS(CStorage)).IsGShop = true;
		ShopIcons.icon_width = 80;
		ShopIcons.icon_height = 80;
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
			string text = paramsClass.SurfacesPckDir + "\\qshop";
			if (string.IsNullOrWhiteSpace(text) || !text.Contains("\\surfaces") || !Directory.Exists(text))
			{
				TextStorage.TEXTS.ShowErrorMessage(596);
				ShopIcons = null;
				return;
			}
			LoadIconsFromDir(text, &num);
		}
		ShopIcons.icons_per_line = 10;
		int lines_count = (int)Math.Ceiling((double)num / 10.0);
		ShopIcons.lines_count = lines_count;
		ShopIcons.SortedImage = ShopIcons.CreateScreenAdaptedImage(10);
		(ShopIconsWindow = new IconsWindow(CStorage, ShopIcons)).PathData = eLC.PathData;
		ShopIconsWindow.VIconsCount = 9;
		ShopIconsWindow.IsShopFWorJD = true;
		ShopIconsWindow.SortedIconsLoaded(10);
		GC.KeepAlive(this);
	}

	private void bwLoadShopIcons_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (ShopIcons != null)
		{
			IconsLoaded = true;
			RefreshIcon();
		}
	}

	private unsafe Image GetIconByPathID(uint id)
	{
		string iconName = null;
		if (GetPath(id, &iconName))
		{
			Bitmap result = ShopIcons.GetIcon(iconName, IsTga: false);
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return null;
	}

	private void ShopItemIcon_Click(object sender, EventArgs e)
	{
		SelectIcon();
	}

	private unsafe void SelectIcon()
	{
		if (ShopIconsWindow == null)
		{
			LoadShopIcons();
			TextStorage.TEXTS.ShowMessage(774, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			GC.KeepAlive(this);
			return;
		}
		CStorage.ResetBuffer();
		int selectedItem = SelectedItem;
		uint fileIcon = (uint)((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).FileIcon;
		bool flag = default(bool);
		string path = eLC.PathData.GetPath(fileIcon, &flag);
		ShopIconsWindow.CurrentIconName = path;
		ShopIconsWindow.ShowDialog(this);
		if (CommonStorage.iData > 0)
		{
			decimal value = CommonStorage.iData;
			FileIcon.Value = value;
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool GetPath(uint id, string* output)
	{
		bool flag = default(bool);
		string path = eLC.PathData.GetPath(id, &flag);
		if (flag)
		{
			Unsafe.Write(output, path);
		}
		GC.KeepAlive(this);
		return flag;
	}

	private void RefreshIcon()
	{
		if (IconsLoaded)
		{
			int selectedItem = SelectedItem;
			GSHOP_ITEM[] items = DataFiles.GShop.Items;
			ShopItemIcon.Image = GetIconByPathID((uint)((GSHOP_ITEM_FW)items[selectedItem]).FileIcon);
		}
		GC.KeepAlive(this);
	}

	private void LoadDescriptions()
	{
		if (!File.Exists(eLC.Params.ShopDescPath))
		{
			Descriptions = null;
		}
		else if ((Descriptions = new ITEM_EXT_DESC(eLC.Params.ShopDescPath)) != null)
		{
			DontChange = true;
			RefreshDescription();
			DontChange = false;
		}
	}

	private void RefreshDescription()
	{
		if (Descriptions != null)
		{
			int selectedItem = SelectedItem;
			GSHOP_ITEM[] items = DataFiles.GShop.Items;
			ItemDescription.Text = Descriptions.Get(((GSHOP_ITEM_FW)items[selectedItem]).ID);
		}
		else
		{
			ItemDescription.Text = "";
		}
		GC.KeepAlive(this);
	}

	private void dgwItems_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		if (e.Column.Index != 3)
		{
			string newValue = "";
			string oldValue = " ";
			string oldValue2 = ".";
			string oldValue3 = ",";
			int num = global::RSGlobal.RSGlobal.UIntParseFast(((string)e.CellValue1).Replace(oldValue3, newValue).Replace(oldValue2, newValue).Replace(oldValue, newValue));
			string newValue2 = "";
			string oldValue4 = " ";
			string oldValue5 = ".";
			string oldValue6 = ",";
			int num2 = global::RSGlobal.RSGlobal.UIntParseFast(((string)e.CellValue2).Replace(oldValue6, newValue2).Replace(oldValue5, newValue2).Replace(oldValue4, newValue2));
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
		GC.KeepAlive(this);
	}

	private void ItemDescription_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void ItemDescription_MouseMove(object sender, MouseEventArgs e)
	{
		string text = ItemDescription.Text;
		ShowToolTip(text);
	}

	private void dgwItems_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
	{
		tmrItemsToolTip.Enabled = false;
		CursorIsUnderItems = true;
		RowIndexUnderCursor = e.RowIndex;
		tmrItemsToolTip.Enabled = true;
		GC.KeepAlive(this);
	}

	private void dgwItems_MouseLeave(object sender, EventArgs e)
	{
		CursorIsUnderItems = false;
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void dgwItems_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		CursorIsUnderItems = false;
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void ShowToolTip(string text)
	{
		if (LoadingComplete)
		{
			IntPtr handle = base.Handle;
			ItemsToolTip1.ShowToolTip(handle, text, 17.0, 2.0);
		}
		GC.KeepAlive(this);
	}

	private void tmrItemsToolTip_Tick(object sender, EventArgs e)
	{
		ITEM_EXT_DESC descriptions = Descriptions;
		if (descriptions != null && descriptions.Descriptions != null)
		{
			tmrItemsToolTip.Enabled = false;
			int rowIndexUnderCursor = RowIndexUnderCursor;
			if (rowIndexUnderCursor < 0)
			{
				return;
			}
			int num = (int)dgwItems.Rows[rowIndexUnderCursor].Tag;
			GSHOP_ITEM[] items = DataFiles.GShop.Items;
			string text = Descriptions.Get(items[num].ID);
			if (text != null && text != "" && CursorIsUnderItems)
			{
				ShowToolTip(text);
			}
			else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
			{
				HINTS.ToolTipWindow.SmoothHide();
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwItems_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		CursorIsUnderItems = true;
	}

	private void ID_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					decimal value = ID.Value;
					ref int iD = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).ID;
					iD = (int)value;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		RefreshDescription();
		RefreshCategories();
		if (!DontChange)
		{
			RefreshSelectedRows();
		}
	}

	private unsafe void FileIcon_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					decimal value = FileIcon.Value;
					ref int fileIcon = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).FileIcon;
					fileIcon = (int)value;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (eLC.PathData != null)
		{
			uint id = (uint)FileIcon.Value;
			bool flag = default(bool);
			string path = eLC.PathData.GetPath(id, &flag);
			ShopIconPath.Text = path;
		}
		RefreshIcon();
	}

	private void sName_TextChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					TextBox textBox = sName;
					((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).sName = textBox.Text;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedRows();
		}
	}

	private void ItemID_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					decimal value = ItemID.Value;
					ref int itemID = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).ItemID;
					itemID = (int)value;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedRows();
		}
		int selectedItem = SelectedItem;
		if (((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).ItemInfo != null)
		{
			int selectedItem2 = SelectedItem;
			GSHOP_ITEM[] items = DataFiles.GShop.Items;
			ItemName.Text = ((GSHOP_ITEM_FW)items[selectedItem2]).ItemInfo.name;
			int selectedItem3 = SelectedItem;
			GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
			ItemName.ForeColor = ((GSHOP_ITEM_FW)items2[selectedItem3]).ItemInfo.color;
			int selectedItem4 = SelectedItem;
			GSHOP_ITEM[] items3 = DataFiles.GShop.Items;
			ItemIcon.Image = eLC.Icons.GetIcon(((GSHOP_ITEM_FW)items3[selectedItem4]).ItemInfo.IconName, IsTga: false);
		}
		else
		{
			ItemIcon.Image = null;
			string text = "0";
			if (ItemID.Text == text)
			{
				string text2 = TextStorage.TEXTS._GetText(151, 1, null);
				ItemName.Text = text2;
				Color white = Color.White;
				ItemName.ForeColor = white;
			}
			else
			{
				string text3 = TextStorage.TEXTS._GetText(151, 0, null);
				ItemName.Text = text3;
				Color red = Color.Red;
				ItemName.ForeColor = red;
			}
		}
		GC.KeepAlive(this);
	}

	private void CanGetConsumeScore_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				int canGetConsumeScore = (CanGetConsumeScore.Checked ? 1 : 0);
				((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).CanGetConsumeScore = (uint)canGetConsumeScore;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void Count_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = Count.Value;
				ref int count = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).Count;
				count = (int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void Price_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					decimal value = Price.Value;
					((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).Price = (int)value;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedRows();
		}
	}

	private void ExpireDate_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					decimal value = ExpireDate.Value;
					ref uint expireDate = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).ExpireDate;
					expireDate = (uint)(int)value;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		int selectedItem = SelectedItem;
		if (((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).ExpireDate != 0)
		{
			int selectedItem2 = SelectedItem;
			GSHOP_ITEM[] items = DataFiles.GShop.Items;
			NumericUpDown expireDate2 = ExpireDate;
			toolTip.SetToolTip(expireDate2, CommonStorage.SecondsToString(((GSHOP_ITEM_FW)items[selectedItem2]).ExpireDate));
		}
		else
		{
			string caption = TextStorage.TEXTS._GetText(170, 0, null);
			toolTip.SetToolTip(ExpireDate, caption);
		}
		GC.KeepAlive(this);
	}

	private void IsHide_CheckedChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					int isHide = (IsHide.Checked ? 1 : 0);
					((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).IsHide = (uint)isHide;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		if (!DontChange)
		{
			RefreshSelectedRows();
		}
	}

	private void GiftID_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					decimal value = GiftID.Value;
					ref int giftID = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).GiftID;
					giftID = (int)value;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		int selectedItem = SelectedItem;
		int giftID2 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).GiftID;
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

	private void GiftRate_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = GiftRate.Value;
				ref float giftRate = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).GiftRate;
				giftRate = (float)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void DiscountBeginTime_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				DateTime value = DiscountBeginTime.Value;
				ref uint discountBeginTime = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).DiscountBeginTime;
				discountBeginTime = global::RSGlobal.RSGlobal.DateTime2Timestamp(value);
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void DiscountEndTime_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				DateTime value = DiscountEndTime.Value;
				ref uint discountEndTime = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).DiscountEndTime;
				discountEndTime = global::RSGlobal.RSGlobal.DateTime2Timestamp(value);
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void DiscountPrice_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = DiscountPrice.Value;
				ref int discountPrice = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).DiscountPrice;
				discountPrice = (int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void DiscountItemShowIndex_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = DiscountItemShowIndex.Value;
				ref uint discountItemShowIndex = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).DiscountItemShowIndex;
				discountItemShowIndex = (uint)(int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void SellBeginTime_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				DateTime value = SellBeginTime.Value;
				ref uint sellBeginTime = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).SellBeginTime;
				sellBeginTime = global::RSGlobal.RSGlobal.DateTime2Timestamp(value);
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void SellEndTime_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				DateTime value = SellEndTime.Value;
				ref uint sellEndTime = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).SellEndTime;
				sellEndTime = global::RSGlobal.RSGlobal.DateTime2Timestamp(value);
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void sExtSearch_TextChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				TextBox textBox = sExtSearch;
				((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).sExtSearch = textBox.Text;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void BuyTypeMask_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (BuyTypeMask.SelectedIndex == 0)
		{
			if (DontChange)
			{
				return;
			}
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).BuyTypeMask = 1u;
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		else if (BuyTypeMask.SelectedIndex == 1)
		{
			if (DontChange)
			{
				return;
			}
			int num3 = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num4 = (int)dgwItems.SelectedRows[num3].Tag;
					((GSHOP_ITEM_FW)DataFiles.GShop.Items[num4]).BuyTypeMask = 8u;
					num3++;
				}
				while (num3 < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
		else
		{
			if (DontChange)
			{
				return;
			}
			int num5 = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num6 = (int)dgwItems.SelectedRows[num5].Tag;
					((GSHOP_ITEM_FW)DataFiles.GShop.Items[num6]).BuyTypeMask = 9u;
					num5++;
				}
				while (num5 < dgwItems.SelectedRows.Count);
			}
			FileChanged();
			RefreshStatus();
		}
	}

	private void LogoIcon_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				int selectedIndex = LogoIcon.SelectedIndex;
				((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).LogoIcon = selectedIndex;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void PriorityPreviewModel_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = PriorityPreviewModel.Value;
				ref int priorityPreviewModel = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).PriorityPreviewModel;
				priorityPreviewModel = (int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void NewItemIndex_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = NewItemIndex.Value;
				ref uint newItemIndex = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).NewItemIndex;
				newItemIndex = (uint)(int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void PreviewBackgroundPic_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = PreviewBackgroundPic.Value;
				ref int previewBackgroundPic = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).PreviewBackgroundPic;
				previewBackgroundPic = (int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void PreviewPriority_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				decimal value = PreviewPriority.Value;
				ref int previewPriority = ref ((GSHOP_ITEM_FW)DataFiles.GShop.Items[num2]).PreviewPriority;
				previewPriority = (int)value;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		FileChanged();
		RefreshStatus();
	}

	private void ItemDescription_TextChanged(object sender, EventArgs e)
	{
		if (ItemDescription.Focused)
		{
			string text = ItemDescription.Text;
			ShowToolTip(text);
		}
		if (!DontChange)
		{
			int num = 0;
			if (0 < dgwItems.SelectedRows.Count)
			{
				do
				{
					int num2 = (int)dgwItems.SelectedRows[num].Tag;
					TextBox itemDescription = ItemDescription;
					int iD = DataFiles.GShop.Items[num2].ID;
					Descriptions.Change(iD, itemDescription.Text);
					num++;
				}
				while (num < dgwItems.SelectedRows.Count);
			}
		}
		RefreshStatus();
	}

	private void RefreshItem()
	{
		dgwItems_SelectionChanged(null, null);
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
			int selectionStart = ItemDescription.SelectionStart;
			string text = ItemDescription.Text;
			ItemDescription.Text = text.Insert(ItemDescription.SelectionStart, value);
			ItemDescription.SelectionStart = selectionStart + 7;
			ItemDescription.Focus();
			Color color = colordialog.Color;
			PrevColorTag = color;
		}
		GC.KeepAlive(this);
	}

	private void RefreshStatus()
	{
		if (DataFiles.GShop.FileLoaded)
		{
			object[] array = new object[1];
			int num = DataFiles.GShop.Items.Length;
			array[0] = num;
			string text = TextStorage.TEXTS._GetText(66, 0, array);
			staItemsCount.Text = text;
		}
		eListCollection eListCollection2 = eLC;
		byte b;
		if (eListCollection2 != null)
		{
			PATH_DATA pathData = eListCollection2.PathData;
			if (pathData != null && pathData.FileChanged)
			{
				b = 1;
				goto IL_008b;
			}
		}
		b = 0;
		goto IL_008b;
		IL_008b:
		staPathChanged.Visible = b != 0;
		ITEM_EXT_DESC descriptions = Descriptions;
		byte b2 = (byte)((descriptions != null && descriptions.FileChanged) ? 1u : 0u);
		staDescChanged.Visible = b2 != 0;
		ShopDirLua categories = Categories;
		byte b3 = (byte)((categories != null && categories.FileChanged) ? 1u : 0u);
		staShopDirLuaChanged.Visible = b3 != 0;
		byte b4;
		if (!IsFileChanged)
		{
			PATH_DATA pathData2 = eLC.PathData;
			if (pathData2 == null || !pathData2.FileChanged)
			{
				ITEM_EXT_DESC descriptions2 = Descriptions;
				if (descriptions2 == null || !descriptions2.FileChanged)
				{
					ShopDirLua categories2 = Categories;
					if (categories2 == null || !categories2.FileChanged)
					{
						b4 = 0;
						goto IL_0173;
					}
				}
			}
		}
		b4 = 1;
		goto IL_0173;
		IL_0173:
		cmdSave.Enabled = b4 != 0;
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

	private void LoadCategories()
	{
		try
		{
			if (eLC.Params.ShopdirLua != "" && File.Exists(eLC.Params.ShopdirLua))
			{
				Categories = new ShopDirLua(eLC.Params.ShopdirLua);
			}
			RefreshCategories();
		}
		catch (Exception ex)
		{
			object[] array = new object[1];
			string text = "\n";
			array[0] = string.Concat(ex.Message + text, ex.StackTrace);
			TextStorage.TEXTS.ShowMessage(387, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, array);
		}
		GC.KeepAlive(this);
	}

	private void RefreshCategories()
	{
		dgwItemCategories.Rows.Clear();
		if (Categories == null)
		{
			return;
		}
		int selectedItem = SelectedItem;
		GSHOP_ITEM[] items = DataFiles.GShop.Items;
		List<ITEM_CATEGORY_POS> itemCategories = Categories.GetItemCategories(((GSHOP_ITEM_FW)items[selectedItem]).ID);
		int num = 0;
		if (0 < itemCategories.Count)
		{
			do
			{
				dgwItemCategories.Rows.Add(CreateCategoryRow(itemCategories[num]));
				num++;
			}
			while (num < itemCategories.Count);
		}
		GC.KeepAlive(this);
	}

	private DataGridViewRow CreateCategoryRow(ITEM_CATEGORY_POS CatPos)
	{
		DataGridViewRow dataGridViewRow = new DataGridViewRow();
		dataGridViewRow.Resizable = DataGridViewTriState.False;
		ShopDirLua categories = Categories;
		string text = ((1 > CatPos.deep) ? "" : categories.GetSubCat(CatPos, 1).Name) + " :: ";
		if (CatPos.pos2 > -1)
		{
			ShopDirLua categories2 = Categories;
			string text2 = ((2 > CatPos.deep) ? "" : categories2.GetSubCat(CatPos, 2).Name);
			text = string.Concat(text, text2 + " :: ");
			if (CatPos.pos3 > -1)
			{
				ShopDirLua categories3 = Categories;
				string text3 = ((3 > CatPos.deep) ? "" : categories3.GetSubCat(CatPos, 3).Name);
				text = string.Concat(text, text3 + " :: ");
			}
		}
		object[] vars = new object[1] { CatPos.item_pos + 1 };
		string text4 = TextStorage.TEXTS._GetText(217, 0, vars);
		int selectedItem = SelectedItem;
		GSHOP_ITEM[] items = DataFiles.GShop.Items;
		text = string.Concat(text, ((GSHOP_ITEM_FW)items[selectedItem]).sName + text4);
		dataGridViewRow.CreateCells(values: new object[1] { text }, dataGridView: dgwItemCategories);
		dataGridViewRow.Tag = CatPos;
		GC.KeepAlive(this);
		return dataGridViewRow;
	}

	private void mnuClone_Click(object sender, EventArgs e)
	{
		AddItem();
	}

	private void mnuDelete_Click(object sender, EventArgs e)
	{
		DeleteItems();
	}

	private void mnuGoTo_Click(object sender, EventArgs e)
	{
		int selectedItem = SelectedItem;
		if (((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).ItemInfo != null)
		{
			IntPtr handle = ElementsWindow.Handle;
			int selectedItem2 = SelectedItem;
			global::RSGlobal.RSGlobal.SendMessage(handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_LIST, ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem2]).ItemInfo.pos.l, 0);
			int selectedItem3 = SelectedItem;
			int e2 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem3]).ItemInfo.pos.e;
			IntPtr objectPointer = global::RSGlobal.RSGlobal.GetObjectPointer(new int[1] { e2 });
			IntPtr handle2 = ElementsWindow.Handle;
			int selectedItem4 = SelectedItem;
			int e3 = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem4]).ItemInfo.pos.e;
			global::RSGlobal.RSGlobal.SendMessage(handle2, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_ITEMS, new int[1] { e3 }.Length, objectPointer);
		}
		GC.KeepAlive(this);
	}

	private void dgwItemCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		ChangeItemCategory();
	}

	private void mnuAddItemCategory_Click(object sender, EventArgs e)
	{
		int count = dgwItems.SelectedRows.Count;
		int[] array = new int[count];
		int num = 0;
		if (0 < count)
		{
			do
			{
				int num2 = (int)dgwItems.SelectedRows[num].Tag;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				array[num] = items[num2].ID;
				num++;
			}
			while (num < count);
		}
		Array.Sort(array);
		if (new CategorySelector_FW(CStorage, Categories, null, array).ShowDialog(this) == DialogResult.OK)
		{
			RefreshCategories();
			RefreshStatus();
		}
	}

	private void mnuChangeItemCategory_Click(object sender, EventArgs e)
	{
		ChangeItemCategory();
	}

	private void mnuDeleteItemCategory_Click(object sender, EventArgs e)
	{
		if (dgwItemCategories.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		ITEM_CATEGORY_POS iTEM_CATEGORY_POS = (ITEM_CATEGORY_POS)dgwItemCategories.SelectedRows[0].Tag;
		iTEM_CATEGORY_POS.Category.DeleteItem(iTEM_CATEGORY_POS.item_pos);
		Categories.FileChanged = true;
		RefreshCategories();
		RefreshStatus();
	}

	private void ChangeItemCategory()
	{
		ITEM_CATEGORY_POS catPos = (ITEM_CATEGORY_POS)dgwItemCategories.SelectedRows[0].Tag;
		int selectedItem = SelectedItem;
		int iD = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).ID;
		int[] iDs = new int[1] { iD };
		if (new CategorySelector_FW(CStorage, Categories, catPos, iDs).ShowDialog(this) == DialogResult.OK)
		{
			RefreshCategories();
			RefreshStatus();
		}
	}

	private void contextMenuStrip_Categories_Opening(object sender, CancelEventArgs e)
	{
		byte b = ((Categories != null) ? ((byte)1) : ((byte)0));
		contextMenuStrip_Categories.Enabled = b != 0;
		if (Categories == null)
		{
			TextStorage.TEXTS.ShowErrorMessage(317);
			GC.KeepAlive(this);
			return;
		}
		ITEM_CATEGORY_POS iTEM_CATEGORY_POS = null;
		if (dgwItemCategories.SelectedRows.Count != 0)
		{
			iTEM_CATEGORY_POS = (ITEM_CATEGORY_POS)dgwItemCategories.SelectedRows[0].Tag;
		}
		byte b2 = ((iTEM_CATEGORY_POS != null) ? ((byte)1) : ((byte)0));
		mnuChangeItemCategory.Visible = b2 != 0;
		byte b3 = ((iTEM_CATEGORY_POS != null) ? ((byte)1) : ((byte)0));
		mnuDeleteItemCategory.Visible = b3 != 0;
		byte b4 = ((iTEM_CATEGORY_POS != null) ? ((byte)1) : ((byte)0));
		csep1.Visible = b4 != 0;
		GC.KeepAlive(this);
	}

	private int GetItemRowIndex(int ItemIndex)
	{
		int num = 0;
		if (0 < dgwItems.RowCount)
		{
			do
			{
				if ((int)dgwItems.Rows[num].Tag != ItemIndex)
				{
					num++;
					continue;
				}
				return num;
			}
			while (num < dgwItems.RowCount);
		}
		GC.KeepAlive(this);
		return -1;
	}

	private void mnuChangeCat_Click(object sender, EventArgs e)
	{
		if (!bGShopOpened)
		{
			return;
		}
		int selectedItem = SelectedItem;
		int iD = ((GSHOP_ITEM_FW)DataFiles.GShop.Items[selectedItem]).ID;
		int[] iDs = new int[1] { iD };
		if (new CategorySelector_FW(CStorage, Categories, null, iDs).ShowDialog(this) == DialogResult.OK)
		{
			if (dgwItems.SelectedRows.Count > 1)
			{
				int selectedItem2 = SelectedItem;
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				List<ITEM_CATEGORY_POS> itemCategories = Categories.GetItemCategories(((GSHOP_ITEM_FW)items[selectedItem2]).ID);
				int num = 0;
				if (0 < dgwItems.SelectedRows.Count)
				{
					do
					{
						int num2 = (int)dgwItems.SelectedRows[num].Tag;
						int iD2 = DataFiles.GShop.Items[num2].ID;
						itemCategories[itemCategories.Count - 1].Category.AddItem(iD2);
						num++;
					}
					while (num < dgwItems.SelectedRows.Count);
				}
			}
			else
			{
				RefreshCategories();
			}
			RefreshStatus();
			TextStorage.TEXTS.ShowMessage(290, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		}
		GC.KeepAlive(this);
	}

	private void GShopEditor_FW_Activated(object sender, EventArgs e)
	{
		Settings.ProductName = "GShop FW";
		if (DataFiles.GShop.FileLoaded && !bGShopOpened && LoadingComplete && dgwItems.RowCount == 0)
		{
			LoadItems();
			LoadDescriptions();
			LoadCategories();
			string fileName = DataFiles.GShop.FileName;
			txtGShopFN.Text = fileName;
			LoadShopIcons();
			LoadingComplete = true;
			bGShopOpened = true;
			Content.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private void mnuExport_Click(object sender, EventArgs e)
	{
		ExportItems();
	}

	private void mnuImport_Click(object sender, EventArgs e)
	{
		ImporttItems();
	}

	private void ExportItems()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		int[] array = new int[dgwItems.SelectedRows.Count];
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				array[num] = dgwItems.SelectedRows[num].Index;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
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
				binaryWriter.Write(DataFiles.GShop.Version);
				binaryWriter.Write(array.Length);
				int num2 = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						int num3 = array[num2];
						int version = DataFiles.GShop.Version;
						GSHOP_ITEM[] items = DataFiles.GShop.Items;
						GSHOP.WriteItem_FW(binaryWriter, (GSHOP_ITEM_FW)items[num3], 0, version);
						num2++;
					}
					while (num2 < (nint)array.LongLength);
				}
				binaryWriter.Close();
				fileStream.Close();
				TextStorage.TEXTS.ShowMessage(271, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			}
		}
		GC.KeepAlive(this);
	}

	private void ImporttItems()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Files UdEditor GShop (*.udegshop)|*.udegshop|GShop (*gshop*.data)|*gshop*.data";
		if (openFileDialog.ShowDialog(this) != DialogResult.OK || !File.Exists(openFileDialog.FileName))
		{
			return;
		}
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
				GSHOP_ITEM_FW item = (GSHOP_ITEM_FW)gSHOP.Items[num];
				DataFiles.GShop.AddItem(item);
				int itemIndex = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
				dgwItems.Rows.Add(CreateRow(itemIndex));
				num++;
			}
			while (num < gSHOP.ItemsCount);
		}
		DontChange = true;
		dgwItems.ClearSelection();
		DontChange = false;
		int rowIndex = dgwItems.RowCount - 1;
		dgwItems.CurrentCell = dgwItems[1, rowIndex];
		uint itemsCount = gSHOP.ItemsCount;
		int num2 = dgwItems.RowCount - (int)itemsCount;
		if (num2 < dgwItems.RowCount)
		{
			do
			{
				dgwItems.Rows[num2].Selected = true;
				num2++;
			}
			while (num2 < dgwItems.RowCount);
		}
		byte b = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		FileChanged();
	}

	private void mnuSetGoodsNameByItemName_Click(object sender, EventArgs e)
	{
		int[] array = new int[dgwItems.SelectedRows.Count];
		int num = 0;
		if (0 < dgwItems.SelectedRows.Count)
		{
			do
			{
				array[num] = dgwItems.SelectedRows[num].Index;
				num++;
			}
			while (num < dgwItems.SelectedRows.Count);
		}
		Array.Sort(array);
		int num2 = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				int num3 = array[num2];
				GSHOP_ITEM[] items = DataFiles.GShop.Items;
				if (eLC.IsItemExist(items[num3].ItemInfo))
				{
					GSHOP_ITEM[] items2 = DataFiles.GShop.Items;
					SetItemNameByGoodsName(items2[num3], bPlusItemCount: false);
				}
				num2++;
			}
			while (num2 < (nint)array.LongLength);
		}
		FileChanged();
		RefreshSelectedRows();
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

	private void cmdAddFromElements_Click(object sender, EventArgs e)
	{
		AddFromElements();
	}

	private void AddFromElements(int[] ids)
	{
		if (DataFiles.GShop.Items == null)
		{
			GC.KeepAlive(this);
			return;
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
				if (DataFiles.GShop.Items[num3].ItemInfo != null)
				{
					int num4 = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
					GSHOP_ITEM[] items = DataFiles.GShop.Items;
					SetItemNameByGoodsName(items[num4], bPlusItemCount: true);
				}
				int itemIndex = (int)((nint)DataFiles.GShop.Items.LongLength - 1);
				dgwItems.Rows.Add(CreateRow(itemIndex));
				num++;
			}
			while (num < (nint)ids.LongLength);
		}
		dgwItems.ClearSelection();
		int rowIndex = dgwItems.RowCount - 1;
		dgwItems.CurrentCell = dgwItems[1, rowIndex];
		int num5 = ids.Length;
		int num6 = dgwItems.RowCount - num5;
		if (num6 < dgwItems.RowCount)
		{
			do
			{
				dgwItems.Rows[num6].Selected = true;
				num6++;
			}
			while (num6 < dgwItems.RowCount);
		}
		byte b = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteItem.Enabled = b != 0;
		byte b2 = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		contextMenuStrip_Items.Enabled = b2 != 0;
		byte b3 = ((dgwItems.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpData.Enabled = b3 != 0;
		FileChanged();
		mnuAddItemCategory_Click(null, null);
	}

	private void AddFromElements()
	{
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.bMultiSelect = true;
		CStorage.ResetBuffer();
		if (ItemsWindow1.ShowDialog() == DialogResult.OK && CommonStorage.sarr1 != null)
		{
			AddFromElements(global::RSGlobal.RSGlobal.StringArray2IntArray(CommonStorage.sarr1));
		}
		GC.KeepAlive(this);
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
}
