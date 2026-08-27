using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class ProbsEditor : Form
{
	public static ItemsWindow ItemsWindow1;

	public static eListCollection eLC;

	public static CommonStorage CStorage;

	public static SettingsClass Settings;

	public bool dontchange = false;

	public bool IsScroller = false;

	private List<PROB_SUITE_EXTENDED> Suites;

	private List<string> SuiteNames;

	private int SuiteIndex;

	private PROB_SUITE_EXTENDED CurrentSuite;

	private List<PROB_VALUES> pvalues;

	private ITEMPOS ItemPos;

	private int l;

	private Button cmdok;

	private Button cmdcancel;

	private Button cmdSort;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewImageColumn clmIcon;

	private DataGridViewTextBoxColumn clmItemName;

	private DataGridViewTextBoxColumn clmValue1;

	private DataGridViewTextBoxColumn clmValue2;

	private DataGridViewTextBoxColumn clmProb;

	private DataGridViewImageColumn clmProbGraphical;

	private DataGridViewCheckBoxColumn clmFixProb;

	private CheckBox chkAutoSort;

	private ToolTip toolTip;

	private Button cmdSetEqualsProbs;

	private ComboBox cmbProbsSuite;

	private TableLayoutPanel tableLayoutPanel1;

	private DataGridView dgvProbs;

	private NumericUpDown CurrentProbability;

	private TrackBar CurrentProbabilityScroll;

	private NumericUpDown CurrentID;

	private Button cmdAdd;

	private Label CommonProbability;

	private Button cmdDel;

	private NumericUpDown txtNewValue;

	private IContainer components;

	public ProbsEditor(ITEMPOS ItemPos, int SuiteIndex)
	{
		try
		{
			InitializeComponent();
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgvProbs, value: true);
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			string settingName = "AutoSort";
			string section = "ProbsEditor";
			if (Settings.GetSetting(section, settingName, "") == "True")
			{
				chkAutoSort.Checked = true;
			}
			if (ItemPos == null)
			{
				GC.KeepAlive(this);
				return;
			}
			this.ItemPos = ItemPos;
			l = ItemPos.l;
			Suites = eLC.ProbSuitesGetAllItemValues(ItemPos);
			dontchange = true;
			List<string> list = (SuiteNames = eLC.ProbSuitesNames[l]);
			int num = 0;
			if (0 < list.Count)
			{
				do
				{
					cmbProbsSuite.Items.Add(GetSuiteCaption(num));
					num++;
				}
				while (num < SuiteNames.Count);
			}
			dontchange = false;
			cmbProbsSuite.SelectedIndex = SuiteIndex;
			byte b = ((SuiteNames.Count > 1) ? ((byte)1) : ((byte)0));
			cmbProbsSuite.Enabled = b != 0;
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProbsEditor));
		this.dgvProbs = new System.Windows.Forms.DataGridView();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmIcon = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmValue1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmValue2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmProb = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmProbGraphical = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmFixProb = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.CurrentProbability = new System.Windows.Forms.NumericUpDown();
		this.CurrentProbabilityScroll = new System.Windows.Forms.TrackBar();
		this.CurrentID = new System.Windows.Forms.NumericUpDown();
		this.cmdAdd = new System.Windows.Forms.Button();
		this.CommonProbability = new System.Windows.Forms.Label();
		this.cmdDel = new System.Windows.Forms.Button();
		this.txtNewValue = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdSort = new System.Windows.Forms.Button();
		this.chkAutoSort = new System.Windows.Forms.CheckBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdSetEqualsProbs = new System.Windows.Forms.Button();
		this.cmbProbsSuite = new System.Windows.Forms.ComboBox();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		((System.ComponentModel.ISupportInitialize)this.dgvProbs).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbability).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbabilityScroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtNewValue).BeginInit();
		this.tableLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.dgvProbs.AllowUserToAddRows = false;
		this.dgvProbs.AllowUserToDeleteRows = false;
		this.dgvProbs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgvProbs.BackgroundColor = backgroundColor;
		this.dgvProbs.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgvProbs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgvProbs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgvProbs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvProbs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[8] { this.clmID, this.clmIcon, this.clmItemName, this.clmValue1, this.clmValue2, this.clmProb, this.clmProbGraphical, this.clmFixProb };
		this.dgvProbs.Columns.AddRange(dataGridViewColumns);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.BackColor = backColor;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		dataGridViewCellStyle.ForeColor = white;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color white2 = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionForeColor = white2;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvProbs.DefaultCellStyle = dataGridViewCellStyle;
		System.Drawing.Color silver = System.Drawing.Color.Silver;
		this.dgvProbs.GridColor = silver;
		System.Drawing.Point location = new System.Drawing.Point(5, 35);
		this.dgvProbs.Location = location;
		this.dgvProbs.MultiSelect = false;
		this.dgvProbs.Name = "dgvProbs";
		this.dgvProbs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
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
		this.dgvProbs.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgvProbs.RowHeadersVisible = false;
		this.dgvProbs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.dgvProbs.RowsDefaultCellStyle = dataGridViewCellStyle3;
		string familyName = "Segoe UI";
		this.dgvProbs.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 12f);
		this.dgvProbs.RowTemplate.Height = 32;
		this.dgvProbs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvProbs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvProbs.ShowCellToolTips = false;
		System.Drawing.Size size = new System.Drawing.Size(853, 461);
		this.dgvProbs.Size = size;
		this.dgvProbs.TabIndex = 25;
		this.dgvProbs.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvProbs_CellClick);
		this.dgvProbs.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvProbs_CellDoubleClick);
		this.dgvProbs.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgvProbs_CellValueChanged);
		this.dgvProbs.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgvProbs_ColumnHeaderMouseClick);
		this.dgvProbs.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgvProbs_ColumnWidthChanged);
		this.dgvProbs.SelectionChanged += new System.EventHandler(dgvProbs_SelectionChanged);
		this.dgvProbs.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgvProbs_SortCompare);
		this.dgvProbs.Sorted += new System.EventHandler(dgvProbs_Sorted);
		this.clmID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(210, 210, 210);
		dataGridViewCellStyle4.ForeColor = foreColor;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmID.HeaderText = "ID";
		this.clmID.Name = "clmID";
		this.clmID.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clmID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmID.Width = 60;
		this.clmIcon.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clmIcon.HeaderText = "";
		this.clmIcon.MinimumWidth = 32;
		this.clmIcon.Name = "clmIcon";
		this.clmIcon.ReadOnly = true;
		this.clmIcon.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clmIcon.Width = 32;
		this.clmItemName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.clmItemName.HeaderText = "Name";
		this.clmItemName.Name = "clmItemName";
		this.clmItemName.ReadOnly = true;
		this.clmItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmItemName.Width = 64;
		this.clmValue1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.clmValue1.HeaderText = "Value 1";
		this.clmValue1.MinimumWidth = 74;
		this.clmValue1.Name = "clmValue1";
		this.clmValue1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmValue1.Width = 74;
		this.clmValue2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.clmValue2.HeaderText = "Value 2";
		this.clmValue2.Name = "clmValue2";
		this.clmValue2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmValue2.Width = 74;
		this.clmProb.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmProb.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmProb.FillWeight = 90f;
		this.clmProb.HeaderText = "Probability";
		this.clmProb.Name = "clmProb";
		this.clmProb.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmProb.Width = 90;
		this.clmProbGraphical.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmProbGraphical.HeaderText = "";
		this.clmProbGraphical.Name = "clmProbGraphical";
		this.clmProbGraphical.ReadOnly = true;
		this.clmProbGraphical.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmFixProb.HeaderText = "Fix";
		this.clmFixProb.Name = "clmFixProb";
		this.clmFixProb.ReadOnly = true;
		this.CurrentProbability.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.CurrentProbability.DecimalPlaces = 4;
		System.Drawing.Point location2 = new System.Drawing.Point(80, 503);
		this.CurrentProbability.Location = location2;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentProbability.Margin = margin;
		this.CurrentProbability.Name = "CurrentProbability";
		System.Drawing.Size size2 = new System.Drawing.Size(89, 22);
		this.CurrentProbability.Size = size2;
		this.CurrentProbability.TabIndex = 42;
		this.CurrentProbability.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CurrentProbability.ValueChanged += new System.EventHandler(CurrentProbability_ValueChanged);
		this.CurrentProbabilityScroll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.CurrentProbabilityScroll.LargeChange = 50;
		System.Drawing.Point location3 = new System.Drawing.Point(175, 503);
		this.CurrentProbabilityScroll.Location = location3;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentProbabilityScroll.Margin = margin2;
		this.CurrentProbabilityScroll.Maximum = 1000;
		this.CurrentProbabilityScroll.Name = "CurrentProbabilityScroll";
		System.Drawing.Size size3 = new System.Drawing.Size(616, 45);
		this.CurrentProbabilityScroll.Size = size3;
		this.CurrentProbabilityScroll.SmallChange = 10;
		this.CurrentProbabilityScroll.TabIndex = 41;
		this.CurrentProbabilityScroll.TickFrequency = 10;
		this.CurrentProbabilityScroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.CurrentProbabilityScroll.Scroll += new System.EventHandler(CurrentProbabilityScroll_Scroll);
		this.CurrentProbabilityScroll.MouseDown += new System.Windows.Forms.MouseEventHandler(CurrentProbabilityScroll_MouseDown);
		this.CurrentProbabilityScroll.MouseUp += new System.Windows.Forms.MouseEventHandler(CurrentProbabilityScroll_MouseUp);
		this.CurrentID.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(225, 255, 225);
		this.CurrentID.BackColor = backColor2;
		decimal increment = new decimal(new int[4]);
		this.CurrentID.Increment = increment;
		System.Drawing.Point location4 = new System.Drawing.Point(5, 503);
		this.CurrentID.Location = location4;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentID.Margin = margin3;
		decimal maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.CurrentID.Maximum = maximum;
		this.CurrentID.Name = "CurrentID";
		System.Drawing.Size size4 = new System.Drawing.Size(69, 22);
		this.CurrentID.Size = size4;
		this.CurrentID.TabIndex = 44;
		this.CurrentID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CurrentID.ValueChanged += new System.EventHandler(CurrentID_ValueChanged);
		this.CurrentID.DoubleClick += new System.EventHandler(CurrentID_DoubleClick);
		this.cmdAdd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdAdd.Image = (System.Drawing.Image)resources.GetObject("cmdAdd.Image");
		this.cmdAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location5 = new System.Drawing.Point(444, 5);
		this.cmdAdd.Location = location5;
		this.cmdAdd.Name = "cmdAdd";
		System.Drawing.Size size5 = new System.Drawing.Size(131, 27);
		this.cmdAdd.Size = size5;
		this.cmdAdd.TabIndex = 64;
		this.cmdAdd.Text = "Add";
		this.cmdAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAdd.UseVisualStyleBackColor = true;
		this.cmdAdd.Click += new System.EventHandler(cmdAdd_Click);
		this.CommonProbability.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.CommonProbability.BackColor = backColor3;
		this.CommonProbability.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white3 = System.Drawing.Color.White;
		this.CommonProbability.ForeColor = white3;
		System.Drawing.Point location6 = new System.Drawing.Point(773, 466);
		this.CommonProbability.Location = location6;
		this.CommonProbability.Name = "CommonProbability";
		System.Drawing.Size size6 = new System.Drawing.Size(63, 30);
		this.CommonProbability.Size = size6;
		this.CommonProbability.TabIndex = 63;
		this.CommonProbability.Text = "100%";
		this.CommonProbability.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.CommonProbability.Visible = false;
		this.cmdDel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdDel.Image = (System.Drawing.Image)resources.GetObject("cmdDel.Image");
		this.cmdDel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location7 = new System.Drawing.Point(576, 5);
		this.cmdDel.Location = location7;
		this.cmdDel.Name = "cmdDel";
		System.Drawing.Size size7 = new System.Drawing.Size(131, 27);
		this.cmdDel.Size = size7;
		this.cmdDel.TabIndex = 65;
		this.cmdDel.Text = "Delete";
		this.cmdDel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDel.UseVisualStyleBackColor = true;
		this.cmdDel.Click += new System.EventHandler(cmdDel_Click);
		this.txtNewValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(225, 255, 225);
		this.txtNewValue.BackColor = backColor4;
		this.txtNewValue.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location8 = new System.Drawing.Point(354, 7);
		this.txtNewValue.Location = location8;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtNewValue.Margin = margin4;
		decimal maximum2 = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.txtNewValue.Maximum = maximum2;
		this.txtNewValue.Name = "txtNewValue";
		System.Drawing.Size size8 = new System.Drawing.Size(87, 25);
		this.txtNewValue.Size = size8;
		this.txtNewValue.TabIndex = 66;
		this.txtNewValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtNewValue.DoubleClick += new System.EventHandler(txtNewValue_DoubleClick);
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location9 = new System.Drawing.Point(3, 3);
		this.cmdok.Location = location9;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size9 = new System.Drawing.Size(425, 26);
		this.cmdok.Size = size9;
		this.cmdok.TabIndex = 67;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Save";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location10 = new System.Drawing.Point(434, 3);
		this.cmdcancel.Location = location10;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size10 = new System.Drawing.Size(426, 26);
		this.cmdcancel.Size = size10;
		this.cmdcancel.TabIndex = 68;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdSort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSort.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSort.Image = (System.Drawing.Image)resources.GetObject("cmdSort.Image");
		this.cmdSort.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location11 = new System.Drawing.Point(720, 5);
		this.cmdSort.Location = location11;
		this.cmdSort.Name = "cmdSort";
		System.Drawing.Size size11 = new System.Drawing.Size(116, 27);
		this.cmdSort.Size = size11;
		this.cmdSort.TabIndex = 69;
		this.cmdSort.Text = "Sort";
		this.cmdSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSort.UseVisualStyleBackColor = true;
		this.cmdSort.Click += new System.EventHandler(cmdSort_Click);
		this.chkAutoSort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkAutoSort.AutoSize = true;
		System.Drawing.Point location12 = new System.Drawing.Point(841, 13);
		this.chkAutoSort.Location = location12;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkAutoSort.Margin = margin5;
		this.chkAutoSort.Name = "chkAutoSort";
		System.Drawing.Size size12 = new System.Drawing.Size(15, 14);
		this.chkAutoSort.Size = size12;
		this.chkAutoSort.TabIndex = 72;
		this.toolTip.SetToolTip(this.chkAutoSort, "Automatic sorting");
		this.chkAutoSort.UseVisualStyleBackColor = true;
		this.chkAutoSort.Click += new System.EventHandler(chkAutoSort_Click);
		this.cmdSetEqualsProbs.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSetEqualsProbs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSetEqualsProbs.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location13 = new System.Drawing.Point(797, 499);
		this.cmdSetEqualsProbs.Location = location13;
		this.cmdSetEqualsProbs.Name = "cmdSetEqualsProbs";
		System.Drawing.Size size13 = new System.Drawing.Size(61, 27);
		this.cmdSetEqualsProbs.Size = size13;
		this.cmdSetEqualsProbs.TabIndex = 73;
		this.cmdSetEqualsProbs.Text = "Ʃ 100%";
		this.cmdSetEqualsProbs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSetEqualsProbs.UseVisualStyleBackColor = true;
		this.cmdSetEqualsProbs.Click += new System.EventHandler(cmdSetEqualsProbs_Click);
		this.cmbProbsSuite.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmbProbsSuite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbProbsSuite.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cmbProbsSuite.FormattingEnabled = true;
		System.Drawing.Point location14 = new System.Drawing.Point(5, 7);
		this.cmbProbsSuite.Location = location14;
		this.cmbProbsSuite.Name = "cmbProbsSuite";
		System.Drawing.Size size14 = new System.Drawing.Size(343, 23);
		this.cmbProbsSuite.Size = size14;
		this.cmbProbsSuite.TabIndex = 74;
		this.cmbProbsSuite.SelectedIndexChanged += new System.EventHandler(cmbProbsSuite_SelectedIndexChanged);
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		System.Windows.Forms.Button control2 = this.cmdok;
		this.tableLayoutPanel1.Controls.Add(control2, 0, 0);
		System.Windows.Forms.Button control3 = this.cmdcancel;
		this.tableLayoutPanel1.Controls.Add(control3, 1, 0);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Drawing.Point location15 = new System.Drawing.Point(0, 528);
		this.tableLayoutPanel1.Location = location15;
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 1;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50f));
		System.Drawing.Size size15 = new System.Drawing.Size(863, 32);
		this.tableLayoutPanel1.Size = size15;
		this.tableLayoutPanel1.TabIndex = 75;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor5 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor5;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(863, 560);
		base.ClientSize = clientSize;
		System.Windows.Forms.TableLayoutPanel value = this.tableLayoutPanel1;
		base.Controls.Add(value);
		System.Windows.Forms.ComboBox value2 = this.cmbProbsSuite;
		base.Controls.Add(value2);
		System.Windows.Forms.Button value3 = this.cmdSetEqualsProbs;
		base.Controls.Add(value3);
		System.Windows.Forms.Label commonProbability = this.CommonProbability;
		base.Controls.Add(commonProbability);
		System.Windows.Forms.CheckBox value4 = this.chkAutoSort;
		base.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdSort;
		base.Controls.Add(value5);
		System.Windows.Forms.NumericUpDown value6 = this.txtNewValue;
		base.Controls.Add(value6);
		System.Windows.Forms.Button value7 = this.cmdDel;
		base.Controls.Add(value7);
		System.Windows.Forms.Button value8 = this.cmdAdd;
		base.Controls.Add(value8);
		System.Windows.Forms.NumericUpDown currentID = this.CurrentID;
		base.Controls.Add(currentID);
		System.Windows.Forms.NumericUpDown currentProbability = this.CurrentProbability;
		base.Controls.Add(currentProbability);
		System.Windows.Forms.TrackBar currentProbabilityScroll = this.CurrentProbabilityScroll;
		base.Controls.Add(currentProbabilityScroll);
		System.Windows.Forms.DataGridView value9 = this.dgvProbs;
		base.Controls.Add(value9);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin6;
		base.MinimizeBox = false;
		System.Drawing.Size minimumSize = new System.Drawing.Size(750, 500);
		this.MinimumSize = minimumSize;
		base.Name = "ProbsEditor";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Probabilities Editor";
		this.toolTip.SetToolTip(this, "Always sort automatically");
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(ProbsEditor_FormClosed);
		base.Load += new System.EventHandler(ProbsEditor_Load);
		base.Shown += new System.EventHandler(ProbsEditor_Shown);
		base.Resize += new System.EventHandler(ProbsEditor_Resize);
		((System.ComponentModel.ISupportInitialize)this.dgvProbs).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbability).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbabilityScroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtNewValue).EndInit();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ProbsEditor_Shown(object sender, EventArgs e)
	{
		UpdateGraphicalProbs(bResize: true);
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
		}
	}

	private unsafe void RefreshProbabilitiesStatus()
	{
		PROB_SUITE_EXTENDED currentSuite = CurrentSuite;
		if (currentSuite == null)
		{
			return;
		}
		float num = default(float);
		if (currentSuite.IsProbsSumCorrect(&num))
		{
			CommonProbability.Visible = false;
		}
		else
		{
			float value = num;
			int numAfterDecimal = 2;
			if ((double)num < 0.0001)
			{
				numAfterDecimal = 4;
			}
			string text = global::RSGlobal.RSGlobal.ToPercent(value, numAfterDecimal);
			CommonProbability.Text = text;
			Color red = Color.Red;
			CommonProbability.ForeColor = red;
			CommonProbability.Visible = true;
		}
		dontchange = true;
		int suiteIndex = SuiteIndex;
		int suiteIndex2 = SuiteIndex;
		cmbProbsSuite.Items[suiteIndex2] = GetSuiteCaption(suiteIndex);
		dontchange = false;
	}

	private unsafe string GetSuiteCaption(int index)
	{
		string text;
		if (Suites[index].IsFixedSize)
		{
			List<PROB_SUITE_EXTENDED> suites = Suites;
			List<string> suiteNames = SuiteNames;
			text = $"{suiteNames[index]} ({suites[index].ProbCount})";
		}
		else
		{
			object[] vars = new object[3]
			{
				SuiteNames[index],
				Suites[index].ProbCount,
				Suites[index].FieldCount
			};
			text = TextStorage.TEXTS._GetText(795, 0, vars);
		}
		float num = default(float);
		if (!Suites[index].IsProbsSumCorrect(&num))
		{
			string text2 = TextStorage.TEXTS._GetText(796, 0, null);
			text += text2;
		}
		GC.KeepAlive(this);
		return text;
	}

	private void probability_Leave(object sender, EventArgs e)
	{
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
	}

	private void cmdDel_Click(object sender, EventArgs e)
	{
		if (dgvProbs.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		int index = dgvProbs.SelectedRows[0].Index;
		if (CurrentSuite.ProbCount > 1 && pvalues[index].prob > 0f)
		{
			bool flag = chkAutoSort.Checked;
			chkAutoSort.Checked = false;
			CurrentProbability.Value = default(decimal);
			RecalculateProbabilities();
			chkAutoSort.Checked = flag;
		}
		pvalues.RemoveAt(index);
		dgvProbs.Rows.RemoveAt(index);
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: true);
		UpdateCoefficients();
	}

	private void cmdAdd_Click(object sender, EventArgs e)
	{
		int fieldCount = CurrentSuite.FieldCount;
		if (dgvProbs.RowCount >= fieldCount)
		{
			object[] vars = new object[1] { CurrentSuite.FieldCount };
			TextStorage.TEXTS.ShowMessage(797, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
			return;
		}
		string text = txtNewValue.Value.ToString();
		if (CurrentSuite.IsItemPresent && text == "0")
		{
			txtNewValue_DoubleClick(null, null);
			text = txtNewValue.Value.ToString();
			if (CommonStorage.sData == null)
			{
				GC.KeepAlive(this);
				return;
			}
		}
		int index = CurrentSuite.ProbCount - 1;
		AddRow(CurrentSuite.AddValues(l, text), index);
		int index2 = dgvProbs.RowCount - 1;
		dgvProbs.Rows[index2].Selected = true;
		int rowIndex = dgvProbs.RowCount - 1;
		dgvProbs.CurrentCell = dgvProbs[5, rowIndex];
		UpdateGraphicalProbs(bResize: true);
		UpdateCoefficients();
		RefreshProbabilitiesStatus();
	}

	private void dgvProbs_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		int columnIndex = e.ColumnIndex;
		if (dontchange || rowIndex < 0)
		{
			return;
		}
		if (dgvProbs[columnIndex, rowIndex].Value == null)
		{
			GC.KeepAlive(this);
			return;
		}
		dontchange = true;
		string text = dgvProbs[columnIndex, rowIndex].Value.ToString().Trim();
		switch (columnIndex)
		{
		case 0:
		{
			if (!global::RSGlobal.RSGlobal.IsUIntFast(text))
			{
				text = "0";
			}
			ref int id = ref pvalues[rowIndex].id;
			id = global::RSGlobal.RSGlobal.UIntParseFast(text);
			int id2 = pvalues[rowIndex].id;
			int[] availableLists = CurrentSuite.AvailableLists;
			ITEMPOS itemPos = eLC.FindItemPos(availableLists, id2);
			ITEMINFO itemInfo = eLC.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
			if (itemInfo != null)
			{
				string name = itemInfo.name;
				dgvProbs[2, rowIndex].Value = name;
				dgvProbs[2, rowIndex].Style.ForeColor = itemInfo.color;
				string iconName = itemInfo.IconName;
				ICONS icons = eLC.Icons;
				dgvProbs[1, rowIndex].Value = icons.GetIcon(iconName, IsTga: false);
			}
			else
			{
				string value6 = TextStorage.TEXTS._GetText(101, 0, null);
				dgvProbs[2, rowIndex].Value = value6;
				Color red = Color.Red;
				dgvProbs[2, rowIndex].Style.ForeColor = red;
				dgvProbs[1, rowIndex].Value = ICONS.NopeIcon;
			}
			CurrentID.Text = text;
			break;
		}
		case 3:
			pvalues[rowIndex].val1 = text;
			break;
		case 4:
			pvalues[rowIndex].val2 = text;
			break;
		case 5:
		{
			if (text.Contains("%"))
			{
				text = text.Substring(0, text.Length - 1);
			}
			else
			{
				DataGridViewCell dataGridViewCell = dgvProbs[5, rowIndex];
				string text2 = "%";
				dataGridViewCell.Value = string.Concat(dataGridViewCell.Value, text2);
			}
			if (!global::RSGlobal.RSGlobal.IsNumber(text))
			{
				text = "0";
				string value = "0%";
				dgvProbs[5, rowIndex].Value = value;
			}
			if (Convert.ToDouble(text) > 100.0)
			{
				text = "100";
				string value2 = "100%";
				dgvProbs[5, rowIndex].Value = value2;
			}
			else if (Convert.ToDouble(text) < 0.0)
			{
				text = "0";
				string value3 = "0%";
				dgvProbs[5, rowIndex].Value = value3;
			}
			decimal num = 100m;
			decimal value4 = Convert.ToDecimal(text) / num;
			ref float prob = ref pvalues[rowIndex].prob;
			prob = Convert.ToSingle(value4);
			decimal value5 = Convert.ToDecimal(text);
			CurrentProbability.Value = value5;
			RefreshProbabilitiesStatus();
			UpdateGraphicalProbs(bResize: false);
			break;
		}
		}
		dontchange = false;
	}

	private void CurrentID_DoubleClick(object sender, EventArgs e)
	{
		ChangeCurrentItem();
	}

	private void ChangeCurrentItem()
	{
		if (CurrentSuite.IsItemPresent)
		{
			CStorage.ResetBuffer();
			decimal value = CurrentID.Value;
			int[] availableLists = CurrentSuite.AvailableLists;
			ITEMPOS iTEMPOS = eLC.FindItemPos(availableLists, (int)value);
			if (iTEMPOS != null)
			{
				ItemsWindow1.newitemlist = iTEMPOS.l;
				ItemsWindow1.newitemindex = iTEMPOS.e;
			}
			ItemsWindow1.newlistsindices = CurrentSuite.AvailableLists;
			ItemsWindow1.ShowDialog();
			if (CommonStorage.sData != null)
			{
				string text = "";
				if (CommonStorage.sData != text)
				{
					CurrentID.Text = CommonStorage.sData;
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void dgvProbs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if ((CurrentSuite.IsItemPresent && e.ColumnIndex == 1) || e.ColumnIndex == 2 || e.ColumnIndex == 6)
		{
			ChangeCurrentItem();
		}
	}

	private void dgvProbs_SelectionChanged(object sender, EventArgs e)
	{
		if (dontchange)
		{
			return;
		}
		dontchange = true;
		if (dgvProbs.SelectedRows.Count > 0)
		{
			DataGridView dataGridView = dgvProbs;
			int probCount = CurrentSuite.ProbCount;
			if (dataGridView.SelectedRows[0].Index < probCount)
			{
				int index = dgvProbs.SelectedRows[0].Index;
				CurrentID.Text = dgvProbs[0, index].Value.ToString();
				decimal value = RAE.RSGlobal.ToDecimalSafe(pvalues[index].prob * 100f);
				CurrentProbability.Value = value;
				decimal num = 10m;
				decimal num2 = CurrentProbability.Value * num;
				CurrentProbabilityScroll.Value = (int)num2;
				goto IL_0131;
			}
		}
		CurrentID.Text = "0";
		CurrentProbabilityScroll.Value = 0;
		CurrentProbability.Text = "0";
		goto IL_0131;
		IL_0131:
		UpdateCoefficients();
		dontchange = false;
	}

	private void CurrentID_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			if (dgvProbs.SelectedRows.Count < 1)
			{
				GC.KeepAlive(this);
				return;
			}
			decimal value = CurrentID.Value;
			DataGridView dataGridView = dgvProbs;
			dgvProbs[0, dataGridView.SelectedRows[0].Index].Value = value.ToString();
			GC.KeepAlive(this);
		}
	}

	private void CurrentProbability_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			if (dgvProbs.SelectedRows.Count < 1)
			{
				GC.KeepAlive(this);
				return;
			}
			decimal num = 10m;
			decimal num2 = CurrentProbability.Value * num;
			CurrentProbabilityScroll.Value = (int)num2;
			RecalculateProbabilities();
		}
	}

	private void CurrentProbabilityScroll_Scroll(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			decimal value = CurrentProbabilityScroll.Value / 10;
			CurrentProbability.Value = value;
			GC.KeepAlive(this);
		}
	}

	private void dgvProbs_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 7 && e.RowIndex > -1)
		{
			int num = ((!(bool)dgvProbs[7, e.RowIndex].Value) ? 1 : 0);
			dgvProbs[7, e.RowIndex].Value = (byte)num != 0;
			dgvProbs.RefreshEdit();
		}
		GC.KeepAlive(this);
	}

	private void cmdSort_Click(object sender, EventArgs e)
	{
		SelectedSuiteChanged(sort: true);
		dgvProbs.Focus();
		GC.KeepAlive(this);
	}

	private void ProbsEditor_Load(object sender, EventArgs e)
	{
	}

	private void ProbsEditor_FormClosed(object sender, FormClosedEventArgs e)
	{
		bool flag = chkAutoSort.Checked;
		string settingName = "AutoSort";
		string section = "ProbsEditor";
		Settings.SaveSetting(section, settingName, flag.ToString());
		GC.KeepAlive(this);
	}

	private void RecalculateProbabilities()
	{
		float num6;
		if (dgvProbs.RowCount != 0 && dgvProbs.SelectedRows.Count != 0)
		{
			int index = dgvProbs.SelectedRows[0].Index;
			decimal num = 100m;
			float num2 = (float)(CurrentProbability.Value / num);
			if (num2 < 1E-06f)
			{
				num2 = 0f;
			}
			else if (num2 > 1f)
			{
				num2 = 1f;
			}
			float num3 = 1f;
			float num4 = 0f;
			int num5 = 0;
			num6 = 0f;
			int num7 = 0;
			if (0 < CurrentSuite.ProbCount)
			{
				do
				{
					if (num7 != index)
					{
						num6 = (float)((double)pvalues[num7].prob + (double)num6);
						if ((bool)dgvProbs[7, num7].Value)
						{
							num3 = (float)((double)num3 - (double)pvalues[num7].prob);
							num5++;
						}
						else
						{
							num4 = (float)((double)pvalues[num7].prob + (double)num4);
						}
					}
					num7++;
				}
				while (num7 < CurrentSuite.ProbCount);
			}
			int num8 = (((double)Math.Abs((float)(1.0 - (double)num6)) < 5E-07 && (double)pvalues[index].prob > 5E-07) ? 1 : 0);
			if ((byte)num8 == 0)
			{
				if ((double)num3 - (double)num2 < 0.0 && num4 > 0f)
				{
					num2 = (float)((double)pvalues[index].prob + (double)num4);
				}
				num3 = (float)((double)num3 - (double)num2);
				if (num3 < 0f || (num4 == 0f && num5 >= CurrentSuite.ProbCount - 1))
				{
					decimal value = RAE.RSGlobal.ToDecimalSafe(pvalues[index].prob * 100f);
					CurrentProbability.Value = value;
					GC.KeepAlive(this);
					return;
				}
				dontchange = true;
				pvalues[index].prob = num2;
				float prob = pvalues[index].prob;
				int numAfterDecimal = 2;
				if ((double)prob < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string value2 = global::RSGlobal.RSGlobal.ToPercent(prob, numAfterDecimal);
				dgvProbs[5, index].Value = value2;
				if (chkAutoSort.Checked)
				{
					CurrentSuite.coefficients = GetCoefficientes(num4, num3, index);
				}
				else
				{
					PROB_SUITE_EXTENDED currentSuite = CurrentSuite;
					if ((nint)currentSuite.coefficients.LongLength != currentSuite.ProbCount)
					{
						UpdateCoefficients();
					}
				}
				int num9 = 0;
				if (0 < CurrentSuite.ProbCount)
				{
					do
					{
						if (!(bool)dgvProbs[7, num9].Value && num9 != index)
						{
							float prob2 = (float)((double)CurrentSuite.coefficients[num9] * (double)num3);
							pvalues[num9].prob = prob2;
							float prob3 = pvalues[num9].prob;
							int numAfterDecimal2 = 2;
							if ((double)prob3 < 0.0001)
							{
								numAfterDecimal2 = 4;
							}
							string value3 = global::RSGlobal.RSGlobal.ToPercent(prob3, numAfterDecimal2);
							dgvProbs[5, num9].Value = value3;
						}
						num9++;
					}
					while (num9 < CurrentSuite.ProbCount);
				}
				num6 = 0f;
				int num10 = 0;
				if (0 >= CurrentSuite.ProbCount)
				{
					goto IL_04c1;
				}
				do
				{
					num6 = (float)((double)pvalues[num10].prob + (double)num6);
					num10++;
				}
				while (num10 < CurrentSuite.ProbCount);
			}
			if (num6 != 1f)
			{
				goto IL_04c1;
			}
			goto IL_04a5;
		}
		GC.KeepAlive(this);
		return;
		IL_04c1:
		int maxProbIndex = PROB_VALUES.GetMaxProbIndex(pvalues);
		ref float prob4 = ref pvalues[maxProbIndex].prob;
		prob4 = (float)(1.0 - (double)num6 + (double)prob4);
		if (pvalues[maxProbIndex].prob < 0f)
		{
			pvalues[maxProbIndex].prob = 0f;
		}
		float prob5 = pvalues[maxProbIndex].prob;
		int numAfterDecimal3 = 2;
		if ((double)prob5 < 0.0001)
		{
			numAfterDecimal3 = 4;
		}
		string value4 = global::RSGlobal.RSGlobal.ToPercent(prob5, numAfterDecimal3);
		dgvProbs[5, maxProbIndex].Value = value4;
		goto IL_04a5;
		IL_04a5:
		dontchange = false;
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
	}

	private void UpdateCoefficients()
	{
		CurrentSuite.coefficients = new float[CurrentSuite.ProbCount];
		if (dgvProbs.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		float num = (float)CurrentProbabilityScroll.Value / 1000f;
		if (num < 1E-06f)
		{
			num = 0f;
		}
		float num2 = (float)(1.0 - (double)num);
		float num3 = 0f;
		int index = dgvProbs.SelectedRows[0].Index;
		int num4 = 0;
		if (0 < CurrentSuite.ProbCount)
		{
			do
			{
				if (num4 != index)
				{
					if ((bool)dgvProbs[7, num4].Value)
					{
						num2 = (float)((double)num2 - (double)pvalues[num4].prob);
					}
					else
					{
						num3 = (float)((double)pvalues[num4].prob + (double)num3);
					}
				}
				num4++;
			}
			while (num4 < CurrentSuite.ProbCount);
		}
		CurrentSuite.coefficients = GetCoefficientes(num3, num2, index);
	}

	private float[] GetCoefficientes(float old_balance, float new_balance, int changed_index)
	{
		float[] array = new float[CurrentSuite.ProbCount];
		if (old_balance > 0f)
		{
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					if (!(bool)dgvProbs[7, num].Value && num != changed_index)
					{
						float num2 = (float)((double)pvalues[num].prob / (double)old_balance);
						if (new_balance <= 0f)
						{
							num2 = 0f;
						}
						array[num] = num2;
					}
					num++;
				}
				while (num < (nint)array.LongLength);
			}
		}
		else
		{
			float num3 = (float)(1.0 / (double)(float)CurrentSuite.ProbCount);
			int num4 = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					array[num4] = num3;
					num4++;
				}
				while (num4 < (nint)array.LongLength);
			}
		}
		GC.KeepAlive(this);
		return array;
	}

	private void UpdateGraphicalProbs([MarshalAs(UnmanagedType.U1)] bool bResize)
	{
		RAE.RSGlobal.recurse_level_UpdateGraphicalProbs++;
		PROB_SUITE_EXTENDED currentSuite = CurrentSuite;
		if (currentSuite != null && currentSuite.ProbCount == dgvProbs.RowCount)
		{
			int num = clmProbGraphical.HeaderCell.Size.Width;
			int num2 = 0;
			if (0 < CurrentSuite.ProbCount)
			{
				while (RAE.RSGlobal.recurse_level_UpdateGraphicalProbs == RAE.RSGlobal.valid_recurse_level_UpdateGraphicalProbs)
				{
					if (!bResize)
					{
						float prob = pvalues[num2].prob;
						int num3 = 0;
						if (prob > 1E-06f)
						{
							num3 = (int)((double)(float)num * (double)prob - 2.0);
							num3 = ((num3 < 1) ? 1 : num3);
						}
						if ((int)dgvProbs[6, num2].Tag == num3)
						{
							goto IL_017c;
						}
					}
					float prob2 = pvalues[num2].prob;
					dgvProbs[6, num2].Value = global::RSGlobal.RSGlobal.DrawProgress(prob2, num, 32);
					float prob3 = pvalues[num2].prob;
					int num4 = 0;
					if (prob3 > 1E-06f)
					{
						num4 = (int)((double)(float)num * (double)prob3 - 2.0);
						num4 = ((num4 < 1) ? 1 : num4);
					}
					dgvProbs[6, num2].Tag = num4;
					goto IL_017c;
					IL_017c:
					num2++;
					if (num2 >= CurrentSuite.ProbCount)
					{
						break;
					}
				}
			}
		}
		RAE.RSGlobal.recurse_level_UpdateGraphicalProbs--;
		GC.KeepAlive(this);
	}

	private void ProbsEditor_Resize(object sender, EventArgs e)
	{
	}

	private void CurrentProbabilityScroll_MouseUp(object sender, MouseEventArgs e)
	{
	}

	private void Sort()
	{
		PROB_SUITE_EXTENDED currentSuite = CurrentSuite;
		if (currentSuite != null && !currentSuite.IsFixedSize)
		{
			List<PROB_VALUES> valuesList = (pvalues = PROB_VALUES.SortDesceding(pvalues));
			CurrentSuite.ValuesList = valuesList;
		}
	}

	private void dgvProbs_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		if (e.Column.Index == 5 || e.Column.Index == 6)
		{
			int rowIndex = e.RowIndex1;
			int rowIndex2 = e.RowIndex2;
			float num = (float)dgvProbs[5, rowIndex].Tag;
			float num2 = (float)dgvProbs[5, rowIndex2].Tag;
			if ((double)num > (double)num2)
			{
				e.SortResult = 1;
				e.Handled = true;
			}
			else if ((double)num < (double)num2)
			{
				e.SortResult = -1;
				e.Handled = true;
			}
			else
			{
				e.SortResult = 0;
			}
		}
		GC.KeepAlive(this);
	}

	private void dgvProbs_Sorted(object sender, EventArgs e)
	{
	}

	private void dgvProbs_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
	{
		if (e.Column.Index == 6)
		{
			UpdateGraphicalProbs(bResize: true);
		}
	}

	private void dgvProbs_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.ColumnIndex == 5 || e.ColumnIndex == 6)
		{
			SelectedSuiteChanged(sort: true);
		}
	}

	private void chkAutoSort_Click(object sender, EventArgs e)
	{
		if (chkAutoSort.Checked)
		{
			SelectedSuiteChanged(sort: true);
		}
	}

	private void cmdSetEqualsProbs_Click(object sender, EventArgs e)
	{
		if (dgvProbs.RowCount < 1)
		{
			GC.KeepAlive(this);
			return;
		}
		decimal num = CurrentSuite.ProbCount;
		float num2 = (float)(1m / num);
		float num3 = 0f;
		dontchange = true;
		int num4 = CurrentSuite.ProbCount - 1;
		if (num4 >= 0)
		{
			do
			{
				num3 = (float)((double)num3 + (double)num2);
				if (num4 == 0 && num3 != 1f)
				{
					num2 = (float)(1.0 - (double)num3 + (double)num2);
				}
				int numAfterDecimal = 2;
				if ((double)num2 < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string value = global::RSGlobal.RSGlobal.ToPercent(num2, numAfterDecimal);
				dgvProbs[5, num4].Value = value;
				pvalues[num4].prob = num2;
				num4--;
			}
			while (num4 >= 0);
		}
		if (dgvProbs.SelectedRows.Count > 0)
		{
			decimal value2 = RAE.RSGlobal.ToDecimalSafe(num2 * 100f);
			CurrentProbability.Value = value2;
			decimal num5 = 10m;
			decimal num6 = CurrentProbability.Value * num5;
			CurrentProbabilityScroll.Value = (int)num6;
		}
		dontchange = false;
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
		UpdateCoefficients();
	}

	private void CurrentProbabilityScroll_MouseDown(object sender, MouseEventArgs e)
	{
		decimal num = 0.99m;
		if (CurrentProbability.Value < num)
		{
			UpdateCoefficients();
		}
	}

	private void cmbProbsSuite_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			int index = (SuiteIndex = cmbProbsSuite.SelectedIndex);
			pvalues = (CurrentSuite = Suites[index]).ValuesList;
			SelectedSuiteChanged(chkAutoSort.Checked);
			GC.KeepAlive(this);
		}
	}

	private void SelectedSuiteChanged([MarshalAs(UnmanagedType.U1)] bool sort)
	{
		if (RAE.RSGlobal.antirecurse_SelectedSuiteChanged)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_SelectedSuiteChanged = true;
		try
		{
			if (sort)
			{
				Sort();
			}
			dontchange = true;
			dgvProbs.Rows.Clear();
			clmIcon.Visible = false;
			Color white = Color.White;
			txtNewValue.BackColor = white;
			if (CurrentSuite.IsItemPresent)
			{
				Color backColor = Color.FromArgb(225, 255, 225);
				txtNewValue.BackColor = backColor;
			}
			clmID.Visible = CurrentSuite.IsItemPresent;
			PROB_SUITE_EXTENDED currentSuite = CurrentSuite;
			byte b = (byte)((currentSuite.IsItemPresent || currentSuite.IsFixedSize) ? 1u : 0u);
			clmItemName.Visible = b != 0;
			byte b2 = ((!CurrentSuite.IsFixedSize) ? ((byte)1) : ((byte)0));
			cmdAdd.Enabled = b2 != 0;
			byte b3 = ((!CurrentSuite.IsFixedSize) ? ((byte)1) : ((byte)0));
			cmdDel.Enabled = b3 != 0;
			byte b4 = ((!CurrentSuite.IsFixedSize) ? ((byte)1) : ((byte)0));
			txtNewValue.Enabled = b4 != 0;
			byte b5 = ((!CurrentSuite.IsFixedSize) ? ((byte)1) : ((byte)0));
			cmdSort.Enabled = b5 != 0;
			byte b6 = ((CurrentSuite.FieldList[0].val1_f > 0) ? ((byte)1) : ((byte)0));
			clmValue1.Visible = b6 != 0;
			byte b7 = ((CurrentSuite.FieldList[0].val2_f > 0) ? ((byte)1) : ((byte)0));
			clmValue2.Visible = b7 != 0;
			if (clmValue1.Visible)
			{
				PROB_FIELDS pROB_FIELDS = CurrentSuite.FieldList[0];
				int num = l;
				clmValue1.HeaderText = eLC.GetOnlyFieldCaption(num, pROB_FIELDS.val1_f);
			}
			if (clmValue2.Visible)
			{
				PROB_FIELDS pROB_FIELDS2 = CurrentSuite.FieldList[0];
				int num2 = l;
				clmValue2.HeaderText = eLC.GetOnlyFieldCaption(num2, pROB_FIELDS2.val2_f);
			}
			for (int i = 0; i < pvalues.Count; i++)
			{
				AddRow(pvalues[i], i);
			}
			RefreshProbabilitiesStatus();
			dontchange = false;
			UpdateGraphicalProbs(bResize: true);
			dgvProbs_SelectionChanged(null, null);
		}
		catch (Exception e)
		{
			RAE.RSGlobal.ShowHandledException(e);
		}
		finally
		{
			RAE.RSGlobal.antirecurse_SelectedSuiteChanged = false;
		}
		GC.KeepAlive(this);
	}

	private void AddRow(PROB_VALUES values, int index)
	{
		if (values == null)
		{
			return;
		}
		string text = null;
		Image image = null;
		ITEMINFO iTEMINFO = null;
		PROB_SUITE_EXTENDED currentSuite = CurrentSuite;
		if (currentSuite.IsItemPresent)
		{
			clmItemName.Visible = true;
			int id = values.id;
			int[] availableLists = CurrentSuite.AvailableLists;
			ITEMPOS itemPos = eLC.FindItemPos(availableLists, id);
			iTEMINFO = eLC.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
			if (iTEMINFO != null)
			{
				text = iTEMINFO.name;
				if (string.IsNullOrWhiteSpace(iTEMINFO.IconName))
				{
					int num = iTEMINFO.pos.l;
					if (!eLC.IsIconsExist(num))
					{
						image = ICONS.UnknownIcon;
						goto IL_0161;
					}
				}
				clmIcon.Visible = true;
				image = eLC.GetIcon(iTEMINFO, 32);
			}
			else
			{
				image = ICONS.NopeIcon;
				text = ((values.id == 0) ? TextStorage.TEXTS._GetText(151, 1, null) : TextStorage.TEXTS._GetText(151, 0, null));
			}
		}
		else if (currentSuite.IsFixedSize)
		{
			PROB_FIELDS pROB_FIELDS = currentSuite.FieldList[index];
			string text2 = ":";
			int num2 = l;
			text = eLC.GetFieldName(num2, pROB_FIELDS.prob_f) + text2;
		}
		goto IL_0161;
		IL_0161:
		float prob = values.prob;
		int numAfterDecimal = 2;
		if ((double)prob < 0.0001)
		{
			numAfterDecimal = 4;
		}
		string text3 = global::RSGlobal.RSGlobal.ToPercent(prob, numAfterDecimal);
		object[] values2 = new object[8] { values.id, image, text, values.val1, values.val2, text3, null, false };
		dgvProbs.Rows.Add(values2);
		if (CurrentSuite.IsItemPresent)
		{
			if (iTEMINFO != null)
			{
				int rowIndex = dgvProbs.RowCount - 1;
				dgvProbs[2, rowIndex].Style.ForeColor = iTEMINFO.color;
			}
			else
			{
				Color red = Color.Red;
				int rowIndex2 = dgvProbs.RowCount - 1;
				dgvProbs[2, rowIndex2].Style.ForeColor = red;
			}
		}
		GC.KeepAlive(this);
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
			return;
		}
		int[] selectedElItems = CommonStorage.SelectedElItems;
		int num = 0;
		if (0 < (nint)selectedElItems.LongLength)
		{
			do
			{
				ItemPos.e = selectedElItems[num];
				List<PROB_SUITE_EXTENDED>.Enumerator enumerator = Suites.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						PROB_SUITE_EXTENDED current = enumerator.Current;
						int num2 = 0;
						if (0 < current.FieldCount)
						{
							do
							{
								PROB_FIELDS pROB_FIELDS = current.FieldList[num2];
								PROB_VALUES pROB_VALUES = ((num2 < current.ValuesList.Count) ? current.ValuesList[num2] : new PROB_VALUES());
								ITEMPOS itemPos = ItemPos;
								eLC.Lists[itemPos.l].elementValues[itemPos.e][pROB_FIELDS.prob_f] = pROB_VALUES.prob;
								int id_f = pROB_FIELDS.id_f;
								if (id_f > 0)
								{
									int id = pROB_VALUES.id;
									ITEMPOS itemPos2 = ItemPos;
									int e2 = itemPos2.e;
									int num3 = itemPos2.l;
									eLC.SetValue(num3, e2, id_f, id.ToString(), AutoSaveStage: false);
								}
								int val1_f = pROB_FIELDS.val1_f;
								if (val1_f > 0)
								{
									string val = pROB_VALUES.val1;
									ITEMPOS itemPos3 = ItemPos;
									int e3 = itemPos3.e;
									int num4 = itemPos3.l;
									eLC.SetValue(num4, e3, val1_f, val, AutoSaveStage: false);
								}
								int val2_f = pROB_FIELDS.val2_f;
								if (val2_f > 0)
								{
									string val2 = pROB_VALUES.val2;
									ITEMPOS itemPos4 = ItemPos;
									int e4 = itemPos4.e;
									int num5 = itemPos4.l;
									eLC.SetValue(num5, e4, val2_f, val2, AutoSaveStage: false);
								}
								num2++;
							}
							while (num2 < current.FieldCount);
						}
						if (current.ProbCount == 0)
						{
							PROB_FIELDS pROB_FIELDS2 = current.FieldList[0];
							ITEMPOS itemPos5 = ItemPos;
							eLC.Lists[itemPos5.l].elementValues[itemPos5.e][pROB_FIELDS2.prob_f] = 1f;
						}
					}
					while (enumerator.MoveNext());
				}
				ITEMPOS itemPos6 = ItemPos;
				eLC.ItemChanged(itemPos6.l, itemPos6.e);
				num++;
			}
			while (num < (nint)selectedElItems.LongLength);
		}
		Close();
	}

	private void txtNewValue_DoubleClick(object sender, EventArgs e)
	{
		CStorage.ResetBuffer();
		decimal value = txtNewValue.Value;
		int[] availableLists = CurrentSuite.AvailableLists;
		ITEMPOS iTEMPOS = eLC.FindItemPos(availableLists, (int)value);
		if (iTEMPOS != null)
		{
			ItemsWindow1.newitemlist = iTEMPOS.l;
			ItemsWindow1.newitemindex = iTEMPOS.e;
		}
		ItemsWindow1.newlistsindices = CurrentSuite.AvailableLists;
		ItemsWindow1.ShowDialog();
		if (CommonStorage.sData != null)
		{
			string text = "";
			if (CommonStorage.sData != text)
			{
				txtNewValue.Text = CommonStorage.sData;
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
