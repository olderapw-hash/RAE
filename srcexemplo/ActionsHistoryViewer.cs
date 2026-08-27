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
using UdE;

public class ActionsHistoryViewer : Form
{
	public struct CachedText
	{
		public string lists;

		public string items;

		public string fields;

		public string names;
	}

	public ItemsToolTip ItemsToolTip1;

	public eListCollection eLC;

	public ACTION_HISTORY AHistory;

	public CommonStorage CStorage;

	public Form ElementsWindow;

	public int OwnerStageIndex;

	public int SelectedStageIndex;

	public int StagesCount;

	public CachedText Cached;

	private DataGridView dgvActions;

	private Panel Content;

	private GroupBox grpData;

	private ToolTip toolTip;

	private Button cmdDefault;

	private TableLayoutPanel tblItems;

	private GroupBox grpDate;

	private DateTimePicker dtpDateEnd;

	private Label label7;

	private DateTimePicker dtpDateStart;

	private Label label6;

	private ComboBox cmbDateRange;

	private GroupBox groupBox1;

	private GroupBox groupBox3;

	private GroupBox groupBox2;

	private GroupBox groupBox4;

	private DataGridView dgvValues;

	private TextBox txtLists;

	private TableLayoutPanel tableLayoutPanel1;

	private TextBox txtBackupPath;

	private Button cmdUndo;

	private TextBox txtIDs;

	private TextBox txtFields;

	private TextBox txtItems;

	private Button cmdRedo;

	private Button cmdShowSubactions;

	private Button cmdRedoAction;

	private Button cmdLoadBackup;

	private Button cmdUndoAction;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewTextBoxColumn clmDate;

	private DataGridViewImageColumn clm;

	private DataGridViewTextBoxColumn clmAction;

	private ImageList imgActions;

	private Panel pnlSubactions;

	private TextBox txtSubstagesCaption;

	private Button cmdBack;

	private DataGridViewTextBoxColumn clmItemID;

	private DataGridViewTextBoxColumn clmField;

	private DataGridViewTextBoxColumn clmOldValue;

	private DataGridViewTextBoxColumn clmNewValue;

	private TextBox txtCaption;

	private IContainer components;

