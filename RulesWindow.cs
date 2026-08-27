using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class RulesWindow : Form
{
	protected eListCollection eLC_base;

	protected eListCollection eLC_recent;

	protected RuleConfig[] eRules;

	private GroupBox groupBox1;

	private Button button_browseRecent;

	private Button button_browseBase;

	private TextBox textBox_recentVersion;

	private TextBox textBox_baseVersion;

	private TextBox textBox_recentFile;

	private TextBox textBox_baseFile;

	private Label label4;

	private Label label3;

	private Label label2;

	private Label label1;

	private GroupBox groupBox2;

	private TextBox textBox_recentOffset;

	private TextBox textBox_baseOffset;

	private RadioButton radioButton_recentOffset;

	private RadioButton radioButton_baseOffset;

	private CheckBox checkBox_removeList;

	private ComboBox comboBox_lists;

	private DataGridView dataGridView_values;

	private DataGridView dataGridView_fields;

	private Button button_view;

	private Button button_import;

	private Button button_export;

	private DataGridViewTextBoxColumn Column1;

	private DataGridViewTextBoxColumn Column2;

	private DataGridViewTextBoxColumn Column3;

	private DataGridViewCheckBoxColumn Column4;

	private DataGridViewButtonColumn Column6;

	private DataGridViewTextBoxColumn Column7;

	private DataGridViewTextBoxColumn Column8;

	private ToolTip toolTip;

	private IContainer components;

	public RulesWindow()
	{
		try
		{
			InitializeComponent();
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
		new System.ComponentModel.ComponentResourceManager(typeof(RulesWindow));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.button_browseRecent = new System.Windows.Forms.Button();
		this.button_browseBase = new System.Windows.Forms.Button();
		this.textBox_recentVersion = new System.Windows.Forms.TextBox();
		this.textBox_baseVersion = new System.Windows.Forms.TextBox();
		this.textBox_recentFile = new System.Windows.Forms.TextBox();
		this.textBox_baseFile = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label1 = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.dataGridView_values = new System.Windows.Forms.DataGridView();
		this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridView_fields = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column6 = new System.Windows.Forms.DataGridViewButtonColumn();
		this.textBox_recentOffset = new System.Windows.Forms.TextBox();
		this.textBox_baseOffset = new System.Windows.Forms.TextBox();
		this.radioButton_recentOffset = new System.Windows.Forms.RadioButton();
		this.radioButton_baseOffset = new System.Windows.Forms.RadioButton();
		this.checkBox_removeList = new System.Windows.Forms.CheckBox();
		this.comboBox_lists = new System.Windows.Forms.ComboBox();
		this.button_view = new System.Windows.Forms.Button();
		this.button_import = new System.Windows.Forms.Button();
		this.button_export = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.groupBox1.SuspendLayout();
		this.groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_values).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_fields).BeginInit();
		base.SuspendLayout();
		this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button value = this.button_browseRecent;
		this.groupBox1.Controls.Add(value);
		System.Windows.Forms.Button value2 = this.button_browseBase;
		this.groupBox1.Controls.Add(value2);
		System.Windows.Forms.TextBox value3 = this.textBox_recentVersion;
		this.groupBox1.Controls.Add(value3);
		System.Windows.Forms.TextBox value4 = this.textBox_baseVersion;
		this.groupBox1.Controls.Add(value4);
		System.Windows.Forms.TextBox value5 = this.textBox_recentFile;
		this.groupBox1.Controls.Add(value5);
		System.Windows.Forms.TextBox value6 = this.textBox_baseFile;
		this.groupBox1.Controls.Add(value6);
		System.Windows.Forms.Label value7 = this.label4;
		this.groupBox1.Controls.Add(value7);
		System.Windows.Forms.Label value8 = this.label3;
		this.groupBox1.Controls.Add(value8);
		System.Windows.Forms.Label value9 = this.label2;
		this.groupBox1.Controls.Add(value9);
		System.Windows.Forms.Label value10 = this.label1;
		this.groupBox1.Controls.Add(value10);
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		this.groupBox1.Location = location;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size = new System.Drawing.Size(792, 75);
		this.groupBox1.Size = size;
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Files";
		this.button_browseRecent.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location2 = new System.Drawing.Point(711, 46);
		this.button_browseRecent.Location = location2;
		this.button_browseRecent.Name = "button_browseRecent";
		System.Drawing.Size size2 = new System.Drawing.Size(75, 23);
		this.button_browseRecent.Size = size2;
		this.button_browseRecent.TabIndex = 9;
		this.button_browseRecent.Text = "Browse...";
		this.button_browseRecent.UseVisualStyleBackColor = true;
		this.button_browseRecent.Click += new System.EventHandler(click_browse);
		this.button_browseBase.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location3 = new System.Drawing.Point(711, 17);
		this.button_browseBase.Location = location3;
		this.button_browseBase.Name = "button_browseBase";
		System.Drawing.Size size3 = new System.Drawing.Size(75, 23);
		this.button_browseBase.Size = size3;
		this.button_browseBase.TabIndex = 8;
		this.button_browseBase.Text = "Browse...";
		this.button_browseBase.UseVisualStyleBackColor = true;
		this.button_browseBase.Click += new System.EventHandler(click_browse);
		this.textBox_recentVersion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_recentVersion.Enabled = false;
		System.Drawing.Point location4 = new System.Drawing.Point(669, 48);
		this.textBox_recentVersion.Location = location4;
		this.textBox_recentVersion.Name = "textBox_recentVersion";
		System.Drawing.Size size4 = new System.Drawing.Size(36, 20);
		this.textBox_recentVersion.Size = size4;
		this.textBox_recentVersion.TabIndex = 7;
		this.textBox_baseVersion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_baseVersion.Enabled = false;
		System.Drawing.Point location5 = new System.Drawing.Point(669, 19);
		this.textBox_baseVersion.Location = location5;
		this.textBox_baseVersion.Name = "textBox_baseVersion";
		System.Drawing.Size size5 = new System.Drawing.Size(36, 20);
		this.textBox_baseVersion.Size = size5;
		this.textBox_baseVersion.TabIndex = 6;
		this.textBox_recentFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_recentFile.Enabled = false;
		System.Drawing.Point location6 = new System.Drawing.Point(75, 48);
		this.textBox_recentFile.Location = location6;
		this.textBox_recentFile.Name = "textBox_recentFile";
		System.Drawing.Size size6 = new System.Drawing.Size(537, 20);
		this.textBox_recentFile.Size = size6;
		this.textBox_recentFile.TabIndex = 5;
		this.textBox_baseFile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_baseFile.Enabled = false;
		System.Drawing.Point location7 = new System.Drawing.Point(75, 19);
		this.textBox_baseFile.Location = location7;
		this.textBox_baseFile.Name = "textBox_baseFile";
		System.Drawing.Size size7 = new System.Drawing.Size(537, 20);
		this.textBox_baseFile.Size = size7;
		this.textBox_baseFile.TabIndex = 4;
		this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.label4.AutoSize = true;
		System.Drawing.Point location8 = new System.Drawing.Point(618, 51);
		this.label4.Location = location8;
		this.label4.Name = "label4";
		System.Drawing.Size size8 = new System.Drawing.Size(45, 13);
		this.label4.Size = size8;
		this.label4.TabIndex = 3;
		this.label4.Text = "Version:";
		this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.label3.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(618, 22);
		this.label3.Location = location9;
		this.label3.Name = "label3";
		System.Drawing.Size size9 = new System.Drawing.Size(45, 13);
		this.label3.Size = size9;
		this.label3.TabIndex = 2;
		this.label3.Text = "Version:";
		this.label2.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(6, 51);
		this.label2.Location = location10;
		this.label2.Name = "label2";
		System.Drawing.Size size10 = new System.Drawing.Size(63, 13);
		this.label2.Size = size10;
		this.label2.TabIndex = 1;
		this.label2.Text = "Recent File:";
		this.label1.AutoSize = true;
		System.Drawing.Point location11 = new System.Drawing.Point(6, 22);
		this.label1.Location = location11;
		this.label1.Name = "label1";
		System.Drawing.Size size11 = new System.Drawing.Size(53, 13);
		this.label1.Size = size11;
		this.label1.TabIndex = 0;
		this.label1.Text = "Base File:";
		this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.DataGridView value11 = this.dataGridView_values;
		this.groupBox2.Controls.Add(value11);
		System.Windows.Forms.DataGridView value12 = this.dataGridView_fields;
		this.groupBox2.Controls.Add(value12);
		System.Windows.Forms.TextBox value13 = this.textBox_recentOffset;
		this.groupBox2.Controls.Add(value13);
		System.Windows.Forms.TextBox value14 = this.textBox_baseOffset;
		this.groupBox2.Controls.Add(value14);
		System.Windows.Forms.RadioButton value15 = this.radioButton_recentOffset;
		this.groupBox2.Controls.Add(value15);
		System.Windows.Forms.RadioButton value16 = this.radioButton_baseOffset;
		this.groupBox2.Controls.Add(value16);
		System.Windows.Forms.CheckBox value17 = this.checkBox_removeList;
		this.groupBox2.Controls.Add(value17);
		System.Windows.Forms.ComboBox value18 = this.comboBox_lists;
		this.groupBox2.Controls.Add(value18);
		System.Drawing.Point location12 = new System.Drawing.Point(0, 83);
		this.groupBox2.Location = location12;
		this.groupBox2.Name = "groupBox2";
		System.Drawing.Size size12 = new System.Drawing.Size(792, 457);
		this.groupBox2.Size = size12;
		this.groupBox2.TabIndex = 1;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Lists";
		this.dataGridView_values.AllowUserToAddRows = false;
		this.dataGridView_values.AllowUserToDeleteRows = false;
		this.dataGridView_values.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[2] { this.Column7, this.Column8 };
		this.dataGridView_values.Columns.AddRange(dataGridViewColumns);
		System.Drawing.Point location13 = new System.Drawing.Point(488, 98);
		this.dataGridView_values.Location = location13;
		this.dataGridView_values.Name = "dataGridView_values";
		this.dataGridView_values.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		System.Drawing.Size size13 = new System.Drawing.Size(298, 353);
		this.dataGridView_values.Size = size13;
		this.dataGridView_values.TabIndex = 7;
		this.Column7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
		this.Column7.HeaderText = "Base Values";
		this.Column7.Name = "Column7";
		this.Column7.ReadOnly = true;
		this.Column7.Width = 91;
		this.Column8.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
		this.Column8.HeaderText = "Recent Values";
		this.Column8.Name = "Column8";
		this.Column8.ReadOnly = true;
		this.Column8.Width = 102;
		this.dataGridView_fields.AllowUserToAddRows = false;
		this.dataGridView_fields.AllowUserToDeleteRows = false;
		this.dataGridView_fields.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns2 = new System.Windows.Forms.DataGridViewColumn[5] { this.Column1, this.Column2, this.Column3, this.Column4, this.Column6 };
		this.dataGridView_fields.Columns.AddRange(dataGridViewColumns2);
		System.Drawing.Point location14 = new System.Drawing.Point(6, 98);
		this.dataGridView_fields.Location = location14;
		this.dataGridView_fields.Name = "dataGridView_fields";
		this.dataGridView_fields.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		System.Drawing.Size size14 = new System.Drawing.Size(476, 353);
		this.dataGridView_fields.Size = size14;
		this.dataGridView_fields.TabIndex = 6;
		this.toolTip.SetToolTip(this.dataGridView_fields, "Comparsion of fields from the selected list.\r\nIf recent file has more fields in this list then base file you have to remove some fields.\r\n\r\nMismatches compares all element values for the related field and count how many different values appears. Higher amount of mismatches might be an indicator for a new added field in the recent file's current list.\r\n\r\nDEL will remove the recent field and update the view (re-calculate mismatches related to the removed field).\r\n\r\nAnalyze wil show a detailed comparsion of all element values from base file and recent files for the related field in the current list.");
		this.dataGridView_fields.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(change_field);
		this.dataGridView_fields.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(click_field);
		this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		this.Column1.HeaderText = "Base Fields";
		this.Column1.Name = "Column1";
		this.Column1.ReadOnly = true;
		this.Column1.Width = 86;
		this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		this.Column2.HeaderText = "Recent Fields";
		this.Column2.Name = "Column2";
		this.Column2.ReadOnly = true;
		this.Column2.Width = 97;
		this.Column3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column3.HeaderText = "Value Mismatches";
		this.Column3.Name = "Column3";
		this.Column3.ReadOnly = true;
		this.Column4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		this.Column4.HeaderText = "DEL";
		this.Column4.Name = "Column4";
		this.Column4.Width = 34;
		this.Column6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.BackColor = control;
		this.Column6.DefaultCellStyle = dataGridViewCellStyle;
		this.Column6.HeaderText = "Analyze";
		this.Column6.Name = "Column6";
		this.Column6.Width = 50;
		this.textBox_recentOffset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location15 = new System.Drawing.Point(131, 72);
		this.textBox_recentOffset.Location = location15;
		this.textBox_recentOffset.Name = "textBox_recentOffset";
		System.Drawing.Size size15 = new System.Drawing.Size(655, 20);
		this.textBox_recentOffset.Size = size15;
		this.textBox_recentOffset.TabIndex = 5;
		this.textBox_baseOffset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location16 = new System.Drawing.Point(131, 46);
		this.textBox_baseOffset.Location = location16;
		this.textBox_baseOffset.Name = "textBox_baseOffset";
		System.Drawing.Size size16 = new System.Drawing.Size(655, 20);
		this.textBox_baseOffset.Size = size16;
		this.textBox_baseOffset.TabIndex = 4;
		this.radioButton_recentOffset.AutoSize = true;
		System.Drawing.Point location17 = new System.Drawing.Point(6, 73);
		this.radioButton_recentOffset.Location = location17;
		this.radioButton_recentOffset.Name = "radioButton_recentOffset";
		System.Drawing.Size size17 = new System.Drawing.Size(119, 17);
		this.radioButton_recentOffset.Size = size17;
		this.radioButton_recentOffset.TabIndex = 3;
		this.radioButton_recentOffset.TabStop = true;
		this.radioButton_recentOffset.Text = "Keep Recent Offset";
		this.toolTip.SetToolTip(this.radioButton_recentOffset, "Keep the list offsets from the recent file.\r\nSuspicious offsets are in lists: 0, 20, 100\r\n\r\nFor version 7 base file (1.2.6 server) you have to use base offsets from list 0, 20, 100 !!!");
		this.radioButton_recentOffset.UseVisualStyleBackColor = true;
		this.radioButton_baseOffset.AutoSize = true;
		System.Drawing.Point location18 = new System.Drawing.Point(6, 47);
		this.radioButton_baseOffset.Location = location18;
		this.radioButton_baseOffset.Name = "radioButton_baseOffset";
		System.Drawing.Size size18 = new System.Drawing.Size(102, 17);
		this.radioButton_baseOffset.Size = size18;
		this.radioButton_baseOffset.TabIndex = 2;
		this.radioButton_baseOffset.TabStop = true;
		this.radioButton_baseOffset.Text = "Use Base Offset";
		this.toolTip.SetToolTip(this.radioButton_baseOffset, "Use the list offsets from the base file instead from the recent file.\r\nSuspicious offsets are in lists: 0, 20, 100\r\n\r\nFor version 7 base file (1.2.6 server) you have to use base offsets from list 0, 20, 100 !!!");
		this.radioButton_baseOffset.UseVisualStyleBackColor = true;
		this.radioButton_baseOffset.CheckedChanged += new System.EventHandler(check_offset);
		this.checkBox_removeList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.checkBox_removeList.AutoSize = true;
		System.Drawing.Point location19 = new System.Drawing.Point(701, 21);
		this.checkBox_removeList.Location = location19;
		this.checkBox_removeList.Name = "checkBox_removeList";
		System.Drawing.Size size19 = new System.Drawing.Size(85, 17);
		this.checkBox_removeList.Size = size19;
		this.checkBox_removeList.TabIndex = 1;
		this.checkBox_removeList.Text = "Remove List";
		this.toolTip.SetToolTip(this.checkBox_removeList, "Remove the selected list.");
		this.checkBox_removeList.UseVisualStyleBackColor = true;
		this.checkBox_removeList.CheckedChanged += new System.EventHandler(check_removeList);
		this.comboBox_lists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_lists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_lists.FormattingEnabled = true;
		System.Drawing.Point location20 = new System.Drawing.Point(6, 19);
		this.comboBox_lists.Location = location20;
		this.comboBox_lists.Name = "comboBox_lists";
		System.Drawing.Size size20 = new System.Drawing.Size(689, 21);
		this.comboBox_lists.Size = size20;
		this.comboBox_lists.TabIndex = 0;
		this.comboBox_lists.SelectedIndexChanged += new System.EventHandler(change_list);
		this.button_view.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		System.Drawing.Point location21 = new System.Drawing.Point(346, 546);
		this.button_view.Location = location21;
		this.button_view.Name = "button_view";
		System.Drawing.Size size21 = new System.Drawing.Size(100, 23);
		this.button_view.Size = size21;
		this.button_view.TabIndex = 2;
		this.button_view.Text = "View Rules...";
		this.button_view.UseVisualStyleBackColor = true;
		this.button_view.Click += new System.EventHandler(click_viewRules);
		this.button_import.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		System.Drawing.Point location22 = new System.Drawing.Point(240, 546);
		this.button_import.Location = location22;
		this.button_import.Name = "button_import";
		System.Drawing.Size size22 = new System.Drawing.Size(100, 23);
		this.button_import.Size = size22;
		this.button_import.TabIndex = 2;
		this.button_import.Text = "Import Rules...";
		this.button_import.UseVisualStyleBackColor = true;
		this.button_import.Click += new System.EventHandler(click_importRules);
		this.button_export.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		System.Drawing.Point location23 = new System.Drawing.Point(452, 546);
		this.button_export.Location = location23;
		this.button_export.Name = "button_export";
		System.Drawing.Size size23 = new System.Drawing.Size(100, 23);
		this.button_export.Size = size23;
		this.button_export.TabIndex = 2;
		this.button_export.Text = "Export Rules...";
		this.button_export.UseVisualStyleBackColor = true;
		this.button_export.Click += new System.EventHandler(click_exportRules);
		this.toolTip.AutomaticDelay = 0;
		this.toolTip.AutoPopDelay = 25000;
		this.toolTip.InitialDelay = 0;
		this.toolTip.ReshowDelay = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Size clientSize = new System.Drawing.Size(792, 573);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value19 = this.button_view;
		base.Controls.Add(value19);
		System.Windows.Forms.Button value20 = this.button_import;
		base.Controls.Add(value20);
		System.Windows.Forms.Button value21 = this.button_export;
		base.Controls.Add(value21);
		System.Windows.Forms.GroupBox value22 = this.groupBox2;
		base.Controls.Add(value22);
		System.Windows.Forms.GroupBox value23 = this.groupBox1;
		base.Controls.Add(value23);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "RulesWindow";
		base.ShowIcon = false;
		this.Text = "Element Structure Diff (Rules GUI)";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_values).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_fields).EndInit();
		base.ResumeLayout(false);
		System.Drawing.Size minimumSize = new System.Drawing.Size(860, 600);
		this.MinimumSize = minimumSize;
		System.GC.KeepAlive(this);
	}

	private int count_mismatches(int listIndex, int baseFieldIndex, int recentFieldIndex)
	{
		int num = 0;
		if (eRules[listIndex].RemoveValues[recentFieldIndex])
		{
			return -1;
		}
		if (baseFieldIndex >= (nint)eLC_base.Lists[listIndex].elementFields.LongLength)
		{
			return -1;
		}
		eListCollection eListCollection2 = eLC_recent;
		eList eList2 = eListCollection2.Lists[listIndex];
		if (recentFieldIndex >= (nint)eList2.elementFields.LongLength)
		{
			return -1;
		}
		int num2 = 0;
		int num3 = eList2.elementValues.Length;
		if (0 < num3)
		{
			while (num2 < (nint)eLC_base.Lists[listIndex].elementValues.LongLength && num2 < num3)
			{
				if (eLC_base.GetValue(listIndex, num2, baseFieldIndex) != eListCollection2.GetValue(listIndex, num2, recentFieldIndex))
				{
					num++;
				}
				num2++;
				eListCollection2 = eLC_recent;
				num3 = eListCollection2.Lists[listIndex].elementValues.Length;
				if (num2 >= num3)
				{
					break;
				}
			}
		}
		GC.KeepAlive(this);
		return num;
	}

	private void click_browse(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Elements File (*.data)|*.data|All Files (*.*)|*.*";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			Cursor = Cursors.AppStarting;
			dataGridView_fields.Rows.Clear();
			dataGridView_values.Rows.Clear();
			Column1.HeaderText = "Base Fields";
			Column2.HeaderText = "Recent Fields";
			Column7.HeaderText = "Base Values";
			Column8.HeaderText = "Recent Values";
			comboBox_lists.Items.Clear();
			if (sender == button_browseBase)
			{
				eLC_base = new eListCollection(openFileDialog.FileName, bMultithread: false);
				textBox_baseFile.Text = openFileDialog.FileName;
				short version = eLC_base.Version;
				textBox_baseVersion.Text = version.ToString();
			}
			if (sender == button_browseRecent)
			{
				eLC_recent = new eListCollection(openFileDialog.FileName, bMultithread: false);
				textBox_recentFile.Text = openFileDialog.FileName;
				short version2 = eLC_recent.Version;
				textBox_recentVersion.Text = version2.ToString();
			}
			eListCollection eListCollection2 = eLC_base;
			if (eListCollection2 != null)
			{
				eListCollection eListCollection3 = eLC_recent;
				if (eListCollection3 != null && (nint)eListCollection2.Lists.LongLength > 0)
				{
					int num = eListCollection3.Lists.Length;
					if (num > 0)
					{
						eRules = new RuleConfig[num];
						int num2 = 0;
						if (0 < (nint)eListCollection3.Lists.LongLength)
						{
							do
							{
								string text = ")";
								eList eList2 = eLC_recent.Lists[num2];
								int num3 = eList2.elementValues.Length;
								string text2 = " (";
								string listName = eList2.ListName;
								string text3 = "]: ";
								string text4 = "[";
								comboBox_lists.Items.Add(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text4 + num2, text3), listName), text2), num3), text));
								eRules[num2] = new RuleConfig();
								eRules[num2].RemoveList = false;
								eRules[num2].ReplaceOffset = false;
								eRules[num2].Offset = "";
								eRules[num2].RemoveValues = new bool[(nint)eLC_recent.Lists[num2].elementFields.LongLength];
								int num4 = 0;
								if (0 < (nint)eRules[num2].RemoveValues.LongLength)
								{
									do
									{
										eRules[num2].RemoveValues[num4] = false;
										num4++;
									}
									while (num4 < (nint)eRules[num2].RemoveValues.LongLength);
								}
								num2++;
							}
							while (num2 < (nint)eLC_recent.Lists.LongLength);
						}
					}
				}
			}
			Cursor = Cursors.Default;
		}
		GC.KeepAlive(this);
	}

	private void change_list(object sender, EventArgs e)
	{
		Cursor = Cursors.AppStarting;
		dataGridView_fields.Rows.Clear();
		dataGridView_values.Rows.Clear();
		Column1.HeaderText = "Base Fields";
		Column2.HeaderText = "Recent Fields";
		Column7.HeaderText = "Base Values";
		Column8.HeaderText = "Recent Values";
		int selectedIndex = comboBox_lists.SelectedIndex;
		if (selectedIndex > -1)
		{
			checkBox_removeList.Checked = eRules[selectedIndex].RemoveList;
			eListCollection eListCollection2 = eLC_base;
			eList[] lists = eListCollection2.Lists;
			if ((nint)lists.LongLength > selectedIndex && eListCollection2.ConversationListIndex != selectedIndex)
			{
				int num = lists[selectedIndex].elementFields.Length;
				string text = ")";
				string text2 = "Base Fields (";
				Column1.HeaderText = string.Concat(text2 + num, text);
				int num2 = eLC_recent.Lists[selectedIndex].elementFields.Length;
				string text3 = ")";
				string text4 = "Recent Fields (";
				Column2.HeaderText = string.Concat(text4 + num2, text3);
				int num3 = 0;
				if (eRules[selectedIndex].ReplaceOffset)
				{
					radioButton_baseOffset.Checked = true;
					radioButton_recentOffset.Checked = false;
				}
				else
				{
					radioButton_baseOffset.Checked = false;
					radioButton_recentOffset.Checked = true;
				}
				textBox_baseOffset.Text = eLC_base.GetOffset(selectedIndex);
				textBox_recentOffset.Text = eLC_recent.GetOffset(selectedIndex);
				int num4 = 0;
				if (0 < (nint)eLC_recent.Lists[selectedIndex].elementFields.LongLength)
				{
					do
					{
						bool flag = eRules[selectedIndex].RemoveValues[num4];
						bool flag2 = flag;
						if (flag)
						{
							num3--;
						}
						object[] values;
						if (!flag2)
						{
							eList eList2 = eLC_base.Lists[selectedIndex];
							if (num3 < (nint)eList2.elementFields.LongLength)
							{
								string[] array = new string[5]
								{
									eList2.elementTypes[num3],
									eLC_recent.Lists[selectedIndex].elementTypes[num4],
									count_mismatches(selectedIndex, num3, num4).ToString(),
									null,
									null
								};
								bool flag3 = eRules[selectedIndex].RemoveValues[num4];
								array[3] = flag3.ToString();
								array[4] = "Details";
								DataGridViewRowCollection rows = dataGridView_fields.Rows;
								values = array;
								rows.Add(values);
								goto IL_0359;
							}
						}
						string[] array2 = new string[5]
						{
							"",
							eLC_recent.Lists[selectedIndex].elementTypes[num4],
							count_mismatches(selectedIndex, num3, num4).ToString(),
							null,
							null
						};
						bool flag4 = eRules[selectedIndex].RemoveValues[num4];
						array2[3] = flag4.ToString();
						array2[4] = "Details";
						DataGridViewRowCollection rows2 = dataGridView_fields.Rows;
						values = array2;
						rows2.Add(values);
						goto IL_0359;
						IL_0359:
						int num5 = num4;
						int index = dataGridView_fields.Rows.Count - 1;
						dataGridView_fields.Rows[index].HeaderCell.Value = num5.ToString();
						num3++;
						num4++;
					}
					while (num4 < (nint)eLC_recent.Lists[selectedIndex].elementFields.LongLength);
				}
			}
		}
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void check_removeList(object sender, EventArgs e)
	{
		int selectedIndex = comboBox_lists.SelectedIndex;
		if (selectedIndex > -1)
		{
			eRules[selectedIndex].RemoveList = checkBox_removeList.Checked;
		}
		GC.KeepAlive(this);
	}

	private void check_offset(object sender, EventArgs e)
	{
		int selectedIndex = comboBox_lists.SelectedIndex;
		if (selectedIndex > -1)
		{
			if (radioButton_baseOffset.Checked)
			{
				eRules[selectedIndex].ReplaceOffset = true;
				eRules[selectedIndex].Offset = eLC_base.GetOffset(selectedIndex);
			}
			else
			{
				eRules[selectedIndex].ReplaceOffset = false;
				eRules[selectedIndex].Offset = "";
			}
		}
	}

	private void change_field(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void click_field(object sender, DataGridViewCellEventArgs e)
	{
		int selectedIndex = comboBox_lists.SelectedIndex;
		if (selectedIndex > -1)
		{
			if (e.ColumnIndex == 3 && e.RowIndex > -1)
			{
				int rowIndex = dataGridView_fields.FirstDisplayedCell.RowIndex;
				int columnIndex = dataGridView_fields.FirstDisplayedCell.ColumnIndex;
				DataGridView dataGridView = dataGridView_fields;
				ref bool reference = ref eRules[selectedIndex].RemoveValues[e.RowIndex];
				reference = Convert.ToBoolean(dataGridView.Rows[e.RowIndex].Cells[e.ColumnIndex].EditedFormattedValue);
				change_list(null, null);
				dataGridView_fields.FirstDisplayedCell = dataGridView_fields.Rows[rowIndex].Cells[columnIndex];
			}
			if (e.ColumnIndex == 4 && e.RowIndex > -1)
			{
				Cursor = Cursors.AppStarting;
				dataGridView_values.Rows.Clear();
				Column7.HeaderText = "Base Values";
				Column8.HeaderText = "Recent Values";
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				if (0 < e.RowIndex)
				{
					do
					{
						if (eRules[selectedIndex].RemoveValues[num3])
						{
							num--;
						}
						num++;
						num2++;
						num3++;
					}
					while (num3 < e.RowIndex);
				}
				if (num2 < (nint)eLC_recent.Lists[selectedIndex].elementFields.LongLength)
				{
					int num4 = eLC_base.Lists[selectedIndex].elementValues.Length;
					string text = ")";
					string text2 = "Base Values (";
					Column7.HeaderText = string.Concat(text2 + num4, text);
					int num5 = eLC_recent.Lists[selectedIndex].elementValues.Length;
					string text3 = ")";
					string text4 = "Recent Values (";
					Column8.HeaderText = string.Concat(text4 + num5, text3);
					int num6 = 0;
					if (0 < (nint)eLC_recent.Lists[selectedIndex].elementValues.LongLength)
					{
						do
						{
							eListCollection eListCollection2 = eLC_base;
							eList eList2 = eListCollection2.Lists[selectedIndex];
							if (num6 >= (nint)eList2.elementValues.LongLength || num >= (nint)eList2.elementFields.LongLength || eRules[selectedIndex].RemoveValues[num2])
							{
								string[] array = new string[2]
								{
									"",
									eLC_recent.GetValue(selectedIndex, num6, num2)
								};
								DataGridViewRowCollection rows = dataGridView_values.Rows;
								object[] values = array;
								rows.Add(values);
							}
							else
							{
								string[] array2 = new string[2]
								{
									eListCollection2.GetValue(selectedIndex, num6, num),
									eLC_recent.GetValue(selectedIndex, num6, num2)
								};
								DataGridViewRowCollection rows2 = dataGridView_values.Rows;
								object[] values = array2;
								rows2.Add(values);
							}
							int num7 = num6;
							int index = dataGridView_values.Rows.Count - 1;
							dataGridView_values.Rows[index].HeaderCell.Value = num7.ToString();
							num6++;
						}
						while (num6 < (nint)eLC_recent.Lists[selectedIndex].elementValues.LongLength);
					}
				}
				Cursor = Cursors.Default;
			}
		}
		GC.KeepAlive(this);
	}

	private void click_viewRules(object sender, EventArgs e)
	{
		if (eRules != null)
		{
			string text = "";
			text += "##############################\r\n";
			short version = eLC_base.Version;
			short version2 = eLC_recent.Version;
			string text2 = " ####\r\n";
			string text3 = " -> v";
			string text4 = "#### RULES FOR v";
			text = string.Concat(text, string.Concat(string.Concat(string.Concat(text4 + version2, text3), version.ToString()), text2));
			text += "##############################\r\n";
			short version3 = eLC_base.Version;
			string text5 = "\r\nSETVERSION|";
			text = string.Concat(text, text5 + version3);
			short signature = eLC_base.Signature;
			string text6 = "\r\n";
			string text7 = "\r\nSETSIGNATURE|";
			text = string.Concat(text, string.Concat(text7 + signature, text6));
			int num = 0;
			RuleConfig[] array = eRules;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					if (array[num].RemoveList)
					{
						int num2 = num;
						string text8 = "\r\nREMOVELIST:";
						text = string.Concat(text, text8 + num2);
					}
					num++;
					array = eRules;
				}
				while (num < (nint)array.LongLength);
			}
			text += "\r\n";
			int num3 = 0;
			RuleConfig[] array2 = eRules;
			if (0 < (nint)array2.LongLength)
			{
				do
				{
					RuleConfig ruleConfig = array2[num3];
					if (ruleConfig.ReplaceOffset)
					{
						int num4 = num3;
						string offset = ruleConfig.Offset;
						string text9 = "|";
						string text10 = "\r\nREPLACEOFFSET:";
						text = string.Concat(text, string.Concat(string.Concat(text10 + num4, text9), offset));
					}
					num3++;
					array2 = eRules;
				}
				while (num3 < (nint)array2.LongLength);
			}
			bool flag = true;
			int num5 = 0;
			if (0 < (nint)eRules.LongLength)
			{
				do
				{
					if (flag)
					{
						text += "\r\n";
						flag = false;
					}
					int num6 = 0;
					bool[] removeValues = eRules[num5].RemoveValues;
					if (0 < (nint)removeValues.LongLength)
					{
						do
						{
							if (removeValues[num6])
							{
								int num7 = num6;
								int num8 = num5;
								string text11 = ":";
								string text12 = "\r\nREMOVEVALUE:";
								text = string.Concat(text, string.Concat(string.Concat(text12 + num8, text11), num7.ToString()));
								flag = true;
							}
							num6++;
							removeValues = eRules[num5].RemoveValues;
						}
						while (num6 < (nint)removeValues.LongLength);
					}
					num5++;
				}
				while (num5 < (nint)eRules.LongLength);
			}
			short version4 = eLC_base.Version;
			short version5 = eLC_recent.Version;
			string text13 = " -> v";
			new DebugWindow(string.Concat(string.Concat("Rules v" + version5, text13), version4.ToString()), text);
		}
		GC.KeepAlive(this);
	}

	private void click_importRules(object sender, EventArgs e)
	{
		if (eRules != null)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Rules File (*.rules)|*.rules|All Files (*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
			{
				Cursor = Cursors.AppStarting;
				StreamReader streamReader = new StreamReader(openFileDialog.FileName);
				string text = streamReader.ReadLine();
				if (text != null)
				{
					do
					{
						Application.DoEvents();
						if (text != "" && !text.StartsWith("#"))
						{
							if (text.StartsWith("REMOVELIST:"))
							{
								string[] array = text.Split(':');
								eRules[Convert.ToInt32(array[1])].RemoveList = true;
							}
							if (text.StartsWith("REPLACEOFFSET:"))
							{
								int num = Convert.ToInt32(text.Split(':', '|')[1]);
								eRules[num].ReplaceOffset = true;
								eRules[num].Offset = eLC_base.GetOffset(num);
							}
							if (text.StartsWith("REMOVEVALUE:"))
							{
								string[] array2 = text.Split(':');
								int num2 = Convert.ToInt32(array2[2]);
								eRules[Convert.ToInt32(array2[1])].RemoveValues[num2] = true;
							}
						}
						text = streamReader.ReadLine();
					}
					while (text != null);
				}
				streamReader.Close();
				change_list(null, null);
				Cursor = Cursors.Default;
			}
		}
		GC.KeepAlive(this);
	}

	private void click_exportRules(object sender, EventArgs e)
	{
		if (eRules != null)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "Rules File (*.rules)|*.rules|All Files (*.*)|*.*";
			short version = eLC_base.Version;
			short version2 = eLC_recent.Version;
			string text = ".rules";
			string text2 = " = PW_v";
			string text3 = "PW_v";
			saveFileDialog.FileName = string.Concat(string.Concat(string.Concat(text3 + version2, text2), version.ToString()), text);
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				Cursor = Cursors.AppStarting;
				StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
				streamWriter.WriteLine("##############################");
				short version3 = eLC_base.Version;
				short version4 = eLC_recent.Version;
				string text4 = " ####";
				string text5 = " -> v";
				string text6 = "#### RULES FOR v";
				streamWriter.WriteLine(string.Concat(string.Concat(string.Concat(text6 + version4, text5), version3.ToString()), text4));
				streamWriter.WriteLine("##############################");
				streamWriter.WriteLine();
				short version5 = eLC_base.Version;
				string text7 = "SETVERSION|";
				streamWriter.WriteLine(text7 + version5);
				short signature = eLC_base.Signature;
				string text8 = "SETSIGNATURE|";
				streamWriter.WriteLine(text8 + signature);
				streamWriter.WriteLine();
				int num = 0;
				RuleConfig[] array = eRules;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						if (array[num].RemoveList)
						{
							int num2 = num;
							string text9 = "REMOVELIST:";
							streamWriter.WriteLine(text9 + num2);
						}
						num++;
						array = eRules;
					}
					while (num < (nint)array.LongLength);
				}
				streamWriter.WriteLine();
				int num3 = 0;
				RuleConfig[] array2 = eRules;
				if (0 < (nint)array2.LongLength)
				{
					do
					{
						RuleConfig ruleConfig = array2[num3];
						if (ruleConfig.ReplaceOffset)
						{
							int num4 = num3;
							string offset = ruleConfig.Offset;
							string text10 = "|";
							string text11 = "REPLACEOFFSET:";
							streamWriter.WriteLine(string.Concat(string.Concat(text11 + num4, text10), offset));
						}
						num3++;
						array2 = eRules;
					}
					while (num3 < (nint)array2.LongLength);
				}
				bool flag = true;
				int num5 = 0;
				if (0 < (nint)eRules.LongLength)
				{
					do
					{
						if (flag)
						{
							streamWriter.WriteLine();
							flag = false;
						}
						int num6 = 0;
						bool[] removeValues = eRules[num5].RemoveValues;
						if (0 < (nint)removeValues.LongLength)
						{
							do
							{
								if (removeValues[num6])
								{
									int num7 = num6;
									int num8 = num5;
									string text12 = ":";
									string text13 = "REMOVEVALUE:";
									streamWriter.WriteLine(string.Concat(string.Concat(text13 + num8, text12), num7.ToString()));
									flag = true;
								}
								num6++;
								removeValues = eRules[num5].RemoveValues;
							}
							while (num6 < (nint)removeValues.LongLength);
						}
						num5++;
					}
					while (num5 < (nint)eRules.LongLength);
				}
				streamWriter.Close();
				Cursor = Cursors.Default;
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
