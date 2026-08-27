using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class PathEditor : Form
{
	public int currentID;

	public PATH_DATA PathData;

	public bool IsFileChanged;

	public bool DontChange;

	public CommonStorage CStorage;

	public bool FileLoaded;

	private ToolStripSeparator toolStripMenuItem2;

	private ToolStripMenuItem mnuExit;

	private TextBox txtFN;

	private Button cmdSave;

	private Button cmdOpen;

	private Label lblPath;

	private DataGridView dgwPaths;

	private Button cmdDelete;

	private Button cmdAdd;

	private Label lblTimeStamp;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewTextBoxColumn clmPath;

	private Button cmdClose;

	private DateTimePicker TimeStamp;

	private TextBox txtFind;

	private Button cmdFindNext;

	private Label lblSearch;

	private Button cmdImport;

	private Button cmdExport;

	private ContextMenuStrip contextMenuStrip_Items;

	private ToolStripMenuItem mnuAdd;

	private ToolStripMenuItem mnuDelete;

	private ToolStripSeparator toolStripMenuItem3;

	private ToolStripMenuItem mnuExport;

	private ToolStripMenuItem mnuAdvancedChanging;

	private ToolStripMenuItem mnuAdvancedChangingID;

	private GroupBox groupBox1;

	private MenuStrip menuStrip_mainMenu;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem mnuOpen;

	private ToolStripMenuItem mnuSave;

	private IContainer components;

	public PathEditor(CommonStorage CStorage)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			DontChange = false;
			IsFileChanged = false;
			FileLoaded = false;
			currentID = -1;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PathEditor));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		this.menuStrip_mainMenu = new System.Windows.Forms.MenuStrip();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
		this.txtFN = new System.Windows.Forms.TextBox();
		this.cmdSave = new System.Windows.Forms.Button();
		this.cmdOpen = new System.Windows.Forms.Button();
		this.lblPath = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.dgwPaths = new System.Windows.Forms.DataGridView();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip_Items = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuAdd = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAdvancedChanging = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuAdvancedChangingID = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
		this.cmdDelete = new System.Windows.Forms.Button();
		this.cmdAdd = new System.Windows.Forms.Button();
		this.lblTimeStamp = new System.Windows.Forms.Label();
		this.cmdClose = new System.Windows.Forms.Button();
		this.TimeStamp = new System.Windows.Forms.DateTimePicker();
		this.txtFind = new System.Windows.Forms.TextBox();
		this.cmdFindNext = new System.Windows.Forms.Button();
		this.lblSearch = new System.Windows.Forms.Label();
		this.cmdImport = new System.Windows.Forms.Button();
		this.cmdExport = new System.Windows.Forms.Button();
		this.menuStrip_mainMenu.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwPaths).BeginInit();
		this.contextMenuStrip_Items.SuspendLayout();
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
		this.txtFN.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white = System.Drawing.Color.White;
		this.txtFN.BackColor = white;
		System.Drawing.Point location2 = new System.Drawing.Point(72, 13);
		this.txtFN.Location = location2;
		this.txtFN.Name = "txtFN";
		this.txtFN.ReadOnly = true;
		System.Drawing.Size size7 = new System.Drawing.Size(381, 22);
		this.txtFN.Size = size7;
		this.txtFN.TabIndex = 36;
		this.txtFN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmdSave.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSave.Enabled = false;
		this.cmdSave.Image = GetResourceImageSafe(resources, "cmdSave.Image");
		System.Drawing.Point location3 = new System.Drawing.Point(564, 11);
		this.cmdSave.Location = location3;
		this.cmdSave.Name = "cmdSave";
		System.Drawing.Size size8 = new System.Drawing.Size(102, 25);
		this.cmdSave.Size = size8;
		this.cmdSave.TabIndex = 38;
		this.cmdSave.Text = "Save";
		this.cmdSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSave.UseVisualStyleBackColor = true;
		this.cmdSave.Click += new System.EventHandler(cmdSave_Click);
		this.cmdOpen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOpen.Image = GetResourceImageSafe(resources, "cmdOpen.Image");
		System.Drawing.Point location4 = new System.Drawing.Point(459, 11);
		this.cmdOpen.Location = location4;
		this.cmdOpen.Name = "cmdOpen";
		System.Drawing.Size size9 = new System.Drawing.Size(102, 25);
		this.cmdOpen.Size = size9;
		this.cmdOpen.TabIndex = 39;
		this.cmdOpen.Text = "Open";
		this.cmdOpen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOpen.UseVisualStyleBackColor = true;
		this.cmdOpen.Click += new System.EventHandler(cmdOpen_Click);
		this.lblPath.AutoSize = true;
		this.lblPath.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location5 = new System.Drawing.Point(38, 16);
		this.lblPath.Location = location5;
		this.lblPath.Name = "lblPath";
		System.Drawing.Size size10 = new System.Drawing.Size(28, 15);
		this.lblPath.Size = size10;
		this.lblPath.TabIndex = 72;
		this.lblPath.Text = "File:";
		this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Label value = this.lblPath;
		this.groupBox1.Controls.Add(value);
		System.Windows.Forms.Button value2 = this.cmdOpen;
		this.groupBox1.Controls.Add(value2);
		System.Windows.Forms.TextBox value3 = this.txtFN;
		this.groupBox1.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdSave;
		this.groupBox1.Controls.Add(value4);
		System.Drawing.Point location6 = new System.Drawing.Point(3, -3);
		this.groupBox1.Location = location6;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size11 = new System.Drawing.Size(670, 41);
		this.groupBox1.Size = size11;
		this.groupBox1.TabIndex = 80;
		this.groupBox1.TabStop = false;
		this.dgwPaths.AllowUserToAddRows = false;
		this.dgwPaths.AllowUserToDeleteRows = false;
		this.dgwPaths.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white2 = System.Drawing.Color.White;
		this.dgwPaths.BackgroundColor = white2;
		this.dgwPaths.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgwPaths.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwPaths.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwPaths.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[2] { this.clmID, this.clmPath };
		this.dgwPaths.Columns.AddRange(dataGridViewColumns);
		this.dgwPaths.ContextMenuStrip = this.contextMenuStrip_Items;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color white3 = System.Drawing.Color.White;
		dataGridViewCellStyle.BackColor = white3;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black = System.Drawing.Color.Black;
		dataGridViewCellStyle.ForeColor = black;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color white4 = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionForeColor = white4;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwPaths.DefaultCellStyle = dataGridViewCellStyle;
		this.dgwPaths.Enabled = false;
		System.Drawing.Color silver = System.Drawing.Color.Silver;
		this.dgwPaths.GridColor = silver;
		System.Drawing.Point location7 = new System.Drawing.Point(3, 97);
		this.dgwPaths.Location = location7;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwPaths.Margin = margin;
		this.dgwPaths.Name = "dgwPaths";
		this.dgwPaths.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.BackColor = control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.ForeColor = windowText;
		System.Drawing.Color highlight2 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionBackColor = highlight2;
		System.Drawing.Color highlightText = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.SelectionForeColor = highlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwPaths.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwPaths.RowHeadersVisible = false;
		this.dgwPaths.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwPaths.RowsDefaultCellStyle = dataGridViewCellStyle3;
		string familyName = "Segoe UI";
		this.dgwPaths.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwPaths.RowTemplate.Height = 20;
		this.dgwPaths.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwPaths.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwPaths.ShowCellToolTips = false;
		System.Drawing.Size size12 = new System.Drawing.Size(670, 426);
		this.dgwPaths.Size = size12;
		this.dgwPaths.TabIndex = 106;
		this.dgwPaths.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwPaths_CellDoubleClick);
		this.dgwPaths.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwPaths_CellValueChanged);
		this.dgwPaths.SelectionChanged += new System.EventHandler(dgwPaths_SelectionChanged);
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		System.Drawing.Color maroon = System.Drawing.Color.Maroon;
		dataGridViewCellStyle4.ForeColor = maroon;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmID.HeaderText = "ID";
		this.clmID.Name = "clmID";
		this.clmID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmID.Width = 70;
		this.clmPath.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		System.Drawing.Color black2 = System.Drawing.Color.Black;
		dataGridViewCellStyle5.ForeColor = black2;
		this.clmPath.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmPath.HeaderText = "Path";
		this.clmPath.Name = "clmPath";
		this.clmPath.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.contextMenuStrip_Items.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Windows.Forms.ToolStripItem[] toolStripItems3 = new System.Windows.Forms.ToolStripItem[6] { this.mnuAdd, this.mnuAdvancedChanging, this.mnuAdvancedChangingID, this.mnuDelete, this.toolStripMenuItem3, this.mnuExport };
		this.contextMenuStrip_Items.Items.AddRange(toolStripItems3);
		this.contextMenuStrip_Items.Name = "contextMenuStrip_Items";
		System.Drawing.Size size13 = new System.Drawing.Size(222, 120);
		this.contextMenuStrip_Items.Size = size13;
		this.mnuAdd.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.mnuAdd.Image = GetResourceImageSafe(resources, "mnuAdd.Image");
		this.mnuAdd.Name = "mnuAdd";
		this.mnuAdd.ShortcutKeys = System.Windows.Forms.Keys.N | System.Windows.Forms.Keys.Control;
		System.Drawing.Size size14 = new System.Drawing.Size(221, 22);
		this.mnuAdd.Size = size14;
		this.mnuAdd.Text = "Add";
		this.mnuAdd.Click += new System.EventHandler(mnuAdd_Click);
		this.mnuAdvancedChanging.Image = GetResourceImageSafe(resources, "mnuAdvancedChanging.Image");
		this.mnuAdvancedChanging.Name = "mnuAdvancedChanging";
		System.Drawing.Size size15 = new System.Drawing.Size(221, 22);
		this.mnuAdvancedChanging.Size = size15;
		this.mnuAdvancedChanging.Text = "Massive change of paths";
		this.mnuAdvancedChanging.Click += new System.EventHandler(mnuAdvancedChanging_Click);
		this.mnuAdvancedChangingID.Image = GetResourceImageSafe(resources, "mnuAdvancedChangingID.Image");
		this.mnuAdvancedChangingID.Name = "mnuAdvancedChangingID";
		System.Drawing.Size size16 = new System.Drawing.Size(221, 22);
		this.mnuAdvancedChangingID.Size = size16;
		this.mnuAdvancedChangingID.Text = "Massive change of ID";
		this.mnuAdvancedChangingID.Click += new System.EventHandler(mnuAdvancedChangingID_Click);
		this.mnuDelete.Enabled = false;
		this.mnuDelete.Image = GetResourceImageSafe(resources, "mnuDelete.Image");
		this.mnuDelete.Name = "mnuDelete";
		this.mnuDelete.ShortcutKeys = System.Windows.Forms.Keys.Delete;
		System.Drawing.Size size17 = new System.Drawing.Size(221, 22);
		this.mnuDelete.Size = size17;
		this.mnuDelete.Text = "Delete";
		this.mnuDelete.Click += new System.EventHandler(mnuDelete_Click);
		this.toolStripMenuItem3.Name = "toolStripMenuItem3";
		System.Drawing.Size size18 = new System.Drawing.Size(218, 6);
		this.toolStripMenuItem3.Size = size18;
		this.mnuExport.Enabled = false;
		this.mnuExport.Image = GetResourceImageSafe(resources, "mnuExport.Image");
		this.mnuExport.Name = "mnuExport";
		System.Drawing.Size size19 = new System.Drawing.Size(221, 22);
		this.mnuExport.Size = size19;
		this.mnuExport.Text = "Export";
		this.mnuExport.Click += new System.EventHandler(mnuExport_Click);
		this.cmdDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDelete.Enabled = false;
		this.cmdDelete.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cmdDelete.Image = GetResourceImageSafe(resources, "cmdDelete.Image");
		System.Drawing.Point location8 = new System.Drawing.Point(339, 526);
		this.cmdDelete.Location = location8;
		this.cmdDelete.Name = "cmdDelete";
		System.Drawing.Size size20 = new System.Drawing.Size(334, 25);
		this.cmdDelete.Size = size20;
		this.cmdDelete.TabIndex = 108;
		this.cmdDelete.Text = "Delete";
		this.cmdDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDelete.UseVisualStyleBackColor = true;
		this.cmdDelete.Click += new System.EventHandler(cmdDelete_Click);
		this.cmdAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAdd.Enabled = false;
		this.cmdAdd.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cmdAdd.Image = GetResourceImageSafe(resources, "cmdAdd.Image");
		System.Drawing.Point location9 = new System.Drawing.Point(3, 526);
		this.cmdAdd.Location = location9;
		this.cmdAdd.Name = "cmdAdd";
		System.Drawing.Size size21 = new System.Drawing.Size(334, 25);
		this.cmdAdd.Size = size21;
		this.cmdAdd.TabIndex = 107;
		this.cmdAdd.Text = "Add";
		this.cmdAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAdd.UseVisualStyleBackColor = true;
		this.cmdAdd.Click += new System.EventHandler(cmdAdd_Click);
		this.lblTimeStamp.AutoSize = true;
		this.lblTimeStamp.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location10 = new System.Drawing.Point(4, 43);
		this.lblTimeStamp.Location = location10;
		this.lblTimeStamp.Name = "lblTimeStamp";
		System.Drawing.Size size22 = new System.Drawing.Size(71, 15);
		this.lblTimeStamp.Size = size22;
		this.lblTimeStamp.TabIndex = 110;
		this.lblTimeStamp.Text = "TimeStamp:";
		this.cmdClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdClose.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Underline);
		this.cmdClose.Image = GetResourceImageSafe(resources, "cmdClose.Image");
		System.Drawing.Point location11 = new System.Drawing.Point(3, 553);
		this.cmdClose.Location = location11;
		this.cmdClose.Name = "cmdClose";
		System.Drawing.Size size23 = new System.Drawing.Size(670, 37);
		this.cmdClose.Size = size23;
		this.cmdClose.TabIndex = 112;
		this.cmdClose.Text = "Close";
		this.cmdClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdClose.UseVisualStyleBackColor = true;
		this.cmdClose.Click += new System.EventHandler(cmdClose_Click);
		this.TimeStamp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TimeStamp.CalendarFont = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.TimeStamp.Font = new System.Drawing.Font("Segoe UI", 10f);
		System.Drawing.Point location12 = new System.Drawing.Point(75, 40);
		this.TimeStamp.Location = location12;
		System.DateTime maxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.TimeStamp.MaxDate = maxDate;
		System.DateTime minDate = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
		this.TimeStamp.MinDate = minDate;
		this.TimeStamp.Name = "TimeStamp";
		System.Drawing.Size size24 = new System.Drawing.Size(381, 25);
		this.TimeStamp.Size = size24;
		this.TimeStamp.TabIndex = 135;
		System.DateTime value5 = new System.DateTime(2014, 2, 13, 14, 32, 21, 0);
		this.TimeStamp.Value = value5;
		this.TimeStamp.ValueChanged += new System.EventHandler(TimeStamp_ValueChanged);
		this.txtFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white5 = System.Drawing.Color.White;
		this.txtFind.BackColor = white5;
		System.Drawing.Point location13 = new System.Drawing.Point(75, 70);
		this.txtFind.Location = location13;
		this.txtFind.Name = "txtFind";
		System.Drawing.Size size25 = new System.Drawing.Size(381, 22);
		this.txtFind.Size = size25;
		this.txtFind.TabIndex = 136;
		this.cmdFindNext.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdFindNext.Image = GetResourceImageSafe(resources, "cmdFindNext.Image");
		System.Drawing.Point location14 = new System.Drawing.Point(462, 68);
		this.cmdFindNext.Location = location14;
		this.cmdFindNext.Name = "cmdFindNext";
		System.Drawing.Size size26 = new System.Drawing.Size(211, 25);
		this.cmdFindNext.Size = size26;
		this.cmdFindNext.TabIndex = 137;
		this.cmdFindNext.Text = "Find next";
		this.cmdFindNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdFindNext.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdFindNext.UseVisualStyleBackColor = true;
		this.cmdFindNext.Click += new System.EventHandler(cmdFindNext_Click);
		this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location15 = new System.Drawing.Point(12, 72);
		this.lblSearch.Location = location15;
		this.lblSearch.Name = "lblSearch";
		System.Drawing.Size size27 = new System.Drawing.Size(60, 15);
		this.lblSearch.Size = size27;
		this.lblSearch.TabIndex = 138;
		this.lblSearch.Text = "Search:";
		this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdImport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdImport.Enabled = false;
		this.cmdImport.Image = GetResourceImageSafe(resources, "cmdImport.Image");
		System.Drawing.Point location16 = new System.Drawing.Point(462, 40);
		this.cmdImport.Location = location16;
		this.cmdImport.Name = "cmdImport";
		System.Drawing.Size size28 = new System.Drawing.Size(102, 25);
		this.cmdImport.Size = size28;
		this.cmdImport.TabIndex = 139;
		this.cmdImport.Text = "Import";
		this.cmdImport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdImport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdImport.UseVisualStyleBackColor = true;
		this.cmdImport.Click += new System.EventHandler(cmdImport_Click);
		this.cmdExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdExport.Enabled = false;
		this.cmdExport.Image = GetResourceImageSafe(resources, "cmdExport.Image");
		System.Drawing.Point location17 = new System.Drawing.Point(567, 39);
		this.cmdExport.Location = location17;
		this.cmdExport.Name = "cmdExport";
		System.Drawing.Size size29 = new System.Drawing.Size(102, 25);
		this.cmdExport.Size = size29;
		this.cmdExport.TabIndex = 140;
		this.cmdExport.Text = "Export";
		this.cmdExport.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdExport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdExport.UseVisualStyleBackColor = true;
		this.cmdExport.Click += new System.EventHandler(cmdExport_Click);
		base.AcceptButton = this.cmdClose;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		System.Drawing.Size clientSize = new System.Drawing.Size(675, 593);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value6 = this.cmdExport;
		base.Controls.Add(value6);
		System.Windows.Forms.Button value7 = this.cmdImport;
		base.Controls.Add(value7);
		System.Windows.Forms.Label value8 = this.lblSearch;
		base.Controls.Add(value8);
		System.Windows.Forms.Button value9 = this.cmdFindNext;
		base.Controls.Add(value9);
		System.Windows.Forms.TextBox value10 = this.txtFind;
		base.Controls.Add(value10);
		System.Windows.Forms.DateTimePicker timeStamp = this.TimeStamp;
		base.Controls.Add(timeStamp);
		System.Windows.Forms.Button value11 = this.cmdClose;
		base.Controls.Add(value11);
		System.Windows.Forms.DataGridView value12 = this.dgwPaths;
		base.Controls.Add(value12);
		System.Windows.Forms.Label value13 = this.lblTimeStamp;
		base.Controls.Add(value13);
		System.Windows.Forms.Button value14 = this.cmdDelete;
		base.Controls.Add(value14);
		System.Windows.Forms.Button value15 = this.cmdAdd;
		base.Controls.Add(value15);
		System.Windows.Forms.GroupBox value16 = this.groupBox1;
		base.Controls.Add(value16);
		System.Windows.Forms.MenuStrip value17 = this.menuStrip_mainMenu;
		base.Controls.Add(value17);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = GetResourceIconSafe(resources, "$this.Icon");
		base.MainMenuStrip = this.menuStrip_mainMenu;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin2;
		base.MaximizeBox = false;
		base.Name = "PathEditor";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Universal Data Editor:: Path";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(PathEditor_FormClosing);
		base.Load += new System.EventHandler(PathEditor_Load);
		base.Shown += new System.EventHandler(PathEditor_Shown);
		this.menuStrip_mainMenu.ResumeLayout(false);
		this.menuStrip_mainMenu.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwPaths).EndInit();
		this.contextMenuStrip_Items.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void mnuOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void LoadFileToUI()
	{
		FileLoaded = false;
		txtFN.Text = PathData.fn;
		cmdSave.Enabled = false;
		dgwPaths.Enabled = true;
		cmdAdd.Enabled = true;
		cmdImport.Enabled = true;
		contextMenuStrip_Items.Enabled = true;
		DontChange = true;
		DateTime value = RAE.RSGlobal.Timestamp2DateTime(PathData.TimeStamp);
		TimeStamp.Value = value;
		dgwPaths.Rows.Clear();
		DataGridViewRow[] array = new DataGridViewRow[PathData.Paths.Count];
		int num = 0;
		foreach (KeyValuePair<uint, string> path in PathData.Paths)
		{
			ValueType valueType = path;
			DataGridViewRow dataGridViewRow = new DataGridViewRow();
			dataGridViewRow.Resizable = DataGridViewTriState.False;
			dataGridViewRow.CreateCells(dgwPaths);
			uint key = ((KeyValuePair<uint, string>)(object)valueType).Key;
			dataGridViewRow.Cells[0].Value = key.ToString();
			dataGridViewRow.Cells[1].Value = ((KeyValuePair<uint, string>)(object)valueType).Value;
			dataGridViewRow.Tag = ((KeyValuePair<uint, string>)(object)valueType).Key;
			array[num] = dataGridViewRow;
			num++;
		}
		dgwPaths.Rows.AddRange(array);
		DontChange = false;
		FileLoaded = true;
	}

	private void Save()
	{
		PathData.Save();
		IsFileChanged = false;
		cmdSave.Enabled = false;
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
		PathData.FileChanged = true;
	}

	private void cmdOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void Open()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "File path.data or dynamicobjects.data|*path*.data;*dynamicobjects*.data|data files (*.data)|*.data|All files (*.*)|*.*";
		if (CommonStorage.Params.Game == GAMES.PW)
		{
			openFileDialog.FileName = "dynamicobjects.data";
		}
		else
		{
			openFileDialog.FileName = "path.data";
		}
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			try
			{
				PATH_DATA pathData = new PATH_DATA(openFileDialog.FileName);
				PathData = pathData;
			}
			catch (Exception)
			{
			}
			LoadFileToUI();
			CommonStorage.Params.PathDataPath = openFileDialog.FileName;
			object fileName = openFileDialog.FileName;
			string settingName = "PathDataPath";
			SettingsClass profile = CommonStorage.Profile;
			profile.SaveSetting(profile.DefaultSection, settingName, fileName);
		}
		GC.KeepAlive(this);
	}

	private void cmdAdd_Click(object sender, EventArgs e)
	{
		AddPath();
	}

	private void cmdDelete_Click(object sender, EventArgs e)
	{
		DeletePath();
	}

	private void dgwPaths_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		if (rowIndex < 0)
		{
			GC.KeepAlive(this);
			return;
		}
		string text = dgwPaths[columnIndex, rowIndex].Value.ToString();
		if (columnIndex == 0)
		{
			uint num = (uint)dgwPaths.Rows[rowIndex].Tag;
			if (!global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				uint num2 = num;
				dgwPaths[0, rowIndex].Value = num2.ToString();
				GC.KeepAlive(this);
				return;
			}
			uint num3 = Convert.ToUInt32(text);
			if (PathData.Paths.ContainsKey(num3))
			{
				uint num4 = num;
				dgwPaths[0, rowIndex].Value = num4.ToString();
				GC.KeepAlive(this);
				return;
			}
			string value = PathData.Paths[num];
			PathData.Paths.Remove(num);
			PathData.Paths.Add(num3, value);
			dgwPaths.Rows[rowIndex].Tag = num3;
		}
		else
		{
			uint key = Convert.ToUInt32(dgwPaths[0, rowIndex].Value.ToString());
			PathData.Paths[key] = text;
		}
		FileChanged();
	}

	private void PathEditor_Load(object sender, EventArgs e)
	{
		PATH_DATA pathData = PathData;
		if (pathData != null && pathData.Paths != null && !FileLoaded)
		{
			LoadFileToUI();
		}
	}

	public Enum ShowDialog(Form owner, uint id)
	{
		currentID = (int)id;
		return ShowDialog(owner);
	}

	private void PathEditor_Shown(object sender, EventArgs e)
	{
		PATH_DATA pathData = PathData;
		if (pathData != null && pathData.Paths != null)
		{
			if (currentID > -1)
			{
				string text = TextStorage.TEXTS._GetText(330, 0, null);
				cmdClose.Text = text;
				int num = 0;
				{
					foreach (KeyValuePair<uint, string> path in PathData.Paths)
					{
						object obj = path;
						int num2 = currentID;
						if (((KeyValuePair<uint, string>)obj).Key != (uint)num2)
						{
							num++;
							continue;
						}
						dgwPaths.CurrentCell = dgwPaths[0, num];
						dgwPaths.Rows[num].Selected = true;
						break;
					}
					return;
				}
			}
			string text2 = TextStorage.TEXTS._GetText(330, 1, null);
			cmdClose.Text = text2;
		}
		else
		{
			Open();
		}
	}

	private void cmdClose_Click(object sender, EventArgs e)
	{
		if (dgwPaths.SelectedRows.Count > 0)
		{
			CommonStorage.sData = Convert.ToUInt32(dgwPaths[0, dgwPaths.SelectedRows[0].Index].Value.ToString()).ToString();
		}
		Hide();
	}

	private void dgwPaths_SelectionChanged(object sender, EventArgs e)
	{
		byte b = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDelete.Enabled = b != 0;
		byte b2 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuDelete.Enabled = b2 != 0;
		byte b3 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdExport.Enabled = b3 != 0;
		byte b4 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuExport.Enabled = b4 != 0;
		GC.KeepAlive(this);
	}

	private void PathEditor_FormClosing(object sender, FormClosingEventArgs e)
	{
		Hide();
		e.Cancel = true;
		GC.KeepAlive(this);
	}

	private void dgwPaths_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void TimeStamp_ValueChanged(object sender, EventArgs e)
	{
		if (PathData != null && !DontChange)
		{
			DateTime value = TimeStamp.Value;
			PathData.TimeStamp = RAE.RSGlobal.DateTime2Timestamp(value);
			FileChanged();
		}
	}

	private void cmdFindNext_Click(object sender, EventArgs e)
	{
		int start_i = 0;
		if (dgwPaths.SelectedRows.Count > 0)
		{
			start_i = dgwPaths.SelectedRows[0].Index;
		}
		FindNext(start_i);
	}

	private void FindNext(int start_i)
	{
		bool flag = false;
		string text = txtFind.Text;
		int num = 0;
		if (global::RSGlobal.RSGlobal.IsUIntFast(text))
		{
			num = Convert.ToInt32(text);
			flag = true;
		}
		PATH_DATA pathData = PathData;
		if (pathData == null)
		{
			return;
		}
		IDictionary<uint, string> paths = pathData.Paths;
		if (paths == null)
		{
			return;
		}
		int num2 = 0;
		bool flag2 = false;
		foreach (KeyValuePair<uint, string> item in paths)
		{
			ValueType valueType = item;
			if (num2 <= start_i)
			{
				num2++;
				continue;
			}
			flag2 = ((!flag) ? RAE.RSGlobal.ContainsIgnoreCase(((KeyValuePair<uint, string>)(object)valueType).Value, text) : (((KeyValuePair<uint, string>)(object)valueType).Key == (uint)num));
			if (!flag2)
			{
				num2++;
				continue;
			}
			dgwPaths.CurrentCell = dgwPaths[0, num2];
			dgwPaths.Rows[num2].Selected = true;
			break;
		}
		if (!flag2 && start_i != -1)
		{
			FindNext(-1);
		}
	}

	private void cmdImport_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Path Data File (*path*.data)|*path*.data|Text File|*.txt|All files (*.*)|*.*";
		if (openFileDialog.ShowDialog(this) != DialogResult.OK || !File.Exists(openFileDialog.FileName))
		{
			return;
		}
		string text = ".txt";
		if (Path.GetExtension(openFileDialog.FileName) == text)
		{
			StreamReader streamReader = new StreamReader(openFileDialog.FileName);
			string text2 = streamReader.ReadLine();
			if (text2 != null)
			{
				do
				{
					PATH_DATA pathData = PathData;
					uint num = pathData.AddNew(pathData.GetUniqueID(), text2);
					object[] array = new object[2];
					uint num2 = num;
					array[0] = num2.ToString();
					array[1] = text2;
					dgwPaths.Rows.Add(array);
					int index = PathData.Paths.Count - 1;
					dgwPaths.Rows[index].Tag = num;
					text2 = streamReader.ReadLine();
				}
				while (text2 != null);
			}
		}
		else
		{
			string text3 = ".data";
			if (Path.GetExtension(openFileDialog.FileName) == text3)
			{
				foreach (KeyValuePair<uint, string> path in new PATH_DATA(openFileDialog.FileName).Paths)
				{
					ValueType valueType = path;
					uint key = ((KeyValuePair<uint, string>)(object)valueType).Key;
					string value = ((KeyValuePair<uint, string>)(object)valueType).Value;
					if (PathData.Paths.ContainsKey(key))
					{
						for (int i = 0; i < dgwPaths.RowCount; i++)
						{
							if ((uint)dgwPaths.Rows[i].Tag == key)
							{
								dgwPaths[1, i].Value = value;
								break;
							}
						}
					}
					else
					{
						PathData.AddNew(key, value);
						object[] array2 = new object[2];
						uint num3 = key;
						array2[0] = num3.ToString();
						array2[1] = value;
						dgwPaths.Rows.Add(array2);
						int index2 = PathData.Paths.Count - 1;
						dgwPaths.Rows[index2].Tag = key;
					}
				}
			}
		}
		int rowIndex = PathData.Paths.Count - 1;
		dgwPaths.CurrentCell = dgwPaths[0, rowIndex];
		int index3 = PathData.Paths.Count - 1;
		dgwPaths.Rows[index3].Selected = true;
		byte b = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDelete.Enabled = b != 0;
		byte b2 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuDelete.Enabled = b2 != 0;
		byte b3 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdExport.Enabled = b3 != 0;
		byte b4 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuExport.Enabled = b4 != 0;
		FileChanged();
	}

	private void mnuAdd_Click(object sender, EventArgs e)
	{
		AddPath();
	}

	private void mnuAdvancedChanging_Click(object sender, EventArgs e)
	{
		int count = dgwPaths.SelectedRows.Count;
		if (count > 0)
		{
			string[] array = new string[count];
			int[] array2 = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					array2[num] = dgwPaths.SelectedRows[num].Index;
					num++;
				}
				while (num < count);
			}
			Array.Sort(array2);
			int num2 = 0;
			if (0 < count)
			{
				do
				{
					int rowIndex = array2[num2];
					array[num2] = (string)dgwPaths[1, rowIndex].Value;
					num2++;
				}
				while (num2 < count);
			}
			CommonStorage.sarr1 = array;
			if (new ChangeValuesWindow(array[0], CStorage, IsFloat: false, IsInt: false).ShowDialog() == DialogResult.OK)
			{
				int num3 = 0;
				if (0 < count)
				{
					do
					{
						int rowIndex2 = array2[num3];
						string value = CommonStorage.sarr1[num3];
						dgwPaths[1, rowIndex2].Value = value;
						num3++;
					}
					while (num3 < count);
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void mnuDelete_Click(object sender, EventArgs e)
	{
		DeletePath();
	}

	private void mnuExport_Click(object sender, EventArgs e)
	{
		Export();
	}

	private void cmdExport_Click(object sender, EventArgs e)
	{
		Export();
	}

	private void AddPath()
	{
		string path = "";
		PATH_DATA pathData = PathData;
		uint num = pathData.AddNew(pathData.GetUniqueID(), path);
		object[] array = new object[2];
		uint num2 = num;
		array[0] = num2.ToString();
		array[1] = "";
		dgwPaths.Rows.Add(array);
		int rowIndex = PathData.Paths.Count - 1;
		dgwPaths.CurrentCell = dgwPaths[0, rowIndex];
		int index = PathData.Paths.Count - 1;
		dgwPaths.Rows[index].Tag = num;
		int index2 = PathData.Paths.Count - 1;
		dgwPaths.Rows[index2].Selected = true;
		byte b = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDelete.Enabled = b != 0;
		byte b2 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuDelete.Enabled = b2 != 0;
		byte b3 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdExport.Enabled = b3 != 0;
		byte b4 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuExport.Enabled = b4 != 0;
		FileChanged();
	}

	private void DeletePath()
	{
		int count = dgwPaths.SelectedRows.Count;
		if (count > 0)
		{
			int[] array = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					array[num] = dgwPaths.SelectedRows[num].Index;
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
					uint key = (uint)dgwPaths.Rows[index].Tag;
					PathData.Paths.Remove(key);
					PathData.Count--;
					dgwPaths.Rows.RemoveAt(index);
					num2--;
				}
				while (num2 >= 0);
			}
		}
		byte b = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDelete.Enabled = b != 0;
		byte b2 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuDelete.Enabled = b2 != 0;
		byte b3 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdExport.Enabled = b3 != 0;
		byte b4 = ((dgwPaths.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		mnuExport.Enabled = b4 != 0;
		FileChanged();
	}

	private void Export()
	{
		int count = dgwPaths.SelectedRows.Count;
		if (count > 0)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.FileName = "exported_path";
			saveFileDialog.Filter = "Path Data File (*.data)|*.data";
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				string text = "";
				if (saveFileDialog.FileName != text)
				{
					PATH_DATA pATH_DATA = new PATH_DATA(null);
					pATH_DATA.fn = saveFileDialog.FileName;
					pATH_DATA.FileChanged = true;
					DateTime now = DateTime.Now;
					pATH_DATA.TimeStamp = RAE.RSGlobal.DateTime2Timestamp(now);
					pATH_DATA.Count = count;
					pATH_DATA.Paths = new Dictionary<uint, string>(count);
					int num = 0;
					if (0 < count)
					{
						do
						{
							int index = dgwPaths.SelectedRows[num].Index;
							uint key = (uint)dgwPaths.Rows[index].Tag;
							string value = (string)dgwPaths[1, index].Value;
							pATH_DATA.Paths.Add(key, value);
							num++;
						}
						while (num < count);
					}
					pATH_DATA.Save();
					TextStorage.TEXTS.ShowMessage(271, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void mnuAdvancedChangingID_Click(object sender, EventArgs e)
	{
		int count = dgwPaths.SelectedRows.Count;
		if (count > 0)
		{
			string[] array = new string[count];
			int[] array2 = new int[count];
			int num = 0;
			if (0 < count)
			{
				do
				{
					array2[num] = dgwPaths.SelectedRows[num].Index;
					num++;
				}
				while (num < count);
			}
			Array.Sort(array2);
			int num2 = 0;
			if (0 < count)
			{
				do
				{
					int rowIndex = array2[num2];
					array[num2] = dgwPaths[0, rowIndex].Value.ToString();
					num2++;
				}
				while (num2 < count);
			}
			CommonStorage.sarr1 = array;
			if (new ChangeValuesWindow(array[0], CStorage, IsFloat: false, IsInt: true).ShowDialog() == DialogResult.OK)
			{
				int num3 = 0;
				if (0 < count)
				{
					do
					{
						int rowIndex2 = array2[num3];
						string value = CommonStorage.sarr1[num3];
						dgwPaths[0, rowIndex2].Value = value;
						num3++;
					}
					while (num3 < count);
				}
			}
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
