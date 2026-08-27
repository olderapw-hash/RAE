using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RSGlobal;

public class ExtraDropEditor : Form
{
	private EXTRA_DROPS Extra;

	private eListCollection eLC;

	private ItemsWindow ItemsWindow1;

	private CommonStorage CStorage;

	private bool dontchange;

	private List<PROB_VALUES> currentDrops = new List<PROB_VALUES>(32);

	private List<int> currentMonsters = new List<int>(8);

	private int currentTableIndex = -1;

	private ToolTip toolTip;

	private ItemsToolTip ItemsToolTip1;

	private MenuStrip menuMain;

	private ToolStripMenuItem fileToolStripMenuItem;

	private ToolStripMenuItem newToolStripMenuItem;

	private ToolStripMenuItem openFileToolStripMenuItem;

	private ToolStripMenuItem saveFileToolStripMenuItem;

	private ToolStripMenuItem saveAsToolStripMenuItem;

	private TableLayoutPanel mainLayout;

	private GroupBox grpGroupsList;

	private TextBox txtSearchGroups;

	private DataGridView dgwGroupsList;

	private DataGridViewTextBoxColumn clmGroupIdx;

	private DataGridViewTextBoxColumn clmGroupName;

	private Button cmdAddGroup;

	private Button cmdInsertGroup;

	private Button cmdDelGroup;

	private GroupBox grpGroupProperties;

	private Label lblPropName;

	private TextBox txtPropName;

	private Label lblDropProbs;

	private NumericUpDown[] nudDropProbs = new NumericUpDown[8];

	private Label[] lblDropProbLabels = new Label[8];

	private Label lblCombined;

	private NumericUpDown nudCombined;

	private Label lblAdditionalInfo;

	private Label lblNoDrop;

	private NumericUpDown nudNoDrop;

	private Label lblTotalDrop;

	private NumericUpDown nudTotalDrop;

	private GroupBox grpGroupContent;

	private TableLayoutPanel tblGroupContent;

	private GroupBox grpMonsters;

	private TextBox txtSearchMonsters;

	private Button btnFindMob;

	private DataGridView dgwMonsters;

	private DataGridViewTextBoxColumn clmMonID;

	private DataGridViewImageColumn clmMonIcon;

	private DataGridViewTextBoxColumn clmMonName;

	private Button cmdAddMonster;

	private Button cmdDelMonster;

	private Button cmdClearMonsters;

	private GroupBox grpDrops;

	private TextBox txtSearchDrops;

	private Button btnFindItem;

	private DataGridView dgwDrops;

	private DataGridViewTextBoxColumn clmDropID;

	private DataGridViewImageColumn clmDropIcon;

	private DataGridViewTextBoxColumn clmDropName;

	private DataGridViewTextBoxColumn clmDropProb;

	private DataGridViewImageColumn clmDropProbSlider;

	private Button cmdAddDrop;

	private Button cmdDelDrop;

	private Button cmdClearDrops;

	private Button cmdClearRates;

	private Label lblSumStatus;

	private IContainer components;

