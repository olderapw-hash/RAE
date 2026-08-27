using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using UdE;

public class RecipesPreview : Form
{
	private PictureBox picExit_normal;

	private PictureBox picExit_mousemove;

	private PictureBox picExit;

	private Panel Panel_RequiredItems;

	public static bool TabsPaused;

	public int CraftSkillID;

	public int InitStageIndex;

	public bool norefresh;

	public ITEMPOS SelectedCellItem;

	public PictureBox SelectedCell;

	public CommonStorage CStorage;

	public ITEMPOS ServicePos;

	public ICONS Icons;

	public ItemsToolTip ItemsToolTip1;

	public Form ElementsWindow;

	public ItemsWindow ItemsWindow1;

	private Label tab0;

	private Label tab4;

	private Label tab7;

	private Label tab3;

	private Label tab6;

	private Label tab2;

	private Label tab5;

	private Label tab1;

	private Label label8;

	private Label label9;

	private Label lblLv;

	private Label lblMatter;

	private Label lblSkill;

	private Label lblProfessionLvl;

	private Label lblProfession;

	private Label lblCount;

	private PictureBox pictureBox1;

	private Label TabButton_mouseenter;

	private Label TabButton_normal;

	private Label TabButton_mousedown;

	public eListCollection eLC;

	private PictureBox cell00;

	private PictureBox cell15;

	private PictureBox cell14;

	private PictureBox cell13;

	private PictureBox cell12;

	private PictureBox cell11;

	private PictureBox cell10;

	private PictureBox cell09;

	private PictureBox cell08;

	private PictureBox cell07;

	private PictureBox cell06;

	private PictureBox cell05;

	private PictureBox cell04;

	private PictureBox cell03;

	private PictureBox cell02;

	private PictureBox cell01;

	private PictureBox cell31;

	private PictureBox cell30;

	private PictureBox cell29;

	private PictureBox cell28;

	private PictureBox cell27;

	private PictureBox cell26;

	private PictureBox cell25;

	private PictureBox cell24;

	private PictureBox cell23;

	private PictureBox cell22;

	private PictureBox cell21;

	private PictureBox cell20;

	private PictureBox cell19;

	private PictureBox cell18;

	private PictureBox cell17;

	private PictureBox cell16;

	private PictureBox rcell1;

	private PictureBox rcell0;

	private PictureBox rcell5;

	private PictureBox rcell4;

	private PictureBox rcell7;

	private PictureBox rcell6;

	private PictureBox rcell3;

	private PictureBox rcell2;

	private PictureBox ResultIcon;

	private TextBox rnum0;

	private TextBox rnum7;

	private TextBox rnum6;

	private TextBox rnum3;

	private TextBox rnum2;

	private TextBox rnum5;

	private TextBox rnum4;

	private TextBox rnum1;

	private Label txtSkillLevel;

	private Label txtSkillName;

	private TextBox ResultNum;

	private TextBox oldPrice;

	private ContextMenuStrip ItemContextMenu;

	private ToolStripMenuItem mnuGoToItem;

	private ToolStripMenuItem mnuDeleteItem;

	private ToolStripMenuItem mnuChangeItem;

	private ToolStripMenuItem mnuAddItem;

	private MenuStrip menuStrip;

	private ToolStripMenuItem mnuUndo;

	private ToolStripMenuItem mnuRedo;

	private PictureBox picBackground;

	private PictureBox pictureBox3;

	private PictureBox pictureBox2;

	private PictureBox pictureBox4;

	private PictureBox DragImage;

	private Timer tmrTabsOpenPause;

	private ToolStripSeparator mnuSep1;

	private TextBox txtTabName;

	private Label lblHelp;

	private Label lblPreview;

	private Label lblIsNotRecipes;

	private ToolTip toolTip;

	public int SelectedTabIndex;

	public Label SelectedTab;

	private NumericUpDown Price;

	private NumericUpDown Count;

	private PictureBox pictureBox5;

	public ItemType ListType;

	private Panel Panel_Items;

	private Panel panel2;

	private PictureBox EmptyCell;

	private Button button1;

	private IContainer components;

	public bool bRecipesPW = false;

	private Point PrevCursorPos;

	private static bool IsMousePushed;

	protected bool IsRequeiredItemsContext;

	protected bool IsResultItemContext;

	protected PictureBox ContextCell;

	private bool bValueChanged = false;

	private static bool DragActive;

	public PictureBox PrevCell;

	public Image PrevCellImage;

	private PictureBox DraggedCell;

	private Image DraggedCellImage;

	private ITEMPOS_f DraggedCell_ItemPos_f;

	private bool IsCellsChanged;

	private static bool TabsDragToolTipShowed;

	private int ChangeNameCellIndex;

	private bool TabMousePressed;

	private Font TabNormalFont = new Font("Segoe UI", 9.5f, FontStyle.Bold);

	private Font TabSmallFont = new Font("Segoe UI", 8f, FontStyle.Bold);

