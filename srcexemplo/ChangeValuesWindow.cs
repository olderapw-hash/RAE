using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class ChangeValuesWindow : Form
{
	private CommonStorage CStorage;

	private string[] result;

	private TextBox txtFind;

	private RadioButton optReplace;

	private Label label1;

	private Label label2;

	private TextBox txtReplace;

	private SettingsClass Prof;

	private NumericUpDown range_FirstValue;

	private RadioButton optRange;

	private Label label3;

	private Label label5;

	private NumericUpDown range_Step;

	private Label label6;

	private NumericUpDown rnd_MaxValue;

	private Label label7;

	private NumericUpDown rnd_MinValue;

	private RadioButton optRandom;

	private GroupBox groupBox1;

	private GroupBox grpReplace;

	private GroupBox groupBox3;

	private Label label8;

	private GroupBox groupBox4;

	private GroupBox groupBox5;

	private Label Preview;

	private LinkLabel lblPasteOldValueVar;

	private bool loaded;

	private bool bExactlyFloat;

	private RadioButton optSortAscending;

	private RadioButton optSortDescending;

	private RadioButton optRemoveDuplicates;

	private bool bExactlyInt;

	private Button cmdcancel;

	private Button cmdok;

	private TextBox txtValue;

	private RadioButton optSet;

	private RadioButton optRecalculate;

	private ComboBox Operation;

	private NumericUpDown Factor;

	public Container components;

	public ChangeValuesWindow(string value, CommonStorage ref_CStorage, [MarshalAs(UnmanagedType.U1)] bool IsFloat, [MarshalAs(UnmanagedType.U1)] bool IsInt)
	{
		try
		{
			loaded = false;
			InitializeComponent();
			bExactlyFloat = IsFloat;
			bExactlyInt = IsInt;
			CStorage = ref_CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			Operation.SelectedIndex = 0;
			Prof = CommonStorage.Profile;
			txtValue.Text = value;
			if (global::RSGlobal.RSGlobal.IsNumber(value))
			{
				range_FirstValue.Text = value;
				double num = Convert.ToDouble(value);
				rnd_MinValue.Text = num.ToString();
				double num2 = Convert.ToDouble(value) + 10.0;
				rnd_MaxValue.Text = num2.ToString();
			}
			if (bExactlyInt)
			{
				rnd_MinValue.DecimalPlaces = 0;
				rnd_MaxValue.DecimalPlaces = 0;
				range_FirstValue.DecimalPlaces = 0;
				range_Step.DecimalPlaces = 0;
			}
			byte b = (byte)((!bExactlyFloat && !bExactlyInt) ? 1u : 0u);
			grpReplace.Enabled = b != 0;
			optReplace.Enabled = grpReplace.Enabled;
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
		((IDisposable)components)?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangeValuesWindow));
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdok = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.optSet = new System.Windows.Forms.RadioButton();
		this.optRecalculate = new System.Windows.Forms.RadioButton();
		this.Operation = new System.Windows.Forms.ComboBox();
		this.Factor = new System.Windows.Forms.NumericUpDown();
		this.txtFind = new System.Windows.Forms.TextBox();
		this.optReplace = new System.Windows.Forms.RadioButton();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.txtReplace = new System.Windows.Forms.TextBox();
		this.range_FirstValue = new System.Windows.Forms.NumericUpDown();
		this.optRange = new System.Windows.Forms.RadioButton();
		this.label3 = new System.Windows.Forms.Label();
		this.label5 = new System.Windows.Forms.Label();
		this.range_Step = new System.Windows.Forms.NumericUpDown();
		this.label6 = new System.Windows.Forms.Label();
		this.rnd_MaxValue = new System.Windows.Forms.NumericUpDown();
		this.label7 = new System.Windows.Forms.Label();
		this.rnd_MinValue = new System.Windows.Forms.NumericUpDown();
		this.optRandom = new System.Windows.Forms.RadioButton();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.lblPasteOldValueVar = new System.Windows.Forms.LinkLabel();
		this.grpReplace = new System.Windows.Forms.GroupBox();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.label8 = new System.Windows.Forms.Label();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.groupBox5 = new System.Windows.Forms.GroupBox();
		this.Preview = new System.Windows.Forms.Label();
		this.optSortAscending = new System.Windows.Forms.RadioButton();
		this.optSortDescending = new System.Windows.Forms.RadioButton();
		this.optRemoveDuplicates = new System.Windows.Forms.RadioButton();
		((System.ComponentModel.ISupportInitialize)this.Factor).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.range_FirstValue).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.range_Step).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rnd_MaxValue).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.rnd_MinValue).BeginInit();
		this.groupBox1.SuspendLayout();
		this.grpReplace.SuspendLayout();
		this.groupBox3.SuspendLayout();
		this.groupBox4.SuspendLayout();
		this.groupBox5.SuspendLayout();
		base.SuspendLayout();
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(328, 430);
		this.cmdcancel.Location = location;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size = new System.Drawing.Size(308, 38);
		this.cmdcancel.Size = size;
		this.cmdcancel.TabIndex = 33;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(3, 430);
		this.cmdok.Location = location2;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size2 = new System.Drawing.Size(318, 38);
		this.cmdok.Size = size2;
		this.cmdok.TabIndex = 0;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Accept [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.txtValue.AcceptsReturn = true;
		this.txtValue.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(6, 21);
		this.txtValue.Location = location3;
		this.txtValue.Multiline = true;
		this.txtValue.Name = "txtValue";
		this.txtValue.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		System.Drawing.Size size3 = new System.Drawing.Size(616, 74);
		this.txtValue.Size = size3;
		this.txtValue.TabIndex = 1;
		this.txtValue.TextChanged += new System.EventHandler(textValueChanged);
		this.txtValue.Enter += new System.EventHandler(txtValue_Enter);
		this.optSet.AutoCheck = false;
		this.optSet.AutoSize = true;
		this.optSet.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location4 = new System.Drawing.Point(6, -2);
		this.optSet.Location = location4;
		this.optSet.Name = "optSet";
		System.Drawing.Size size4 = new System.Drawing.Size(124, 19);
		this.optSet.Size = size4;
		this.optSet.TabIndex = 2;
		this.optSet.Text = "Set value";
		this.optSet.UseVisualStyleBackColor = true;
		this.optSet.Click += new System.EventHandler(ChangeMode);
		this.optRecalculate.AutoCheck = false;
		this.optRecalculate.AutoSize = true;
		this.optRecalculate.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location5 = new System.Drawing.Point(6, -2);
		this.optRecalculate.Location = location5;
		this.optRecalculate.Name = "optRecalculate";
		System.Drawing.Size size5 = new System.Drawing.Size(157, 19);
		this.optRecalculate.Size = size5;
		this.optRecalculate.TabIndex = 1;
		this.optRecalculate.Text = "Recalculate values";
		this.optRecalculate.UseVisualStyleBackColor = true;
		this.optRecalculate.Click += new System.EventHandler(ChangeMode);
		this.Operation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.Operation.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.Operation.FormattingEnabled = true;
		object[] items = new object[4] { "Add to values [+]", "Subtract from values [-]", "Multiply value by [*]", "Divide values by [/]" };
		this.Operation.Items.AddRange(items);
		System.Drawing.Point location6 = new System.Drawing.Point(77, 19);
		this.Operation.Location = location6;
		this.Operation.Name = "Operation";
		System.Drawing.Size size6 = new System.Drawing.Size(219, 21);
		this.Operation.Size = size6;
		this.Operation.TabIndex = 36;
		this.Operation.SelectedIndexChanged += new System.EventHandler(Operation_SelectedIndexChanged);
		this.Operation.Enter += new System.EventHandler(Operation_Enter);
		this.Factor.DecimalPlaces = 7;
		System.Drawing.Point location7 = new System.Drawing.Point(9, 50);
		this.Factor.Location = location7;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Factor.Margin = margin;
		decimal maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.Factor.Maximum = maximum;
		decimal minimum = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.Factor.Minimum = minimum;
		this.Factor.Name = "Factor";
		System.Drawing.Size size7 = new System.Drawing.Size(287, 22);
		this.Factor.Size = size7;
		this.Factor.TabIndex = 37;
		this.Factor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.Factor.Value = value;
		this.Factor.ValueChanged += new System.EventHandler(numValueChanged);
		this.Factor.Enter += new System.EventHandler(Factor_Enter);
		this.txtFind.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location8 = new System.Drawing.Point(100, 24);
		this.txtFind.Location = location8;
		this.txtFind.Name = "txtFind";
		System.Drawing.Size size8 = new System.Drawing.Size(205, 22);
		this.txtFind.Size = size8;
		this.txtFind.TabIndex = 39;
		this.txtFind.TextChanged += new System.EventHandler(textValueChanged);
		this.txtFind.Enter += new System.EventHandler(txtFind_Enter);
		this.optReplace.AutoCheck = false;
		this.optReplace.AutoSize = true;
		this.optReplace.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location9 = new System.Drawing.Point(6, -1);
		this.optReplace.Location = location9;
		this.optReplace.Name = "optReplace";
		System.Drawing.Size size9 = new System.Drawing.Size(241, 19);
		this.optReplace.Size = size9;
		this.optReplace.TabIndex = 38;
		this.optReplace.Text = "Textual replacement of values (Replace)";
		this.optReplace.UseVisualStyleBackColor = true;
		this.optReplace.Click += new System.EventHandler(ChangeMode);
		this.label1.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(11, 26);
		this.label1.Location = location10;
		this.label1.Name = "label1";
		System.Drawing.Size size10 = new System.Drawing.Size(43, 13);
		this.label1.Size = size10;
		this.label1.TabIndex = 40;
		this.label1.Text = "Find:";
		this.label2.AutoSize = true;
		System.Drawing.Point location11 = new System.Drawing.Point(11, 52);
		this.label2.Location = location11;
		this.label2.Name = "label2";
		System.Drawing.Size size11 = new System.Drawing.Size(77, 13);
		this.label2.Size = size11;
		this.label2.TabIndex = 42;
		this.label2.Text = "Replace with:";
		this.txtReplace.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location12 = new System.Drawing.Point(100, 50);
		this.txtReplace.Location = location12;
		this.txtReplace.Name = "txtReplace";
		System.Drawing.Size size12 = new System.Drawing.Size(205, 22);
		this.txtReplace.Size = size12;
		this.txtReplace.TabIndex = 41;
		this.txtReplace.TextChanged += new System.EventHandler(textValueChanged);
		this.txtReplace.Enter += new System.EventHandler(txtReplace_Enter);
		this.range_FirstValue.DecimalPlaces = 7;
		System.Drawing.Point location13 = new System.Drawing.Point(146, 23);
		this.range_FirstValue.Location = location13;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.range_FirstValue.Margin = margin2;
		decimal maximum2 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.range_FirstValue.Maximum = maximum2;
		decimal minimum2 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.range_FirstValue.Minimum = minimum2;
		this.range_FirstValue.Name = "range_FirstValue";
		System.Drawing.Size size13 = new System.Drawing.Size(157, 22);
		this.range_FirstValue.Size = size13;
		this.range_FirstValue.TabIndex = 44;
		this.range_FirstValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value2 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.range_FirstValue.Value = value2;
		this.range_FirstValue.ValueChanged += new System.EventHandler(numValueChanged);
		this.range_FirstValue.Enter += new System.EventHandler(range_FirstValue_Enter);
		this.optRange.AutoCheck = false;
		this.optRange.AutoSize = true;
		this.optRange.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location14 = new System.Drawing.Point(6, -2);
		this.optRange.Location = location14;
		this.optRange.Name = "optRange";
		System.Drawing.Size size14 = new System.Drawing.Size(179, 19);
		this.optRange.Size = size14;
		this.optRange.TabIndex = 43;
		this.optRange.Text = "Set value range";
		this.optRange.UseVisualStyleBackColor = true;
		this.optRange.Click += new System.EventHandler(ChangeMode);
		this.label3.AutoSize = true;
		System.Drawing.Point location15 = new System.Drawing.Point(9, 25);
		this.label3.Location = location15;
		this.label3.Name = "label3";
		System.Drawing.Size size15 = new System.Drawing.Size(123, 13);
		this.label3.Size = size15;
		this.label3.TabIndex = 45;
		this.label3.Text = "Initial value:";
		this.label5.AutoSize = true;
		System.Drawing.Point location16 = new System.Drawing.Point(9, 51);
		this.label5.Location = location16;
		this.label5.Name = "label5";
		System.Drawing.Size size16 = new System.Drawing.Size(109, 13);
		this.label5.Size = size16;
		this.label5.TabIndex = 49;
		this.label5.Text = "On each step +:";
		this.range_Step.DecimalPlaces = 7;
		System.Drawing.Point location17 = new System.Drawing.Point(146, 49);
		this.range_Step.Location = location17;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.range_Step.Margin = margin3;
		decimal maximum3 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.range_Step.Maximum = maximum3;
		decimal minimum3 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.range_Step.Minimum = minimum3;
		this.range_Step.Name = "range_Step";
		System.Drawing.Size size17 = new System.Drawing.Size(157, 22);
		this.range_Step.Size = size17;
		this.range_Step.TabIndex = 48;
		this.range_Step.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value3 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.range_Step.Value = value3;
		this.range_Step.ValueChanged += new System.EventHandler(numValueChanged);
		this.range_Step.Enter += new System.EventHandler(range_Step_Enter);
		this.label6.AutoSize = true;
		System.Drawing.Point location18 = new System.Drawing.Point(6, 51);
		this.label6.Location = location18;
		this.label6.Name = "label6";
		System.Drawing.Size size18 = new System.Drawing.Size(144, 13);
		this.label6.Size = size18;
		this.label6.TabIndex = 54;
		this.label6.Text = "Maximum value:";
		this.rnd_MaxValue.DecimalPlaces = 3;
		System.Drawing.Point location19 = new System.Drawing.Point(165, 49);
		this.rnd_MaxValue.Location = location19;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.rnd_MaxValue.Margin = margin4;
		decimal maximum4 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.rnd_MaxValue.Maximum = maximum4;
		decimal minimum4 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.rnd_MaxValue.Minimum = minimum4;
		this.rnd_MaxValue.Name = "rnd_MaxValue";
		System.Drawing.Size size19 = new System.Drawing.Size(135, 22);
		this.rnd_MaxValue.Size = size19;
		this.rnd_MaxValue.TabIndex = 53;
		this.rnd_MaxValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value4 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.rnd_MaxValue.Value = value4;
		this.rnd_MaxValue.ValueChanged += new System.EventHandler(numValueChanged);
		this.rnd_MaxValue.Enter += new System.EventHandler(rnd_MaxValue_Enter);
		this.label7.AutoSize = true;
		System.Drawing.Point location20 = new System.Drawing.Point(6, 25);
		this.label7.Location = location20;
		this.label7.Name = "label7";
		System.Drawing.Size size20 = new System.Drawing.Size(141, 13);
		this.label7.Size = size20;
		this.label7.TabIndex = 52;
		this.label7.Text = "Minimum value:";
		this.rnd_MinValue.DecimalPlaces = 3;
		System.Drawing.Point location21 = new System.Drawing.Point(165, 23);
		this.rnd_MinValue.Location = location21;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.rnd_MinValue.Margin = margin5;
		decimal maximum5 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.rnd_MinValue.Maximum = maximum5;
		decimal minimum5 = new decimal(new int[4] { 2000000000, 0, 0, -2147483648 });
		this.rnd_MinValue.Minimum = minimum5;
		this.rnd_MinValue.Name = "rnd_MinValue";
		System.Drawing.Size size21 = new System.Drawing.Size(135, 22);
		this.rnd_MinValue.Size = size21;
		this.rnd_MinValue.TabIndex = 51;
		this.rnd_MinValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value5 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.rnd_MinValue.Value = value5;
		this.rnd_MinValue.ValueChanged += new System.EventHandler(numValueChanged);
		this.rnd_MinValue.Enter += new System.EventHandler(rnd_MinValue_Enter);
		this.optRandom.AutoCheck = false;
		this.optRandom.AutoSize = true;
		this.optRandom.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location22 = new System.Drawing.Point(6, -2);
		this.optRandom.Location = location22;
		this.optRandom.Name = "optRandom";
		System.Drawing.Size size22 = new System.Drawing.Size(245, 19);
		this.optRandom.Size = size22;
		this.optRandom.TabIndex = 50;
		this.optRandom.Text = "Set random values (Random)";
		this.optRandom.UseVisualStyleBackColor = true;
		this.optRandom.Click += new System.EventHandler(ChangeMode);
		System.Windows.Forms.LinkLabel value6 = this.lblPasteOldValueVar;
		this.groupBox1.Controls.Add(value6);
		System.Windows.Forms.RadioButton value7 = this.optSet;
		this.groupBox1.Controls.Add(value7);
		System.Windows.Forms.TextBox value8 = this.txtValue;
		this.groupBox1.Controls.Add(value8);
		System.Drawing.Point location23 = new System.Drawing.Point(5, 7);
		this.groupBox1.Location = location23;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size23 = new System.Drawing.Size(629, 116);
		this.groupBox1.Size = size23;
		this.groupBox1.TabIndex = 55;
		this.groupBox1.TabStop = false;
		this.lblPasteOldValueVar.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location24 = new System.Drawing.Point(4, 96);
		this.lblPasteOldValueVar.Location = location24;
		this.lblPasteOldValueVar.Name = "lblPasteOldValueVar";
		System.Drawing.Size size24 = new System.Drawing.Size(617, 16);
		this.lblPasteOldValueVar.Size = size24;
		this.lblPasteOldValueVar.TabIndex = 4;
		this.lblPasteOldValueVar.TabStop = true;
		this.lblPasteOldValueVar.Text = "Tip: old value can be inserted by inserting the variable $oldvalue";
		this.lblPasteOldValueVar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblPasteOldValueVar.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblPasteOldValueVar_LinkClicked);
		System.Windows.Forms.RadioButton value9 = this.optReplace;
		this.grpReplace.Controls.Add(value9);
		System.Windows.Forms.TextBox value10 = this.txtFind;
		this.grpReplace.Controls.Add(value10);
		System.Windows.Forms.Label value11 = this.label1;
		this.grpReplace.Controls.Add(value11);
		System.Windows.Forms.TextBox value12 = this.txtReplace;
		this.grpReplace.Controls.Add(value12);
		System.Windows.Forms.Label value13 = this.label2;
		this.grpReplace.Controls.Add(value13);
		System.Drawing.Point location25 = new System.Drawing.Point(5, 129);
		this.grpReplace.Location = location25;
		this.grpReplace.Name = "grpReplace";
		System.Drawing.Size size25 = new System.Drawing.Size(318, 83);
		this.grpReplace.Size = size25;
		this.grpReplace.TabIndex = 3;
		this.grpReplace.TabStop = false;
		System.Windows.Forms.Label value14 = this.label8;
		this.groupBox3.Controls.Add(value14);
		System.Windows.Forms.RadioButton value15 = this.optRecalculate;
		this.groupBox3.Controls.Add(value15);
		System.Windows.Forms.ComboBox operation = this.Operation;
		this.groupBox3.Controls.Add(operation);
		System.Windows.Forms.NumericUpDown factor = this.Factor;
		this.groupBox3.Controls.Add(factor);
		System.Drawing.Point location26 = new System.Drawing.Point(329, 129);
		this.groupBox3.Location = location26;
		this.groupBox3.Name = "groupBox3";
		System.Drawing.Size size26 = new System.Drawing.Size(305, 81);
		this.groupBox3.Size = size26;
		this.groupBox3.TabIndex = 3;
		this.groupBox3.TabStop = false;
		this.label8.AutoSize = true;
		System.Drawing.Point location27 = new System.Drawing.Point(6, 21);
		this.label8.Location = location27;
		this.label8.Name = "label8";
		System.Drawing.Size size27 = new System.Drawing.Size(60, 13);
		this.label8.Size = size27;
		this.label8.TabIndex = 53;
		this.label8.Text = "Action:";
		System.Windows.Forms.RadioButton value16 = this.optRange;
		this.groupBox4.Controls.Add(value16);
		System.Windows.Forms.NumericUpDown value17 = this.range_FirstValue;
		this.groupBox4.Controls.Add(value17);
		System.Windows.Forms.Label value18 = this.label3;
		this.groupBox4.Controls.Add(value18);
		System.Windows.Forms.NumericUpDown value19 = this.range_Step;
		this.groupBox4.Controls.Add(value19);
		System.Windows.Forms.Label value20 = this.label5;
		this.groupBox4.Controls.Add(value20);
		System.Drawing.Point location28 = new System.Drawing.Point(5, 218);
		this.groupBox4.Location = location28;
		this.groupBox4.Name = "groupBox4";
		System.Drawing.Size size28 = new System.Drawing.Size(316, 81);
		this.groupBox4.Size = size28;
		this.groupBox4.TabIndex = 56;
		this.groupBox4.TabStop = false;
		System.Windows.Forms.RadioButton value21 = this.optRandom;
		this.groupBox5.Controls.Add(value21);
		System.Windows.Forms.NumericUpDown value22 = this.rnd_MinValue;
		this.groupBox5.Controls.Add(value22);
		System.Windows.Forms.Label value23 = this.label7;
		this.groupBox5.Controls.Add(value23);
		System.Windows.Forms.NumericUpDown value24 = this.rnd_MaxValue;
		this.groupBox5.Controls.Add(value24);
		System.Windows.Forms.Label value25 = this.label6;
		this.groupBox5.Controls.Add(value25);
		System.Drawing.Point location29 = new System.Drawing.Point(327, 218);
		this.groupBox5.Location = location29;
		this.groupBox5.Name = "groupBox5";
		System.Drawing.Size size29 = new System.Drawing.Size(307, 81);
		this.groupBox5.Size = size29;
		this.groupBox5.TabIndex = 4;
		this.groupBox5.TabStop = false;
		System.Drawing.Color white = System.Drawing.Color.White;
		this.Preview.BackColor = white;
		this.Preview.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.Preview.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location30 = new System.Drawing.Point(5, 361);
		this.Preview.Location = location30;
		this.Preview.Name = "Preview";
		System.Drawing.Size size30 = new System.Drawing.Size(629, 63);
		this.Preview.Size = size30;
		this.Preview.TabIndex = 57;
		this.Preview.Text = "Preview...";
		this.Preview.Click += new System.EventHandler(Preview_Click);
		this.Preview.MouseClick += new System.Windows.Forms.MouseEventHandler(Preview_MouseClick);
		this.optSortAscending.AutoCheck = false;
		this.optSortAscending.AutoSize = true;
		this.optSortAscending.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location31 = new System.Drawing.Point(5, 305);
		this.optSortAscending.Location = location31;
		this.optSortAscending.Name = "optSortAscending";
		System.Drawing.Size size31 = new System.Drawing.Size(286, 19);
		this.optSortAscending.Size = size31;
		this.optSortAscending.TabIndex = 58;
		this.optSortAscending.Text = "Sort values by ascending (0 -> 10)";
		this.optSortAscending.UseVisualStyleBackColor = true;
		this.optSortAscending.Click += new System.EventHandler(ChangeMode);
		this.optSortDescending.AutoCheck = false;
		this.optSortDescending.AutoSize = true;
		this.optSortDescending.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location32 = new System.Drawing.Point(327, 305);
		this.optSortDescending.Location = location32;
		this.optSortDescending.Name = "optSortDescending";
		System.Drawing.Size size32 = new System.Drawing.Size(272, 19);
		this.optSortDescending.Size = size32;
		this.optSortDescending.TabIndex = 59;
		this.optSortDescending.Text = "Sort values by descending (10 -> 0)";
		this.optSortDescending.UseVisualStyleBackColor = true;
		this.optSortDescending.Click += new System.EventHandler(ChangeMode);
		this.optRemoveDuplicates.AutoCheck = false;
		this.optRemoveDuplicates.AutoSize = true;
		this.optRemoveDuplicates.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location33 = new System.Drawing.Point(5, 330);
		this.optRemoveDuplicates.Location = location33;
		this.optRemoveDuplicates.Name = "optRemoveDuplicates";
		System.Drawing.Size size33 = new System.Drawing.Size(214, 19);
		this.optRemoveDuplicates.Size = size33;
		this.optRemoveDuplicates.TabIndex = 60;
		this.optRemoveDuplicates.Text = "Delete duplicate values (keep unique)";
		this.optRemoveDuplicates.UseVisualStyleBackColor = true;
		this.optRemoveDuplicates.Click += new System.EventHandler(ChangeMode);
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(640, 470);
		base.ClientSize = clientSize;
		System.Windows.Forms.RadioButton value26 = this.optRemoveDuplicates;
		base.Controls.Add(value26);
		System.Windows.Forms.RadioButton value27 = this.optSortDescending;
		base.Controls.Add(value27);
		System.Windows.Forms.RadioButton value28 = this.optSortAscending;
		base.Controls.Add(value28);
		System.Windows.Forms.Label preview = this.Preview;
		base.Controls.Add(preview);
		System.Windows.Forms.GroupBox value29 = this.groupBox5;
		base.Controls.Add(value29);
		System.Windows.Forms.GroupBox value30 = this.groupBox4;
		base.Controls.Add(value30);
		System.Windows.Forms.GroupBox value31 = this.groupBox3;
		base.Controls.Add(value31);
		System.Windows.Forms.GroupBox value32 = this.grpReplace;
		base.Controls.Add(value32);
		System.Windows.Forms.GroupBox value33 = this.groupBox1;
		base.Controls.Add(value33);
		System.Windows.Forms.Button value34 = this.cmdcancel;
		base.Controls.Add(value34);
		System.Windows.Forms.Button value35 = this.cmdok;
		base.Controls.Add(value35);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin6;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ChangeValuesWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Actions with values";
		base.Load += new System.EventHandler(ChangeValuesWindow_Load);
		base.Shown += new System.EventHandler(ChangeValuesWindow_Shown);
		((System.ComponentModel.ISupportInitialize)this.Factor).EndInit();
		((System.ComponentModel.ISupportInitialize)this.range_FirstValue).EndInit();
		((System.ComponentModel.ISupportInitialize)this.range_Step).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rnd_MaxValue).EndInit();
		((System.ComponentModel.ISupportInitialize)this.rnd_MinValue).EndInit();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.grpReplace.ResumeLayout(false);
		this.grpReplace.PerformLayout();
		this.groupBox3.ResumeLayout(false);
		this.groupBox3.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		this.groupBox5.ResumeLayout(false);
		this.groupBox5.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void ChangeValuesWindow_Load(object sender, EventArgs e)
	{
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			string text = TextStorage.TEXTS._GetText(913, 0, vars);
			HINTS.ToolTipWindow.ShowToolTip(IntPtr.Zero, text, 3000);
			GC.KeepAlive(this);
			return;
		}
		if (result == null)
		{
			CreateResult();
		}
		CommonStorage.sarr1 = result;
		if (optSet.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "0");
		}
		else if (optReplace.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "1");
		}
		else if (optRecalculate.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "2");
		}
		else if (optRange.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "3");
		}
		else if (optRandom.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "4");
		}
		else if (optSortAscending.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "5");
		}
		else if (optSortDescending.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "6");
		}
		else if (optRemoveDuplicates.Checked)
		{
			Prof.SaveSetting("ChangeValuesWindow", "ChangeMode", "7");
		}
		Close();
	}

	private void txtValue_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optSet);
		}
	}

	private void Operation_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optRecalculate);
		}
	}

	private void Factor_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optRecalculate);
		}
	}

	private void txtFind_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optReplace);
		}
	}

	private void txtReplace_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optReplace);
		}
	}

	private void ChangeValuesWindow_Shown(object sender, EventArgs e)
	{
		string settingName = "ChangeMode";
		string section = "ChangeValuesWindow";
		string setting = Prof.GetSetting(section, settingName, "");
		if (global::RSGlobal.RSGlobal.IsUIntFast(setting))
		{
			optSet.Checked = false;
			switch (Convert.ToInt32(setting))
			{
			default:
				SelectOption(optSet);
				txtValue.Focus();
				txtValue.SelectionStart = txtValue.TextLength;
				break;
			case 1:
				SelectOption(optReplace);
				txtFind.Focus();
				break;
			case 2:
				SelectOption(optRecalculate);
				Operation.Focus();
				break;
			case 3:
				SelectOption(optRange);
				range_FirstValue.Focus();
				break;
			case 4:
				SelectOption(optRandom);
				rnd_MinValue.Focus();
				break;
			case 5:
				SelectOption(optSortAscending);
				break;
			case 6:
				SelectOption(optSortDescending);
				break;
			case 7:
				SelectOption(optRemoveDuplicates);
				break;
			}
		}
		else
		{
			SelectOption(optSet);
			txtValue.Focus();
			txtValue.SelectionStart = txtValue.TextLength;
		}
		loaded = true;
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
		}
	}

	private void ChangeMode(object sender, EventArgs e)
	{
		SelectOption((RadioButton)sender);
	}

	private void SelectOption(RadioButton selected)
	{
		selected.Checked = true;
		RadioButton radioButton = optSet;
		if (selected != radioButton)
		{
			radioButton.Checked = false;
		}
		RadioButton radioButton2 = optReplace;
		if (selected != radioButton2)
		{
			radioButton2.Checked = false;
		}
		RadioButton radioButton3 = optRecalculate;
		if (selected != radioButton3)
		{
			radioButton3.Checked = false;
		}
		RadioButton radioButton4 = optRange;
		if (selected != radioButton4)
		{
			radioButton4.Checked = false;
		}
		RadioButton radioButton5 = optRandom;
		if (selected != radioButton5)
		{
			radioButton5.Checked = false;
		}
		RadioButton radioButton6 = optSortAscending;
		if (selected != radioButton6)
		{
			radioButton6.Checked = false;
		}
		RadioButton radioButton7 = optSortDescending;
		if (selected != radioButton7)
		{
			radioButton7.Checked = false;
		}
		RadioButton radioButton8 = optRemoveDuplicates;
		if (selected != radioButton8)
		{
			radioButton8.Checked = false;
		}
		UpdateResult();
	}

	private void CreateResult()
	{
		string[] array = (result = new string[(nint)CommonStorage.sarr1.LongLength]);
		CommonStorage.sarr1.CopyTo(array, 0);
		if (optSet.Checked)
		{
			int num = 0;
			if (0 < (nint)result.LongLength)
			{
				do
				{
					string text = txtValue.Text;
					if (text.Contains("$oldvalue"))
					{
						text = text.Replace("$oldvalue", result[num]);
					}
					if (bExactlyFloat && !global::RSGlobal.RSGlobal.IsNumber(text))
					{
						text = result[num];
					}
					if (bExactlyInt && !global::RSGlobal.RSGlobal.IsUIntFast(text))
					{
						text = result[num];
					}
					result[num] = text;
					num++;
				}
				while (num < (nint)result.LongLength);
			}
		}
		else if (optReplace.Checked)
		{
			string text2 = txtFind.Text;
			string replacement = txtReplace.Text;
			if (text2 == null || text2 == "")
			{
				GC.KeepAlive(this);
				return;
			}
			int num2 = 0;
			if (0 < (nint)result.LongLength)
			{
				do
				{
					result[num2] = RAE.RSGlobal.ReplaceIgnoreCase(result[num2], text2, replacement);
					num2++;
				}
				while (num2 < (nint)result.LongLength);
			}
		}
		else if (optRecalculate.Checked)
		{
			decimal num3 = default(decimal);
			int num4 = 0;
			if (0 < (nint)result.LongLength)
			{
				do
				{
					if (global::RSGlobal.RSGlobal.IsNumber(result[num4]))
					{
						num3 = Convert.ToDecimal(CommonStorage.sarr1[num4]);
						decimal num5 = Convert.ToDecimal(num3);
						decimal value = Factor.Value;
						if (Operation.SelectedIndex == 0)
						{
							num3 = num5 + value;
						}
						else if (Operation.SelectedIndex == 1)
						{
							num3 = num5 - value;
						}
						else if (Operation.SelectedIndex == 2)
						{
							num3 = num5 * value;
						}
						else if (Operation.SelectedIndex == 3 && value != default(decimal))
						{
							num3 = num5 / value;
						}
						if (bExactlyInt || (!result[num4].Contains(".") && !bExactlyFloat))
						{
							num3 = Math.Round(num3);
						}
						string text3 = decimal.Round(num3, 7).ToString("G29");
						result[num4] = text3;
					}
					num4++;
				}
				while (num4 < (nint)result.LongLength);
			}
		}
		else if (optRange.Checked)
		{
			decimal value2 = range_FirstValue.Value;
			decimal value3 = range_Step.Value;
			int num6 = 0;
			if (0 < (nint)result.LongLength)
			{
				do
				{
					decimal num7 = (decimal)num6 * value3;
					decimal d = value2 + num7;
					if (bExactlyInt)
					{
						d = Math.Round(d);
					}
					string text4 = decimal.Round(d, 7).ToString("G29");
					result[num6] = text4;
					num6++;
				}
				while (num6 < (nint)result.LongLength);
			}
		}
		else if (optRandom.Checked)
		{
			double num8 = Convert.ToDouble(rnd_MinValue.Value);
			double num9 = Convert.ToDouble(rnd_MaxValue.Value);
			if (num8 > num9)
			{
				num8 = num9;
			}
			int num10 = 0;
			if (0 < (nint)result.LongLength)
			{
				do
				{
					if (!result[num10].Contains("."))
					{
						int num11 = RND.GenerateRnd((int)num8, (int)num9);
						result[num10] = num11.ToString();
					}
					else
					{
						double num12 = RND.GenerateRnd(num8, num9);
						result[num10] = num12.ToString();
					}
					num10++;
				}
				while (num10 < (nint)result.LongLength);
			}
		}
		else if (!optSortAscending.Checked && !optSortDescending.Checked)
		{
			if (optRemoveDuplicates.Checked)
			{
				int num13 = result.Length;
				global::RSGlobal.RSGlobal.KeepOnlyUniqueValues(ref result);
				List<string> list = new List<string>(result);
				string item = ((bExactlyFloat || bExactlyInt) ? "0" : "");
				int num14 = result.Length;
				if (num14 < num13)
				{
					int num15 = num13 - num14;
					do
					{
						list.Add(item);
						num15--;
					}
					while (num15 != 0);
				}
				result = list.ToArray();
			}
		}
		else
		{
			Array.Sort(result, global::RSGlobal.RSGlobal.StrCmpLogical);
			if (optSortDescending.Checked)
			{
				Array.Reverse(result);
			}
		}
		GC.KeepAlive(this);
	}

	private void range_FirstValue_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optRange);
		}
	}

	private void range_Step_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optRange);
		}
	}

	private void rnd_MinValue_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optRandom);
		}
	}

	private void rnd_MaxValue_Enter(object sender, EventArgs e)
	{
		if (loaded)
		{
			SelectOption(optRandom);
		}
	}

	private void numValueChanged(object sender, EventArgs e)
	{
		if (loaded)
		{
			UpdateResult();
		}
	}

	private void textValueChanged(object sender, EventArgs e)
	{
		if (loaded)
		{
			UpdateResult();
		}
	}

	private void Operation_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (loaded)
		{
			UpdateResult();
		}
	}

	private void UpdateResult()
	{
		if ((nint)CommonStorage.sarr1.LongLength < 10000)
		{
			CreateResult();
			object[] vars = new object[1] { string.Join(" | ", result) };
			string text = TextStorage.TEXTS._GetText(419, 0, vars);
			Preview.Text = text;
		}
		else
		{
			string text2 = TextStorage.TEXTS._GetText(419, 1, null);
			Preview.Text = text2;
		}
		GC.KeepAlive(this);
	}

	private void lblPasteOldValueVar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		int selectionStart = txtValue.SelectionStart;
		string text = txtValue.Text;
		string value = "$oldvalue";
		txtValue.Text = text.Insert(txtValue.SelectionStart, value);
		txtValue.SelectionStart = selectionStart + 9;
		txtValue.Focus();
		GC.KeepAlive(this);
	}

	private void Preview_Click(object sender, EventArgs e)
	{
	}

	private void Preview_MouseClick(object sender, MouseEventArgs e)
	{
		string[] array = result;
		if (array != null)
		{
			global::RSGlobal.RSGlobal.CtrlC(string.Join(", ", array));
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
