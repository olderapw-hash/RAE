using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class JoinWindow : Form
{
	private enum ImportType
	{
		AllLists,
		OnlySpecified,
		OnlyNpcTalk
	}

	private eListCollection eLC;

	private CommonStorage CStorage;

	private bool bSuccess = false;

	private CheckBox chkIsLocalization;

	private ToolTip toolTip;

	private TextBox txtLists;

	private ComboBox cmbLists;

	private GroupBox grpLocalization;

	private CheckBox chkCheckOldFields;

	private Button cmdBrowseElements3;

	private TextBox txtElements3;

	private CheckBox chkSkipNPCTalk;

	private bool IsLocalization;

	private Label label1;

	private TextBox textBox_ElementFile;

	private Button cmdBrowse;

	private Button cmdcancel;

	private Button cmdok;

	private RadioButton optStringFields;

	private RadioButton optSpecificFields;

	private RadioButton optAllFields;

	private CheckBox chkAddNewItems;

	private GroupBox grpImportSettings;

	private GroupBox grpParametersImportedFields;

	private NumericUpDown LastFieldIndex;

	private NumericUpDown FirstFieldIndex;

	private Label label3;

	private Label label2;

	private RadioButton optNothingFields;

	private ProgressBar progressBar1;

	private ProgressBar progressBar2;

	private IContainer components;

	private GAMES Game;

	public JoinWindow(eListCollection ref_eLC, CommonStorage CStorage, int SelectedList, [MarshalAs(UnmanagedType.U1)] bool ref_IsLocalization)
	{
		try
		{
			InitializeComponent();
			eLC = ref_eLC;
			this.CStorage = CStorage;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (SelectedList > -1)
			{
				eList eList2 = eLC.Lists[SelectedList];
				string text = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
				txtLists.Text = text;
			}
			cmbLists.SelectedIndex = 0;
			IsLocalization = ref_IsLocalization;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(JoinWindow));
		this.label1 = new System.Windows.Forms.Label();
		this.textBox_ElementFile = new System.Windows.Forms.TextBox();
		this.cmdBrowse = new System.Windows.Forms.Button();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdok = new System.Windows.Forms.Button();
		this.optStringFields = new System.Windows.Forms.RadioButton();
		this.optSpecificFields = new System.Windows.Forms.RadioButton();
		this.optAllFields = new System.Windows.Forms.RadioButton();
		this.chkAddNewItems = new System.Windows.Forms.CheckBox();
		this.grpImportSettings = new System.Windows.Forms.GroupBox();
		this.cmbLists = new System.Windows.Forms.ComboBox();
		this.txtLists = new System.Windows.Forms.TextBox();
		this.grpParametersImportedFields = new System.Windows.Forms.GroupBox();
		this.optNothingFields = new System.Windows.Forms.RadioButton();
		this.LastFieldIndex = new System.Windows.Forms.NumericUpDown();
		this.FirstFieldIndex = new System.Windows.Forms.NumericUpDown();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.grpLocalization = new System.Windows.Forms.GroupBox();
		this.chkSkipNPCTalk = new System.Windows.Forms.CheckBox();
		this.chkCheckOldFields = new System.Windows.Forms.CheckBox();
		this.cmdBrowseElements3 = new System.Windows.Forms.Button();
		this.txtElements3 = new System.Windows.Forms.TextBox();
		this.chkIsLocalization = new System.Windows.Forms.CheckBox();
		this.progressBar1 = new System.Windows.Forms.ProgressBar();
		this.progressBar2 = new System.Windows.Forms.ProgressBar();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.grpImportSettings.SuspendLayout();
		this.grpParametersImportedFields.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.LastFieldIndex).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.FirstFieldIndex).BeginInit();
		this.grpLocalization.SuspendLayout();
		base.SuspendLayout();
		System.Drawing.Point location = new System.Drawing.Point(8, 11);
		this.label1.Location = location;
		this.label1.Name = "label1";
		System.Drawing.Size size = new System.Drawing.Size(148, 16);
		this.label1.Size = size;
		this.label1.TabIndex = 0;
		this.label1.Text = "Attached file:";
		this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.textBox_ElementFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location2 = new System.Drawing.Point(162, 9);
		this.textBox_ElementFile.Location = location2;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.textBox_ElementFile.Margin = margin;
		this.textBox_ElementFile.Name = "textBox_ElementFile";
		System.Drawing.Size size2 = new System.Drawing.Size(323, 22);
		this.textBox_ElementFile.Size = size2;
		this.textBox_ElementFile.TabIndex = 5;
		this.cmdBrowse.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowse.Image = (System.Drawing.Image)resources.GetObject("cmdBrowse.Image");
		this.cmdBrowse.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location3 = new System.Drawing.Point(493, 9);
		this.cmdBrowse.Location = location3;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowse.Margin = margin2;
		this.cmdBrowse.Name = "cmdBrowse";
		System.Drawing.Size size3 = new System.Drawing.Size(88, 22);
		this.cmdBrowse.Size = size3;
		this.cmdBrowse.TabIndex = 6;
		this.cmdBrowse.Text = "Browse...";
		this.cmdBrowse.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowse.UseVisualStyleBackColor = true;
		this.cmdBrowse.Click += new System.EventHandler(click_BrowseEL);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location4 = new System.Drawing.Point(299, 356);
		this.cmdcancel.Location = location4;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size4 = new System.Drawing.Size(282, 32);
		this.cmdcancel.Size = size4;
		this.cmdcancel.TabIndex = 33;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Close [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdok.AutoSize = true;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location5 = new System.Drawing.Point(8, 356);
		this.cmdok.Location = location5;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size5 = new System.Drawing.Size(285, 32);
		this.cmdok.Size = size5;
		this.cmdok.TabIndex = 32;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Start [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.optStringFields.AutoSize = true;
		System.Drawing.Point location6 = new System.Drawing.Point(8, 48);
		this.optStringFields.Location = location6;
		this.optStringFields.Name = "optStringFields";
		System.Drawing.Size size6 = new System.Drawing.Size(231, 17);
		this.optStringFields.Size = size6;
		this.optStringFields.TabIndex = 34;
		this.optStringFields.Text = "[Localization] Only string fields";
		this.optStringFields.UseVisualStyleBackColor = true;
		this.optStringFields.CheckedChanged += new System.EventHandler(optStringFields_CheckedChanged);
		this.optSpecificFields.AutoSize = true;
		System.Drawing.Point location7 = new System.Drawing.Point(6, 133);
		this.optSpecificFields.Location = location7;
		this.optSpecificFields.Name = "optSpecificFields";
		System.Drawing.Size size7 = new System.Drawing.Size(265, 17);
		this.optSpecificFields.Size = size7;
		this.optSpecificFields.TabIndex = 35;
		this.optSpecificFields.Text = "Import only specified fields:";
		this.optSpecificFields.UseVisualStyleBackColor = true;
		this.optAllFields.AutoSize = true;
		this.optAllFields.Checked = true;
		System.Drawing.Point location8 = new System.Drawing.Point(8, 22);
		this.optAllFields.Location = location8;
		this.optAllFields.Name = "optAllFields";
		System.Drawing.Size size8 = new System.Drawing.Size(249, 17);
		this.optAllFields.Size = size8;
		this.optAllFields.TabIndex = 36;
		this.optAllFields.TabStop = true;
		this.optAllFields.Text = "Import all fields (full replacement)";
		this.optAllFields.UseVisualStyleBackColor = true;
		this.chkAddNewItems.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(5, 58);
		this.chkAddNewItems.Location = location9;
		this.chkAddNewItems.Name = "chkAddNewItems";
		System.Drawing.Size size9 = new System.Drawing.Size(308, 17);
		this.chkAddNewItems.Size = size9;
		this.chkAddNewItems.TabIndex = 37;
		this.chkAddNewItems.Text = "Add missing elements in the current file";
		this.chkAddNewItems.UseVisualStyleBackColor = true;
		this.grpImportSettings.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.ComboBox value = this.cmbLists;
		this.grpImportSettings.Controls.Add(value);
		System.Windows.Forms.TextBox value2 = this.txtLists;
		this.grpImportSettings.Controls.Add(value2);
		System.Windows.Forms.GroupBox value3 = this.grpParametersImportedFields;
		this.grpImportSettings.Controls.Add(value3);
		System.Windows.Forms.CheckBox value4 = this.chkAddNewItems;
		this.grpImportSettings.Controls.Add(value4);
		System.Drawing.Point location10 = new System.Drawing.Point(8, 41);
		this.grpImportSettings.Location = location10;
		this.grpImportSettings.Name = "grpImportSettings";
		System.Drawing.Size size10 = new System.Drawing.Size(573, 270);
		this.grpImportSettings.Size = size10;
		this.grpImportSettings.TabIndex = 38;
		this.grpImportSettings.TabStop = false;
		this.grpImportSettings.Text = "Data import settings";
		this.cmbLists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLists.FormattingEnabled = true;
		object[] items = new object[3] { "Import all lists", "Import only lists:", "Import only NPC dialogs" };
		this.cmbLists.Items.AddRange(items);
		System.Drawing.Point location11 = new System.Drawing.Point(5, 22);
		this.cmbLists.Location = location11;
		this.cmbLists.Name = "cmbLists";
		System.Drawing.Size size11 = new System.Drawing.Size(243, 21);
		this.cmbLists.Size = size11;
		this.cmbLists.TabIndex = 41;
		this.cmbLists.SelectedIndexChanged += new System.EventHandler(cmbLists_SelectedIndexChanged);
		System.Drawing.Color paleGreen = System.Drawing.Color.PaleGreen;
		this.txtLists.BackColor = paleGreen;
		this.txtLists.Enabled = false;
		System.Drawing.Point location12 = new System.Drawing.Point(254, 21);
		this.txtLists.Location = location12;
		this.txtLists.Name = "txtLists";
		System.Drawing.Size size12 = new System.Drawing.Size(311, 22);
		this.txtLists.Size = size12;
		this.txtLists.TabIndex = 47;
		this.toolTip.SetToolTip(this.txtLists, "List number or name\r\nOr list of lists separated by semicolon\r\nOr list range separated by dash\r\nFor example: 0-10 or EQUIPMENT_ADDON-DECORATION_ESSENCE");
		this.txtLists.DoubleClick += new System.EventHandler(txtLists_DoubleClick);
		this.grpParametersImportedFields.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.RadioButton value5 = this.optNothingFields;
		this.grpParametersImportedFields.Controls.Add(value5);
		System.Windows.Forms.NumericUpDown lastFieldIndex = this.LastFieldIndex;
		this.grpParametersImportedFields.Controls.Add(lastFieldIndex);
		System.Windows.Forms.NumericUpDown firstFieldIndex = this.FirstFieldIndex;
		this.grpParametersImportedFields.Controls.Add(firstFieldIndex);
		System.Windows.Forms.Label value6 = this.label3;
		this.grpParametersImportedFields.Controls.Add(value6);
		System.Windows.Forms.Label value7 = this.label2;
		this.grpParametersImportedFields.Controls.Add(value7);
		System.Windows.Forms.RadioButton value8 = this.optAllFields;
		this.grpParametersImportedFields.Controls.Add(value8);
		System.Windows.Forms.RadioButton value9 = this.optSpecificFields;
		this.grpParametersImportedFields.Controls.Add(value9);
		System.Windows.Forms.RadioButton value10 = this.optStringFields;
		this.grpParametersImportedFields.Controls.Add(value10);
		System.Windows.Forms.GroupBox value11 = this.grpLocalization;
		this.grpParametersImportedFields.Controls.Add(value11);
		System.Drawing.Point location13 = new System.Drawing.Point(8, 82);
		this.grpParametersImportedFields.Location = location13;
		this.grpParametersImportedFields.Name = "grpParametersImportedFields";
		System.Drawing.Size size13 = new System.Drawing.Size(557, 182);
		this.grpParametersImportedFields.Size = size13;
		this.grpParametersImportedFields.TabIndex = 46;
		this.grpParametersImportedFields.TabStop = false;
		this.grpParametersImportedFields.Text = "Imported fields parameters";
		this.optNothingFields.AutoSize = true;
		System.Drawing.Point location14 = new System.Drawing.Point(6, 162);
		this.optNothingFields.Location = location14;
		this.optNothingFields.Name = "optNothingFields";
		System.Drawing.Size size14 = new System.Drawing.Size(468, 17);
		this.optNothingFields.Size = size14;
		this.optNothingFields.TabIndex = 46;
		this.optNothingFields.Text = "Do not import fields: add only missing elements (if enabled)";
		this.optNothingFields.UseVisualStyleBackColor = true;
		System.Drawing.Point location15 = new System.Drawing.Point(472, 133);
		this.LastFieldIndex.Location = location15;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.LastFieldIndex.Margin = margin3;
		decimal maximum = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.LastFieldIndex.Maximum = maximum;
		this.LastFieldIndex.Name = "LastFieldIndex";
		System.Drawing.Size size15 = new System.Drawing.Size(63, 22);
		this.LastFieldIndex.Size = size15;
		this.LastFieldIndex.TabIndex = 45;
		this.LastFieldIndex.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.Point location16 = new System.Drawing.Point(372, 133);
		this.FirstFieldIndex.Location = location16;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.FirstFieldIndex.Margin = margin4;
		decimal maximum2 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.FirstFieldIndex.Maximum = maximum2;
		this.FirstFieldIndex.Name = "FirstFieldIndex";
		System.Drawing.Size size16 = new System.Drawing.Size(63, 22);
		this.FirstFieldIndex.Size = size16;
		this.FirstFieldIndex.TabIndex = 44;
		this.FirstFieldIndex.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.label3.AutoSize = true;
		System.Drawing.Point location17 = new System.Drawing.Point(441, 135);
		this.label3.Location = location17;
		this.label3.Name = "label3";
		System.Drawing.Size size17 = new System.Drawing.Size(23, 13);
		this.label3.Size = size17;
		this.label3.TabIndex = 43;
		this.label3.Text = "to:";
		System.Drawing.Point location18 = new System.Drawing.Point(292, 135);
		this.label2.Location = location18;
		this.label2.Name = "label2";
		System.Drawing.Size size18 = new System.Drawing.Size(78, 16);
		this.label2.Size = size18;
		this.label2.TabIndex = 42;
		this.label2.Text = "starting with #:";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox value12 = this.chkSkipNPCTalk;
		this.grpLocalization.Controls.Add(value12);
		System.Windows.Forms.CheckBox value13 = this.chkCheckOldFields;
		this.grpLocalization.Controls.Add(value13);
		System.Windows.Forms.Button value14 = this.cmdBrowseElements3;
		this.grpLocalization.Controls.Add(value14);
		System.Windows.Forms.TextBox value15 = this.txtElements3;
		this.grpLocalization.Controls.Add(value15);
		System.Windows.Forms.CheckBox value16 = this.chkIsLocalization;
		this.grpLocalization.Controls.Add(value16);
		this.grpLocalization.Enabled = false;
		System.Drawing.Point location19 = new System.Drawing.Point(6, 50);
		this.grpLocalization.Location = location19;
		this.grpLocalization.Name = "grpLocalization";
		System.Drawing.Size size19 = new System.Drawing.Size(545, 77);
		this.grpLocalization.Size = size19;
		this.grpLocalization.TabIndex = 48;
		this.grpLocalization.TabStop = false;
		this.grpLocalization.Text = "groupBox1";
		this.chkSkipNPCTalk.AutoSize = true;
		this.chkSkipNPCTalk.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location20 = new System.Drawing.Point(289, 21);
		this.chkSkipNPCTalk.Location = location20;
		this.chkSkipNPCTalk.Name = "chkSkipNPCTalk";
		System.Drawing.Size size20 = new System.Drawing.Size(175, 17);
		this.chkSkipNPCTalk.Size = size20;
		this.chkSkipNPCTalk.TabIndex = 51;
		this.chkSkipNPCTalk.Text = "Skip NPC dialogs";
		this.chkSkipNPCTalk.UseVisualStyleBackColor = true;
		this.chkCheckOldFields.AutoSize = true;
		this.chkCheckOldFields.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location21 = new System.Drawing.Point(6, 49);
		this.chkCheckOldFields.Location = location21;
		this.chkCheckOldFields.Name = "chkCheckOldFields";
		System.Drawing.Size size21 = new System.Drawing.Size(252, 17);
		this.chkCheckOldFields.Size = size21;
		this.chkCheckOldFields.TabIndex = 50;
		this.chkCheckOldFields.Text = "Change only matching values:";
		this.chkCheckOldFields.UseVisualStyleBackColor = true;
		this.chkCheckOldFields.CheckedChanged += new System.EventHandler(chkCheckOldFields_CheckedChanged);
		this.cmdBrowseElements3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseElements3.Enabled = false;
		this.cmdBrowseElements3.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseElements3.Image");
		System.Drawing.Point location22 = new System.Drawing.Point(506, 45);
		this.cmdBrowseElements3.Location = location22;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseElements3.Margin = margin5;
		this.cmdBrowseElements3.Name = "cmdBrowseElements3";
		System.Drawing.Size size22 = new System.Drawing.Size(27, 22);
		this.cmdBrowseElements3.Size = size22;
		this.cmdBrowseElements3.TabIndex = 49;
		this.cmdBrowseElements3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseElements3.UseVisualStyleBackColor = true;
		this.cmdBrowseElements3.Click += new System.EventHandler(cmdBrowseElements3_Click);
		this.txtElements3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtElements3.Enabled = false;
		System.Drawing.Point location23 = new System.Drawing.Point(264, 44);
		this.txtElements3.Location = location23;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtElements3.Margin = margin6;
		this.txtElements3.Name = "txtElements3";
		System.Drawing.Size size23 = new System.Drawing.Size(239, 22);
		this.txtElements3.Size = size23;
		this.txtElements3.TabIndex = 48;
		this.chkIsLocalization.AutoSize = true;
		this.chkIsLocalization.Checked = true;
		this.chkIsLocalization.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkIsLocalization.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location24 = new System.Drawing.Point(6, 24);
		this.chkIsLocalization.Location = location24;
		this.chkIsLocalization.Name = "chkIsLocalization";
		System.Drawing.Size size24 = new System.Drawing.Size(278, 17);
		this.chkIsLocalization.Size = size24;
		this.chkIsLocalization.TabIndex = 47;
		this.chkIsLocalization.Text = "Do not change models and icons (recommended)";
		this.chkIsLocalization.UseVisualStyleBackColor = true;
		System.Drawing.Point location25 = new System.Drawing.Point(8, 315);
		this.progressBar1.Location = location25;
		this.progressBar1.Name = "progressBar1";
		System.Drawing.Size size25 = new System.Drawing.Size(573, 23);
		this.progressBar1.Size = size25;
		this.progressBar1.TabIndex = 39;
		System.Drawing.Point location26 = new System.Drawing.Point(8, 340);
		this.progressBar2.Location = location26;
		this.progressBar2.Name = "progressBar2";
		System.Drawing.Size size26 = new System.Drawing.Size(573, 13);
		this.progressBar2.Size = size26;
		this.progressBar2.TabIndex = 40;
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(590, 392);
		base.ClientSize = clientSize;
		System.Windows.Forms.ProgressBar value17 = this.progressBar2;
		base.Controls.Add(value17);
		System.Windows.Forms.ProgressBar value18 = this.progressBar1;
		base.Controls.Add(value18);
		System.Windows.Forms.GroupBox value19 = this.grpImportSettings;
		base.Controls.Add(value19);
		System.Windows.Forms.Button value20 = this.cmdcancel;
		base.Controls.Add(value20);
		System.Windows.Forms.Button value21 = this.cmdok;
		base.Controls.Add(value21);
		System.Windows.Forms.Button value22 = this.cmdBrowse;
		base.Controls.Add(value22);
		System.Windows.Forms.TextBox value23 = this.textBox_ElementFile;
		base.Controls.Add(value23);
		System.Windows.Forms.Label value24 = this.label1;
		base.Controls.Add(value24);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin7;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "JoinWindow";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Import elements from file";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(JoinWindow_FormClosing);
		base.Shown += new System.EventHandler(JoinWindow_Shown);
		this.grpImportSettings.ResumeLayout(false);
		this.grpImportSettings.PerformLayout();
		this.grpParametersImportedFields.ResumeLayout(false);
		this.grpParametersImportedFields.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.LastFieldIndex).EndInit();
		((System.ComponentModel.ISupportInitialize)this.FirstFieldIndex).EndInit();
		this.grpLocalization.ResumeLayout(false);
		this.grpLocalization.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void click_BrowseEL(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		if (IsLocalization)
		{
			string title = TextStorage.TEXTS._GetText(465, 0, null);
			openFileDialog.Title = title;
		}
		else
		{
			string title2 = TextStorage.TEXTS._GetText(466, 0, null);
			openFileDialog.Title = title2;
		}
		openFileDialog.Filter = "Elements File|*elements*.data|All Files (*.*)|*.*";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			textBox_ElementFile.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void click_Cancel(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (!File.Exists(textBox_ElementFile.Text))
		{
			TextStorage.TEXTS.ShowErrorMessage(454);
			GC.KeepAlive(this);
			return;
		}
		cmdok.Enabled = false;
		if (optStringFields.Checked && chkIsLocalization.Checked)
		{
			IsLocalization = true;
		}
		Cursor = Cursors.WaitCursor;
		progressBar1.Value = 1;
		eListCollection eListCollection2 = new eListCollection(textBox_ElementFile.Text, bMultithread: false);
		if (eListCollection2.Lists == null)
		{
			GC.KeepAlive(this);
			return;
		}
		eListCollection eListCollection3 = eLC;
		Game = eListCollection3.Game;
		if (eListCollection3.Game != eListCollection2.Game)
		{
			if (TextStorage.TEXTS.ShowQuestionMessage(455) == DialogResult.No)
			{
				Cursor = Cursors.Default;
				cmdok.Enabled = true;
				progressBar1.Value = 0;
				GC.KeepAlive(this);
				return;
			}
			Game = GAMES.UNKNOWN_GAME;
		}
		eListCollection eListCollection4 = null;
		int num = ((optStringFields.Checked && chkCheckOldFields != null && File.Exists(txtElements3.Text)) ? 1 : 0);
		byte b = (byte)num;
		bool flag = b != 0;
		if (b != 0)
		{
			eListCollection4 = new eListCollection(txtElements3.Text, bMultithread: false);
		}
		progressBar1.Value = 10;
		ImportType selectedIndex = (ImportType)cmbLists.SelectedIndex;
		bool flag2 = selectedIndex == ImportType.AllLists;
		int[] array = new int[0];
		if (flag2)
		{
			array = eLC.AllListsAndCoversations;
		}
		else if (selectedIndex == ImportType.OnlySpecified)
		{
			array = eLC.ParseLists(txtLists.Text);
			if (array == null)
			{
				TextStorage.TEXTS.ShowErrorMessage(883);
				Cursor = Cursors.Default;
				cmdok.Enabled = true;
				progressBar1.Value = 0;
				GC.KeepAlive(this);
				return;
			}
		}
		eListCollection3 = eLC;
		eListCollection eListCollection5 = eListCollection3;
		num = eListCollection5.GetItemsCount(eListCollection5.addons_l) - 1;
		eListCollection3 = eLC;
		eListCollection eListCollection6 = eListCollection3;
		int num2 = eListCollection6.getid(eListCollection6.addons_l, num);
		num2 = ((num2 < 2000) ? 2000 : num2);
		eListCollection3 = eLC;
		eListCollection3.Lists[eListCollection3.addons_l].UpdateIDsHashSet();
		bool flag3;
		object[] vars;
		if (flag3 = optAllFields.Checked)
		{
			if (flag2)
			{
				eLC.ActionsHistory.stChangeElements(141);
			}
			else
			{
				vars = new object[0];
				eLC.ActionsHistory.stChangeLists(array, 141, vars);
			}
		}
		else
		{
			vars = new object[0];
			eLC.ActionsHistory.SubStagesBegin(-1, null, 141, vars);
		}
		int num3 = 0;
		int num4 = 0;
		List<string> list = new List<string>();
		vars = new object[2] { eListCollection2.FileName, eLC.FileName };
		string item = TextStorage.TEXTS._GetText(459, 0, vars);
		list.Add(item);
		int num5 = 0;
		int num6 = 0;
		string text7;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				int num7 = array[num6];
				item = eLC.Lists[num7].uListName;
				int num8 = eListCollection2.get_LI(item);
				if (num8 != -1)
				{
					eList eList2 = eListCollection2[item];
					if (eList2 != null)
					{
						eListCollection3 = eLC;
						if (num7 != eListCollection3.ConversationListIndex)
						{
							vars = new object[1];
							eList eList3 = eListCollection3.Lists[num7];
							string text = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList3.ListName : eList3.uListName);
							string text2 = "] ";
							vars[0] = string.Concat(string.Concat("[" + num7, text2), text);
							text2 = TextStorage.TEXTS._GetText(462, 0, vars);
							list.Add(text2);
							if (item == "SELL_CERTIFICATE_ESSENCE" && Game == GAMES.PW)
							{
								short version = eLC.Version;
								if (version == 27 || version == 28 || version == 29)
								{
									goto IL_0d72;
								}
							}
							int num9 = array.Length;
							if (num5 <= 0)
							{
								num9 = 0;
							}
							else if (num9 <= 0)
							{
								num9 = 100;
							}
							else
							{
								num9 = 1 - (int)((double)num5 / (double)num9 * -99.0);
								num9 = ((num9 > 100) ? 100 : num9);
							}
							progressBar1.Value = num9;
							num5++;
							progressBar2.Value = 0;
							num9 = 0;
							if (0 < eList2.ItemCount)
							{
								do
								{
									Application.DoEvents();
									num = (int)((double)(float)num9 / (double)(float)eListCollection2[item].ItemCount * 100.0);
									progressBar2.Value = num;
									eListCollection eListCollection7 = eLC;
									vars = GetItem(eListCollection2[item], eListCollection7[item], num9);
									if (!IsLocalization && Game == GAMES.PW && item == "STONE_ESSENCE")
									{
										if (((!(vars[11].GetType() == typeof(int))) ? ((int)(uint)vars[11]) : ((int)vars[11])) > num2)
										{
											vars[11] = 672;
										}
										if (((!(vars[12].GetType() == typeof(int))) ? ((int)(uint)vars[12]) : ((int)vars[12])) > num2)
										{
											vars[12] = 673;
										}
									}
									bool flag4 = false;
									text2 = eListCollection2.GetItemID(num8, num9);
									int num10 = eLC.FindItemIndexByID(num7, text2);
									bool flag5 = false;
									if (num10 > -1)
									{
										if (!optNothingFields.Checked)
										{
											if (!flag3)
											{
												int[] itemsindices = new int[1] { num10 };
												eLC.ActionsHistory.stChangeItems(num7, itemsindices, null, null, -1);
												flag5 = true;
												goto IL_06f5;
											}
										}
										else if (!flag3)
										{
											goto IL_06f5;
										}
										if (Game == GAMES.PW && flag2 && item == "NPC_SKILL_SERVICE")
										{
											eListCollection3 = eLC;
											if (eListCollection2.Version < eListCollection3.Version)
											{
												eList3 = eListCollection3.Lists[num7];
												int nameFieldIndex = eList3.NameFieldIndex;
												eList3.elementValues[num10][nameFieldIndex] = vars[nameFieldIndex];
												goto IL_0be3;
											}
										}
										vars.CopyTo(eLC.Lists[num7].elementValues[num10], 0);
										goto IL_0be3;
									}
									if (!chkAddNewItems.Checked)
									{
										goto IL_0d41;
									}
									if (!flag3)
									{
										int[] selecteditems_before = new int[1];
										int itemsCount = eLC.GetItemsCount(num7);
										int[] itemsindices2 = new int[1] { itemsCount };
										eLC.ActionsHistory.stAddItems(num7, itemsindices2, selecteditems_before, -1);
										flag5 = true;
									}
									int num11 = (int)((nint)vars.LongLength - 1);
									vars[num11] = new object();
									eLC.AddItem(num7, vars);
									num4++;
									int num12 = (int)vars[0];
									string text3 = TextStorage.TEXTS._GetText(460, 0, null);
									object obj = vars[eLC.Lists[num7].NameFieldIndex];
									string text4 = " ";
									string text5 = ":\t";
									string text6 = "\t";
									text7 = "#";
									list.Add(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text7 + num4, text6), text3), text5), num12.ToString()), text4), RAE.RSGlobal.ToStringW((byte[])obj)));
									goto IL_0bb8;
									IL_0be3:
									eLC.ItemChanged(num7, num10);
									num3++;
									if (!flag)
									{
										int num13 = (int)vars[0];
										text7 = TextStorage.TEXTS._GetText(461, 0, null);
										object obj2 = vars[eLC.Lists[num7].NameFieldIndex];
										string text8 = " ";
										string text9 = ":\t";
										string text10 = "\t";
										string text11 = "#";
										list.Add(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text11 + num3, text10), text7), text9), num13.ToString()), text8), RAE.RSGlobal.ToStringW((byte[])obj2)));
									}
									goto IL_0d41;
									IL_0d41:
									num9++;
									continue;
									IL_0bb8:
									if (flag5)
									{
										eLC.ActionsHistory.Complete();
									}
									if (flag4)
									{
										goto IL_0be3;
									}
									goto IL_0d41;
									IL_06f5:
									if (optStringFields.Checked)
									{
										object[] array2 = null;
										int l;
										if (flag)
										{
											l = eListCollection4.get_LI(item);
											l = eListCollection4.FindItemIndexByID(l, text2);
											if (l > -1)
											{
												eListCollection7 = eLC;
												array2 = GetItem(eListCollection4[item], eListCollection7[item], l);
											}
										}
										l = 1;
										if (1 < eLC.GetFieldsCount(num7))
										{
											while (l <= (nint)vars.LongLength - 1 && l <= (nint)eListCollection2[item].elementTypes.LongLength - 1)
											{
												if (eLC.Lists[num7].elementTypes[l].Contains("string") && vars[l].GetType() == typeof(byte[]))
												{
													if (!IsLocalization)
													{
														goto IL_0818;
													}
													if (eLC.IsLocalizableField(num7, l))
													{
														string text12 = "Не используется";
														if (!(eListCollection2.GetRealItemName(num8, num9) == text12))
														{
															goto IL_0818;
														}
													}
												}
												goto IL_095b;
												IL_0818:
												object[] array3 = eLC.Lists[num7].elementValues[num10];
												if (num7 != 0 && flag && array2 != null)
												{
													string text13 = RAE.RSGlobal.ToStringW((byte[])array3[l]);
													string text14 = RAE.RSGlobal.ToStringW((byte[])array2[l]);
													if (text13 != text14)
													{
														array3 = new object[3] { text2, l, text13 };
														text14 = TextStorage.TEXTS._GetText(706, 0, array3);
														list.Add(text14);
														goto IL_095b;
													}
												}
												object obj3 = array3[l];
												object obj4 = vars[l];
												if ((nint)((byte[])obj4).LongLength == (nint)((byte[])obj3).LongLength)
												{
													array3[l] = (byte[])obj4;
												}
												else
												{
													int length = (((nint)((byte[])obj4).LongLength >= (nint)((byte[])obj3).LongLength) ? ((byte[])obj3).Length : ((byte[])obj4).Length);
													array3[l] = new byte[(nint)((byte[])obj3).LongLength];
													Array.Copy((byte[])vars[l], (byte[])array3[l], length);
												}
												flag4 = true;
												goto IL_095b;
												IL_095b:
												l++;
												if (l >= eLC.GetFieldsCount(num7))
												{
													break;
												}
											}
										}
									}
									else if (optSpecificFields.Checked)
									{
										int num14 = (int)FirstFieldIndex.Value;
										decimal value = LastFieldIndex.Value;
										if (num14 <= (int)value)
										{
											while (num14 <= eLC.GetFieldsCount(num7) - 1 && num14 <= (nint)vars.LongLength - 1)
											{
												eLC.Lists[num7].elementValues[num10][num14] = vars[num14];
												flag4 = true;
												num14++;
												value = LastFieldIndex.Value;
												if (num14 > (int)value)
												{
													break;
												}
											}
										}
									}
									goto IL_0bb8;
								}
								while (num9 < eList2.ItemCount);
							}
							eLC.ItemsCache[num7] = null;
						}
					}
				}
				goto IL_0d72;
				IL_0d72:
				num6++;
			}
			while (num6 < (nint)array.LongLength);
		}
		if (!chkSkipNPCTalk.Checked && eLC.ConversationListIndex != 999 && eListCollection2.ConversationListIndex != 999 && (selectedIndex == ImportType.OnlyNpcTalk || ((optAllFields.Checked || optStringFields.Checked) && selectedIndex == ImportType.AllLists)))
		{
			eListCollection3 = eLC;
			int conversationListIndex = eListCollection3.ConversationListIndex;
			int conversationListIndex2 = eListCollection2.ConversationListIndex;
			eListCollection3.Lists[conversationListIndex].elementTypes = eListCollection2.Lists[conversationListIndex2].elementTypes;
			eLC.Lists[conversationListIndex].elementValues = eListCollection2.Lists[conversationListIndex2].elementValues;
			num3++;
			text7 = TextStorage.TEXTS._GetText(461, 0, null);
			string listName = eLC.Lists[conversationListIndex].ListName;
			string text15 = ":\t";
			string text16 = "\t";
			list.Add(string.Concat(string.Concat(string.Concat(string.Concat("#" + num3, text16), text7), text15), listName));
		}
		if (flag3)
		{
			eLC.ActionsHistory.Complete();
		}
		else
		{
			eLC.ActionsHistory.SubStagesComplete(-1, null);
		}
		object[] vars2;
		if (IsLocalization)
		{
			text7 = TextStorage.TEXTS._GetText(456, 0, null);
		}
		else
		{
			vars2 = new object[2] { num3, num4 };
			text7 = TextStorage.TEXTS._GetText(457, 0, vars2);
		}
		vars2 = new object[1] { text7 };
		if (TextStorage.TEXTS.ShowMessage(458, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars2) == DialogResult.Yes)
		{
			vars2 = new object[2] { num3, num4 };
			text7 = TextStorage.TEXTS._GetText(464, 0, vars2);
			list.Add(text7);
			text7 = TextStorage.TEXTS._GetText(463, 0, null);
			list.Add(text7);
			text7 = "\\RAE_JoiningLog.txt";
			text7 = Path.GetTempPath() + text7;
			File.WriteAllLines(text7, list, Encoding.UTF8);
			if (File.Exists(text7))
			{
				string text17 = "\"";
				text7 = string.Concat(text17 + text7, text17);
				global::RSGlobal.RSGlobal.ShellP("notepad.exe", text7, waitForExit: false);
			}
		}
		list.Clear();
		eListCollection2.Close(bCollectGarbage: true, bSafetyCleaning: true);
		IsLocalization = false;
		eLC.Addons?.Refresh();
		bSuccess = true;
		progressBar1.Value = 0;
		progressBar2.Value = 0;
		Cursor = Cursors.Default;
		cmdok.Enabled = true;
		GC.KeepAlive(this);
	}

	private object[] GetItem(eList SourceList, eList DestList, int e)
	{
		eList eList2 = eLC.Lists[0];
		object[] item = SourceList.elementValues[e];
		object[] result = eListCollection.ConvertItem(SourceList, DestList, item, eList2.IDsHashSet);
		GC.KeepAlive(this);
		return result;
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void JoinWindow_Shown(object sender, EventArgs e)
	{
		if (IsLocalization)
		{
			optStringFields.Checked = true;
			chkIsLocalization.Checked = true;
			click_BrowseEL(null, null);
			if (File.Exists(textBox_ElementFile.Text))
			{
				cmdok_Click(null, null);
			}
		}
	}

	private void optStringFields_CheckedChanged(object sender, EventArgs e)
	{
		grpLocalization.Enabled = optStringFields.Checked;
		GC.KeepAlive(this);
	}

	private void JoinWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (bSuccess)
		{
			base.DialogResult = DialogResult.OK;
		}
	}

	private void cmbLists_SelectedIndexChanged(object sender, EventArgs e)
	{
		byte b = ((cmbLists.SelectedIndex == 1) ? ((byte)1) : ((byte)0));
		txtLists.Enabled = b != 0;
		byte b2 = ((cmbLists.SelectedIndex != 2) ? ((byte)1) : ((byte)0));
		grpParametersImportedFields.Enabled = b2 != 0;
		GC.KeepAlive(this);
	}

	private void chkCheckOldFields_CheckedChanged(object sender, EventArgs e)
	{
		txtElements3.Enabled = chkCheckOldFields.Checked;
		cmdBrowseElements3.Enabled = chkCheckOldFields.Checked;
		GC.KeepAlive(this);
	}

	private void cmdBrowseElements3_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Elements File|*elements*.data|All Files (*.*)|*.*";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtElements3.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void txtLists_DoubleClick(object sender, EventArgs e)
	{
		CStorage.ResetBuffer();
		CommonStorage.iarr1 = eLC.ParseLists(txtLists.Text);
		Size maxWSize = new Size(900, 900);
		if (ListBoxWindow.ShowSelectListDialog(this, maxWSize, eLC.GetListNames(bIncludeConversations: true), 0, bMultiplieSelection: true) == DialogResult.OK)
		{
			int[] allListsAndCoversations = eLC.AllListsAndCoversations;
			List<string> list = new List<string>(CommonStorage.iarr1.Length);
			int[] iarr = CommonStorage.iarr1;
			int num = 0;
			if (0 < (nint)iarr.LongLength)
			{
				do
				{
					eList eList2 = eLC.Lists[allListsAndCoversations[iarr[num]]];
					string item = (global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES ? eList2.uListName : eList2.ListName);
					list.Add(item);
					num++;
				}
				while (num < (nint)iarr.LongLength);
			}
			txtLists.Text = string.Join(";", list);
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