	protected override bool ShowWithoutActivation
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return true;
		}
	}

	public RecipesPreview(CommonStorage ref_CStorage, ICONS Icons, ItemsToolTip ItemsToolTip1, ItemsWindow ItemsWindow1, Form ElementsWindow)
	{
		try
		{
			InitializeComponent();
			ConfigureDpiAwareSlots();
			CStorage = ref_CStorage;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			this.ElementsWindow = ElementsWindow;
			this.Icons = Icons;
			this.ItemsToolTip1 = ItemsToolTip1;
			this.ItemsWindow1 = ItemsWindow1;
			new ElipseFormAngles(this);
			Cursor = CommonStorage.PWCursor1;
			SelectedTabIndex = -1;
			norefresh = false;
			int num = 0;
			do
			{
				int num2 = num;
				string text = "D2";
				string text2 = "cell";
				((PictureBox)Panel_Items.Controls[text2 + num2.ToString(text)]).AllowDrop = true;
				num++;
			}
			while (num < 32);
			int num3 = 0;
			do
			{
				string text3 = "tab";
				((Label)Panel_Items.Controls[text3 + num3]).AllowDrop = true;
				num3++;
			}
			while (num3 < 8);
			GC.KeepAlive(this);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void ConfigureDpiAwareSlots()
	{
		// O WinForms aumenta os PictureBox de 32 px em telas com escala de 125%/150%,
		// mas o modo Normal mantém a imagem em 32 px e deixa blocos escuros aparentes.
		// Esticar somente os slots preserva o layout original em 100% e acompanha o DPI.
		foreach (Control control in Panel_Items.Controls)
		{
			if (control is PictureBox pictureBox && pictureBox.Name.StartsWith("cell", StringComparison.Ordinal))
			{
				pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
			}
		}
		foreach (Control control2 in Panel_RequiredItems.Controls)
		{
			if (control2 is PictureBox pictureBox2 && (pictureBox2.Name.StartsWith("rcell", StringComparison.Ordinal) || pictureBox2 == ResultIcon))
			{
				pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
			}
		}
		EmptyCell.SizeMode = PictureBoxSizeMode.StretchImage;
		DragImage.SizeMode = PictureBoxSizeMode.StretchImage;
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private Image GetResourceImageSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Image;
		}
		catch
		{
			return null;
		}
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RecipesPreview));
		this.EmptyCell = new System.Windows.Forms.PictureBox();
		this.button1 = new System.Windows.Forms.Button();
		this.Panel_Items = new System.Windows.Forms.Panel();
		this.txtTabName = new System.Windows.Forms.TextBox();
		this.cell31 = new System.Windows.Forms.PictureBox();
		this.ItemContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuGoToItem = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuChangeItem = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDeleteItem = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAddItem = new System.Windows.Forms.ToolStripMenuItem();
		this.cell30 = new System.Windows.Forms.PictureBox();
		this.cell29 = new System.Windows.Forms.PictureBox();
		this.cell28 = new System.Windows.Forms.PictureBox();
		this.cell27 = new System.Windows.Forms.PictureBox();
		this.cell26 = new System.Windows.Forms.PictureBox();
		this.cell25 = new System.Windows.Forms.PictureBox();
		this.cell24 = new System.Windows.Forms.PictureBox();
		this.cell23 = new System.Windows.Forms.PictureBox();
		this.cell22 = new System.Windows.Forms.PictureBox();
		this.cell21 = new System.Windows.Forms.PictureBox();
		this.cell20 = new System.Windows.Forms.PictureBox();
		this.cell19 = new System.Windows.Forms.PictureBox();
		this.cell18 = new System.Windows.Forms.PictureBox();
		this.cell17 = new System.Windows.Forms.PictureBox();
		this.cell16 = new System.Windows.Forms.PictureBox();
		this.cell15 = new System.Windows.Forms.PictureBox();
		this.cell14 = new System.Windows.Forms.PictureBox();
		this.cell13 = new System.Windows.Forms.PictureBox();
		this.cell12 = new System.Windows.Forms.PictureBox();
		this.cell11 = new System.Windows.Forms.PictureBox();
		this.cell10 = new System.Windows.Forms.PictureBox();
		this.cell09 = new System.Windows.Forms.PictureBox();
		this.cell08 = new System.Windows.Forms.PictureBox();
		this.cell07 = new System.Windows.Forms.PictureBox();
		this.cell06 = new System.Windows.Forms.PictureBox();
		this.cell05 = new System.Windows.Forms.PictureBox();
		this.cell04 = new System.Windows.Forms.PictureBox();
		this.cell03 = new System.Windows.Forms.PictureBox();
		this.cell02 = new System.Windows.Forms.PictureBox();
		this.cell01 = new System.Windows.Forms.PictureBox();
		this.cell00 = new System.Windows.Forms.PictureBox();
		this.tab7 = new System.Windows.Forms.Label();
		this.tab3 = new System.Windows.Forms.Label();
		this.tab6 = new System.Windows.Forms.Label();
		this.tab2 = new System.Windows.Forms.Label();
		this.tab5 = new System.Windows.Forms.Label();
		this.tab1 = new System.Windows.Forms.Label();
		this.tab4 = new System.Windows.Forms.Label();
		this.tab0 = new System.Windows.Forms.Label();
		this.pictureBox3 = new System.Windows.Forms.PictureBox();
		this.Panel_RequiredItems = new System.Windows.Forms.Panel();
		this.Count = new System.Windows.Forms.NumericUpDown();
		this.pictureBox5 = new System.Windows.Forms.PictureBox();
		this.Price = new System.Windows.Forms.NumericUpDown();
		this.pictureBox1 = new System.Windows.Forms.PictureBox();
		this.oldPrice = new System.Windows.Forms.TextBox();
		this.ResultNum = new System.Windows.Forms.TextBox();
		this.txtSkillLevel = new System.Windows.Forms.Label();
		this.txtSkillName = new System.Windows.Forms.Label();
		this.rnum7 = new System.Windows.Forms.TextBox();
		this.rnum6 = new System.Windows.Forms.TextBox();
		this.rnum3 = new System.Windows.Forms.TextBox();
		this.rnum2 = new System.Windows.Forms.TextBox();
		this.rnum5 = new System.Windows.Forms.TextBox();
		this.rnum4 = new System.Windows.Forms.TextBox();
		this.rnum1 = new System.Windows.Forms.TextBox();
		this.rnum0 = new System.Windows.Forms.TextBox();
		this.ResultIcon = new System.Windows.Forms.PictureBox();
		this.rcell7 = new System.Windows.Forms.PictureBox();
		this.rcell6 = new System.Windows.Forms.PictureBox();
		this.rcell3 = new System.Windows.Forms.PictureBox();
		this.rcell2 = new System.Windows.Forms.PictureBox();
		this.rcell5 = new System.Windows.Forms.PictureBox();
		this.rcell4 = new System.Windows.Forms.PictureBox();
		this.rcell1 = new System.Windows.Forms.PictureBox();
		this.rcell0 = new System.Windows.Forms.PictureBox();
		this.lblCount = new System.Windows.Forms.Label();
		this.lblSkill = new System.Windows.Forms.Label();
		this.lblLv = new System.Windows.Forms.Label();
		this.lblMatter = new System.Windows.Forms.Label();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.lblIsNotRecipes = new System.Windows.Forms.Label();
		this.panel2 = new System.Windows.Forms.Panel();
		this.lblProfessionLvl = new System.Windows.Forms.Label();
		this.lblProfession = new System.Windows.Forms.Label();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.picExit_normal = new System.Windows.Forms.PictureBox();
		this.picExit_mousemove = new System.Windows.Forms.PictureBox();
		this.picExit = new System.Windows.Forms.PictureBox();
		this.label8 = new System.Windows.Forms.Label();
		this.label9 = new System.Windows.Forms.Label();
		this.TabButton_mouseenter = new System.Windows.Forms.Label();
		this.TabButton_normal = new System.Windows.Forms.Label();
		this.TabButton_mousedown = new System.Windows.Forms.Label();
		this.menuStrip = new System.Windows.Forms.MenuStrip();
		this.mnuUndo = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuRedo = new System.Windows.Forms.ToolStripMenuItem();
		this.picBackground = new System.Windows.Forms.PictureBox();
		this.DragImage = new System.Windows.Forms.PictureBox();
		this.tmrTabsOpenPause = new System.Windows.Forms.Timer(this.components);
		this.lblHelp = new System.Windows.Forms.Label();
		this.lblPreview = new System.Windows.Forms.Label();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.EmptyCell).BeginInit();
		this.Panel_Items.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cell31).BeginInit();
		this.ItemContextMenu.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.cell30).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell29).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell28).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell27).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell26).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell25).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell24).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell23).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell22).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell21).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell20).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell19).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell18).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell17).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell16).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell15).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell14).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell13).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell09).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell08).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell07).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell06).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell05).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell04).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell03).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell02).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell01).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.cell00).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
		this.Panel_RequiredItems.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Count).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Price).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.ResultIcon).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rcell0).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		this.panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_normal).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_mousemove).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picExit).BeginInit();
		this.menuStrip.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picBackground).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DragImage).BeginInit();
		base.SuspendLayout();
		this.EmptyCell.Image = GetResourceImageSafe(resources, "EmptyCell.Image");
		System.Drawing.Point location = new System.Drawing.Point(308, 137);
		this.EmptyCell.Location = location;
		this.EmptyCell.Name = "EmptyCell";
		System.Drawing.Size size = new System.Drawing.Size(32, 32);
		this.EmptyCell.Size = size;
		this.EmptyCell.TabIndex = 3;
		this.EmptyCell.TabStop = false;
		this.EmptyCell.Visible = false;
		System.Drawing.Point location2 = new System.Drawing.Point(28, 77);
		this.button1.Location = location2;
		this.button1.Name = "button1";
		System.Drawing.Size size2 = new System.Drawing.Size(63, 20);
		this.button1.Size = size2;
		this.button1.TabIndex = 6;
		this.button1.Text = "button1";
		this.button1.UseVisualStyleBackColor = true;
		this.Panel_Items.AllowDrop = true;
		this.Panel_Items.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.TextBox value = this.txtTabName;
		this.Panel_Items.Controls.Add(value);
		System.Windows.Forms.PictureBox value2 = this.cell31;
		this.Panel_Items.Controls.Add(value2);
		System.Windows.Forms.PictureBox value3 = this.cell30;
		this.Panel_Items.Controls.Add(value3);
		System.Windows.Forms.PictureBox value4 = this.cell29;
		this.Panel_Items.Controls.Add(value4);
		System.Windows.Forms.PictureBox value5 = this.cell28;
		this.Panel_Items.Controls.Add(value5);
		System.Windows.Forms.PictureBox value6 = this.cell27;
		this.Panel_Items.Controls.Add(value6);
		System.Windows.Forms.PictureBox value7 = this.cell26;
		this.Panel_Items.Controls.Add(value7);
		System.Windows.Forms.PictureBox value8 = this.cell25;
		this.Panel_Items.Controls.Add(value8);
		System.Windows.Forms.PictureBox value9 = this.cell24;
		this.Panel_Items.Controls.Add(value9);
		System.Windows.Forms.PictureBox value10 = this.cell23;
		this.Panel_Items.Controls.Add(value10);
		System.Windows.Forms.PictureBox value11 = this.cell22;
		this.Panel_Items.Controls.Add(value11);
		System.Windows.Forms.PictureBox value12 = this.cell21;
		this.Panel_Items.Controls.Add(value12);
		System.Windows.Forms.PictureBox value13 = this.cell20;
		this.Panel_Items.Controls.Add(value13);
		System.Windows.Forms.PictureBox value14 = this.cell19;
		this.Panel_Items.Controls.Add(value14);
		System.Windows.Forms.PictureBox value15 = this.cell18;
		this.Panel_Items.Controls.Add(value15);
		System.Windows.Forms.PictureBox value16 = this.cell17;
		this.Panel_Items.Controls.Add(value16);
		System.Windows.Forms.PictureBox value17 = this.cell16;
		this.Panel_Items.Controls.Add(value17);
		System.Windows.Forms.PictureBox value18 = this.cell15;
		this.Panel_Items.Controls.Add(value18);
		System.Windows.Forms.PictureBox value19 = this.cell14;
		this.Panel_Items.Controls.Add(value19);
		System.Windows.Forms.PictureBox value20 = this.cell13;
		this.Panel_Items.Controls.Add(value20);
		System.Windows.Forms.PictureBox value21 = this.cell12;
		this.Panel_Items.Controls.Add(value21);
		System.Windows.Forms.PictureBox value22 = this.cell11;
		this.Panel_Items.Controls.Add(value22);
		System.Windows.Forms.PictureBox value23 = this.cell10;
		this.Panel_Items.Controls.Add(value23);
		System.Windows.Forms.PictureBox value24 = this.cell09;
		this.Panel_Items.Controls.Add(value24);
		System.Windows.Forms.PictureBox value25 = this.cell08;
		this.Panel_Items.Controls.Add(value25);
		System.Windows.Forms.PictureBox value26 = this.cell07;
		this.Panel_Items.Controls.Add(value26);
		System.Windows.Forms.PictureBox value27 = this.cell06;
		this.Panel_Items.Controls.Add(value27);
		System.Windows.Forms.PictureBox value28 = this.cell05;
		this.Panel_Items.Controls.Add(value28);
		System.Windows.Forms.PictureBox value29 = this.cell04;
		this.Panel_Items.Controls.Add(value29);
		System.Windows.Forms.PictureBox value30 = this.cell03;
		this.Panel_Items.Controls.Add(value30);
		System.Windows.Forms.PictureBox value31 = this.cell02;
		this.Panel_Items.Controls.Add(value31);
		System.Windows.Forms.PictureBox value32 = this.cell01;
		this.Panel_Items.Controls.Add(value32);
		System.Windows.Forms.PictureBox value33 = this.cell00;
		this.Panel_Items.Controls.Add(value33);
		System.Windows.Forms.Label value34 = this.tab7;
		this.Panel_Items.Controls.Add(value34);
		System.Windows.Forms.Label value35 = this.tab3;
		this.Panel_Items.Controls.Add(value35);
		System.Windows.Forms.Label value36 = this.tab6;
		this.Panel_Items.Controls.Add(value36);
		System.Windows.Forms.Label value37 = this.tab2;
		this.Panel_Items.Controls.Add(value37);
		System.Windows.Forms.Label value38 = this.tab5;
		this.Panel_Items.Controls.Add(value38);
		System.Windows.Forms.Label value39 = this.tab1;
		this.Panel_Items.Controls.Add(value39);
		System.Windows.Forms.Label value40 = this.tab4;
		this.Panel_Items.Controls.Add(value40);
		System.Windows.Forms.Label value41 = this.tab0;
		this.Panel_Items.Controls.Add(value41);
		System.Windows.Forms.PictureBox value42 = this.pictureBox3;
		this.Panel_Items.Controls.Add(value42);
		System.Drawing.Point location3 = new System.Drawing.Point(13, 58);
		this.Panel_Items.Location = location3;
		this.Panel_Items.Name = "Panel_Items";
		System.Drawing.Size size3 = new System.Drawing.Size(299, 200);
		this.Panel_Items.Size = size3;
		this.Panel_Items.TabIndex = 7;
		this.Panel_Items.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.Panel_Items.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.Panel_Items.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.txtTabName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(20, 30, 37);
		this.txtTabName.BackColor = backColor;
		this.txtTabName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtTabName.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(239, 191, 72);
		this.txtTabName.ForeColor = foreColor;
		System.Drawing.Point location4 = new System.Drawing.Point(176, 34);
		this.txtTabName.Location = location4;
		this.txtTabName.MaxLength = 7;
		this.txtTabName.Name = "txtTabName";
		System.Drawing.Size size4 = new System.Drawing.Size(72, 22);
		this.txtTabName.Size = size4;
		this.txtTabName.TabIndex = 0;
		this.txtTabName.Text = "00000000";
		this.txtTabName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtTabName.Visible = false;
		this.txtTabName.KeyUp += new System.Windows.Forms.KeyEventHandler(txtTabName_KeyUp);
		this.txtTabName.Leave += new System.EventHandler(txtTabName_Leave);
		this.cell31.ContextMenuStrip = this.ItemContextMenu;
		this.cell31.Image = GetResourceImageSafe(resources, "cell31.Image");
		System.Drawing.Point location5 = new System.Drawing.Point(254, 160);
		this.cell31.Location = location5;
		this.cell31.Name = "cell31";
		System.Drawing.Size size5 = new System.Drawing.Size(32, 32);
		this.cell31.Size = size5;
		this.cell31.TabIndex = 48;
		this.cell31.TabStop = false;
		this.cell31.Click += new System.EventHandler(Cells_Click);
		this.cell31.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell31.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell31.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell31.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell31.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell31.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell31.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell31.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.ItemContextMenu.BackColor = backColor2;
		this.ItemContextMenu.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Windows.Forms.ToolStripItem[] toolStripItems = new System.Windows.Forms.ToolStripItem[5] { this.mnuGoToItem, this.mnuSep1, this.mnuChangeItem, this.mnuDeleteItem, this.mnuAddItem };
		this.ItemContextMenu.Items.AddRange(toolStripItems);
		this.ItemContextMenu.Name = "ItemContextMenu";
		this.ItemContextMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
		this.ItemContextMenu.ShowImageMargin = false;
		this.ItemContextMenu.ShowItemToolTips = false;
		System.Drawing.Size size6 = new System.Drawing.Size(159, 98);
		this.ItemContextMenu.Size = size6;
		this.mnuGoToItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.mnuGoToItem.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		System.Drawing.Color foreColor2 = System.Drawing.Color.FromArgb(255, 128, 0);
		this.mnuGoToItem.ForeColor = foreColor2;
		this.mnuGoToItem.Name = "mnuGoToItem";
		System.Drawing.Size size7 = new System.Drawing.Size(158, 22);
		this.mnuGoToItem.Size = size7;
		this.mnuGoToItem.Text = "Go to item";
		this.mnuGoToItem.Click += new System.EventHandler(mnuGoToItem_Click);
		this.mnuSep1.Name = "mnuSep1";
		System.Drawing.Size size8 = new System.Drawing.Size(155, 6);
		this.mnuSep1.Size = size8;
		this.mnuSep1.Visible = false;
		this.mnuChangeItem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		System.Drawing.Color foreColor3 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.mnuChangeItem.ForeColor = foreColor3;
		this.mnuChangeItem.Name = "mnuChangeItem";
		System.Drawing.Size size9 = new System.Drawing.Size(158, 22);
		this.mnuChangeItem.Size = size9;
		this.mnuChangeItem.Text = "Change";
		this.mnuChangeItem.Visible = false;
		this.mnuChangeItem.Click += new System.EventHandler(mnuChangeItem_Click);
		this.mnuDeleteItem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		System.Drawing.Color foreColor4 = System.Drawing.Color.FromArgb(192, 0, 0);
		this.mnuDeleteItem.ForeColor = foreColor4;
		this.mnuDeleteItem.Name = "mnuDeleteItem";
		System.Drawing.Size size10 = new System.Drawing.Size(158, 22);
		this.mnuDeleteItem.Size = size10;
		this.mnuDeleteItem.Text = "Delete";
		this.mnuDeleteItem.Visible = false;
		this.mnuDeleteItem.Click += new System.EventHandler(mnuDeleteItem_Click);
		this.mnuAddItem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		System.Drawing.Color foreColor5 = System.Drawing.Color.FromArgb(0, 192, 0);
		this.mnuAddItem.ForeColor = foreColor5;
		this.mnuAddItem.Name = "mnuAddItem";
		System.Drawing.Size size11 = new System.Drawing.Size(158, 22);
		this.mnuAddItem.Size = size11;
		this.mnuAddItem.Text = "Add";
		this.mnuAddItem.Visible = false;
		this.mnuAddItem.Click += new System.EventHandler(mnuAddItem_Click);
		this.cell30.ContextMenuStrip = this.ItemContextMenu;
		this.cell30.Image = GetResourceImageSafe(resources, "cell30.Image");
		System.Drawing.Point location6 = new System.Drawing.Point(220, 160);
		this.cell30.Location = location6;
		this.cell30.Name = "cell30";
		System.Drawing.Size size12 = new System.Drawing.Size(32, 32);
		this.cell30.Size = size12;
		this.cell30.TabIndex = 47;
		this.cell30.TabStop = false;
		this.cell30.Click += new System.EventHandler(Cells_Click);
		this.cell30.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell30.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell30.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell30.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell30.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell30.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell30.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell30.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell29.ContextMenuStrip = this.ItemContextMenu;
		this.cell29.Image = GetResourceImageSafe(resources, "cell29.Image");
		System.Drawing.Point location7 = new System.Drawing.Point(186, 160);
		this.cell29.Location = location7;
		this.cell29.Name = "cell29";
		System.Drawing.Size size13 = new System.Drawing.Size(32, 32);
		this.cell29.Size = size13;
		this.cell29.TabIndex = 46;
		this.cell29.TabStop = false;
		this.cell29.Click += new System.EventHandler(Cells_Click);
		this.cell29.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell29.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell29.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell29.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell29.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell29.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell29.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell29.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell28.ContextMenuStrip = this.ItemContextMenu;
		this.cell28.Image = GetResourceImageSafe(resources, "cell28.Image");
		System.Drawing.Point location8 = new System.Drawing.Point(152, 160);
		this.cell28.Location = location8;
		this.cell28.Name = "cell28";
		System.Drawing.Size size14 = new System.Drawing.Size(32, 32);
		this.cell28.Size = size14;
		this.cell28.TabIndex = 45;
		this.cell28.TabStop = false;
		this.cell28.Click += new System.EventHandler(Cells_Click);
		this.cell28.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell28.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell28.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell28.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell28.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell28.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell28.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell28.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell27.ContextMenuStrip = this.ItemContextMenu;
		this.cell27.Image = GetResourceImageSafe(resources, "cell27.Image");
		System.Drawing.Point location9 = new System.Drawing.Point(118, 160);
		this.cell27.Location = location9;
		this.cell27.Name = "cell27";
		System.Drawing.Size size15 = new System.Drawing.Size(32, 32);
		this.cell27.Size = size15;
		this.cell27.TabIndex = 44;
		this.cell27.TabStop = false;
		this.cell27.Click += new System.EventHandler(Cells_Click);
		this.cell27.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell27.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell27.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell27.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell27.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell27.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell27.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell27.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell26.ContextMenuStrip = this.ItemContextMenu;
		this.cell26.Image = GetResourceImageSafe(resources, "cell26.Image");
		System.Drawing.Point location10 = new System.Drawing.Point(84, 160);
		this.cell26.Location = location10;
		this.cell26.Name = "cell26";
		System.Drawing.Size size16 = new System.Drawing.Size(32, 32);
		this.cell26.Size = size16;
		this.cell26.TabIndex = 43;
		this.cell26.TabStop = false;
		this.cell26.Click += new System.EventHandler(Cells_Click);
		this.cell26.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell26.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell26.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell26.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell26.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell26.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell26.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell26.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell25.ContextMenuStrip = this.ItemContextMenu;
		this.cell25.Image = GetResourceImageSafe(resources, "cell25.Image");
		System.Drawing.Point location11 = new System.Drawing.Point(50, 160);
		this.cell25.Location = location11;
		this.cell25.Name = "cell25";
		System.Drawing.Size size17 = new System.Drawing.Size(32, 32);
		this.cell25.Size = size17;
		this.cell25.TabIndex = 42;
		this.cell25.TabStop = false;
		this.cell25.Click += new System.EventHandler(Cells_Click);
		this.cell25.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell25.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell25.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell25.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell25.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell25.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell25.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell25.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell24.ContextMenuStrip = this.ItemContextMenu;
		this.cell24.Image = GetResourceImageSafe(resources, "cell24.Image");
		System.Drawing.Point location12 = new System.Drawing.Point(16, 160);
		this.cell24.Location = location12;
		this.cell24.Name = "cell24";
		System.Drawing.Size size18 = new System.Drawing.Size(32, 32);
		this.cell24.Size = size18;
		this.cell24.TabIndex = 41;
		this.cell24.TabStop = false;
		this.cell24.Click += new System.EventHandler(Cells_Click);
		this.cell24.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell24.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell24.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell24.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell24.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell24.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell24.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell24.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell23.ContextMenuStrip = this.ItemContextMenu;
		this.cell23.Image = GetResourceImageSafe(resources, "cell23.Image");
		System.Drawing.Point location13 = new System.Drawing.Point(254, 126);
		this.cell23.Location = location13;
		this.cell23.Name = "cell23";
		System.Drawing.Size size19 = new System.Drawing.Size(32, 32);
		this.cell23.Size = size19;
		this.cell23.TabIndex = 40;
		this.cell23.TabStop = false;
		this.cell23.Click += new System.EventHandler(Cells_Click);
		this.cell23.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell23.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell23.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell23.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell23.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell23.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell23.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell23.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell22.ContextMenuStrip = this.ItemContextMenu;
		this.cell22.Image = GetResourceImageSafe(resources, "cell22.Image");
		System.Drawing.Point location14 = new System.Drawing.Point(220, 126);
		this.cell22.Location = location14;
		this.cell22.Name = "cell22";
		System.Drawing.Size size20 = new System.Drawing.Size(32, 32);
		this.cell22.Size = size20;
		this.cell22.TabIndex = 39;
		this.cell22.TabStop = false;
		this.cell22.Click += new System.EventHandler(Cells_Click);
		this.cell22.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell22.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell22.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell22.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell22.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell22.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell22.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell22.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell21.ContextMenuStrip = this.ItemContextMenu;
		this.cell21.Image = GetResourceImageSafe(resources, "cell21.Image");
		System.Drawing.Point location15 = new System.Drawing.Point(186, 126);
		this.cell21.Location = location15;
		this.cell21.Name = "cell21";
		System.Drawing.Size size21 = new System.Drawing.Size(32, 32);
		this.cell21.Size = size21;
		this.cell21.TabIndex = 38;
		this.cell21.TabStop = false;
		this.cell21.Click += new System.EventHandler(Cells_Click);
		this.cell21.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell21.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell21.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell21.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell21.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell21.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell21.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell21.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell20.ContextMenuStrip = this.ItemContextMenu;
		this.cell20.Image = GetResourceImageSafe(resources, "cell20.Image");
		System.Drawing.Point location16 = new System.Drawing.Point(152, 126);
		this.cell20.Location = location16;
		this.cell20.Name = "cell20";
		System.Drawing.Size size22 = new System.Drawing.Size(32, 32);
		this.cell20.Size = size22;
		this.cell20.TabIndex = 37;
		this.cell20.TabStop = false;
		this.cell20.Click += new System.EventHandler(Cells_Click);
		this.cell20.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell20.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell20.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell20.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell20.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell20.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell20.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell20.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell19.ContextMenuStrip = this.ItemContextMenu;
		this.cell19.Image = GetResourceImageSafe(resources, "cell19.Image");
		System.Drawing.Point location17 = new System.Drawing.Point(118, 126);
		this.cell19.Location = location17;
		this.cell19.Name = "cell19";
		System.Drawing.Size size23 = new System.Drawing.Size(32, 32);
		this.cell19.Size = size23;
		this.cell19.TabIndex = 36;
		this.cell19.TabStop = false;
		this.cell19.Click += new System.EventHandler(Cells_Click);
		this.cell19.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell19.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell19.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell19.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell19.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell19.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell19.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell19.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell18.ContextMenuStrip = this.ItemContextMenu;
		this.cell18.Image = GetResourceImageSafe(resources, "cell18.Image");
		System.Drawing.Point location18 = new System.Drawing.Point(84, 126);
		this.cell18.Location = location18;
		this.cell18.Name = "cell18";
		System.Drawing.Size size24 = new System.Drawing.Size(32, 32);
		this.cell18.Size = size24;
		this.cell18.TabIndex = 35;
		this.cell18.TabStop = false;
		this.cell18.Click += new System.EventHandler(Cells_Click);
		this.cell18.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell18.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell18.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell18.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell18.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell18.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell18.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell18.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell17.ContextMenuStrip = this.ItemContextMenu;
		this.cell17.Image = GetResourceImageSafe(resources, "cell17.Image");
		System.Drawing.Point location19 = new System.Drawing.Point(50, 126);
		this.cell17.Location = location19;
		this.cell17.Name = "cell17";
		System.Drawing.Size size25 = new System.Drawing.Size(32, 32);
		this.cell17.Size = size25;
		this.cell17.TabIndex = 34;
		this.cell17.TabStop = false;
		this.cell17.Click += new System.EventHandler(Cells_Click);
		this.cell17.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell17.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell17.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell17.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell17.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell17.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell17.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell17.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell16.ContextMenuStrip = this.ItemContextMenu;
		this.cell16.Image = GetResourceImageSafe(resources, "cell16.Image");
		System.Drawing.Point location20 = new System.Drawing.Point(16, 126);
		this.cell16.Location = location20;
		this.cell16.Name = "cell16";
		System.Drawing.Size size26 = new System.Drawing.Size(32, 32);
		this.cell16.Size = size26;
		this.cell16.TabIndex = 33;
		this.cell16.TabStop = false;
		this.cell16.Click += new System.EventHandler(Cells_Click);
		this.cell16.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell16.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell16.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell16.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell16.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell16.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell16.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell16.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell15.ContextMenuStrip = this.ItemContextMenu;
		this.cell15.Image = GetResourceImageSafe(resources, "cell15.Image");
		System.Drawing.Point location21 = new System.Drawing.Point(254, 91);
		this.cell15.Location = location21;
		this.cell15.Name = "cell15";
		System.Drawing.Size size27 = new System.Drawing.Size(32, 32);
		this.cell15.Size = size27;
		this.cell15.TabIndex = 32;
		this.cell15.TabStop = false;
		this.cell15.Click += new System.EventHandler(Cells_Click);
		this.cell15.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell15.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell15.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell15.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell15.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell15.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell15.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell15.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell14.ContextMenuStrip = this.ItemContextMenu;
		this.cell14.Image = GetResourceImageSafe(resources, "cell14.Image");
		System.Drawing.Point location22 = new System.Drawing.Point(220, 91);
		this.cell14.Location = location22;
		this.cell14.Name = "cell14";
		System.Drawing.Size size28 = new System.Drawing.Size(32, 32);
		this.cell14.Size = size28;
		this.cell14.TabIndex = 31;
		this.cell14.TabStop = false;
		this.cell14.Click += new System.EventHandler(Cells_Click);
		this.cell14.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell14.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell14.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell14.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell14.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell14.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell14.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell14.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell13.ContextMenuStrip = this.ItemContextMenu;
		this.cell13.Image = GetResourceImageSafe(resources, "cell13.Image");
		System.Drawing.Point location23 = new System.Drawing.Point(186, 91);
		this.cell13.Location = location23;
		this.cell13.Name = "cell13";
		System.Drawing.Size size29 = new System.Drawing.Size(32, 32);
		this.cell13.Size = size29;
		this.cell13.TabIndex = 30;
		this.cell13.TabStop = false;
		this.cell13.Click += new System.EventHandler(Cells_Click);
		this.cell13.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell13.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell13.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell13.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell13.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell13.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell13.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell13.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell12.ContextMenuStrip = this.ItemContextMenu;
		this.cell12.Image = GetResourceImageSafe(resources, "cell12.Image");
		System.Drawing.Point location24 = new System.Drawing.Point(152, 91);
		this.cell12.Location = location24;
		this.cell12.Name = "cell12";
		System.Drawing.Size size30 = new System.Drawing.Size(32, 32);
		this.cell12.Size = size30;
		this.cell12.TabIndex = 29;
		this.cell12.TabStop = false;
		this.cell12.Click += new System.EventHandler(Cells_Click);
		this.cell12.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell12.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell12.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell12.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell12.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell12.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell12.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell12.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell11.ContextMenuStrip = this.ItemContextMenu;
		this.cell11.Image = GetResourceImageSafe(resources, "cell11.Image");
		System.Drawing.Point location25 = new System.Drawing.Point(118, 91);
		this.cell11.Location = location25;
		this.cell11.Name = "cell11";
		System.Drawing.Size size31 = new System.Drawing.Size(32, 32);
		this.cell11.Size = size31;
		this.cell11.TabIndex = 28;
		this.cell11.TabStop = false;
		this.cell11.Click += new System.EventHandler(Cells_Click);
		this.cell11.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell11.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell11.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell11.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell11.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell11.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell11.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell11.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell10.ContextMenuStrip = this.ItemContextMenu;
		this.cell10.Image = GetResourceImageSafe(resources, "cell10.Image");
		System.Drawing.Point location26 = new System.Drawing.Point(84, 91);
		this.cell10.Location = location26;
		this.cell10.Name = "cell10";
		System.Drawing.Size size32 = new System.Drawing.Size(32, 32);
		this.cell10.Size = size32;
		this.cell10.TabIndex = 27;
		this.cell10.TabStop = false;
		this.cell10.Click += new System.EventHandler(Cells_Click);
		this.cell10.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell10.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell10.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell10.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell10.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell10.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell10.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell10.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell09.ContextMenuStrip = this.ItemContextMenu;
		this.cell09.Image = GetResourceImageSafe(resources, "cell09.Image");
		System.Drawing.Point location27 = new System.Drawing.Point(50, 91);
		this.cell09.Location = location27;
		this.cell09.Name = "cell09";
		System.Drawing.Size size33 = new System.Drawing.Size(32, 32);
		this.cell09.Size = size33;
		this.cell09.TabIndex = 26;
		this.cell09.TabStop = false;
		this.cell09.Click += new System.EventHandler(Cells_Click);
		this.cell09.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell09.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell09.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell09.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell09.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell09.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell09.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell09.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell08.ContextMenuStrip = this.ItemContextMenu;
		this.cell08.Image = GetResourceImageSafe(resources, "cell08.Image");
		System.Drawing.Point location28 = new System.Drawing.Point(16, 91);
		this.cell08.Location = location28;
		this.cell08.Name = "cell08";
		System.Drawing.Size size34 = new System.Drawing.Size(32, 32);
		this.cell08.Size = size34;
		this.cell08.TabIndex = 25;
		this.cell08.TabStop = false;
		this.cell08.Click += new System.EventHandler(Cells_Click);
		this.cell08.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell08.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell08.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell08.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell08.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell08.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell08.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell08.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell07.ContextMenuStrip = this.ItemContextMenu;
		this.cell07.Image = GetResourceImageSafe(resources, "cell07.Image");
		System.Drawing.Point location29 = new System.Drawing.Point(254, 56);
		this.cell07.Location = location29;
		this.cell07.Name = "cell07";
		System.Drawing.Size size35 = new System.Drawing.Size(32, 32);
		this.cell07.Size = size35;
		this.cell07.TabIndex = 24;
		this.cell07.TabStop = false;
		this.cell07.Click += new System.EventHandler(Cells_Click);
		this.cell07.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell07.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell07.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell07.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell07.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell07.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell07.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell07.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell06.ContextMenuStrip = this.ItemContextMenu;
		this.cell06.Image = GetResourceImageSafe(resources, "cell06.Image");
		System.Drawing.Point location30 = new System.Drawing.Point(220, 56);
		this.cell06.Location = location30;
		this.cell06.Name = "cell06";
		System.Drawing.Size size36 = new System.Drawing.Size(32, 32);
		this.cell06.Size = size36;
		this.cell06.TabIndex = 23;
		this.cell06.TabStop = false;
		this.cell06.Click += new System.EventHandler(Cells_Click);
		this.cell06.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell06.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell06.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell06.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell06.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell06.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell06.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell06.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell05.ContextMenuStrip = this.ItemContextMenu;
		this.cell05.Image = GetResourceImageSafe(resources, "cell05.Image");
		System.Drawing.Point location31 = new System.Drawing.Point(186, 56);
		this.cell05.Location = location31;
		this.cell05.Name = "cell05";
		System.Drawing.Size size37 = new System.Drawing.Size(32, 32);
		this.cell05.Size = size37;
		this.cell05.TabIndex = 22;
		this.cell05.TabStop = false;
		this.cell05.Click += new System.EventHandler(Cells_Click);
		this.cell05.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell05.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell05.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell05.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell05.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell05.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell05.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell05.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell04.ContextMenuStrip = this.ItemContextMenu;
		this.cell04.Image = GetResourceImageSafe(resources, "cell04.Image");
		System.Drawing.Point location32 = new System.Drawing.Point(152, 56);
		this.cell04.Location = location32;
		this.cell04.Name = "cell04";
		System.Drawing.Size size38 = new System.Drawing.Size(32, 32);
		this.cell04.Size = size38;
		this.cell04.TabIndex = 21;
		this.cell04.TabStop = false;
		this.cell04.Click += new System.EventHandler(Cells_Click);
		this.cell04.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell04.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell04.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell04.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell04.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell04.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell04.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell04.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell03.ContextMenuStrip = this.ItemContextMenu;
		this.cell03.Image = GetResourceImageSafe(resources, "cell03.Image");
		System.Drawing.Point location33 = new System.Drawing.Point(118, 56);
		this.cell03.Location = location33;
		this.cell03.Name = "cell03";
		System.Drawing.Size size39 = new System.Drawing.Size(32, 32);
		this.cell03.Size = size39;
		this.cell03.TabIndex = 20;
		this.cell03.TabStop = false;
		this.cell03.Click += new System.EventHandler(Cells_Click);
		this.cell03.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell03.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell03.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell03.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell03.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell03.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell03.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell03.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell02.ContextMenuStrip = this.ItemContextMenu;
		this.cell02.Image = GetResourceImageSafe(resources, "cell02.Image");
		System.Drawing.Point location34 = new System.Drawing.Point(84, 56);
		this.cell02.Location = location34;
		this.cell02.Name = "cell02";
		System.Drawing.Size size40 = new System.Drawing.Size(32, 32);
		this.cell02.Size = size40;
		this.cell02.TabIndex = 19;
		this.cell02.TabStop = false;
		this.cell02.Click += new System.EventHandler(Cells_Click);
		this.cell02.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell02.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell02.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell02.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell02.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell02.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell02.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell02.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell01.ContextMenuStrip = this.ItemContextMenu;
		this.cell01.Image = GetResourceImageSafe(resources, "cell01.Image");
		System.Drawing.Point location35 = new System.Drawing.Point(50, 56);
		this.cell01.Location = location35;
		this.cell01.Name = "cell01";
		System.Drawing.Size size41 = new System.Drawing.Size(32, 32);
		this.cell01.Size = size41;
		this.cell01.TabIndex = 18;
		this.cell01.TabStop = false;
		this.cell01.Click += new System.EventHandler(Cells_Click);
		this.cell01.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell01.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell01.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell01.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell01.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell01.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell01.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell01.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.cell00.ContextMenuStrip = this.ItemContextMenu;
		this.cell00.Image = GetResourceImageSafe(resources, "cell00.Image");
		System.Drawing.Point location36 = new System.Drawing.Point(16, 56);
		this.cell00.Location = location36;
		this.cell00.Name = "cell00";
		System.Drawing.Size size42 = new System.Drawing.Size(32, 32);
		this.cell00.Size = size42;
		this.cell00.TabIndex = 17;
		this.cell00.TabStop = false;
		this.cell00.Click += new System.EventHandler(Cells_Click);
		this.cell00.DragDrop += new System.Windows.Forms.DragEventHandler(Cells_DragDrop);
		this.cell00.DragEnter += new System.Windows.Forms.DragEventHandler(Cells_DragEnter);
		this.cell00.DoubleClick += new System.EventHandler(Cells_DoubleClick);
		this.cell00.MouseDown += new System.Windows.Forms.MouseEventHandler(Cells_MouseDown);
		this.cell00.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.cell00.MouseHover += new System.EventHandler(Cells_MouseHover);
		this.cell00.MouseMove += new System.Windows.Forms.MouseEventHandler(Cells_MouseMove);
		this.cell00.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.tab7.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor6 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab7.ForeColor = foreColor6;
		this.tab7.Image = GetResourceImageSafe(resources, "tab7.Image");
		System.Drawing.Point location37 = new System.Drawing.Point(221, 29);
		this.tab7.Location = location37;
		this.tab7.Name = "tab7";
		System.Drawing.Size size43 = new System.Drawing.Size(65, 22);
		this.tab7.Size = size43;
		this.tab7.TabIndex = 16;
		this.tab7.Tag = "7";
		this.tab7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab7.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab7.Click += new System.EventHandler(Tabs_Click);
		this.tab7.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab7.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab7.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab7.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab7.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab7.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab7.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab3.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor7 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab3.ForeColor = foreColor7;
		this.tab3.Image = GetResourceImageSafe(resources, "tab3.Image");
		System.Drawing.Point location38 = new System.Drawing.Point(221, 6);
		this.tab3.Location = location38;
		this.tab3.Name = "tab3";
		System.Drawing.Size size44 = new System.Drawing.Size(65, 22);
		this.tab3.Size = size44;
		this.tab3.TabIndex = 15;
		this.tab3.Tag = "3";
		this.tab3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab3.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab3.Click += new System.EventHandler(Tabs_Click);
		this.tab3.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab3.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab3.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab3.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab3.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab3.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab3.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab6.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor8 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab6.ForeColor = foreColor8;
		this.tab6.Image = GetResourceImageSafe(resources, "tab6.Image");
		System.Drawing.Point location39 = new System.Drawing.Point(153, 29);
		this.tab6.Location = location39;
		this.tab6.Name = "tab6";
		System.Drawing.Size size45 = new System.Drawing.Size(65, 22);
		this.tab6.Size = size45;
		this.tab6.TabIndex = 14;
		this.tab6.Tag = "6";
		this.tab6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab6.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab6.Click += new System.EventHandler(Tabs_Click);
		this.tab6.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab6.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab6.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab6.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab6.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab6.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab6.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab2.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor9 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab2.ForeColor = foreColor9;
		this.tab2.Image = GetResourceImageSafe(resources, "tab2.Image");
		System.Drawing.Point location40 = new System.Drawing.Point(153, 6);
		this.tab2.Location = location40;
		this.tab2.Name = "tab2";
		System.Drawing.Size size46 = new System.Drawing.Size(65, 22);
		this.tab2.Size = size46;
		this.tab2.TabIndex = 13;
		this.tab2.Tag = "2";
		this.tab2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab2.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab2.Click += new System.EventHandler(Tabs_Click);
		this.tab2.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab2.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab2.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab2.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab2.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab2.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab2.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab5.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor10 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab5.ForeColor = foreColor10;
		this.tab5.Image = GetResourceImageSafe(resources, "tab5.Image");
		System.Drawing.Point location41 = new System.Drawing.Point(84, 29);
		this.tab5.Location = location41;
		this.tab5.Name = "tab5";
		System.Drawing.Size size47 = new System.Drawing.Size(65, 22);
		this.tab5.Size = size47;
		this.tab5.TabIndex = 12;
		this.tab5.Tag = "5";
		this.tab5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab5.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab5.Click += new System.EventHandler(Tabs_Click);
		this.tab5.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab5.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab5.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab5.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab5.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab5.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab5.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab1.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor11 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab1.ForeColor = foreColor11;
		this.tab1.Image = GetResourceImageSafe(resources, "tab1.Image");
		System.Drawing.Point location42 = new System.Drawing.Point(84, 6);
		this.tab1.Location = location42;
		this.tab1.Name = "tab1";
		System.Drawing.Size size48 = new System.Drawing.Size(65, 22);
		this.tab1.Size = size48;
		this.tab1.TabIndex = 11;
		this.tab1.Tag = "1";
		this.tab1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab1.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab1.Click += new System.EventHandler(Tabs_Click);
		this.tab1.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab1.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab1.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab1.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab1.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab1.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab1.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab4.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor12 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab4.ForeColor = foreColor12;
		this.tab4.Image = GetResourceImageSafe(resources, "tab4.Image");
		System.Drawing.Point location43 = new System.Drawing.Point(16, 29);
		this.tab4.Location = location43;
		this.tab4.Name = "tab4";
		System.Drawing.Size size49 = new System.Drawing.Size(65, 22);
		this.tab4.Size = size49;
		this.tab4.TabIndex = 10;
		this.tab4.Tag = "4";
		this.tab4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab4.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab4.Click += new System.EventHandler(Tabs_Click);
		this.tab4.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab4.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab4.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab4.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab4.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab4.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab4.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.tab0.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor13 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.tab0.ForeColor = foreColor13;
		this.tab0.Image = GetResourceImageSafe(resources, "tab0.Image");
		System.Drawing.Point location44 = new System.Drawing.Point(16, 6);
		this.tab0.Location = location44;
		this.tab0.Name = "tab0";
		System.Drawing.Size size50 = new System.Drawing.Size(65, 22);
		this.tab0.Size = size50;
		this.tab0.TabIndex = 9;
		this.tab0.Tag = "0";
		this.tab0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tab0.TextChanged += new System.EventHandler(Tabs_TextChanged);
		this.tab0.Click += new System.EventHandler(Tabs_Click);
		this.tab0.DragDrop += new System.Windows.Forms.DragEventHandler(Tabs_DragDrop);
		this.tab0.DragEnter += new System.Windows.Forms.DragEventHandler(Tabs_DragEnter);
		this.tab0.DoubleClick += new System.EventHandler(Tabs_DoubleClick);
		this.tab0.MouseDown += new System.Windows.Forms.MouseEventHandler(Tabs_MouseDown);
		this.tab0.MouseEnter += new System.EventHandler(Tabs_MouseEnter);
		this.tab0.MouseLeave += new System.EventHandler(Tabs_MouseLeave);
		this.tab0.MouseMove += new System.Windows.Forms.MouseEventHandler(Tabs_MouseMove);
		this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pictureBox3.Image = GetResourceImageSafe(resources, "pictureBox3.Image");
		System.Drawing.Point location45 = new System.Drawing.Point(0, 0);
		this.pictureBox3.Location = location45;
		this.pictureBox3.Name = "pictureBox3";
		System.Drawing.Size size51 = new System.Drawing.Size(299, 200);
		this.pictureBox3.Size = size51;
		this.pictureBox3.TabIndex = 49;
		this.pictureBox3.TabStop = false;
		this.pictureBox3.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.pictureBox3.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.pictureBox3.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.Panel_RequiredItems.AutoSize = true;
		this.Panel_RequiredItems.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.NumericUpDown count = this.Count;
		this.Panel_RequiredItems.Controls.Add(count);
		System.Windows.Forms.PictureBox value43 = this.pictureBox5;
		this.Panel_RequiredItems.Controls.Add(value43);
		System.Windows.Forms.NumericUpDown price = this.Price;
		this.Panel_RequiredItems.Controls.Add(price);
		System.Windows.Forms.PictureBox value44 = this.pictureBox1;
		this.Panel_RequiredItems.Controls.Add(value44);
		System.Windows.Forms.TextBox value45 = this.oldPrice;
		this.Panel_RequiredItems.Controls.Add(value45);
		System.Windows.Forms.TextBox resultNum = this.ResultNum;
		this.Panel_RequiredItems.Controls.Add(resultNum);
		System.Windows.Forms.Label value46 = this.txtSkillLevel;
		this.Panel_RequiredItems.Controls.Add(value46);
		System.Windows.Forms.Label value47 = this.txtSkillName;
		this.Panel_RequiredItems.Controls.Add(value47);
		System.Windows.Forms.TextBox value48 = this.rnum7;
		this.Panel_RequiredItems.Controls.Add(value48);
		System.Windows.Forms.TextBox value49 = this.rnum6;
		this.Panel_RequiredItems.Controls.Add(value49);
		System.Windows.Forms.TextBox value50 = this.rnum3;
		this.Panel_RequiredItems.Controls.Add(value50);
		System.Windows.Forms.TextBox value51 = this.rnum2;
		this.Panel_RequiredItems.Controls.Add(value51);
		System.Windows.Forms.TextBox value52 = this.rnum5;
		this.Panel_RequiredItems.Controls.Add(value52);
		System.Windows.Forms.TextBox value53 = this.rnum4;
		this.Panel_RequiredItems.Controls.Add(value53);
		System.Windows.Forms.TextBox value54 = this.rnum1;
		this.Panel_RequiredItems.Controls.Add(value54);
		System.Windows.Forms.TextBox value55 = this.rnum0;
		this.Panel_RequiredItems.Controls.Add(value55);
		System.Windows.Forms.PictureBox resultIcon = this.ResultIcon;
		this.Panel_RequiredItems.Controls.Add(resultIcon);
		System.Windows.Forms.PictureBox value56 = this.rcell7;
		this.Panel_RequiredItems.Controls.Add(value56);
		System.Windows.Forms.PictureBox value57 = this.rcell6;
		this.Panel_RequiredItems.Controls.Add(value57);
		System.Windows.Forms.PictureBox value58 = this.rcell3;
		this.Panel_RequiredItems.Controls.Add(value58);
		System.Windows.Forms.PictureBox value59 = this.rcell2;
		this.Panel_RequiredItems.Controls.Add(value59);
		System.Windows.Forms.PictureBox value60 = this.rcell5;
		this.Panel_RequiredItems.Controls.Add(value60);
		System.Windows.Forms.PictureBox value61 = this.rcell4;
		this.Panel_RequiredItems.Controls.Add(value61);
		System.Windows.Forms.PictureBox value62 = this.rcell1;
		this.Panel_RequiredItems.Controls.Add(value62);
		System.Windows.Forms.PictureBox value63 = this.rcell0;
		this.Panel_RequiredItems.Controls.Add(value63);
		System.Windows.Forms.Label value64 = this.lblCount;
		this.Panel_RequiredItems.Controls.Add(value64);
		System.Windows.Forms.Label value65 = this.lblSkill;
		this.Panel_RequiredItems.Controls.Add(value65);
		System.Windows.Forms.Label value66 = this.lblLv;
		this.Panel_RequiredItems.Controls.Add(value66);
		System.Windows.Forms.Label value67 = this.lblMatter;
		this.Panel_RequiredItems.Controls.Add(value67);
		System.Windows.Forms.PictureBox value68 = this.pictureBox4;
		this.Panel_RequiredItems.Controls.Add(value68);
		System.Windows.Forms.Label value69 = this.lblIsNotRecipes;
		this.Panel_RequiredItems.Controls.Add(value69);
		System.Drawing.Point location46 = new System.Drawing.Point(13, 261);
		this.Panel_RequiredItems.Location = location46;
		this.Panel_RequiredItems.Name = "Panel_RequiredItems";
		System.Drawing.Size size52 = new System.Drawing.Size(302, 212);
		this.Panel_RequiredItems.Size = size52;
		this.Panel_RequiredItems.TabIndex = 8;
		this.Panel_RequiredItems.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.Panel_RequiredItems.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.Panel_RequiredItems.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.Count.BackColor = backColor3;
		this.Count.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.Count.Enabled = false;
		this.Count.Font = new System.Drawing.Font("Segoe UI", 8f);
		System.Drawing.Color white = System.Drawing.Color.White;
		this.Count.ForeColor = white;
		System.Drawing.Point location47 = new System.Drawing.Point(77, 7);
		this.Count.Location = location47;
		decimal maximum = new decimal(new int[4] { 200000000, 0, 0, 0 });
		this.Count.Maximum = maximum;
		this.Count.Name = "Count";
		System.Drawing.Size size53 = new System.Drawing.Size(63, 18);
		this.Count.Size = size53;
		this.Count.TabIndex = 69;
		this.Count.ThousandsSeparator = true;
		decimal value70 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.Count.Value = value70;
		this.Count.Visible = false;
		this.Count.ValueChanged += new System.EventHandler(ChangeValue);
		this.Count.Leave += new System.EventHandler(ValueFocusLeave);
		this.pictureBox5.Image = GetResourceImageSafe(resources, "pictureBox5.Image");
		System.Drawing.Point location48 = new System.Drawing.Point(68, 2);
		this.pictureBox5.Location = location48;
		this.pictureBox5.Name = "pictureBox5";
		System.Drawing.Size size54 = new System.Drawing.Size(66, 23);
		this.pictureBox5.Size = size54;
		this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox5.TabIndex = 68;
		this.pictureBox5.TabStop = false;
		this.pictureBox5.Visible = false;
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.Price.BackColor = backColor4;
		this.Price.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.Price.Font = new System.Drawing.Font("Segoe UI", 8f);
		System.Drawing.Color white2 = System.Drawing.Color.White;
		this.Price.ForeColor = white2;
		System.Drawing.Point location49 = new System.Drawing.Point(205, 7);
		this.Price.Location = location49;
		decimal maximum2 = new decimal(new int[4] { 200000000, 0, 0, 0 });
		this.Price.Maximum = maximum2;
		this.Price.Name = "Price";
		System.Drawing.Size size55 = new System.Drawing.Size(86, 18);
		this.Price.Size = size55;
		this.Price.TabIndex = 67;
		this.Price.ThousandsSeparator = true;
		this.Price.ValueChanged += new System.EventHandler(ChangeValue);
		this.Price.Leave += new System.EventHandler(ValueFocusLeave);
		this.pictureBox1.Image = GetResourceImageSafe(resources, "pictureBox1.Image");
		System.Drawing.Point location50 = new System.Drawing.Point(190, 164);
		this.pictureBox1.Location = location50;
		this.pictureBox1.Name = "pictureBox1";
		System.Drawing.Size size56 = new System.Drawing.Size(96, 22);
		this.pictureBox1.Size = size56;
		this.pictureBox1.TabIndex = 4;
		this.pictureBox1.TabStop = false;
		this.pictureBox1.Visible = false;
		System.Drawing.Color backColor5 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.oldPrice.BackColor = backColor5;
		this.oldPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.oldPrice.Enabled = false;
		this.oldPrice.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor14 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.oldPrice.ForeColor = foreColor14;
		System.Drawing.Point location51 = new System.Drawing.Point(207, 8);
		this.oldPrice.Location = location51;
		this.oldPrice.Name = "oldPrice";
		System.Drawing.Size size57 = new System.Drawing.Size(85, 16);
		this.oldPrice.Size = size57;
		this.oldPrice.TabIndex = 64;
		this.oldPrice.TabStop = false;
		this.oldPrice.Text = "0";
		this.oldPrice.Visible = false;
		this.oldPrice.TextChanged += new System.EventHandler(ChangeValue);
		this.oldPrice.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.oldPrice.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor6 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.ResultNum.BackColor = backColor6;
		this.ResultNum.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.ResultNum.Enabled = false;
		this.ResultNum.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor15 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.ResultNum.ForeColor = foreColor15;
		System.Drawing.Point location52 = new System.Drawing.Point(129, 172);
		this.ResultNum.Location = location52;
		this.ResultNum.Name = "ResultNum";
		System.Drawing.Size size58 = new System.Drawing.Size(45, 16);
		this.ResultNum.Size = size58;
		this.ResultNum.TabIndex = 63;
		this.ResultNum.Text = "1";
		this.ResultNum.TextChanged += new System.EventHandler(ChangeValue);
		this.ResultNum.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.ResultNum.Leave += new System.EventHandler(ValueFocusLeave);
		this.txtSkillLevel.AutoSize = true;
		System.Drawing.Color transparent = System.Drawing.Color.Transparent;
		this.txtSkillLevel.BackColor = transparent;
		this.txtSkillLevel.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor16 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.txtSkillLevel.ForeColor = foreColor16;
		System.Drawing.Point location53 = new System.Drawing.Point(214, 136);
		this.txtSkillLevel.Location = location53;
		this.txtSkillLevel.Name = "txtSkillLevel";
		System.Drawing.Size size59 = new System.Drawing.Size(13, 13);
		this.txtSkillLevel.Size = size59;
		this.txtSkillLevel.TabIndex = 62;
		this.txtSkillLevel.Text = "0";
		this.txtSkillName.AutoSize = true;
		System.Drawing.Color transparent2 = System.Drawing.Color.Transparent;
		this.txtSkillName.BackColor = transparent2;
		this.txtSkillName.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor17 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.txtSkillName.ForeColor = foreColor17;
		System.Drawing.Point location54 = new System.Drawing.Point(71, 136);
		this.txtSkillName.Location = location54;
		this.txtSkillName.Name = "txtSkillName";
		System.Drawing.Size size60 = new System.Drawing.Size(43, 13);
		this.txtSkillName.Size = size60;
		this.txtSkillName.TabIndex = 61;
		this.txtSkillName.Text = "Blacksmith";
		System.Drawing.Color backColor7 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum7.BackColor = backColor7;
		this.rnum7.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum7.Enabled = false;
		this.rnum7.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor18 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum7.ForeColor = foreColor18;
		System.Drawing.Point location55 = new System.Drawing.Point(232, 111);
		this.rnum7.Location = location55;
		this.rnum7.Name = "rnum7";
		System.Drawing.Size size61 = new System.Drawing.Size(47, 16);
		this.rnum7.Size = size61;
		this.rnum7.TabIndex = 60;
		this.rnum7.Text = "0";
		this.rnum7.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum7.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum7.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor8 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum6.BackColor = backColor8;
		this.rnum6.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum6.Enabled = false;
		this.rnum6.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor19 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum6.ForeColor = foreColor19;
		System.Drawing.Point location56 = new System.Drawing.Point(162, 111);
		this.rnum6.Location = location56;
		this.rnum6.Name = "rnum6";
		System.Drawing.Size size62 = new System.Drawing.Size(45, 16);
		this.rnum6.Size = size62;
		this.rnum6.TabIndex = 59;
		this.rnum6.Text = "0";
		this.rnum6.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum6.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum6.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor9 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum3.BackColor = backColor9;
		this.rnum3.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum3.Enabled = false;
		this.rnum3.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor20 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum3.ForeColor = foreColor20;
		System.Drawing.Point location57 = new System.Drawing.Point(232, 60);
		this.rnum3.Location = location57;
		this.rnum3.Name = "rnum3";
		System.Drawing.Size size63 = new System.Drawing.Size(47, 16);
		this.rnum3.Size = size63;
		this.rnum3.TabIndex = 58;
		this.rnum3.Text = "0";
		this.rnum3.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum3.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum3.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor10 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum2.BackColor = backColor10;
		this.rnum2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum2.Enabled = false;
		this.rnum2.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor21 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum2.ForeColor = foreColor21;
		System.Drawing.Point location58 = new System.Drawing.Point(162, 60);
		this.rnum2.Location = location58;
		this.rnum2.Name = "rnum2";
		System.Drawing.Size size64 = new System.Drawing.Size(45, 16);
		this.rnum2.Size = size64;
		this.rnum2.TabIndex = 57;
		this.rnum2.Text = "0";
		this.rnum2.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum2.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum2.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor11 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum5.BackColor = backColor11;
		this.rnum5.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum5.Enabled = false;
		this.rnum5.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor22 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum5.ForeColor = foreColor22;
		System.Drawing.Point location59 = new System.Drawing.Point(93, 111);
		this.rnum5.Location = location59;
		this.rnum5.Name = "rnum5";
		System.Drawing.Size size65 = new System.Drawing.Size(47, 16);
		this.rnum5.Size = size65;
		this.rnum5.TabIndex = 56;
		this.rnum5.Text = "0";
		this.rnum5.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum5.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum5.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor12 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum4.BackColor = backColor12;
		this.rnum4.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum4.Enabled = false;
		this.rnum4.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor23 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum4.ForeColor = foreColor23;
		System.Drawing.Point location60 = new System.Drawing.Point(25, 111);
		this.rnum4.Location = location60;
		this.rnum4.Name = "rnum4";
		System.Drawing.Size size66 = new System.Drawing.Size(45, 16);
		this.rnum4.Size = size66;
		this.rnum4.TabIndex = 55;
		this.rnum4.Text = "0";
		this.rnum4.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum4.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum4.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor13 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum1.BackColor = backColor13;
		this.rnum1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum1.Enabled = false;
		this.rnum1.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor24 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum1.ForeColor = foreColor24;
		System.Drawing.Point location61 = new System.Drawing.Point(93, 60);
		this.rnum1.Location = location61;
		this.rnum1.Name = "rnum1";
		System.Drawing.Size size67 = new System.Drawing.Size(47, 16);
		this.rnum1.Size = size67;
		this.rnum1.TabIndex = 54;
		this.rnum1.Text = "0";
		this.rnum1.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum1.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum1.Leave += new System.EventHandler(ValueFocusLeave);
		System.Drawing.Color backColor14 = System.Drawing.Color.FromArgb(20, 30, 37);
		this.rnum0.BackColor = backColor14;
		this.rnum0.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.rnum0.Enabled = false;
		this.rnum0.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		System.Drawing.Color foreColor25 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.rnum0.ForeColor = foreColor25;
		System.Drawing.Point location62 = new System.Drawing.Point(25, 60);
		this.rnum0.Location = location62;
		this.rnum0.Name = "rnum0";
		System.Drawing.Size size68 = new System.Drawing.Size(45, 16);
		this.rnum0.Size = size68;
		this.rnum0.TabIndex = 53;
		this.rnum0.Text = "0";
		this.rnum0.TextChanged += new System.EventHandler(ChangeValue);
		this.rnum0.KeyUp += new System.Windows.Forms.KeyEventHandler(ValueKeyUp);
		this.rnum0.Leave += new System.EventHandler(ValueFocusLeave);
		this.ResultIcon.ContextMenuStrip = this.ItemContextMenu;
		this.ResultIcon.Enabled = false;
		this.ResultIcon.Image = GetResourceImageSafe(resources, "ResultIcon.Image");
		System.Drawing.Point location63 = new System.Drawing.Point(86, 154);
		this.ResultIcon.Location = location63;
		this.ResultIcon.Name = "ResultIcon";
		System.Drawing.Size size69 = new System.Drawing.Size(32, 32);
		this.ResultIcon.Size = size69;
		this.ResultIcon.TabIndex = 52;
		this.ResultIcon.TabStop = false;
		this.ResultIcon.DoubleClick += new System.EventHandler(ResultIcon_DoubleClick);
		this.ResultIcon.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.ResultIcon.MouseHover += new System.EventHandler(ResultIcon_MouseHover);
		this.ResultIcon.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell7.ContextMenuStrip = this.ItemContextMenu;
		this.rcell7.Image = GetResourceImageSafe(resources, "rcell7.Image");
		System.Drawing.Point location64 = new System.Drawing.Point(222, 77);
		this.rcell7.Location = location64;
		this.rcell7.Name = "rcell7";
		System.Drawing.Size size70 = new System.Drawing.Size(32, 32);
		this.rcell7.Size = size70;
		this.rcell7.TabIndex = 51;
		this.rcell7.TabStop = false;
		this.rcell7.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell7.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell7.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell7.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell6.ContextMenuStrip = this.ItemContextMenu;
		this.rcell6.Image = GetResourceImageSafe(resources, "rcell6.Image");
		System.Drawing.Point location65 = new System.Drawing.Point(153, 77);
		this.rcell6.Location = location65;
		this.rcell6.Name = "rcell6";
		System.Drawing.Size size71 = new System.Drawing.Size(32, 32);
		this.rcell6.Size = size71;
		this.rcell6.TabIndex = 50;
		this.rcell6.TabStop = false;
		this.rcell6.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell6.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell6.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell6.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell3.ContextMenuStrip = this.ItemContextMenu;
		this.rcell3.Image = GetResourceImageSafe(resources, "rcell3.Image");
		System.Drawing.Point location66 = new System.Drawing.Point(223, 25);
		this.rcell3.Location = location66;
		this.rcell3.Name = "rcell3";
		System.Drawing.Size size72 = new System.Drawing.Size(32, 32);
		this.rcell3.Size = size72;
		this.rcell3.TabIndex = 49;
		this.rcell3.TabStop = false;
		this.rcell3.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell3.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell3.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell3.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell2.ContextMenuStrip = this.ItemContextMenu;
		this.rcell2.Image = GetResourceImageSafe(resources, "rcell2.Image");
		System.Drawing.Point location67 = new System.Drawing.Point(153, 25);
		this.rcell2.Location = location67;
		this.rcell2.Name = "rcell2";
		System.Drawing.Size size73 = new System.Drawing.Size(32, 32);
		this.rcell2.Size = size73;
		this.rcell2.TabIndex = 48;
		this.rcell2.TabStop = false;
		this.rcell2.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell2.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell2.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell2.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell5.ContextMenuStrip = this.ItemContextMenu;
		this.rcell5.Image = GetResourceImageSafe(resources, "rcell5.Image");
		System.Drawing.Point location68 = new System.Drawing.Point(84, 77);
		this.rcell5.Location = location68;
		this.rcell5.Name = "rcell5";
		System.Drawing.Size size74 = new System.Drawing.Size(32, 32);
		this.rcell5.Size = size74;
		this.rcell5.TabIndex = 47;
		this.rcell5.TabStop = false;
		this.rcell5.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell5.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell5.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell5.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell4.ContextMenuStrip = this.ItemContextMenu;
		this.rcell4.Image = GetResourceImageSafe(resources, "rcell4.Image");
		System.Drawing.Point location69 = new System.Drawing.Point(17, 77);
		this.rcell4.Location = location69;
		this.rcell4.Name = "rcell4";
		System.Drawing.Size size75 = new System.Drawing.Size(32, 32);
		this.rcell4.Size = size75;
		this.rcell4.TabIndex = 46;
		this.rcell4.TabStop = false;
		this.rcell4.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell4.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell4.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell4.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell1.ContextMenuStrip = this.ItemContextMenu;
		this.rcell1.Image = GetResourceImageSafe(resources, "rcell1.Image");
		System.Drawing.Point location70 = new System.Drawing.Point(84, 25);
		this.rcell1.Location = location70;
		this.rcell1.Name = "rcell1";
		System.Drawing.Size size76 = new System.Drawing.Size(32, 32);
		this.rcell1.Size = size76;
		this.rcell1.TabIndex = 45;
		this.rcell1.TabStop = false;
		this.rcell1.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell1.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell1.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell1.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.rcell0.ContextMenuStrip = this.ItemContextMenu;
		this.rcell0.Image = GetResourceImageSafe(resources, "rcell0.Image");
		System.Drawing.Point location71 = new System.Drawing.Point(17, 25);
		this.rcell0.Location = location71;
		this.rcell0.Name = "rcell0";
		System.Drawing.Size size77 = new System.Drawing.Size(32, 32);
		this.rcell0.Size = size77;
		this.rcell0.TabIndex = 44;
		this.rcell0.TabStop = false;
		this.rcell0.DoubleClick += new System.EventHandler(RCells_DoubleClick);
		this.rcell0.MouseLeave += new System.EventHandler(Cells_MouseLeave);
		this.rcell0.MouseHover += new System.EventHandler(RCells_MouseHover);
		this.rcell0.MouseUp += new System.Windows.Forms.MouseEventHandler(Cells_MouseUp);
		this.lblCount.AutoSize = true;
		System.Drawing.Color backColor15 = System.Drawing.Color.FromArgb(14, 24, 34);
		this.lblCount.BackColor = backColor15;
		this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor26 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblCount.ForeColor = foreColor26;
		System.Drawing.Point location72 = new System.Drawing.Point(14, 6);
		this.lblCount.Location = location72;
		this.lblCount.Name = "lblCount";
		System.Drawing.Size size78 = new System.Drawing.Size(48, 13);
		this.lblCount.Size = size78;
		this.lblCount.TabIndex = 3;
		this.lblCount.Text = "Count:";
		this.lblCount.Visible = false;
		System.Drawing.Color transparent3 = System.Drawing.Color.Transparent;
		this.lblSkill.BackColor = transparent3;
		this.lblSkill.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor27 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblSkill.ForeColor = foreColor27;
		System.Drawing.Point location73 = new System.Drawing.Point(10, 136);
		this.lblSkill.Location = location73;
		this.lblSkill.Name = "lblSkill";
		System.Drawing.Size size79 = new System.Drawing.Size(46, 13);
		this.lblSkill.Size = size79;
		this.lblSkill.TabIndex = 2;
		this.lblSkill.Text = "Skill";
		this.lblSkill.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblLv.AutoSize = true;
		System.Drawing.Color transparent4 = System.Drawing.Color.Transparent;
		this.lblLv.BackColor = transparent4;
		this.lblLv.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor28 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblLv.ForeColor = foreColor28;
		System.Drawing.Point location74 = new System.Drawing.Point(185, 136);
		this.lblLv.Location = location74;
		this.lblLv.Name = "lblLv";
		System.Drawing.Size size80 = new System.Drawing.Size(21, 13);
		this.lblLv.Size = size80;
		this.lblLv.TabIndex = 1;
		this.lblLv.Text = "Lv.";
		this.lblMatter.AutoSize = true;
		System.Drawing.Color transparent5 = System.Drawing.Color.Transparent;
		this.lblMatter.BackColor = transparent5;
		this.lblMatter.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor29 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblMatter.ForeColor = foreColor29;
		System.Drawing.Point location75 = new System.Drawing.Point(120, 154);
		this.lblMatter.Location = location75;
		this.lblMatter.Name = "lblMatter";
		System.Drawing.Size size81 = new System.Drawing.Size(55, 13);
		this.lblMatter.Size = size81;
		this.lblMatter.TabIndex = 0;
		this.lblMatter.Text = "Item";
		this.pictureBox4.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pictureBox4.Image = GetResourceImageSafe(resources, "pictureBox4.Image");
		System.Drawing.Point location76 = new System.Drawing.Point(0, 0);
		this.pictureBox4.Location = location76;
		this.pictureBox4.Name = "pictureBox4";
		System.Drawing.Size size82 = new System.Drawing.Size(302, 212);
		this.pictureBox4.Size = size82;
		this.pictureBox4.TabIndex = 65;
		this.pictureBox4.TabStop = false;
		this.pictureBox4.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.pictureBox4.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.pictureBox4.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.lblIsNotRecipes.Font = new System.Drawing.Font("Segoe UI", 81.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor30 = System.Drawing.Color.FromArgb(20, 37, 47);
		this.lblIsNotRecipes.ForeColor = foreColor30;
		System.Drawing.Point location77 = new System.Drawing.Point(6, 25);
		this.lblIsNotRecipes.Location = location77;
		this.lblIsNotRecipes.Name = "lblIsNotRecipes";
		System.Drawing.Size size83 = new System.Drawing.Size(286, 126);
		this.lblIsNotRecipes.Size = size83;
		this.lblIsNotRecipes.TabIndex = 66;
		this.lblIsNotRecipes.Text = "RAE";
		this.lblIsNotRecipes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblIsNotRecipes.Visible = false;
		this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.Label value71 = this.lblProfessionLvl;
		this.panel2.Controls.Add(value71);
		System.Windows.Forms.Label value72 = this.lblProfession;
		this.panel2.Controls.Add(value72);
		System.Windows.Forms.PictureBox value73 = this.pictureBox2;
		this.panel2.Controls.Add(value73);
		System.Drawing.Point location78 = new System.Drawing.Point(13, 32);
		this.panel2.Location = location78;
		this.panel2.Name = "panel2";
		System.Drawing.Size size84 = new System.Drawing.Size(299, 27);
		this.panel2.Size = size84;
		this.panel2.TabIndex = 8;
		this.panel2.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.panel2.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.panel2.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.lblProfessionLvl.AutoSize = true;
		System.Drawing.Color transparent6 = System.Drawing.Color.Transparent;
		this.lblProfessionLvl.BackColor = transparent6;
		this.lblProfessionLvl.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor31 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblProfessionLvl.ForeColor = foreColor31;
		System.Drawing.Point location79 = new System.Drawing.Point(153, 5);
		this.lblProfessionLvl.Location = location79;
		this.lblProfessionLvl.Name = "lblProfessionLvl";
		System.Drawing.Size size85 = new System.Drawing.Size(21, 13);
		this.lblProfessionLvl.Size = size85;
		this.lblProfessionLvl.TabIndex = 4;
		this.lblProfessionLvl.Text = "Lv.";
		this.lblProfession.AutoSize = true;
		System.Drawing.Color transparent7 = System.Drawing.Color.Transparent;
		this.lblProfession.BackColor = transparent7;
		this.lblProfession.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor32 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblProfession.ForeColor = foreColor32;
		System.Drawing.Point location80 = new System.Drawing.Point(12, 5);
		this.lblProfession.Location = location80;
		this.lblProfession.Name = "lblProfession";
		System.Drawing.Size size86 = new System.Drawing.Size(54, 13);
		this.lblProfession.Size = size86;
		this.lblProfession.TabIndex = 3;
		this.lblProfession.Text = "Profession";
		this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pictureBox2.Image = GetResourceImageSafe(resources, "pictureBox2.Image");
		System.Drawing.Point location81 = new System.Drawing.Point(0, 0);
		this.pictureBox2.Location = location81;
		this.pictureBox2.Name = "pictureBox2";
		System.Drawing.Size size87 = new System.Drawing.Size(299, 27);
		this.pictureBox2.Size = size87;
		this.pictureBox2.TabIndex = 5;
		this.pictureBox2.TabStop = false;
		this.pictureBox2.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.pictureBox2.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.pictureBox2.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.picExit_normal.Image = GetResourceImageSafe(resources, "picExit_normal.Image");
		System.Drawing.Point location82 = new System.Drawing.Point(12, 10);
		this.picExit_normal.Location = location82;
		this.picExit_normal.Name = "picExit_normal";
		System.Drawing.Size size88 = new System.Drawing.Size(16, 16);
		this.picExit_normal.Size = size88;
		this.picExit_normal.TabIndex = 9;
		this.picExit_normal.TabStop = false;
		this.picExit_normal.Visible = false;
		this.picExit_mousemove.Image = GetResourceImageSafe(resources, "picExit_mousemove.Image");
		System.Drawing.Point location83 = new System.Drawing.Point(34, 10);
		this.picExit_mousemove.Location = location83;
		this.picExit_mousemove.Name = "picExit_mousemove";
		System.Drawing.Size size89 = new System.Drawing.Size(16, 16);
		this.picExit_mousemove.Size = size89;
		this.picExit_mousemove.TabIndex = 10;
		this.picExit_mousemove.TabStop = false;
		this.picExit_mousemove.Visible = false;
		this.picExit.Image = GetResourceImageSafe(resources, "picExit.Image");
		System.Drawing.Point location84 = new System.Drawing.Point(301, 10);
		this.picExit.Location = location84;
		this.picExit.Name = "picExit";
		System.Drawing.Size size90 = new System.Drawing.Size(16, 16);
		this.picExit.Size = size90;
		this.picExit.TabIndex = 11;
		this.picExit.TabStop = false;
		this.picExit.Click += new System.EventHandler(picExit_Click);
		this.picExit.MouseEnter += new System.EventHandler(picExit_MouseEnter);
		this.picExit.MouseLeave += new System.EventHandler(picExit_MouseLeave);
		this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75f);
		System.Drawing.Color foreColor33 = System.Drawing.Color.FromArgb(119, 119, 94);
		this.label8.ForeColor = foreColor33;
		this.label8.Image = GetResourceImageSafe(resources, "label8.Image");
		System.Drawing.Point location85 = new System.Drawing.Point(166, 465);
		this.label8.Location = location85;
		this.label8.Name = "label8";
		System.Drawing.Size size91 = new System.Drawing.Size(65, 22);
		this.label8.Size = size91;
		this.label8.TabIndex = 18;
		this.label8.Text = "Cancel";
		this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75f);
		System.Drawing.Color foreColor34 = System.Drawing.Color.FromArgb(119, 119, 94);
		this.label9.ForeColor = foreColor34;
		this.label9.Image = GetResourceImageSafe(resources, "label9.Image");
		System.Drawing.Point location86 = new System.Drawing.Point(97, 465);
		this.label9.Location = location86;
		this.label9.Name = "label9";
		System.Drawing.Size size92 = new System.Drawing.Size(65, 22);
		this.label9.Size = size92;
		this.label9.TabIndex = 17;
		this.label9.Text = "Make";
		this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.TabButton_mouseenter.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor35 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.TabButton_mouseenter.ForeColor = foreColor35;
		this.TabButton_mouseenter.Image = GetResourceImageSafe(resources, "TabButton_mouseenter.Image");
		System.Drawing.Point location87 = new System.Drawing.Point(305, 89);
		this.TabButton_mouseenter.Location = location87;
		this.TabButton_mouseenter.Name = "TabButton_mouseenter";
		System.Drawing.Size size93 = new System.Drawing.Size(65, 22);
		this.TabButton_mouseenter.Size = size93;
		this.TabButton_mouseenter.TabIndex = 18;
		this.TabButton_mouseenter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.TabButton_mouseenter.Visible = false;
		this.TabButton_normal.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor36 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.TabButton_normal.ForeColor = foreColor36;
		this.TabButton_normal.Image = GetResourceImageSafe(resources, "TabButton_normal.Image");
		System.Drawing.Point location88 = new System.Drawing.Point(305, 66);
		this.TabButton_normal.Location = location88;
		this.TabButton_normal.Name = "TabButton_normal";
		System.Drawing.Size size94 = new System.Drawing.Size(65, 22);
		this.TabButton_normal.Size = size94;
		this.TabButton_normal.TabIndex = 17;
		this.TabButton_normal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.TabButton_normal.Visible = false;
		this.TabButton_mousedown.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor37 = System.Drawing.Color.FromArgb(240, 240, 240);
		this.TabButton_mousedown.ForeColor = foreColor37;
		this.TabButton_mousedown.Image = GetResourceImageSafe(resources, "TabButton_mousedown.Image");
		System.Drawing.Point location89 = new System.Drawing.Point(305, 111);
		this.TabButton_mousedown.Location = location89;
		this.TabButton_mousedown.Name = "TabButton_mousedown";
		System.Drawing.Size size95 = new System.Drawing.Size(65, 22);
		this.TabButton_mousedown.Size = size95;
		this.TabButton_mousedown.TabIndex = 19;
		this.TabButton_mousedown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.TabButton_mousedown.Visible = false;
		System.Windows.Forms.ToolStripItem[] toolStripItems2 = new System.Windows.Forms.ToolStripItem[2] { this.mnuUndo, this.mnuRedo };
		this.menuStrip.Items.AddRange(toolStripItems2);
		System.Drawing.Point location90 = new System.Drawing.Point(0, 0);
		this.menuStrip.Location = location90;
		this.menuStrip.Name = "menuStrip";
		System.Drawing.Size size96 = new System.Drawing.Size(326, 24);
		this.menuStrip.Size = size96;
		this.menuStrip.TabIndex = 20;
		this.menuStrip.Visible = false;
		this.mnuUndo.Name = "mnuUndo";
		this.mnuUndo.ShortcutKeys = System.Windows.Forms.Keys.Z | System.Windows.Forms.Keys.Control;
		System.Drawing.Size size97 = new System.Drawing.Size(73, 20);
		this.mnuUndo.Size = size97;
		this.mnuUndo.Text = "Cancel";
		this.mnuUndo.Click += new System.EventHandler(mnuUndo_Click);
		this.mnuRedo.Name = "mnuRedo";
		this.mnuRedo.ShortcutKeys = System.Windows.Forms.Keys.Y | System.Windows.Forms.Keys.Control;
		System.Drawing.Size size98 = new System.Drawing.Size(63, 20);
		this.mnuRedo.Size = size98;
		this.mnuRedo.Text = "Return";
		this.mnuRedo.Click += new System.EventHandler(mnuRedo_Click);
		this.picBackground.Dock = System.Windows.Forms.DockStyle.Fill;
		this.picBackground.Image = GetResourceImageSafe(resources, "picBackground.Image");
		System.Drawing.Point location91 = new System.Drawing.Point(0, 0);
		this.picBackground.Location = location91;
		this.picBackground.Name = "picBackground";
		System.Drawing.Size size99 = new System.Drawing.Size(326, 496);
		this.picBackground.Size = size99;
		this.picBackground.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picBackground.TabIndex = 49;
		this.picBackground.TabStop = false;
		this.picBackground.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.picBackground.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.picBackground.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.DragImage.Image = GetResourceImageSafe(resources, "DragImage.Image");
		System.Drawing.Point location92 = new System.Drawing.Point(308, 175);
		this.DragImage.Location = location92;
		this.DragImage.Name = "DragImage";
		System.Drawing.Size size100 = new System.Drawing.Size(32, 32);
		this.DragImage.Size = size100;
		this.DragImage.TabIndex = 49;
		this.DragImage.TabStop = false;
		this.DragImage.Visible = false;
		this.tmrTabsOpenPause.Interval = 200;
		this.tmrTabsOpenPause.Tick += new System.EventHandler(tmrTabsOpenPause_Tick);
		this.lblHelp.AutoSize = true;
		System.Drawing.Color backColor16 = System.Drawing.Color.FromArgb(50, 54, 66);
		this.lblHelp.BackColor = backColor16;
		this.lblHelp.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblHelp.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline);
		System.Drawing.Color foreColor38 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblHelp.ForeColor = foreColor38;
		System.Drawing.Point location93 = new System.Drawing.Point(284, 9);
		this.lblHelp.Location = location93;
		this.lblHelp.Name = "lblHelp";
		System.Drawing.Size size101 = new System.Drawing.Size(12, 15);
		this.lblHelp.Size = size101;
		this.lblHelp.TabIndex = 50;
		this.lblHelp.Text = "?";
		this.lblHelp.Click += new System.EventHandler(lblHelp_Click);
		System.Drawing.Color backColor17 = System.Drawing.Color.FromArgb(36, 42, 50);
		this.lblPreview.BackColor = backColor17;
		this.lblPreview.Font = new System.Drawing.Font("Segoe UI", 10.5f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color foreColor39 = System.Drawing.Color.FromArgb(239, 191, 72);
		this.lblPreview.ForeColor = foreColor39;
		System.Drawing.Point location94 = new System.Drawing.Point(108, 6);
		this.lblPreview.Location = location94;
		this.lblPreview.Name = "lblPreview";
		System.Drawing.Size size102 = new System.Drawing.Size(117, 17);
		this.lblPreview.Size = size102;
		this.lblPreview.TabIndex = 51;
		this.lblPreview.Text = "Preview";
		this.lblPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblPreview.Visible = false;
		this.lblPreview.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		this.lblPreview.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		this.lblPreview.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		this.AllowDrop = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor18 = System.Drawing.Color.FromArgb(20, 27, 37);
		this.BackColor = backColor18;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Drawing.Size clientSize = new System.Drawing.Size(326, 496);
		base.ClientSize = clientSize;
		System.Windows.Forms.Label value74 = this.lblPreview;
		base.Controls.Add(value74);
		System.Windows.Forms.Label value75 = this.lblHelp;
		base.Controls.Add(value75);
		System.Windows.Forms.PictureBox dragImage = this.DragImage;
		base.Controls.Add(dragImage);
		System.Windows.Forms.PictureBox emptyCell = this.EmptyCell;
		base.Controls.Add(emptyCell);
		System.Windows.Forms.Label tabButton_mousedown = this.TabButton_mousedown;
		base.Controls.Add(tabButton_mousedown);
		System.Windows.Forms.Label tabButton_mouseenter = this.TabButton_mouseenter;
		base.Controls.Add(tabButton_mouseenter);
		System.Windows.Forms.Label value76 = this.label8;
		base.Controls.Add(value76);
		System.Windows.Forms.Label tabButton_normal = this.TabButton_normal;
		base.Controls.Add(tabButton_normal);
		System.Windows.Forms.Label value77 = this.label9;
		base.Controls.Add(value77);
		System.Windows.Forms.PictureBox value78 = this.picExit;
		base.Controls.Add(value78);
		System.Windows.Forms.PictureBox value79 = this.picExit_mousemove;
		base.Controls.Add(value79);
		System.Windows.Forms.PictureBox value80 = this.picExit_normal;
		base.Controls.Add(value80);
		System.Windows.Forms.Panel value81 = this.panel2;
		base.Controls.Add(value81);
		System.Windows.Forms.Panel panel_Items = this.Panel_Items;
		base.Controls.Add(panel_Items);
		System.Windows.Forms.Button value82 = this.button1;
		base.Controls.Add(value82);
		System.Windows.Forms.Panel panel_RequiredItems = this.Panel_RequiredItems;
		base.Controls.Add(panel_RequiredItems);
		System.Windows.Forms.PictureBox value83 = this.picBackground;
		base.Controls.Add(value83);
		System.Windows.Forms.MenuStrip value84 = this.menuStrip;
		base.Controls.Add(value84);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.KeyPreview = true;
		base.MainMenuStrip = this.menuStrip;
		base.Name = "RecipesPreview";
		base.Opacity = 0.97;
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Orphea Core :: Prévia de receitas";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(RecipesPreview_FormClosing);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(RecipesPreview_KeyDown);
		base.MouseDown += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseDown);
		base.MouseMove += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseMove);
		base.MouseUp += new System.Windows.Forms.MouseEventHandler(RecipesPreview_MouseUp);
		((System.ComponentModel.ISupportInitialize)this.EmptyCell).EndInit();
		this.Panel_Items.ResumeLayout(false);
		this.Panel_Items.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.cell31).EndInit();
		this.ItemContextMenu.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.cell30).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell29).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell28).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell27).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell26).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell25).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell24).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell23).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell22).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell21).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell20).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell19).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell18).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell17).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell16).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell15).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell14).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell13).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell09).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell08).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell07).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell06).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell05).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell04).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell03).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell02).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell01).EndInit();
		((System.ComponentModel.ISupportInitialize)this.cell00).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
		this.Panel_RequiredItems.ResumeLayout(false);
		this.Panel_RequiredItems.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.Count).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Price).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.ResultIcon).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rcell0).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_normal).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picExit_mousemove).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picExit).EndInit();
		this.menuStrip.ResumeLayout(false);
		this.menuStrip.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picBackground).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DragImage).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public void CreatePreview(ITEMPOS ip, int TabIndex)
	{
		if (ip != null && ip.e >= 0 && ip.e < eLC.GetItemsCount(ip.l))
		{
			int num = 0;
			int num2 = 2;
			if (2 < eLC.GetFieldsCount(ip.l))
			{
				do
				{
					if (eLC.Lists[ip.l].elementTypes[num2].StartsWith("wstring"))
					{
						string text = "tab";
						Label label = (Label)Panel_Items.Controls[text + num];
						string value = eLC.GetValue(ip.l, ip.e, num2);
						label.Text = value;
						if (label.Text.Length > 7)
						{
							label.Text = label.Text.Substring(0, 7);
						}
						label.Tag = num2;
						num++;
					}
					num2++;
				}
				while (num2 < eLC.GetFieldsCount(ip.l));
			}
			if (((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix) != "ru")
			{
				lblPreview.Visible = true;
			}
			ServicePos = ip;
			eListCollection eListCollection2 = eLC;
			ItemType itemType = (ListType = eListCollection2.Lists[ip.l].ListType);
			int num3 = ((eListCollection2.Game == GAMES.PW && itemType == ItemType.PW_NPC_MAKE_SERVICE) ? 1 : 0);
			byte b = (byte)num3;
			bRecipesPW = b != 0;
			if (b != 0)
			{
				eList eList2 = eListCollection2.Lists[ip.l];
				ITEMPOS servicePos = ServicePos;
				int e = servicePos.e;
				int l = servicePos.l;
				int num4 = (CraftSkillID = eLC.GetValueI(l, e, eList2.get_fields("id_make_skill")));
				if (num4 > 0)
				{
					decimal value2 = num4;
					txtSkillName.Text = eLC.DecodedValues.DecodeValue(22, value2);
				}
				else
				{
					txtSkillName.Text = "";
					txtSkillLevel.Text = "";
				}
				lblIsNotRecipes.Visible = false;
			}
			else
			{
				txtSkillName.Text = "";
				txtSkillLevel.Text = "";
				lblPreview.Visible = true;
				lblIsNotRecipes.Visible = true;
			}
			int num5 = 4;
			do
			{
				string text2 = "tab";
				Label label2 = (Label)Panel_Items.Controls[text2 + num5];
				if (eLC.Game != GAMES.JD || ServicePos.l != 95)
				{
					label2.Enabled = true;
				}
				else
				{
					label2.Text = "";
					label2.Enabled = false;
				}
				num5++;
			}
			while (num5 < 8);
			SelectTab(TabIndex);
			InitStageIndex = eLC.ActionsHistory.CurrentStageIndex;
		}
		else if (base.Visible)
		{
			Close();
		}
	}

	private void RecipesPreview_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing)
		{
			CommonStorage.Params.ShowMainPreviewWindow = false;
		}
		Hide();
		e.Cancel = true;
		GC.KeepAlive(this);
	}

	private void RecipesPreview_MouseDown(object sender, MouseEventArgs e)
	{
		_ = Cursor;
		Point position = Cursor.Position;
		PrevCursorPos = position;
		IsMousePushed = true;
		GC.KeepAlive(this);
	}

	private void RecipesPreview_MouseUp(object sender, MouseEventArgs e)
	{
		IsMousePushed = false;
	}

	private void RecipesPreview_MouseMove(object sender, MouseEventArgs e)
	{
		if (!RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove)
		{
			RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove = true;
			if (IsMousePushed)
			{
				_ = Cursor;
				Point position = Cursor.Position;
				int num = base.Left - PrevCursorPos.X;
				base.Left = position.X + num;
				_ = Cursor;
				Point position2 = Cursor.Position;
				int num2 = base.Top - PrevCursorPos.Y;
				base.Top = position2.Y + num2;
				_ = Cursor;
				Point position3 = Cursor.Position;
				PrevCursorPos = position3;
			}
			RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove = false;
			GC.KeepAlive(this);
		}
	}

	private void picExit_MouseEnter(object sender, EventArgs e)
	{
		picExit.Image = picExit_mousemove.Image;
		GC.KeepAlive(this);
	}

	private void picExit_MouseLeave(object sender, EventArgs e)
	{
		picExit.Image = picExit_normal.Image;
		GC.KeepAlive(this);
	}

	private void picExit_Click(object sender, EventArgs e)
	{
		RecipesPreview_FormClosing(null, new FormClosingEventArgs(CloseReason.UserClosing, cancel: false));
	}

	private void Tabs_MouseEnter(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		if (SelectedTabIndex != GetTabIndex(label))
		{
			label.Image = TabButton_mouseenter.Image;
		}
		GC.KeepAlive(this);
	}

	private void Tabs_MouseLeave(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		if (SelectedTabIndex != GetTabIndex(label))
		{
			label.Image = TabButton_normal.Image;
		}
		GC.KeepAlive(this);
	}

	private void Tabs_MouseDown(object sender, MouseEventArgs e)
	{
		TabMousePressed = true;
		Label tab = (Label)sender;
		int num = GetTabIndex(tab);
		if (SelectedTabIndex != num)
		{
			SelectTab(num);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_TAB, num, 0);
		}
		TabMousePressed = false;
	}

	private void Tabs_Click(object sender, EventArgs e)
	{
	}

	private int GetTabIndex(Label Tab)
	{
		int startIndex = Tab.Name.Length - 1;
		int result = Convert.ToInt32(Tab.Name.Substring(startIndex));
		GC.KeepAlive(this);
		return result;
	}

	private void SelectTab(int TabIndex, [MarshalAs(UnmanagedType.U1)] bool AutoSelectCell)
	{
		SelectedTabIndex = TabIndex;
		string text = "tab";
		Label label = (SelectedTab = (Label)Panel_Items.Controls[text + TabIndex]);
		IntPtr handle = base.Handle;
		if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle)
		{
			label.Focus();
		}
		label.Image = TabButton_mousedown.Image;
		int num = 0;
		do
		{
			if (num != SelectedTabIndex)
			{
				string text2 = "tab";
				((Label)Panel_Items.Controls[text2 + num]).Image = TabButton_normal.Image;
			}
			num++;
		}
		while (num < 8);
		int num2 = -1;
		byte b = ((!bRecipesPW) ? ((byte)1) : ((byte)0));
		int[] tabFieldsIndicies = GetTabFieldsIndicies(label, b != 0);
		int num3 = 0;
		if (0 < (nint)tabFieldsIndicies.LongLength)
		{
			do
			{
				int f = tabFieldsIndicies[num3];
				int num4 = num3;
				string text3 = "D2";
				string text4 = "cell";
				PictureBox pictureBox = (PictureBox)Panel_Items.Controls[text4 + num4.ToString(text3)];
				ITEMPOS iTEMPOS = eLC.FindItemPos(ServicePos, f);
				pictureBox.Tag = new ITEMPOS_f(iTEMPOS, f);
				if (iTEMPOS == null)
				{
					pictureBox.Image = EmptyCell.Image;
				}
				else
				{
					Image image = eLC.GetIcon(iTEMPOS, bRealSize: false, 32);
					pictureBox.Image = image;
					eListCollection eListCollection2 = eLC;
					if (eListCollection2.Game == GAMES.PW && ListType == ItemType.PW_NPC_MAKE_SERVICE)
					{
						eList eList2 = eListCollection2.Lists[iTEMPOS.l];
						int e = iTEMPOS.e;
						int l = iTEMPOS.l;
						if (eLC.GetValueI(l, e, eList2.get_fields("id_skill")) != CraftSkillID)
						{
							pictureBox.Image = global::RSGlobal.RSGlobal.BlurImage(pictureBox.Image);
						}
					}
					if (num2 < 0)
					{
						num2 = num3;
					}
				}
				num3++;
			}
			while (num3 < (nint)tabFieldsIndicies.LongLength);
		}
		if (AutoSelectCell)
		{
			SelectCell(num2);
		}
	}

	private void SelectTab(int TabIndex)
	{
		SelectTab(TabIndex, AutoSelectCell: true);
	}

	private void Cells_Click(object sender, EventArgs e)
	{
	}

	private int GetCellIndex(PictureBox Cell)
	{
		int startIndex = Cell.Name.Length - 2;
		int result = Convert.ToInt32(Cell.Name.Substring(startIndex));
		GC.KeepAlive(this);
		return result;
	}

	private void SelectCell(int CellIndex)
	{
		norefresh = true;
		int num = 0;
		List<int> list = new List<int>();
		int num11;
		if (CellIndex > -1)
		{
			int num2 = CellIndex;
			string text = "D2";
			string text2 = "cell";
			PictureBox pictureBox = (PictureBox)Panel_Items.Controls[text2 + num2.ToString(text)];
			if (pictureBox.Tag == null)
			{
				GC.KeepAlive(this);
				return;
			}
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle)
			{
				pictureBox.Focus();
			}
			ITEMPOS itemPos = ((ITEMPOS_f)pictureBox.Tag).ItemPos;
			if (itemPos == null)
			{
				GC.KeepAlive(this);
				return;
			}
			if (bRecipesPW)
			{
				int result_f = -1;
				ITEMPOS iTEMPOS = eLC.GenerateRecipeResult(itemPos, ref result_f, bRandomItem: true);
				if (iTEMPOS == null)
				{
					GC.KeepAlive(this);
					return;
				}
				SelectedCell = pictureBox;
				SelectedCellItem = itemPos;
				Image image = eLC.GetIcon(itemPos, bRealSize: false, 32);
				pictureBox.Image = image;
				eList eList2 = eLC.Lists[itemPos.l];
				int e = itemPos.e;
				int l = itemPos.l;
				int valueI = eLC.GetValueI(l, e, eList2.get_fields("id_skill"));
				if (valueI != CraftSkillID)
				{
					pictureBox.Image = global::RSGlobal.RSGlobal.BlurImage(pictureBox.Image);
				}
				ResultIcon.Tag = new ITEMPOS_f(iTEMPOS, result_f);
				Image image2 = eLC.GetIcon(iTEMPOS, bRealSize: false, 32);
				ResultIcon.Image = image2;
				ResultIcon.Enabled = true;
				int num3 = eLC.findex(itemPos.l, "num_to_make");
				string value = eLC.GetValue(itemPos.l, itemPos.e, num3);
				ResultNum.Text = value;
				ResultNum.Tag = num3;
				ResultNum.Enabled = true;
				int num4 = eLC.findex(itemPos.l, "price");
				int valueI2 = eLC.GetValueI(itemPos.l, itemPos.e, num4);
				Price.Text = valueI2.ToString("N0");
				Price.Tag = num4;
				Price.Enabled = true;
				if (valueI == CraftSkillID)
				{
					if (valueI > 0)
					{
						decimal value2 = valueI;
						txtSkillName.Text = eLC.DecodedValues.DecodeValue(22, value2);
						eList eList3 = eLC.Lists[itemPos.l];
						int e2 = itemPos.e;
						int l2 = itemPos.l;
						int valueI3 = eLC.GetValueI(l2, e2, eList3.get_fields("skill_level"));
						txtSkillLevel.Text = valueI3.ToString();
					}
					else
					{
						txtSkillName.Text = "";
						txtSkillLevel.Text = "";
					}
				}
				else
				{
					string text3 = TextStorage.TEXTS._GetText(164, 0, null);
					txtSkillName.Text = text3;
					txtSkillLevel.Text = "";
				}
				eListCollection eListCollection2 = eLC;
				if (eListCollection2.Version >= 27)
				{
					int f = eListCollection2.Lists[itemPos.l].get_fields("id_upgrade_equip");
					ITEMPOS iTEMPOS2 = eLC.FindItemPos(itemPos, f);
					if (iTEMPOS2 != null)
					{
						rcell0.Enabled = true;
						Image image3 = eLC.GetIcon(iTEMPOS2, bRealSize: false, 32);
						rcell0.Image = image3;
						rcell0.Tag = new ITEMPOS_f(iTEMPOS2, f);
						rnum0.Text = "1";
						rnum0.Enabled = false;
						num = 1;
					}
				}
				int num5 = 1;
				do
				{
					int num6 = num5;
					eList eList4 = eLC.Lists[itemPos.l];
					string text4 = "_id";
					string text5 = "materials_";
					int num7 = eList4.get_fields(string.Concat(text5 + num6, text4));
					ITEMPOS iTEMPOS3 = eLC.FindItemPos(itemPos, num7);
					if (iTEMPOS3 == null)
					{
						list.Add(num7);
					}
					else
					{
						string text6 = "rcell";
						PictureBox pictureBox2 = (PictureBox)Panel_RequiredItems.Controls[text6 + num];
						string text7 = "rnum";
						TextBox textBox = (TextBox)Panel_RequiredItems.Controls[text7 + num];
						pictureBox2.Enabled = true;
						Image image4 = eLC.GetIcon(iTEMPOS3, bRealSize: false, 32);
						pictureBox2.Image = image4;
						pictureBox2.Tag = new ITEMPOS_f(iTEMPOS3, num7);
						string value3 = eLC.GetValue(itemPos.l, itemPos.e, num7 + 1);
						textBox.Text = value3;
						textBox.Enabled = true;
						textBox.Tag = num7 + 1;
						num++;
					}
					if (num == 8)
					{
						break;
					}
					num5++;
				}
				while (num5 <= 32);
			}
			else
			{
				SelectedCellItem = itemPos;
				Image image5 = eLC.GetIcon(itemPos, bRealSize: false, 32);
				ResultIcon.Image = image5;
				int f2 = ((ITEMPOS_f)pictureBox.Tag).f;
				ResultIcon.Tag = new ITEMPOS_f(itemPos, f2);
				ResultNum.Text = "1";
				ResultNum.Enabled = false;
				int num8 = eLC.Lists[itemPos.l].get_fields("shop_price");
				if (num8 > 0)
				{
					uint gamePricePW = (uint)CStorage.GetGamePricePW(eLC.GetValueI(itemPos.l, itemPos.e, num8));
					if (gamePricePW > 99999)
					{
						uint num9 = gamePricePW;
						Price.Text = num9.ToString("N0");
					}
					else
					{
						uint num10 = gamePricePW;
						Price.Text = num10.ToString();
					}
					Price.Tag = num8;
					Price.Enabled = true;
					num11 = 0;
					goto IL_07c5;
				}
				Price.Text = "1";
				Price.Enabled = false;
			}
		}
		else
		{
			ResultIcon.Image = EmptyCell.Image;
			ResultIcon.Tag = null;
			ResultIcon.Enabled = false;
			ResultNum.Text = "";
			ResultNum.Enabled = false;
			Price.Text = "";
			Price.Enabled = false;
		}
		num11 = 0;
		if (num < 8)
		{
			goto IL_07c5;
		}
		goto IL_08c0;
		IL_07c5:
		do
		{
			string text8 = "rcell";
			PictureBox pictureBox3 = (PictureBox)Panel_RequiredItems.Controls[text8 + (num + num11)];
			string text9 = "rnum";
			TextBox textBox2 = (TextBox)Panel_RequiredItems.Controls[text9 + (num + num11)];
			pictureBox3.Image = EmptyCell.Image;
			textBox2.Text = "";
			textBox2.Enabled = false;
			if (num11 >= list.Count)
			{
				pictureBox3.Enabled = false;
			}
			else
			{
				pictureBox3.Enabled = true;
				pictureBox3.Tag = new ITEMPOS_f(null, list[num11]);
				int num12 = list[num11] + 1;
				textBox2.Tag = num12;
			}
			num11++;
		}
		while (num11 + num < 8);
		goto IL_08c0;
		IL_08c0:
		norefresh = false;
	}

	private void Cells_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void Cells_MouseHover(object sender, EventArgs e)
	{
		if (eLC.Game != GAMES.PW)
		{
			return;
		}
		ITEMPOS itemPos = ((ITEMPOS_f)((PictureBox)sender).Tag).ItemPos;
		if (itemPos != null)
		{
			if (bRecipesPW)
			{
				int result_f = 0;
				ITEMPOS iTEMPOS = eLC.GenerateRecipeResult(itemPos, ref result_f, bRandomItem: true);
				if (iTEMPOS != null && CommonStorage.Params.ToolTipFieldsNumLimit > 0)
				{
					if (HINTS.ToolTipWindow != null)
					{
						HINTS.ShowElementToolTip(((Control)sender).Handle, iTEMPOS, IsShopPrice: false, bUnlimited: false, null);
					}
				}
				else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
				{
					HINTS.ToolTipWindow.SmoothHide();
				}
			}
			else
			{
				IntPtr handle = ((Control)sender).Handle;
				ItemsToolTip1.ShowItemToolTip(handle, itemPos, IsShopPrice: true, bSmooth: true);
			}
		}
		else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void RCells_MouseHover(object sender, EventArgs e)
	{
		PictureBox pictureBox = (PictureBox)sender;
		if (pictureBox.Tag != null)
		{
			ITEMPOS itemPos = ((ITEMPOS_f)pictureBox.Tag).ItemPos;
			if (itemPos != null && CommonStorage.Params.ToolTipFieldsNumLimit > 0)
			{
				if (HINTS.ToolTipWindow != null)
				{
					HINTS.ShowElementToolTip(((Control)sender).Handle, itemPos, IsShopPrice: false, bUnlimited: false, null);
				}
			}
			else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
			{
				HINTS.ToolTipWindow.SmoothHide();
			}
		}
		GC.KeepAlive(this);
	}

	private void ResultIcon_MouseHover(object sender, EventArgs e)
	{
		ITEMPOS itemPos = ((ITEMPOS_f)((PictureBox)sender).Tag).ItemPos;
		if (itemPos != null)
		{
			ItemsToolTip1.AnullItem();
			if (HINTS.ToolTipWindow != null)
			{
				HINTS.ShowElementToolTip(((Control)sender).Handle, itemPos, IsShopPrice: false, bUnlimited: false, null);
			}
		}
		else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void Cells_MouseUp(object sender, MouseEventArgs e)
	{
		PictureBox pictureBox = (PictureBox)sender;
		IsResultItemContext = false;
		IsRequeiredItemsContext = false;
		mnuGoToItem.Visible = true;
		mnuSep1.Visible = true;
		mnuAddItem.Visible = true;
		mnuDeleteItem.Visible = true;
		mnuChangeItem.Visible = true;
		string text = "ResultIcon";
		if (pictureBox.Name == text)
		{
			IsResultItemContext = true;
			mnuAddItem.Visible = false;
			mnuDeleteItem.Visible = false;
		}
		else
		{
			string value = "rcell";
			if (pictureBox.Name.StartsWith(value))
			{
				IsRequeiredItemsContext = true;
			}
			if (((ITEMPOS_f)pictureBox.Tag).ItemPos != null)
			{
				mnuAddItem.Visible = false;
			}
			else
			{
				mnuGoToItem.Visible = false;
				mnuSep1.Visible = false;
				mnuChangeItem.Visible = false;
				mnuDeleteItem.Visible = false;
			}
		}
		ContextCell = pictureBox;
	}

	private void mnuGoToItem_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
			return;
		}
		if (((ITEMPOS_f)ContextCell.Tag).ItemPos != null)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_LIST, ((ITEMPOS_f)ContextCell.Tag).ItemPos.l, 0);
			int e2 = ((ITEMPOS_f)ContextCell.Tag).ItemPos.e;
			IntPtr objectPointer = global::RSGlobal.RSGlobal.GetObjectPointer(new int[1] { e2 });
			IntPtr handle = ElementsWindow.Handle;
			int e3 = ((ITEMPOS_f)ContextCell.Tag).ItemPos.e;
			global::RSGlobal.RSGlobal.SendMessage(handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_ITEMS, new int[1] { e3 }.Length, objectPointer);
		}
		GC.KeepAlive(this);
	}

	private void ChangeValue(object sender, EventArgs e)
	{
		if (norefresh)
		{
			return;
		}
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
			return;
		}
		Control control = (Control)sender;
		int f = (int)control.Tag;
		string text2;
		if (sender.GetType() == typeof(NumericUpDown))
		{
			text2 = ((NumericUpDown)sender).Value.ToString();
		}
		else
		{
			string newValue = "";
			string oldValue = ",";
			text2 = control.Text.Replace(oldValue, newValue);
		}
		if (!global::RSGlobal.RSGlobal.IsUIntFast(text2))
		{
			GC.KeepAlive(this);
			return;
		}
		ITEMPOS selectedCellItem = SelectedCellItem;
		eLC.SetValue(selectedCellItem.l, selectedCellItem.e, f, text2, AutoSaveStage: true);
		bValueChanged = true;
	}

	private void mnuUndo_Click(object sender, EventArgs e)
	{
	}

	private void mnuRedo_Click(object sender, EventArgs e)
	{
	}

	private void Cells_DoubleClick(object sender, EventArgs e)
	{
		PictureBox cell = (PictureBox)sender;
		if (ShowSelectItem(cell, ServicePos, IsRequiredItem: false))
		{
			SelectCell(GetCellIndex(cell));
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool ShowSelectItem(PictureBox Cell, ITEMPOS DestItemPos, [MarshalAs(UnmanagedType.U1)] bool IsRequiredItem)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
			return false;
		}
		ITEMPOS itemPos = ((ITEMPOS_f)Cell.Tag).ItemPos;
		int f = ((ITEMPOS_f)Cell.Tag).f;
		if (itemPos != null)
		{
			ItemsWindow1.newitemlist = itemPos.l;
			ItemsWindow1.newitemindex = itemPos.e;
		}
		else
		{
			ItemsWindow1.newitemlist = -1;
			ItemsWindow1.newitemindex = -1;
		}
		ItemsWindow1.newlistsindices = eLC.GetFieldLists(DestItemPos.l, DestItemPos.e, f);
		ItemsWindow1.bMultiSelect = false;
		CStorage.ResetBuffer();
		if (ItemsWindow1.ShowDialog() == DialogResult.OK)
		{
			if (IsRequiredItem && itemPos == null)
			{
				int num = 0;
				do
				{
					string text2 = "rcell";
					PictureBox pictureBox = (PictureBox)Panel_RequiredItems.Controls[text2 + num];
					if (((ITEMPOS_f)pictureBox.Tag).ItemPos != null)
					{
						num++;
						continue;
					}
					Cell = pictureBox;
					f = ((ITEMPOS_f)pictureBox.Tag).f;
					string text3 = "rnum";
					TextBox textBox = (TextBox)Panel_RequiredItems.Controls[text3 + num];
					textBox.Enabled = true;
					textBox.Text = "1";
					break;
				}
				while (num < 8);
			}
			int num2 = Convert.ToInt32(CommonStorage.sData);
			itemPos = eLC.FindItemPos(eLC.GetFieldLists(DestItemPos.l, DestItemPos.e, f), num2);
			if (itemPos == null)
			{
				GC.KeepAlive(this);
				return false;
			}
			int num3 = num2;
			string value = num3.ToString();
			eLC.SetValue(DestItemPos.l, DestItemPos.e, f, value, AutoSaveStage: true);
			Cell.Tag = new ITEMPOS_f(itemPos, f);
			Image image = eLC.GetIcon(itemPos, bRealSize: false, 32);
			Cell.Image = image;
			if (ServicePos.Equals(DestItemPos))
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, f, 0);
			}
			else
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_ELEMENTS_REFERENCES, 0, 0);
			}
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
			GC.KeepAlive(this);
			return true;
		}
		return false;
	}

	private void Cells_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			PictureBox pictureBox = (PictureBox)sender;
			if ((DraggedCell_ItemPos_f = ((ITEMPOS_f)pictureBox.Tag).Clone()).ItemPos != null)
			{
				DraggedCell = pictureBox;
				DraggedCellImage = new Bitmap(pictureBox.Image);
				PrevCell = null;
				DragActive = true;
				object[] vars = new object[0];
				eLC.ActionsHistory.SubStagesBegin(-1, null, 163, vars);
				IsCellsChanged = false;
				pictureBox.DoDragDrop(pictureBox.Image, DragDropEffects.Move);
			}
		}
		GC.KeepAlive(this);
	}

	private void Cells_MouseDown(object sender, MouseEventArgs e)
	{
		PictureBox cell = (PictureBox)sender;
		int cellIndex = GetCellIndex(cell);
		SelectCell(cellIndex);
	}

	private void Cells_DragEnter(object sender, DragEventArgs e)
	{
		if (RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove)
		{
			return;
		}
		if (DragActive && e.Data.GetDataPresent(DataFormats.Bitmap))
		{
			e.Effect = DragDropEffects.Move;
			PictureBox pictureBox = (PictureBox)sender;
			int f = DraggedCell_ItemPos_f.f;
			int f2 = ((ITEMPOS_f)pictureBox.Tag).f;
			if (f == f2)
			{
				GC.KeepAlive(this);
				return;
			}
			if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
			{
				object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
				string text = TextStorage.TEXTS._GetText(913, 0, vars);
				HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
				GC.KeepAlive(this);
				return;
			}
			RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove = true;
			ITEMPOS servicePos = ServicePos;
			string value = eLC.GetValueI(servicePos.l, servicePos.e, f).ToString();
			ITEMPOS servicePos2 = ServicePos;
			string value2 = eLC.GetValueI(servicePos2.l, servicePos2.e, f2).ToString();
			int[] itemsindices = new int[1] { ServicePos.e };
			int[] fieldsindices = RAE.RSGlobal.iarr(f, f2);
			eLC.ActionsHistory.stChangeFields(ServicePos.l, itemsindices, fieldsindices, -1, null);
			ITEMPOS servicePos3 = ServicePos;
			eLC.SetValue(servicePos3.l, servicePos3.e, f, value2, AutoSaveStage: false);
			ITEMPOS servicePos4 = ServicePos;
			eLC.SetValue(servicePos4.l, servicePos4.e, f2, value, AutoSaveStage: false);
			eLC.ActionsHistory.Complete();
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, f, 0);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, f2, 0);
			SelectTab(SelectedTabIndex, AutoSelectCell: false);
			DraggedCell = pictureBox;
			DraggedCellImage = new Bitmap(pictureBox.Image);
			DraggedCell_ItemPos_f = ((ITEMPOS_f)pictureBox.Tag).Clone();
			SelectedCell = pictureBox;
			SelectedCellItem = ((ITEMPOS_f)pictureBox.Tag).ItemPos;
			IsCellsChanged = true;
		}
		else
		{
			e.Effect = DragDropEffects.None;
		}
		RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove = false;
		GC.KeepAlive(this);
	}

	private void Cells_DragDrop(object sender, DragEventArgs e)
	{
		DragActive = false;
		if (IsCellsChanged)
		{
			eLC.ActionsHistory.SubStagesComplete(-1, null);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
		}
		else
		{
			eLC.ActionsHistory.CancelLastStage(cancelSuperStage: false);
		}
		GC.KeepAlive(this);
	}

	private void Tabs_DragEnter(object sender, DragEventArgs e)
	{
		if (RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove)
		{
			return;
		}
		try
		{
			RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove = true;
			Label label = (Label)sender;
			if (DragActive && e.Data.GetDataPresent(DataFormats.Bitmap))
			{
				if (!TabsDragToolTipShowed)
				{
					TabsDragToolTipShowed = true;
				}
				TabsPaused = true;
				tmrTabsOpenPause.Enabled = true;
				while (TabsPaused)
				{
					Application.DoEvents();
				}
				_ = Cursor;
				int num = Cursor.Position.X;
				_ = Cursor;
				int num2 = Cursor.Position.Y;
				int num3 = Panel_Items.Left + label.Left;
				int num4 = base.Left + num3;
				int num5 = Panel_Items.Top + label.Top;
				int num6 = base.Top + num5;
				int num7 = label.Width + num4;
				int num8 = label.Height + num6;
				int num9 = ((num - num4 > 0 && num7 - num > 0) ? 1 : 0);
				bool flag = (byte)num9 != 0;
				int num10 = ((num2 - num6 > 0 && num8 - num2 > 0) ? 1 : 0);
				bool flag2 = (byte)num10 != 0;
				int num11 = ((flag && flag2) ? 1 : 0);
				if ((byte)num11 == 0)
				{
					return;
				}
				e.Effect = DragDropEffects.None;
				int num12 = GetTabIndex(label);
				if (SelectedTabIndex != num12)
				{
					SelectTab(GetTabIndex(label), AutoSelectCell: false);
				}
			}
			else if (e.Data.GetDataPresent(DataFormats.StringFormat))
			{
				e.Effect = DragDropEffects.Move;
				Label selectedTab = SelectedTab;
				if (label == selectedTab)
				{
					return;
				}
				if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
				{
					object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
					string text = TextStorage.TEXTS._GetText(913, 0, vars);
					HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
					return;
				}
				int l = ServicePos.l;
				int[] array = eLC.GetPageAllFields(l, GetTabIndex(selectedTab)).ToArray();
				int l2 = ServicePos.l;
				int[] array2 = eLC.GetPageAllFields(l2, GetTabIndex(label)).ToArray();
				int num13 = array[0];
				int num14 = array2[0];
				int num15 = array.Length;
				int[] array3 = new int[num15 << 1];
				Array.Copy(array, 0, array3, 0, num15);
				Array.Copy(array2, 0, array3, num15, num15);
				int e2 = ServicePos.e;
				int[] itemsindices = new int[1] { e2 };
				int l3 = ServicePos.l;
				eLC.ActionsHistory.stChangeFields(l3, itemsindices, array3, 324, null);
				object[] array4 = new object[2];
				ITEMPOS servicePos = ServicePos;
				string value = eLC.GetValue(servicePos.l, servicePos.e, num13);
				array4[0] = value;
				ITEMPOS servicePos2 = ServicePos;
				string value2 = eLC.GetValue(servicePos2.l, servicePos2.e, num14);
				array4[1] = value2;
				eLC.ActionsHistory.Stage.CaptionVars = array4;
				object[] array5 = new object[num15];
				object[] array6 = new object[num15];
				ITEMPOS servicePos3 = ServicePos;
				Array.Copy(eLC.Lists[servicePos3.l].elementValues[servicePos3.e], num13, array5, 0, num15);
				ITEMPOS servicePos4 = ServicePos;
				Array.Copy(eLC.Lists[servicePos4.l].elementValues[servicePos4.e], num14, array6, 0, num15);
				ITEMPOS servicePos5 = ServicePos;
				Array.Copy(array5, 0, eLC.Lists[servicePos5.l].elementValues[servicePos5.e], num14, num15);
				ITEMPOS servicePos6 = ServicePos;
				Array.Copy(array6, 0, eLC.Lists[servicePos6.l].elementValues[servicePos6.e], num13, num15);
				eLC.ActionsHistory.Complete();
				string text2 = label.Text;
				label.Text = SelectedTab.Text;
				SelectedTab.Text = text2;
				Image image = label.Image;
				label.Image = SelectedTab.Image;
				SelectedTab.Image = image;
				SelectedTab = label;
				SelectedTabIndex = GetTabIndex(label);
				IntPtr handle = ElementsWindow.Handle;
				global::RSGlobal.RSGlobal.SendMessage(handle, global::RSGlobal.RSGlobal.WM_SELECT_TAB, SelectedTabIndex, 0);
				IntPtr handle2 = ElementsWindow.Handle;
				global::RSGlobal.RSGlobal.SendMessage(handle2, global::RSGlobal.RSGlobal.WM_REFRESH_CURRENT_ITEM, 0, 0);
				IntPtr handle3 = ElementsWindow.Handle;
				global::RSGlobal.RSGlobal.SendMessage(handle3, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
			}
		}
		catch (Exception e3)
		{
			RAE.RSGlobal.ShowHandledException(e3);
		}
		finally
		{
			RAE.RSGlobal.antirecurse_RecipesPreview_MouseMove = false;
		}
		GC.KeepAlive(this);
	}

	private void tmrTabsOpenPause_Tick(object sender, EventArgs e)
	{
		TabsPaused = false;
		tmrTabsOpenPause.Enabled = false;
		GC.KeepAlive(this);
	}

	private void mnuChangeItem_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
		}
		else if (IsResultItemContext)
		{
			if (ShowSelectItem(ResultIcon, SelectedCellItem, IsRequiredItem: false))
			{
				SelectCell(GetCellIndex(SelectedCell));
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, ((ITEMPOS_f)SelectedCell.Tag).f, 0);
			}
		}
		else if (IsRequeiredItemsContext)
		{
			ShowSelectItem(ContextCell, SelectedCellItem, IsRequiredItem: true);
		}
		else if (ShowSelectItem(ContextCell, ServicePos, IsRequiredItem: false))
		{
			SelectCell(GetCellIndex(ContextCell));
		}
	}

	private void mnuDeleteItem_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
			return;
		}
		_ = (ITEMPOS_f)ContextCell.Tag;
		int f = ((ITEMPOS_f)ContextCell.Tag).f;
		if (IsRequeiredItemsContext)
		{
			int[] itemsindices = new int[1] { SelectedCellItem.e };
			int[] fieldsindices = RAE.RSGlobal.iarr(f, f + 1);
			eLC.ActionsHistory.stChangeFields(SelectedCellItem.l, itemsindices, fieldsindices, 166, null);
			ITEMPOS selectedCellItem = SelectedCellItem;
			eLC.SetValue(selectedCellItem.l, selectedCellItem.e, f, "0", AutoSaveStage: false);
			ITEMPOS selectedCellItem2 = SelectedCellItem;
			eLC.SetValue(selectedCellItem2.l, selectedCellItem2.e, f + 1, "0", AutoSaveStage: false);
			eLC.ActionsHistory.Complete();
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_ELEMENTS_REFERENCES, 0, 0);
			SelectCell(GetCellIndex(SelectedCell));
		}
		else
		{
			ITEMPOS servicePos = ServicePos;
			eLC.SetValue(servicePos.l, servicePos.e, f, "0", AutoSaveStage: true);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, f, 0);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
			SelectTab(SelectedTabIndex);
		}
	}

	private void mnuAddItem_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
		}
		else if (IsRequeiredItemsContext)
		{
			ShowSelectItem(ContextCell, SelectedCellItem, IsRequiredItem: true);
		}
		else if (ShowSelectItem(ContextCell, ServicePos, IsRequiredItem: false))
		{
			SelectCell(GetCellIndex(ContextCell));
		}
	}

	private void ResultIcon_DoubleClick(object sender, EventArgs e)
	{
		if (ShowSelectItem(ResultIcon, SelectedCellItem, IsRequiredItem: false))
		{
			SelectCell(GetCellIndex(SelectedCell));
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, ((ITEMPOS_f)SelectedCell.Tag).f, 0);
		}
		GC.KeepAlive(this);
	}

	private void RCells_DoubleClick(object sender, EventArgs e)
	{
		ShowSelectItem(ContextCell, SelectedCellItem, IsRequiredItem: true);
	}

	private void txtTabName_Leave(object sender, EventArgs e)
	{
		ChangeTabName(txtTabName.Text);
		txtTabName.Visible = false;
		GC.KeepAlive(this);
	}

	private void txtTabName_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			ChangeTabName(txtTabName.Text);
			txtTabName.Visible = false;
		}
		GC.KeepAlive(this);
	}

	private void ChangeTabName(string NewName)
	{
		int changeNameCellIndex = ChangeNameCellIndex;
		string text = "tab";
		Label label = (Label)Panel_Items.Controls[text + changeNameCellIndex];
		if (label.Text != NewName)
		{
			if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
			{
				object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
				string text2 = TextStorage.TEXTS._GetText(913, 0, vars);
				HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text2, 3000);
				GC.KeepAlive(this);
				return;
			}
			int num = (int)label.Tag;
			ITEMPOS servicePos = ServicePos;
			eLC.SetValue(servicePos.l, servicePos.e, num, NewName, AutoSaveStage: true);
			label.Text = NewName;
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_FIELD, num, 0);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
		}
		GC.KeepAlive(this);
	}

	private void Tabs_DoubleClick(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		ChangeNameCellIndex = GetTabIndex(label);
		_ = Cursor;
		Point position = Cursor.Position;
		int left = Panel_Items.Left;
		int left2 = -20 - left - base.Left + position.X;
		txtTabName.Left = left2;
		_ = Cursor;
		Point position2 = Cursor.Position;
		int top = Panel_Items.Top;
		int top2 = 10 - top - base.Top + position2.Y;
		txtTabName.Top = top2;
		txtTabName.Text = label.Text;
		txtTabName.Visible = true;
		txtTabName.Focus();
		txtTabName.SelectAll();
		GC.KeepAlive(this);
	}

	private void lblHelp_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(167, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void ValueKeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			SelectedCell?.Focus();
		}
		GC.KeepAlive(this);
	}

	private void RecipesPreview_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void Tabs_MouseMove(object sender, MouseEventArgs e)
	{
		if (!TabMousePressed && e.Button == MouseButtons.Left)
		{
			if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
			{
				object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
				string text = TextStorage.TEXTS._GetText(913, 0, vars);
				HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
				GC.KeepAlive(this);
			}
			else
			{
				Label label = (Label)sender;
				label.DoDragDrop(label.Text, DragDropEffects.Move);
				GC.KeepAlive(this);
			}
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private int[] GetTabFieldsIndicies(Label Tab, [MarshalAs(UnmanagedType.U1)] bool OnlyMatters)
	{
		List<int> list = new List<int>();
		int num = 0;
		int num2 = (int)Tab.Tag;
		if (num2 < eLC.GetFieldsCount(ServicePos.l))
		{
			do
			{
				ITEMPOS servicePos = ServicePos;
				FIELDTYPE fieldType = eLC.GetFieldType(servicePos.l, servicePos.e, num2);
				if (fieldType < (FIELDTYPE)96)
				{
					goto IL_015a;
				}
				eListCollection eListCollection2 = eLC;
				bool flag;
				if (eListCollection2.Game == GAMES.JD)
				{
					int l = ServicePos.l;
					if (l == eListCollection2.get_LI("ITEM_TRADE_CONFIG"))
					{
						flag = eLC.Lists[l].elementFields[num2].EndsWith("id_goods");
						goto IL_0122;
					}
				}
				eListCollection eListCollection3 = eLC;
				GAMES game = eListCollection3.Game;
				flag = ((game == GAMES.SW || game == GAMES.ROG || game == GAMES.TOS) ? eListCollection3.Lists[ServicePos.l].elementFields[num2].EndsWith("id_item") : (fieldType == (FIELDTYPE)96));
				goto IL_0122;
				IL_0122:
				int num3 = ((flag || !OnlyMatters) ? 1 : 0);
				if ((byte)num3 != 0)
				{
					list.Add(num2);
					num++;
					if (num == 32)
					{
						break;
					}
				}
				goto IL_015a;
				IL_015a:
				num2++;
			}
			while (num2 < eLC.GetFieldsCount(ServicePos.l));
		}
		int[] result = list.ToArray();
		GC.KeepAlive(this);
		return result;
	}

	private int[] GetTabFieldsIndicies(int TabIndex, [MarshalAs(UnmanagedType.U1)] bool OnlyMatters)
	{
		string text = "tab";
		Panel panel_Items = Panel_Items;
		int[] tabFieldsIndicies = GetTabFieldsIndicies((Label)panel_Items.Controls[text + TabIndex], OnlyMatters);
		GC.KeepAlive(this);
		return tabFieldsIndicies;
	}

	private void Tabs_DragDrop(object sender, DragEventArgs e)
	{
		if (e.Effect == DragDropEffects.Move)
		{
			Label tab = (Label)sender;
			int wparam = GetTabIndex(tab);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_TAB, wparam, 0);
		}
		GC.KeepAlive(this);
	}

	private void ValueFocusLeave(object sender, EventArgs e)
	{
		if (bValueChanged)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_REFRESH_UNDO_REDO, 0, 0);
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_RAE_UPDATE_ELEMENTS_REFERENCES, 0, 0);
			bValueChanged = false;
		}
	}

	private void Tabs_TextChanged(object sender, EventArgs e)
	{
		Label label = (Label)sender;
		Font tabNormalFont = TabNormalFont;
		Font font = ((TextRenderer.MeasureText(label.Text, tabNormalFont).Width >= label.Width) ? TabSmallFont : TabNormalFont);
		label.Font = font;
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
