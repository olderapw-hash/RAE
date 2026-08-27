using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class NPCGenEditor : Form
{
	public bool IsFileChanged;

	public bool DontChange;

	public NPCGen_FW NPCGen;

	public eListCollection eLC;

	public ItemsWindow ItemsWindow1;

	public CommonStorage CStorage;

	public int SelectedGroup;

	public int SelectedNPC;

	public int MobsList;

	public int NPCsList;

	public Form ElementsWindow;

	private DataGridView dgwNPCs;

	private Button cmdAddGroup;

	private Button cmdSearch;

	private TextBox txtSearch;

	private DataGridView dgwGroups;

	private GroupBox grpPosition;

	private GroupBox grpExts;

	private GroupBox grpDirection;

	private NumericUpDown txtPosZ;

	private Label label3;

	private NumericUpDown txtPosY;

	private Label label2;

	private NumericUpDown txtPosX;

	private Label label1;

	private NumericUpDown txtExtsZ;

	private Label label26;

	private NumericUpDown txtExtsY;

	private Label label27;

	private NumericUpDown txtExtsX;

	private Label label28;

	private NumericUpDown txtDirZ;

	private Label label4;

	private NumericUpDown txtDirY;

	private Label label5;

	private NumericUpDown txtDirX;

	private Label label6;

	private NumericUpDown txtType;

	private Label lblType;

	private GroupBox grpGetCoordinatesByTarget;

	private Button button_AsistantGetValues;

	private ComboBox comboBox_AssistantClient;

	private NumericUpDown txtidBufRegion;

	private NumericUpDown txtExportID;

	private Label lblidBufRegion;

	private Label lblExportID;

	private NumericUpDown txtMaxNum;

	private NumericUpDown txtLifeTime;

	private NumericUpDown txtidCtrl;

	private NumericUpDown txtGenID;

	private CheckBox chkDefFacAccept;

	private NumericUpDown txtFacAccept;

	private CheckBox chkDefFacHelper;

	private NumericUpDown txtFacHelper;

	private CheckBox chkDefFaction;

	private Label lblIDMobOrNPC;

	private Label lblNum;

	private NumericUpDown txtFaction;

	private Label lblRefresh;

	private NumericUpDown txtOffsetTrn;

	private Label lblDiedTimes;

	private Label lblAggressive;

	private Label lblOffsetWater;

	private Label lblOffsetTrn;

	private NumericUpDown txtOffsetWater;

	private NumericUpDown txtAggressive;

	private NumericUpDown txtDiedTimes;

	private NumericUpDown txtID;

	private NumericUpDown txtRefresh;

	private NumericUpDown txtNum;

	private GroupBox grpParametrs;

	private NumericUpDown txtDeadTime;

	private Label lblPathID;

	private Label lblLoopType;

	private Label lblSpeedFlag;

	private Label lblDeadTime;

	private NumericUpDown txtPathID;

	private CheckBox chkNeedHelp;

	private NumericUpDown txtSpeedFlag;

	private NumericUpDown txtLoopType;

	private Button cmdDeleteGroup;

	private Button cmdDeleteNPC;

	private Button cmdAddNPC;

	private ToolStripSeparator toolStripMenuItem2;

	private ToolStripMenuItem mnuExit;

	private GroupBox grpNpcName;

	private ComboBox cmbGroupType;

	private Label lblType2;

	private ComboBox cmbType;

	private Label lblBehavior;

	private GroupBox grpAttaches;

	private ProgressBar progress;

	private TabPage tabResources;

	private TabPage tabDynObjects;

	private TabPage tabTriggers;

	private TabPage tabFlyArea;

	private TextBox txtNPCGenFN;

	private Button cmdSave;

	private Button cmdOpen;

	private Label lblNpcGenData;

	private DataGridView dgwAttaches;

	private Button cmdDeleteAttach;

	private Button cmdAddAttach;

	private Button cmdDefault;

	private GroupBox groupBox1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn42;

	private DataGridViewTextBoxColumn clmName2;

	private DataGridViewTextBoxColumn clmAttachID;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	private DataGridViewTextBoxColumn clmName;

	private PropertyGrid TriggerProperties;

	private DataGridView dgvTriggers;

	private TableLayoutPanel tableLayoutPanel1;

	private Button cmdAddTrigger;

	private Button cmdDeleteTrigger;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

	private ToolTip toolTip;

	private MenuStrip menuStrip_mainMenu;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem mnuOpen;

	private ToolStripMenuItem mnuSave;

	private TabControl Tabs;

	private TabPage tabNpcsAndMobs;

	private GroupBox grpMobsAndNpcs;

	private GroupBox grpGroupParams;

	private CheckBox chkValidOnce;

	private CheckBox chkAutoRevive;

	private CheckBox chkInitGen;

	private Label lblMaxNum;

	private Label lblLifeTime;

	private Label lblidCtrl;

	private Label lblGenID;

	private IContainer components;

	private DataGridViewRow[] Rows;

	public NPCGenEditor(NPCGen_FW NPCGen, eListCollection eLC, ItemsWindow ItemsWindow1, Form ElementsWindow, CommonStorage CStorage)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			this.eLC = eLC;
			this.NPCGen = NPCGen;
			this.ItemsWindow1 = ItemsWindow1;
			this.ElementsWindow = ElementsWindow;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			DontChange = false;
			IsFileChanged = false;
			TabPage value = tabResources;
			Tabs.TabPages.Remove(value);
			TabPage value2 = tabDynObjects;
			Tabs.TabPages.Remove(value2);
			TabPage value3 = tabFlyArea;
			Tabs.TabPages.Remove(value3);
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

	private Icon GetResourceIconSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Icon;
		}
		catch
		{
			return null;
		}
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NPCGenEditor));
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
		this.menuStrip_mainMenu = new System.Windows.Forms.MenuStrip();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
		this.Tabs = new System.Windows.Forms.TabControl();
		this.tabNpcsAndMobs = new System.Windows.Forms.TabPage();
		this.cmdDefault = new System.Windows.Forms.Button();
		this.cmdDeleteGroup = new System.Windows.Forms.Button();
		this.cmdSearch = new System.Windows.Forms.Button();
		this.grpGetCoordinatesByTarget = new System.Windows.Forms.GroupBox();
		this.button_AsistantGetValues = new System.Windows.Forms.Button();
		this.comboBox_AssistantClient = new System.Windows.Forms.ComboBox();
		this.txtSearch = new System.Windows.Forms.TextBox();
		this.grpMobsAndNpcs = new System.Windows.Forms.GroupBox();
		this.grpNpcName = new System.Windows.Forms.GroupBox();
		this.chkDefFacAccept = new System.Windows.Forms.CheckBox();
		this.lblPathID = new System.Windows.Forms.Label();
		this.lblLoopType = new System.Windows.Forms.Label();
		this.chkDefFaction = new System.Windows.Forms.CheckBox();
		this.lblSpeedFlag = new System.Windows.Forms.Label();
		this.lblDeadTime = new System.Windows.Forms.Label();
		this.chkDefFacHelper = new System.Windows.Forms.CheckBox();
		this.txtOffsetTrn = new System.Windows.Forms.NumericUpDown();
		this.txtDeadTime = new System.Windows.Forms.NumericUpDown();
		this.txtFaction = new System.Windows.Forms.NumericUpDown();
		this.txtNum = new System.Windows.Forms.NumericUpDown();
		this.txtRefresh = new System.Windows.Forms.NumericUpDown();
		this.txtID = new System.Windows.Forms.NumericUpDown();
		this.txtOffsetWater = new System.Windows.Forms.NumericUpDown();
		this.txtFacAccept = new System.Windows.Forms.NumericUpDown();
		this.txtFacHelper = new System.Windows.Forms.NumericUpDown();
		this.txtLoopType = new System.Windows.Forms.NumericUpDown();
		this.txtDiedTimes = new System.Windows.Forms.NumericUpDown();
		this.txtAggressive = new System.Windows.Forms.NumericUpDown();
		this.txtSpeedFlag = new System.Windows.Forms.NumericUpDown();
		this.chkNeedHelp = new System.Windows.Forms.CheckBox();
		this.txtPathID = new System.Windows.Forms.NumericUpDown();
		this.lblIDMobOrNPC = new System.Windows.Forms.Label();
		this.lblRefresh = new System.Windows.Forms.Label();
		this.lblDiedTimes = new System.Windows.Forms.Label();
		this.lblAggressive = new System.Windows.Forms.Label();
		this.lblNum = new System.Windows.Forms.Label();
		this.lblOffsetWater = new System.Windows.Forms.Label();
		this.lblOffsetTrn = new System.Windows.Forms.Label();
		this.cmdDeleteNPC = new System.Windows.Forms.Button();
		this.cmdAddNPC = new System.Windows.Forms.Button();
		this.dgwNPCs = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn42 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmName2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.grpGroupParams = new System.Windows.Forms.GroupBox();
		this.grpAttaches = new System.Windows.Forms.GroupBox();
		this.cmdDeleteAttach = new System.Windows.Forms.Button();
		this.cmdAddAttach = new System.Windows.Forms.Button();
		this.dgwAttaches = new System.Windows.Forms.DataGridView();
		this.clmAttachID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.grpParametrs = new System.Windows.Forms.GroupBox();
		this.txtidBufRegion = new System.Windows.Forms.NumericUpDown();
		this.chkInitGen = new System.Windows.Forms.CheckBox();
		this.chkAutoRevive = new System.Windows.Forms.CheckBox();
		this.chkValidOnce = new System.Windows.Forms.CheckBox();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.cmbGroupType = new System.Windows.Forms.ComboBox();
		this.txtExportID = new System.Windows.Forms.NumericUpDown();
		this.txtMaxNum = new System.Windows.Forms.NumericUpDown();
		this.txtLifeTime = new System.Windows.Forms.NumericUpDown();
		this.txtidCtrl = new System.Windows.Forms.NumericUpDown();
		this.txtType = new System.Windows.Forms.NumericUpDown();
		this.txtGenID = new System.Windows.Forms.NumericUpDown();
		this.lblidBufRegion = new System.Windows.Forms.Label();
		this.lblType2 = new System.Windows.Forms.Label();
		this.lblBehavior = new System.Windows.Forms.Label();
		this.lblType = new System.Windows.Forms.Label();
		this.lblGenID = new System.Windows.Forms.Label();
		this.lblidCtrl = new System.Windows.Forms.Label();
		this.lblLifeTime = new System.Windows.Forms.Label();
		this.lblMaxNum = new System.Windows.Forms.Label();
		this.lblExportID = new System.Windows.Forms.Label();
		this.grpExts = new System.Windows.Forms.GroupBox();
		this.txtExtsZ = new System.Windows.Forms.NumericUpDown();
		this.label26 = new System.Windows.Forms.Label();
		this.txtExtsY = new System.Windows.Forms.NumericUpDown();
		this.label27 = new System.Windows.Forms.Label();
		this.txtExtsX = new System.Windows.Forms.NumericUpDown();
		this.label28 = new System.Windows.Forms.Label();
		this.grpDirection = new System.Windows.Forms.GroupBox();
		this.txtDirZ = new System.Windows.Forms.NumericUpDown();
		this.label4 = new System.Windows.Forms.Label();
		this.txtDirY = new System.Windows.Forms.NumericUpDown();
		this.label5 = new System.Windows.Forms.Label();
		this.txtDirX = new System.Windows.Forms.NumericUpDown();
		this.label6 = new System.Windows.Forms.Label();
		this.grpPosition = new System.Windows.Forms.GroupBox();
		this.txtPosZ = new System.Windows.Forms.NumericUpDown();
		this.label3 = new System.Windows.Forms.Label();
		this.txtPosY = new System.Windows.Forms.NumericUpDown();
		this.label2 = new System.Windows.Forms.Label();
		this.txtPosX = new System.Windows.Forms.NumericUpDown();
		this.label1 = new System.Windows.Forms.Label();
		this.cmdAddGroup = new System.Windows.Forms.Button();
		this.dgwGroups = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabResources = new System.Windows.Forms.TabPage();
		this.tabDynObjects = new System.Windows.Forms.TabPage();
		this.tabTriggers = new System.Windows.Forms.TabPage();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.cmdAddTrigger = new System.Windows.Forms.Button();
		this.cmdDeleteTrigger = new System.Windows.Forms.Button();
		this.dgvTriggers = new System.Windows.Forms.DataGridView();
		this.TriggerProperties = new System.Windows.Forms.PropertyGrid();
		this.tabFlyArea = new System.Windows.Forms.TabPage();
		this.progress = new System.Windows.Forms.ProgressBar();
		this.txtNPCGenFN = new System.Windows.Forms.TextBox();
		this.cmdSave = new System.Windows.Forms.Button();
		this.cmdOpen = new System.Windows.Forms.Button();
		this.lblNpcGenData = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.menuStrip_mainMenu.SuspendLayout();
		this.Tabs.SuspendLayout();
		this.tabNpcsAndMobs.SuspendLayout();
		this.grpGetCoordinatesByTarget.SuspendLayout();
		this.grpMobsAndNpcs.SuspendLayout();
		this.grpNpcName.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtOffsetTrn).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDeadTime).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtFaction).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtNum).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtRefresh).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtOffsetWater).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtFacAccept).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtFacHelper).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtLoopType).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDiedTimes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtAggressive).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtSpeedFlag).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPathID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dgwNPCs).BeginInit();
		this.grpGroupParams.SuspendLayout();
		this.grpAttaches.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwAttaches).BeginInit();
		this.grpParametrs.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtidBufRegion).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtExportID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtMaxNum).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtLifeTime).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtidCtrl).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtType).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtGenID).BeginInit();
		this.grpExts.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtExtsZ).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtExtsY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtExtsX).BeginInit();
		this.grpDirection.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtDirZ).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDirY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtDirX).BeginInit();
		this.grpPosition.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtPosZ).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPosY).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPosX).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dgwGroups).BeginInit();
		this.tabTriggers.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvTriggers).BeginInit();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		System.Drawing.Color inactiveBorder = System.Drawing.SystemColors.InactiveBorder;
		this.menuStrip_mainMenu.BackColor = inactiveBorder;
		this.menuStrip_mainMenu.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Windows.Forms.ToolStripItem[] toolStripItems = new System.Windows.Forms.ToolStripItem[1] { this.toolStripMenuItem1 };
		this.menuStrip_mainMenu.Items.AddRange(toolStripItems);
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		this.menuStrip_mainMenu.Location = location;
		this.menuStrip_mainMenu.Name = "menuStrip_mainMenu";
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(0, 2, 2, 2);
		this.menuStrip_mainMenu.Padding = padding;
		this.menuStrip_mainMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
		System.Drawing.Size size = new System.Drawing.Size(1006, 24);
		this.menuStrip_mainMenu.Size = size;
		this.menuStrip_mainMenu.TabIndex = 0;
		this.menuStrip_mainMenu.Text = "Main menu";
		this.menuStrip_mainMenu.Visible = false;
		System.Windows.Forms.ToolStripItem[] toolStripItems2 = new System.Windows.Forms.ToolStripItem[4] { this.mnuOpen, this.mnuSave, this.toolStripMenuItem2, this.mnuExit };
		this.toolStripMenuItem1.DropDownItems.AddRange(toolStripItems2);
		this.toolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		System.Windows.Forms.Padding padding2 = new System.Windows.Forms.Padding(0);
		this.toolStripMenuItem1.Padding = padding2;
		System.Drawing.Size size2 = new System.Drawing.Size(40, 20);
		this.toolStripMenuItem1.Size = size2;
		this.toolStripMenuItem1.Text = "File";
		this.toolStripMenuItem1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.mnuOpen.Image = GetResourceImageSafe(resources, "mnuOpen.Image");
		this.mnuOpen.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Name = "mnuOpen";
		this.mnuOpen.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		System.Drawing.Size size3 = new System.Drawing.Size(172, 22);
		this.mnuOpen.Size = size3;
		this.mnuOpen.Text = "Open";
		this.mnuOpen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Click += new System.EventHandler(mnuOpen_Click);
		this.mnuSave.Image = GetResourceImageSafe(resources, "mnuSave.Image");
		this.mnuSave.Name = "mnuSave";
		this.mnuSave.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		System.Drawing.Size size4 = new System.Drawing.Size(172, 22);
		this.mnuSave.Size = size4;
		this.mnuSave.Text = "Save";
		this.mnuSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuSave.Click += new System.EventHandler(mnuSave_Click);
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		System.Drawing.Size size5 = new System.Drawing.Size(169, 6);
		this.toolStripMenuItem2.Size = size5;
		this.mnuExit.Image = GetResourceImageSafe(resources, "mnuExit.Image");
		this.mnuExit.Name = "mnuExit";
		System.Drawing.Size size6 = new System.Drawing.Size(172, 22);
		this.mnuExit.Size = size6;
		this.mnuExit.Text = "Exit";
		this.Tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TabPage value = this.tabNpcsAndMobs;
		this.Tabs.Controls.Add(value);
		System.Windows.Forms.TabPage value2 = this.tabResources;
		this.Tabs.Controls.Add(value2);
		System.Windows.Forms.TabPage value3 = this.tabDynObjects;
		this.Tabs.Controls.Add(value3);
		System.Windows.Forms.TabPage value4 = this.tabTriggers;
		this.Tabs.Controls.Add(value4);
		System.Windows.Forms.TabPage value5 = this.tabFlyArea;
		this.Tabs.Controls.Add(value5);
		this.Tabs.Enabled = false;
		System.Drawing.Point location2 = new System.Drawing.Point(0, 40);
		this.Tabs.Location = location2;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Tabs.Margin = margin;
		this.Tabs.Name = "Tabs";
		this.Tabs.SelectedIndex = 0;
		System.Drawing.Size size7 = new System.Drawing.Size(1006, 614);
		this.Tabs.Size = size7;
		this.Tabs.TabIndex = 11;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.tabNpcsAndMobs.BackColor = backColor;
		System.Windows.Forms.Button value6 = this.cmdDefault;
		this.tabNpcsAndMobs.Controls.Add(value6);
		System.Windows.Forms.Button value7 = this.cmdDeleteGroup;
		this.tabNpcsAndMobs.Controls.Add(value7);
		System.Windows.Forms.Button value8 = this.cmdSearch;
		this.tabNpcsAndMobs.Controls.Add(value8);
		System.Windows.Forms.GroupBox value9 = this.grpGetCoordinatesByTarget;
		this.tabNpcsAndMobs.Controls.Add(value9);
		System.Windows.Forms.TextBox value10 = this.txtSearch;
		this.tabNpcsAndMobs.Controls.Add(value10);
		System.Windows.Forms.GroupBox value11 = this.grpMobsAndNpcs;
		this.tabNpcsAndMobs.Controls.Add(value11);
		System.Windows.Forms.GroupBox value12 = this.grpGroupParams;
		this.tabNpcsAndMobs.Controls.Add(value12);
		System.Windows.Forms.Button value13 = this.cmdAddGroup;
		this.tabNpcsAndMobs.Controls.Add(value13);
		System.Windows.Forms.DataGridView value14 = this.dgwGroups;
		this.tabNpcsAndMobs.Controls.Add(value14);
		System.Drawing.Point location3 = new System.Drawing.Point(4, 22);
		this.tabNpcsAndMobs.Location = location3;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.tabNpcsAndMobs.Margin = margin2;
		this.tabNpcsAndMobs.Name = "tabNpcsAndMobs";
		System.Drawing.Size size8 = new System.Drawing.Size(998, 588);
		this.tabNpcsAndMobs.Size = size8;
		this.tabNpcsAndMobs.TabIndex = 0;
		this.tabNpcsAndMobs.Text = "Monsters and NPCs";
		System.Drawing.Point location4 = new System.Drawing.Point(-200, 307);
		this.cmdDefault.Location = location4;
		this.cmdDefault.Name = "cmdDefault";
		System.Drawing.Size size9 = new System.Drawing.Size(75, 23);
		this.cmdDefault.Size = size9;
		this.cmdDefault.TabIndex = 107;
		this.cmdDefault.Text = "Default";
		this.cmdDefault.UseVisualStyleBackColor = true;
		this.cmdDefault.Click += new System.EventHandler(cmdDefault_Click);
		this.cmdDeleteGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDeleteGroup.Enabled = false;
		this.cmdDeleteGroup.Image = GetResourceImageSafe(resources, "cmdDeleteGroup.Image");
		System.Drawing.Point location5 = new System.Drawing.Point(175, 557);
		this.cmdDeleteGroup.Location = location5;
		this.cmdDeleteGroup.Name = "cmdDeleteGroup";
		System.Drawing.Size size10 = new System.Drawing.Size(166, 25);
		this.cmdDeleteGroup.Size = size10;
		this.cmdDeleteGroup.TabIndex = 71;
		this.cmdDeleteGroup.Text = "Delete";
		this.cmdDeleteGroup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteGroup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteGroup.UseVisualStyleBackColor = true;
		this.cmdDeleteGroup.Click += new System.EventHandler(cmdDeleteGroup_Click);
		this.cmdSearch.Image = GetResourceImageSafe(resources, "cmdSearch.Image");
		System.Drawing.Point location6 = new System.Drawing.Point(311, 13);
		this.cmdSearch.Location = location6;
		this.cmdSearch.Name = "cmdSearch";
		System.Drawing.Size size11 = new System.Drawing.Size(30, 25);
		this.cmdSearch.Size = size11;
		this.cmdSearch.TabIndex = 35;
		this.cmdSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSearch.UseVisualStyleBackColor = true;
		this.cmdSearch.Click += new System.EventHandler(cmdSearch_Click);
		System.Windows.Forms.Button value15 = this.button_AsistantGetValues;
		this.grpGetCoordinatesByTarget.Controls.Add(value15);
		System.Windows.Forms.ComboBox value16 = this.comboBox_AssistantClient;
		this.grpGetCoordinatesByTarget.Controls.Add(value16);
		this.grpGetCoordinatesByTarget.Enabled = false;
		System.Drawing.Point location7 = new System.Drawing.Point(109, 196);
		this.grpGetCoordinatesByTarget.Location = location7;
		this.grpGetCoordinatesByTarget.Name = "grpGetCoordinatesByTarget";
		System.Drawing.Size size12 = new System.Drawing.Size(215, 52);
		this.grpGetCoordinatesByTarget.Size = size12;
		this.grpGetCoordinatesByTarget.TabIndex = 106;
		this.grpGetCoordinatesByTarget.TabStop = false;
		this.grpGetCoordinatesByTarget.Text = "Getting target coordinates";
		this.grpGetCoordinatesByTarget.Visible = false;
		this.button_AsistantGetValues.Image = GetResourceImageSafe(resources, "button_AsistantGetValues.Image");
		System.Drawing.Point location8 = new System.Drawing.Point(183, 19);
		this.button_AsistantGetValues.Location = location8;
		this.button_AsistantGetValues.Name = "button_AsistantGetValues";
		System.Drawing.Size size13 = new System.Drawing.Size(26, 25);
		this.button_AsistantGetValues.Size = size13;
		this.button_AsistantGetValues.TabIndex = 16;
		this.button_AsistantGetValues.UseVisualStyleBackColor = true;
		this.comboBox_AssistantClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_AssistantClient.FormattingEnabled = true;
		System.Drawing.Point location9 = new System.Drawing.Point(8, 20);
		this.comboBox_AssistantClient.Location = location9;
		this.comboBox_AssistantClient.Name = "comboBox_AssistantClient";
		System.Drawing.Size size14 = new System.Drawing.Size(169, 21);
		this.comboBox_AssistantClient.Size = size14;
		this.comboBox_AssistantClient.TabIndex = 15;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtSearch.BackColor = backColor2;
		System.Drawing.Point location10 = new System.Drawing.Point(8, 14);
		this.txtSearch.Location = location10;
		this.txtSearch.Name = "txtSearch";
		System.Drawing.Size size15 = new System.Drawing.Size(300, 22);
		this.txtSearch.Size = size15;
		this.txtSearch.TabIndex = 34;
		this.txtSearch.Text = "Search: ID or Name";
		this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtSearch.Click += new System.EventHandler(txtSearch_Click);
		this.txtSearch.TextChanged += new System.EventHandler(txtSearch_TextChanged);
		this.txtSearch.DoubleClick += new System.EventHandler(txtSearch_DoubleClick);
		this.txtSearch.Enter += new System.EventHandler(txtSearch_Enter);
		this.txtSearch.Leave += new System.EventHandler(txtSearch_Leave);
		this.grpMobsAndNpcs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.GroupBox value17 = this.grpNpcName;
		this.grpMobsAndNpcs.Controls.Add(value17);
		System.Windows.Forms.Button value18 = this.cmdDeleteNPC;
		this.grpMobsAndNpcs.Controls.Add(value18);
		System.Windows.Forms.Button value19 = this.cmdAddNPC;
		this.grpMobsAndNpcs.Controls.Add(value19);
		System.Windows.Forms.DataGridView value20 = this.dgwNPCs;
		this.grpMobsAndNpcs.Controls.Add(value20);
		this.grpMobsAndNpcs.Font = new System.Drawing.Font("Times New Roman", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location11 = new System.Drawing.Point(351, 345);
		this.grpMobsAndNpcs.Location = location11;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpMobsAndNpcs.Margin = margin3;
		this.grpMobsAndNpcs.Name = "grpMobsAndNpcs";
		System.Windows.Forms.Padding padding3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpMobsAndNpcs.Padding = padding3;
		System.Drawing.Size size16 = new System.Drawing.Size(641, 238);
		this.grpMobsAndNpcs.Size = size16;
		this.grpMobsAndNpcs.TabIndex = 14;
		this.grpMobsAndNpcs.TabStop = false;
		this.grpMobsAndNpcs.Text = "Monsters/NPCs in group";
		System.Windows.Forms.CheckBox value21 = this.chkDefFacAccept;
		this.grpNpcName.Controls.Add(value21);
		System.Windows.Forms.Label value22 = this.lblPathID;
		this.grpNpcName.Controls.Add(value22);
		System.Windows.Forms.Label value23 = this.lblLoopType;
		this.grpNpcName.Controls.Add(value23);
		System.Windows.Forms.CheckBox value24 = this.chkDefFaction;
		this.grpNpcName.Controls.Add(value24);
		System.Windows.Forms.Label value25 = this.lblSpeedFlag;
		this.grpNpcName.Controls.Add(value25);
		System.Windows.Forms.Label value26 = this.lblDeadTime;
		this.grpNpcName.Controls.Add(value26);
		System.Windows.Forms.CheckBox value27 = this.chkDefFacHelper;
		this.grpNpcName.Controls.Add(value27);
		System.Windows.Forms.NumericUpDown value28 = this.txtOffsetTrn;
		this.grpNpcName.Controls.Add(value28);
		System.Windows.Forms.NumericUpDown value29 = this.txtDeadTime;
		this.grpNpcName.Controls.Add(value29);
		System.Windows.Forms.NumericUpDown value30 = this.txtFaction;
		this.grpNpcName.Controls.Add(value30);
		System.Windows.Forms.NumericUpDown value31 = this.txtNum;
		this.grpNpcName.Controls.Add(value31);
		System.Windows.Forms.NumericUpDown value32 = this.txtRefresh;
		this.grpNpcName.Controls.Add(value32);
		System.Windows.Forms.NumericUpDown value33 = this.txtID;
		this.grpNpcName.Controls.Add(value33);
		System.Windows.Forms.NumericUpDown value34 = this.txtOffsetWater;
		this.grpNpcName.Controls.Add(value34);
		System.Windows.Forms.NumericUpDown value35 = this.txtFacAccept;
		this.grpNpcName.Controls.Add(value35);
		System.Windows.Forms.NumericUpDown value36 = this.txtFacHelper;
		this.grpNpcName.Controls.Add(value36);
		System.Windows.Forms.NumericUpDown value37 = this.txtLoopType;
		this.grpNpcName.Controls.Add(value37);
		System.Windows.Forms.NumericUpDown value38 = this.txtDiedTimes;
		this.grpNpcName.Controls.Add(value38);
		System.Windows.Forms.NumericUpDown value39 = this.txtAggressive;
		this.grpNpcName.Controls.Add(value39);
		System.Windows.Forms.NumericUpDown value40 = this.txtSpeedFlag;
		this.grpNpcName.Controls.Add(value40);
		System.Windows.Forms.CheckBox value41 = this.chkNeedHelp;
		this.grpNpcName.Controls.Add(value41);
		System.Windows.Forms.NumericUpDown value42 = this.txtPathID;
		this.grpNpcName.Controls.Add(value42);
		System.Windows.Forms.Label value43 = this.lblIDMobOrNPC;
		this.grpNpcName.Controls.Add(value43);
		System.Windows.Forms.Label value44 = this.lblRefresh;
		this.grpNpcName.Controls.Add(value44);
		System.Windows.Forms.Label value45 = this.lblDiedTimes;
		this.grpNpcName.Controls.Add(value45);
		System.Windows.Forms.Label value46 = this.lblAggressive;
		this.grpNpcName.Controls.Add(value46);
		System.Windows.Forms.Label value47 = this.lblNum;
		this.grpNpcName.Controls.Add(value47);
		System.Windows.Forms.Label value48 = this.lblOffsetWater;
		this.grpNpcName.Controls.Add(value48);
		System.Windows.Forms.Label value49 = this.lblOffsetTrn;
		this.grpNpcName.Controls.Add(value49);
		this.grpNpcName.Enabled = false;
		this.grpNpcName.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location12 = new System.Drawing.Point(262, 15);
		this.grpNpcName.Location = location12;
		this.grpNpcName.Name = "grpNpcName";
		System.Drawing.Size size17 = new System.Drawing.Size(375, 219);
		this.grpNpcName.Size = size17;
		this.grpNpcName.TabIndex = 139;
		this.grpNpcName.TabStop = false;
		this.grpNpcName.Text = "Name";
		this.chkDefFacAccept.AutoSize = true;
		this.chkDefFacAccept.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location13 = new System.Drawing.Point(184, 171);
		this.chkDefFacAccept.Location = location13;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkDefFacAccept.Margin = margin4;
		this.chkDefFacAccept.Name = "chkDefFacAccept";
		System.Drawing.Size size18 = new System.Drawing.Size(113, 19);
		this.chkDefFacAccept.Size = size18;
		this.chkDefFacAccept.TabIndex = 127;
		this.chkDefFacAccept.Text = "Acceptance into the group:";
		this.chkDefFacAccept.UseVisualStyleBackColor = true;
		this.chkDefFacAccept.CheckedChanged += new System.EventHandler(chkDefFacAccept_CheckedChanged);
		this.lblPathID.AutoSize = true;
		this.lblPathID.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location14 = new System.Drawing.Point(184, 23);
		this.lblPathID.Location = location14;
		this.lblPathID.Name = "lblPathID";
		System.Drawing.Size size19 = new System.Drawing.Size(53, 15);
		this.lblPathID.Size = size19;
		this.lblPathID.TabIndex = 129;
		this.lblPathID.Text = "Path ID:";
		this.lblLoopType.AutoSize = true;
		this.lblLoopType.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location15 = new System.Drawing.Point(184, 50);
		this.lblLoopType.Location = location15;
		this.lblLoopType.Name = "lblLoopType";
		System.Drawing.Size size20 = new System.Drawing.Size(62, 15);
		this.lblLoopType.Size = size20;
		this.lblLoopType.TabIndex = 130;
		this.lblLoopType.Text = "Loop type:";
		this.chkDefFaction.AutoSize = true;
		this.chkDefFaction.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location16 = new System.Drawing.Point(184, 122);
		this.chkDefFaction.Location = location16;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkDefFaction.Margin = margin5;
		this.chkDefFaction.Name = "chkDefFaction";
		System.Drawing.Size size21 = new System.Drawing.Size(66, 19);
		this.chkDefFaction.Size = size21;
		this.chkDefFaction.TabIndex = 123;
		this.chkDefFaction.Text = "Group:";
		this.chkDefFaction.UseVisualStyleBackColor = true;
		this.chkDefFaction.CheckedChanged += new System.EventHandler(chkDefFaction_CheckedChanged);
		this.lblSpeedFlag.AutoSize = true;
		this.lblSpeedFlag.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location17 = new System.Drawing.Point(184, 75);
		this.lblSpeedFlag.Location = location17;
		this.lblSpeedFlag.Name = "lblSpeedFlag";
		System.Drawing.Size size22 = new System.Drawing.Size(82, 15);
		this.lblSpeedFlag.Size = size22;
		this.lblSpeedFlag.TabIndex = 131;
		this.lblSpeedFlag.Text = "Speed flag:";
		this.lblDeadTime.AutoSize = true;
		this.lblDeadTime.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location18 = new System.Drawing.Point(184, 98);
		this.lblDeadTime.Location = location18;
		this.lblDeadTime.Name = "lblDeadTime";
		System.Drawing.Size size23 = new System.Drawing.Size(81, 15);
		this.lblDeadTime.Size = size23;
		this.lblDeadTime.TabIndex = 135;
		this.lblDeadTime.Text = "Death time:";
		this.chkDefFacHelper.AutoSize = true;
		this.chkDefFacHelper.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location19 = new System.Drawing.Point(184, 146);
		this.chkDefFacHelper.Location = location19;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkDefFacHelper.Margin = margin6;
		this.chkDefFacHelper.Name = "chkDefFacHelper";
		System.Drawing.Size size24 = new System.Drawing.Size(111, 19);
		this.chkDefFacHelper.Size = size24;
		this.chkDefFacHelper.TabIndex = 125;
		this.chkDefFacHelper.Text = "Help the group:";
		this.chkDefFacHelper.UseVisualStyleBackColor = true;
		this.chkDefFacHelper.CheckedChanged += new System.EventHandler(chkDefFacHelper_CheckedChanged);
		this.txtOffsetTrn.DecimalPlaces = 5;
		this.txtOffsetTrn.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location20 = new System.Drawing.Point(101, 171);
		this.txtOffsetTrn.Location = location20;
		decimal maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtOffsetTrn.Maximum = maximum;
		decimal minimum = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtOffsetTrn.Minimum = minimum;
		this.txtOffsetTrn.Name = "txtOffsetTrn";
		System.Drawing.Size size25 = new System.Drawing.Size(70, 21);
		this.txtOffsetTrn.Size = size25;
		this.txtOffsetTrn.TabIndex = 121;
		this.txtOffsetTrn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtOffsetTrn.ThousandsSeparator = true;
		this.txtOffsetTrn.ValueChanged += new System.EventHandler(txtOffsetTrn_ValueChanged);
		this.txtDeadTime.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location21 = new System.Drawing.Point(297, 95);
		this.txtDeadTime.Location = location21;
		decimal maximum2 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtDeadTime.Maximum = maximum2;
		decimal minimum2 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtDeadTime.Minimum = minimum2;
		this.txtDeadTime.Name = "txtDeadTime";
		System.Drawing.Size size26 = new System.Drawing.Size(70, 21);
		this.txtDeadTime.Size = size26;
		this.txtDeadTime.TabIndex = 136;
		this.txtDeadTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtDeadTime.ThousandsSeparator = true;
		this.txtDeadTime.ValueChanged += new System.EventHandler(txtDeadTime_ValueChanged);
		this.txtFaction.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location22 = new System.Drawing.Point(297, 119);
		this.txtFaction.Location = location22;
		decimal maximum3 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtFaction.Maximum = maximum3;
		decimal minimum3 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtFaction.Minimum = minimum3;
		this.txtFaction.Name = "txtFaction";
		System.Drawing.Size size27 = new System.Drawing.Size(70, 21);
		this.txtFaction.Size = size27;
		this.txtFaction.TabIndex = 122;
		this.txtFaction.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFaction.ThousandsSeparator = true;
		this.txtFaction.ValueChanged += new System.EventHandler(txtFaction_ValueChanged);
		this.txtNum.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location23 = new System.Drawing.Point(101, 48);
		this.txtNum.Location = location23;
		decimal maximum4 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtNum.Maximum = maximum4;
		decimal minimum4 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtNum.Minimum = minimum4;
		this.txtNum.Name = "txtNum";
		System.Drawing.Size size28 = new System.Drawing.Size(70, 21);
		this.txtNum.Size = size28;
		this.txtNum.TabIndex = 113;
		this.txtNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtNum.ThousandsSeparator = true;
		this.txtNum.ValueChanged += new System.EventHandler(txtNum_ValueChanged);
		this.txtRefresh.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location24 = new System.Drawing.Point(101, 73);
		this.txtRefresh.Location = location24;
		decimal maximum5 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtRefresh.Maximum = maximum5;
		decimal minimum5 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtRefresh.Minimum = minimum5;
		this.txtRefresh.Name = "txtRefresh";
		System.Drawing.Size size29 = new System.Drawing.Size(70, 21);
		this.txtRefresh.Size = size29;
		this.txtRefresh.TabIndex = 114;
		this.txtRefresh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtRefresh.ThousandsSeparator = true;
		this.txtRefresh.ValueChanged += new System.EventHandler(txtRefresh_ValueChanged);
		System.Drawing.Color yellow = System.Drawing.Color.Yellow;
		this.txtID.BackColor = yellow;
		this.txtID.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtID.InterceptArrowKeys = false;
		System.Drawing.Point location25 = new System.Drawing.Point(101, 23);
		this.txtID.Location = location25;
		decimal maximum6 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtID.Maximum = maximum6;
		decimal minimum6 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtID.Minimum = minimum6;
		this.txtID.Name = "txtID";
		System.Drawing.Size size30 = new System.Drawing.Size(70, 21);
		this.txtID.Size = size30;
		this.txtID.TabIndex = 112;
		this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtID.ThousandsSeparator = true;
		this.txtID.ValueChanged += new System.EventHandler(txtID_ValueChanged);
		this.txtID.DoubleClick += new System.EventHandler(txtID_DoubleClick);
		this.txtOffsetWater.DecimalPlaces = 5;
		this.txtOffsetWater.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location26 = new System.Drawing.Point(101, 146);
		this.txtOffsetWater.Location = location26;
		decimal maximum7 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtOffsetWater.Maximum = maximum7;
		decimal minimum7 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtOffsetWater.Minimum = minimum7;
		this.txtOffsetWater.Name = "txtOffsetWater";
		System.Drawing.Size size31 = new System.Drawing.Size(70, 21);
		this.txtOffsetWater.Size = size31;
		this.txtOffsetWater.TabIndex = 117;
		this.txtOffsetWater.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtOffsetWater.ThousandsSeparator = true;
		this.txtOffsetWater.ValueChanged += new System.EventHandler(txtOffsetWater_ValueChanged);
		this.txtFacAccept.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location27 = new System.Drawing.Point(297, 169);
		this.txtFacAccept.Location = location27;
		decimal maximum8 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtFacAccept.Maximum = maximum8;
		decimal minimum8 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtFacAccept.Minimum = minimum8;
		this.txtFacAccept.Name = "txtFacAccept";
		System.Drawing.Size size32 = new System.Drawing.Size(70, 21);
		this.txtFacAccept.Size = size32;
		this.txtFacAccept.TabIndex = 126;
		this.txtFacAccept.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFacAccept.ThousandsSeparator = true;
		this.txtFacAccept.ValueChanged += new System.EventHandler(txtFacAccept_ValueChanged);
		this.txtFacHelper.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location28 = new System.Drawing.Point(297, 144);
		this.txtFacHelper.Location = location28;
		decimal maximum9 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtFacHelper.Maximum = maximum9;
		decimal minimum9 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtFacHelper.Minimum = minimum9;
		this.txtFacHelper.Name = "txtFacHelper";
		System.Drawing.Size size33 = new System.Drawing.Size(70, 21);
		this.txtFacHelper.Size = size33;
		this.txtFacHelper.TabIndex = 124;
		this.txtFacHelper.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFacHelper.ThousandsSeparator = true;
		this.txtFacHelper.ValueChanged += new System.EventHandler(txtFacHelper_ValueChanged);
		this.txtLoopType.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location29 = new System.Drawing.Point(297, 46);
		this.txtLoopType.Location = location29;
		decimal maximum10 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtLoopType.Maximum = maximum10;
		decimal minimum10 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtLoopType.Minimum = minimum10;
		this.txtLoopType.Name = "txtLoopType";
		System.Drawing.Size size34 = new System.Drawing.Size(70, 21);
		this.txtLoopType.Size = size34;
		this.txtLoopType.TabIndex = 133;
		this.txtLoopType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtLoopType.ThousandsSeparator = true;
		this.txtLoopType.ValueChanged += new System.EventHandler(txtLoopType_ValueChanged);
		this.txtDiedTimes.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location30 = new System.Drawing.Point(101, 97);
		this.txtDiedTimes.Location = location30;
		decimal maximum11 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtDiedTimes.Maximum = maximum11;
		decimal minimum11 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtDiedTimes.Minimum = minimum11;
		this.txtDiedTimes.Name = "txtDiedTimes";
		System.Drawing.Size size35 = new System.Drawing.Size(70, 21);
		this.txtDiedTimes.Size = size35;
		this.txtDiedTimes.TabIndex = 115;
		this.txtDiedTimes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtDiedTimes.ThousandsSeparator = true;
		this.txtDiedTimes.ValueChanged += new System.EventHandler(txtDiedTimes_ValueChanged);
		this.txtAggressive.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location31 = new System.Drawing.Point(101, 122);
		this.txtAggressive.Location = location31;
		decimal maximum12 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtAggressive.Maximum = maximum12;
		decimal minimum12 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtAggressive.Minimum = minimum12;
		this.txtAggressive.Name = "txtAggressive";
		System.Drawing.Size size36 = new System.Drawing.Size(70, 21);
		this.txtAggressive.Size = size36;
		this.txtAggressive.TabIndex = 116;
		this.txtAggressive.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtAggressive.ThousandsSeparator = true;
		this.txtAggressive.ValueChanged += new System.EventHandler(txtAggressive_ValueChanged);
		this.txtSpeedFlag.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location32 = new System.Drawing.Point(297, 70);
		this.txtSpeedFlag.Location = location32;
		decimal maximum13 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtSpeedFlag.Maximum = maximum13;
		decimal minimum13 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtSpeedFlag.Minimum = minimum13;
		this.txtSpeedFlag.Name = "txtSpeedFlag";
		System.Drawing.Size size37 = new System.Drawing.Size(70, 21);
		this.txtSpeedFlag.Size = size37;
		this.txtSpeedFlag.TabIndex = 134;
		this.txtSpeedFlag.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtSpeedFlag.ThousandsSeparator = true;
		this.txtSpeedFlag.ValueChanged += new System.EventHandler(txtSpeedFlag_ValueChanged);
		this.chkNeedHelp.AutoSize = true;
		this.chkNeedHelp.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location33 = new System.Drawing.Point(9, 197);
		this.chkNeedHelp.Location = location33;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkNeedHelp.Margin = margin7;
		this.chkNeedHelp.Name = "chkNeedHelp";
		System.Drawing.Size size38 = new System.Drawing.Size(104, 19);
		this.chkNeedHelp.Size = size38;
		this.chkNeedHelp.TabIndex = 128;
		this.chkNeedHelp.Text = "Need help";
		this.chkNeedHelp.UseVisualStyleBackColor = true;
		this.chkNeedHelp.CheckedChanged += new System.EventHandler(chkNeedHelp_CheckedChanged);
		this.txtPathID.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location34 = new System.Drawing.Point(297, 21);
		this.txtPathID.Location = location34;
		decimal maximum14 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtPathID.Maximum = maximum14;
		decimal minimum14 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtPathID.Minimum = minimum14;
		this.txtPathID.Name = "txtPathID";
		System.Drawing.Size size39 = new System.Drawing.Size(70, 21);
		this.txtPathID.Size = size39;
		this.txtPathID.TabIndex = 132;
		this.txtPathID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtPathID.ThousandsSeparator = true;
		this.txtPathID.ValueChanged += new System.EventHandler(txtPathID_ValueChanged);
		this.lblIDMobOrNPC.AutoSize = true;
		this.lblIDMobOrNPC.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location35 = new System.Drawing.Point(6, 23);
		this.lblIDMobOrNPC.Location = location35;
		this.lblIDMobOrNPC.Name = "lblIDMobOrNPC";
		System.Drawing.Size size40 = new System.Drawing.Size(82, 15);
		this.lblIDMobOrNPC.Size = size40;
		this.lblIDMobOrNPC.TabIndex = 111;
		this.lblIDMobOrNPC.Text = "ID Monster/NPC:";
		this.lblRefresh.AutoSize = true;
		this.lblRefresh.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location36 = new System.Drawing.Point(6, 73);
		this.lblRefresh.Location = location36;
		this.lblRefresh.Name = "lblRefresh";
		System.Drawing.Size size41 = new System.Drawing.Size(50, 15);
		this.lblRefresh.Size = size41;
		this.lblRefresh.TabIndex = 107;
		this.lblRefresh.Text = "Respawn:";
		this.lblDiedTimes.AutoSize = true;
		this.lblDiedTimes.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location37 = new System.Drawing.Point(6, 97);
		this.lblDiedTimes.Location = location37;
		this.lblDiedTimes.Name = "lblDiedTimes";
		System.Drawing.Size size42 = new System.Drawing.Size(53, 15);
		this.lblDiedTimes.Size = size42;
		this.lblDiedTimes.TabIndex = 108;
		this.lblDiedTimes.Text = "Deaths:";
		this.lblAggressive.AutoSize = true;
		this.lblAggressive.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location38 = new System.Drawing.Point(6, 124);
		this.lblAggressive.Location = location38;
		this.lblAggressive.Name = "lblAggressive";
		System.Drawing.Size size43 = new System.Drawing.Size(58, 15);
		this.lblAggressive.Size = size43;
		this.lblAggressive.TabIndex = 109;
		this.lblAggressive.Text = "Aggression:";
		this.lblNum.AutoSize = true;
		this.lblNum.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location39 = new System.Drawing.Point(6, 48);
		this.lblNum.Location = location39;
		this.lblNum.Name = "lblNum";
		System.Drawing.Size size44 = new System.Drawing.Size(68, 15);
		this.lblNum.Size = size44;
		this.lblNum.TabIndex = 106;
		this.lblNum.Text = "Quantity:";
		this.lblOffsetWater.AutoSize = true;
		this.lblOffsetWater.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location40 = new System.Drawing.Point(6, 148);
		this.lblOffsetWater.Location = location40;
		this.lblOffsetWater.Name = "lblOffsetWater";
		System.Drawing.Size size45 = new System.Drawing.Size(71, 15);
		this.lblOffsetWater.Size = size45;
		this.lblOffsetWater.TabIndex = 110;
		this.lblOffsetWater.Text = "Offset water:";
		this.lblOffsetTrn.AutoSize = true;
		this.lblOffsetTrn.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location41 = new System.Drawing.Point(6, 172);
		this.lblOffsetTrn.Location = location41;
		this.lblOffsetTrn.Name = "lblOffsetTrn";
		System.Drawing.Size size46 = new System.Drawing.Size(92, 15);
		this.lblOffsetTrn.Size = size46;
		this.lblOffsetTrn.TabIndex = 118;
		this.lblOffsetTrn.Text = "Offset turn:";
		this.cmdDeleteNPC.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDeleteNPC.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cmdDeleteNPC.Image = GetResourceImageSafe(resources, "cmdDeleteNPC.Image");
		System.Drawing.Point location42 = new System.Drawing.Point(132, 209);
		this.cmdDeleteNPC.Location = location42;
		this.cmdDeleteNPC.Name = "cmdDeleteNPC";
		System.Drawing.Size size47 = new System.Drawing.Size(124, 25);
		this.cmdDeleteNPC.Size = size47;
		this.cmdDeleteNPC.TabIndex = 138;
		this.cmdDeleteNPC.Text = "Delete";
		this.cmdDeleteNPC.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteNPC.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteNPC.UseVisualStyleBackColor = true;
		this.cmdDeleteNPC.Click += new System.EventHandler(cmdDeleteNPC_Click);
		this.cmdAddNPC.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAddNPC.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cmdAddNPC.Image = GetResourceImageSafe(resources, "cmdAddNPC.Image");
		System.Drawing.Point location43 = new System.Drawing.Point(6, 209);
		this.cmdAddNPC.Location = location43;
		this.cmdAddNPC.Name = "cmdAddNPC";
		System.Drawing.Size size48 = new System.Drawing.Size(124, 25);
		this.cmdAddNPC.Size = size48;
		this.cmdAddNPC.TabIndex = 137;
		this.cmdAddNPC.Text = "Add";
		this.cmdAddNPC.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddNPC.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddNPC.UseVisualStyleBackColor = true;
		this.cmdAddNPC.Click += new System.EventHandler(cmdAddNPC_Click);
		this.dgwNPCs.AllowUserToAddRows = false;
		this.dgwNPCs.AllowUserToDeleteRows = false;
		this.dgwNPCs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwNPCs.BackgroundColor = backgroundColor;
		this.dgwNPCs.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwNPCs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwNPCs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwNPCs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwNPCs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[2] { this.dataGridViewTextBoxColumn42, this.clmName2 };
		this.dgwNPCs.Columns.AddRange(dataGridViewColumns);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.BackColor = backColor3;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Times New Roman", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		dataGridViewCellStyle.ForeColor = white;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color white2 = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionForeColor = white2;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwNPCs.DefaultCellStyle = dataGridViewCellStyle;
		this.dgwNPCs.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
		System.Drawing.Color silver = System.Drawing.Color.Silver;
		this.dgwNPCs.GridColor = silver;
		System.Drawing.Point location44 = new System.Drawing.Point(6, 23);
		this.dgwNPCs.Location = location44;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwNPCs.Margin = margin8;
		this.dgwNPCs.Name = "dgwNPCs";
		this.dgwNPCs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.BackColor = control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.ForeColor = windowText;
		System.Drawing.Color highlight2 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionBackColor = highlight2;
		System.Drawing.Color highlightText = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.SelectionForeColor = highlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwNPCs.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwNPCs.RowHeadersVisible = false;
		this.dgwNPCs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwNPCs.RowsDefaultCellStyle = dataGridViewCellStyle3;
		string familyName = "Arial Unicode MS";
		this.dgwNPCs.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwNPCs.RowTemplate.Height = 18;
		this.dgwNPCs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwNPCs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwNPCs.ShowCellToolTips = false;
		System.Drawing.Size size49 = new System.Drawing.Size(250, 184);
		this.dgwNPCs.Size = size49;
		this.dgwNPCs.TabIndex = 69;
		this.dgwNPCs.SelectionChanged += new System.EventHandler(dgwNPCs_SelectionChanged);
		this.dataGridViewTextBoxColumn42.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle4.ForeColor = foreColor;
		this.dataGridViewTextBoxColumn42.DefaultCellStyle = dataGridViewCellStyle4;
		this.dataGridViewTextBoxColumn42.HeaderText = "ID";
		this.dataGridViewTextBoxColumn42.Name = "dataGridViewTextBoxColumn42";
		this.dataGridViewTextBoxColumn42.ReadOnly = true;
		this.dataGridViewTextBoxColumn42.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn42.Width = 60;
		this.clmName2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmName2.HeaderText = "Name";
		this.clmName2.Name = "clmName2";
		this.clmName2.ReadOnly = true;
		this.clmName2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		System.Windows.Forms.GroupBox value50 = this.grpAttaches;
		this.grpGroupParams.Controls.Add(value50);
		System.Windows.Forms.GroupBox value51 = this.grpParametrs;
		this.grpGroupParams.Controls.Add(value51);
		System.Windows.Forms.GroupBox value52 = this.grpExts;
		this.grpGroupParams.Controls.Add(value52);
		System.Windows.Forms.GroupBox value53 = this.grpDirection;
		this.grpGroupParams.Controls.Add(value53);
		System.Windows.Forms.GroupBox value54 = this.grpPosition;
		this.grpGroupParams.Controls.Add(value54);
		System.Drawing.Point location45 = new System.Drawing.Point(351, 6);
		this.grpGroupParams.Location = location45;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpGroupParams.Margin = margin9;
		this.grpGroupParams.Name = "grpGroupParams";
		System.Windows.Forms.Padding padding4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpGroupParams.Padding = padding4;
		System.Drawing.Size size50 = new System.Drawing.Size(641, 330);
		this.grpGroupParams.Size = size50;
		this.grpGroupParams.TabIndex = 21;
		this.grpGroupParams.TabStop = false;
		this.grpGroupParams.Text = "Group settings";
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.grpAttaches.BackColor = backColor4;
		System.Windows.Forms.Button value55 = this.cmdDeleteAttach;
		this.grpAttaches.Controls.Add(value55);
		System.Windows.Forms.Button value56 = this.cmdAddAttach;
		this.grpAttaches.Controls.Add(value56);
		System.Windows.Forms.DataGridView value57 = this.dgwAttaches;
		this.grpAttaches.Controls.Add(value57);
		System.Drawing.Point location46 = new System.Drawing.Point(446, 22);
		this.grpAttaches.Location = location46;
		this.grpAttaches.Name = "grpAttaches";
		System.Drawing.Size size51 = new System.Drawing.Size(191, 301);
		this.grpAttaches.Size = size51;
		this.grpAttaches.TabIndex = 92;
		this.grpAttaches.TabStop = false;
		this.grpAttaches.Text = "Attachments";
		this.cmdDeleteAttach.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDeleteAttach.Enabled = false;
		this.cmdDeleteAttach.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.cmdDeleteAttach.Image = GetResourceImageSafe(resources, "cmdDeleteAttach.Image");
		System.Drawing.Point location47 = new System.Drawing.Point(99, 272);
		this.cmdDeleteAttach.Location = location47;
		this.cmdDeleteAttach.Name = "cmdDeleteAttach";
		System.Drawing.Size size52 = new System.Drawing.Size(86, 24);
		this.cmdDeleteAttach.Size = size52;
		this.cmdDeleteAttach.TabIndex = 140;
		this.cmdDeleteAttach.Text = "Delete";
		this.cmdDeleteAttach.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteAttach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteAttach.UseVisualStyleBackColor = true;
		this.cmdDeleteAttach.Click += new System.EventHandler(cmdDeleteAttach_Click);
		this.cmdAddAttach.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAddAttach.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.cmdAddAttach.Image = GetResourceImageSafe(resources, "cmdAddAttach.Image");
		System.Drawing.Point location48 = new System.Drawing.Point(11, 272);
		this.cmdAddAttach.Location = location48;
		this.cmdAddAttach.Name = "cmdAddAttach";
		System.Drawing.Size size53 = new System.Drawing.Size(85, 24);
		this.cmdAddAttach.Size = size53;
		this.cmdAddAttach.TabIndex = 139;
		this.cmdAddAttach.Text = "Add";
		this.cmdAddAttach.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddAttach.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddAttach.UseVisualStyleBackColor = true;
		this.cmdAddAttach.Click += new System.EventHandler(cmdAddAttach_Click);
		this.dgwAttaches.AllowUserToAddRows = false;
		this.dgwAttaches.AllowUserToDeleteRows = false;
		this.dgwAttaches.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white3 = System.Drawing.Color.White;
		this.dgwAttaches.BackgroundColor = white3;
		this.dgwAttaches.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgwAttaches.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwAttaches.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwAttaches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns2 = new System.Windows.Forms.DataGridViewColumn[1] { this.clmAttachID };
		this.dgwAttaches.Columns.AddRange(dataGridViewColumns2);
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color white4 = System.Drawing.Color.White;
		dataGridViewCellStyle5.BackColor = white4;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black = System.Drawing.Color.Black;
		dataGridViewCellStyle5.ForeColor = black;
		System.Drawing.Color highlight3 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionBackColor = highlight3;
		System.Drawing.Color white5 = System.Drawing.Color.White;
		dataGridViewCellStyle5.SelectionForeColor = white5;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwAttaches.DefaultCellStyle = dataGridViewCellStyle5;
		System.Drawing.Color silver2 = System.Drawing.Color.Silver;
		this.dgwAttaches.GridColor = silver2;
		System.Drawing.Point location49 = new System.Drawing.Point(11, 22);
		this.dgwAttaches.Location = location49;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwAttaches.Margin = margin10;
		this.dgwAttaches.MultiSelect = false;
		this.dgwAttaches.Name = "dgwAttaches";
		this.dgwAttaches.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control2 = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.BackColor = control2;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText2 = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.ForeColor = windowText2;
		System.Drawing.Color highlight4 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionBackColor = highlight4;
		System.Drawing.Color highlightText2 = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.SelectionForeColor = highlightText2;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwAttaches.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.dgwAttaches.RowHeadersVisible = false;
		this.dgwAttaches.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwAttaches.RowsDefaultCellStyle = dataGridViewCellStyle7;
		familyName = "Arial Unicode MS";
		this.dgwAttaches.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwAttaches.RowTemplate.Height = 18;
		this.dgwAttaches.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwAttaches.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwAttaches.ShowCellToolTips = false;
		System.Drawing.Size size54 = new System.Drawing.Size(174, 248);
		this.dgwAttaches.Size = size54;
		this.dgwAttaches.TabIndex = 105;
		this.dgwAttaches.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwAttaches_CellValueChanged);
		this.clmAttachID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmAttachID.DefaultCellStyle = dataGridViewCellStyle8;
		this.clmAttachID.HeaderText = "Attach ID";
		this.clmAttachID.Name = "clmAttachID";
		this.clmAttachID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		System.Windows.Forms.NumericUpDown value58 = this.txtidBufRegion;
		this.grpParametrs.Controls.Add(value58);
		System.Windows.Forms.CheckBox value59 = this.chkInitGen;
		this.grpParametrs.Controls.Add(value59);
		System.Windows.Forms.CheckBox value60 = this.chkAutoRevive;
		this.grpParametrs.Controls.Add(value60);
		System.Windows.Forms.CheckBox value61 = this.chkValidOnce;
		this.grpParametrs.Controls.Add(value61);
		System.Windows.Forms.ComboBox value62 = this.cmbType;
		this.grpParametrs.Controls.Add(value62);
		System.Windows.Forms.ComboBox value63 = this.cmbGroupType;
		this.grpParametrs.Controls.Add(value63);
		System.Windows.Forms.NumericUpDown value64 = this.txtExportID;
		this.grpParametrs.Controls.Add(value64);
		System.Windows.Forms.NumericUpDown value65 = this.txtMaxNum;
		this.grpParametrs.Controls.Add(value65);
		System.Windows.Forms.NumericUpDown value66 = this.txtLifeTime;
		this.grpParametrs.Controls.Add(value66);
		System.Windows.Forms.NumericUpDown value67 = this.txtidCtrl;
		this.grpParametrs.Controls.Add(value67);
		System.Windows.Forms.NumericUpDown value68 = this.txtType;
		this.grpParametrs.Controls.Add(value68);
		System.Windows.Forms.NumericUpDown value69 = this.txtGenID;
		this.grpParametrs.Controls.Add(value69);
		System.Windows.Forms.Label value70 = this.lblidBufRegion;
		this.grpParametrs.Controls.Add(value70);
		System.Windows.Forms.Label value71 = this.lblType2;
		this.grpParametrs.Controls.Add(value71);
		System.Windows.Forms.Label value72 = this.lblBehavior;
		this.grpParametrs.Controls.Add(value72);
		System.Windows.Forms.Label value73 = this.lblType;
		this.grpParametrs.Controls.Add(value73);
		System.Windows.Forms.Label value74 = this.lblGenID;
		this.grpParametrs.Controls.Add(value74);
		System.Windows.Forms.Label value75 = this.lblidCtrl;
		this.grpParametrs.Controls.Add(value75);
		System.Windows.Forms.Label value76 = this.lblLifeTime;
		this.grpParametrs.Controls.Add(value76);
		System.Windows.Forms.Label value77 = this.lblMaxNum;
		this.grpParametrs.Controls.Add(value77);
		System.Windows.Forms.Label value78 = this.lblExportID;
		this.grpParametrs.Controls.Add(value78);
		System.Drawing.Point location50 = new System.Drawing.Point(205, 22);
		this.grpParametrs.Location = location50;
		this.grpParametrs.Name = "grpParametrs";
		System.Drawing.Size size55 = new System.Drawing.Size(235, 302);
		this.grpParametrs.Size = size55;
		this.grpParametrs.TabIndex = 17;
		this.grpParametrs.TabStop = false;
		this.grpParametrs.Text = "Parameters";
		this.txtidBufRegion.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location51 = new System.Drawing.Point(105, 209);
		this.txtidBufRegion.Location = location51;
		decimal maximum15 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtidBufRegion.Maximum = maximum15;
		decimal minimum15 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtidBufRegion.Minimum = minimum15;
		this.txtidBufRegion.Name = "txtidBufRegion";
		System.Drawing.Size size56 = new System.Drawing.Size(119, 21);
		this.txtidBufRegion.Size = size56;
		this.txtidBufRegion.TabIndex = 105;
		this.txtidBufRegion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtidBufRegion.ThousandsSeparator = true;
		this.txtidBufRegion.ValueChanged += new System.EventHandler(txtidBufRegion_ValueChanged);
		this.chkInitGen.AutoSize = true;
		System.Drawing.Point location52 = new System.Drawing.Point(12, 236);
		this.chkInitGen.Location = location52;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkInitGen.Margin = margin11;
		this.chkInitGen.Name = "chkInitGen";
		System.Drawing.Size size57 = new System.Drawing.Size(160, 17);
		this.chkInitGen.Size = size57;
		this.chkInitGen.TabIndex = 66;
		this.chkInitGen.Text = "Activate generator";
		this.chkInitGen.UseVisualStyleBackColor = true;
		this.chkInitGen.CheckedChanged += new System.EventHandler(chkInitGen_CheckedChanged);
		this.chkAutoRevive.AutoSize = true;
		System.Drawing.Point location53 = new System.Drawing.Point(12, 254);
		this.chkAutoRevive.Location = location53;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkAutoRevive.Margin = margin12;
		this.chkAutoRevive.Name = "chkAutoRevive";
		System.Drawing.Size size58 = new System.Drawing.Size(124, 17);
		this.chkAutoRevive.Size = size58;
		this.chkAutoRevive.TabIndex = 78;
		this.chkAutoRevive.Text = "Instant respawn";
		this.chkAutoRevive.UseVisualStyleBackColor = true;
		this.chkAutoRevive.CheckedChanged += new System.EventHandler(chkAutoRevive_CheckedChanged);
		this.chkValidOnce.AutoSize = true;
		System.Drawing.Point location54 = new System.Drawing.Point(12, 272);
		this.chkValidOnce.Location = location54;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkValidOnce.Margin = margin13;
		this.chkValidOnce.Name = "chkValidOnce";
		System.Drawing.Size size59 = new System.Drawing.Size(79, 17);
		this.chkValidOnce.Size = size59;
		this.chkValidOnce.TabIndex = 79;
		this.chkValidOnce.Text = "ValidOnce";
		this.chkValidOnce.UseVisualStyleBackColor = true;
		this.chkValidOnce.CheckedChanged += new System.EventHandler(chkValidOnce_CheckedChanged);
		this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbType.FormattingEnabled = true;
		object[] items = new object[3] { "Monster", "NPC", "2 Unknown" };
		this.cmbType.Items.AddRange(items);
		System.Drawing.Point location55 = new System.Drawing.Point(105, 25);
		this.cmbType.Location = location55;
		this.cmbType.Name = "cmbType";
		System.Drawing.Size size60 = new System.Drawing.Size(119, 21);
		this.cmbType.Size = size60;
		this.cmbType.TabIndex = 105;
		this.cmbType.SelectedIndexChanged += new System.EventHandler(cmbType_SelectedIndexChanged);
		this.cmbGroupType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGroupType.FormattingEnabled = true;
		object[] items2 = new object[3] { "On the ground", "Free", "Unknown" };
		this.cmbGroupType.Items.AddRange(items2);
		System.Drawing.Point location56 = new System.Drawing.Point(105, 51);
		this.cmbGroupType.Location = location56;
		this.cmbGroupType.Name = "cmbGroupType";
		System.Drawing.Size size61 = new System.Drawing.Size(119, 21);
		this.cmbGroupType.Size = size61;
		this.cmbGroupType.TabIndex = 81;
		this.cmbGroupType.SelectedIndexChanged += new System.EventHandler(cmbGroupType_SelectedIndexChanged);
		this.txtExportID.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location57 = new System.Drawing.Point(105, 187);
		this.txtExportID.Location = location57;
		decimal maximum16 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtExportID.Maximum = maximum16;
		decimal minimum16 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtExportID.Minimum = minimum16;
		this.txtExportID.Name = "txtExportID";
		System.Drawing.Size size62 = new System.Drawing.Size(119, 21);
		this.txtExportID.Size = size62;
		this.txtExportID.TabIndex = 103;
		this.txtExportID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtExportID.ThousandsSeparator = true;
		this.txtExportID.ValueChanged += new System.EventHandler(txtExportID_ValueChanged);
		this.txtMaxNum.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location58 = new System.Drawing.Point(105, 165);
		this.txtMaxNum.Location = location58;
		decimal maximum17 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtMaxNum.Maximum = maximum17;
		decimal minimum17 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtMaxNum.Minimum = minimum17;
		this.txtMaxNum.Name = "txtMaxNum";
		System.Drawing.Size size63 = new System.Drawing.Size(119, 21);
		this.txtMaxNum.Size = size63;
		this.txtMaxNum.TabIndex = 99;
		this.txtMaxNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtMaxNum.ThousandsSeparator = true;
		this.txtMaxNum.ValueChanged += new System.EventHandler(txtMaxNum_ValueChanged);
		this.txtLifeTime.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location59 = new System.Drawing.Point(105, 143);
		this.txtLifeTime.Location = location59;
		decimal maximum18 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtLifeTime.Maximum = maximum18;
		decimal minimum18 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtLifeTime.Minimum = minimum18;
		this.txtLifeTime.Name = "txtLifeTime";
		System.Drawing.Size size64 = new System.Drawing.Size(119, 21);
		this.txtLifeTime.Size = size64;
		this.txtLifeTime.TabIndex = 98;
		this.txtLifeTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtLifeTime.ThousandsSeparator = true;
		this.txtLifeTime.ValueChanged += new System.EventHandler(txtLifeTime_ValueChanged);
		this.txtidCtrl.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location60 = new System.Drawing.Point(105, 121);
		this.txtidCtrl.Location = location60;
		decimal maximum19 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtidCtrl.Maximum = maximum19;
		decimal minimum19 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtidCtrl.Minimum = minimum19;
		this.txtidCtrl.Name = "txtidCtrl";
		System.Drawing.Size size65 = new System.Drawing.Size(119, 21);
		this.txtidCtrl.Size = size65;
		this.txtidCtrl.TabIndex = 97;
		this.txtidCtrl.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtidCtrl.ThousandsSeparator = true;
		this.txtidCtrl.ValueChanged += new System.EventHandler(txtidCtrl_ValueChanged);
		System.Drawing.Color white6 = System.Drawing.Color.White;
		this.txtType.BackColor = white6;
		this.txtType.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location61 = new System.Drawing.Point(105, 77);
		this.txtType.Location = location61;
		decimal maximum20 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtType.Maximum = maximum20;
		decimal minimum20 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtType.Minimum = minimum20;
		this.txtType.Name = "txtType";
		System.Drawing.Size size66 = new System.Drawing.Size(119, 21);
		this.txtType.Size = size66;
		this.txtType.TabIndex = 93;
		this.txtType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtType.ThousandsSeparator = true;
		this.txtType.ValueChanged += new System.EventHandler(txtType_ValueChanged);
		this.txtGenID.Font = new System.Drawing.Font("Times New Roman", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location62 = new System.Drawing.Point(105, 99);
		this.txtGenID.Location = location62;
		decimal maximum21 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtGenID.Maximum = maximum21;
		decimal minimum21 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.txtGenID.Minimum = minimum21;
		this.txtGenID.Name = "txtGenID";
		System.Drawing.Size size67 = new System.Drawing.Size(119, 21);
		this.txtGenID.Size = size67;
		this.txtGenID.TabIndex = 96;
		this.txtGenID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtGenID.ThousandsSeparator = true;
		this.txtGenID.ValueChanged += new System.EventHandler(txtGenID_ValueChanged);
		this.lblidBufRegion.AutoSize = true;
		System.Drawing.Point location63 = new System.Drawing.Point(10, 213);
		this.lblidBufRegion.Location = location63;
		this.lblidBufRegion.Name = "lblidBufRegion";
		System.Drawing.Size size68 = new System.Drawing.Size(75, 13);
		this.lblidBufRegion.Size = size68;
		this.lblidBufRegion.TabIndex = 102;
		this.lblidBufRegion.Text = "idBufRegion:";
		this.lblType2.AutoSize = true;
		this.lblType2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location64 = new System.Drawing.Point(10, 28);
		this.lblType2.Location = location64;
		this.lblType2.Name = "lblType2";
		System.Drawing.Size size69 = new System.Drawing.Size(29, 13);
		this.lblType2.Size = size69;
		this.lblType2.TabIndex = 106;
		this.lblType2.Text = "Type:";
		this.lblBehavior.AutoSize = true;
		System.Drawing.Point location65 = new System.Drawing.Point(10, 54);
		this.lblBehavior.Location = location65;
		this.lblBehavior.Name = "lblBehavior";
		System.Drawing.Size size70 = new System.Drawing.Size(89, 13);
		this.lblBehavior.Size = size70;
		this.lblBehavior.TabIndex = 104;
		this.lblBehavior.Text = "Location:";
		this.lblType.AutoSize = true;
		System.Drawing.Point location66 = new System.Drawing.Point(10, 77);
		this.lblType.Location = location66;
		this.lblType.Name = "lblType";
		System.Drawing.Size size71 = new System.Drawing.Size(29, 13);
		this.lblType.Size = size71;
		this.lblType.TabIndex = 92;
		this.lblType.Text = "Type:";
		this.lblGenID.AutoSize = true;
		System.Drawing.Point location67 = new System.Drawing.Point(10, 99);
		this.lblGenID.Location = location67;
		this.lblGenID.Name = "lblGenID";
		System.Drawing.Size size72 = new System.Drawing.Size(86, 13);
		this.lblGenID.Size = size72;
		this.lblGenID.TabIndex = 69;
		this.lblGenID.Text = "Generator (ID):";
		this.lblidCtrl.AutoSize = true;
		System.Drawing.Point location68 = new System.Drawing.Point(10, 121);
		this.lblidCtrl.Location = location68;
		this.lblidCtrl.Name = "lblidCtrl";
		System.Drawing.Size size73 = new System.Drawing.Size(52, 13);
		this.lblidCtrl.Size = size73;
		this.lblidCtrl.TabIndex = 71;
		this.lblidCtrl.Text = "Trigger:";
		this.lblLifeTime.AutoSize = true;
		System.Drawing.Point location69 = new System.Drawing.Point(10, 145);
		this.lblLifeTime.Location = location69;
		this.lblLifeTime.Name = "lblLifeTime";
		System.Drawing.Size size74 = new System.Drawing.Size(82, 13);
		this.lblLifeTime.Size = size74;
		this.lblLifeTime.TabIndex = 73;
		this.lblLifeTime.Text = "Life time:";
		this.lblMaxNum.AutoSize = true;
		System.Drawing.Point location70 = new System.Drawing.Point(10, 167);
		this.lblMaxNum.Location = location70;
		this.lblMaxNum.Name = "lblMaxNum";
		System.Drawing.Size size75 = new System.Drawing.Size(76, 13);
		this.lblMaxNum.Size = size75;
		this.lblMaxNum.TabIndex = 75;
		this.lblMaxNum.Text = "Max count:";
		this.lblExportID.AutoSize = true;
		System.Drawing.Point location71 = new System.Drawing.Point(10, 188);
		this.lblExportID.Location = location71;
		this.lblExportID.Name = "lblExportID";
		System.Drawing.Size size76 = new System.Drawing.Size(74, 13);
		this.lblExportID.Size = size76;
		this.lblExportID.TabIndex = 100;
		this.lblExportID.Text = "Export (ID):";
		System.Windows.Forms.NumericUpDown value79 = this.txtExtsZ;
		this.grpExts.Controls.Add(value79);
		System.Windows.Forms.Label value80 = this.label26;
		this.grpExts.Controls.Add(value80);
		System.Windows.Forms.NumericUpDown value81 = this.txtExtsY;
		this.grpExts.Controls.Add(value81);
		System.Windows.Forms.Label value82 = this.label27;
		this.grpExts.Controls.Add(value82);
		System.Windows.Forms.NumericUpDown value83 = this.txtExtsX;
		this.grpExts.Controls.Add(value83);
		System.Windows.Forms.Label value84 = this.label28;
		this.grpExts.Controls.Add(value84);
		this.grpExts.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location72 = new System.Drawing.Point(11, 226);
		this.grpExts.Location = location72;
		this.grpExts.Name = "grpExts";
		System.Drawing.Size size77 = new System.Drawing.Size(188, 97);
		this.grpExts.Size = size77;
		this.grpExts.TabIndex = 91;
		this.grpExts.TabStop = false;
		this.grpExts.Text = "Spread";
		this.txtExtsZ.DecimalPlaces = 7;
		this.txtExtsZ.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtExtsZ.Increment = increment;
		System.Drawing.Point location73 = new System.Drawing.Point(27, 67);
		this.txtExtsZ.Location = location73;
		decimal maximum22 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtExtsZ.Maximum = maximum22;
		decimal minimum22 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtExtsZ.Minimum = minimum22;
		this.txtExtsZ.Name = "txtExtsZ";
		System.Drawing.Size size78 = new System.Drawing.Size(155, 23);
		this.txtExtsZ.Size = size78;
		this.txtExtsZ.TabIndex = 79;
		this.txtExtsZ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtExtsZ.ThousandsSeparator = true;
		this.txtExtsZ.ValueChanged += new System.EventHandler(txtExtsZ_ValueChanged);
		this.label26.AutoSize = true;
		this.label26.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location74 = new System.Drawing.Point(7, 70);
		this.label26.Location = location74;
		this.label26.Name = "label26";
		System.Drawing.Size size79 = new System.Drawing.Size(17, 15);
		this.label26.Size = size79;
		this.label26.TabIndex = 78;
		this.label26.Text = "Z:";
		this.txtExtsY.DecimalPlaces = 7;
		this.txtExtsY.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment2 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtExtsY.Increment = increment2;
		System.Drawing.Point location75 = new System.Drawing.Point(27, 43);
		this.txtExtsY.Location = location75;
		decimal maximum23 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtExtsY.Maximum = maximum23;
		decimal minimum23 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtExtsY.Minimum = minimum23;
		this.txtExtsY.Name = "txtExtsY";
		System.Drawing.Size size80 = new System.Drawing.Size(155, 23);
		this.txtExtsY.Size = size80;
		this.txtExtsY.TabIndex = 77;
		this.txtExtsY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtExtsY.ThousandsSeparator = true;
		this.txtExtsY.ValueChanged += new System.EventHandler(txtExtsY_ValueChanged);
		this.label27.AutoSize = true;
		this.label27.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location76 = new System.Drawing.Point(7, 46);
		this.label27.Location = location76;
		this.label27.Name = "label27";
		System.Drawing.Size size81 = new System.Drawing.Size(17, 15);
		this.label27.Size = size81;
		this.label27.TabIndex = 76;
		this.label27.Text = "Y:";
		this.txtExtsX.DecimalPlaces = 7;
		this.txtExtsX.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment3 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtExtsX.Increment = increment3;
		System.Drawing.Point location77 = new System.Drawing.Point(27, 19);
		this.txtExtsX.Location = location77;
		decimal maximum24 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtExtsX.Maximum = maximum24;
		decimal minimum24 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtExtsX.Minimum = minimum24;
		this.txtExtsX.Name = "txtExtsX";
		System.Drawing.Size size82 = new System.Drawing.Size(155, 23);
		this.txtExtsX.Size = size82;
		this.txtExtsX.TabIndex = 75;
		this.txtExtsX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtExtsX.ThousandsSeparator = true;
		this.txtExtsX.ValueChanged += new System.EventHandler(txtExtsX_ValueChanged);
		this.label28.AutoSize = true;
		this.label28.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location78 = new System.Drawing.Point(7, 22);
		this.label28.Location = location78;
		this.label28.Name = "label28";
		System.Drawing.Size size83 = new System.Drawing.Size(17, 15);
		this.label28.Size = size83;
		this.label28.TabIndex = 74;
		this.label28.Text = "X:";
		System.Windows.Forms.NumericUpDown value85 = this.txtDirZ;
		this.grpDirection.Controls.Add(value85);
		System.Windows.Forms.Label value86 = this.label4;
		this.grpDirection.Controls.Add(value86);
		System.Windows.Forms.NumericUpDown value87 = this.txtDirY;
		this.grpDirection.Controls.Add(value87);
		System.Windows.Forms.Label value88 = this.label5;
		this.grpDirection.Controls.Add(value88);
		System.Windows.Forms.NumericUpDown value89 = this.txtDirX;
		this.grpDirection.Controls.Add(value89);
		System.Windows.Forms.Label value90 = this.label6;
		this.grpDirection.Controls.Add(value90);
		this.grpDirection.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location79 = new System.Drawing.Point(11, 125);
		this.grpDirection.Location = location79;
		this.grpDirection.Name = "grpDirection";
		System.Drawing.Size size84 = new System.Drawing.Size(188, 97);
		this.grpDirection.Size = size84;
		this.grpDirection.TabIndex = 90;
		this.grpDirection.TabStop = false;
		this.grpDirection.Text = "Turn";
		this.txtDirZ.DecimalPlaces = 7;
		this.txtDirZ.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment4 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtDirZ.Increment = increment4;
		System.Drawing.Point location80 = new System.Drawing.Point(27, 68);
		this.txtDirZ.Location = location80;
		decimal maximum25 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtDirZ.Maximum = maximum25;
		decimal minimum25 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtDirZ.Minimum = minimum25;
		this.txtDirZ.Name = "txtDirZ";
		System.Drawing.Size size85 = new System.Drawing.Size(155, 23);
		this.txtDirZ.Size = size85;
		this.txtDirZ.TabIndex = 79;
		this.txtDirZ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtDirZ.ThousandsSeparator = true;
		this.txtDirZ.ValueChanged += new System.EventHandler(txtDirZ_ValueChanged);
		this.label4.AutoSize = true;
		this.label4.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location81 = new System.Drawing.Point(7, 72);
		this.label4.Location = location81;
		this.label4.Name = "label4";
		System.Drawing.Size size86 = new System.Drawing.Size(17, 15);
		this.label4.Size = size86;
		this.label4.TabIndex = 78;
		this.label4.Text = "Z:";
		this.txtDirY.DecimalPlaces = 7;
		this.txtDirY.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment5 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtDirY.Increment = increment5;
		System.Drawing.Point location82 = new System.Drawing.Point(27, 44);
		this.txtDirY.Location = location82;
		decimal maximum26 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtDirY.Maximum = maximum26;
		decimal minimum26 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtDirY.Minimum = minimum26;
		this.txtDirY.Name = "txtDirY";
		System.Drawing.Size size87 = new System.Drawing.Size(155, 23);
		this.txtDirY.Size = size87;
		this.txtDirY.TabIndex = 77;
		this.txtDirY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtDirY.ThousandsSeparator = true;
		this.txtDirY.ValueChanged += new System.EventHandler(txtDirY_ValueChanged);
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location83 = new System.Drawing.Point(7, 47);
		this.label5.Location = location83;
		this.label5.Name = "label5";
		System.Drawing.Size size88 = new System.Drawing.Size(17, 15);
		this.label5.Size = size88;
		this.label5.TabIndex = 76;
		this.label5.Text = "Y:";
		this.txtDirX.DecimalPlaces = 7;
		this.txtDirX.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment6 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtDirX.Increment = increment6;
		System.Drawing.Point location84 = new System.Drawing.Point(27, 20);
		this.txtDirX.Location = location84;
		decimal maximum27 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtDirX.Maximum = maximum27;
		decimal minimum27 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtDirX.Minimum = minimum27;
		this.txtDirX.Name = "txtDirX";
		System.Drawing.Size size89 = new System.Drawing.Size(155, 23);
		this.txtDirX.Size = size89;
		this.txtDirX.TabIndex = 75;
		this.txtDirX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtDirX.ThousandsSeparator = true;
		this.txtDirX.ValueChanged += new System.EventHandler(txtDirX_ValueChanged);
		this.label6.AutoSize = true;
		this.label6.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location85 = new System.Drawing.Point(7, 23);
		this.label6.Location = location85;
		this.label6.Name = "label6";
		System.Drawing.Size size90 = new System.Drawing.Size(17, 15);
		this.label6.Size = size90;
		this.label6.TabIndex = 74;
		this.label6.Text = "X:";
		System.Windows.Forms.NumericUpDown value91 = this.txtPosZ;
		this.grpPosition.Controls.Add(value91);
		System.Windows.Forms.Label value92 = this.label3;
		this.grpPosition.Controls.Add(value92);
		System.Windows.Forms.NumericUpDown value93 = this.txtPosY;
		this.grpPosition.Controls.Add(value93);
		System.Windows.Forms.Label value94 = this.label2;
		this.grpPosition.Controls.Add(value94);
		System.Windows.Forms.NumericUpDown value95 = this.txtPosX;
		this.grpPosition.Controls.Add(value95);
		System.Windows.Forms.Label value96 = this.label1;
		this.grpPosition.Controls.Add(value96);
		this.grpPosition.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location86 = new System.Drawing.Point(11, 21);
		this.grpPosition.Location = location86;
		this.grpPosition.Name = "grpPosition";
		System.Drawing.Size size91 = new System.Drawing.Size(188, 97);
		this.grpPosition.Size = size91;
		this.grpPosition.TabIndex = 89;
		this.grpPosition.TabStop = false;
		this.grpPosition.Text = "Расположение";
		this.txtPosZ.DecimalPlaces = 7;
		this.txtPosZ.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment7 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtPosZ.Increment = increment7;
		System.Drawing.Point location87 = new System.Drawing.Point(27, 68);
		this.txtPosZ.Location = location87;
		decimal maximum28 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtPosZ.Maximum = maximum28;
		decimal minimum28 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtPosZ.Minimum = minimum28;
		this.txtPosZ.Name = "txtPosZ";
		System.Drawing.Size size92 = new System.Drawing.Size(155, 23);
		this.txtPosZ.Size = size92;
		this.txtPosZ.TabIndex = 73;
		this.txtPosZ.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtPosZ.ThousandsSeparator = true;
		this.txtPosZ.ValueChanged += new System.EventHandler(txtPosZ_ValueChanged);
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location88 = new System.Drawing.Point(7, 72);
		this.label3.Location = location88;
		this.label3.Name = "label3";
		System.Drawing.Size size93 = new System.Drawing.Size(17, 15);
		this.label3.Size = size93;
		this.label3.TabIndex = 72;
		this.label3.Text = "Z:";
		this.txtPosY.DecimalPlaces = 7;
		this.txtPosY.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment8 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtPosY.Increment = increment8;
		System.Drawing.Point location89 = new System.Drawing.Point(27, 44);
		this.txtPosY.Location = location89;
		decimal maximum29 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtPosY.Maximum = maximum29;
		decimal minimum29 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtPosY.Minimum = minimum29;
		this.txtPosY.Name = "txtPosY";
		System.Drawing.Size size94 = new System.Drawing.Size(155, 23);
		this.txtPosY.Size = size94;
		this.txtPosY.TabIndex = 71;
		this.txtPosY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtPosY.ThousandsSeparator = true;
		this.txtPosY.ValueChanged += new System.EventHandler(txtPosY_ValueChanged);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location90 = new System.Drawing.Point(7, 47);
		this.label2.Location = location90;
		this.label2.Name = "label2";
		System.Drawing.Size size95 = new System.Drawing.Size(17, 15);
		this.label2.Size = size95;
		this.label2.TabIndex = 70;
		this.label2.Text = "Y:";
		System.Drawing.Color white7 = System.Drawing.Color.White;
		this.txtPosX.BackColor = white7;
		this.txtPosX.DecimalPlaces = 7;
		this.txtPosX.Font = new System.Drawing.Font("Segoe UI", 8.7f);
		decimal increment9 = new decimal(new int[4] { 5, 0, 0, 65536 });
		this.txtPosX.Increment = increment9;
		System.Drawing.Point location91 = new System.Drawing.Point(27, 20);
		this.txtPosX.Location = location91;
		decimal maximum30 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtPosX.Maximum = maximum30;
		decimal minimum30 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.txtPosX.Minimum = minimum30;
		this.txtPosX.Name = "txtPosX";
		System.Drawing.Size size96 = new System.Drawing.Size(155, 23);
		this.txtPosX.Size = size96;
		this.txtPosX.TabIndex = 69;
		this.txtPosX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtPosX.ThousandsSeparator = true;
		this.txtPosX.ValueChanged += new System.EventHandler(txtPosX_ValueChanged);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location92 = new System.Drawing.Point(7, 23);
		this.label1.Location = location92;
		this.label1.Name = "label1";
		System.Drawing.Size size97 = new System.Drawing.Size(17, 15);
		this.label1.Size = size97;
		this.label1.TabIndex = 68;
		this.label1.Text = "X:";
		this.cmdAddGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAddGroup.Image = GetResourceImageSafe(resources, "cmdAddGroup.Image");
		System.Drawing.Point location93 = new System.Drawing.Point(7, 557);
		this.cmdAddGroup.Location = location93;
		this.cmdAddGroup.Name = "cmdAddGroup";
		System.Drawing.Size size98 = new System.Drawing.Size(166, 25);
		this.cmdAddGroup.Size = size98;
		this.cmdAddGroup.TabIndex = 33;
		this.cmdAddGroup.Text = "Add";
		this.cmdAddGroup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddGroup.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddGroup.UseVisualStyleBackColor = true;
		this.cmdAddGroup.Click += new System.EventHandler(cmdAddGroup_Click);
		this.dgwGroups.AllowUserToAddRows = false;
		this.dgwGroups.AllowUserToDeleteRows = false;
		this.dgwGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Drawing.Color backgroundColor2 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwGroups.BackgroundColor = backgroundColor2;
		this.dgwGroups.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwGroups.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwGroups.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwGroups.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwGroups.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns3 = new System.Windows.Forms.DataGridViewColumn[3] { this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn4, this.clmName };
		this.dgwGroups.Columns.AddRange(dataGridViewColumns3);
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color backColor5 = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle9.BackColor = backColor5;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white8 = System.Drawing.Color.White;
		dataGridViewCellStyle9.ForeColor = white8;
		System.Drawing.Color highlight5 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionBackColor = highlight5;
		System.Drawing.Color white9 = System.Drawing.Color.White;
		dataGridViewCellStyle9.SelectionForeColor = white9;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwGroups.DefaultCellStyle = dataGridViewCellStyle9;
		this.dgwGroups.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
		System.Drawing.Color silver3 = System.Drawing.Color.Silver;
		this.dgwGroups.GridColor = silver3;
		System.Drawing.Point location94 = new System.Drawing.Point(7, 44);
		this.dgwGroups.Location = location94;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwGroups.Margin = margin14;
		this.dgwGroups.Name = "dgwGroups";
		this.dgwGroups.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control3 = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle10.BackColor = control3;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText3 = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle10.ForeColor = windowText3;
		System.Drawing.Color highlight6 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionBackColor = highlight6;
		System.Drawing.Color highlightText3 = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.SelectionForeColor = highlightText3;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwGroups.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
		this.dgwGroups.RowHeadersVisible = false;
		this.dgwGroups.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Arial Unicode MS", 9f);
		this.dgwGroups.RowsDefaultCellStyle = dataGridViewCellStyle11;
		string familyName2 = "Arial Unicode MS";
		this.dgwGroups.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName2, 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwGroups.RowTemplate.Height = 18;
		this.dgwGroups.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwGroups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwGroups.ShowCellToolTips = false;
		System.Drawing.Size size99 = new System.Drawing.Size(334, 511);
		this.dgwGroups.Size = size99;
		this.dgwGroups.TabIndex = 0;
		this.dgwGroups.SelectionChanged += new System.EventHandler(dgwGroups_SelectionChanged);
		this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color silver4 = System.Drawing.Color.Silver;
		dataGridViewCellStyle12.ForeColor = silver4;
		this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle12;
		this.dataGridViewTextBoxColumn1.HeaderText = "№";
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.dataGridViewTextBoxColumn1.ReadOnly = true;
		this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn1.Width = 60;
		this.dataGridViewTextBoxColumn4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color foreColor2 = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle13.ForeColor = foreColor2;
		this.dataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle13;
		this.dataGridViewTextBoxColumn4.HeaderText = "ID";
		this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		this.dataGridViewTextBoxColumn4.ReadOnly = true;
		this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn4.Width = 60;
		this.clmName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmName.HeaderText = "Name";
		this.clmName.Name = "clmName";
		this.clmName.ReadOnly = true;
		this.clmName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		System.Drawing.Point location95 = new System.Drawing.Point(4, 22);
		this.tabResources.Location = location95;
		this.tabResources.Name = "tabResources";
		System.Windows.Forms.Padding padding5 = new System.Windows.Forms.Padding(3);
		this.tabResources.Padding = padding5;
		System.Drawing.Size size100 = new System.Drawing.Size(998, 588);
		this.tabResources.Size = size100;
		this.tabResources.TabIndex = 1;
		this.tabResources.Text = "Resources";
		this.tabResources.UseVisualStyleBackColor = true;
		System.Drawing.Point location96 = new System.Drawing.Point(4, 22);
		this.tabDynObjects.Location = location96;
		this.tabDynObjects.Name = "tabDynObjects";
		System.Windows.Forms.Padding padding6 = new System.Windows.Forms.Padding(3);
		this.tabDynObjects.Padding = padding6;
		System.Drawing.Size size101 = new System.Drawing.Size(998, 588);
		this.tabDynObjects.Size = size101;
		this.tabDynObjects.TabIndex = 2;
		this.tabDynObjects.Text = "Dynamic objects";
		this.tabDynObjects.UseVisualStyleBackColor = true;
		System.Windows.Forms.TableLayoutPanel value97 = this.tableLayoutPanel1;
		this.tabTriggers.Controls.Add(value97);
		System.Windows.Forms.PropertyGrid triggerProperties = this.TriggerProperties;
		this.tabTriggers.Controls.Add(triggerProperties);
		System.Drawing.Point location97 = new System.Drawing.Point(4, 22);
		this.tabTriggers.Location = location97;
		this.tabTriggers.Name = "tabTriggers";
		System.Windows.Forms.Padding padding7 = new System.Windows.Forms.Padding(3);
		this.tabTriggers.Padding = padding7;
		System.Drawing.Size size102 = new System.Drawing.Size(998, 588);
		this.tabTriggers.Size = size102;
		this.tabTriggers.TabIndex = 3;
		this.tabTriggers.Text = "Triggers";
		this.tabTriggers.UseVisualStyleBackColor = true;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		System.Windows.Forms.Button control4 = this.cmdAddTrigger;
		this.tableLayoutPanel1.Controls.Add(control4, 0, 1);
		System.Windows.Forms.Button control5 = this.cmdDeleteTrigger;
		this.tableLayoutPanel1.Controls.Add(control5, 1, 1);
		System.Windows.Forms.DataGridView control6 = this.dgvTriggers;
		this.tableLayoutPanel1.Controls.Add(control6, 0, 0);
		System.Drawing.Point location98 = new System.Drawing.Point(3, 3);
		this.tableLayoutPanel1.Location = location98;
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 2;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		System.Drawing.Size size103 = new System.Drawing.Size(434, 584);
		this.tableLayoutPanel1.Size = size103;
		this.tableLayoutPanel1.TabIndex = 75;
		this.cmdAddTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdAddTrigger.Image = GetResourceImageSafe(resources, "cmdAddTrigger.Image");
		System.Drawing.Point location99 = new System.Drawing.Point(3, 557);
		this.cmdAddTrigger.Location = location99;
		this.cmdAddTrigger.Name = "cmdAddTrigger";
		System.Drawing.Size size104 = new System.Drawing.Size(211, 24);
		this.cmdAddTrigger.Size = size104;
		this.cmdAddTrigger.TabIndex = 72;
		this.cmdAddTrigger.Text = "Add";
		this.cmdAddTrigger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddTrigger.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddTrigger.UseVisualStyleBackColor = true;
		this.cmdAddTrigger.Click += new System.EventHandler(cmdAddTrigger_Click);
		this.cmdDeleteTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdDeleteTrigger.Enabled = false;
		this.cmdDeleteTrigger.Image = GetResourceImageSafe(resources, "cmdDeleteTrigger.Image");
		System.Drawing.Point location100 = new System.Drawing.Point(220, 557);
		this.cmdDeleteTrigger.Location = location100;
		this.cmdDeleteTrigger.Name = "cmdDeleteTrigger";
		System.Drawing.Size size105 = new System.Drawing.Size(211, 24);
		this.cmdDeleteTrigger.Size = size105;
		this.cmdDeleteTrigger.TabIndex = 73;
		this.cmdDeleteTrigger.Text = "Delete";
		this.cmdDeleteTrigger.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteTrigger.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteTrigger.UseVisualStyleBackColor = true;
		this.cmdDeleteTrigger.Click += new System.EventHandler(cmdDeleteTrigger_Click);
		this.dgvTriggers.AllowUserToAddRows = false;
		this.dgvTriggers.AllowUserToDeleteRows = false;
		System.Drawing.Color backgroundColor3 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgvTriggers.BackgroundColor = backgroundColor3;
		this.dgvTriggers.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgvTriggers.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgvTriggers.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvTriggers.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvTriggers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns4 = new System.Windows.Forms.DataGridViewColumn[3] { this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn5 };
		this.dgvTriggers.Columns.AddRange(dataGridViewColumns4);
		this.tableLayoutPanel1.SetColumnSpan(this.dgvTriggers, 2);
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color backColor6 = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle14.BackColor = backColor6;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white10 = System.Drawing.Color.White;
		dataGridViewCellStyle14.ForeColor = white10;
		System.Drawing.Color highlight7 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionBackColor = highlight7;
		System.Drawing.Color white11 = System.Drawing.Color.White;
		dataGridViewCellStyle14.SelectionForeColor = white11;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvTriggers.DefaultCellStyle = dataGridViewCellStyle14;
		this.dgvTriggers.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgvTriggers.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
		System.Drawing.Color silver5 = System.Drawing.Color.Silver;
		this.dgvTriggers.GridColor = silver5;
		System.Drawing.Point location101 = new System.Drawing.Point(3, 4);
		this.dgvTriggers.Location = location101;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvTriggers.Margin = margin15;
		this.dgvTriggers.MultiSelect = false;
		this.dgvTriggers.Name = "dgvTriggers";
		this.dgvTriggers.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control7 = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle15.BackColor = control7;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText4 = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle15.ForeColor = windowText4;
		System.Drawing.Color highlight8 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle15.SelectionBackColor = highlight8;
		System.Drawing.Color highlightText4 = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle15.SelectionForeColor = highlightText4;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvTriggers.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
		this.dgvTriggers.RowHeadersVisible = false;
		this.dgvTriggers.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Arial Unicode MS", 9f);
		this.dgvTriggers.RowsDefaultCellStyle = dataGridViewCellStyle16;
		familyName2 = "Arial Unicode MS";
		this.dgvTriggers.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName2, 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvTriggers.RowTemplate.Height = 18;
		this.dgvTriggers.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvTriggers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvTriggers.ShowCellToolTips = false;
		System.Drawing.Size size106 = new System.Drawing.Size(428, 546);
		this.dgvTriggers.Size = size106;
		this.dgvTriggers.TabIndex = 1;
		this.dgvTriggers.SelectionChanged += new System.EventHandler(dgvTriggers_SelectionChanged);
		System.Drawing.Point location102 = new System.Drawing.Point(443, 3);
		this.TriggerProperties.Location = location102;
		this.TriggerProperties.Name = "TriggerProperties";
		System.Drawing.Size size107 = new System.Drawing.Size(557, 582);
		this.TriggerProperties.Size = size107;
		this.TriggerProperties.TabIndex = 74;
		this.TriggerProperties.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(TriggerProperties_PropertyValueChanged);
		System.Drawing.Point location103 = new System.Drawing.Point(4, 22);
		this.tabFlyArea.Location = location103;
		this.tabFlyArea.Name = "tabFlyArea";
		System.Windows.Forms.Padding padding8 = new System.Windows.Forms.Padding(3);
		this.tabFlyArea.Padding = padding8;
		System.Drawing.Size size108 = new System.Drawing.Size(998, 588);
		this.tabFlyArea.Size = size108;
		this.tabFlyArea.TabIndex = 4;
		this.tabFlyArea.Text = "Flight areas";
		this.tabFlyArea.UseVisualStyleBackColor = true;
		System.Drawing.Point location104 = new System.Drawing.Point(1, 655);
		this.progress.Location = location104;
		this.progress.Name = "progress";
		System.Drawing.Size size109 = new System.Drawing.Size(1003, 23);
		this.progress.Size = size109;
		this.progress.TabIndex = 12;
		System.Drawing.Color white12 = System.Drawing.Color.White;
		this.txtNPCGenFN.BackColor = white12;
		System.Drawing.Point location105 = new System.Drawing.Point(101, 13);
		this.txtNPCGenFN.Location = location105;
		this.txtNPCGenFN.Name = "txtNPCGenFN";
		this.txtNPCGenFN.ReadOnly = true;
		System.Drawing.Size size110 = new System.Drawing.Size(686, 22);
		this.txtNPCGenFN.Size = size110;
		this.txtNPCGenFN.TabIndex = 36;
		this.txtNPCGenFN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmdSave.Enabled = false;
		this.cmdSave.Image = GetResourceImageSafe(resources, "cmdSave.Image");
		System.Drawing.Point location106 = new System.Drawing.Point(894, 11);
		this.cmdSave.Location = location106;
		this.cmdSave.Name = "cmdSave";
		System.Drawing.Size size111 = new System.Drawing.Size(102, 25);
		this.cmdSave.Size = size111;
		this.cmdSave.TabIndex = 38;
		this.cmdSave.Text = "Save";
		this.cmdSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSave.UseVisualStyleBackColor = true;
		this.cmdSave.Click += new System.EventHandler(cmdSave_Click);
		this.cmdOpen.Image = GetResourceImageSafe(resources, "cmdOpen.Image");
		System.Drawing.Point location107 = new System.Drawing.Point(789, 11);
		this.cmdOpen.Location = location107;
		this.cmdOpen.Name = "cmdOpen";
		System.Drawing.Size size112 = new System.Drawing.Size(102, 25);
		this.cmdOpen.Size = size112;
		this.cmdOpen.TabIndex = 39;
		this.cmdOpen.Text = "Open";
		this.cmdOpen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOpen.UseVisualStyleBackColor = true;
		this.cmdOpen.Click += new System.EventHandler(cmdOpen_Click);
		this.lblNpcGenData.AutoSize = true;
		this.lblNpcGenData.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		System.Drawing.Point location108 = new System.Drawing.Point(7, 15);
		this.lblNpcGenData.Location = location108;
		this.lblNpcGenData.Name = "lblNpcGenData";
		System.Drawing.Size size113 = new System.Drawing.Size(78, 15);
		this.lblNpcGenData.Size = size113;
		this.lblNpcGenData.TabIndex = 72;
		this.lblNpcGenData.Text = "npcgen.data:";
		System.Windows.Forms.Label value98 = this.lblNpcGenData;
		this.groupBox1.Controls.Add(value98);
		System.Windows.Forms.Button value99 = this.cmdOpen;
		this.groupBox1.Controls.Add(value99);
		System.Windows.Forms.TextBox value100 = this.txtNPCGenFN;
		this.groupBox1.Controls.Add(value100);
		System.Windows.Forms.Button value101 = this.cmdSave;
		this.groupBox1.Controls.Add(value101);
		System.Drawing.Point location109 = new System.Drawing.Point(3, -3);
		this.groupBox1.Location = location109;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size114 = new System.Drawing.Size(1001, 41);
		this.groupBox1.Size = size114;
		this.groupBox1.TabIndex = 80;
		this.groupBox1.TabStop = false;
		this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color silver6 = System.Drawing.Color.Silver;
		dataGridViewCellStyle17.ForeColor = silver6;
		this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle17;
		this.dataGridViewTextBoxColumn2.HeaderText = "№";
		this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		this.dataGridViewTextBoxColumn2.ReadOnly = true;
		this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn2.Visible = false;
		this.dataGridViewTextBoxColumn2.Width = 60;
		this.dataGridViewTextBoxColumn3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color foreColor3 = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle18.ForeColor = foreColor3;
		this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle18;
		this.dataGridViewTextBoxColumn3.HeaderText = "ID";
		this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
		this.dataGridViewTextBoxColumn3.ReadOnly = true;
		this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn3.Width = 60;
		this.dataGridViewTextBoxColumn5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.dataGridViewTextBoxColumn5.HeaderText = "Name";
		this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
		this.dataGridViewTextBoxColumn5.ReadOnly = true;
		this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		base.AcceptButton = this.cmdDefault;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor7 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor7;
		System.Drawing.Size clientSize = new System.Drawing.Size(1006, 680);
		base.ClientSize = clientSize;
		System.Windows.Forms.ProgressBar value102 = this.progress;
		base.Controls.Add(value102);
		System.Windows.Forms.TabControl tabs = this.Tabs;
		base.Controls.Add(tabs);
		System.Windows.Forms.GroupBox value103 = this.groupBox1;
		base.Controls.Add(value103);
		System.Windows.Forms.MenuStrip value104 = this.menuStrip_mainMenu;
		base.Controls.Add(value104);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = GetResourceIconSafe(resources, "$this.Icon");
		base.MainMenuStrip = this.menuStrip_mainMenu;
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin16;
		base.MaximizeBox = false;
		base.Name = "NPCGenEditor";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Universal Data Editor:: NPCGen";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(NPCGenEditor_FormClosing);
		base.Shown += new System.EventHandler(NPCGenEditor_Shown);
		this.menuStrip_mainMenu.ResumeLayout(false);
		this.menuStrip_mainMenu.PerformLayout();
		this.Tabs.ResumeLayout(false);
		this.tabNpcsAndMobs.ResumeLayout(false);
		this.tabNpcsAndMobs.PerformLayout();
		this.grpGetCoordinatesByTarget.ResumeLayout(false);
		this.grpMobsAndNpcs.ResumeLayout(false);
		this.grpNpcName.ResumeLayout(false);
		this.grpNpcName.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtOffsetTrn).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDeadTime).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtFaction).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtNum).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtRefresh).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtOffsetWater).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtFacAccept).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtFacHelper).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtLoopType).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDiedTimes).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtAggressive).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtSpeedFlag).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPathID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dgwNPCs).EndInit();
		this.grpGroupParams.ResumeLayout(false);
		this.grpAttaches.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgwAttaches).EndInit();
		this.grpParametrs.ResumeLayout(false);
		this.grpParametrs.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtidBufRegion).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtExportID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtMaxNum).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtLifeTime).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtidCtrl).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtType).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtGenID).EndInit();
		this.grpExts.ResumeLayout(false);
		this.grpExts.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtExtsZ).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtExtsY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtExtsX).EndInit();
		this.grpDirection.ResumeLayout(false);
		this.grpDirection.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtDirZ).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDirY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtDirX).EndInit();
		this.grpPosition.ResumeLayout(false);
		this.grpPosition.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtPosZ).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPosY).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPosX).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dgwGroups).EndInit();
		this.tabTriggers.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvTriggers).EndInit();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void mnuOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void NPCGenEditor_Shown(object sender, EventArgs e)
	{
		if (eLC == null)
		{
			TextStorage.TEXTS.ShowErrorMessage(200);
			Hide();
		}
		NPCGen_FW nPCGen = NPCGen;
		if (!nPCGen.FileLoaded)
		{
			nPCGen.Load(CommonStorage.Params.NPCGenPath);
		}
		Tabs.Enabled = NPCGen.FileLoaded;
		NPCGen_FW nPCGen2 = NPCGen;
		if (nPCGen2.FileLoaded)
		{
			txtNPCGenFN.Text = nPCGen2.fn;
		}
		if (dgwGroups.SelectedRows.Count == 0)
		{
			LoadFile();
			string text = TextStorage.TEXTS._GetText(1, 0, null);
			txtSearch.Text = text;
		}
		GC.KeepAlive(this);
	}

	private void LoadFile()
	{
		LoadNpcs();
		LoadTriggers();
	}

	private void LoadNpcs()
	{
		IsFileChanged = false;
		cmdSave.Enabled = false;
		if (NPCGen.AIGens == null)
		{
			return;
		}
		MobsList = eLC.get_LI("MONSTER_ESSENCE");
		NPCsList = eLC.get_LI("NPC_ESSENCE");
		dgwGroups.Rows.Clear();
		NPCGen_FW nPCGen = NPCGen;
		Rows = new DataGridViewRow[(nint)nPCGen.AIGens.LongLength];
		int num = 0;
		if (0 < (nint)nPCGen.AIGens.LongLength)
		{
			do
			{
				CreateRow(num);
				progress.Value = (int)((double)(float)num / (double)(float)(nint)NPCGen.AIGens.LongLength * 90.0);
				Application.DoEvents();
				num++;
			}
			while (num < (nint)NPCGen.AIGens.LongLength);
		}
		DataGridViewRow[] rows = Rows;
		dgwGroups.Rows.AddRange(rows);
		progress.Value = 100;
		dgwGroups.Focus();
		GC.KeepAlive(this);
	}

	private void CreateRow(int GroupIndex)
	{
		RefreshGroup(GroupIndex, IsCreateRow: true, IsAddToDataGrid: false);
	}

	private void AddGroupToList(int GroupIndex)
	{
		RefreshGroup(GroupIndex, IsCreateRow: false, IsAddToDataGrid: true);
	}

	private unsafe void RefreshGroup(int GroupIndex, [MarshalAs(UnmanagedType.U1)] bool IsCreateRow, [MarshalAs(UnmanagedType.U1)] bool IsAddToDataGrid)
	{
		string text = "";
		string text2 = text;
		string text3 = text;
		Color foreColor = Color.White;
		bool flag = false;
		int num = 0;
		NpcGenEntry[] gens = NPCGen.AIGens[GroupIndex].Gens;
		if (0 < (nint)gens.LongLength)
		{
			do
			{
				int dwID = gens[num].dwID;
				int num2 = dwID;
				global::RSGlobal.RSGlobal.AppendStringValue(&text2, num2.ToString());
				ITEMINFO itemInfoByID = eLC.GetItemInfoByID(MobsList, dwID);
				if (itemInfoByID == null)
				{
					itemInfoByID = eLC.GetItemInfoByID(NPCsList, dwID);
					flag = true;
					if (itemInfoByID == null)
					{
						if (dwID != 0)
						{
							string value = TextStorage.TEXTS._GetText(151, 0, null);
							global::RSGlobal.RSGlobal.AppendStringValue(&text3, value);
							foreColor = Color.Red;
						}
						else
						{
							string value2 = TextStorage.TEXTS._GetText(151, 1, null);
							global::RSGlobal.RSGlobal.AppendStringValue(&text3, value2);
						}
						goto IL_0155;
					}
				}
				global::RSGlobal.RSGlobal.AppendStringValue(&text3, itemInfoByID.name);
				foreColor = itemInfoByID.color;
				if (!flag)
				{
					eLC.GetPowerLVL(itemInfoByID.pos);
				}
				NPCGen.AIGens[GroupIndex].Gens[num].ItemPos = itemInfoByID.pos;
				goto IL_0155;
				IL_0155:
				num++;
				gens = NPCGen.AIGens[GroupIndex].Gens;
			}
			while (num < (nint)gens.LongLength);
		}
		if (text2 == "")
		{
			text2 = TextStorage.TEXTS._GetText(151, 1, null);
			text3 = TextStorage.TEXTS._GetText(151, 1, null);
		}
		int num3 = NPCGen.AIGens[GroupIndex].Gens.Length;
		string text5;
		if (num3 > 1)
		{
			string text4 = ")";
			text5 = string.Concat("(" + num3, text4);
		}
		else
		{
			text5 = "";
		}
		if (IsCreateRow)
		{
			Rows[GroupIndex] = new DataGridViewRow();
			Rows[GroupIndex].Resizable = DataGridViewTriState.False;
			string[] array = new string[3];
			string text6 = GroupIndex + 1 + text5;
			array[0] = text6;
			array[1] = text2;
			array[2] = text3;
			DataGridViewRow obj = Rows[GroupIndex];
			DataGridView dataGridView = dgwGroups;
			object[] values = array;
			obj.CreateCells(dataGridView, values);
			Rows[GroupIndex].Cells[1].Style.ForeColor = foreColor;
			Rows[GroupIndex].Cells[2].Style.ForeColor = foreColor;
		}
		else
		{
			if (IsAddToDataGrid)
			{
				string[] array2 = new string[3]
				{
					(GroupIndex + 1).ToString(),
					text2,
					text3
				};
				DataGridViewRowCollection rows = dgwGroups.Rows;
				object[] values = array2;
				rows.Add(values);
			}
			else
			{
				dgwGroups[0, GroupIndex].Value = GroupIndex + 1 + text5;
				dgwGroups[1, GroupIndex].Value = text2;
				dgwGroups[2, GroupIndex].Value = text3;
			}
			dgwGroups[1, GroupIndex].Style.ForeColor = foreColor;
			dgwGroups[2, GroupIndex].Style.ForeColor = foreColor;
		}
		byte b = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteGroup.Enabled = b != 0;
		GC.KeepAlive(this);
	}

	private void AddNpcToList(int NpcIndex)
	{
		RefreshNpcInfo(NpcIndex, AddNewNPC: true);
	}

	private void RefreshNpcInfo(int NpcIndex, [MarshalAs(UnmanagedType.U1)] bool AddNewNPC)
	{
		int dwID = NPCGen.AIGens[SelectedGroup].Gens[NpcIndex].dwID;
		Color foreColor = default(Color);
		int mobsList = MobsList;
		eListCollection eListCollection2 = eLC;
		ITEMPOS iTEMPOS = null;
		int num = eListCollection2.FindItemIndexByID(mobsList, dwID);
		if (num > -1)
		{
			iTEMPOS = new ITEMPOS(mobsList, num);
		}
		ITEMPOS iTEMPOS2 = iTEMPOS;
		string text;
		if (iTEMPOS == null)
		{
			int nPCsList = NPCsList;
			eListCollection eListCollection3 = eLC;
			ITEMPOS iTEMPOS3 = null;
			int num2 = eListCollection3.FindItemIndexByID(nPCsList, dwID);
			if (num2 > -1)
			{
				iTEMPOS3 = new ITEMPOS(nPCsList, num2);
			}
			iTEMPOS2 = iTEMPOS3;
			if (iTEMPOS3 == null)
			{
				if (dwID != 0)
				{
					text = TextStorage.TEXTS._GetText(151, 0, null);
					foreColor = Color.Red;
				}
				else
				{
					text = TextStorage.TEXTS._GetText(151, 1, null);
				}
				goto IL_0124;
			}
		}
		text = eLC.GetParsedItemName(iTEMPOS2);
		foreColor = eLC.GetItemColor(iTEMPOS2.l, iTEMPOS2.e);
		goto IL_0124;
		IL_0124:
		if (AddNewNPC)
		{
			string[] array = new string[2];
			int num3 = dwID;
			array[0] = num3.ToString();
			array[1] = text;
			DataGridViewRowCollection rows = dgwNPCs.Rows;
			object[] values = array;
			rows.Add(values);
		}
		else
		{
			int num4 = dwID;
			dgwNPCs[0, NpcIndex].Value = num4.ToString();
			dgwNPCs[1, NpcIndex].Value = text;
		}
		dgwNPCs[1, NpcIndex].Style.ForeColor = foreColor;
		GC.KeepAlive(this);
	}

	private void SetBackColor(Control.ControlCollection Controls, Color color)
	{
		foreach (Control Control in Controls)
		{
			string text = "txtID";
			if (!(Control.Name == text))
			{
				string text2 = "System.Windows.Forms.NumericUpDown";
				if (Control.GetType().ToString() == text2)
				{
					Control.BackColor = color;
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwGroups_SelectionChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		byte b = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteGroup.Enabled = b != 0;
		byte b2 = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpGroupParams.Enabled = b2 != 0;
		byte b3 = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpMobsAndNpcs.Enabled = b3 != 0;
		if (dgwGroups.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		if (dgwGroups.SelectedRows.Count > 1)
		{
			Color white = Color.White;
			if (txtPosX.BackColor == white)
			{
				Color color = Color.FromArgb(220, 255, 255);
				SetBackColor(grpPosition.Controls, color);
				Color color2 = Color.FromArgb(220, 255, 255);
				SetBackColor(grpDirection.Controls, color2);
				Color color3 = Color.FromArgb(220, 255, 255);
				SetBackColor(grpExts.Controls, color3);
				Color color4 = Color.FromArgb(220, 255, 255);
				SetBackColor(grpParametrs.Controls, color4);
				cmdAddNPC.Enabled = false;
				cmdDeleteNPC.Enabled = false;
				grpAttaches.Enabled = false;
			}
			GC.KeepAlive(this);
			return;
		}
		Color white2 = Color.White;
		if (txtPosX.BackColor != white2)
		{
			Color white3 = Color.White;
			SetBackColor(grpPosition.Controls, white3);
			Color white4 = Color.White;
			SetBackColor(grpDirection.Controls, white4);
			Color white5 = Color.White;
			SetBackColor(grpExts.Controls, white5);
			Color white6 = Color.White;
			SetBackColor(grpParametrs.Controls, white6);
			cmdAddNPC.Enabled = true;
			cmdDeleteNPC.Enabled = true;
			grpAttaches.Enabled = true;
		}
		SelectedGroup = dgwGroups.SelectedRows[0].Index;
		dgwNPCs.Rows.Clear();
		int num = 0;
		if (0 < (nint)NPCGen.AIGens[SelectedGroup].Gens.LongLength)
		{
			do
			{
				AddNpcToList(num);
				num++;
			}
			while (num < (nint)NPCGen.AIGens[SelectedGroup].Gens.LongLength);
		}
		DontChange = true;
		decimal value = NPCGen.AIGens[SelectedGroup].iType;
		txtType.Value = value;
		decimal value2 = (decimal)NPCGen.AIGens[SelectedGroup].vPos[0];
		txtPosX.Value = value2;
		decimal value3 = (decimal)NPCGen.AIGens[SelectedGroup].vPos[1];
		txtPosY.Value = value3;
		decimal value4 = (decimal)NPCGen.AIGens[SelectedGroup].vPos[2];
		txtPosZ.Value = value4;
		decimal value5 = (decimal)NPCGen.AIGens[SelectedGroup].vDir[0];
		txtDirX.Value = value5;
		decimal value6 = (decimal)NPCGen.AIGens[SelectedGroup].vDir[1];
		txtDirY.Value = value6;
		decimal value7 = (decimal)NPCGen.AIGens[SelectedGroup].vDir[2];
		txtDirZ.Value = value7;
		decimal value8 = (decimal)NPCGen.AIGens[SelectedGroup].vExts[0];
		txtExtsX.Value = value8;
		decimal value9 = (decimal)NPCGen.AIGens[SelectedGroup].vExts[1];
		txtExtsY.Value = value9;
		decimal value10 = (decimal)NPCGen.AIGens[SelectedGroup].vExts[2];
		txtExtsZ.Value = value10;
		int iNPCType = NPCGen.AIGens[SelectedGroup].iNPCType;
		if (iNPCType <= cmbType.Items.Count)
		{
			cmbType.SelectedIndex = iNPCType;
		}
		int iGroupType = NPCGen.AIGens[SelectedGroup].iGroupType;
		if (iGroupType <= cmbGroupType.Items.Count)
		{
			cmbGroupType.SelectedIndex = iGroupType;
		}
		byte b4 = ((NPCGen.AIGens[SelectedGroup].bInitGen == 1) ? ((byte)1) : ((byte)0));
		chkInitGen.Checked = b4 != 0;
		byte b5 = ((NPCGen.AIGens[SelectedGroup].bAutoRevive == 1) ? ((byte)1) : ((byte)0));
		chkAutoRevive.Checked = b5 != 0;
		byte b6 = ((NPCGen.AIGens[SelectedGroup].bValidOnce == 1) ? ((byte)1) : ((byte)0));
		chkValidOnce.Checked = b6 != 0;
		decimal value11 = NPCGen.AIGens[SelectedGroup].dwGenID;
		txtGenID.Value = value11;
		decimal value12 = NPCGen.AIGens[SelectedGroup].idCtrl;
		txtidCtrl.Value = value12;
		decimal value13 = NPCGen.AIGens[SelectedGroup].iLifeTime;
		txtLifeTime.Value = value13;
		decimal value14 = NPCGen.AIGens[SelectedGroup].iMaxNum;
		txtMaxNum.Value = value14;
		decimal value15 = NPCGen.AIGens[SelectedGroup].dwExportID;
		txtExportID.Value = value15;
		decimal value16 = NPCGen.AIGens[SelectedGroup].idBufRegion;
		txtidBufRegion.Value = value16;
		DontChange = false;
		dgwAttaches.Rows.Clear();
		int num2 = 0;
		if (0 < (nint)NPCGen.AIGens[SelectedGroup].Attach.LongLength)
		{
			do
			{
				string[] array = new string[1];
				int num3 = NPCGen.AIGens[SelectedGroup].Attach[num2];
				array[0] = num3.ToString();
				DataGridViewRowCollection rows = dgwAttaches.Rows;
				object[] values = array;
				rows.Add(values);
				num2++;
			}
			while (num2 < (nint)NPCGen.AIGens[SelectedGroup].Attach.LongLength);
		}
		byte b7 = ((dgwAttaches.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteAttach.Enabled = b7 != 0;
		byte b8 = ((dgwNPCs.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpNpcName.Enabled = b8 != 0;
		byte b9 = ((dgwNPCs.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteNPC.Enabled = b9 != 0;
		GC.KeepAlive(this);
	}

	private void dgwNPCs_SelectionChanged(object sender, EventArgs e)
	{
		if (dgwNPCs.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		if (dgwNPCs.SelectedRows.Count > 1)
		{
			Color white = Color.White;
			if (txtNum.BackColor == white)
			{
				Color color = Color.FromArgb(220, 255, 255);
				SetBackColor(grpNpcName.Controls, color);
			}
			GC.KeepAlive(this);
			return;
		}
		Color white2 = Color.White;
		if (txtNum.BackColor != white2)
		{
			Color white3 = Color.White;
			SetBackColor(grpNpcName.Controls, white3);
		}
		SelectedNPC = dgwNPCs.SelectedRows[0].Index;
		RefreshName();
		DontChange = true;
		decimal value = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwID;
		txtID.Value = value;
		decimal value2 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwNum;
		txtNum.Value = value2;
		decimal value3 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwRefresh;
		txtRefresh.Value = value3;
		decimal value4 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwDiedTimes;
		txtDiedTimes.Value = value4;
		decimal value5 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwAggressive;
		txtAggressive.Value = value5;
		decimal value6 = (decimal)NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].fOffsetWater;
		txtOffsetWater.Value = value6;
		decimal value7 = (decimal)NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].fOffsetTrn;
		txtOffsetTrn.Value = value7;
		decimal value8 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwFaction;
		txtFaction.Value = value8;
		decimal value9 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwFacHelper;
		txtFacHelper.Value = value9;
		decimal value10 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwFacAccept;
		txtFacAccept.Value = value10;
		byte b = ((NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].bNeedHelp == 1) ? ((byte)1) : ((byte)0));
		chkNeedHelp.Checked = b != 0;
		byte b2 = ((NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].bDefFaction == 1) ? ((byte)1) : ((byte)0));
		chkDefFaction.Checked = b2 != 0;
		byte b3 = ((NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].bDefFacHelper == 1) ? ((byte)1) : ((byte)0));
		chkDefFacHelper.Checked = b3 != 0;
		byte b4 = ((NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].bDefFacAccept == 1) ? ((byte)1) : ((byte)0));
		chkDefFacAccept.Checked = b4 != 0;
		decimal value11 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].iPathID;
		txtPathID.Value = value11;
		decimal value12 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].iLoopType;
		txtLoopType.Value = value12;
		decimal value13 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].iSpeedFlag;
		txtSpeedFlag.Value = value13;
		decimal value14 = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].iDeadTime;
		txtDeadTime.Value = value14;
		DontChange = false;
	}

	private void txtPosX_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtPosX.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vPos[0] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtPosY_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtPosY.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vPos[1] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtPosZ_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtPosZ.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vPos[2] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtDirX_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtDirX.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vDir[0] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtDirY_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtDirY.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vDir[1] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtDirZ_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtDirZ.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vDir[2] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtExtsX_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtExtsX.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vExts[0] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtExtsY_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtExtsY.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vExts[1] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtExtsZ_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtExtsZ.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].vExts[2] = (float)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtType_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtType.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].iType = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtGenID_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtGenID.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].dwGenID = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtidCtrl_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtidCtrl.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].idCtrl = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtLifeTime_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtLifeTime.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].iLifeTime = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtMaxNum_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtMaxNum.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].iMaxNum = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtExportID_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtExportID.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].dwExportID = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtidBufRegion_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				decimal value = txtidBufRegion.Value;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].idBufRegion = (int)value;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkInitGen_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int num2 = (chkInitGen.Checked ? 1 : 0);
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].bInitGen = (byte)num2;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkAutoRevive_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int num2 = (chkAutoRevive.Checked ? 1 : 0);
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].bAutoRevive = (byte)num2;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkValidOnce_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int num2 = (chkValidOnce.Checked ? 1 : 0);
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].bValidOnce = (byte)num2;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtID_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtID.Value;
							NPCGen.AIGens[index].Gens[index2].dwID = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
		if (!DontChange)
		{
			RefreshName();
			RefreshNPCs();
			RefreshGroups();
		}
	}

	private void txtNum_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtNum.Value;
							NPCGen.AIGens[index].Gens[index2].dwNum = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtRefresh_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtRefresh.Value;
							NPCGen.AIGens[index].Gens[index2].dwRefresh = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtDiedTimes_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtDiedTimes.Value;
							NPCGen.AIGens[index].Gens[index2].dwDiedTimes = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtAggressive_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtAggressive.Value;
							NPCGen.AIGens[index].Gens[index2].dwAggressive = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtOffsetWater_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtOffsetWater.Value;
							NPCGen.AIGens[index].Gens[index2].fOffsetWater = (float)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtOffsetTrn_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtOffsetTrn.Value;
							NPCGen.AIGens[index].Gens[index2].fOffsetTrn = (float)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtPathID_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtPathID.Value;
							NPCGen.AIGens[index].Gens[index2].iPathID = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtLoopType_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtLoopType.Value;
							NPCGen.AIGens[index].Gens[index2].iLoopType = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtSpeedFlag_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtSpeedFlag.Value;
							NPCGen.AIGens[index].Gens[index2].iSpeedFlag = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtDeadTime_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtDeadTime.Value;
							NPCGen.AIGens[index].Gens[index2].iDeadTime = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtFaction_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtFaction.Value;
							NPCGen.AIGens[index].Gens[index2].dwFaction = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtFacHelper_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtFacHelper.Value;
							NPCGen.AIGens[index].Gens[index2].dwFacHelper = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void txtFacAccept_ValueChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							decimal value = txtFacAccept.Value;
							NPCGen.AIGens[index].Gens[index2].dwFacAccept = (int)value;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkDefFaction_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							int num3 = (chkDefFaction.Checked ? 1 : 0);
							NPCGen.AIGens[index].Gens[index2].bDefFaction = (byte)num3;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkDefFacHelper_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							int num3 = (chkDefFacHelper.Checked ? 1 : 0);
							NPCGen.AIGens[index].Gens[index2].bDefFacHelper = (byte)num3;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkDefFacAccept_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							int num3 = (chkDefFacAccept.Checked ? 1 : 0);
							NPCGen.AIGens[index].Gens[index2].bDefFacAccept = (byte)num3;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void chkNeedHelp_CheckedChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int index = dgwGroups.SelectedRows[num].Index;
				int num2 = 0;
				if (0 < dgwNPCs.SelectedRows.Count)
				{
					do
					{
						int index2 = dgwNPCs.SelectedRows[num2].Index;
						if (index2 < (nint)NPCGen.AIGens[index].Gens.LongLength)
						{
							int num3 = (chkNeedHelp.Checked ? 1 : 0);
							NPCGen.AIGens[index].Gens[index2].bNeedHelp = (byte)num3;
						}
						num2++;
					}
					while (num2 < dgwNPCs.SelectedRows.Count);
				}
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void RefreshNPCs()
	{
		int num = 0;
		if (0 < dgwNPCs.SelectedRows.Count)
		{
			do
			{
				RefreshNpcInfo(dgwNPCs.SelectedRows[num].Index, AddNewNPC: false);
				num++;
			}
			while (num < dgwNPCs.SelectedRows.Count);
		}
		GC.KeepAlive(this);
	}

	private void RefreshGroups()
	{
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				RefreshGroup(dgwGroups.SelectedRows[num].Index, IsCreateRow: false, IsAddToDataGrid: false);
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		GC.KeepAlive(this);
	}

	private void RefreshName()
	{
		int[] lists = new int[2] { MobsList, NPCsList };
		ITEMPOS iTEMPOS = eLC.FindItemPos(lists, NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwID);
		if (iTEMPOS != null)
		{
			grpNpcName.Text = eLC.GetParsedItemName(iTEMPOS);
		}
		else if (NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].dwID != 0)
		{
			string text = TextStorage.TEXTS._GetText(151, 0, null);
			grpNpcName.Text = text;
		}
		else
		{
			string text2 = TextStorage.TEXTS._GetText(151, 1, null);
			grpNpcName.Text = text2;
		}
		GC.KeepAlive(this);
	}

	private void cmdAddNPC_Click(object sender, EventArgs e)
	{
		AddNPC();
	}

	private void cmdDeleteNPC_Click(object sender, EventArgs e)
	{
		DeleteNPC();
	}

	private void AddNPC()
	{
		if (dgwGroups.SelectedRows.Count > 1)
		{
			TextStorage.TEXTS.ShowMessage(152, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			GC.KeepAlive(this);
			return;
		}
		int count = dgwNPCs.SelectedRows.Count;
		if (count > 0)
		{
			int[] array = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					array[num] = dgwNPCs.SelectedRows[num].Index;
					num++;
				}
				while (num < count);
			}
			Array.Sort(array);
			int num2 = 0;
			if (0 < count)
			{
				do
				{
					NPCGen.AIGens[SelectedGroup].AddGen(array[num2]);
					AddNpcToList((int)((nint)NPCGen.AIGens[SelectedGroup].Gens.LongLength - 1));
					num2++;
				}
				while (num2 < count);
			}
			dgwNPCs.ClearSelection();
			int rowIndex = dgwNPCs.RowCount - 1;
			dgwNPCs.CurrentCell = dgwNPCs[1, rowIndex];
			int num3 = dgwNPCs.RowCount - count;
			if (num3 < dgwNPCs.RowCount)
			{
				do
				{
					dgwNPCs.Rows[num3].Selected = true;
					num3++;
				}
				while (num3 < dgwNPCs.RowCount);
			}
		}
		else
		{
			NPCGen.AIGens[SelectedGroup].AddGen();
			AddNpcToList(0);
			dgwNPCs.ClearSelection();
			dgwNPCs.CurrentCell = dgwNPCs[1, 0];
			dgwNPCs.Rows[0].Selected = true;
		}
		byte b = ((dgwNPCs.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpNpcName.Enabled = b != 0;
		byte b2 = ((dgwNPCs.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteNPC.Enabled = b2 != 0;
		RefreshGroups();
		FileChanged();
	}

	private void DeleteNPC()
	{
		if (dgwGroups.SelectedRows.Count > 1)
		{
			TextStorage.TEXTS.ShowMessage(153, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			GC.KeepAlive(this);
			return;
		}
		int count = dgwNPCs.SelectedRows.Count;
		if (count > 0)
		{
			int[] array = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					array[num] = dgwNPCs.SelectedRows[num].Index;
					num++;
				}
				while (num < count);
			}
			Array.Sort(array);
			int num2 = count - 1;
			if (num2 >= 0)
			{
				do
				{
					int index = array[num2];
					dgwNPCs.Rows.RemoveAt(index);
					NPCGen.AIGens[SelectedGroup].DeleteGen(array[num2]);
					num2--;
				}
				while (num2 >= 0);
			}
		}
		byte b = ((dgwNPCs.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpNpcName.Enabled = b != 0;
		byte b2 = ((dgwNPCs.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteNPC.Enabled = b2 != 0;
		RefreshGroups();
		dgwNPCs_SelectionChanged(null, null);
		FileChanged();
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int selectedIndex = cmbType.SelectedIndex;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].iNPCType = selectedIndex;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void cmbGroupType_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DontChange)
		{
			return;
		}
		int num = 0;
		if (0 < dgwGroups.SelectedRows.Count)
		{
			do
			{
				int selectedIndex = cmbGroupType.SelectedIndex;
				NPCGen.AIGens[dgwGroups.SelectedRows[num].Index].iGroupType = selectedIndex;
				num++;
			}
			while (num < dgwGroups.SelectedRows.Count);
		}
		FileChanged();
	}

	private void cmdAddGroup_Click(object sender, EventArgs e)
	{
		AddGroup();
	}

	private void AddGroup()
	{
		int count = dgwGroups.SelectedRows.Count;
		if (count > 0)
		{
			int[] array = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					array[num] = dgwGroups.SelectedRows[num].Index;
					num++;
				}
				while (num < count);
			}
			Array.Sort(array);
			int num2 = 0;
			if (0 < count)
			{
				do
				{
					NPCGen.AddAIGen(array[num2]);
					AddGroupToList((int)((nint)NPCGen.AIGens.LongLength - 1));
					num2++;
				}
				while (num2 < count);
			}
			DontChange = true;
			dgwGroups.ClearSelection();
			DontChange = false;
			int rowIndex = dgwGroups.RowCount - 1;
			dgwGroups.CurrentCell = dgwGroups[1, rowIndex];
			int num3 = dgwGroups.RowCount - count;
			if (num3 < dgwGroups.RowCount)
			{
				do
				{
					dgwGroups.Rows[num3].Selected = true;
					num3++;
				}
				while (num3 < dgwGroups.RowCount);
			}
		}
		else
		{
			NPCGen.AddAIGen();
			AddGroupToList(0);
			DontChange = true;
			dgwGroups.ClearSelection();
			DontChange = false;
			dgwGroups.CurrentCell = dgwGroups[1, 0];
			dgwGroups.Rows[0].Selected = true;
		}
		byte b = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteGroup.Enabled = b != 0;
		byte b2 = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpGroupParams.Enabled = b2 != 0;
		byte b3 = ((dgwGroups.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		grpMobsAndNpcs.Enabled = b3 != 0;
		FileChanged();
	}

	private void cmdDeleteGroup_Click(object sender, EventArgs e)
	{
		DeleteGroup();
	}

	private void DeleteGroup()
	{
		int count = dgwGroups.SelectedRows.Count;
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
				array[num] = dgwGroups.SelectedRows[num].Index;
				num++;
			}
			while (num < count);
		}
		Array.Sort(array);
		int num2 = count - 1;
		if (num2 >= 0)
		{
			do
			{
				int index = array[num2];
				dgwGroups.Rows.RemoveAt(index);
				NPCGen.DeleteAIGen(array[num2]);
				num2--;
			}
			while (num2 >= 0);
		}
		int num3 = array[0];
		if (num3 < (nint)NPCGen.AIGens.LongLength)
		{
			do
			{
				RefreshGroup(num3, IsCreateRow: false, IsAddToDataGrid: false);
				num3++;
			}
			while (num3 < (nint)NPCGen.AIGens.LongLength);
		}
		dgwGroups_SelectionChanged(null, null);
		FileChanged();
	}

	private void txtID_DoubleClick(object sender, EventArgs e)
	{
		ItemsWindow1.newlistsindices = RAE.RSGlobal.iarr(MobsList, NPCsList);
		ITEMPOS itemPos = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].ItemPos;
		if (itemPos != null)
		{
			ItemsWindow1.newitemlist = itemPos.l;
			ItemsWindow1.newitemindex = NPCGen.AIGens[SelectedGroup].Gens[SelectedNPC].ItemPos.e;
		}
		ItemsWindow1.bMultiSelect = false;
		CStorage.ResetBuffer();
		ItemsWindow1.ShowDialog(this);
		if (CommonStorage.sData != null)
		{
			txtID.Text = CommonStorage.sData;
		}
		GC.KeepAlive(this);
	}

	private void cmdDeleteAttach_Click(object sender, EventArgs e)
	{
		int[] attach = global::RSGlobal.RSGlobal.RemoveArrayElement(NPCGen.AIGens[SelectedGroup].Attach, dgwAttaches.SelectedRows[0].Index);
		NPCGen.AIGens[SelectedGroup].Attach = attach;
		NpcsArea npcsArea = NPCGen.AIGens[SelectedGroup];
		npcsArea.iAttachNum = npcsArea.Attach.Length;
		DataGridView dataGridView = dgwAttaches;
		dgwAttaches.Rows.RemoveAt(dataGridView.SelectedRows[0].Index);
		if (dgwAttaches.SelectedRows.Count == 0 && dgwAttaches.RowCount > 0)
		{
			int index = dgwAttaches.RowCount - 1;
			dgwAttaches.Rows[index].Selected = true;
		}
		byte b = ((dgwAttaches.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteAttach.Enabled = b != 0;
		FileChanged();
	}

	private void cmdAddAttach_Click(object sender, EventArgs e)
	{
		NpcsArea npcsArea = NPCGen.AIGens[SelectedGroup];
		Array.Resize(ref npcsArea.Attach, (int)((nint)npcsArea.Attach.LongLength + 1));
		NpcsArea npcsArea2 = NPCGen.AIGens[SelectedGroup];
		npcsArea2.iAttachNum = npcsArea2.Attach.Length;
		string[] array = new string[1] { "0" };
		DataGridViewRowCollection rows = dgwAttaches.Rows;
		object[] values = array;
		rows.Add(values);
		byte b = ((dgwAttaches.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteAttach.Enabled = b != 0;
		int index = (int)((nint)NPCGen.AIGens[SelectedGroup].Attach.LongLength - 1);
		dgwAttaches.Rows[index].Selected = true;
		FileChanged();
	}

	private void dgwAttaches_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		if (rowIndex < 0)
		{
			GC.KeepAlive(this);
			return;
		}
		string text = (string)dgwAttaches[0, rowIndex].Value;
		if (global::RSGlobal.RSGlobal.IsUIntFast(text))
		{
			NPCGen.AIGens[SelectedGroup].Attach[rowIndex] = Convert.ToInt32(text);
		}
		else
		{
			int num = NPCGen.AIGens[SelectedGroup].Attach[rowIndex];
			dgwAttaches[0, rowIndex].Value = num.ToString();
		}
		FileChanged();
	}

	private void Save()
	{
		Cursor = Cursors.WaitCursor;
		NPCGen.Save();
		IsFileChanged = false;
		cmdSave.Enabled = false;
		Cursor = Cursors.Default;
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
		cmdSave.Enabled = true;
		IsFileChanged = true;
	}

	private void cmdDefault_Click(object sender, EventArgs e)
	{
		dgwGroups.Focus();
		GC.KeepAlive(this);
	}

	private void cmdOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void Open()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "File |*npcgen*.data|data files (*.data)|*.data|All files (*.*)|*.*";
		openFileDialog.FileName = "npcgen.data";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtNPCGenFN.Text = openFileDialog.FileName;
			NPCGen.Load(openFileDialog.FileName);
			Tabs.Enabled = NPCGen.FileLoaded;
			LoadFile();
			string settingName = "LastNPCGenFN";
			string section = "NPCGenEditor";
			CommonStorage.Profile.SaveSetting(section, settingName, openFileDialog.FileName);
		}
		GC.KeepAlive(this);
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
		string text = TextStorage.TEXTS._GetText(1, 0, null);
		if (txtSearch.Text == text)
		{
			GC.KeepAlive(this);
			return;
		}
		base.AcceptButton = cmdSearch;
		if (txtSearch.TextLength < 3)
		{
			Color backColor = Color.FromArgb(220, 255, 255);
			txtSearch.BackColor = backColor;
		}
		if (txtSearch.TextLength > 3 || (global::RSGlobal.RSGlobal.IsUIntFast(txtSearch.Text) && txtSearch.TextLength > 2))
		{
			FindNPC(FromBegin: true);
		}
	}

	private void FindNPC([MarshalAs(UnmanagedType.U1)] bool FromBegin)
	{
		if (RAE.RSGlobal.antirecurse_FindNPC)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_FindNPC = true;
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
			int[] array = new int[dgwGroups.SelectedRows.Count];
			int num3 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					array[num3] = dgwGroups.SelectedRows[num3].Index;
					num3++;
				}
				while (num3 < (nint)array.LongLength);
			}
			Array.Sort(array);
			num2 = array[(nint)array.LongLength - 1] + 1;
		}
		int num4 = -1;
		int num5 = num2;
		if (num2 < (nint)NPCGen.AIGens.LongLength)
		{
			do
			{
				int num6 = 0;
				if (0 < (nint)NPCGen.AIGens[num5].Gens.LongLength)
				{
					do
					{
						if (!flag)
						{
							ITEMPOS itemPos = NPCGen.AIGens[num5].Gens[num6].ItemPos;
							if (itemPos != null && RAE.RSGlobal.ContainsIgnoreCase(eLC.GetParsedItemName(itemPos), text))
							{
								num4 = num5;
								break;
							}
						}
						else if (NPCGen.AIGens[num5].Gens[num6].dwID == num)
						{
							num4 = num5;
							break;
						}
						num6++;
					}
					while (num6 < (nint)NPCGen.AIGens[num5].Gens.LongLength);
				}
				if (num4 > -1)
				{
					break;
				}
				num5++;
			}
			while (num5 < (nint)NPCGen.AIGens.LongLength);
		}
		RAE.RSGlobal.antirecurse_FindNPC = false;
		if (num4 > -1)
		{
			DontChange = true;
			dgwGroups.ClearSelection();
			DontChange = false;
			dgwGroups.CurrentCell = dgwGroups[1, num4];
			dgwGroups.Rows[num4].Selected = true;
			Color backColor = Color.FromArgb(220, 255, 255);
			txtSearch.BackColor = backColor;
		}
		else if (!FromBegin)
		{
			FindNPC(FromBegin: true);
		}
		else
		{
			Color backColor2 = Color.FromArgb(255, 100, 100);
			txtSearch.BackColor = backColor2;
		}
		GC.KeepAlive(this);
	}

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		FindNPC(FromBegin: false);
	}

	private void NPCGenEditor_FormClosing(object sender, FormClosingEventArgs e)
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

	private void dgvTriggers_SelectionChanged(object sender, EventArgs e)
	{
		if (dgvTriggers.SelectedRows.Count > 0)
		{
			NPCCtrl selectedObject = NPCGen.Triggers[dgvTriggers.SelectedRows[0].Index];
			TriggerProperties.SelectedObject = selectedObject;
			TriggerProperties.ExpandAllGridItems();
			cmdDeleteTrigger.Enabled = true;
		}
		else
		{
			TriggerProperties.SelectedObject = null;
			cmdDeleteTrigger.Enabled = false;
		}
		GC.KeepAlive(this);
	}

	private void LoadTriggers()
	{
		dgvTriggers.Rows.Clear();
		NPCCtrl[] triggers = NPCGen.Triggers;
		if (triggers == null)
		{
			return;
		}
		DataGridViewRow[] array = new DataGridViewRow[(nint)triggers.LongLength];
		int num = 0;
		NPCCtrl[] array2 = triggers;
		if (0 < (nint)array2.LongLength)
		{
			do
			{
				NPCCtrl nPCCtrl = array2[num];
				DataGridViewRow dataGridViewRow = new DataGridViewRow();
				dataGridViewRow.Resizable = DataGridViewTriState.False;
				dataGridViewRow.CreateCells(dgvTriggers);
				dataGridViewRow.SetValues(num, nPCCtrl.id, nPCCtrl.Name);
				array[num] = dataGridViewRow;
				num++;
			}
			while (num < (nint)array2.LongLength);
		}
		dgvTriggers.Rows.AddRange(array);
		GC.KeepAlive(this);
	}

	private void TriggerProperties_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
	{
		string text = "id";
		if (!(e.ChangedItem.PropertyDescriptor.Name == text))
		{
			string text2 = "Name";
			if (!(e.ChangedItem.PropertyDescriptor.Name == text2))
			{
				goto IL_00df;
			}
		}
		if (dgvTriggers.SelectedRows.Count > 0)
		{
			int index = dgvTriggers.SelectedRows[0].Index;
			NPCCtrl nPCCtrl = NPCGen.Triggers[index];
			dgvTriggers[1, index].Value = nPCCtrl.id;
			NPCCtrl nPCCtrl2 = NPCGen.Triggers[index];
			dgvTriggers[2, index].Value = nPCCtrl2.Name;
		}
		goto IL_00df;
		IL_00df:
		FileChanged();
	}

	private void cmdAddTrigger_Click(object sender, EventArgs e)
	{
		int num = NPCGen.AddTrigger(dgvTriggers.SelectedRows[0].Index);
		object[] values = new object[3]
		{
			num,
			NPCGen.Triggers[num].id,
			NPCGen.Triggers[num].Name
		};
		dgvTriggers.Rows.Add(values);
		int rowIndex = dgvTriggers.Rows.Count - 1;
		dgvTriggers.CurrentCell = dgvTriggers[1, rowIndex];
		int index = dgvTriggers.Rows.Count - 1;
		dgvTriggers.Rows[index].Selected = true;
		FileChanged();
	}

	private void cmdDeleteTrigger_Click(object sender, EventArgs e)
	{
		int index = dgvTriggers.SelectedRows[0].Index;
		NPCGen.DeleteTrigger(index);
		dgvTriggers.Rows.RemoveAt(index);
		int num = index;
		if (index < (nint)NPCGen.Triggers.LongLength)
		{
			do
			{
				dgvTriggers[0, num].Value = num;
				num++;
			}
			while (num < (nint)NPCGen.Triggers.LongLength);
		}
		FileChanged();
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
