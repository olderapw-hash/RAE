using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class Domain2Editor : Form
{
	public bool IsFileChanged;

	public bool DontChange;

	public DOMAIN2 Domain2;

	public CommonStorage CStorage;

	public int SelectedDomain;

	private ToolStripSeparator toolStripMenuItem2;

	private ToolStripMenuItem mnuExit;

	private TextBox txtNPCGenFN;

	private Button cmdSave;

	private Button cmdOpen;

	private Label lblDomain2;

	private DataGridView dgwDomains;

	private Button cmdDeleteZone;

	private Button cmdAddZone;

	private DataGridView dgwTimes;

	private Label lblMaxTimeOfTheBattle;

	private NumericUpDown txtBattletimeMax;

	private GroupBox grpBattleTime;

	private Button cmdDeleteBattleTime;

	private Button cmdAddBattleTime;

	private Button cmdExportToSev;

	private DataGridViewComboBoxColumn clmDayOfTheWeek;

	private DataGridViewTextBoxColumn clmHours;

	private DataGridViewTextBoxColumn clmMinutes;

	private DataGridViewTextBoxColumn clmName;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewTextBoxColumn clmPoints;

	private DataGridViewComboBoxColumn clmBattleType;

	private DataGridViewComboBoxColumn clmDynasty;

	private DataGridViewCheckBoxColumn clmIsBase;

	private DataGridViewTextBoxColumn clmPoint_1XYZ;

	private DataGridViewTextBoxColumn clmPoint_2XYZ;

	private DataGridViewTextBoxColumn clmPoint_3XYZ;

	private DataGridViewTextBoxColumn clmPoint_4XYZ;

	private TableLayoutPanel tableLayoutPanel1;

	private PropertyGrid propertyDomain;

	private NumericUpDown txtTimeNeighbours;

	private Label lblTimeNeighbours;

	private GroupBox groupBox1;

	private MenuStrip menuStrip_mainMenu;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem mnuOpen;

	private ToolStripMenuItem mnuSave;

	public IContainer components;

	public Domain2Editor(CommonStorage CStorage)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			if (((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix) != "ru")
			{
				clmBattleType.Items.Clear();
				DataGridViewComboBoxCell.ObjectCollection items = clmBattleType.Items;
				object[] texts = CommonStorage.Texts.GetTexts(474);
				items.AddRange(texts);
				clmDynasty.Items.Clear();
				DataGridViewComboBoxCell.ObjectCollection items2 = clmDynasty.Items;
				texts = CommonStorage.Texts.GetTexts(475);
				items2.AddRange(texts);
				clmDayOfTheWeek.Items.Clear();
				DataGridViewComboBoxCell.ObjectCollection items3 = clmDayOfTheWeek.Items;
				texts = CommonStorage.Texts.GetTexts(476);
				items3.AddRange(texts);
			}
			DontChange = false;
			IsFileChanged = false;
			string settingName = "LastDomain2FN";
			string section = "Domain2Editor";
			string fn = CommonStorage.Profile.GetSetting(section, settingName, "");
			string domain2FN = CommonStorage.CmdFlags.domain2FN;
			if (domain2FN != null && File.Exists(domain2FN))
			{
				fn = CommonStorage.CmdFlags.domain2FN;
				CommonStorage.CmdFlags.domain2FN = null;
			}
			DOMAIN2 dOMAIN = (Domain2 = new DOMAIN2(fn));
			if (dOMAIN != null && dOMAIN.FileLoaded)
			{
				LoadFile();
			}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Domain2Editor));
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
		this.menuStrip_mainMenu = new System.Windows.Forms.MenuStrip();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuOpen = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
		this.txtNPCGenFN = new System.Windows.Forms.TextBox();
		this.cmdSave = new System.Windows.Forms.Button();
		this.cmdOpen = new System.Windows.Forms.Button();
		this.lblDomain2 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.cmdExportToSev = new System.Windows.Forms.Button();
		this.dgwDomains = new System.Windows.Forms.DataGridView();
		this.clmName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPoints = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmBattleType = new System.Windows.Forms.DataGridViewComboBoxColumn();
		this.clmDynasty = new System.Windows.Forms.DataGridViewComboBoxColumn();
		this.clmIsBase = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.clmPoint_1XYZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPoint_2XYZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPoint_3XYZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmPoint_4XYZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.cmdDeleteZone = new System.Windows.Forms.Button();
		this.cmdAddZone = new System.Windows.Forms.Button();
		this.dgwTimes = new System.Windows.Forms.DataGridView();
		this.clmDayOfTheWeek = new System.Windows.Forms.DataGridViewComboBoxColumn();
		this.clmHours = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmMinutes = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.lblMaxTimeOfTheBattle = new System.Windows.Forms.Label();
		this.txtBattletimeMax = new System.Windows.Forms.NumericUpDown();
		this.grpBattleTime = new System.Windows.Forms.GroupBox();
		this.cmdDeleteBattleTime = new System.Windows.Forms.Button();
		this.cmdAddBattleTime = new System.Windows.Forms.Button();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.propertyDomain = new System.Windows.Forms.PropertyGrid();
		this.txtTimeNeighbours = new System.Windows.Forms.NumericUpDown();
		this.lblTimeNeighbours = new System.Windows.Forms.Label();
		this.menuStrip_mainMenu.SuspendLayout();
		this.groupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwDomains).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dgwTimes).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtBattletimeMax).BeginInit();
		this.grpBattleTime.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtTimeNeighbours).BeginInit();
		base.SuspendLayout();
		this.menuStrip_mainMenu.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this.menuStrip_mainMenu.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.menuStrip_mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.toolStripMenuItem1 });
		this.menuStrip_mainMenu.Location = new System.Drawing.Point(0, 0);
		this.menuStrip_mainMenu.Name = "menuStrip_mainMenu";
		this.menuStrip_mainMenu.Padding = new System.Windows.Forms.Padding(0, 2, 2, 2);
		this.menuStrip_mainMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
		this.menuStrip_mainMenu.Size = new System.Drawing.Size(1006, 24);
		this.menuStrip_mainMenu.TabIndex = 0;
		this.menuStrip_mainMenu.Text = "Main menu";
		this.menuStrip_mainMenu.Visible = false;
		this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this.mnuOpen, this.mnuSave, this.toolStripMenuItem2, this.mnuExit });
		this.toolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Padding = new System.Windows.Forms.Padding(0);
		this.toolStripMenuItem1.Size = new System.Drawing.Size(29, 20);
		this.toolStripMenuItem1.Text = "File";
		this.toolStripMenuItem1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.mnuOpen.Image = (System.Drawing.Image)resources.GetObject("mnuOpen.Image");
		this.mnuOpen.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Name = "mnuOpen";
		this.mnuOpen.ShortcutKeys = System.Windows.Forms.Keys.O | System.Windows.Forms.Keys.Control;
		this.mnuOpen.Size = new System.Drawing.Size(146, 22);
		this.mnuOpen.Text = "Open";
		this.mnuOpen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuOpen.Click += new System.EventHandler(mnuOpen_Click);
		this.mnuSave.Image = (System.Drawing.Image)resources.GetObject("mnuSave.Image");
		this.mnuSave.Name = "mnuSave";
		this.mnuSave.ShortcutKeys = System.Windows.Forms.Keys.S | System.Windows.Forms.Keys.Control;
		this.mnuSave.Size = new System.Drawing.Size(146, 22);
		this.mnuSave.Text = "Save";
		this.mnuSave.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.mnuSave.Click += new System.EventHandler(mnuSave_Click);
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		this.toolStripMenuItem2.Size = new System.Drawing.Size(143, 6);
		this.mnuExit.Image = (System.Drawing.Image)resources.GetObject("mnuExit.Image");
		this.mnuExit.Name = "mnuExit";
		this.mnuExit.Size = new System.Drawing.Size(146, 22);
		this.mnuExit.Text = "Exit";
		this.txtNPCGenFN.BackColor = System.Drawing.Color.White;
		this.txtNPCGenFN.Location = new System.Drawing.Point(98, 13);
		this.txtNPCGenFN.Name = "txtNPCGenFN";
		this.txtNPCGenFN.ReadOnly = true;
		this.txtNPCGenFN.Size = new System.Drawing.Size(560, 22);
		this.txtNPCGenFN.TabIndex = 36;
		this.txtNPCGenFN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmdSave.Enabled = false;
		this.cmdSave.Image = (System.Drawing.Image)resources.GetObject("cmdSave.Image");
		this.cmdSave.Location = new System.Drawing.Point(769, 11);
		this.cmdSave.Name = "cmdSave";
		this.cmdSave.Size = new System.Drawing.Size(102, 25);
		this.cmdSave.TabIndex = 38;
		this.cmdSave.Text = "Save";
		this.cmdSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSave.UseVisualStyleBackColor = true;
		this.cmdSave.Click += new System.EventHandler(cmdSave_Click);
		this.cmdOpen.Image = (System.Drawing.Image)resources.GetObject("cmdOpen.Image");
		this.cmdOpen.Location = new System.Drawing.Point(664, 11);
		this.cmdOpen.Name = "cmdOpen";
		this.cmdOpen.Size = new System.Drawing.Size(102, 25);
		this.cmdOpen.TabIndex = 39;
		this.cmdOpen.Text = "Open";
		this.cmdOpen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOpen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOpen.UseVisualStyleBackColor = true;
		this.cmdOpen.Click += new System.EventHandler(cmdOpen_Click);
		this.lblDomain2.AutoSize = true;
		this.lblDomain2.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblDomain2.Location = new System.Drawing.Point(7, 15);
		this.lblDomain2.Name = "lblDomain2";
		this.lblDomain2.Size = new System.Drawing.Size(83, 15);
		this.lblDomain2.TabIndex = 72;
		this.lblDomain2.Text = "domain2.data:";
		this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.groupBox1.Controls.Add(this.cmdExportToSev);
		this.groupBox1.Controls.Add(this.lblDomain2);
		this.groupBox1.Controls.Add(this.cmdOpen);
		this.groupBox1.Controls.Add(this.txtNPCGenFN);
		this.groupBox1.Controls.Add(this.cmdSave);
		this.groupBox1.Location = new System.Drawing.Point(3, -3);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(1001, 41);
		this.groupBox1.TabIndex = 80;
		this.groupBox1.TabStop = false;
		this.cmdExportToSev.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdExportToSev.Enabled = false;
		this.cmdExportToSev.Image = (System.Drawing.Image)resources.GetObject("cmdExportToSev.Image");
		this.cmdExportToSev.Location = new System.Drawing.Point(874, 11);
		this.cmdExportToSev.Name = "cmdExportToSev";
		this.cmdExportToSev.Size = new System.Drawing.Size(121, 25);
		this.cmdExportToSev.TabIndex = 73;
		this.cmdExportToSev.Text = "Export to .sev";
		this.cmdExportToSev.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdExportToSev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdExportToSev.UseVisualStyleBackColor = true;
		this.cmdExportToSev.Click += new System.EventHandler(cmdExportToSev_Click);
		this.dgwDomains.AllowUserToAddRows = false;
		this.dgwDomains.AllowUserToDeleteRows = false;
		this.dgwDomains.BackgroundColor = System.Drawing.Color.White;
		this.dgwDomains.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgwDomains.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwDomains.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwDomains.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwDomains.Columns.AddRange(this.clmName, this.clmID, this.clmPoints, this.clmBattleType, this.clmDynasty, this.clmIsBase, this.clmPoint_1XYZ, this.clmPoint_2XYZ, this.clmPoint_3XYZ, this.clmPoint_4XYZ);
		this.tableLayoutPanel1.SetColumnSpan(this.dgwDomains, 2);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDomains.DefaultCellStyle = dataGridViewCellStyle;
		this.dgwDomains.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgwDomains.Enabled = false;
		this.dgwDomains.GridColor = System.Drawing.Color.Silver;
		this.dgwDomains.Location = new System.Drawing.Point(3, 4);
		this.dgwDomains.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwDomains.MultiSelect = false;
		this.dgwDomains.Name = "dgwDomains";
		this.dgwDomains.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDomains.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwDomains.RowHeadersVisible = false;
		this.dgwDomains.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwDomains.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this.dgwDomains.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwDomains.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDomains.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwDomains.ShowCellToolTips = false;
		this.dgwDomains.Size = new System.Drawing.Size(995, 335);
		this.dgwDomains.TabIndex = 106;
		this.dgwDomains.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDomains_CellValueChanged);
		this.dgwDomains.SelectionChanged += new System.EventHandler(dgwDomains_SelectionChanged);
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmName.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmName.HeaderText = "Name";
		this.clmName.Name = "clmName";
		this.clmName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmName.Width = 90;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Maroon;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmID.HeaderText = "ID";
		this.clmID.Name = "clmID";
		this.clmID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmID.Width = 40;
		this.clmPoints.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Olive;
		this.clmPoints.DefaultCellStyle = dataGridViewCellStyle6;
		this.clmPoints.HeaderText = "Glasses";
		this.clmPoints.Name = "clmPoints";
		this.clmPoints.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmPoints.Width = 51;
		dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this.clmBattleType.DefaultCellStyle = dataGridViewCellStyle7;
		this.clmBattleType.HeaderText = "Type of battle";
		this.clmBattleType.Items.AddRange("Capture the flag", "Battle on the Bridge", "Battle for the Crystal");
		this.clmBattleType.Name = "clmBattleType";
		this.clmBattleType.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmBattleType.Width = 130;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		this.clmDynasty.DefaultCellStyle = dataGridViewCellStyle8;
		this.clmDynasty.HeaderText = "Dynasty";
		this.clmDynasty.Items.AddRange("No", "Wong", "Utgard", "Moon", "Knight");
		this.clmDynasty.Name = "clmDynasty";
		this.clmDynasty.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmDynasty.Width = 97;
		this.clmIsBase.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Gray;
		dataGridViewCellStyle9.NullValue = false;
		this.clmIsBase.DefaultCellStyle = dataGridViewCellStyle9;
		this.clmIsBase.HeaderText = "Base";
		this.clmIsBase.Name = "clmIsBase";
		this.clmIsBase.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmIsBase.Width = 37;
		this.clmPoint_1XYZ.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Teal;
		this.clmPoint_1XYZ.DefaultCellStyle = dataGridViewCellStyle10;
		this.clmPoint_1XYZ.HeaderText = "Point 1 (X | Y | Z)";
		this.clmPoint_1XYZ.Name = "clmPoint_1XYZ";
		this.clmPoint_1XYZ.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmPoint_2XYZ.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Teal;
		this.clmPoint_2XYZ.DefaultCellStyle = dataGridViewCellStyle11;
		this.clmPoint_2XYZ.HeaderText = "Point 2 (X | Y | Z)";
		this.clmPoint_2XYZ.Name = "clmPoint_2XYZ";
		this.clmPoint_2XYZ.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmPoint_3XYZ.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Teal;
		this.clmPoint_3XYZ.DefaultCellStyle = dataGridViewCellStyle12;
		this.clmPoint_3XYZ.HeaderText = "Point 3 (X | Y | Z)";
		this.clmPoint_3XYZ.Name = "clmPoint_3XYZ";
		this.clmPoint_3XYZ.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmPoint_4XYZ.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle13.ForeColor = System.Drawing.Color.Teal;
		this.clmPoint_4XYZ.DefaultCellStyle = dataGridViewCellStyle13;
		this.clmPoint_4XYZ.HeaderText = "Point 4 (X | Y | Z)";
		this.clmPoint_4XYZ.Name = "clmPoint_4XYZ";
		this.clmPoint_4XYZ.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.cmdDeleteZone.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdDeleteZone.Enabled = false;
		this.cmdDeleteZone.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdDeleteZone.Image = (System.Drawing.Image)resources.GetObject("cmdDeleteZone.Image");
		this.cmdDeleteZone.Location = new System.Drawing.Point(503, 530);
		this.cmdDeleteZone.Name = "cmdDeleteZone";
		this.cmdDeleteZone.Size = new System.Drawing.Size(495, 25);
		this.cmdDeleteZone.TabIndex = 108;
		this.cmdDeleteZone.Text = "Delete selected zone";
		this.cmdDeleteZone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteZone.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteZone.UseVisualStyleBackColor = true;
		this.cmdDeleteZone.Click += new System.EventHandler(cmdDeleteZone_Click);
		this.cmdAddZone.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdAddZone.Enabled = false;
		this.cmdAddZone.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAddZone.Image = (System.Drawing.Image)resources.GetObject("cmdAddZone.Image");
		this.cmdAddZone.Location = new System.Drawing.Point(3, 530);
		this.cmdAddZone.Name = "cmdAddZone";
		this.cmdAddZone.Size = new System.Drawing.Size(494, 25);
		this.cmdAddZone.TabIndex = 107;
		this.cmdAddZone.Text = "Add zone";
		this.cmdAddZone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddZone.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddZone.UseVisualStyleBackColor = true;
		this.cmdAddZone.Click += new System.EventHandler(cmdAddZone_Click);
		this.dgwTimes.AllowUserToAddRows = false;
		this.dgwTimes.AllowUserToDeleteRows = false;
		this.dgwTimes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgwTimes.BackgroundColor = System.Drawing.Color.White;
		this.dgwTimes.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgwTimes.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwTimes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwTimes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgwTimes.Columns.AddRange(this.clmDayOfTheWeek, this.clmHours, this.clmMinutes);
		dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle14.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle14.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle14.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwTimes.DefaultCellStyle = dataGridViewCellStyle14;
		this.dgwTimes.GridColor = System.Drawing.Color.Silver;
		this.dgwTimes.Location = new System.Drawing.Point(6, 21);
		this.dgwTimes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwTimes.MultiSelect = false;
		this.dgwTimes.Name = "dgwTimes";
		this.dgwTimes.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle15.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwTimes.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
		this.dgwTimes.RowHeadersVisible = false;
		this.dgwTimes.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle16.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwTimes.RowsDefaultCellStyle = dataGridViewCellStyle16;
		this.dgwTimes.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwTimes.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwTimes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwTimes.ShowCellToolTips = false;
		this.dgwTimes.Size = new System.Drawing.Size(951, 90);
		this.dgwTimes.TabIndex = 109;
		this.dgwTimes.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwTimes_CellValueChanged);
		this.dgwTimes.SelectionChanged += new System.EventHandler(dgwTimes_SelectionChanged);
		this.clmDayOfTheWeek.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle17.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle17.ForeColor = System.Drawing.Color.Black;
		this.clmDayOfTheWeek.DefaultCellStyle = dataGridViewCellStyle17;
		this.clmDayOfTheWeek.HeaderText = "Day of the week";
		this.clmDayOfTheWeek.Items.AddRange("Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday");
		this.clmDayOfTheWeek.Name = "clmDayOfTheWeek";
		this.clmDayOfTheWeek.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.clmHours.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black;
		this.clmHours.DefaultCellStyle = dataGridViewCellStyle18;
		this.clmHours.HeaderText = "Hours";
		this.clmHours.Name = "clmHours";
		this.clmHours.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmMinutes.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle19.ForeColor = System.Drawing.Color.Black;
		this.clmMinutes.DefaultCellStyle = dataGridViewCellStyle19;
		this.clmMinutes.HeaderText = "Minutes";
		this.clmMinutes.Name = "clmMinutes";
		this.clmMinutes.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.lblMaxTimeOfTheBattle.Location = new System.Drawing.Point(3, 45);
		this.lblMaxTimeOfTheBattle.Name = "lblMaxTimeOfTheBattle";
		this.lblMaxTimeOfTheBattle.Size = new System.Drawing.Size(164, 13);
		this.lblMaxTimeOfTheBattle.TabIndex = 110;
		this.lblMaxTimeOfTheBattle.Text = "Maximum battle time:";
		this.lblMaxTimeOfTheBattle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtBattletimeMax.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtBattletimeMax.Location = new System.Drawing.Point(167, 43);
		this.txtBattletimeMax.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtBattletimeMax.Name = "txtBattletimeMax";
		this.txtBattletimeMax.Size = new System.Drawing.Size(333, 22);
		this.txtBattletimeMax.TabIndex = 111;
		this.txtBattletimeMax.ValueChanged += new System.EventHandler(txtBattletimeMax_ValueChanged);
		this.grpBattleTime.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpBattleTime.Controls.Add(this.cmdDeleteBattleTime);
		this.grpBattleTime.Controls.Add(this.cmdAddBattleTime);
		this.grpBattleTime.Controls.Add(this.dgwTimes);
		this.grpBattleTime.Enabled = false;
		this.grpBattleTime.Location = new System.Drawing.Point(3, 71);
		this.grpBattleTime.Name = "grpBattleTime";
		this.grpBattleTime.Size = new System.Drawing.Size(996, 118);
		this.grpBattleTime.TabIndex = 112;
		this.grpBattleTime.TabStop = false;
		this.grpBattleTime.Text = "Time for battle";
		this.cmdDeleteBattleTime.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdDeleteBattleTime.Enabled = false;
		this.cmdDeleteBattleTime.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.cmdDeleteBattleTime.Image = (System.Drawing.Image)resources.GetObject("cmdDeleteBattleTime.Image");
		this.cmdDeleteBattleTime.Location = new System.Drawing.Point(963, 87);
		this.cmdDeleteBattleTime.Name = "cmdDeleteBattleTime";
		this.cmdDeleteBattleTime.Size = new System.Drawing.Size(27, 24);
		this.cmdDeleteBattleTime.TabIndex = 142;
		this.cmdDeleteBattleTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDeleteBattleTime.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDeleteBattleTime.UseVisualStyleBackColor = true;
		this.cmdDeleteBattleTime.Click += new System.EventHandler(cmdDeleteBattleTime_Click);
		this.cmdAddBattleTime.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdAddBattleTime.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.cmdAddBattleTime.Image = (System.Drawing.Image)resources.GetObject("cmdAddBattleTime.Image");
		this.cmdAddBattleTime.Location = new System.Drawing.Point(963, 62);
		this.cmdAddBattleTime.Name = "cmdAddBattleTime";
		this.cmdAddBattleTime.Size = new System.Drawing.Size(27, 24);
		this.cmdAddBattleTime.TabIndex = 141;
		this.cmdAddBattleTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAddBattleTime.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAddBattleTime.UseVisualStyleBackColor = true;
		this.cmdAddBattleTime.Click += new System.EventHandler(cmdAddBattleTime_Click);
		this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.Controls.Add(this.dgwDomains, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.propertyDomain, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.cmdAddZone, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.cmdDeleteZone, 1, 2);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 195);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 3;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(1001, 558);
		this.tableLayoutPanel1.TabIndex = 113;
		this.tableLayoutPanel1.SetColumnSpan(this.propertyDomain, 2);
		this.propertyDomain.Dock = System.Windows.Forms.DockStyle.Fill;
		this.propertyDomain.HelpVisible = false;
		this.propertyDomain.Location = new System.Drawing.Point(3, 346);
		this.propertyDomain.Name = "propertyDomain";
		this.propertyDomain.Size = new System.Drawing.Size(995, 178);
		this.propertyDomain.TabIndex = 107;
		this.propertyDomain.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(propertyDomain_PropertyValueChanged);
		this.txtTimeNeighbours.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtTimeNeighbours.Location = new System.Drawing.Point(734, 43);
		this.txtTimeNeighbours.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtTimeNeighbours.Name = "txtTimeNeighbours";
		this.txtTimeNeighbours.Size = new System.Drawing.Size(267, 22);
		this.txtTimeNeighbours.TabIndex = 115;
		this.txtTimeNeighbours.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		this.txtTimeNeighbours.ValueChanged += new System.EventHandler(txtTimeNeighbours_ValueChanged);
		this.lblTimeNeighbours.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblTimeNeighbours.Location = new System.Drawing.Point(507, 45);
		this.lblTimeNeighbours.Name = "lblTimeNeighbours";
		this.lblTimeNeighbours.Size = new System.Drawing.Size(221, 13);
		this.lblTimeNeighbours.TabIndex = 114;
		this.lblTimeNeighbours.Text = "Time to transition between maps (sec):\r\n";
		this.lblTimeNeighbours.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(1006, 755);
		base.Controls.Add(this.txtTimeNeighbours);
		base.Controls.Add(this.lblTimeNeighbours);
		base.Controls.Add(this.tableLayoutPanel1);
		base.Controls.Add(this.grpBattleTime);
		base.Controls.Add(this.txtBattletimeMax);
		base.Controls.Add(this.lblMaxTimeOfTheBattle);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.menuStrip_mainMenu);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MainMenuStrip = this.menuStrip_mainMenu;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.MinimumSize = new System.Drawing.Size(1022, 600);
		base.Name = "Domain2Editor";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Rody's Angelica Editor :: domain2.data";
		this.menuStrip_mainMenu.ResumeLayout(false);
		this.menuStrip_mainMenu.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwDomains).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dgwTimes).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtBattletimeMax).EndInit();
		this.grpBattleTime.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.txtTimeNeighbours).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void mnuOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void LoadFile()
	{
		txtNPCGenFN.Text = Domain2.fn;
		IsFileChanged = false;
		cmdSave.Enabled = false;
		dgwDomains.Enabled = true;
		cmdAddZone.Enabled = true;
		grpBattleTime.Enabled = true;
		DontChange = true;
		decimal value = Domain2.BattletimeMax;
		txtBattletimeMax.Value = value;
		dgwDomains.ClearSelection();
		dgwDomains.Rows.Clear();
		int num = 0;
		if (0 < (nint)Domain2.Domains.LongLength)
		{
			do
			{
				AddDomainToList(num);
				num++;
			}
			while (num < (nint)Domain2.Domains.LongLength);
		}
		dgwTimes.ClearSelection();
		dgwTimes.Rows.Clear();
		int num2 = 0;
		if (0 < (nint)Domain2.Times.LongLength)
		{
			do
			{
				AddTimeToList(num2);
				num2++;
			}
			while (num2 < (nint)Domain2.Times.LongLength);
		}
		int num3 = 20;
		if (CommonStorage.AParams == null)
		{
			CommonStorage.AParams = new ADDITIONAL_PARAMS();
			CommonStorage.AParams.Domain2TimeBetweenMaps = 20;
			num3 = 20;
		}
		if (CommonStorage.AParams.Domain2TimeBetweenMaps <= 0)
		{
			CommonStorage.AParams.Domain2TimeBetweenMaps = 20;
			num3 = 20;
		}
		txtTimeNeighbours.Text = num3.ToString();
		DontChange = false;
		cmdExportToSev.Enabled = true;
		GC.KeepAlive(this);
	}

	private void AddTimeToList(int i)
	{
		int num = Domain2.Times[i].a;
		if (num < 0 || num > 6)
		{
			num = 0;
		}
		string[] array = new string[3]
		{
			clmDayOfTheWeek.Items[num].ToString(),
			null,
			null
		};
		int b = Domain2.Times[i].b;
		array[1] = b.ToString();
		int c = Domain2.Times[i].c;
		array[2] = c.ToString();
		DataGridViewRowCollection rows = dgwTimes.Rows;
		object[] values = array;
		rows.Add(values);
		GC.KeepAlive(this);
	}

	private void AddDomainToList(int i)
	{
		int num = Domain2.Domains[i].WarType;
		if (num < 0 || num > 2)
		{
			num = 0;
		}
		int num2 = Domain2.Domains[i].CountryId;
		if (num2 < 1 || num2 > 4)
		{
			num2 = 1;
		}
		object[] array = new object[10]
		{
			Domain2.Domains[i].Name,
			Domain2.Domains[i].ID.ToString(),
			Domain2.Domains[i].Point.ToString(),
			clmBattleType.Items[num],
			clmDynasty.Items[num2],
			Convert.ToBoolean(Domain2.Domains[i].IsCapital),
			null,
			null,
			null,
			null
		};
		DOMAIN2.DomainInfo domainInfo = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo2 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo3 = Domain2.Domains[i];
		string text = $"{domainInfo3.Coords[0].x} | {domainInfo2.Coords[0].y} | {domainInfo.Coords[0].z}";
		array[6] = text;
		DOMAIN2.DomainInfo domainInfo4 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo5 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo6 = Domain2.Domains[i];
		string text2 = $"{domainInfo6.Coords[1].x} | {domainInfo5.Coords[1].y} | {domainInfo4.Coords[1].z}";
		array[7] = text2;
		DOMAIN2.DomainInfo domainInfo7 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo8 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo9 = Domain2.Domains[i];
		string text3 = $"{domainInfo9.Coords[2].x} | {domainInfo8.Coords[2].y} | {domainInfo7.Coords[2].z}";
		array[8] = text3;
		DOMAIN2.DomainInfo domainInfo10 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo11 = Domain2.Domains[i];
		DOMAIN2.DomainInfo domainInfo12 = Domain2.Domains[i];
		string text4 = $"{domainInfo12.Coords[3].x} | {domainInfo11.Coords[3].y} | {domainInfo10.Coords[3].z}";
		array[9] = text4;
		dgwDomains.Rows.Add(array);
		GC.KeepAlive(this);
	}

	private void Save()
	{
		Domain2.Save();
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
		Cursor = Cursors.WaitCursor;
		cmdSave.Enabled = true;
		cmdExportToSev.Enabled = true;
		IsFileChanged = true;
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void cmdOpen_Click(object sender, EventArgs e)
	{
		Open();
	}

	private void Open()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "File domain2.data|domain2*.data|data files (*.data)|*.data|All files (*.*)|*.*";
		openFileDialog.FileName = "domain2.data";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			Domain2 = new DOMAIN2(openFileDialog.FileName);
			LoadFile();
			string settingName = "LastDomain2FN";
			string section = "Domain2Editor";
			CommonStorage.Profile.SaveSetting(section, settingName, openFileDialog.FileName);
		}
		GC.KeepAlive(this);
	}

	private void dgwDomains_SelectionChanged(object sender, EventArgs e)
	{
		byte b = ((dgwDomains.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteZone.Enabled = b != 0;
		if (dgwDomains.SelectedRows.Count > 0)
		{
			SelectedDomain = dgwDomains.SelectedRows[0].Index;
		}
		propertyDomain.SelectedObject = Domain2.Domains[SelectedDomain];
		GC.KeepAlive(this);
	}

	private void cmdAddZone_Click(object sender, EventArgs e)
	{
		if (dgwDomains.SelectedRows.Count > 0)
		{
			Domain2.AddDomain(dgwDomains.SelectedRows[0].Index);
			AddDomainToList((int)((nint)Domain2.Domains.LongLength - 1));
			dgwDomains.CurrentCell = dgwDomains[0, (int)((nint)Domain2.Domains.LongLength - 1)];
			int index = (int)((nint)Domain2.Domains.LongLength - 1);
			dgwDomains.Rows[index].Selected = true;
		}
		else
		{
			Domain2.AddDomain();
			AddDomainToList((int)((nint)Domain2.Domains.LongLength - 1));
			dgwDomains.CurrentCell = dgwDomains[0, (int)((nint)Domain2.Domains.LongLength - 1)];
			int index2 = (int)((nint)Domain2.Domains.LongLength - 1);
			dgwDomains.Rows[index2].Selected = true;
		}
		byte b = ((dgwDomains.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteZone.Enabled = b != 0;
		FileChanged();
	}

	private void cmdDeleteZone_Click(object sender, EventArgs e)
	{
		Domain2.DeleteDomain(dgwDomains.SelectedRows[0].Index);
		DataGridView dataGridView = dgwDomains;
		dgwDomains.Rows.RemoveAt(dataGridView.SelectedRows[0].Index);
		byte b = ((dgwDomains.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteZone.Enabled = b != 0;
		FileChanged();
	}

	private void dgwDomains_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		if (rowIndex < 0)
		{
			GC.KeepAlive(this);
			return;
		}
		string text = "";
		if (dgwDomains[columnIndex, rowIndex].Value != null)
		{
			text = dgwDomains[columnIndex, rowIndex].Value.ToString();
		}
		float[] array = null;
		if ((uint)(columnIndex - 6) <= 3u)
		{
			text = text.Replace(" ", "");
			string[] source = text.Split('|');
			try
			{
				array = global::RSGlobal.RSGlobal.StringArray2FloatArray(source);
				if ((nint)array.LongLength != 3)
				{
					array = null;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}
		switch (columnIndex)
		{
		default:
		{
			int num = columnIndex - 6;
			if ((uint)num <= 3u)
			{
				int index = num;
				if (array != null)
				{
					float num2 = array[0];
					Domain2.Domains[rowIndex].Coords[index].x = num2;
					float num3 = array[1];
					Domain2.Domains[rowIndex].Coords[index].y = num3;
					float z = array[2];
					Domain2.Domains[rowIndex].Coords[index].z = z;
				}
				else
				{
					DOMAIN2.DomainInfo domainInfo = Domain2.Domains[rowIndex];
					DOMAIN2.DomainInfo domainInfo2 = Domain2.Domains[rowIndex];
					DOMAIN2.DomainInfo domainInfo3 = Domain2.Domains[rowIndex];
					string format = "{0} | {1} | {2}";
					dgwDomains[columnIndex, rowIndex].Value = string.Format(format, domainInfo3.Coords[index].x, domainInfo2.Coords[index].y, domainInfo.Coords[index].z);
				}
			}
			break;
		}
		case 0:
			Domain2.Domains[rowIndex].Name = text;
			break;
		case 1:
		{
			if (global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				Domain2.Domains[rowIndex].ID = Convert.ToInt32(text);
				break;
			}
			int iD = Domain2.Domains[rowIndex].ID;
			dgwDomains[1, rowIndex].Value = iD.ToString();
			break;
		}
		case 2:
		{
			if (global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				Domain2.Domains[rowIndex].Point = Convert.ToInt32(text);
				break;
			}
			int point = Domain2.Domains[rowIndex].Point;
			dgwDomains[2, rowIndex].Value = point.ToString();
			break;
		}
		case 3:
			Domain2.Domains[rowIndex].WarType = clmBattleType.Items.IndexOf(text);
			break;
		case 4:
			Domain2.Domains[rowIndex].CountryId = clmDynasty.Items.IndexOf(text);
			break;
		case 5:
		{
			int isCapital = (Convert.ToBoolean(text) ? 1 : 0);
			Domain2.Domains[rowIndex].IsCapital = isCapital;
			break;
		}
		}
		FileChanged();
	}

	private void txtBattletimeMax_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			DOMAIN2 domain = Domain2;
			if (domain != null && domain.FileLoaded)
			{
				decimal value = txtBattletimeMax.Value;
				Domain2.BattletimeMax = (int)value;
				FileChanged();
			}
		}
	}

	private void cmdAddBattleTime_Click(object sender, EventArgs e)
	{
		if (dgwTimes.SelectedRows.Count > 0)
		{
			Domain2.AddTime(dgwTimes.SelectedRows[0].Index);
			AddTimeToList((int)((nint)Domain2.Times.LongLength - 1));
			dgwTimes.CurrentCell = dgwTimes[0, (int)((nint)Domain2.Times.LongLength - 1)];
			int index = (int)((nint)Domain2.Times.LongLength - 1);
			dgwTimes.Rows[index].Selected = true;
		}
		else
		{
			Domain2.AddTime();
			AddTimeToList((int)((nint)Domain2.Times.LongLength - 1));
			dgwTimes.CurrentCell = dgwTimes[0, (int)((nint)Domain2.Times.LongLength - 1)];
			int index2 = (int)((nint)Domain2.Times.LongLength - 1);
			dgwTimes.Rows[index2].Selected = true;
		}
		byte b = ((dgwTimes.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteBattleTime.Enabled = b != 0;
		FileChanged();
	}

	private void cmdDeleteBattleTime_Click(object sender, EventArgs e)
	{
		Domain2.DeleteTime(dgwTimes.SelectedRows[0].Index);
		DataGridView dataGridView = dgwTimes;
		dgwTimes.Rows.RemoveAt(dataGridView.SelectedRows[0].Index);
		byte b = ((dgwTimes.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteBattleTime.Enabled = b != 0;
		FileChanged();
	}

	private void dgwTimes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		if (rowIndex < 0)
		{
			GC.KeepAlive(this);
			return;
		}
		string text = dgwTimes[columnIndex, rowIndex].Value.ToString();
		switch (columnIndex)
		{
		case 2:
		{
			if (global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				Domain2.Times[rowIndex].c = Convert.ToInt32(text);
				break;
			}
			int c = Domain2.Times[rowIndex].c;
			dgwDomains[2, rowIndex].Value = c.ToString();
			GC.KeepAlive(this);
			return;
		}
		case 1:
		{
			if (global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				Domain2.Times[rowIndex].b = Convert.ToInt32(text);
				break;
			}
			int b = Domain2.Times[rowIndex].b;
			dgwDomains[1, rowIndex].Value = b.ToString();
			GC.KeepAlive(this);
			return;
		}
		case 0:
			Domain2.Times[rowIndex].a = clmDayOfTheWeek.Items.IndexOf(text);
			break;
		}
		FileChanged();
	}

	private void dgwTimes_SelectionChanged(object sender, EventArgs e)
	{
		byte b = ((dgwTimes.SelectedRows.Count > 0) ? ((byte)1) : ((byte)0));
		cmdDeleteBattleTime.Enabled = b != 0;
		GC.KeepAlive(this);
	}

	private void cmdExportToSev_Click(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "Server domain2 (*.sev)|*.sev|All Files (*.*)|*.*";
		saveFileDialog.FileName = "domain2.sev";
		if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			string text = "";
			if (saveFileDialog.FileName != text)
			{
				string fileName = saveFileDialog.FileName;
				Domain2.ExportToSev(fileName);
			}
		}
		GC.KeepAlive(this);
	}

	private void propertyDomain_PropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
	{
		FileChanged();
	}

	private void txtTimeNeighbours_ValueChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			decimal value = txtTimeNeighbours.Value;
			CommonStorage.AParams.Domain2TimeBetweenMaps = (int)value;
			FileChanged();
		}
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