	public ActionsHistoryViewer(eListCollection eLC, CommonStorage CStorage, Form ElementsWindow, ItemsToolTip ItemsToolTip1)
	{
		try
		{
			InitializeComponent();
			this.eLC = eLC;
			AHistory = eLC.ActionsHistory;
			this.CStorage = CStorage;
			this.ElementsWindow = ElementsWindow;
			this.ItemsToolTip1 = ItemsToolTip1;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (CommonStorage.License.Special.TrialFunctionsMask == 1 && !CommonStorage.License.Special.AHistoryViewer)
			{
				string text = " [Trial]";
				Text += text;
			}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActionsHistoryViewer));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		this.dgvActions = new System.Windows.Forms.DataGridView();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clm = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Content = new System.Windows.Forms.Panel();
		this.grpDate = new System.Windows.Forms.GroupBox();
		this.pnlSubactions = new System.Windows.Forms.Panel();
		this.cmdBack = new System.Windows.Forms.Button();
		this.txtSubstagesCaption = new System.Windows.Forms.TextBox();
		this.dtpDateEnd = new System.Windows.Forms.DateTimePicker();
		this.label7 = new System.Windows.Forms.Label();
		this.dtpDateStart = new System.Windows.Forms.DateTimePicker();
		this.label6 = new System.Windows.Forms.Label();
		this.cmbDateRange = new System.Windows.Forms.ComboBox();
		this.tblItems = new System.Windows.Forms.TableLayoutPanel();
		this.grpData = new System.Windows.Forms.GroupBox();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.cmdRedo = new System.Windows.Forms.Button();
		this.cmdShowSubactions = new System.Windows.Forms.Button();
		this.cmdRedoAction = new System.Windows.Forms.Button();
		this.cmdLoadBackup = new System.Windows.Forms.Button();
		this.cmdUndoAction = new System.Windows.Forms.Button();
		this.txtBackupPath = new System.Windows.Forms.TextBox();
		this.cmdUndo = new System.Windows.Forms.Button();
		this.dgvValues = new System.Windows.Forms.DataGridView();
		this.clmItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmField = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmOldValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmNewValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.txtIDs = new System.Windows.Forms.TextBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.txtFields = new System.Windows.Forms.TextBox();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.txtItems = new System.Windows.Forms.TextBox();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.txtLists = new System.Windows.Forms.TextBox();
		this.txtCaption = new System.Windows.Forms.TextBox();
		this.cmdDefault = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.imgActions = new System.Windows.Forms.ImageList(this.components);
		((System.ComponentModel.ISupportInitialize)this.dgvActions).BeginInit();
		this.Content.SuspendLayout();
		this.grpDate.SuspendLayout();
		this.pnlSubactions.SuspendLayout();
		this.tblItems.SuspendLayout();
		this.grpData.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvValues).BeginInit();
		this.groupBox4.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.groupBox2.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.dgvActions.AllowDrop = true;
		this.dgvActions.AllowUserToAddRows = false;
		this.dgvActions.AllowUserToDeleteRows = false;
		this.dgvActions.BackgroundColor = System.Drawing.Color.White;
		this.dgvActions.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgvActions.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgvActions.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvActions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvActions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvActions.Columns.AddRange(this.clmID, this.clmDate, this.clm, this.clmAction);
		this.dgvActions.Dock = System.Windows.Forms.DockStyle.Fill;
		this.dgvActions.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		this.dgvActions.GridColor = System.Drawing.Color.Silver;
		this.dgvActions.Location = new System.Drawing.Point(3, 4);
		this.dgvActions.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvActions.MultiSelect = false;
		this.dgvActions.Name = "dgvActions";
		this.dgvActions.ReadOnly = true;
		this.dgvActions.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvActions.RowHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.dgvActions.RowHeadersVisible = false;
		this.dgvActions.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.dgvActions.RowsDefaultCellStyle = dataGridViewCellStyle2;
		this.dgvActions.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvActions.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvActions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvActions.ShowCellToolTips = false;
		this.dgvActions.Size = new System.Drawing.Size(449, 547);
		this.dgvActions.TabIndex = 0;
		this.dgvActions.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvActions_CellDoubleClick);
		this.dgvActions.SelectionChanged += new System.EventHandler(dgvActions_SelectionChanged);
		this.clmID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Gray;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle3;
		this.clmID.Frozen = true;
		this.clmID.HeaderText = "#";
		this.clmID.MinimumWidth = 6;
		this.clmID.Name = "clmID";
		this.clmID.ReadOnly = true;
		this.clmID.Width = 46;
		this.clmDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Consolas", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.clmDate.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmDate.HeaderText = "Date";
		this.clmDate.MinimumWidth = 6;
		this.clmDate.Name = "clmDate";
		this.clmDate.ReadOnly = true;
		this.clmDate.Width = 125;
		this.clm.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clm.HeaderText = "";
		this.clm.MinimumWidth = 6;
		this.clm.Name = "clm";
		this.clm.ReadOnly = true;
		this.clm.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clm.Width = 20;
		this.clmAction.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.clmAction.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmAction.HeaderText = "Action";
		this.clmAction.MinimumWidth = 6;
		this.clmAction.Name = "clmAction";
		this.clmAction.ReadOnly = true;
		this.clmAction.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.Content.Controls.Add(this.grpDate);
		this.Content.Controls.Add(this.tblItems);
		this.Content.Controls.Add(this.grpData);
		this.Content.Controls.Add(this.cmdDefault);
		this.Content.Dock = System.Windows.Forms.DockStyle.Fill;
		this.Content.Location = new System.Drawing.Point(0, 0);
		this.Content.Name = "Content";
		this.Content.Size = new System.Drawing.Size(1174, 561);
		this.Content.TabIndex = 81;
		this.grpDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.grpDate.Controls.Add(this.pnlSubactions);
		this.grpDate.Controls.Add(this.dtpDateEnd);
		this.grpDate.Controls.Add(this.label7);
		this.grpDate.Controls.Add(this.dtpDateStart);
		this.grpDate.Controls.Add(this.label6);
		this.grpDate.Controls.Add(this.cmbDateRange);
		this.grpDate.Location = new System.Drawing.Point(464, 3);
		this.grpDate.Name = "grpDate";
		this.grpDate.Size = new System.Drawing.Size(702, 52);
		this.grpDate.TabIndex = 83;
		this.grpDate.TabStop = false;
		this.grpDate.Text = "Time period";
		this.pnlSubactions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.pnlSubactions.Controls.Add(this.cmdBack);
		this.pnlSubactions.Controls.Add(this.txtSubstagesCaption);
		this.pnlSubactions.Location = new System.Drawing.Point(172, 15);
		this.pnlSubactions.Name = "pnlSubactions";
		this.pnlSubactions.Size = new System.Drawing.Size(523, 33);
		this.pnlSubactions.TabIndex = 147;
		this.pnlSubactions.Visible = false;
		this.cmdBack.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBack.Image = (System.Drawing.Image)resources.GetObject("cmdBack.Image");
		this.cmdBack.Location = new System.Drawing.Point(2, 5);
		this.cmdBack.Name = "cmdBack";
		this.cmdBack.Size = new System.Drawing.Size(33, 25);
		this.cmdBack.TabIndex = 36;
		this.cmdBack.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdBack, "Return to main actions");
		this.cmdBack.UseVisualStyleBackColor = true;
		this.cmdBack.Click += new System.EventHandler(cmdBack_Click);
		this.txtSubstagesCaption.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSubstagesCaption.Location = new System.Drawing.Point(39, 5);
		this.txtSubstagesCaption.Name = "txtSubstagesCaption";
		this.txtSubstagesCaption.ReadOnly = true;
		this.txtSubstagesCaption.Size = new System.Drawing.Size(478, 29);
		this.txtSubstagesCaption.TabIndex = 1;
		this.txtSubstagesCaption.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.dtpDateEnd.Enabled = false;
		this.dtpDateEnd.Location = new System.Drawing.Point(490, 21);
		this.dtpDateEnd.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.dtpDateEnd.MinDate = new System.DateTime(2016, 5, 1, 0, 0, 0, 0);
		this.dtpDateEnd.Name = "dtpDateEnd";
		this.dtpDateEnd.Size = new System.Drawing.Size(202, 25);
		this.dtpDateEnd.TabIndex = 146;
		this.dtpDateEnd.Value = new System.DateTime(2016, 6, 2, 0, 0, 0, 0);
		this.dtpDateEnd.ValueChanged += new System.EventHandler(dtpDateEnd_ValueChanged);
		this.label7.Location = new System.Drawing.Point(452, 22);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(29, 16);
		this.label7.TabIndex = 145;
		this.label7.Text = "to:";
		this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.dtpDateStart.Enabled = false;
		this.dtpDateStart.Location = new System.Drawing.Point(244, 20);
		this.dtpDateStart.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);
		this.dtpDateStart.MinDate = new System.DateTime(2016, 5, 1, 0, 0, 0, 0);
		this.dtpDateStart.Name = "dtpDateStart";
		this.dtpDateStart.Size = new System.Drawing.Size(202, 25);
		this.dtpDateStart.TabIndex = 144;
		this.dtpDateStart.Value = new System.DateTime(2016, 6, 1, 0, 0, 0, 0);
		this.dtpDateStart.ValueChanged += new System.EventHandler(dtpDateStart_ValueChanged);
		this.label6.Location = new System.Drawing.Point(172, 22);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(70, 16);
		this.label6.TabIndex = 143;
		this.label6.Text = "From:";
		this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmbDateRange.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbDateRange.FormattingEnabled = true;
		this.cmbDateRange.Items.AddRange(new object[6] { "Today", "Week", "Month", "All time", "Custom:", "Subactions" });
		this.cmbDateRange.Location = new System.Drawing.Point(9, 21);
		this.cmbDateRange.Name = "cmbDateRange";
		this.cmbDateRange.Size = new System.Drawing.Size(157, 25);
		this.cmbDateRange.TabIndex = 142;
		this.cmbDateRange.SelectedIndexChanged += new System.EventHandler(cmbDateRange_SelectedIndexChanged);
		this.tblItems.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tblItems.ColumnCount = 1;
		this.tblItems.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblItems.Controls.Add(this.dgvActions, 0, 0);
		this.tblItems.Location = new System.Drawing.Point(3, 3);
		this.tblItems.Name = "tblItems";
		this.tblItems.RowCount = 1;
		this.tblItems.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblItems.Size = new System.Drawing.Size(455, 555);
		this.tblItems.TabIndex = 113;
		this.grpData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpData.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.grpData.Controls.Add(this.tableLayoutPanel1);
		this.grpData.Controls.Add(this.dgvValues);
		this.grpData.Controls.Add(this.groupBox4);
		this.grpData.Controls.Add(this.groupBox3);
		this.grpData.Controls.Add(this.groupBox2);
		this.grpData.Controls.Add(this.groupBox1);
		this.grpData.Controls.Add(this.txtCaption);
		this.grpData.Location = new System.Drawing.Point(464, 57);
		this.grpData.Name = "grpData";
		this.grpData.Size = new System.Drawing.Size(702, 497);
		this.grpData.TabIndex = 73;
		this.grpData.TabStop = false;
		this.tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.tableLayoutPanel1.ColumnCount = 3;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33332f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334f));
		this.tableLayoutPanel1.Controls.Add(this.cmdRedo, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.cmdShowSubactions, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.cmdRedoAction, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.cmdLoadBackup, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.cmdUndoAction, 2, 1);
		this.tableLayoutPanel1.Controls.Add(this.txtBackupPath, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdUndo, 0, 1);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 401);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 3;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(692, 91);
		this.tableLayoutPanel1.TabIndex = 6;
		this.cmdRedo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdRedo.Location = new System.Drawing.Point(3, 63);
		this.cmdRedo.Name = "cmdRedo";
		this.cmdRedo.Size = new System.Drawing.Size(224, 25);
		this.cmdRedo.TabIndex = 8;
		this.cmdRedo.Text = "Return to state (after)";
		this.cmdRedo.UseVisualStyleBackColor = true;
		this.cmdRedo.Click += new System.EventHandler(cmdRedo_Click);
		this.cmdShowSubactions.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdShowSubactions.Enabled = false;
		this.cmdShowSubactions.Location = new System.Drawing.Point(233, 63);
		this.cmdShowSubactions.Name = "cmdShowSubactions";
		this.cmdShowSubactions.Size = new System.Drawing.Size(224, 25);
		this.cmdShowSubactions.TabIndex = 7;
		this.cmdShowSubactions.Text = "View subactions";
		this.cmdShowSubactions.UseVisualStyleBackColor = true;
		this.cmdShowSubactions.Click += new System.EventHandler(cmdShowSubactions_Click);
		this.cmdRedoAction.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdRedoAction.Location = new System.Drawing.Point(463, 63);
		this.cmdRedoAction.Name = "cmdRedoAction";
		this.cmdRedoAction.Size = new System.Drawing.Size(226, 25);
		this.cmdRedoAction.TabIndex = 6;
		this.cmdRedoAction.Text = "Return this action";
		this.cmdRedoAction.UseVisualStyleBackColor = true;
		this.cmdRedoAction.Click += new System.EventHandler(cmdRedoAction_Click);
		this.cmdLoadBackup.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdLoadBackup.Enabled = false;
		this.cmdLoadBackup.Location = new System.Drawing.Point(233, 33);
		this.cmdLoadBackup.Name = "cmdLoadBackup";
		this.cmdLoadBackup.Size = new System.Drawing.Size(224, 24);
		this.cmdLoadBackup.TabIndex = 5;
		this.cmdLoadBackup.Text = "Open Backup";
		this.cmdLoadBackup.UseVisualStyleBackColor = true;
		this.cmdLoadBackup.Click += new System.EventHandler(cmdLoadBackup_Click);
		this.cmdUndoAction.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdUndoAction.Location = new System.Drawing.Point(463, 33);
		this.cmdUndoAction.Name = "cmdUndoAction";
		this.cmdUndoAction.Size = new System.Drawing.Size(226, 24);
		this.cmdUndoAction.TabIndex = 4;
		this.cmdUndoAction.Text = "Undo this action";
		this.cmdUndoAction.UseVisualStyleBackColor = true;
		this.cmdUndoAction.Click += new System.EventHandler(cmdUndoAction_Click);
		this.txtBackupPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tableLayoutPanel1.SetColumnSpan(this.txtBackupPath, 3);
		this.txtBackupPath.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.txtBackupPath.Location = new System.Drawing.Point(3, 3);
		this.txtBackupPath.Name = "txtBackupPath";
		this.txtBackupPath.ReadOnly = true;
		this.txtBackupPath.Size = new System.Drawing.Size(686, 26);
		this.txtBackupPath.TabIndex = 2;
		this.txtBackupPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmdUndo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdUndo.Location = new System.Drawing.Point(3, 33);
		this.cmdUndo.Name = "cmdUndo";
		this.cmdUndo.Size = new System.Drawing.Size(224, 24);
		this.cmdUndo.TabIndex = 3;
		this.cmdUndo.Text = "Return to state (before)";
		this.cmdUndo.UseVisualStyleBackColor = true;
		this.cmdUndo.Click += new System.EventHandler(cmdUndo_Click);
		this.dgvValues.AllowDrop = true;
		this.dgvValues.AllowUserToAddRows = false;
		this.dgvValues.AllowUserToDeleteRows = false;
		this.dgvValues.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.dgvValues.BackgroundColor = System.Drawing.Color.White;
		this.dgvValues.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgvValues.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgvValues.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvValues.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvValues.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dgvValues.Columns.AddRange(this.clmItemID, this.clmField, this.clmOldValue, this.clmNewValue);
		this.dgvValues.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
		this.dgvValues.GridColor = System.Drawing.Color.Silver;
		this.dgvValues.Location = new System.Drawing.Point(6, 303);
		this.dgvValues.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvValues.Name = "dgvValues";
		this.dgvValues.ReadOnly = true;
		this.dgvValues.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvValues.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.dgvValues.RowHeadersVisible = false;
		this.dgvValues.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f);
		this.dgvValues.RowsDefaultCellStyle = dataGridViewCellStyle7;
		this.dgvValues.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvValues.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvValues.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvValues.ShowCellToolTips = false;
		this.dgvValues.Size = new System.Drawing.Size(692, 94);
		this.dgvValues.TabIndex = 5;
		this.toolTip.SetToolTip(this.dgvValues, "Double click to go to the element");
		this.dgvValues.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgvValues_CellDoubleClick);
		this.dgvValues.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgvValues_CellMouseMove);
		this.dgvValues.MouseLeave += new System.EventHandler(dgvValues_MouseLeave);
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Gray;
		this.clmItemID.DefaultCellStyle = dataGridViewCellStyle8;
		this.clmItemID.Frozen = true;
		this.clmItemID.HeaderText = "ID";
		this.clmItemID.MinimumWidth = 6;
		this.clmItemID.Name = "clmItemID";
		this.clmItemID.ReadOnly = true;
		this.clmItemID.Width = 50;
		this.clmField.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clmField.Frozen = true;
		this.clmField.HeaderText = "Field";
		this.clmField.MinimumWidth = 6;
		this.clmField.Name = "clmField";
		this.clmField.ReadOnly = true;
		this.clmField.Width = 150;
		this.clmOldValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmOldValue.HeaderText = "Old value";
		this.clmOldValue.MinimumWidth = 6;
		this.clmOldValue.Name = "clmOldValue";
		this.clmOldValue.ReadOnly = true;
		this.clmNewValue.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.clmNewValue.DefaultCellStyle = dataGridViewCellStyle9;
		this.clmNewValue.HeaderText = "New value";
		this.clmNewValue.MinimumWidth = 6;
		this.clmNewValue.Name = "clmNewValue";
		this.clmNewValue.ReadOnly = true;
		this.clmNewValue.Resizable = System.Windows.Forms.DataGridViewTriState.True;
		this.groupBox4.Controls.Add(this.txtIDs);
		this.groupBox4.Location = new System.Drawing.Point(6, 229);
		this.groupBox4.Name = "groupBox4";
		this.groupBox4.Size = new System.Drawing.Size(690, 70);
		this.groupBox4.TabIndex = 4;
		this.groupBox4.TabStop = false;
		this.groupBox4.Text = "List of changed IDs";
		this.txtIDs.Dock = System.Windows.Forms.DockStyle.Fill;
		this.txtIDs.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtIDs.Location = new System.Drawing.Point(3, 21);
		this.txtIDs.MaxLength = 1000000;
		this.txtIDs.Multiline = true;
		this.txtIDs.Name = "txtIDs";
		this.txtIDs.ReadOnly = true;
		this.txtIDs.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtIDs.Size = new System.Drawing.Size(684, 46);
		this.txtIDs.TabIndex = 3;
		this.txtIDs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtIDs.MouseLeave += new System.EventHandler(txtIDs_MouseLeave);
		this.txtIDs.MouseMove += new System.Windows.Forms.MouseEventHandler(txtIDs_MouseMove);
		this.groupBox3.Controls.Add(this.txtFields);
		this.groupBox3.Location = new System.Drawing.Point(6, 158);
		this.groupBox3.Name = "groupBox3";
		this.groupBox3.Size = new System.Drawing.Size(690, 65);
		this.groupBox3.TabIndex = 3;
		this.groupBox3.TabStop = false;
		this.groupBox3.Text = "List of changed fields (indices)";
		this.txtFields.Dock = System.Windows.Forms.DockStyle.Fill;
		this.txtFields.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtFields.Location = new System.Drawing.Point(3, 21);
		this.txtFields.MaxLength = 1000000;
		this.txtFields.Multiline = true;
		this.txtFields.Name = "txtFields";
		this.txtFields.ReadOnly = true;
		this.txtFields.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtFields.Size = new System.Drawing.Size(684, 41);
		this.txtFields.TabIndex = 3;
		this.txtFields.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFields.MouseLeave += new System.EventHandler(txtFields_MouseLeave);
		this.txtFields.MouseMove += new System.Windows.Forms.MouseEventHandler(txtFields_MouseMove);
		this.groupBox2.Controls.Add(this.txtItems);
		this.groupBox2.Location = new System.Drawing.Point(6, 96);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new System.Drawing.Size(690, 59);
		this.groupBox2.TabIndex = 2;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "List of changed (added, deleted) elements (indices)";
		this.txtItems.Dock = System.Windows.Forms.DockStyle.Fill;
		this.txtItems.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtItems.Location = new System.Drawing.Point(3, 21);
		this.txtItems.MaxLength = 1000000;
		this.txtItems.Multiline = true;
		this.txtItems.Name = "txtItems";
		this.txtItems.ReadOnly = true;
		this.txtItems.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtItems.Size = new System.Drawing.Size(684, 35);
		this.txtItems.TabIndex = 2;
		this.txtItems.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtItems.MouseLeave += new System.EventHandler(txtItems_MouseLeave);
		this.txtItems.MouseMove += new System.Windows.Forms.MouseEventHandler(txtItems_MouseMove);
		this.groupBox1.Controls.Add(this.txtLists);
		this.groupBox1.Location = new System.Drawing.Point(6, 47);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(690, 43);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Changed list";
		this.txtLists.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtLists.Location = new System.Drawing.Point(3, 15);
		this.txtLists.Name = "txtLists";
		this.txtLists.ReadOnly = true;
		this.txtLists.Size = new System.Drawing.Size(684, 26);
		this.txtLists.TabIndex = 1;
		this.txtLists.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCaption.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.txtCaption.Location = new System.Drawing.Point(6, 16);
		this.txtCaption.Name = "txtCaption";
		this.txtCaption.ReadOnly = true;
		this.txtCaption.Size = new System.Drawing.Size(690, 29);
		this.txtCaption.TabIndex = 0;
		this.txtCaption.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmdDefault.Location = new System.Drawing.Point(231, 307);
		this.cmdDefault.Name = "cmdDefault";
		this.cmdDefault.Size = new System.Drawing.Size(75, 23);
		this.cmdDefault.TabIndex = 83;
		this.cmdDefault.Text = "Default";
		this.cmdDefault.UseVisualStyleBackColor = true;
		this.imgActions.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imgActions.ImageStream");
		this.imgActions.TransparentColor = System.Drawing.Color.Transparent;
		this.imgActions.Images.SetKeyName(0, "substages");
		this.imgActions.Images.SetKeyName(1, "edit");
		this.imgActions.Images.SetKeyName(2, "add");
		this.imgActions.Images.SetKeyName(3, "delete");
		this.imgActions.Images.SetKeyName(4, "import");
		this.imgActions.Images.SetKeyName(5, "description");
		this.imgActions.Images.SetKeyName(6, "color");
		base.AcceptButton = this.cmdDefault;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(1174, 561);
		base.Controls.Add(this.Content);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.MinimumSize = new System.Drawing.Size(800, 600);
		base.Name = "ActionsHistoryViewer";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Universal Data Editor:: View history of changes elements.data";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(ActionsHistoryViewer_FormClosing);
		base.Shown += new System.EventHandler(ActionsHistoryViewer_Shown);
		((System.ComponentModel.ISupportInitialize)this.dgvActions).EndInit();
		this.Content.ResumeLayout(false);
		this.grpDate.ResumeLayout(false);
		this.pnlSubactions.ResumeLayout(false);
		this.pnlSubactions.PerformLayout();
		this.tblItems.ResumeLayout(false);
		this.grpData.ResumeLayout(false);
		this.grpData.PerformLayout();
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvValues).EndInit();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void dgvActions_SelectionChanged(object sender, EventArgs e)
	{
		txtLists.Text = "";
		txtCaption.Text = "";
		txtItems.Text = "";
		txtFields.Text = "";
		txtIDs.Text = "";
		txtBackupPath.Text = "";
		cmdLoadBackup.Enabled = false;
		cmdShowSubactions.Enabled = false;
		cmdRedo.Enabled = false;
		cmdUndo.Enabled = false;
		dgvValues.Rows.Clear();
		Cached = default(CachedText);
		string text = TextStorage.TEXTS._GetText(505, 0, null);
		int num;
		HISTORYSTAGE hISTORYSTAGE;
		if (dgvActions.SelectedRows.Count > 0)
		{
			grpData.Enabled = true;
			num = (SelectedStageIndex = (int)dgvActions.SelectedRows[0].Tag);
			if (cmbDateRange.SelectedIndex == 5)
			{
				hISTORYSTAGE = AHistory[OwnerStageIndex].SubStages[num];
				txtCaption.Text = AHistory.GetCaption(OwnerStageIndex, num, bSetDate: true);
				goto IL_0237;
			}
			if (num > 0 || AHistory.CurrentStageIndex > -1)
			{
				cmdUndo.Enabled = true;
			}
			if (num >= AHistory.History.Count - 1)
			{
				int num2 = AHistory.History.Count - 1;
				if (AHistory.CurrentStageIndex >= num2)
				{
					goto IL_020b;
				}
			}
			cmdRedo.Enabled = true;
			goto IL_020b;
		}
		grpData.Enabled = false;
		goto IL_0b0c;
		IL_020b:
		hISTORYSTAGE = AHistory[num];
		string caption = AHistory.GetCaption(num, -1, bSetDate: true);
		txtCaption.Text = caption;
		goto IL_0237;
		IL_0237:
		List<string> list = new List<string>();
		switch (hISTORYSTAGE.action)
		{
		case (AH_ACTIONS)8:
			cmdShowSubactions.Enabled = true;
			caption = TextStorage.TEXTS._GetText(507, 0, null);
			txtLists.Text = caption;
			break;
		default:
		{
			int[] listsindices = hISTORYSTAGE.listsindices;
			if (listsindices == null && hISTORYSTAGE.l <= -1)
			{
				break;
			}
			int l = hISTORYSTAGE.l;
			if (listsindices != null)
			{
				caption = ", ";
				txtLists.Text = string.Join(caption, global::RSGlobal.RSGlobal.IntArray2StringArray(listsindices));
			}
			else
			{
				caption = eLC.Lists[l].ListName;
				string text10 = "] ";
				txtLists.Text = string.Concat(string.Concat("[" + l, text10), caption);
			}
			listsindices = hISTORYSTAGE.itemsindices;
			if (listsindices == null)
			{
				break;
			}
			int num7 = listsindices[0];
			if ((nint)listsindices.LongLength == 1 && eLC.IsItemExist(new ITEMPOS(l, num7)))
			{
				string parsedItemName = eLC.GetParsedItemName(l, num7, bRealAddonName: true);
				caption = "] ";
				txtItems.Text = string.Concat(string.Concat("[" + num7, caption), parsedItemName);
			}
			else
			{
				string separator2 = ", ";
				txtItems.Text = string.Join(separator2, global::RSGlobal.RSGlobal.IntArray2StringArray(hISTORYSTAGE.itemsindices));
			}
			int f;
			int[] fieldsindices;
			if (hISTORYSTAGE.fieldsindices != null)
			{
				clmField.Width = 150;
				fieldsindices = hISTORYSTAGE.fieldsindices;
				f = fieldsindices[0];
				if ((nint)fieldsindices.LongLength == 1)
				{
					eListCollection eListCollection5 = eLC;
					string text11 = "] ";
					string text12 = "[";
					txtFields.Text = string.Concat(string.Concat(text12 + f, text11), eListCollection5.GetFieldName(l, f));
				}
				else
				{
					string separator3 = ", ";
					txtFields.Text = string.Join(separator3, global::RSGlobal.RSGlobal.IntArray2StringArray(fieldsindices));
				}
			}
			f = 0;
			fieldsindices = hISTORYSTAGE.itemsindices;
			string separator4;
			if (0 < (nint)fieldsindices.LongLength)
			{
				do
				{
					int num8 = fieldsindices[f];
					string text13 = text;
					ITEMPOS iTEMPOS3 = new ITEMPOS(l, num8);
					if (!eLC.IsItemExist(iTEMPOS3))
					{
						int num9 = num8;
						string text14 = TextStorage.TEXTS._GetText(151, 0, null);
						string text15 = "] ";
						string text16 = "^ff0000[";
						list.Add(string.Concat(string.Concat(text16 + num9, text15), text14));
						iTEMPOS3 = null;
					}
					else
					{
						text13 = eLC.GetItemID(iTEMPOS3);
						ITEMINFO itemInfo2 = eLC.GetItemInfo(iTEMPOS3, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
						int num10 = num8;
						string name2 = itemInfo2.name;
						string text17 = "] ";
						string text18 = "[";
						list.Add(string.Concat(string.Concat(string.Concat(RSCommon.Color2ColorTag(itemInfo2.color) + text18, num10.ToString()), text17), name2));
					}
					if (hISTORYSTAGE.fieldsindices != null)
					{
						List<string> list2 = new List<string>();
						int num11 = 0;
						int[] fieldsindices2 = hISTORYSTAGE.fieldsindices;
						if (0 < (nint)fieldsindices2.LongLength)
						{
							do
							{
								int num12 = fieldsindices2[num11];
								string fieldName = eLC.GetFieldName(l, num12);
								string value = eList.GetValue(hISTORYSTAGE.values_old[f][num11], eLC.Lists[l].elementTypes[num12], roundTrip: false);
								string text19 = value;
								object[][] values_new = hISTORYSTAGE.values_new;
								if (values_new != null)
								{
									text19 = eList.GetValue(values_new[f][num11], eLC.Lists[l].elementTypes[num12], roundTrip: false);
								}
								object[] values = new object[4]
								{
									text13,
									fieldName + ":",
									value,
									text19
								};
								dgvValues.Rows.Add(values);
								int index2;
								if (iTEMPOS3 != null)
								{
									index2 = dgvValues.RowCount - 1;
									dgvValues.Rows[index2].Tag = iTEMPOS3;
								}
								index2 = dgvValues.RowCount - 1;
								dgvValues[1, index2].Tag = num12;
								if (Cached.fields == null && list2.Count < 40)
								{
									int num13 = num12;
									string text20 = "] ";
									string text21 = "[";
									list2.Add(string.Concat(string.Concat(text21 + num13, text20), fieldName));
								}
								else if (list2.Count == 40)
								{
									list2.Add("...");
								}
								num11++;
								fieldsindices2 = hISTORYSTAGE.fieldsindices;
							}
							while (num11 < (nint)fieldsindices2.LongLength);
						}
						separator4 = "\r\n";
						Cached.fields = string.Join(separator4, list2.ToArray());
					}
					f++;
					fieldsindices = hISTORYSTAGE.itemsindices;
				}
				while (f < (nint)fieldsindices.LongLength);
			}
			separator4 = "\r\n";
			Cached.names = string.Join(separator4, list.ToArray());
			break;
		}
		case (AH_ACTIONS)6:
		case (AH_ACTIONS)7:
		{
			clmField.Width = 0;
			int id = hISTORYSTAGE.IDs[0];
			eListCollection eListCollection2 = eLC;
			ITEMPOS iTEMPOS = eListCollection2.FindItemPos(eListCollection2.GetLists(ItemType.Matter), id);
			if ((nint)hISTORYSTAGE.IDs.LongLength == 1 && eLC.IsItemExist(iTEMPOS))
			{
				eListCollection eListCollection3 = eLC;
				string text2 = "] ";
				id = hISTORYSTAGE.IDs[0];
				string text3 = "[";
				txtIDs.Text = string.Concat(string.Concat(text3 + id, text2), eListCollection3.GetParsedItemName(iTEMPOS));
			}
			else
			{
				string separator = ", ";
				txtIDs.Text = string.Join(separator, global::RSGlobal.RSGlobal.IntArray2StringArray(hISTORYSTAGE.IDs));
			}
			id = 0;
			int[] iDs = hISTORYSTAGE.IDs;
			string name;
			if (0 < (nint)iDs.LongLength)
			{
				do
				{
					int num3 = iDs[id];
					eListCollection eListCollection4 = eLC;
					ITEMPOS iTEMPOS2 = eListCollection4.FindItemPos(eListCollection4.GetLists(ItemType.Matter), num3);
					string text4;
					string text5;
					if (hISTORYSTAGE.action != (AH_ACTIONS)7)
					{
						text4 = CommonStorage.PWColor2String(hISTORYSTAGE.colors_old[id]);
						text5 = CommonStorage.PWColor2String(hISTORYSTAGE.color_new);
					}
					else
					{
						text4 = global::RSGlobal.RSGlobal.rn2CrLF(hISTORYSTAGE.descriptions_old[id]);
						text5 = global::RSGlobal.RSGlobal.rn2CrLF(hISTORYSTAGE.descriptions_new[id]);
					}
					object[] array = new object[4];
					int num4 = num3;
					array[0] = num4.ToString();
					array[1] = "";
					array[2] = text4;
					array[3] = text5;
					dgvValues.Rows.Add(array);
					if (eLC.IsItemExist(iTEMPOS2))
					{
						int index = dgvValues.RowCount - 1;
						dgvValues.Rows[index].Tag = iTEMPOS2;
						ITEMINFO itemInfo = eLC.GetItemInfo(iTEMPOS2, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
						int num5 = num3;
						name = itemInfo.name;
						string text6 = "] ";
						string text7 = "[";
						list.Add(string.Concat(string.Concat(string.Concat(RSCommon.Color2ColorTag(itemInfo.color) + text7, num5.ToString()), text6), name));
					}
					else
					{
						int num6 = num3;
						name = TextStorage.TEXTS._GetText(151, 0, null);
						string text8 = "] ";
						string text9 = "^ff0000[";
						list.Add(string.Concat(string.Concat(text9 + num6, text8), name));
					}
					id++;
					iDs = hISTORYSTAGE.IDs;
				}
				while (id < (nint)iDs.LongLength);
			}
			name = "\r\n";
			Cached.names = string.Join(name, list.ToArray());
			break;
		}
		}
		string backupFileName = hISTORYSTAGE.BackupFileName;
		if (backupFileName != null)
		{
			txtBackupPath.Text = backupFileName;
			cmdLoadBackup.Enabled = true;
		}
		goto IL_0b0c;
		IL_0b0c:
		GC.KeepAlive(this);
	}

	private void cmbDateRange_SelectedIndexChanged(object sender, EventArgs e)
	{
		dtpDateStart.Enabled = false;
		dtpDateEnd.Enabled = false;
		pnlSubactions.Visible = false;
		switch (cmbDateRange.SelectedIndex)
		{
		case 0:
			SetActionsDateRange(1);
			break;
		case 1:
			SetActionsDateRange(7);
			break;
		case 2:
			SetActionsDateRange(31);
			break;
		case 3:
			SetActionsDateRange(0);
			break;
		case 4:
			dgvActions.Rows.Clear();
			dtpDateStart.Enabled = true;
			dtpDateEnd.Enabled = true;
			dtpDateStart_ValueChanged(null, null);
			break;
		case 5:
			if (OwnerStageIndex > -1)
			{
				pnlSubactions.Visible = true;
				int ownerStageIndex = OwnerStageIndex;
				string caption = AHistory.GetCaption(ownerStageIndex, -1, bSetDate: false);
				txtSubstagesCaption.Text = caption;
				SetActionsDateRange(0);
			}
			else
			{
				cmbDateRange.SelectedIndex = 0;
			}
			break;
		}
		dgvActions.Focus();
		GC.KeepAlive(this);
	}

	private void SetActionsDateRange(int iDays, uint timestamp_min, uint timestamp_max)
	{
		if (RAE.RSGlobal.antirecurse_SetActionsDateRange)
		{
			return;
		}
		RAE.RSGlobal.antirecurse_SetActionsDateRange = true;
		Cursor = Cursors.AppStarting;
		if (AHistory?.History == null)
		{
			dgvActions.Rows.Clear();
			Cursor = Cursors.Default;
			RAE.RSGlobal.antirecurse_SetActionsDateRange = false;
			GC.KeepAlive(this);
			return;
		}
		StagesCount = AHistory.History.Count;
		dgvActions.Rows.Clear();
		int num = (int)global::RSGlobal.RSGlobal.DateTime2Timestamp(DateTime.UtcNow);
		uint num2 = (uint)(iDays * 86400);
		List<DataGridViewRow> list = new List<DataGridViewRow>();
		List<HISTORYSTAGE> list2 = ((cmbDateRange.SelectedIndex != 5) ? AHistory.History : AHistory.GetSubstages(OwnerStageIndex));
		if (list2 == null)
		{
			dgvActions.Rows.Clear();
			Cursor = Cursors.Default;
			RAE.RSGlobal.antirecurse_SetActionsDateRange = false;
			GC.KeepAlive(this);
			return;
		}
		int num3 = list2.Count - 1;
		if (num3 >= 0)
		{
			do
			{
				bool flag;
				if (iDays <= -1)
				{
					int num4 = ((list2[num3].TimeStamp >= timestamp_min && list2[num3].TimeStamp <= timestamp_max) ? 1 : 0);
					flag = (byte)num4 != 0;
				}
				else
				{
					int num5 = ((iDays == 0 || (uint)(num - (int)list2[num3].TimeStamp) <= num2) ? 1 : 0);
					flag = (byte)num5 != 0;
				}
				if (flag)
				{
					DataGridViewRow dataGridViewRow = new DataGridViewRow();
					Image value;
					switch (list2[num3].action)
					{
					case AH_ACTIONS.Update:
					{
						string key5 = "add";
						value = imgActions.Images[key5];
						break;
					}
					case (AH_ACTIONS)4:
					{
						string key4 = "delete";
						value = imgActions.Images[key4];
						break;
					}
					case (AH_ACTIONS)6:
					{
						string key7 = "color";
						value = imgActions.Images[key7];
						break;
					}
					case (AH_ACTIONS)7:
					{
						string key6 = "description";
						value = imgActions.Images[key6];
						break;
					}
					case (AH_ACTIONS)5:
					case (AH_ACTIONS)8:
						if (list2[num3].CaptionIndex == 148)
						{
							string key2 = "import";
							value = imgActions.Images[key2];
						}
						else
						{
							string key3 = "substages";
							value = imgActions.Images[key3];
						}
						break;
					default:
					{
						string key = "edit";
						value = imgActions.Images[key];
						break;
					}
					}
					dataGridViewRow.Resizable = DataGridViewTriState.False;
					dataGridViewRow.Tag = num3;
					dataGridViewRow.CreateCells(dgvActions);
					dataGridViewRow.Cells[0].Value = num3;
					dataGridViewRow.Cells[2].Value = value;
					if (list2[num3].action == (AH_ACTIONS)8)
					{
						DataGridView dataGridView = dgvActions;
						dataGridViewRow.Cells[3].Style.Font = new Font(dataGridView.RowTemplate.DefaultCellStyle.Font, FontStyle.Bold);
					}
					list2[num3].CachedCaption = null;
					if (list2[num3].IsSubStage)
					{
						DateTime dateTime = global::RSGlobal.RSGlobal.Timestamp2DateTime(AHistory[OwnerStageIndex].TimeStamp).ToLocalTime();
						string text = "dd.MM HH:mm:ss";
						dataGridViewRow.Cells[1].Value = dateTime.ToString(text);
						int ownerStageIndex = OwnerStageIndex;
						ACTION_HISTORY aHistory = AHistory;
						dataGridViewRow.Cells[3].Value = aHistory.GetCaption(ownerStageIndex, num3, bSetDate: false);
					}
					else
					{
						DateTime dateTime2 = global::RSGlobal.RSGlobal.Timestamp2DateTime(list2[num3].TimeStamp).ToLocalTime();
						string text2 = "dd.MM HH:mm:ss";
						dataGridViewRow.Cells[1].Value = dateTime2.ToString(text2);
						string caption = AHistory.GetCaption(num3, -1, bSetDate: false);
						dataGridViewRow.Cells[3].Value = caption;
					}
					list.Add(dataGridViewRow);
				}
				num3--;
			}
			while (num3 >= 0);
		}
		dgvActions.Rows.AddRange(list.ToArray());
		RefreshActionsColor();
		Cursor = Cursors.Default;
		RAE.RSGlobal.antirecurse_SetActionsDateRange = false;
		GC.KeepAlive(this);
	}

	private void SetActionsDateRange(int iDays)
	{
		if (iDays >= 0)
		{
			SetActionsDateRange(iDays, 0u, 0u);
		}
	}

	private void SetActionsDateRange(DateTime DateStart, DateTime DateEnd)
	{
		uint timestamp_max = global::RSGlobal.RSGlobal.DateTime2Timestamp(DateEnd) + 86400;
		SetActionsDateRange(-1, global::RSGlobal.RSGlobal.DateTime2Timestamp(DateStart), timestamp_max);
		GC.KeepAlive(this);
	}

	private void dtpDateStart_ValueChanged(object sender, EventArgs e)
	{
		DateTime value = dtpDateStart.Value;
		dtpDateEnd.MinDate = value;
		DateTime dateEnd = dtpDateEnd.Value.Date.ToUniversalTime();
		DateTime dateStart = dtpDateStart.Value.Date.ToUniversalTime();
		SetActionsDateRange(dateStart, dateEnd);
		GC.KeepAlive(this);
	}

	private void dtpDateEnd_ValueChanged(object sender, EventArgs e)
	{
		DateTime value = dtpDateEnd.Value;
		dtpDateStart.MaxDate = value;
		DateTime dateEnd = dtpDateEnd.Value.Date.ToUniversalTime();
		DateTime dateStart = dtpDateStart.Value.Date.ToUniversalTime();
		SetActionsDateRange(dateStart, dateEnd);
		GC.KeepAlive(this);
	}

	private void ActionsHistoryViewer_Shown(object sender, EventArgs e)
	{
		if (RAE.RSGlobal.antirecurse_SelectStage)
		{
			List<HISTORYSTAGE> history = AHistory.History;
			if (history != null && history.Count != 0)
			{
				SelectStage(AHistory.CurrentStageIndex);
			}
		}
		else
		{
			RefreshStagesList();
		}
		dgvActions.Focus();
		RAE.RSGlobal.antirecurse_SelectStage = false;
		GC.KeepAlive(this);
	}

	public void SelectStage(int Index)
	{
		if (StagesCount != AHistory.History.Count)
		{
			RefreshStagesList();
		}
		uint num = global::RSGlobal.RSGlobal.DateTime2Timestamp(DateTime.UtcNow);
		Index = ((Index >= 0) ? Index : 0);
		int timeStamp = (int)AHistory[Index].TimeStamp;
		int num2 = (int)num - timeStamp;
		if (num2 < 86400)
		{
			cmbDateRange.SelectedIndex = 0;
		}
		else if (num2 < 604800)
		{
			cmbDateRange.SelectedIndex = 1;
		}
		else if (num2 < 2592000)
		{
			cmbDateRange.SelectedIndex = 2;
		}
		else
		{
			cmbDateRange.SelectedIndex = 3;
		}
		OwnerStageIndex = -1;
		int num3 = 0;
		if (0 < dgvActions.RowCount)
		{
			do
			{
				if ((int)dgvActions.Rows[num3].Tag == Index)
				{
					dgvActions.CurrentCell = dgvActions[1, num3];
					dgvActions.Rows[num3].Selected = true;
				}
				num3++;
			}
			while (num3 < dgvActions.RowCount);
		}
		GC.KeepAlive(this);
	}

	private void dgvActions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (cmbDateRange.SelectedIndex == 5)
		{
			GC.KeepAlive(this);
			return;
		}
		if (e.RowIndex < 0)
		{
			GC.KeepAlive(this);
			return;
		}
		int num = (int)dgvActions.Rows[e.RowIndex].Tag;
		if (AHistory.GetSubstages(num) != null)
		{
			OwnerStageIndex = num;
			cmbDateRange.SelectedIndex = 5;
		}
		GC.KeepAlive(this);
	}

	private void cmdShowSubactions_Click(object sender, EventArgs e)
	{
		if (cmbDateRange.SelectedIndex == 5)
		{
			GC.KeepAlive(this);
			return;
		}
		int num = (int)dgvActions.SelectedRows[0].Tag;
		if (AHistory.GetSubstages(num) != null)
		{
			OwnerStageIndex = num;
			cmbDateRange.SelectedIndex = 5;
		}
		GC.KeepAlive(this);
	}

	private void cmdBack_Click(object sender, EventArgs e)
	{
		SelectStage(OwnerStageIndex);
	}

	private void cmdLoadBackup_Click(object sender, EventArgs e)
	{
		if (File.Exists(txtBackupPath.Text))
		{
			global::RSGlobal.RSGlobal.ShellP(txtBackupPath.Text);
		}
		else
		{
			object[] vars = new object[1] { txtBackupPath.Text };
			TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		}
		GC.KeepAlive(this);
	}

	private void txtItems_MouseMove(object sender, MouseEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(txtItems.Text))
		{
			string names = Cached.names;
			if (names != null && names.Length < 100)
			{
				IntPtr handle = ((Control)sender).Handle;
				ItemsToolTip1.ShowToolTip(handle, Cached.names);
			}
		}
		GC.KeepAlive(this);
	}

	private void txtItems_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void txtFields_MouseMove(object sender, MouseEventArgs e)
	{
		if (Cached.fields != null)
		{
			IntPtr handle = ((Control)sender).Handle;
			ItemsToolTip1.ShowToolTip(handle, Cached.fields);
		}
		GC.KeepAlive(this);
	}

	private void txtFields_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void txtIDs_MouseMove(object sender, MouseEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(txtIDs.Text))
		{
			string names = Cached.names;
			if (names != null && names.Length < 100)
			{
				IntPtr handle = ((Control)sender).Handle;
				ItemsToolTip1.ShowToolTip(handle, Cached.names);
			}
		}
		GC.KeepAlive(this);
	}

	private void txtIDs_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void dgvValues_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
	{
		int rowIndex = e.RowIndex;
		if (e.ColumnIndex <= 1 && rowIndex > -1 && dgvValues.Rows[rowIndex].Tag != null)
		{
			ITEMPOS iTEMPOS = (ITEMPOS)dgvValues.Rows[rowIndex].Tag;
			if (eLC.IsItemExist(iTEMPOS))
			{
				if (HINTS.ToolTipWindow != null)
				{
					HINTS.ShowElementToolTip(((Control)sender).Handle, iTEMPOS, IsShopPrice: false, bUnlimited: false, null);
				}
				else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
				{
					HINTS.ToolTipWindow.SmoothHide();
				}
			}
		}
		else if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void dgvValues_MouseLeave(object sender, EventArgs e)
	{
		if (HINTS.ToolTipWindow != null && !HINTS.ToolTipWindow.bHiding && ItemsToolTip1.Visible)
		{
			HINTS.ToolTipWindow.SmoothHide();
		}
		GC.KeepAlive(this);
	}

	private void dgvValues_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = e.RowIndex;
		if (rowIndex > -1 && dgvValues.Rows[rowIndex].Tag != null)
		{
			ITEMPOS iTEMPOS = (ITEMPOS)dgvValues.Rows[rowIndex].Tag;
			if (dgvValues[1, rowIndex].Tag != null)
			{
				int wparam = (int)dgvValues[1, rowIndex].Tag;
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_FIELD_SET_ITEM, iTEMPOS.l, iTEMPOS.e);
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_FIELD_SET_FIELD, wparam, 0);
			}
			else
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_LIST, iTEMPOS.l, 0);
				IntPtr objectPointer = global::RSGlobal.RSGlobal.GetObjectPointer(new int[1] { iTEMPOS.e });
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_SELECT_ITEMS_SET_ITEMS, new int[1] { iTEMPOS.e }.Length, objectPointer);
			}
		}
		GC.KeepAlive(this);
	}

	private void cmdUndo_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.AppStarting;
		int selectedStageIndex = SelectedStageIndex;
		int currentStageIndex = AHistory.CurrentStageIndex;
		if (selectedStageIndex <= currentStageIndex)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_UNDO_ACTION, SelectedStageIndex, 0);
		}
		else if (selectedStageIndex - currentStageIndex > 1)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_REDO_ACTION, SelectedStageIndex - 1, 0);
		}
		int selectedStageIndex2 = SelectedStageIndex;
		if (selectedStageIndex2 > 0)
		{
			SelectStage(selectedStageIndex2 - 1);
		}
		else
		{
			cmdUndo.Enabled = false;
		}
		RefreshActionsColor();
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void cmdRedo_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.AppStarting;
		int selectedStageIndex = SelectedStageIndex;
		int currentStageIndex = AHistory.CurrentStageIndex;
		if (selectedStageIndex > currentStageIndex)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_REDO_ACTION, SelectedStageIndex, 0);
		}
		else if (currentStageIndex - selectedStageIndex > 1)
		{
			global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_UNDO_ACTION, SelectedStageIndex + 1, 0);
		}
		int num = AHistory.History.Count - 1;
		int selectedStageIndex2 = SelectedStageIndex;
		if (selectedStageIndex2 < num)
		{
			SelectStage(selectedStageIndex2 + 1);
		}
		else
		{
			cmdRedo.Enabled = false;
		}
		RefreshActionsColor();
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void cmdUndoAction_Click(object sender, EventArgs e)
	{
		if (TextStorage.TEXTS.ShowQuestionMessage(508) == DialogResult.Yes)
		{
			Cursor = Cursors.AppStarting;
			if (cmbDateRange.SelectedIndex != 5)
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_UNDO_ACTION, SelectedStageIndex, 1);
			}
			else
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_UNDO_SUBACTION, OwnerStageIndex, SelectedStageIndex);
			}
			Cursor = Cursors.Default;
		}
		GC.KeepAlive(this);
	}

	private void cmdRedoAction_Click(object sender, EventArgs e)
	{
		if (TextStorage.TEXTS.ShowQuestionMessage(508) == DialogResult.Yes)
		{
			Cursor = Cursors.AppStarting;
			if (cmbDateRange.SelectedIndex != 5)
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_REDO_ACTION, SelectedStageIndex, 1);
			}
			else
			{
				global::RSGlobal.RSGlobal.SendMessage(ElementsWindow.Handle, global::RSGlobal.RSGlobal.WM_UDE_REDO_SUBACTION, OwnerStageIndex, SelectedStageIndex);
			}
			Cursor = Cursors.Default;
		}
		GC.KeepAlive(this);
	}

	public void RefreshActionsColor()
	{
		if (cmbDateRange.SelectedIndex != 5)
		{
			int num = 0;
			if (0 < dgvActions.RowCount)
			{
				do
				{
					if ((int)dgvActions.Rows[num].Tag > AHistory.CurrentStageIndex)
					{
						Color silver = Color.Silver;
						dgvActions[3, num].Style.ForeColor = silver;
					}
					else
					{
						Color black = Color.Black;
						dgvActions[3, num].Style.ForeColor = black;
					}
					num++;
				}
				while (num < dgvActions.RowCount);
			}
		}
		GC.KeepAlive(this);
	}

	public void RefreshStagesList()
	{
		int selectedIndex = cmbDateRange.SelectedIndex;
		cmbDateRange.SelectedIndex = -1;
		cmbDateRange.SelectedIndex = selectedIndex;
		GC.KeepAlive(this);
	}

	private void ActionsHistoryViewer_FormClosing(object sender, FormClosingEventArgs e)
	{
		e.Cancel = true;
		Hide();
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