	public ExtraDropEditor(EXTRA_DROPS extra, eListCollection ref_eLC, ItemsWindow itemsWindow, CommonStorage ref_CStorage)
	{
		try
		{
			Extra = extra;
			eLC = ref_eLC;
			ItemsWindow1 = itemsWindow;
			CStorage = ref_CStorage;
			InitializeComponent();
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgwGroupsList, value: true);
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgwMonsters, value: true);
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgwDrops, value: true);
			ItemsToolTip1 = new ItemsToolTip(TOOLTIP_TYPE.Fly);
			ItemsToolTip.eLC = eLC;
			ItemsToolTip.CStorage = CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			CreateDropProbabilityControls();
			LoadTables();
			dontchange = false;
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExtraDropEditor));
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.txtSearchGroups = new System.Windows.Forms.TextBox();
		this.txtSearchMonsters = new System.Windows.Forms.TextBox();
		this.txtSearchDrops = new System.Windows.Forms.TextBox();
		this.menuMain = new System.Windows.Forms.MenuStrip();
		this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.newToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.openFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.saveFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
		this.grpGroupsList = new System.Windows.Forms.GroupBox();
		this.dgwGroupsList = new System.Windows.Forms.DataGridView();
		this.clmGroupIdx = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmGroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmdAddGroup = new System.Windows.Forms.Button();
		this.cmdInsertGroup = new System.Windows.Forms.Button();
		this.cmdDelGroup = new System.Windows.Forms.Button();
		this.grpGroupProperties = new System.Windows.Forms.GroupBox();
		this.lblPropName = new System.Windows.Forms.Label();
		this.txtPropName = new System.Windows.Forms.TextBox();
		this.lblDropProbs = new System.Windows.Forms.Label();
		this.grpGroupContent = new System.Windows.Forms.GroupBox();
		this.tblGroupContent = new System.Windows.Forms.TableLayoutPanel();
		this.grpMonsters = new System.Windows.Forms.GroupBox();
		this.btnFindMob = new System.Windows.Forms.Button();
		this.dgwMonsters = new System.Windows.Forms.DataGridView();
		this.clmMonID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmMonIcon = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmMonName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmdAddMonster = new System.Windows.Forms.Button();
		this.cmdDelMonster = new System.Windows.Forms.Button();
		this.cmdClearMonsters = new System.Windows.Forms.Button();
		this.grpDrops = new System.Windows.Forms.GroupBox();
		this.btnFindItem = new System.Windows.Forms.Button();
		this.dgwDrops = new System.Windows.Forms.DataGridView();
		this.clmDropID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmDropIcon = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmDropName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmDropProb = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmDropProbSlider = new System.Windows.Forms.DataGridViewImageColumn();
		this.cmdAddDrop = new System.Windows.Forms.Button();
		this.cmdDelDrop = new System.Windows.Forms.Button();
		this.cmdClearDrops = new System.Windows.Forms.Button();
		this.cmdClearRates = new System.Windows.Forms.Button();
		this.lblSumStatus = new System.Windows.Forms.Label();
		this.menuMain.SuspendLayout();
		this.mainLayout.SuspendLayout();
		this.grpGroupsList.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwGroupsList).BeginInit();
		this.grpGroupProperties.SuspendLayout();
		this.grpGroupContent.SuspendLayout();
		this.tblGroupContent.SuspendLayout();
		this.grpMonsters.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwMonsters).BeginInit();
		this.grpDrops.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwDrops).BeginInit();
		base.SuspendLayout();
		this.txtSearchGroups.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSearchGroups.BackColor = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtSearchGroups.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSearchGroups.Location = new System.Drawing.Point(6, 22);
		this.txtSearchGroups.Name = "txtSearchGroups";
		this.txtSearchGroups.Size = new System.Drawing.Size(182, 23);
		this.txtSearchGroups.TabIndex = 4;
		this.txtSearchGroups.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtSearchGroups, "Search groups...");
		this.txtSearchGroups.TextChanged += new System.EventHandler(txtSearchGroups_TextChanged);
		this.txtSearchMonsters.BackColor = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtSearchMonsters.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSearchMonsters.Location = new System.Drawing.Point(6, 19);
		this.txtSearchMonsters.Name = "txtSearchMonsters";
		this.txtSearchMonsters.Size = new System.Drawing.Size(120, 23);
		this.txtSearchMonsters.TabIndex = 5;
		this.txtSearchMonsters.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtSearchMonsters, "Search monsters...");
		this.txtSearchMonsters.TextChanged += new System.EventHandler(txtSearchMonsters_TextChanged);
		this.txtSearchDrops.BackColor = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtSearchDrops.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSearchDrops.Location = new System.Drawing.Point(6, 19);
		this.txtSearchDrops.Name = "txtSearchDrops";
		this.txtSearchDrops.Size = new System.Drawing.Size(120, 23);
		this.txtSearchDrops.TabIndex = 7;
		this.txtSearchDrops.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtSearchDrops, "Search drops...");
		this.txtSearchDrops.TextChanged += new System.EventHandler(txtSearchDrops_TextChanged);
		this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.fileToolStripMenuItem });
		this.menuMain.Location = new System.Drawing.Point(0, 0);
		this.menuMain.Name = "menuMain";
		this.menuMain.Size = new System.Drawing.Size(1200, 24);
		this.menuMain.TabIndex = 0;
		this.menuMain.Text = "menuStrip1";
		this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.newToolStripMenuItem, this.openFileToolStripMenuItem, this.saveFileToolStripMenuItem, this.saveAsToolStripMenuItem });
		this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
		this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
		this.fileToolStripMenuItem.Text = "File";
		this.newToolStripMenuItem.Name = "newToolStripMenuItem";
		this.newToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
		this.newToolStripMenuItem.Text = "New";
		this.newToolStripMenuItem.Click += new System.EventHandler(newToolStripMenuItem_Click);
		this.openFileToolStripMenuItem.Name = "openFileToolStripMenuItem";
		this.openFileToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
		this.openFileToolStripMenuItem.Text = "Open";
		this.openFileToolStripMenuItem.Click += new System.EventHandler(openFileToolStripMenuItem_Click);
		this.saveFileToolStripMenuItem.Name = "saveFileToolStripMenuItem";
		this.saveFileToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
		this.saveFileToolStripMenuItem.Text = "Save";
		this.saveFileToolStripMenuItem.Click += new System.EventHandler(saveFileToolStripMenuItem_Click);
		this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
		this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
		this.saveAsToolStripMenuItem.Text = "Save As";
		this.saveAsToolStripMenuItem.Click += new System.EventHandler(saveAsToolStripMenuItem_Click);
		this.mainLayout.ColumnCount = 3;
		this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200f));
		this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 280f));
		this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.mainLayout.Controls.Add(this.grpGroupsList, 0, 0);
		this.mainLayout.Controls.Add(this.grpGroupProperties, 1, 0);
		this.mainLayout.Controls.Add(this.grpGroupContent, 2, 0);
		this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
		this.mainLayout.Location = new System.Drawing.Point(0, 24);
		this.mainLayout.Name = "mainLayout";
		this.mainLayout.RowCount = 1;
		this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.mainLayout.Size = new System.Drawing.Size(1200, 676);
		this.mainLayout.TabIndex = 1;
		this.grpGroupsList.Controls.Add(this.txtSearchGroups);
		this.grpGroupsList.Controls.Add(this.dgwGroupsList);
		this.grpGroupsList.Controls.Add(this.cmdAddGroup);
		this.grpGroupsList.Controls.Add(this.cmdInsertGroup);
		this.grpGroupsList.Controls.Add(this.cmdDelGroup);
		this.grpGroupsList.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpGroupsList.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpGroupsList.Location = new System.Drawing.Point(3, 3);
		this.grpGroupsList.Name = "grpGroupsList";
		this.grpGroupsList.Size = new System.Drawing.Size(194, 670);
		this.grpGroupsList.TabIndex = 0;
		this.grpGroupsList.TabStop = false;
		this.grpGroupsList.Text = "Groups List";
		this.dgwGroupsList.AllowUserToAddRows = false;
		this.dgwGroupsList.AllowUserToDeleteRows = false;
		this.dgwGroupsList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgwGroupsList.BackgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwGroupsList.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwGroupsList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwGroupsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwGroupsList.Columns.AddRange(this.clmGroupIdx, this.clmGroupName);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwGroupsList.DefaultCellStyle = dataGridViewCellStyle;
		this.dgwGroupsList.GridColor = System.Drawing.Color.Silver;
		this.dgwGroupsList.Location = new System.Drawing.Point(6, 50);
		this.dgwGroupsList.MultiSelect = false;
		this.dgwGroupsList.Name = "dgwGroupsList";
		this.dgwGroupsList.RowHeadersVisible = false;
		this.dgwGroupsList.RowTemplate.Height = 32;
		this.dgwGroupsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwGroupsList.Size = new System.Drawing.Size(182, 582);
		this.dgwGroupsList.TabIndex = 0;
		this.dgwGroupsList.SelectionChanged += new System.EventHandler(dgwGroupsList_SelectionChanged);
		this.clmGroupIdx.HeaderText = "";
		this.clmGroupIdx.Name = "clmGroupIdx";
		this.clmGroupIdx.ReadOnly = true;
		this.clmGroupIdx.Width = 40;
		this.clmGroupName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmGroupName.HeaderText = "Name";
		this.clmGroupName.Name = "clmGroupName";
		this.clmGroupName.ReadOnly = true;
		this.cmdAddGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAddGroup.Location = new System.Drawing.Point(6, 638);
		this.cmdAddGroup.Name = "cmdAddGroup";
		this.cmdAddGroup.Size = new System.Drawing.Size(50, 26);
		this.cmdAddGroup.TabIndex = 1;
		this.cmdAddGroup.Text = "Add";
		this.cmdAddGroup.UseVisualStyleBackColor = true;
		this.cmdAddGroup.Click += new System.EventHandler(cmdAddGroup_Click);
		this.cmdInsertGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdInsertGroup.Location = new System.Drawing.Point(62, 638);
		this.cmdInsertGroup.Name = "cmdInsertGroup";
		this.cmdInsertGroup.Size = new System.Drawing.Size(50, 26);
		this.cmdInsertGroup.TabIndex = 2;
		this.cmdInsertGroup.Text = "Insert";
		this.cmdInsertGroup.UseVisualStyleBackColor = true;
		this.cmdInsertGroup.Click += new System.EventHandler(cmdInsertGroup_Click);
		this.cmdDelGroup.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDelGroup.Location = new System.Drawing.Point(118, 638);
		this.cmdDelGroup.Name = "cmdDelGroup";
		this.cmdDelGroup.Size = new System.Drawing.Size(50, 26);
		this.cmdDelGroup.TabIndex = 3;
		this.cmdDelGroup.Text = "Del";
		this.cmdDelGroup.UseVisualStyleBackColor = true;
		this.cmdDelGroup.Click += new System.EventHandler(cmdDelGroup_Click);
		this.grpGroupProperties.Controls.Add(this.lblPropName);
		this.grpGroupProperties.Controls.Add(this.txtPropName);
		this.grpGroupProperties.Controls.Add(this.lblDropProbs);
		this.grpGroupProperties.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpGroupProperties.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpGroupProperties.Location = new System.Drawing.Point(203, 3);
		this.grpGroupProperties.Name = "grpGroupProperties";
		this.grpGroupProperties.Size = new System.Drawing.Size(274, 670);
		this.grpGroupProperties.TabIndex = 1;
		this.grpGroupProperties.TabStop = false;
		this.grpGroupProperties.Text = "Group Properties";
		this.lblPropName.AutoSize = true;
		this.lblPropName.Location = new System.Drawing.Point(6, 25);
		this.lblPropName.Name = "lblPropName";
		this.lblPropName.Size = new System.Drawing.Size(42, 15);
		this.lblPropName.TabIndex = 0;
		this.lblPropName.Text = "Name:";
		this.txtPropName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtPropName.Location = new System.Drawing.Point(54, 22);
		this.txtPropName.Name = "txtPropName";
		this.txtPropName.Size = new System.Drawing.Size(214, 23);
		this.txtPropName.TabIndex = 1;
		this.txtPropName.TextChanged += new System.EventHandler(txtPropName_TextChanged);
		this.lblDropProbs.AutoSize = true;
		this.lblDropProbs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblDropProbs.Location = new System.Drawing.Point(6, 55);
		this.lblDropProbs.Name = "lblDropProbs";
		this.lblDropProbs.Size = new System.Drawing.Size(106, 15);
		this.lblDropProbs.TabIndex = 2;
		this.lblDropProbs.Text = "Drop Probabilities";
		this.grpGroupContent.Controls.Add(this.tblGroupContent);
		this.grpGroupContent.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpGroupContent.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpGroupContent.Location = new System.Drawing.Point(483, 3);
		this.grpGroupContent.Name = "grpGroupContent";
		this.grpGroupContent.Size = new System.Drawing.Size(714, 670);
		this.grpGroupContent.TabIndex = 2;
		this.grpGroupContent.TabStop = false;
		this.grpGroupContent.Text = "Group Content";
		this.tblGroupContent.ColumnCount = 2;
		this.tblGroupContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tblGroupContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tblGroupContent.Controls.Add(this.grpMonsters, 0, 0);
		this.tblGroupContent.Controls.Add(this.grpDrops, 1, 0);
		this.tblGroupContent.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tblGroupContent.Location = new System.Drawing.Point(3, 19);
		this.tblGroupContent.Name = "tblGroupContent";
		this.tblGroupContent.RowCount = 1;
		this.tblGroupContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblGroupContent.Size = new System.Drawing.Size(708, 648);
		this.tblGroupContent.TabIndex = 0;
		this.grpMonsters.Controls.Add(this.txtSearchMonsters);
		this.grpMonsters.Controls.Add(this.btnFindMob);
		this.grpMonsters.Controls.Add(this.dgwMonsters);
		this.grpMonsters.Controls.Add(this.cmdAddMonster);
		this.grpMonsters.Controls.Add(this.cmdDelMonster);
		this.grpMonsters.Controls.Add(this.cmdClearMonsters);
		this.grpMonsters.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpMonsters.Location = new System.Drawing.Point(3, 3);
		this.grpMonsters.Name = "grpMonsters";
		this.grpMonsters.Size = new System.Drawing.Size(348, 642);
		this.grpMonsters.TabIndex = 0;
		this.grpMonsters.TabStop = false;
		this.grpMonsters.Text = "Monsters";
		this.btnFindMob.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFindMob.Location = new System.Drawing.Point(240, 19);
		this.btnFindMob.Name = "btnFindMob";
		this.btnFindMob.Size = new System.Drawing.Size(102, 23);
		this.btnFindMob.TabIndex = 0;
		this.btnFindMob.Text = "Find Mob";
		this.btnFindMob.UseVisualStyleBackColor = true;
		this.btnFindMob.Click += new System.EventHandler(btnFindMob_Click);
		this.dgwMonsters.AllowUserToAddRows = false;
		this.dgwMonsters.AllowUserToDeleteRows = false;
		this.dgwMonsters.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgwMonsters.BackgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwMonsters.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwMonsters.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwMonsters.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwMonsters.Columns.AddRange(this.clmMonID, this.clmMonIcon, this.clmMonName);
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwMonsters.DefaultCellStyle = dataGridViewCellStyle2;
		this.dgwMonsters.GridColor = System.Drawing.Color.Silver;
		this.dgwMonsters.Location = new System.Drawing.Point(6, 48);
		this.dgwMonsters.MultiSelect = false;
		this.dgwMonsters.Name = "dgwMonsters";
		this.dgwMonsters.RowHeadersVisible = false;
		this.dgwMonsters.RowTemplate.Height = 32;
		this.dgwMonsters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwMonsters.Size = new System.Drawing.Size(336, 556);
		this.dgwMonsters.TabIndex = 1;
		this.dgwMonsters.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwMonsters_CellDoubleClick);
		this.dgwMonsters.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgwMonsters_CellMouseEnter);
		this.dgwMonsters.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgwGrids_CellMouseLeave);
		this.dgwMonsters.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwMonsters_CellValueChanged);
		this.clmMonID.HeaderText = "ID";
		this.clmMonID.Name = "clmMonID";
		this.clmMonID.Width = 60;
		this.clmMonIcon.HeaderText = "";
		this.clmMonIcon.Name = "clmMonIcon";
		this.clmMonIcon.ReadOnly = true;
		this.clmMonIcon.Width = 32;
		this.clmMonName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmMonName.HeaderText = "Name";
		this.clmMonName.Name = "clmMonName";
		this.clmMonName.ReadOnly = true;
		this.cmdAddMonster.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAddMonster.Location = new System.Drawing.Point(6, 610);
		this.cmdAddMonster.Name = "cmdAddMonster";
		this.cmdAddMonster.Size = new System.Drawing.Size(70, 26);
		this.cmdAddMonster.TabIndex = 2;
		this.cmdAddMonster.Text = "Add Mobs";
		this.cmdAddMonster.UseVisualStyleBackColor = true;
		this.cmdAddMonster.Click += new System.EventHandler(cmdAddMonster_Click);
		this.cmdDelMonster.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDelMonster.Location = new System.Drawing.Point(82, 610);
		this.cmdDelMonster.Name = "cmdDelMonster";
		this.cmdDelMonster.Size = new System.Drawing.Size(80, 26);
		this.cmdDelMonster.TabIndex = 3;
		this.cmdDelMonster.Text = "Delete Mobs";
		this.cmdDelMonster.UseVisualStyleBackColor = true;
		this.cmdDelMonster.Click += new System.EventHandler(cmdDelMonster_Click);
		this.cmdClearMonsters.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdClearMonsters.Location = new System.Drawing.Point(168, 610);
		this.cmdClearMonsters.Name = "cmdClearMonsters";
		this.cmdClearMonsters.Size = new System.Drawing.Size(80, 26);
		this.cmdClearMonsters.TabIndex = 4;
		this.cmdClearMonsters.Text = "Clear Mobs";
		this.cmdClearMonsters.UseVisualStyleBackColor = true;
		this.cmdClearMonsters.Click += new System.EventHandler(cmdClearMonsters_Click);
		this.grpDrops.Controls.Add(this.txtSearchDrops);
		this.grpDrops.Controls.Add(this.btnFindItem);
		this.grpDrops.Controls.Add(this.dgwDrops);
		this.grpDrops.Controls.Add(this.cmdAddDrop);
		this.grpDrops.Controls.Add(this.cmdDelDrop);
		this.grpDrops.Controls.Add(this.cmdClearDrops);
		this.grpDrops.Controls.Add(this.cmdClearRates);
		this.grpDrops.Controls.Add(this.lblSumStatus);
		this.grpDrops.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpDrops.Location = new System.Drawing.Point(357, 3);
		this.grpDrops.Name = "grpDrops";
		this.grpDrops.Size = new System.Drawing.Size(348, 642);
		this.grpDrops.TabIndex = 1;
		this.grpDrops.TabStop = false;
		this.grpDrops.Text = "Items";
		this.btnFindItem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnFindItem.Location = new System.Drawing.Point(240, 19);
		this.btnFindItem.Name = "btnFindItem";
		this.btnFindItem.Size = new System.Drawing.Size(102, 23);
		this.btnFindItem.TabIndex = 0;
		this.btnFindItem.Text = "Find Item";
		this.btnFindItem.UseVisualStyleBackColor = true;
		this.btnFindItem.Click += new System.EventHandler(btnFindItem_Click);
		this.dgwDrops.AllowUserToAddRows = false;
		this.dgwDrops.AllowUserToDeleteRows = false;
		this.dgwDrops.AllowUserToResizeRows = false;
		this.dgwDrops.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgwDrops.BackgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwDrops.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwDrops.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwDrops.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwDrops.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwDrops.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwDrops.Columns.AddRange(this.clmDropID, this.clmDropIcon, this.clmDropName, this.clmDropProb, this.clmDropProbSlider);
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDrops.DefaultCellStyle = dataGridViewCellStyle3;
		this.dgwDrops.GridColor = System.Drawing.Color.Silver;
		this.dgwDrops.Location = new System.Drawing.Point(6, 48);
		this.dgwDrops.MultiSelect = false;
		this.dgwDrops.Name = "dgwDrops";
		this.dgwDrops.RowHeadersVisible = false;
		this.dgwDrops.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		this.dgwDrops.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.dgwDrops.RowTemplate.Height = 32;
		this.dgwDrops.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDrops.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		this.dgwDrops.ShowCellToolTips = false;
		this.dgwDrops.Size = new System.Drawing.Size(336, 556);
		this.dgwDrops.TabIndex = 1;
		this.dgwDrops.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(dgwDrops_CellBeginEdit);
		this.dgwDrops.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDrops_CellClick);
		this.dgwDrops.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDrops_CellDoubleClick);
		this.dgwDrops.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDrops_CellEndEdit);
		this.dgwDrops.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDrops_CellMouseEnter);
		this.dgwDrops.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dgwGrids_CellMouseLeave);
		this.dgwDrops.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDrops_CellValueChanged);
		this.dgwDrops.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgwDrops_ColumnHeaderMouseClick);
		this.clmDropID.HeaderText = "ID";
		this.clmDropID.Name = "clmDropID";
		this.clmDropID.Width = 50;
		this.clmDropIcon.HeaderText = "";
		this.clmDropIcon.Name = "clmDropIcon";
		this.clmDropIcon.ReadOnly = true;
		this.clmDropIcon.Width = 32;
		this.clmDropName.HeaderText = "Name";
		this.clmDropName.Name = "clmDropName";
		this.clmDropName.ReadOnly = true;
		this.clmDropName.Width = 120;
		this.clmDropProb.HeaderText = "Probability";
		this.clmDropProb.Name = "clmDropProb";
		this.clmDropProb.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmDropProb.Width = 80;
		this.clmDropProbSlider.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmDropProbSlider.HeaderText = "Editor";
		this.clmDropProbSlider.Name = "clmDropProbSlider";
		this.clmDropProbSlider.ReadOnly = true;
		this.cmdAddDrop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAddDrop.Location = new System.Drawing.Point(6, 610);
		this.cmdAddDrop.Name = "cmdAddDrop";
		this.cmdAddDrop.Size = new System.Drawing.Size(50, 26);
		this.cmdAddDrop.TabIndex = 2;
		this.cmdAddDrop.Text = "Add";
		this.cmdAddDrop.UseVisualStyleBackColor = true;
		this.cmdAddDrop.Click += new System.EventHandler(cmdAddDrop_Click);
		this.cmdDelDrop.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDelDrop.Location = new System.Drawing.Point(62, 610);
		this.cmdDelDrop.Name = "cmdDelDrop";
		this.cmdDelDrop.Size = new System.Drawing.Size(50, 26);
		this.cmdDelDrop.TabIndex = 3;
		this.cmdDelDrop.Text = "Delete";
		this.cmdDelDrop.UseVisualStyleBackColor = true;
		this.cmdDelDrop.Click += new System.EventHandler(cmdDelDrop_Click);
		this.cmdClearDrops.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdClearDrops.Location = new System.Drawing.Point(118, 610);
		this.cmdClearDrops.Name = "cmdClearDrops";
		this.cmdClearDrops.Size = new System.Drawing.Size(50, 26);
		this.cmdClearDrops.TabIndex = 4;
		this.cmdClearDrops.Text = "Clear";
		this.cmdClearDrops.UseVisualStyleBackColor = true;
		this.cmdClearDrops.Click += new System.EventHandler(cmdClearDrops_Click);
		this.cmdClearRates.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdClearRates.Location = new System.Drawing.Point(174, 610);
		this.cmdClearRates.Name = "cmdClearRates";
		this.cmdClearRates.Size = new System.Drawing.Size(70, 26);
		this.cmdClearRates.TabIndex = 5;
		this.cmdClearRates.Text = "Clear %";
		this.cmdClearRates.UseVisualStyleBackColor = true;
		this.cmdClearRates.Click += new System.EventHandler(cmdClearRates_Click);
		this.lblSumStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lblSumStatus.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.lblSumStatus.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblSumStatus.ForeColor = System.Drawing.Color.White;
		this.lblSumStatus.Location = new System.Drawing.Point(250, 610);
		this.lblSumStatus.Name = "lblSumStatus";
		this.lblSumStatus.Size = new System.Drawing.Size(92, 26);
		this.lblSumStatus.TabIndex = 8;
		this.lblSumStatus.Text = "100%";
		this.lblSumStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(1200, 700);
		base.Controls.Add(this.mainLayout);
		base.Controls.Add(this.menuMain);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuMain;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(1000, 600);
		base.Name = "ExtraDropEditor";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Extra drops editor";
		this.menuMain.ResumeLayout(false);
		this.menuMain.PerformLayout();
		this.mainLayout.ResumeLayout(false);
		this.grpGroupsList.ResumeLayout(false);
		this.grpGroupsList.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwGroupsList).EndInit();
		this.grpGroupProperties.ResumeLayout(false);
		this.grpGroupProperties.PerformLayout();
		this.grpGroupContent.ResumeLayout(false);
		this.tblGroupContent.ResumeLayout(false);
		this.grpMonsters.ResumeLayout(false);
		this.grpMonsters.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwMonsters).EndInit();
		this.grpDrops.ResumeLayout(false);
		this.grpDrops.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwDrops).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void CreateDropProbabilityControls()
	{
		int num = 80;
		string[] array = new string[8] { "Items: 0", "Items: 1", "Items: 2", "Items: 3", "Items: 4", "Items: 5", "Items: 6", "Items: 7" };
		for (int i = 0; i < 8; i++)
		{
			lblDropProbLabels[i] = new Label();
			lblDropProbLabels[i].Text = array[i];
			lblDropProbLabels[i].Location = new Point(6, num);
			lblDropProbLabels[i].Size = new Size(60, 20);
			lblDropProbLabels[i].Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 204);
			grpGroupProperties.Controls.Add(lblDropProbLabels[i]);
			nudDropProbs[i] = new NumericUpDown();
			nudDropProbs[i].DecimalPlaces = 6;
			nudDropProbs[i].Minimum = 0m;
			nudDropProbs[i].Maximum = 1m;
			nudDropProbs[i].Increment = 0.000001m;
			nudDropProbs[i].Location = new Point(70, num);
			nudDropProbs[i].Size = new Size(120, 23);
			nudDropProbs[i].Font = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point, 204);
			nudDropProbs[i].TextAlign = HorizontalAlignment.Center;
			nudDropProbs[i].Tag = i;
			nudDropProbs[i].ValueChanged += DropProb_ValueChanged;
			grpGroupProperties.Controls.Add(nudDropProbs[i]);
			num += 28;
		}
		num += 10;
		lblCombined = new Label();
		lblCombined.Text = "Combined:";
		lblCombined.Location = new Point(6, num);
		lblCombined.Size = new Size(80, 20);
		lblCombined.Font = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 204);
		grpGroupProperties.Controls.Add(lblCombined);
		nudCombined = new NumericUpDown();
		nudCombined.DecimalPlaces = 6;
		nudCombined.Minimum = 0m;
		nudCombined.Maximum = 1m;
		nudCombined.Location = new Point(90, num);
		nudCombined.Size = new Size(100, 23);
		nudCombined.Font = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point, 204);
		nudCombined.TextAlign = HorizontalAlignment.Center;
		nudCombined.ReadOnly = true;
		if (nudCombined.Controls.Count > 0)
		{
			nudCombined.Controls[0].Visible = false;
		}
		grpGroupProperties.Controls.Add(nudCombined);
		num += 35;
		lblAdditionalInfo = new Label();
		lblAdditionalInfo.Text = "Additional Info";
		lblAdditionalInfo.Location = new Point(6, num);
		lblAdditionalInfo.Size = new Size(200, 20);
		lblAdditionalInfo.Font = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point, 204);
		grpGroupProperties.Controls.Add(lblAdditionalInfo);
		num += 30;
		lblNoDrop = new Label();
		lblNoDrop.Text = "No Drop Probability:";
		lblNoDrop.Location = new Point(6, num);
		lblNoDrop.Size = new Size(120, 20);
		lblNoDrop.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 204);
		grpGroupProperties.Controls.Add(lblNoDrop);
		nudNoDrop = new NumericUpDown();
		nudNoDrop.DecimalPlaces = 6;
		nudNoDrop.Minimum = 0m;
		nudNoDrop.Maximum = 1m;
		nudNoDrop.Location = new Point(130, num);
		nudNoDrop.Size = new Size(100, 23);
		nudNoDrop.Font = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point, 204);
		nudNoDrop.TextAlign = HorizontalAlignment.Center;
		nudNoDrop.ValueChanged += DropProb_ValueChanged;
		nudNoDrop.ReadOnly = true;
		if (nudNoDrop.Controls.Count > 0)
		{
			nudNoDrop.Controls[0].Visible = false;
		}
		grpGroupProperties.Controls.Add(nudNoDrop);
		num += 30;
		lblTotalDrop = new Label();
		lblTotalDrop.Text = "Total Item Drop Rate:";
		lblTotalDrop.Location = new Point(6, num);
		lblTotalDrop.Size = new Size(120, 20);
		lblTotalDrop.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 204);
		grpGroupProperties.Controls.Add(lblTotalDrop);
		nudTotalDrop = new NumericUpDown();
		nudTotalDrop.DecimalPlaces = 6;
		nudTotalDrop.Minimum = 0m;
		nudTotalDrop.Maximum = 1m;
		nudTotalDrop.Location = new Point(130, num);
		nudTotalDrop.Size = new Size(100, 23);
		nudTotalDrop.Font = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point, 204);
		nudTotalDrop.TextAlign = HorizontalAlignment.Center;
		nudTotalDrop.ReadOnly = true;
		if (nudTotalDrop.Controls.Count > 0)
		{
			nudTotalDrop.Controls[0].Visible = false;
		}
		grpGroupProperties.Controls.Add(nudTotalDrop);
	}

	private void LoadTables()
	{
		dontchange = true;
		dgwGroupsList.Rows.Clear();
		if (Extra == null || !Extra.FileLoaded || Extra.Tables == null)
		{
			dontchange = false;
			return;
		}
		for (int i = 0; i < Extra.Tables.Count; i++)
		{
			EXTRADROPTABLE eXTRADROPTABLE = Extra.Tables[i];
			dgwGroupsList.Rows.Add(i.ToString(), eXTRADROPTABLE.Name);
		}
		if (dgwGroupsList.Rows.Count > 0)
		{
			dgwGroupsList.Rows[0].Selected = true;
			currentTableIndex = 0;
			LoadTableDetails(0);
		}
		dontchange = false;
	}

	private void LoadTableDetails(int index)
	{
		if (index < 0 || index >= Extra.Tables.Count)
		{
			return;
		}
		dontchange = true;
		EXTRADROPTABLE eXTRADROPTABLE = Extra.Tables[index];
		txtPropName.Text = eXTRADROPTABLE.Name;
		if (eXTRADROPTABLE.drop_num_probability != null)
		{
			for (int i = 0; i < 8 && i < eXTRADROPTABLE.drop_num_probability.Length; i++)
			{
				if (nudDropProbs[i] != null)
				{
					nudDropProbs[i].Value = Convert.ToDecimal(eXTRADROPTABLE.drop_num_probability[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < 8; j++)
			{
				if (nudDropProbs[j] != null)
				{
					nudDropProbs[j].Value = ((j == 0) ? 1.0m : 0.0m);
				}
			}
		}
		RecalculateDerivedDropValues();
		currentMonsters = new List<int>(eXTRADROPTABLE.id_monsters ?? new List<int>());
		FillMonstersGrid();
		currentDrops.Clear();
		if (eXTRADROPTABLE.drop_items != null)
		{
			for (int k = 0; k < eXTRADROPTABLE.drop_items.Length; k++)
			{
				DROP_ITEMS dROP_ITEMS = eXTRADROPTABLE.drop_items[k];
				if (dROP_ITEMS.id > 0)
				{
					currentDrops.Add(new PROB_VALUES(dROP_ITEMS.id, dROP_ITEMS.probability));
				}
			}
		}
		FillDropsGrid();
		RefreshSumStatus();
		dontchange = false;
	}

	private void SaveTableDetails(int index)
	{
		if (index < 0 || index >= Extra.Tables.Count)
		{
			return;
		}
		EXTRADROPTABLE eXTRADROPTABLE = Extra.Tables[index];
		eXTRADROPTABLE.Name = txtPropName.Text;
		eXTRADROPTABLE.id_monsters = new List<int>(currentMonsters);
		eXTRADROPTABLE.MonsterCount = eXTRADROPTABLE.id_monsters.Count;
		if (eXTRADROPTABLE.drop_items == null || eXTRADROPTABLE.drop_items.Length != 256)
		{
			eXTRADROPTABLE.drop_items = new DROP_ITEMS[256];
		}
		for (int i = 0; i < 256; i++)
		{
			if (i < currentDrops.Count)
			{
				PROB_VALUES pROB_VALUES = currentDrops[i];
				eXTRADROPTABLE.drop_items[i].id = pROB_VALUES.id;
				eXTRADROPTABLE.drop_items[i].probability = pROB_VALUES.prob;
			}
			else
			{
				eXTRADROPTABLE.drop_items[i].id = 0;
				eXTRADROPTABLE.drop_items[i].probability = 0f;
			}
		}
		if (eXTRADROPTABLE.drop_num_probability == null || eXTRADROPTABLE.drop_num_probability.Length != 8)
		{
			eXTRADROPTABLE.drop_num_probability = new float[8];
		}
		for (int j = 0; j < 8; j++)
		{
			if (nudDropProbs[j] != null)
			{
				eXTRADROPTABLE.drop_num_probability[j] = (float)nudDropProbs[j].Value;
			}
			else
			{
				eXTRADROPTABLE.drop_num_probability[j] = ((j == 0) ? 1f : 0f);
			}
		}
		Extra.FileChanged = true;
	}

	private void FillMonstersGrid()
	{
		dgwMonsters.Rows.Clear();
		int l = eLC.get_LI("MONSTER_ESSENCE");
		for (int i = 0; i < currentMonsters.Count; i++)
		{
			int id = currentMonsters[i];
			string text = "";
			Image nopeIcon = ICONS.NopeIcon;
			Color foreColor = Color.Red;
			ITEMPOS itemPos = eLC.FindItemPos(l, id);
			ITEMINFO itemInfo = eLC.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
			if (itemInfo != null)
			{
				text = itemInfo.name;
				nopeIcon = eLC.Icons.GetIcon(itemInfo.IconName, IsTga: false);
				foreColor = itemInfo.color;
			}
			object[] values = new object[3]
			{
				id.ToString(),
				nopeIcon,
				text
			};
			int rowIndex = dgwMonsters.Rows.Add(values);
			dgwMonsters[2, rowIndex].Style.ForeColor = foreColor;
		}
	}

	private void FillDropsGrid()
	{
		dgwDrops.Rows.Clear();
		for (int i = 0; i < currentDrops.Count; i++)
		{
			int id = currentDrops[i].id;
			float prob = currentDrops[i].prob;
			string text = TextStorage.TEXTS._GetText(101, 0, null);
			Image nopeIcon = ICONS.NopeIcon;
			Color foreColor = Color.Red;
			ITEMPOS itemPos = eLC.FindMatter(id.ToString());
			ITEMINFO itemInfo = eLC.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
			if (itemInfo != null)
			{
				text = itemInfo.name;
				nopeIcon = eLC.Icons.GetIcon(itemInfo.IconName, IsTga: false);
				foreColor = itemInfo.color;
			}
			int numAfterDecimal = 2;
			if ((double)prob < 0.0001)
			{
				numAfterDecimal = 4;
			}
			string text2 = global::RSGlobal.RSGlobal.ToPercent(prob, numAfterDecimal);
			Image image = global::RSGlobal.RSGlobal.DrawProgress(prob, 100, 20);
			object[] values = new object[5]
			{
				id.ToString(),
				nopeIcon,
				text,
				text2,
				image
			};
			int rowIndex = dgwDrops.Rows.Add(values);
			dgwDrops[2, rowIndex].Style.ForeColor = foreColor;
		}
	}

	private void dgwGroupsList_SelectionChanged(object sender, EventArgs e)
	{
		if (dontchange || dgwGroupsList.SelectedRows.Count == 0)
		{
			return;
		}
		int index = dgwGroupsList.SelectedRows[0].Index;
		if (index != currentTableIndex)
		{
			if (currentTableIndex >= 0)
			{
				SaveTableDetails(currentTableIndex);
			}
			currentTableIndex = index;
			LoadTableDetails(index);
		}
	}

	private void txtPropName_TextChanged(object sender, EventArgs e)
	{
		if (!dontchange && currentTableIndex >= 0)
		{
			if (currentTableIndex < dgwGroupsList.Rows.Count)
			{
				dgwGroupsList[1, currentTableIndex].Value = txtPropName.Text;
			}
			Extra.FileChanged = true;
		}
	}

	private void DropProb_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			dontchange = true;
			RecalculateDerivedDropValues();
			Extra.FileChanged = true;
			dontchange = false;
		}
	}

	private void RecalculateDerivedDropValues()
	{
		if (nudDropProbs == null || nudDropProbs.Length < 8 || nudCombined == null || nudNoDrop == null || nudTotalDrop == null)
		{
			return;
		}
		decimal num = default(decimal);
		for (int i = 0; i < 8; i++)
		{
			if (nudDropProbs[i] != null)
			{
				num += nudDropProbs[i].Value;
			}
		}
		if (num < nudCombined.Minimum)
		{
			num = nudCombined.Minimum;
		}
		if (num > nudCombined.Maximum)
		{
			num = nudCombined.Maximum;
		}
		nudCombined.Value = num;
		decimal num2 = 1m - num;
		if (num2 < nudNoDrop.Minimum)
		{
			num2 = nudNoDrop.Minimum;
		}
		if (num2 > nudNoDrop.Maximum)
		{
			num2 = nudNoDrop.Maximum;
		}
		nudNoDrop.Value = num2;
		decimal num3 = 1m - num2;
		if (num3 < nudTotalDrop.Minimum)
		{
			num3 = nudTotalDrop.Minimum;
		}
		if (num3 > nudTotalDrop.Maximum)
		{
			num3 = nudTotalDrop.Maximum;
		}
		nudTotalDrop.Value = num3;
	}

	private void btnFindMob_Click(object sender, EventArgs e)
	{
		CStorage.ResetBuffer();
		int num = eLC.get_LI("MONSTER_ESSENCE");
		ItemsWindow1.newitemlist = -1;
		ItemsWindow1.newitemindex = -1;
		ItemsWindow1.newlistsindices = new int[2]
		{
			num,
			eLC.get_LI("NPC_ESSENCE")
		};
		ItemsWindow1.bMultiSelect = false;
		if (ItemsWindow1.ShowDialog(this) == DialogResult.OK && CommonStorage.sData != null)
		{
			int item = Convert.ToInt32(CommonStorage.sData);
			currentMonsters.Add(item);
			FillMonstersGrid();
			if (dgwMonsters.Rows.Count > 0)
			{
				int index = dgwMonsters.Rows.Count - 1;
				dgwMonsters.Rows[index].Selected = true;
			}
			Extra.FileChanged = true;
		}
	}

	private void cmdAddMonster_Click(object sender, EventArgs e)
	{
		currentMonsters.Add(0);
		FillMonstersGrid();
		if (dgwMonsters.Rows.Count > 0)
		{
			int index = dgwMonsters.Rows.Count - 1;
			dgwMonsters.Rows[index].Selected = true;
		}
		Extra.FileChanged = true;
	}

	private void cmdDelMonster_Click(object sender, EventArgs e)
	{
		if (dgwMonsters.SelectedRows.Count != 0)
		{
			int index = dgwMonsters.SelectedRows[0].Index;
			if (index >= 0 && index < currentMonsters.Count)
			{
				currentMonsters.RemoveAt(index);
				FillMonstersGrid();
				Extra.FileChanged = true;
			}
		}
	}

	private void cmdClearMonsters_Click(object sender, EventArgs e)
	{
		currentMonsters.Clear();
		FillMonstersGrid();
		Extra.FileChanged = true;
	}

	private void dgwMonsters_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0)
		{
			int num = eLC.get_LI("MONSTER_ESSENCE");
			CStorage.ResetBuffer();
			int result = 0;
			int.TryParse(Convert.ToString(dgwMonsters[0, e.RowIndex].Value), out result);
			ITEMPOS iTEMPOS = eLC.FindItemPos(num, result);
			if (iTEMPOS != null)
			{
				ItemsWindow1.newitemlist = iTEMPOS.l;
				ItemsWindow1.newitemindex = iTEMPOS.e;
			}
			else
			{
				ItemsWindow1.newitemlist = -1;
				ItemsWindow1.newitemindex = -1;
			}
			ItemsWindow1.newlistsindices = new int[2]
			{
				num,
				eLC.get_LI("NPC_ESSENCE")
			};
			ItemsWindow1.bMultiSelect = false;
			if (ItemsWindow1.ShowDialog(this) == DialogResult.OK && CommonStorage.sData != null)
			{
				int value = Convert.ToInt32(CommonStorage.sData);
				currentMonsters[e.RowIndex] = value;
				FillMonstersGrid();
				Extra.FileChanged = true;
			}
		}
	}

	private void dgwMonsters_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (!dontchange && e.RowIndex >= 0 && e.ColumnIndex == 0)
		{
			string text = Convert.ToString(dgwMonsters[0, e.RowIndex].Value);
			if (!global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				dgwMonsters[0, e.RowIndex].Value = "0";
				currentMonsters[e.RowIndex] = 0;
			}
			else
			{
				currentMonsters[e.RowIndex] = global::RSGlobal.RSGlobal.UIntParseFast(text);
			}
			FillMonstersGrid();
			Extra.FileChanged = true;
		}
	}

	private void dgwMonsters_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0 && int.TryParse(Convert.ToString(dgwMonsters[0, e.RowIndex].Value), out var result) && result > 0)
		{
			ITEMPOS iTEMPOS = eLC.FindItemPos(eLC.get_LI("MONSTER_ESSENCE"), result);
			if (iTEMPOS != null)
			{
				ItemsToolTip1.ShowItemToolTip(dgwMonsters, iTEMPOS, IsShopPrice: false, bSmooth: true);
			}
		}
	}

	private void btnFindItem_Click(object sender, EventArgs e)
	{
		CStorage.ResetBuffer();
		ItemsWindow1.newitemlist = -1;
		ItemsWindow1.newitemindex = -1;
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.bMultiSelect = false;
		if (ItemsWindow1.ShowDialog(this) == DialogResult.OK && CommonStorage.sData != null)
		{
			int id = Convert.ToInt32(CommonStorage.sData);
			currentDrops.Add(new PROB_VALUES(id, 0f));
			FillDropsGrid();
			if (dgwDrops.Rows.Count > 0)
			{
				int rowIndex = dgwDrops.Rows.Count - 1;
				dgwDrops.CurrentCell = dgwDrops[0, rowIndex];
			}
			Extra.FileChanged = true;
		}
	}

	private void cmdAddDrop_Click(object sender, EventArgs e)
	{
		if (currentDrops.Count < 256)
		{
			currentDrops.Add(new PROB_VALUES(0, 0f));
			FillDropsGrid();
			if (dgwDrops.Rows.Count > 0)
			{
				int rowIndex = dgwDrops.Rows.Count - 1;
				dgwDrops.CurrentCell = dgwDrops[0, rowIndex];
			}
			Extra.FileChanged = true;
		}
	}

	private void cmdDelDrop_Click(object sender, EventArgs e)
	{
		int num = -1;
		if (dgwDrops.SelectedCells.Count > 0)
		{
			num = dgwDrops.SelectedCells[0].RowIndex;
		}
		else if (dgwDrops.CurrentCell != null)
		{
			num = dgwDrops.CurrentCell.RowIndex;
		}
		if (num >= 0 && num < currentDrops.Count)
		{
			currentDrops.RemoveAt(num);
			FillDropsGrid();
			RefreshSumStatus();
			Extra.FileChanged = true;
		}
	}

	private void cmdClearDrops_Click(object sender, EventArgs e)
	{
		currentDrops.Clear();
		FillDropsGrid();
		RefreshSumStatus();
		Extra.FileChanged = true;
	}

	private void cmdClearRates_Click(object sender, EventArgs e)
	{
		for (int i = 0; i < currentDrops.Count; i++)
		{
			currentDrops[i].prob = 0f;
		}
		FillDropsGrid();
		RefreshSumStatus();
		Extra.FileChanged = true;
	}

	private void dgwDrops_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0)
		{
			CStorage.ResetBuffer();
			int result = 0;
			int.TryParse(Convert.ToString(dgwDrops[0, e.RowIndex].Value), out result);
			ITEMPOS iTEMPOS = eLC.FindItemPos(eLC.MattersLists, result);
			if (iTEMPOS != null)
			{
				ItemsWindow1.newitemlist = iTEMPOS.l;
				ItemsWindow1.newitemindex = iTEMPOS.e;
			}
			else
			{
				ItemsWindow1.newitemlist = -1;
				ItemsWindow1.newitemindex = -1;
			}
			ItemsWindow1.newlistsindices = eLC.MattersLists;
			ItemsWindow1.bMultiSelect = false;
			if (ItemsWindow1.ShowDialog(this) == DialogResult.OK && CommonStorage.sData != null)
			{
				int id = Convert.ToInt32(CommonStorage.sData);
				currentDrops[e.RowIndex].id = id;
				FillDropsGrid();
				RefreshSumStatus();
				Extra.FileChanged = true;
			}
		}
	}

	private void dgwDrops_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (dontchange || e.RowIndex < 0 || e.RowIndex >= currentDrops.Count)
		{
			return;
		}
		dontchange = true;
		if (e.ColumnIndex == 0)
		{
			string text = Convert.ToString(dgwDrops[0, e.RowIndex].Value ?? "0");
			if (!global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				text = "0";
				dgwDrops[0, e.RowIndex].Value = "0";
			}
			currentDrops[e.RowIndex].id = global::RSGlobal.RSGlobal.UIntParseFast(text);
			FillDropsGrid();
			RefreshSumStatus();
			Extra.FileChanged = true;
		}
		else if (e.ColumnIndex == 3)
		{
			string text2 = Convert.ToString(dgwDrops[3, e.RowIndex].Value ?? "0");
			if (text2.Contains("%"))
			{
				text2 = text2.Substring(0, text2.Length - 1);
			}
			else if (!string.IsNullOrEmpty(text2) && !text2.Contains("%"))
			{
				dgwDrops[3, e.RowIndex].Value = text2 + "%";
			}
			if (!global::RSGlobal.RSGlobal.IsNumber(text2))
			{
				text2 = "0";
				dgwDrops[3, e.RowIndex].Value = "0%";
			}
			double num = Convert.ToDouble(text2);
			if (num > 100.0)
			{
				text2 = "100";
				dgwDrops[3, e.RowIndex].Value = "100%";
				num = 100.0;
			}
			else if (num < 0.0)
			{
				text2 = "0";
				dgwDrops[3, e.RowIndex].Value = "0%";
				num = 0.0;
			}
			currentDrops[e.RowIndex].prob = (float)(num / 100.0);
			UpdateSingleDropSlider(e.RowIndex);
			RefreshSumStatus();
			Extra.FileChanged = true;
		}
		dontchange = false;
	}

	private void UpdateSingleDropSlider(int rowIndex)
	{
		if (rowIndex >= 0 && rowIndex < currentDrops.Count && rowIndex < dgwDrops.Rows.Count)
		{
			float prob = currentDrops[rowIndex].prob;
			Image value = global::RSGlobal.RSGlobal.DrawProgress(prob, 100, 20);
			dgwDrops[4, rowIndex].Value = value;
		}
	}

	private void RefreshSumStatus()
	{
		float num = 0f;
		for (int i = 0; i < currentDrops.Count; i++)
		{
			num += currentDrops[i].prob;
		}
		if (Math.Round(num, 6) == 1.0)
		{
			lblSumStatus.Visible = false;
			return;
		}
		int numAfterDecimal = ((num < 0.0001f) ? 4 : 2);
		string text = global::RSGlobal.RSGlobal.ToPercent(num, numAfterDecimal);
		lblSumStatus.Text = text;
		lblSumStatus.ForeColor = Color.Red;
		lblSumStatus.Visible = true;
	}

	private void dgwDrops_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0 && e.RowIndex < currentDrops.Count && e.ColumnIndex == 3)
		{
			string text = Convert.ToString(dgwDrops[3, e.RowIndex].Value ?? "0");
			if (text.Contains("%"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			if (!global::RSGlobal.RSGlobal.IsNumber(text))
			{
				text = "0";
			}
			double num = Convert.ToDouble(text);
			if (num > 100.0)
			{
				num = 100.0;
			}
			if (num < 0.0)
			{
				num = 0.0;
			}
			currentDrops[e.RowIndex].prob = (float)(num / 100.0);
			int numAfterDecimal = ((num < 0.01) ? 4 : 2);
			string value = global::RSGlobal.RSGlobal.ToPercent(currentDrops[e.RowIndex].prob, numAfterDecimal);
			dgwDrops[3, e.RowIndex].Value = value;
			UpdateSingleDropSlider(e.RowIndex);
			RefreshSumStatus();
			Extra.FileChanged = true;
		}
	}

	private void dgwDrops_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0 && e.ColumnIndex == 3)
		{
			dgwDrops.BeginEdit(selectAll: true);
		}
	}

	private void dgwDrops_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 3)
		{
			string text = Convert.ToString(dgwDrops[3, e.RowIndex].Value ?? "");
			if (text.Contains("%"))
			{
				string value = text.Substring(0, text.Length - 1);
				dgwDrops[3, e.RowIndex].Value = value;
			}
		}
	}

	private void dgwDrops_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (e.RowIndex >= 0 && int.TryParse(Convert.ToString(dgwDrops[0, e.RowIndex].Value), out var result) && result > 0)
		{
			ITEMPOS iTEMPOS = eLC.FindMatter(result.ToString());
			if (iTEMPOS != null)
			{
				ItemsToolTip1.ShowItemToolTip(dgwDrops, iTEMPOS, IsShopPrice: false, bSmooth: true);
			}
		}
	}

	private void dgwDrops_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.ColumnIndex == 3 || e.ColumnIndex == 4)
		{
			currentDrops = PROB_VALUES.SortDesceding(currentDrops);
			FillDropsGrid();
		}
	}

	private void dgwGrids_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		ItemsToolTip1?.Hide();
	}

	private void cmdAddGroup_Click(object sender, EventArgs e)
	{
		if (Extra?.Tables != null)
		{
			byte[] buffer = CreateEmptyTableData();
			MemoryStream memoryStream = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			EXTRADROPTABLE eXTRADROPTABLE = new EXTRADROPTABLE(binaryReader);
			binaryReader.Close();
			memoryStream.Close();
			eXTRADROPTABLE.Name = "New Table";
			Extra.Tables.Add(eXTRADROPTABLE);
			LoadTables();
			dgwGroupsList.Rows[dgwGroupsList.Rows.Count - 1].Selected = true;
			Extra.FileChanged = true;
		}
	}

	private void cmdInsertGroup_Click(object sender, EventArgs e)
	{
		if (Extra?.Tables != null && dgwGroupsList.SelectedRows.Count != 0)
		{
			int index = dgwGroupsList.SelectedRows[0].Index;
			byte[] buffer = CreateEmptyTableData();
			MemoryStream memoryStream = new MemoryStream(buffer);
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			EXTRADROPTABLE eXTRADROPTABLE = new EXTRADROPTABLE(binaryReader);
			binaryReader.Close();
			memoryStream.Close();
			eXTRADROPTABLE.Name = "New Table";
			Extra.Tables.Insert(index, eXTRADROPTABLE);
			LoadTables();
			dgwGroupsList.Rows[index].Selected = true;
			Extra.FileChanged = true;
		}
	}

	private void cmdDelGroup_Click(object sender, EventArgs e)
	{
		if (Extra?.Tables != null && dgwGroupsList.SelectedRows.Count != 0)
		{
			int index = dgwGroupsList.SelectedRows[0].Index;
			DialogResult dialogResult = MessageBox.Show("Delete table '" + Extra.Tables[index].Name + "'?", "Delete Table", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult == DialogResult.Yes)
			{
				Extra.Tables.RemoveAt(index);
				LoadTables();
				Extra.FileChanged = true;
			}
		}
	}

	private byte[] CreateEmptyTableData()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(0);
		byte[] buffer = new byte[128];
		binaryWriter.Write(buffer);
		binaryWriter.Write(0);
		for (int i = 0; i < 256; i++)
		{
			binaryWriter.Write(0);
			binaryWriter.Write(0f);
		}
		binaryWriter.Write(1f);
		for (int j = 1; j < 8; j++)
		{
			binaryWriter.Write(0f);
		}
		byte[] result = memoryStream.ToArray();
		binaryWriter.Close();
		memoryStream.Close();
		return result;
	}

	private void newToolStripMenuItem_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = MessageBox.Show("Create a new extra drops file? Unsaved changes will be lost.", "New File", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
		if (dialogResult == DialogResult.Yes)
		{
			string tempFileName = Path.GetTempFileName();
			File.WriteAllBytes(tempFileName, new byte[8] { 1, 0, 0, 0, 0, 0, 0, 0 });
			Extra = new EXTRA_DROPS(tempFileName);
			File.Delete(tempFileName);
			Extra.FileName = "";
			LoadTables();
		}
	}

	private void openFileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Extra Drops files (extra_drops.sev)|extra_drops.sev|All files (*.*)|*.*";
		openFileDialog.Title = "Open Extra Drops File";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			try
			{
				Extra = new EXTRA_DROPS(openFileDialog.FileName);
				LoadTables();
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error loading file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
		}
	}

	private void saveFileToolStripMenuItem_Click(object sender, EventArgs e)
	{
		if (currentTableIndex >= 0)
		{
			SaveTableDetails(currentTableIndex);
		}
		try
		{
			Extra.Save();
			TextStorage.TEXTS.ShowMessage(332, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		}
		catch
		{
			MessageBox.Show("Error while saving file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Extra Drops files (extra_drops.sev)|extra_drops.sev|All files (*.*)|*.*";
		saveFileDialog.Title = "Save Extra Drops File As";
		saveFileDialog.FileName = Extra?.FileName ?? "extra_drops.sev";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		try
		{
			if (currentTableIndex >= 0)
			{
				SaveTableDetails(currentTableIndex);
			}
			Extra.FileName = saveFileDialog.FileName;
			Extra.Save();
			TextStorage.TEXTS.ShowMessage(332, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private void txtSearchGroups_TextChanged(object sender, EventArgs e)
	{
		SearchInGrid(dgwGroupsList, txtSearchGroups.Text, 1);
	}

	private void txtSearchMonsters_TextChanged(object sender, EventArgs e)
	{
		SearchInGrid(dgwMonsters, txtSearchMonsters.Text, 2);
	}

	private void txtSearchDrops_TextChanged(object sender, EventArgs e)
	{
		SearchInGrid(dgwDrops, txtSearchDrops.Text, 2);
	}

	private void SearchInGrid(DataGridView grid, string searchText, int columnIndex)
	{
		if (string.IsNullOrEmpty(searchText))
		{
			foreach (DataGridViewRow item in (IEnumerable)grid.Rows)
			{
				item.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 32);
				item.Visible = true;
			}
			return;
		}
		bool flag = false;
		searchText = searchText.ToLowerInvariant();
		int num = -1;
		foreach (DataGridViewRow item2 in (IEnumerable)grid.Rows)
		{
			bool flag2 = false;
			if (item2.Cells[columnIndex].Value != null)
			{
				string text = item2.Cells[columnIndex].Value.ToString().ToLowerInvariant();
				flag2 = text.Contains(searchText);
			}
			if (flag2)
			{
				item2.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 100);
				item2.Visible = true;
				if (num == -1)
				{
					num = item2.Index;
					flag = true;
				}
			}
			else
			{
				item2.DefaultCellStyle.BackColor = Color.FromArgb(32, 32, 32);
				item2.Visible = false;
			}
		}
		if (!flag || num < 0)
		{
			return;
		}
		try
		{
			if (num < grid.Rows.Count)
			{
				grid.FirstDisplayedScrollingRowIndex = num;
				grid.Rows[num].Selected = true;
			}
		}
		catch
		{
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			components?.Dispose();
		}
		base.Dispose(disposing);
	}
}
