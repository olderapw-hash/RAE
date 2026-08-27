using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class ReplaceWindow : Form
{
	private int listnumber;

	private CommonStorage CStorage;

	private int[] selecteditems;

	private int[] selectedvalues;

	protected eListCollection eLC;

	private Label label1;

	private Label label2;

	private Label label3;

	private TextBox textBox_oldValue;

	private Label label4;

	private GroupBox groupBox1;

	private GroupBox groupBox2;

	private GroupBox groupBox3;

	private NumericUpDown numericUpDown_operand;

	private ComboBox comboBox_operation;

	private Label label6;

	private Label label8;

	private Label label7;

	private Button button_replace;

	private GroupBox groupBox4;

	private Label label9;

	private Label label10;

	private TextBox tfparamvalue;

	private CheckBox chkmatchcase;

	private CheckBox chkwholeword;

	private CheckBox chkautoincrement;

	private CheckBox chkusereplace;

	private NumericUpDown list1;

	private Button maxfield;

	private Button maxitem;

	private Button maxlist;

	private CheckBox chkfilter;

	private NumericUpDown t_filterparamnumber;

	private NumericUpDown field2;

	private NumericUpDown item2;

	private NumericUpDown list2;

	private NumericUpDown field1;

	private NumericUpDown item1;

	private NumericUpDown t_newvalueparamnumber;

	private Label label5;

	private TextBox textBox_newValue;

	private NumericUpDown t_incrementstep;

	private RadioButton optparamvalue;

	private RadioButton optcustomvalue;

	private RadioButton radioButton_replace;

	private RadioButton radioButton_recalculate;

	private CheckBox chkSelectedValues;

	private CheckBox chkSelectedItems;

	private ToolTip toolTip1;

	private IContainer components;

	public ReplaceWindow(eListCollection ListCollection, int _listnumber, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			eLC = ListCollection;
			CStorage = ref_CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			CommonStorage.bData = true;
			comboBox_operation.SelectedIndex = 0;
			listnumber = _listnumber;
			if (_listnumber >= 0)
			{
				decimal value = _listnumber;
				list1.Value = value;
			}
			chkSelectedItems.Checked = true;
			chkSelectedValues.Checked = true;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReplaceWindow));
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.label3 = new System.Windows.Forms.Label();
		this.textBox_oldValue = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.chkSelectedValues = new System.Windows.Forms.CheckBox();
		this.chkSelectedItems = new System.Windows.Forms.CheckBox();
		this.maxfield = new System.Windows.Forms.Button();
		this.maxitem = new System.Windows.Forms.Button();
		this.maxlist = new System.Windows.Forms.Button();
		this.groupBox4 = new System.Windows.Forms.GroupBox();
		this.chkfilter = new System.Windows.Forms.CheckBox();
		this.t_filterparamnumber = new System.Windows.Forms.NumericUpDown();
		this.label9 = new System.Windows.Forms.Label();
		this.label10 = new System.Windows.Forms.Label();
		this.tfparamvalue = new System.Windows.Forms.TextBox();
		this.field2 = new System.Windows.Forms.NumericUpDown();
		this.item2 = new System.Windows.Forms.NumericUpDown();
		this.list2 = new System.Windows.Forms.NumericUpDown();
		this.field1 = new System.Windows.Forms.NumericUpDown();
		this.item1 = new System.Windows.Forms.NumericUpDown();
		this.list1 = new System.Windows.Forms.NumericUpDown();
		this.label8 = new System.Windows.Forms.Label();
		this.label7 = new System.Windows.Forms.Label();
		this.label6 = new System.Windows.Forms.Label();
		this.groupBox2 = new System.Windows.Forms.GroupBox();
		this.t_newvalueparamnumber = new System.Windows.Forms.NumericUpDown();
		this.optparamvalue = new System.Windows.Forms.RadioButton();
		this.optcustomvalue = new System.Windows.Forms.RadioButton();
		this.t_incrementstep = new System.Windows.Forms.NumericUpDown();
		this.chkmatchcase = new System.Windows.Forms.CheckBox();
		this.chkwholeword = new System.Windows.Forms.CheckBox();
		this.chkautoincrement = new System.Windows.Forms.CheckBox();
		this.chkusereplace = new System.Windows.Forms.CheckBox();
		this.label5 = new System.Windows.Forms.Label();
		this.textBox_newValue = new System.Windows.Forms.TextBox();
		this.radioButton_replace = new System.Windows.Forms.RadioButton();
		this.groupBox3 = new System.Windows.Forms.GroupBox();
		this.numericUpDown_operand = new System.Windows.Forms.NumericUpDown();
		this.comboBox_operation = new System.Windows.Forms.ComboBox();
		this.radioButton_recalculate = new System.Windows.Forms.RadioButton();
		this.button_replace = new System.Windows.Forms.Button();
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.groupBox1.SuspendLayout();
		this.groupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.t_filterparamnumber).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.field2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.item2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.list2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.field1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.item1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.list1).BeginInit();
		this.groupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.t_newvalueparamnumber).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.t_incrementstep).BeginInit();
		this.groupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_operand).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		System.Drawing.Point location = new System.Drawing.Point(7, 27);
		this.label1.Location = location;
		this.label1.Name = "label1";
		System.Drawing.Size size = new System.Drawing.Size(107, 13);
		this.label1.Size = size;
		this.label1.TabIndex = 0;
		this.label1.Text = "Starting from list #:";
		this.label2.AutoSize = true;
		System.Drawing.Point location2 = new System.Drawing.Point(7, 59);
		this.label2.Location = location2;
		this.label2.Name = "label2";
		System.Drawing.Size size2 = new System.Drawing.Size(127, 13);
		this.label2.Size = size2;
		this.label2.TabIndex = 2;
		this.label2.Text = "Starting from item #:";
		this.label3.AutoSize = true;
		System.Drawing.Point location3 = new System.Drawing.Point(7, 91);
		this.label3.Location = location3;
		this.label3.Name = "label3";
		System.Drawing.Size size3 = new System.Drawing.Size(104, 13);
		this.label3.Size = size3;
		this.label3.TabIndex = 4;
		this.label3.Text = "Starting from field #:";
		System.Drawing.Point location4 = new System.Drawing.Point(126, 23);
		this.textBox_oldValue.Location = location4;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.textBox_oldValue.Margin = margin;
		this.textBox_oldValue.Name = "textBox_oldValue";
		System.Drawing.Size size4 = new System.Drawing.Size(293, 22);
		this.textBox_oldValue.Size = size4;
		this.textBox_oldValue.TabIndex = 8;
		this.textBox_oldValue.Text = "*";
		this.label4.AutoSize = true;
		System.Drawing.Point location5 = new System.Drawing.Point(7, 27);
		this.label4.Location = location5;
		this.label4.Name = "label4";
		System.Drawing.Size size5 = new System.Drawing.Size(102, 13);
		this.label4.Size = size5;
		this.label4.TabIndex = 6;
		this.label4.Text = "Starting value:";
		System.Windows.Forms.CheckBox value = this.chkSelectedValues;
		this.groupBox1.Controls.Add(value);
		System.Windows.Forms.CheckBox value2 = this.chkSelectedItems;
		this.groupBox1.Controls.Add(value2);
		System.Windows.Forms.Button value3 = this.maxfield;
		this.groupBox1.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.maxitem;
		this.groupBox1.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.maxlist;
		this.groupBox1.Controls.Add(value5);
		System.Windows.Forms.GroupBox value6 = this.groupBox4;
		this.groupBox1.Controls.Add(value6);
		System.Windows.Forms.NumericUpDown value7 = this.field2;
		this.groupBox1.Controls.Add(value7);
		System.Windows.Forms.NumericUpDown value8 = this.item2;
		this.groupBox1.Controls.Add(value8);
		System.Windows.Forms.NumericUpDown value9 = this.list2;
		this.groupBox1.Controls.Add(value9);
		System.Windows.Forms.NumericUpDown value10 = this.field1;
		this.groupBox1.Controls.Add(value10);
		System.Windows.Forms.NumericUpDown value11 = this.item1;
		this.groupBox1.Controls.Add(value11);
		System.Windows.Forms.NumericUpDown value12 = this.list1;
		this.groupBox1.Controls.Add(value12);
		System.Windows.Forms.Label value13 = this.label8;
		this.groupBox1.Controls.Add(value13);
		System.Windows.Forms.Label value14 = this.label7;
		this.groupBox1.Controls.Add(value14);
		System.Windows.Forms.Label value15 = this.label6;
		this.groupBox1.Controls.Add(value15);
		System.Windows.Forms.Label value16 = this.label1;
		this.groupBox1.Controls.Add(value16);
		System.Windows.Forms.Label value17 = this.label2;
		this.groupBox1.Controls.Add(value17);
		System.Windows.Forms.Label value18 = this.label3;
		this.groupBox1.Controls.Add(value18);
		System.Drawing.Point location6 = new System.Drawing.Point(14, 15);
		this.groupBox1.Location = location6;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Margin = margin2;
		this.groupBox1.Name = "groupBox1";
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox1.Padding = padding;
		System.Drawing.Size size6 = new System.Drawing.Size(681, 121);
		this.groupBox1.Size = size6;
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Replace values";
		this.chkSelectedValues.AutoSize = true;
		this.chkSelectedValues.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location7 = new System.Drawing.Point(361, 94);
		this.chkSelectedValues.Location = location7;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkSelectedValues.Margin = margin3;
		this.chkSelectedValues.Name = "chkSelectedValues";
		System.Drawing.Size size7 = new System.Drawing.Size(15, 14);
		this.chkSelectedValues.Size = size7;
		this.chkSelectedValues.TabIndex = 45;
		this.toolTip1.SetToolTip(this.chkSelectedValues, "Replace only in selected items");
		this.chkSelectedValues.UseVisualStyleBackColor = true;
		this.chkSelectedValues.CheckedChanged += new System.EventHandler(chkSelectedValues_CheckedChanged);
		this.chkSelectedItems.AutoSize = true;
		this.chkSelectedItems.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location8 = new System.Drawing.Point(361, 46);
		this.chkSelectedItems.Location = location8;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkSelectedItems.Margin = margin4;
		this.chkSelectedItems.Name = "chkSelectedItems";
		System.Drawing.Size size8 = new System.Drawing.Size(15, 14);
		this.chkSelectedItems.Size = size8;
		this.chkSelectedItems.TabIndex = 44;
		this.toolTip1.SetToolTip(this.chkSelectedItems, "Replace only in selected items");
		this.chkSelectedItems.UseVisualStyleBackColor = true;
		this.chkSelectedItems.CheckedChanged += new System.EventHandler(chkSelectedItems_CheckedChanged);
		this.maxfield.Font = new System.Drawing.Font("Arial Unicode MS", 6.25f);
		System.Drawing.Point location9 = new System.Drawing.Point(310, 87);
		this.maxfield.Location = location9;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.maxfield.Margin = margin5;
		this.maxfield.Name = "maxfield";
		System.Drawing.Size size9 = new System.Drawing.Size(45, 24);
		this.maxfield.Size = size9;
		this.maxfield.TabIndex = 24;
		this.maxfield.Text = "Max";
		this.maxfield.UseVisualStyleBackColor = true;
		this.maxfield.Click += new System.EventHandler(maxfield_Click);
		this.maxitem.Font = new System.Drawing.Font("Arial Unicode MS", 6.25f);
		System.Drawing.Point location10 = new System.Drawing.Point(310, 54);
		this.maxitem.Location = location10;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.maxitem.Margin = margin6;
		this.maxitem.Name = "maxitem";
		System.Drawing.Size size10 = new System.Drawing.Size(45, 24);
		this.maxitem.Size = size10;
		this.maxitem.TabIndex = 23;
		this.maxitem.Text = "Max";
		this.maxitem.UseVisualStyleBackColor = true;
		this.maxitem.Click += new System.EventHandler(maxitem_Click);
		this.maxlist.Font = new System.Drawing.Font("Arial Unicode MS", 6.25f);
		System.Drawing.Point location11 = new System.Drawing.Point(310, 23);
		this.maxlist.Location = location11;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.maxlist.Margin = margin7;
		this.maxlist.Name = "maxlist";
		System.Drawing.Size size11 = new System.Drawing.Size(45, 24);
		this.maxlist.Size = size11;
		this.maxlist.TabIndex = 22;
		this.maxlist.Text = "Max";
		this.maxlist.UseVisualStyleBackColor = true;
		this.maxlist.Click += new System.EventHandler(maxlist_Click);
		System.Windows.Forms.CheckBox value19 = this.chkfilter;
		this.groupBox4.Controls.Add(value19);
		System.Windows.Forms.NumericUpDown value20 = this.t_filterparamnumber;
		this.groupBox4.Controls.Add(value20);
		System.Windows.Forms.Label value21 = this.label9;
		this.groupBox4.Controls.Add(value21);
		System.Windows.Forms.Label value22 = this.label10;
		this.groupBox4.Controls.Add(value22);
		System.Windows.Forms.TextBox value23 = this.tfparamvalue;
		this.groupBox4.Controls.Add(value23);
		System.Drawing.Point location12 = new System.Drawing.Point(386, 13);
		this.groupBox4.Location = location12;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox4.Margin = margin8;
		this.groupBox4.Name = "groupBox4";
		System.Windows.Forms.Padding padding2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox4.Padding = padding2;
		System.Drawing.Size size12 = new System.Drawing.Size(287, 100);
		this.groupBox4.Size = size12;
		this.groupBox4.TabIndex = 21;
		this.groupBox4.TabStop = false;
		this.chkfilter.AutoSize = true;
		this.chkfilter.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location13 = new System.Drawing.Point(10, 0);
		this.chkfilter.Location = location13;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkfilter.Margin = margin9;
		this.chkfilter.Name = "chkfilter";
		System.Drawing.Size size13 = new System.Drawing.Size(64, 17);
		this.chkfilter.Size = size13;
		this.chkfilter.TabIndex = 21;
		this.chkfilter.Text = "Filter";
		this.chkfilter.UseVisualStyleBackColor = true;
		System.Drawing.Point location14 = new System.Drawing.Point(143, 30);
		this.t_filterparamnumber.Location = location14;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.t_filterparamnumber.Margin = margin10;
		decimal maximum = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.t_filterparamnumber.Maximum = maximum;
		this.t_filterparamnumber.Name = "t_filterparamnumber";
		System.Drawing.Size size14 = new System.Drawing.Size(131, 22);
		this.t_filterparamnumber.Size = size14;
		this.t_filterparamnumber.TabIndex = 6;
		this.t_filterparamnumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.label9.AutoSize = true;
		System.Drawing.Point location15 = new System.Drawing.Point(7, 66);
		this.label9.Location = location15;
		this.label9.Name = "label9";
		System.Drawing.Size size15 = new System.Drawing.Size(91, 13);
		this.label9.Size = size15;
		this.label9.TabIndex = 8;
		this.label9.Text = "Value of field:";
		this.label10.AutoSize = true;
		System.Drawing.Point location16 = new System.Drawing.Point(7, 33);
		this.label10.Location = location16;
		this.label10.Name = "label10";
		System.Drawing.Size size16 = new System.Drawing.Size(75, 13);
		this.label10.Size = size16;
		this.label10.TabIndex = 6;
		this.label10.Text = "Replacement of field:";
		System.Drawing.Point location17 = new System.Drawing.Point(143, 64);
		this.tfparamvalue.Location = location17;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.tfparamvalue.Margin = margin11;
		this.tfparamvalue.Name = "tfparamvalue";
		System.Drawing.Size size17 = new System.Drawing.Size(130, 22);
		this.tfparamvalue.Size = size17;
		this.tfparamvalue.TabIndex = 7;
		System.Drawing.Point location18 = new System.Drawing.Point(240, 89);
		this.field2.Location = location18;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.field2.Margin = margin12;
		decimal maximum2 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.field2.Maximum = maximum2;
		this.field2.Name = "field2";
		System.Drawing.Size size18 = new System.Drawing.Size(63, 22);
		this.field2.Size = size18;
		this.field2.TabIndex = 5;
		this.field2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.Point location19 = new System.Drawing.Point(240, 57);
		this.item2.Location = location19;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.item2.Margin = margin13;
		decimal maximum3 = new decimal(new int[4] { 99999, 0, 0, 0 });
		this.item2.Maximum = maximum3;
		this.item2.Name = "item2";
		System.Drawing.Size size19 = new System.Drawing.Size(63, 22);
		this.item2.Size = size19;
		this.item2.TabIndex = 3;
		this.item2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.Point location20 = new System.Drawing.Point(240, 25);
		this.list2.Location = location20;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.list2.Margin = margin14;
		decimal maximum4 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.list2.Maximum = maximum4;
		this.list2.Name = "list2";
		System.Drawing.Size size20 = new System.Drawing.Size(63, 22);
		this.list2.Size = size20;
		this.list2.TabIndex = 1;
		this.list2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Drawing.Point location21 = new System.Drawing.Point(142, 89);
		this.field1.Location = location21;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.field1.Margin = margin15;
		decimal maximum5 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.field1.Maximum = maximum5;
		this.field1.Name = "field1";
		System.Drawing.Size size21 = new System.Drawing.Size(63, 22);
		this.field1.Size = size21;
		this.field1.TabIndex = 4;
		this.field1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.field1.ValueChanged += new System.EventHandler(field1_ValueChanged);
		System.Drawing.Point location22 = new System.Drawing.Point(142, 57);
		this.item1.Location = location22;
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.item1.Margin = margin16;
		decimal maximum6 = new decimal(new int[4] { 99999, 0, 0, 0 });
		this.item1.Maximum = maximum6;
		this.item1.Name = "item1";
		System.Drawing.Size size22 = new System.Drawing.Size(63, 22);
		this.item1.Size = size22;
		this.item1.TabIndex = 2;
		this.item1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.item1.ValueChanged += new System.EventHandler(item1_ValueChanged);
		System.Drawing.Point location23 = new System.Drawing.Point(142, 25);
		this.list1.Location = location23;
		System.Windows.Forms.Padding margin17 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.list1.Margin = margin17;
		decimal maximum7 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.list1.Maximum = maximum7;
		this.list1.Name = "list1";
		System.Drawing.Size size23 = new System.Drawing.Size(63, 22);
		this.list1.Size = size23;
		this.list1.TabIndex = 0;
		this.list1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.list1.ValueChanged += new System.EventHandler(list1_ValueChanged);
		this.label8.AutoSize = true;
		System.Drawing.Point location24 = new System.Drawing.Point(212, 94);
		this.label8.Location = location24;
		this.label8.Name = "label8";
		System.Drawing.Size size24 = new System.Drawing.Size(23, 13);
		this.label8.Size = size24;
		this.label8.TabIndex = 11;
		this.label8.Text = "Field:";
		this.label7.AutoSize = true;
		System.Drawing.Point location25 = new System.Drawing.Point(212, 62);
		this.label7.Location = location25;
		this.label7.Name = "label7";
		System.Drawing.Size size25 = new System.Drawing.Size(23, 13);
		this.label7.Size = size25;
		this.label7.TabIndex = 10;
		this.label7.Text = "Field:";
		this.label6.AutoSize = true;
		System.Drawing.Point location26 = new System.Drawing.Point(212, 30);
		this.label6.Location = location26;
		this.label6.Name = "label6";
		System.Drawing.Size size26 = new System.Drawing.Size(23, 13);
		this.label6.Size = size26;
		this.label6.TabIndex = 9;
		this.label6.Text = "Field:";
		System.Windows.Forms.NumericUpDown value24 = this.t_newvalueparamnumber;
		this.groupBox2.Controls.Add(value24);
		System.Windows.Forms.RadioButton value25 = this.optparamvalue;
		this.groupBox2.Controls.Add(value25);
		System.Windows.Forms.RadioButton value26 = this.optcustomvalue;
		this.groupBox2.Controls.Add(value26);
		System.Windows.Forms.NumericUpDown value27 = this.t_incrementstep;
		this.groupBox2.Controls.Add(value27);
		System.Windows.Forms.CheckBox value28 = this.chkmatchcase;
		this.groupBox2.Controls.Add(value28);
		System.Windows.Forms.CheckBox value29 = this.chkwholeword;
		this.groupBox2.Controls.Add(value29);
		System.Windows.Forms.CheckBox value30 = this.chkautoincrement;
		this.groupBox2.Controls.Add(value30);
		System.Windows.Forms.CheckBox value31 = this.chkusereplace;
		this.groupBox2.Controls.Add(value31);
		System.Windows.Forms.TextBox value32 = this.textBox_oldValue;
		this.groupBox2.Controls.Add(value32);
		System.Windows.Forms.Label value33 = this.label4;
		this.groupBox2.Controls.Add(value33);
		System.Windows.Forms.Label value34 = this.label5;
		this.groupBox2.Controls.Add(value34);
		System.Windows.Forms.TextBox value35 = this.textBox_newValue;
		this.groupBox2.Controls.Add(value35);
		System.Drawing.Point location27 = new System.Drawing.Point(14, 143);
		this.groupBox2.Location = location27;
		System.Windows.Forms.Padding margin18 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox2.Margin = margin18;
		this.groupBox2.Name = "groupBox2";
		System.Windows.Forms.Padding padding3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox2.Padding = padding3;
		System.Drawing.Size size27 = new System.Drawing.Size(681, 158);
		this.groupBox2.Size = size27;
		this.groupBox2.TabIndex = 12;
		this.groupBox2.TabStop = false;
		System.Drawing.Point location28 = new System.Drawing.Point(205, 85);
		this.t_newvalueparamnumber.Location = location28;
		System.Windows.Forms.Padding margin19 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.t_newvalueparamnumber.Margin = margin19;
		decimal maximum8 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.t_newvalueparamnumber.Maximum = maximum8;
		this.t_newvalueparamnumber.Name = "t_newvalueparamnumber";
		System.Drawing.Size size28 = new System.Drawing.Size(63, 22);
		this.t_newvalueparamnumber.Size = size28;
		this.t_newvalueparamnumber.TabIndex = 10;
		this.t_newvalueparamnumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.optparamvalue.AutoSize = true;
		System.Drawing.Point location29 = new System.Drawing.Point(9, 87);
		this.optparamvalue.Location = location29;
		System.Windows.Forms.Padding margin20 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.optparamvalue.Margin = margin20;
		this.optparamvalue.Name = "optparamvalue";
		System.Drawing.Size size29 = new System.Drawing.Size(193, 17);
		this.optparamvalue.Size = size29;
		this.optparamvalue.TabIndex = 43;
		this.optparamvalue.Text = "Replace with value of field #";
		this.optparamvalue.UseVisualStyleBackColor = true;
		this.optcustomvalue.AutoSize = true;
		this.optcustomvalue.Checked = true;
		System.Drawing.Point location30 = new System.Drawing.Point(9, 55);
		this.optcustomvalue.Location = location30;
		System.Windows.Forms.Padding margin21 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.optcustomvalue.Margin = margin21;
		this.optcustomvalue.Name = "optcustomvalue";
		System.Drawing.Size size30 = new System.Drawing.Size(176, 17);
		this.optcustomvalue.Size = size30;
		this.optcustomvalue.TabIndex = 42;
		this.optcustomvalue.TabStop = true;
		this.optcustomvalue.Text = "Replace with custom value:";
		this.optcustomvalue.UseVisualStyleBackColor = true;
		System.Drawing.Point location31 = new System.Drawing.Point(279, 121);
		this.t_incrementstep.Location = location31;
		System.Windows.Forms.Padding margin22 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.t_incrementstep.Margin = margin22;
		decimal maximum9 = new decimal(new int[4] { 9999, 0, 0, 0 });
		this.t_incrementstep.Maximum = maximum9;
		decimal minimum = new decimal(new int[4] { 9999, 0, 0, -2147483648 });
		this.t_incrementstep.Minimum = minimum;
		this.t_incrementstep.Name = "t_incrementstep";
		System.Drawing.Size size31 = new System.Drawing.Size(63, 22);
		this.t_incrementstep.Size = size31;
		this.t_incrementstep.TabIndex = 11;
		this.t_incrementstep.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.chkmatchcase.AutoSize = true;
		this.chkmatchcase.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location32 = new System.Drawing.Point(551, 23);
		this.chkmatchcase.Location = location32;
		System.Windows.Forms.Padding margin23 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkmatchcase.Margin = margin23;
		this.chkmatchcase.Name = "chkmatchcase";
		System.Drawing.Size size32 = new System.Drawing.Size(123, 19);
		this.chkmatchcase.Size = size32;
		this.chkmatchcase.TabIndex = 35;
		this.chkmatchcase.Text = "Match case";
		this.chkmatchcase.UseVisualStyleBackColor = true;
		this.chkwholeword.AutoSize = true;
		this.chkwholeword.Checked = true;
		this.chkwholeword.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkwholeword.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location33 = new System.Drawing.Point(433, 23);
		this.chkwholeword.Location = location33;
		System.Windows.Forms.Padding margin24 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkwholeword.Margin = margin24;
		this.chkwholeword.Name = "chkwholeword";
		System.Drawing.Size size33 = new System.Drawing.Size(113, 19);
		this.chkwholeword.Size = size33;
		this.chkwholeword.TabIndex = 34;
		this.chkwholeword.Text = "Whole word";
		this.chkwholeword.UseVisualStyleBackColor = true;
		this.chkautoincrement.AutoSize = true;
		this.chkautoincrement.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location34 = new System.Drawing.Point(10, 123);
		this.chkautoincrement.Location = location34;
		System.Windows.Forms.Padding margin25 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkautoincrement.Margin = margin25;
		this.chkautoincrement.Name = "chkautoincrement";
		System.Drawing.Size size34 = new System.Drawing.Size(265, 20);
		this.chkautoincrement.Size = size34;
		this.chkautoincrement.TabIndex = 32;
		this.chkautoincrement.Text = "Auto increment";
		this.chkautoincrement.UseCompatibleTextRendering = true;
		this.chkautoincrement.UseVisualStyleBackColor = true;
		this.chkusereplace.AutoSize = true;
		this.chkusereplace.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location35 = new System.Drawing.Point(433, 60);
		this.chkusereplace.Location = location35;
		System.Windows.Forms.Padding margin26 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkusereplace.Margin = margin26;
		this.chkusereplace.Name = "chkusereplace";
		System.Drawing.Size size35 = new System.Drawing.Size(190, 19);
		this.chkusereplace.Size = size35;
		this.chkusereplace.TabIndex = 31;
		this.chkusereplace.Text = "Use replace function";
		this.chkusereplace.UseVisualStyleBackColor = true;
		this.label5.AutoSize = true;
		System.Drawing.Point location36 = new System.Drawing.Point(271, 89);
		this.label5.Location = location36;
		this.label5.Name = "label5";
		System.Drawing.Size size36 = new System.Drawing.Size(40, 13);
		this.label5.Size = size36;
		this.label5.TabIndex = 37;
		this.label5.Text = "(0 - ID)";
		System.Drawing.Point location37 = new System.Drawing.Point(200, 55);
		this.textBox_newValue.Location = location37;
		System.Windows.Forms.Padding margin27 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.textBox_newValue.Margin = margin27;
		this.textBox_newValue.Name = "textBox_newValue";
		System.Drawing.Size size37 = new System.Drawing.Size(219, 22);
		this.textBox_newValue.Size = size37;
		this.textBox_newValue.TabIndex = 9;
		this.radioButton_replace.AutoSize = true;
		this.radioButton_replace.Checked = true;
		this.radioButton_replace.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location38 = new System.Drawing.Point(24, 140);
		this.radioButton_replace.Location = location38;
		System.Windows.Forms.Padding margin28 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.radioButton_replace.Margin = margin28;
		this.radioButton_replace.Name = "radioButton_replace";
		System.Drawing.Size size38 = new System.Drawing.Size(86, 21);
		this.radioButton_replace.Size = size38;
		this.radioButton_replace.TabIndex = 19;
		this.radioButton_replace.TabStop = true;
		this.radioButton_replace.Text = "Replace";
		this.radioButton_replace.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.radioButton_replace.UseVisualStyleBackColor = true;
		System.Windows.Forms.NumericUpDown value36 = this.numericUpDown_operand;
		this.groupBox3.Controls.Add(value36);
		System.Windows.Forms.ComboBox value37 = this.comboBox_operation;
		this.groupBox3.Controls.Add(value37);
		System.Drawing.Point location39 = new System.Drawing.Point(14, 305);
		this.groupBox3.Location = location39;
		System.Windows.Forms.Padding margin29 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox3.Margin = margin29;
		this.groupBox3.Name = "groupBox3";
		System.Windows.Forms.Padding padding4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.groupBox3.Padding = padding4;
		System.Drawing.Size size39 = new System.Drawing.Size(316, 59);
		this.groupBox3.Size = size39;
		this.groupBox3.TabIndex = 15;
		this.groupBox3.TabStop = false;
		this.numericUpDown_operand.DecimalPlaces = 3;
		System.Drawing.Point location40 = new System.Drawing.Point(160, 23);
		this.numericUpDown_operand.Location = location40;
		System.Windows.Forms.Padding margin30 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.numericUpDown_operand.Margin = margin30;
		decimal maximum10 = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.numericUpDown_operand.Maximum = maximum10;
		decimal minimum2 = new decimal(new int[4] { 1000000, 0, 0, -2147483648 });
		this.numericUpDown_operand.Minimum = minimum2;
		this.numericUpDown_operand.Name = "numericUpDown_operand";
		System.Drawing.Size size40 = new System.Drawing.Size(146, 22);
		this.numericUpDown_operand.Size = size40;
		this.numericUpDown_operand.TabIndex = 1;
		decimal value38 = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numericUpDown_operand.Value = value38;
		this.comboBox_operation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_operation.FormattingEnabled = true;
		object[] items = new object[4] { "*", "/", "+", "-" };
		this.comboBox_operation.Items.AddRange(items);
		System.Drawing.Point location41 = new System.Drawing.Point(10, 23);
		this.comboBox_operation.Location = location41;
		System.Windows.Forms.Padding margin31 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.comboBox_operation.Margin = margin31;
		this.comboBox_operation.Name = "comboBox_operation";
		System.Drawing.Size size41 = new System.Drawing.Size(142, 21);
		this.comboBox_operation.Size = size41;
		this.comboBox_operation.TabIndex = 0;
		this.radioButton_recalculate.AutoSize = true;
		this.radioButton_recalculate.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location42 = new System.Drawing.Point(27, 302);
		this.radioButton_recalculate.Location = location42;
		System.Windows.Forms.Padding margin32 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.radioButton_recalculate.Margin = margin32;
		this.radioButton_recalculate.Name = "radioButton_recalculate";
		System.Drawing.Size size42 = new System.Drawing.Size(169, 21);
		this.radioButton_recalculate.Size = size42;
		this.radioButton_recalculate.TabIndex = 14;
		this.radioButton_recalculate.Text = "Recalculate";
		this.radioButton_recalculate.UseVisualStyleBackColor = true;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.button_replace.BackColor = backColor;
		this.button_replace.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.button_replace.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.button_replace.Image = (System.Drawing.Image)resources.GetObject("button_replace.Image");
		this.button_replace.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location43 = new System.Drawing.Point(337, 309);
		this.button_replace.Location = location43;
		System.Windows.Forms.Padding margin33 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.button_replace.Margin = margin33;
		this.button_replace.Name = "button_replace";
		System.Drawing.Size size43 = new System.Drawing.Size(358, 55);
		this.button_replace.Size = size43;
		this.button_replace.TabIndex = 12;
		this.button_replace.Text = "Replace";
		this.button_replace.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.button_replace.UseVisualStyleBackColor = false;
		this.button_replace.Click += new System.EventHandler(click_replace);
		base.AcceptButton = this.button_replace;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor2;
		System.Drawing.Size clientSize = new System.Drawing.Size(709, 372);
		base.ClientSize = clientSize;
		System.Windows.Forms.RadioButton value39 = this.radioButton_recalculate;
		base.Controls.Add(value39);
		System.Windows.Forms.RadioButton value40 = this.radioButton_replace;
		base.Controls.Add(value40);
		System.Windows.Forms.Button value41 = this.button_replace;
		base.Controls.Add(value41);
		System.Windows.Forms.GroupBox value42 = this.groupBox3;
		base.Controls.Add(value42);
		System.Windows.Forms.GroupBox value43 = this.groupBox1;
		base.Controls.Add(value43);
		System.Windows.Forms.GroupBox value44 = this.groupBox2;
		base.Controls.Add(value44);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		System.Windows.Forms.Padding margin34 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin34;
		base.MaximizeBox = false;
		System.Drawing.Size maximumSize = new System.Drawing.Size(1165, 1223);
		this.MaximumSize = maximumSize;
		base.MinimizeBox = false;
		System.Drawing.Size minimumSize = new System.Drawing.Size(115, 115);
		this.MinimumSize = minimumSize;
		base.Name = "ReplaceWindow";
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Replace";
		base.Activated += new System.EventHandler(ReplaceWindow_Activated);
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(ReplaceWindow_FormClosed);
		base.Load += new System.EventHandler(ReplaceWindow_Load);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.groupBox4.ResumeLayout(false);
		this.groupBox4.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.t_filterparamnumber).EndInit();
		((System.ComponentModel.ISupportInitialize)this.field2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.item2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.list2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.field1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.item1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.list1).EndInit();
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.t_newvalueparamnumber).EndInit();
		((System.ComponentModel.ISupportInitialize)this.t_incrementstep).EndInit();
		this.groupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_operand).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool advancedreplace(int l, int e, int v, int replacementcounter)
	{
		bool flag = chkwholeword.Checked;
		bool flag2 = chkmatchcase.Checked;
		_ = chkusereplace.Checked;
		bool flag3 = chkautoincrement.Checked;
		int num = (int)t_incrementstep.Value;
		bool flag4 = optparamvalue.Checked;
		int fieldIndex = Convert.ToInt32(t_newvalueparamnumber.Text);
		bool flag5 = chkusereplace.Checked;
		string text = textBox_oldValue.Text;
		string text2 = eLC.GetValue(l, e, v);
		string text3 = text2;
		if (!flag2)
		{
			text = text.ToLowerInvariant();
			text2 = text2.ToLowerInvariant();
		}
		string text4 = (flag4 ? eLC.GetValue(l, e, fieldIndex) : textBox_newValue.Text);
		if (!(text == "*"))
		{
			if (flag)
			{
				if (text == text2)
				{
					goto IL_0121;
				}
			}
			else if (text2.Contains(text))
			{
				goto IL_0121;
			}
			return false;
		}
		goto IL_0121;
		IL_0121:
		if (flag3)
		{
			if (global::RSGlobal.RSGlobal.IsNumber(text4))
			{
				text4 = Convert.ToString(Convert.ToInt32(text4) + num * replacementcounter);
			}
			else
			{
				int num2 = num * replacementcounter;
				string text5 = " ";
				text4 = string.Concat(text4, text5 + num2);
			}
		}
		if (flag5 && text != "*")
		{
			string value = text3.Replace(text, text4);
			eLC.SetValue(l, e, v, value, AutoSaveStage: true);
		}
		else
		{
			eLC.SetValue(l, e, v, text4, AutoSaveStage: true);
		}
		GC.KeepAlive(this);
		return true;
	}

	private void click_replace(object sender, EventArgs e)
	{
		Cursor = Cursors.AppStarting;
		int num = 0;
		_ = textBox_oldValue.Text;
		_ = textBox_newValue.Text;
		string text = comboBox_operation.SelectedItem.ToString();
		decimal value = numericUpDown_operand.Value;
		bool flag = chkfilter.Checked;
		int fieldIndex = (int)t_filterparamnumber.Value;
		string text2 = tfparamvalue.Text;
		int num2 = (int)list1.Value;
		int num3 = (int)list2.Value + 1;
		int num4 = eLC.Lists.Length;
		num3 = ((num3 > num4) ? num4 : num3);
		if (chkSelectedItems.Checked)
		{
			selecteditems = CommonStorage.iarr1;
		}
		if (chkSelectedValues.Checked)
		{
			selectedvalues = CommonStorage.iarr2;
		}
		object[] vars = new object[0];
		eLC.ActionsHistory.SubStagesBegin(-1, null, 133, vars);
		if (num2 < num3)
		{
			do
			{
				if (num2 != eLC.ConversationListIndex)
				{
					int num5;
					int num6;
					if (chkSelectedItems.Checked)
					{
						num5 = 0;
						num6 = eLC.Lists[num2].elementValues.Length;
					}
					else
					{
						num5 = (int)item1.Value;
						num6 = (int)item2.Value + 1;
						int num7 = eLC.Lists[num2].elementValues.Length;
						num6 = ((num6 > num7) ? num7 : num6);
					}
					if (num5 < num6)
					{
						do
						{
							if (!flag || !(text2 != eLC.GetValue(num2, num5, fieldIndex)))
							{
								if (chkSelectedItems.Checked)
								{
									int[] array = selecteditems;
									if (array == null || array.Length == 0 || Array.IndexOf(array, num5) <= -1)
									{
										goto IL_0908;
									}
								}
								int num8;
								int num9;
								if (chkSelectedValues.Checked)
								{
									num8 = 0;
									num9 = eLC.Lists[num2].elementValues[num5].Length;
								}
								else
								{
									num8 = (int)field1.Value;
									num9 = (int)field2.Value + 1;
									int num10 = eLC.Lists[num2].elementValues[num5].Length;
									num9 = ((num9 > num10) ? num10 : num9);
								}
								if (num8 < num9)
								{
									do
									{
										if (chkSelectedValues.Checked)
										{
											int[] array2 = selectedvalues;
											if (array2 == null || array2.Length == 0 || Array.IndexOf(array2, num8) <= -1)
											{
												goto IL_08ed;
											}
										}
										if (radioButton_replace.Checked && advancedreplace(num2, num5, num8, num))
										{
											num++;
										}
										if (radioButton_recalculate.Checked)
										{
											string text3 = eLC.Lists[num2].elementTypes[num8];
											if (text3 == "int16")
											{
												short num11 = Convert.ToInt16(eLC.GetValue(num2, num5, num8));
												short num12 = Convert.ToInt16(value);
												string value2 = "";
												if (text == "*")
												{
													value2 = (num12 * num11).ToString();
												}
												if (text == "/")
												{
													value2 = (num11 / num12).ToString();
												}
												if (text == "+")
												{
													value2 = (num12 + num11).ToString();
												}
												if (text == "-")
												{
													value2 = (num11 - num12).ToString();
												}
												eLC.SetValue(num2, num5, num8, value2, AutoSaveStage: true);
												num++;
											}
											if (text3 == "uint16")
											{
												short num13 = (short)Convert.ToUInt16(eLC.GetValue(num2, num5, num8));
												short num14 = (short)Convert.ToUInt16(value);
												string value3 = "";
												if (text == "*")
												{
													value3 = (num14 * num13).ToString();
												}
												if (text == "/")
												{
													value3 = (num13 / num14).ToString();
												}
												if (text == "+")
												{
													value3 = (num14 + num13).ToString();
												}
												if (text == "-")
												{
													value3 = (num13 - num14).ToString();
												}
												eLC.SetValue(num2, num5, num8, value3, AutoSaveStage: true);
												num++;
											}
											if (text3 == "int")
											{
												int num15 = Convert.ToInt32(eLC.GetValue(num2, num5, num8));
												int num16 = Convert.ToInt32(value);
												string value4 = "";
												if (text == "*")
												{
													value4 = (num16 * num15).ToString();
												}
												if (text == "/")
												{
													value4 = (num15 / num16).ToString();
												}
												if (text == "+")
												{
													value4 = (num16 + num15).ToString();
												}
												if (text == "-")
												{
													value4 = (num15 - num16).ToString();
												}
												eLC.SetValue(num2, num5, num8, value4, AutoSaveStage: true);
												num++;
											}
											if (text3 == "int64")
											{
												long num17 = Convert.ToInt64(eLC.GetValue(num2, num5, num8));
												long num18 = Convert.ToInt64(value);
												string value5 = "";
												if (text == "*")
												{
													value5 = (num18 * num17).ToString();
												}
												if (text == "/")
												{
													value5 = (num17 / num18).ToString();
												}
												if (text == "+")
												{
													value5 = (num18 + num17).ToString();
												}
												if (text == "-")
												{
													value5 = (num17 - num18).ToString();
												}
												eLC.SetValue(num2, num5, num8, value5, AutoSaveStage: true);
												num++;
											}
											if (text3 == "float")
											{
												float num19 = Convert.ToSingle(eLC.GetValue(num2, num5, num8));
												float num20 = Convert.ToSingle(value);
												string value6 = "";
												if (text == "*")
												{
													value6 = ((float)((double)num20 * (double)num19)).ToString("F3");
												}
												if (text == "/")
												{
													value6 = ((float)((double)num19 / (double)num20)).ToString("F3");
												}
												if (text == "+")
												{
													value6 = ((float)((double)num20 + (double)num19)).ToString("F3");
												}
												if (text == "-")
												{
													value6 = ((float)((double)num19 - (double)num20)).ToString("F3");
												}
												eLC.SetValue(num2, num5, num8, value6, AutoSaveStage: true);
												num++;
											}
											if (text3 == "double")
											{
												double num21 = Convert.ToDouble(eLC.GetValue(num2, num5, num8));
												double num22 = Convert.ToDouble(value);
												string value7 = "";
												if (text == "*")
												{
													value7 = (num22 * num21).ToString("F3");
												}
												if (text == "/")
												{
													value7 = (num21 / num22).ToString("F3");
												}
												if (text == "+")
												{
													value7 = (num22 + num21).ToString("F3");
												}
												if (text == "-")
												{
													value7 = (num21 - num22).ToString("F3");
												}
												eLC.SetValue(num2, num5, num8, value7, AutoSaveStage: true);
												num++;
											}
										}
										goto IL_08ed;
										IL_08ed:
										num8++;
									}
									while (num8 < num9);
								}
							}
							goto IL_0908;
							IL_0908:
							num5++;
						}
						while (num5 < num6);
					}
				}
				num2++;
			}
			while (num2 < num3);
		}
		eLC.ActionsHistory.SubStagesComplete(-1, null);
		Cursor = Cursors.Default;
		MessageBox.Show("Number of replaced values: " + num);
		if (num > 0)
		{
			RAE.RSGlobal.replaced = true;
		}
		GC.KeepAlive(this);
	}

	private void ReplaceWindow_Activated(object sender, EventArgs e)
	{
		if (RAE.RSGlobal.selectfield)
		{
			field1.Focus();
		}
		RAE.RSGlobal.selectfield = false;
		GC.KeepAlive(this);
	}

	private void maxlist_Click(object sender, EventArgs e)
	{
		decimal maximum = list2.Maximum;
		list2.Value = maximum;
		GC.KeepAlive(this);
	}

	private void maxitem_Click(object sender, EventArgs e)
	{
		decimal maximum = item2.Maximum;
		item2.Value = maximum;
		GC.KeepAlive(this);
	}

	private void maxfield_Click(object sender, EventArgs e)
	{
		decimal maximum = field2.Maximum;
		field2.Value = maximum;
		GC.KeepAlive(this);
	}

	private void list1_ValueChanged(object sender, EventArgs e)
	{
		decimal value = list1.Value;
		list2.Minimum = value;
		GC.KeepAlive(this);
	}

	private void item1_ValueChanged(object sender, EventArgs e)
	{
		decimal value = item1.Value;
		item2.Minimum = value;
		GC.KeepAlive(this);
	}

	private void field1_ValueChanged(object sender, EventArgs e)
	{
		decimal value = field1.Value;
		field2.Minimum = value;
		GC.KeepAlive(this);
	}

	private void ReplaceWindow_Load(object sender, EventArgs e)
	{
		radioButton_recalculate.Parent = this;
	}

	private void chkSelectedItems_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSelectedItems.Checked)
		{
			int num = listnumber;
			if (num >= 0)
			{
				decimal value = num;
				list1.Value = value;
			}
			list1.Enabled = false;
			list2.Enabled = false;
			item1.Enabled = false;
			item2.Enabled = false;
		}
		else
		{
			list1.Enabled = true;
			list2.Enabled = true;
			item1.Enabled = true;
			item2.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private void chkSelectedValues_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSelectedValues.Checked)
		{
			field1.Enabled = false;
			field2.Enabled = false;
		}
		else
		{
			field1.Enabled = true;
			field2.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private void ReplaceWindow_FormClosed(object sender, FormClosedEventArgs e)
	{
		CommonStorage.bData = false;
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
