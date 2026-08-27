using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class ImmunitiesWindow : Form
{
	private CommonStorage CStorage;

	protected bool lockCheckBox;

	private NumericUpDown numericUpDown_mask;

	public Label label1;

	private Button cmdok;

	private Label label2;

	private CheckBox checkBox7;

	private CheckBox checkBox14;

	private CheckBox checkBox12;

	private CheckBox checkBox13;

	private CheckBox checkBox10;

	private CheckBox checkBox11;

	private CheckBox checkBox8;

	private CheckBox checkBox9;

	private Button cmdUncheckAll;

	private ToolTip toolTip;

	private Button cmdCheckAll;

	private Button cmdcancel;

	private CheckBox checkBox5;

	private CheckBox checkBox6;

	private CheckBox checkBox3;

	private CheckBox checkBox4;

	private CheckBox checkBox1;

	private CheckBox checkBox2;

	private CheckBox checkBox15;

	private CheckBox checkBox16;

	private CheckBox checkBox17;

	private CheckBox checkBox18;

	private CheckBox checkBox19;

	private CheckBox checkBox20;

	private IContainer components;

	public ImmunitiesWindow(string mask, CommonStorage ref_CStorage)
	{
		try
		{
			CStorage = ref_CStorage;
			InitializeComponent();
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (CStorage.elVersion >= 60)
			{
				int num = 15;
				do
				{
					int num2 = num;
					string text = "CheckBox";
					((CheckBox)base.Controls[text + num2]).Enabled = true;
					num++;
				}
				while (num <= 18);
			}
			if (CStorage.elVersion >= 80)
			{
				checkBox19.Enabled = true;
			}
			if (CStorage.elVersion >= 136)
			{
				checkBox20.Enabled = true;
			}
			numericUpDown_mask.Text = mask;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImmunitiesWindow));
		this.numericUpDown_mask = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.checkBox7 = new System.Windows.Forms.CheckBox();
		this.checkBox14 = new System.Windows.Forms.CheckBox();
		this.checkBox12 = new System.Windows.Forms.CheckBox();
		this.checkBox13 = new System.Windows.Forms.CheckBox();
		this.checkBox10 = new System.Windows.Forms.CheckBox();
		this.checkBox11 = new System.Windows.Forms.CheckBox();
		this.checkBox8 = new System.Windows.Forms.CheckBox();
		this.checkBox9 = new System.Windows.Forms.CheckBox();
		this.cmdUncheckAll = new System.Windows.Forms.Button();
		this.cmdCheckAll = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdcancel = new System.Windows.Forms.Button();
		this.checkBox5 = new System.Windows.Forms.CheckBox();
		this.checkBox6 = new System.Windows.Forms.CheckBox();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.checkBox4 = new System.Windows.Forms.CheckBox();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.checkBox15 = new System.Windows.Forms.CheckBox();
		this.checkBox16 = new System.Windows.Forms.CheckBox();
		this.checkBox17 = new System.Windows.Forms.CheckBox();
		this.checkBox18 = new System.Windows.Forms.CheckBox();
		this.checkBox19 = new System.Windows.Forms.CheckBox();
		this.checkBox20 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).BeginInit();
		base.SuspendLayout();
		System.Drawing.Color white = System.Drawing.Color.White;
		this.numericUpDown_mask.BackColor = white;
		this.numericUpDown_mask.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black = System.Drawing.Color.Black;
		this.numericUpDown_mask.ForeColor = black;
		System.Drawing.Point location = new System.Drawing.Point(75, 229);
		this.numericUpDown_mask.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		this.numericUpDown_mask.Margin = margin;
		decimal maximum = new decimal(new int[4] { 524287, 0, 0, 0 });
		this.numericUpDown_mask.Maximum = maximum;
		this.numericUpDown_mask.Name = "numericUpDown_mask";
		System.Drawing.Size size = new System.Drawing.Size(190, 22);
		this.numericUpDown_mask.Size = size;
		this.numericUpDown_mask.TabIndex = 10;
		this.numericUpDown_mask.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_mask.ValueChanged += new System.EventHandler(change_Dec);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(4, 258);
		this.cmdok.Location = location2;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size2 = new System.Drawing.Size(195, 32);
		this.cmdok.Size = size2;
		this.cmdok.TabIndex = 11;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "OK [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(10, 229);
		this.label2.Location = location3;
		this.label2.Name = "label2";
		System.Drawing.Size size3 = new System.Drawing.Size(55, 20);
		this.label2.Size = size3;
		this.label2.TabIndex = 12;
		this.label2.Text = "Mask:";
		this.checkBox7.AutoSize = true;
		System.Drawing.Point location4 = new System.Drawing.Point(15, 151);
		this.checkBox7.Location = location4;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(4);
		this.checkBox7.Margin = margin2;
		this.checkBox7.Name = "checkBox7";
		System.Drawing.Size size4 = new System.Drawing.Size(54, 21);
		this.checkBox7.Size = size4;
		this.checkBox7.TabIndex = 19;
		this.checkBox7.Text = "Stun";
		this.checkBox7.UseVisualStyleBackColor = true;
		this.checkBox7.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox14.AutoSize = true;
		System.Drawing.Point location5 = new System.Drawing.Point(164, 105);
		this.checkBox14.Location = location5;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(4);
		this.checkBox14.Margin = margin3;
		this.checkBox14.Name = "checkBox14";
		System.Drawing.Size size5 = new System.Drawing.Size(191, 21);
		this.checkBox14.Size = size5;
		this.checkBox14.TabIndex = 27;
		this.checkBox14.Text = "Split (HP % reduction)";
		this.checkBox14.UseVisualStyleBackColor = true;
		this.checkBox14.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox12.AutoSize = true;
		System.Drawing.Point location6 = new System.Drawing.Point(164, 59);
		this.checkBox12.Location = location6;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(4);
		this.checkBox12.Margin = margin4;
		this.checkBox12.Name = "checkBox12";
		System.Drawing.Size size6 = new System.Drawing.Size(157, 21);
		this.checkBox12.Size = size6;
		this.checkBox12.TabIndex = 25;
		this.checkBox12.Text = "Curse (Dragons)";
		this.checkBox12.UseVisualStyleBackColor = true;
		this.checkBox12.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox13.AutoSize = true;
		System.Drawing.Point location7 = new System.Drawing.Point(164, 82);
		this.checkBox13.Location = location7;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(4);
		this.checkBox13.Margin = margin5;
		this.checkBox13.Name = "checkBox13";
		System.Drawing.Size size7 = new System.Drawing.Size(109, 21);
		this.checkBox13.Size = size7;
		this.checkBox13.TabIndex = 26;
		this.checkBox13.Text = "Knockback";
		this.checkBox13.UseVisualStyleBackColor = true;
		this.checkBox13.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox10.AutoSize = true;
		System.Drawing.Point location8 = new System.Drawing.Point(164, 13);
		this.checkBox10.Location = location8;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(4);
		this.checkBox10.Margin = margin6;
		this.checkBox10.Name = "checkBox10";
		System.Drawing.Size size8 = new System.Drawing.Size(174, 21);
		this.checkBox10.Size = size8;
		this.checkBox10.TabIndex = 23;
		this.checkBox10.Text = "Bind (Paralysis, root)";
		this.checkBox10.UseVisualStyleBackColor = true;
		this.checkBox10.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox11.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(164, 36);
		this.checkBox11.Location = location9;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(4);
		this.checkBox11.Margin = margin7;
		this.checkBox11.Name = "checkBox11";
		System.Drawing.Size size9 = new System.Drawing.Size(149, 21);
		this.checkBox11.Size = size9;
		this.checkBox11.TabIndex = 24;
		this.checkBox11.Text = "Disagreement (Seal)";
		this.checkBox11.UseVisualStyleBackColor = true;
		this.checkBox11.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox8.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(15, 174);
		this.checkBox8.Location = location10;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(4);
		this.checkBox8.Margin = margin8;
		this.checkBox8.Name = "checkBox8";
		System.Drawing.Size size10 = new System.Drawing.Size(50, 21);
		this.checkBox8.Size = size10;
		this.checkBox8.TabIndex = 21;
		this.checkBox8.Text = "Sleep";
		this.checkBox8.UseVisualStyleBackColor = true;
		this.checkBox8.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox9.AutoSize = true;
		System.Drawing.Point location11 = new System.Drawing.Point(15, 198);
		this.checkBox9.Location = location11;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(4);
		this.checkBox9.Margin = margin9;
		this.checkBox9.Name = "checkBox9";
		System.Drawing.Size size11 = new System.Drawing.Size(99, 21);
		this.checkBox9.Size = size11;
		this.checkBox9.TabIndex = 22;
		this.checkBox9.Text = "Slow";
		this.checkBox9.UseVisualStyleBackColor = true;
		this.checkBox9.CheckedChanged += new System.EventHandler(change_Bin);
		this.cmdUncheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdUncheckAll.ForeColor = foreColor;
		System.Drawing.Point location12 = new System.Drawing.Point(272, 228);
		this.cmdUncheckAll.Location = location12;
		this.cmdUncheckAll.Name = "cmdUncheckAll";
		System.Drawing.Size size12 = new System.Drawing.Size(55, 22);
		this.cmdUncheckAll.Size = size12;
		this.cmdUncheckAll.TabIndex = 29;
		this.cmdUncheckAll.Text = "none";
		this.toolTip.SetToolTip(this.cmdUncheckAll, "Uncheck all...");
		this.cmdUncheckAll.UseVisualStyleBackColor = true;
		this.cmdUncheckAll.Click += new System.EventHandler(cmdUncheckAll_Click);
		this.cmdCheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color blue = System.Drawing.Color.Blue;
		this.cmdCheckAll.ForeColor = blue;
		System.Drawing.Point location13 = new System.Drawing.Point(333, 228);
		this.cmdCheckAll.Location = location13;
		this.cmdCheckAll.Name = "cmdCheckAll";
		System.Drawing.Size size13 = new System.Drawing.Size(55, 22);
		this.cmdCheckAll.Size = size13;
		this.cmdCheckAll.TabIndex = 30;
		this.cmdCheckAll.Text = "all";
		this.toolTip.SetToolTip(this.cmdCheckAll, "Select all...");
		this.cmdCheckAll.UseVisualStyleBackColor = true;
		this.cmdCheckAll.Click += new System.EventHandler(cmdCheckAll_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location14 = new System.Drawing.Point(205, 258);
		this.cmdcancel.Location = location14;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size14 = new System.Drawing.Size(183, 32);
		this.cmdcancel.Size = size14;
		this.cmdcancel.TabIndex = 31;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.checkBox5.AutoSize = true;
		this.checkBox5.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color olive = System.Drawing.Color.Olive;
		this.checkBox5.ForeColor = olive;
		System.Drawing.Point location15 = new System.Drawing.Point(15, 105);
		this.checkBox5.Location = location15;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(4);
		this.checkBox5.Margin = margin10;
		this.checkBox5.Name = "checkBox5";
		System.Drawing.Size size15 = new System.Drawing.Size(65, 21);
		this.checkBox5.Size = size15;
		this.checkBox5.TabIndex = 36;
		this.checkBox5.Text = "Fire";
		this.checkBox5.UseVisualStyleBackColor = true;
		this.checkBox5.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox6.AutoSize = true;
		this.checkBox6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color olive2 = System.Drawing.Color.Olive;
		this.checkBox6.ForeColor = olive2;
		System.Drawing.Point location16 = new System.Drawing.Point(15, 128);
		this.checkBox6.Location = location16;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(4);
		this.checkBox6.Margin = margin11;
		this.checkBox6.Name = "checkBox6";
		System.Drawing.Size size16 = new System.Drawing.Size(66, 21);
		this.checkBox6.Size = size16;
		this.checkBox6.TabIndex = 37;
		this.checkBox6.Text = "Earth";
		this.checkBox6.UseVisualStyleBackColor = true;
		this.checkBox6.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox3.AutoSize = true;
		this.checkBox3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color olive3 = System.Drawing.Color.Olive;
		this.checkBox3.ForeColor = olive3;
		System.Drawing.Point location17 = new System.Drawing.Point(15, 59);
		this.checkBox3.Location = location17;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(4);
		this.checkBox3.Margin = margin12;
		this.checkBox3.Name = "checkBox3";
		System.Drawing.Size size17 = new System.Drawing.Size(75, 21);
		this.checkBox3.Size = size17;
		this.checkBox3.TabIndex = 34;
		this.checkBox3.Text = "Wood";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox4.AutoSize = true;
		this.checkBox4.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color olive4 = System.Drawing.Color.Olive;
		this.checkBox4.ForeColor = olive4;
		System.Drawing.Point location18 = new System.Drawing.Point(15, 82);
		this.checkBox4.Location = location18;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(4);
		this.checkBox4.Margin = margin13;
		this.checkBox4.Name = "checkBox4";
		System.Drawing.Size size18 = new System.Drawing.Size(58, 21);
		this.checkBox4.Size = size18;
		this.checkBox4.TabIndex = 35;
		this.checkBox4.Text = "Water";
		this.checkBox4.UseVisualStyleBackColor = true;
		this.checkBox4.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox1.AutoSize = true;
		this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color green = System.Drawing.Color.Green;
		this.checkBox1.ForeColor = green;
		System.Drawing.Point location19 = new System.Drawing.Point(15, 13);
		this.checkBox1.Location = location19;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(4);
		this.checkBox1.Margin = margin14;
		this.checkBox1.Name = "checkBox1";
		System.Drawing.Size size19 = new System.Drawing.Size(104, 21);
		this.checkBox1.Size = size19;
		this.checkBox1.TabIndex = 32;
		this.checkBox1.Text = "Physical";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox2.AutoSize = true;
		this.checkBox2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color olive5 = System.Drawing.Color.Olive;
		this.checkBox2.ForeColor = olive5;
		System.Drawing.Point location20 = new System.Drawing.Point(15, 36);
		this.checkBox2.Location = location20;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(4);
		this.checkBox2.Margin = margin15;
		this.checkBox2.Name = "checkBox2";
		System.Drawing.Size size20 = new System.Drawing.Size(75, 21);
		this.checkBox2.Size = size20;
		this.checkBox2.TabIndex = 33;
		this.checkBox2.Text = "Metal";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox15.AutoSize = true;
		this.checkBox15.Enabled = false;
		this.checkBox15.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location21 = new System.Drawing.Point(164, 128);
		this.checkBox15.Location = location21;
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(4);
		this.checkBox15.Margin = margin16;
		this.checkBox15.Name = "checkBox15";
		System.Drawing.Size size21 = new System.Drawing.Size(194, 21);
		this.checkBox15.Size = size21;
		this.checkBox15.TabIndex = 38;
		this.checkBox15.Text = "Only summoner can attack";
		this.checkBox15.UseVisualStyleBackColor = true;
		this.checkBox15.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox16.AutoSize = true;
		this.checkBox16.Enabled = false;
		this.checkBox16.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location22 = new System.Drawing.Point(164, 151);
		this.checkBox16.Location = location22;
		System.Windows.Forms.Padding margin17 = new System.Windows.Forms.Padding(4);
		this.checkBox16.Margin = margin17;
		this.checkBox16.Name = "checkBox16";
		System.Drawing.Size size22 = new System.Drawing.Size(107, 21);
		this.checkBox16.Size = size22;
		this.checkBox16.TabIndex = 39;
		this.checkBox16.Text = "Unknown 1";
		this.checkBox16.UseVisualStyleBackColor = true;
		this.checkBox16.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox17.AutoSize = true;
		this.checkBox17.Enabled = false;
		this.checkBox17.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location23 = new System.Drawing.Point(164, 174);
		this.checkBox17.Location = location23;
		System.Windows.Forms.Padding margin18 = new System.Windows.Forms.Padding(4);
		this.checkBox17.Margin = margin18;
		this.checkBox17.Name = "checkBox17";
		System.Drawing.Size size23 = new System.Drawing.Size(107, 21);
		this.checkBox17.Size = size23;
		this.checkBox17.TabIndex = 40;
		this.checkBox17.Text = "Unknown 2";
		this.checkBox17.UseVisualStyleBackColor = true;
		this.checkBox17.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox18.AutoSize = true;
		this.checkBox18.Enabled = false;
		this.checkBox18.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location24 = new System.Drawing.Point(164, 197);
		this.checkBox18.Location = location24;
		System.Windows.Forms.Padding margin19 = new System.Windows.Forms.Padding(4);
		this.checkBox18.Margin = margin19;
		this.checkBox18.Name = "checkBox18";
		System.Drawing.Size size24 = new System.Drawing.Size(107, 21);
		this.checkBox18.Size = size24;
		this.checkBox18.TabIndex = 41;
		this.checkBox18.Text = "Unknown 3";
		this.checkBox18.UseVisualStyleBackColor = true;
		this.checkBox18.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox19.AutoSize = true;
		this.checkBox19.Enabled = false;
		this.checkBox19.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location25 = new System.Drawing.Point(279, 151);
		this.checkBox19.Location = location25;
		System.Windows.Forms.Padding margin20 = new System.Windows.Forms.Padding(4);
		this.checkBox19.Margin = margin20;
		this.checkBox19.Name = "checkBox19";
		System.Drawing.Size size25 = new System.Drawing.Size(107, 21);
		this.checkBox19.Size = size25;
		this.checkBox19.TabIndex = 42;
		this.checkBox19.Text = "Unknown 4";
		this.checkBox19.UseVisualStyleBackColor = true;
		this.checkBox19.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox20.AutoSize = true;
		this.checkBox20.Enabled = false;
		this.checkBox20.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location26 = new System.Drawing.Point(279, 174);
		this.checkBox20.Location = location26;
		System.Windows.Forms.Padding margin21 = new System.Windows.Forms.Padding(4);
		this.checkBox20.Margin = margin21;
		this.checkBox20.Name = "checkBox20";
		System.Drawing.Size size26 = new System.Drawing.Size(107, 21);
		this.checkBox20.Size = size26;
		this.checkBox20.TabIndex = 43;
		this.checkBox20.Text = "Unknown 5";
		this.checkBox20.UseVisualStyleBackColor = true;
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(393, 293);
		base.ClientSize = clientSize;
		System.Windows.Forms.CheckBox value = this.checkBox20;
		base.Controls.Add(value);
		System.Windows.Forms.CheckBox value2 = this.checkBox19;
		base.Controls.Add(value2);
		System.Windows.Forms.CheckBox value3 = this.checkBox17;
		base.Controls.Add(value3);
		System.Windows.Forms.CheckBox value4 = this.checkBox18;
		base.Controls.Add(value4);
		System.Windows.Forms.CheckBox value5 = this.checkBox15;
		base.Controls.Add(value5);
		System.Windows.Forms.CheckBox value6 = this.checkBox16;
		base.Controls.Add(value6);
		System.Windows.Forms.CheckBox value7 = this.checkBox5;
		base.Controls.Add(value7);
		System.Windows.Forms.CheckBox value8 = this.checkBox6;
		base.Controls.Add(value8);
		System.Windows.Forms.CheckBox value9 = this.checkBox3;
		base.Controls.Add(value9);
		System.Windows.Forms.CheckBox value10 = this.checkBox4;
		base.Controls.Add(value10);
		System.Windows.Forms.CheckBox value11 = this.checkBox1;
		base.Controls.Add(value11);
		System.Windows.Forms.CheckBox value12 = this.checkBox2;
		base.Controls.Add(value12);
		System.Windows.Forms.Button value13 = this.cmdcancel;
		base.Controls.Add(value13);
		System.Windows.Forms.Button value14 = this.cmdCheckAll;
		base.Controls.Add(value14);
		System.Windows.Forms.Button value15 = this.cmdUncheckAll;
		base.Controls.Add(value15);
		System.Windows.Forms.CheckBox value16 = this.checkBox14;
		base.Controls.Add(value16);
		System.Windows.Forms.CheckBox value17 = this.checkBox12;
		base.Controls.Add(value17);
		System.Windows.Forms.CheckBox value18 = this.checkBox13;
		base.Controls.Add(value18);
		System.Windows.Forms.CheckBox value19 = this.checkBox10;
		base.Controls.Add(value19);
		System.Windows.Forms.CheckBox value20 = this.checkBox11;
		base.Controls.Add(value20);
		System.Windows.Forms.CheckBox value21 = this.checkBox8;
		base.Controls.Add(value21);
		System.Windows.Forms.CheckBox value22 = this.checkBox9;
		base.Controls.Add(value22);
		System.Windows.Forms.CheckBox value23 = this.checkBox7;
		base.Controls.Add(value23);
		System.Windows.Forms.Label value24 = this.label2;
		base.Controls.Add(value24);
		System.Windows.Forms.Button value25 = this.cmdok;
		base.Controls.Add(value25);
		System.Windows.Forms.NumericUpDown value26 = this.numericUpDown_mask;
		base.Controls.Add(value26);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin22 = new System.Windows.Forms.Padding(4);
		base.Margin = margin22;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ImmunitiesWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select Immunities [Esc — Cancel]";
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private int pow(int a, int b)
	{
		int result = (int)Math.Pow(a, b);
		GC.KeepAlive(this);
		return result;
	}

	private void change_Bin(object sender, EventArgs e)
	{
		if (lockCheckBox)
		{
			return;
		}
		lockCheckBox = true;
		int num = 0;
		num = (checkBox1.Checked ? 1 : num);
		if (checkBox2.Checked)
		{
			num += 2;
		}
		if (checkBox3.Checked)
		{
			num += 4;
		}
		if (checkBox4.Checked)
		{
			num += 8;
		}
		if (checkBox5.Checked)
		{
			num += 16;
		}
		if (checkBox6.Checked)
		{
			num += 32;
		}
		if (checkBox7.Checked)
		{
			num += 64;
		}
		if (checkBox8.Checked)
		{
			num += 128;
		}
		if (checkBox9.Checked)
		{
			num += 256;
		}
		if (checkBox10.Checked)
		{
			num += 512;
		}
		if (checkBox11.Checked)
		{
			num += 1024;
		}
		if (checkBox12.Checked)
		{
			num = pow(2, 11) + num;
		}
		if (checkBox13.Checked)
		{
			num = pow(2, 12) + num;
		}
		if (checkBox14.Checked)
		{
			num = pow(2, 13) + num;
		}
		if (checkBox15.Enabled)
		{
			if (checkBox15.Checked)
			{
				num = pow(2, 14) + num;
			}
			if (checkBox16.Checked)
			{
				num = pow(2, 15) + num;
			}
			if (checkBox17.Checked)
			{
				num = pow(2, 16) + num;
			}
			if (checkBox18.Checked)
			{
				num = pow(2, 17) + num;
			}
		}
		if (checkBox19.Enabled && checkBox19.Checked)
		{
			num = pow(2, 18) + num;
		}
		if (checkBox20.Enabled && checkBox20.Checked)
		{
			num = pow(2, 19) + num;
		}
		decimal value = Convert.ToDecimal(num);
		numericUpDown_mask.Value = value;
		lockCheckBox = false;
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (CStorage != null)
		{
			CommonStorage.sData = numericUpDown_mask.Value.ToString();
		}
		Close();
	}

	private void cmdCheckAll_Click(object sender, EventArgs e)
	{
		checkBox1.Checked = true;
		checkBox2.Checked = true;
		checkBox3.Checked = true;
		checkBox4.Checked = true;
		checkBox5.Checked = true;
		checkBox6.Checked = true;
		checkBox7.Checked = true;
		checkBox8.Checked = true;
		checkBox9.Checked = true;
		checkBox10.Checked = true;
		checkBox11.Checked = true;
		checkBox12.Checked = true;
		checkBox13.Checked = true;
		checkBox14.Checked = true;
		if (checkBox15.Enabled)
		{
			checkBox15.Checked = true;
			checkBox16.Checked = true;
			checkBox17.Checked = true;
			checkBox18.Checked = true;
		}
		checkBox19.Checked = checkBox19.Enabled;
		checkBox20.Checked = checkBox20.Enabled;
		GC.KeepAlive(this);
	}

	private void cmdUncheckAll_Click(object sender, EventArgs e)
	{
		checkBox1.Checked = false;
		checkBox2.Checked = false;
		checkBox3.Checked = false;
		checkBox4.Checked = false;
		checkBox5.Checked = false;
		checkBox6.Checked = false;
		checkBox7.Checked = false;
		checkBox8.Checked = false;
		checkBox9.Checked = false;
		checkBox10.Checked = false;
		checkBox11.Checked = false;
		checkBox12.Checked = false;
		checkBox13.Checked = false;
		checkBox14.Checked = false;
		checkBox15.Checked = false;
		checkBox16.Checked = false;
		checkBox17.Checked = false;
		checkBox18.Checked = false;
		checkBox19.Checked = false;
		checkBox20.Checked = false;
		GC.KeepAlive(this);
	}

	private void change_Dec(object sender, EventArgs e)
	{
		if (!lockCheckBox)
		{
			lockCheckBox = true;
			int num = (int)numericUpDown_mask.Value;
			cmdUncheckAll_Click(null, null);
			if (num / pow(2, 19) > 0)
			{
				num %= pow(2, 19);
				checkBox20.Checked = true;
			}
			if (num / pow(2, 18) > 0)
			{
				num %= pow(2, 18);
				checkBox19.Checked = true;
			}
			if (num / pow(2, 17) > 0)
			{
				num %= pow(2, 17);
				checkBox18.Checked = true;
			}
			if (num / pow(2, 16) > 0)
			{
				num %= pow(2, 16);
				checkBox17.Checked = true;
			}
			if (num / pow(2, 15) > 0)
			{
				num %= pow(2, 15);
				checkBox16.Checked = true;
			}
			if (num / pow(2, 14) > 0)
			{
				num %= pow(2, 14);
				checkBox15.Checked = true;
			}
			if (num / pow(2, 13) > 0)
			{
				num %= pow(2, 13);
				checkBox14.Checked = true;
			}
			if (num / pow(2, 12) > 0)
			{
				num %= pow(2, 12);
				checkBox13.Checked = true;
			}
			if (num / pow(2, 11) > 0)
			{
				num %= pow(2, 11);
				checkBox12.Checked = true;
			}
			if (num / 1024 > 0)
			{
				num %= 1024;
				checkBox11.Checked = true;
			}
			if (num / 512 > 0)
			{
				num %= 512;
				checkBox10.Checked = true;
			}
			if (num / 256 > 0)
			{
				num %= 256;
				checkBox9.Checked = true;
			}
			if (num / 128 > 0)
			{
				num %= 128;
				checkBox8.Checked = true;
			}
			if (num / 64 > 0)
			{
				num %= 64;
				checkBox7.Checked = true;
			}
			if (num / 32 > 0)
			{
				num %= 32;
				checkBox6.Checked = true;
			}
			if (num / 16 > 0)
			{
				num %= 16;
				checkBox5.Checked = true;
			}
			if (num / 8 > 0)
			{
				num %= 8;
				checkBox4.Checked = true;
			}
			if (num / 4 > 0)
			{
				num %= 4;
				checkBox3.Checked = true;
			}
			if (num / 2 > 0)
			{
				num %= 2;
				checkBox2.Checked = true;
			}
			if (num > 0)
			{
				checkBox1.Checked = true;
			}
			lockCheckBox = false;
		}
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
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
