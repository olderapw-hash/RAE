using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class NPCFlagsWindow : Form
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

	private CheckBox checkBox32;

	private CheckBox checkBox22;

	private CheckBox checkBox23;

	private CheckBox checkBox20;

	private CheckBox checkBox21;

	private CheckBox checkBox18;

	private CheckBox checkBox19;

	private CheckBox checkBox31;

	private CheckBox checkBox29;

	private CheckBox checkBox30;

	private CheckBox checkBox27;

	private CheckBox checkBox28;

	private CheckBox checkBox25;

	private CheckBox checkBox26;

	private CheckBox checkBox24;

	private IContainer components;

	public NPCFlagsWindow(string mask, CommonStorage ref_CStorage)
	{
		try
		{
			CStorage = ref_CStorage;
			InitializeComponent();
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (CStorage.elVersion >= 27)
			{
				int num = 18;
				do
				{
					int num2 = num;
					string text = "CheckBox";
					((CheckBox)base.Controls[text + num2]).Enabled = true;
					num++;
				}
				while (num <= 32);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NPCFlagsWindow));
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
		this.checkBox32 = new System.Windows.Forms.CheckBox();
		this.checkBox22 = new System.Windows.Forms.CheckBox();
		this.checkBox23 = new System.Windows.Forms.CheckBox();
		this.checkBox20 = new System.Windows.Forms.CheckBox();
		this.checkBox21 = new System.Windows.Forms.CheckBox();
		this.checkBox18 = new System.Windows.Forms.CheckBox();
		this.checkBox19 = new System.Windows.Forms.CheckBox();
		this.checkBox31 = new System.Windows.Forms.CheckBox();
		this.checkBox29 = new System.Windows.Forms.CheckBox();
		this.checkBox30 = new System.Windows.Forms.CheckBox();
		this.checkBox27 = new System.Windows.Forms.CheckBox();
		this.checkBox28 = new System.Windows.Forms.CheckBox();
		this.checkBox25 = new System.Windows.Forms.CheckBox();
		this.checkBox26 = new System.Windows.Forms.CheckBox();
		this.checkBox24 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).BeginInit();
		base.SuspendLayout();
		System.Drawing.Color white = System.Drawing.Color.White;
		this.numericUpDown_mask.BackColor = white;
		this.numericUpDown_mask.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black = System.Drawing.Color.Black;
		this.numericUpDown_mask.ForeColor = black;
		System.Drawing.Point location = new System.Drawing.Point(76, 412);
		this.numericUpDown_mask.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		this.numericUpDown_mask.Margin = margin;
		decimal maximum = new decimal(new int[4] { -1, 0, 0, 0 });
		this.numericUpDown_mask.Maximum = maximum;
		this.numericUpDown_mask.Name = "numericUpDown_mask";
		System.Drawing.Size size = new System.Drawing.Size(331, 22);
		this.numericUpDown_mask.Size = size;
		this.numericUpDown_mask.TabIndex = 10;
		this.numericUpDown_mask.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_mask.ValueChanged += new System.EventHandler(change_Dec);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(5, 441);
		this.cmdok.Location = location2;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size2 = new System.Drawing.Size(262, 32);
		this.cmdok.Size = size2;
		this.cmdok.TabIndex = 11;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "OK [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(11, 412);
		this.label2.Location = location3;
		this.label2.Name = "label2";
		System.Drawing.Size size3 = new System.Drawing.Size(58, 20);
		this.label2.Size = size3;
		this.label2.TabIndex = 12;
		this.label2.Text = "Mask:";
		this.checkBox7.AutoSize = true;
		System.Drawing.Point location4 = new System.Drawing.Point(15, 151);
		this.checkBox7.Location = location4;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(4);
		this.checkBox7.Margin = margin2;
		this.checkBox7.Name = "checkBox7";
		System.Drawing.Size size4 = new System.Drawing.Size(111, 21);
		this.checkBox7.Size = size4;
		this.checkBox7.TabIndex = 19;
		this.checkBox7.Text = "Mail services";
		this.checkBox7.UseVisualStyleBackColor = true;
		this.checkBox7.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox14.AutoSize = true;
		System.Drawing.Point location5 = new System.Drawing.Point(15, 313);
		this.checkBox14.Location = location5;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(4);
		this.checkBox14.Margin = margin3;
		this.checkBox14.Name = "checkBox14";
		System.Drawing.Size size5 = new System.Drawing.Size(177, 21);
		this.checkBox14.Size = size5;
		this.checkBox14.TabIndex = 27;
		this.checkBox14.Text = "Gold exchange services";
		this.checkBox14.UseVisualStyleBackColor = true;
		this.checkBox14.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox12.AutoSize = true;
		System.Drawing.Point location6 = new System.Drawing.Point(15, 267);
		this.checkBox12.Location = location6;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(4);
		this.checkBox12.Margin = margin4;
		this.checkBox12.Name = "checkBox12";
		System.Drawing.Size size6 = new System.Drawing.Size(232, 21);
		this.checkBox12.Size = size6;
		this.checkBox12.TabIndex = 25;
		this.checkBox12.Text = "Territory battle (stake)";
		this.checkBox12.UseVisualStyleBackColor = true;
		this.checkBox12.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox13.AutoSize = true;
		System.Drawing.Point location7 = new System.Drawing.Point(15, 290);
		this.checkBox13.Location = location7;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(4);
		this.checkBox13.Margin = margin5;
		this.checkBox13.Name = "checkBox13";
		System.Drawing.Size size7 = new System.Drawing.Size(142, 21);
		this.checkBox13.Size = size7;
		this.checkBox13.TabIndex = 26;
		this.checkBox13.Text = "Leave the battle field";
		this.checkBox13.UseVisualStyleBackColor = true;
		this.checkBox13.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox10.AutoSize = true;
		System.Drawing.Point location8 = new System.Drawing.Point(15, 221);
		this.checkBox10.Location = location8;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(4);
		this.checkBox10.Margin = margin6;
		this.checkBox10.Name = "checkBox10";
		System.Drawing.Size size8 = new System.Drawing.Size(153, 21);
		this.checkBox10.Size = size8;
		this.checkBox10.TabIndex = 23;
		this.checkBox10.Text = "Incubation of a pet";
		this.checkBox10.UseVisualStyleBackColor = true;
		this.checkBox10.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox11.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(15, 244);
		this.checkBox11.Location = location9;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(4);
		this.checkBox11.Margin = margin7;
		this.checkBox11.Name = "checkBox11";
		System.Drawing.Size size9 = new System.Drawing.Size(164, 21);
		this.checkBox11.Size = size9;
		this.checkBox11.TabIndex = 24;
		this.checkBox11.Text = "Restore a pet";
		this.checkBox11.UseVisualStyleBackColor = true;
		this.checkBox11.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox8.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(15, 174);
		this.checkBox8.Location = location10;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(4);
		this.checkBox8.Margin = margin8;
		this.checkBox8.Name = "checkBox8";
		System.Drawing.Size size10 = new System.Drawing.Size(146, 21);
		this.checkBox8.Size = size10;
		this.checkBox8.TabIndex = 21;
		this.checkBox8.Text = "Auction services";
		this.checkBox8.UseVisualStyleBackColor = true;
		this.checkBox8.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox9.AutoSize = true;
		System.Drawing.Color gray = System.Drawing.Color.Gray;
		this.checkBox9.ForeColor = gray;
		System.Drawing.Point location11 = new System.Drawing.Point(15, 198);
		this.checkBox9.Location = location11;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(4);
		this.checkBox9.Margin = margin9;
		this.checkBox9.Name = "checkBox9";
		System.Drawing.Size size11 = new System.Drawing.Size(97, 21);
		this.checkBox9.Size = size11;
		this.checkBox9.TabIndex = 22;
		this.checkBox9.Text = "[only china]";
		this.checkBox9.UseVisualStyleBackColor = true;
		this.checkBox9.CheckedChanged += new System.EventHandler(change_Bin);
		this.cmdUncheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdUncheckAll.ForeColor = foreColor;
		System.Drawing.Point location12 = new System.Drawing.Point(414, 410);
		this.cmdUncheckAll.Location = location12;
		this.cmdUncheckAll.Name = "cmdUncheckAll";
		System.Drawing.Size size12 = new System.Drawing.Size(55, 22);
		this.cmdUncheckAll.Size = size12;
		this.cmdUncheckAll.TabIndex = 29;
		this.cmdUncheckAll.Text = "nothing";
		this.toolTip.SetToolTip(this.cmdUncheckAll, "Снять всё...");
		this.cmdUncheckAll.UseVisualStyleBackColor = true;
		this.cmdUncheckAll.Click += new System.EventHandler(cmdUncheckAll_Click);
		this.cmdCheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color blue = System.Drawing.Color.Blue;
		this.cmdCheckAll.ForeColor = blue;
		System.Drawing.Point location13 = new System.Drawing.Point(475, 410);
		this.cmdCheckAll.Location = location13;
		this.cmdCheckAll.Name = "cmdCheckAll";
		System.Drawing.Size size13 = new System.Drawing.Size(55, 22);
		this.cmdCheckAll.Size = size13;
		this.cmdCheckAll.TabIndex = 30;
		this.cmdCheckAll.Text = "all";
		this.toolTip.SetToolTip(this.cmdCheckAll, "Выбрать всё...");
		this.cmdCheckAll.UseVisualStyleBackColor = true;
		this.cmdCheckAll.Click += new System.EventHandler(cmdCheckAll_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location14 = new System.Drawing.Point(273, 441);
		this.cmdcancel.Location = location14;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size14 = new System.Drawing.Size(257, 32);
		this.cmdcancel.Size = size14;
		this.cmdcancel.TabIndex = 31;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.checkBox5.AutoSize = true;
		this.checkBox5.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black2 = System.Drawing.Color.Black;
		this.checkBox5.ForeColor = black2;
		System.Drawing.Point location15 = new System.Drawing.Point(15, 105);
		this.checkBox5.Location = location15;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(4);
		this.checkBox5.Margin = margin10;
		this.checkBox5.Name = "checkBox5";
		System.Drawing.Size size15 = new System.Drawing.Size(123, 21);
		this.checkBox5.Size = size15;
		this.checkBox5.TabIndex = 36;
		this.checkBox5.Text = "Create a clan";
		this.checkBox5.UseVisualStyleBackColor = true;
		this.checkBox5.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox6.AutoSize = true;
		this.checkBox6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black3 = System.Drawing.Color.Black;
		this.checkBox6.ForeColor = black3;
		System.Drawing.Point location16 = new System.Drawing.Point(15, 128);
		this.checkBox6.Location = location16;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(4);
		this.checkBox6.Margin = margin11;
		this.checkBox6.Name = "checkBox6";
		System.Drawing.Size size16 = new System.Drawing.Size(127, 21);
		this.checkBox6.Size = size16;
		this.checkBox6.TabIndex = 37;
		this.checkBox6.Text = "Stylist services";
		this.checkBox6.UseVisualStyleBackColor = true;
		this.checkBox6.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox3.AutoSize = true;
		this.checkBox3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color gray2 = System.Drawing.Color.Gray;
		this.checkBox3.ForeColor = gray2;
		System.Drawing.Point location17 = new System.Drawing.Point(15, 59);
		this.checkBox3.Location = location17;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(4);
		this.checkBox3.Margin = margin12;
		this.checkBox3.Name = "checkBox3";
		System.Drawing.Size size17 = new System.Drawing.Size(97, 21);
		this.checkBox3.Size = size17;
		this.checkBox3.TabIndex = 34;
		this.checkBox3.Text = "[only China]";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox4.AutoSize = true;
		this.checkBox4.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black4 = System.Drawing.Color.Black;
		this.checkBox4.ForeColor = black4;
		System.Drawing.Point location18 = new System.Drawing.Point(15, 82);
		this.checkBox4.Location = location18;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(4);
		this.checkBox4.Margin = margin13;
		this.checkBox4.Name = "checkBox4";
		System.Drawing.Size size18 = new System.Drawing.Size(137, 21);
		this.checkBox4.Size = size18;
		this.checkBox4.TabIndex = 35;
		this.checkBox4.Text = "Enter the battle field";
		this.checkBox4.UseVisualStyleBackColor = true;
		this.checkBox4.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox1.AutoSize = true;
		this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black5 = System.Drawing.Color.Black;
		this.checkBox1.ForeColor = black5;
		System.Drawing.Point location19 = new System.Drawing.Point(15, 13);
		this.checkBox1.Location = location19;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(4);
		this.checkBox1.Margin = margin14;
		this.checkBox1.Name = "checkBox1";
		System.Drawing.Size size19 = new System.Drawing.Size(122, 21);
		this.checkBox1.Size = size19;
		this.checkBox1.TabIndex = 32;
		this.checkBox1.Text = "Forget a trade";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox2.AutoSize = true;
		this.checkBox2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black6 = System.Drawing.Color.Black;
		this.checkBox2.ForeColor = black6;
		System.Drawing.Point location20 = new System.Drawing.Point(15, 36);
		this.checkBox2.Location = location20;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(4);
		this.checkBox2.Margin = margin15;
		this.checkBox2.Name = "checkBox2";
		System.Drawing.Size size20 = new System.Drawing.Size(120, 21);
		this.checkBox2.Size = size20;
		this.checkBox2.TabIndex = 33;
		this.checkBox2.Text = "Create cells";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox15.AutoSize = true;
		System.Drawing.Point location21 = new System.Drawing.Point(15, 336);
		this.checkBox15.Location = location21;
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(4);
		this.checkBox15.Margin = margin16;
		this.checkBox15.Name = "checkBox15";
		System.Drawing.Size size21 = new System.Drawing.Size(222, 21);
		this.checkBox15.Size = size21;
		this.checkBox15.TabIndex = 38;
		this.checkBox15.Text = "Improve equipment (sharpening)";
		this.checkBox15.UseVisualStyleBackColor = true;
		this.checkBox15.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox16.AutoSize = true;
		this.checkBox16.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location22 = new System.Drawing.Point(15, 359);
		this.checkBox16.Location = location22;
		System.Windows.Forms.Padding margin17 = new System.Windows.Forms.Padding(4);
		this.checkBox16.Margin = margin17;
		this.checkBox16.Name = "checkBox16";
		System.Drawing.Size size22 = new System.Drawing.Size(137, 21);
		this.checkBox16.Size = size22;
		this.checkBox16.TabIndex = 39;
		this.checkBox16.Text = "Paint clothes";
		this.checkBox16.UseVisualStyleBackColor = true;
		this.checkBox16.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox17.AutoSize = true;
		this.checkBox17.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location23 = new System.Drawing.Point(15, 383);
		this.checkBox17.Location = location23;
		System.Windows.Forms.Padding margin18 = new System.Windows.Forms.Padding(4);
		this.checkBox17.Margin = margin18;
		this.checkBox17.Name = "checkBox17";
		System.Drawing.Size size23 = new System.Drawing.Size(129, 21);
		this.checkBox17.Size = size23;
		this.checkBox17.TabIndex = 40;
		this.checkBox17.Text = "Transfer sharpening";
		this.checkBox17.UseVisualStyleBackColor = true;
		this.checkBox17.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox32.AutoSize = true;
		this.checkBox32.Enabled = false;
		System.Drawing.Color black7 = System.Drawing.Color.Black;
		this.checkBox32.ForeColor = black7;
		System.Drawing.Point location24 = new System.Drawing.Point(273, 336);
		this.checkBox32.Location = location24;
		System.Windows.Forms.Padding margin19 = new System.Windows.Forms.Padding(4);
		this.checkBox32.Margin = margin19;
		this.checkBox32.Name = "checkBox32";
		System.Drawing.Size size24 = new System.Drawing.Size(260, 21);
		this.checkBox32.Size = size24;
		this.checkBox32.TabIndex = 55;
		this.checkBox32.Text = "View the attack rating";
		this.checkBox32.UseVisualStyleBackColor = true;
		this.checkBox32.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox22.AutoSize = true;
		this.checkBox22.Enabled = false;
		this.checkBox22.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black8 = System.Drawing.Color.Black;
		this.checkBox22.ForeColor = black8;
		System.Drawing.Point location25 = new System.Drawing.Point(273, 105);
		this.checkBox22.Location = location25;
		System.Windows.Forms.Padding margin20 = new System.Windows.Forms.Padding(4);
		this.checkBox22.Margin = margin20;
		this.checkBox22.Name = "checkBox22";
		System.Drawing.Size size25 = new System.Drawing.Size(146, 21);
		this.checkBox22.Size = size25;
		this.checkBox22.TabIndex = 53;
		this.checkBox22.Text = "Separation of the genie";
		this.checkBox22.UseVisualStyleBackColor = true;
		this.checkBox22.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox23.AutoSize = true;
		this.checkBox23.Enabled = false;
		this.checkBox23.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black9 = System.Drawing.Color.Black;
		this.checkBox23.ForeColor = black9;
		System.Drawing.Point location26 = new System.Drawing.Point(273, 128);
		this.checkBox23.Location = location26;
		System.Windows.Forms.Padding margin21 = new System.Windows.Forms.Padding(4);
		this.checkBox23.Margin = margin21;
		this.checkBox23.Name = "checkBox23";
		System.Drawing.Size size26 = new System.Drawing.Size(237, 21);
		this.checkBox23.Size = size26;
		this.checkBox23.TabIndex = 54;
		this.checkBox23.Text = "Genie equipment management";
		this.checkBox23.UseVisualStyleBackColor = true;
		this.checkBox23.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox20.AutoSize = true;
		this.checkBox20.Enabled = false;
		this.checkBox20.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black10 = System.Drawing.Color.Black;
		this.checkBox20.ForeColor = black10;
		System.Drawing.Point location27 = new System.Drawing.Point(273, 59);
		this.checkBox20.Location = location27;
		System.Windows.Forms.Padding margin22 = new System.Windows.Forms.Padding(4);
		this.checkBox20.Margin = margin22;
		this.checkBox20.Name = "checkBox20";
		System.Drawing.Size size27 = new System.Drawing.Size(184, 21);
		this.checkBox20.Size = size27;
		this.checkBox20.TabIndex = 51;
		this.checkBox20.Text = "Delete a genie skill";
		this.checkBox20.UseVisualStyleBackColor = true;
		this.checkBox20.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox21.AutoSize = true;
		this.checkBox21.Enabled = false;
		this.checkBox21.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black11 = System.Drawing.Color.Black;
		this.checkBox21.ForeColor = black11;
		System.Drawing.Point location28 = new System.Drawing.Point(273, 82);
		this.checkBox21.Location = location28;
		System.Windows.Forms.Padding margin23 = new System.Windows.Forms.Padding(4);
		this.checkBox21.Margin = margin23;
		this.checkBox21.Name = "checkBox21";
		System.Drawing.Size size28 = new System.Drawing.Size(175, 21);
		this.checkBox21.Size = size28;
		this.checkBox21.TabIndex = 52;
		this.checkBox21.Text = "Genie point, transfer";
		this.checkBox21.UseVisualStyleBackColor = true;
		this.checkBox21.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox18.AutoSize = true;
		this.checkBox18.Enabled = false;
		this.checkBox18.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black12 = System.Drawing.Color.Black;
		this.checkBox18.ForeColor = black12;
		System.Drawing.Point location29 = new System.Drawing.Point(273, 13);
		this.checkBox18.Location = location29;
		System.Windows.Forms.Padding margin24 = new System.Windows.Forms.Padding(4);
		this.checkBox18.Margin = margin24;
		this.checkBox18.Name = "checkBox18";
		System.Drawing.Size size29 = new System.Drawing.Size(201, 21);
		this.checkBox18.Size = size29;
		this.checkBox18.TabIndex = 49;
		this.checkBox18.Text = "Clear the genie attribute";
		this.checkBox18.UseVisualStyleBackColor = true;
		this.checkBox18.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox19.AutoSize = true;
		this.checkBox19.Enabled = false;
		this.checkBox19.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black13 = System.Drawing.Color.Black;
		this.checkBox19.ForeColor = black13;
		System.Drawing.Point location30 = new System.Drawing.Point(273, 36);
		this.checkBox19.Location = location30;
		System.Windows.Forms.Padding margin25 = new System.Windows.Forms.Padding(4);
		this.checkBox19.Margin = margin25;
		this.checkBox19.Name = "checkBox19";
		System.Drawing.Size size30 = new System.Drawing.Size(184, 21);
		this.checkBox19.Size = size30;
		this.checkBox19.TabIndex = 50;
		this.checkBox19.Text = "Delete a genie skill";
		this.checkBox19.UseVisualStyleBackColor = true;
		this.checkBox19.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox31.AutoSize = true;
		this.checkBox31.Enabled = false;
		System.Drawing.Color black14 = System.Drawing.Color.Black;
		this.checkBox31.ForeColor = black14;
		System.Drawing.Point location31 = new System.Drawing.Point(273, 313);
		this.checkBox31.Location = location31;
		System.Windows.Forms.Padding margin26 = new System.Windows.Forms.Padding(4);
		this.checkBox31.Margin = margin26;
		this.checkBox31.Name = "checkBox31";
		System.Drawing.Size size31 = new System.Drawing.Size(229, 21);
		this.checkBox31.Size = size31;
		this.checkBox31.TabIndex = 48;
		this.checkBox31.Text = "Request for the current bank password";
		this.checkBox31.UseVisualStyleBackColor = true;
		this.checkBox31.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox29.AutoSize = true;
		this.checkBox29.Enabled = false;
		System.Drawing.Color black15 = System.Drawing.Color.Black;
		this.checkBox29.ForeColor = black15;
		System.Drawing.Point location32 = new System.Drawing.Point(273, 267);
		this.checkBox29.Location = location32;
		System.Windows.Forms.Padding margin27 = new System.Windows.Forms.Padding(4);
		this.checkBox29.Margin = margin27;
		this.checkBox29.Name = "checkBox29";
		System.Drawing.Size size32 = new System.Drawing.Size(180, 21);
		this.checkBox29.Size = size32;
		this.checkBox29.TabIndex = 46;
		this.checkBox29.Text = "Deposit KX. Leave the base.";
		this.checkBox29.UseVisualStyleBackColor = true;
		this.checkBox29.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox30.AutoSize = true;
		this.checkBox30.Enabled = false;
		System.Drawing.Color black16 = System.Drawing.Color.Black;
		this.checkBox30.ForeColor = black16;
		System.Drawing.Point location33 = new System.Drawing.Point(273, 290);
		this.checkBox30.Location = location33;
		System.Windows.Forms.Padding margin28 = new System.Windows.Forms.Padding(4);
		this.checkBox30.Margin = margin28;
		this.checkBox30.Name = "checkBox30";
		System.Drawing.Size size33 = new System.Drawing.Size(174, 21);
		this.checkBox30.Size = size33;
		this.checkBox30.TabIndex = 47;
		this.checkBox30.Text = "Trade for deposit points";
		this.checkBox30.UseVisualStyleBackColor = true;
		this.checkBox30.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox27.AutoSize = true;
		this.checkBox27.Enabled = false;
		System.Drawing.Color black17 = System.Drawing.Color.Black;
		this.checkBox27.ForeColor = black17;
		System.Drawing.Point location34 = new System.Drawing.Point(273, 221);
		this.checkBox27.Location = location34;
		System.Windows.Forms.Padding margin29 = new System.Windows.Forms.Padding(4);
		this.checkBox27.Margin = margin29;
		this.checkBox27.Name = "checkBox27";
		System.Drawing.Size size34 = new System.Drawing.Size(231, 21);
		this.checkBox27.Size = size34;
		this.checkBox27.TabIndex = 44;
		this.checkBox27.Text = "Marriage contract + invitation";
		this.checkBox27.UseVisualStyleBackColor = true;
		this.checkBox27.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox28.AutoSize = true;
		this.checkBox28.Enabled = false;
		System.Drawing.Color black18 = System.Drawing.Color.Black;
		this.checkBox28.ForeColor = black18;
		System.Drawing.Point location35 = new System.Drawing.Point(273, 244);
		this.checkBox28.Location = location35;
		System.Windows.Forms.Padding margin30 = new System.Windows.Forms.Padding(4);
		this.checkBox28.Margin = margin30;
		this.checkBox28.Name = "checkBox28";
		System.Drawing.Size size35 = new System.Drawing.Size(196, 21);
		this.checkBox28.Size = size35;
		this.checkBox28.TabIndex = 45;
		this.checkBox28.Text = "Build KX. Enter the base.";
		this.checkBox28.UseVisualStyleBackColor = true;
		this.checkBox28.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox25.AutoSize = true;
		this.checkBox25.Enabled = false;
		System.Drawing.Color black19 = System.Drawing.Color.Black;
		this.checkBox25.ForeColor = black19;
		System.Drawing.Point location36 = new System.Drawing.Point(273, 174);
		this.checkBox25.Location = location36;
		System.Windows.Forms.Padding margin31 = new System.Windows.Forms.Padding(4);
		this.checkBox25.Margin = margin31;
		this.checkBox25.Name = "checkBox25";
		System.Drawing.Size size36 = new System.Drawing.Size(187, 21);
		this.checkBox25.Size = size36;
		this.checkBox25.TabIndex = 42;
		this.checkBox25.Text = "Treasure search system";
		this.checkBox25.UseVisualStyleBackColor = true;
		this.checkBox25.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox26.AutoSize = true;
		this.checkBox26.Enabled = false;
		System.Drawing.Color black20 = System.Drawing.Color.Black;
		this.checkBox26.ForeColor = black20;
		System.Drawing.Point location37 = new System.Drawing.Point(273, 198);
		this.checkBox26.Location = location37;
		System.Windows.Forms.Padding margin32 = new System.Windows.Forms.Padding(4);
		this.checkBox26.Margin = margin32;
		this.checkBox26.Name = "checkBox26";
		System.Drawing.Size size37 = new System.Drawing.Size(255, 21);
		this.checkBox26.Size = size37;
		this.checkBox26.TabIndex = 43;
		this.checkBox26.Text = "Magic transformation service";
		this.checkBox26.UseVisualStyleBackColor = true;
		this.checkBox26.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox24.AutoSize = true;
		this.checkBox24.Enabled = false;
		System.Drawing.Color black21 = System.Drawing.Color.Black;
		this.checkBox24.ForeColor = black21;
		System.Drawing.Point location38 = new System.Drawing.Point(273, 151);
		this.checkBox24.Location = location38;
		System.Windows.Forms.Padding margin33 = new System.Windows.Forms.Padding(4);
		this.checkBox24.Margin = margin33;
		this.checkBox24.Name = "checkBox24";
		System.Drawing.Size size38 = new System.Drawing.Size(149, 21);
		this.checkBox24.Size = size38;
		this.checkBox24.TabIndex = 41;
		this.checkBox24.Text = "Equipment repair";
		this.checkBox24.UseVisualStyleBackColor = true;
		this.checkBox24.CheckedChanged += new System.EventHandler(change_Bin);
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(8f, 17f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(536, 478);
		base.ClientSize = clientSize;
		System.Windows.Forms.CheckBox value = this.checkBox32;
		base.Controls.Add(value);
		System.Windows.Forms.CheckBox value2 = this.checkBox22;
		base.Controls.Add(value2);
		System.Windows.Forms.CheckBox value3 = this.checkBox23;
		base.Controls.Add(value3);
		System.Windows.Forms.CheckBox value4 = this.checkBox20;
		base.Controls.Add(value4);
		System.Windows.Forms.CheckBox value5 = this.checkBox21;
		base.Controls.Add(value5);
		System.Windows.Forms.CheckBox value6 = this.checkBox18;
		base.Controls.Add(value6);
		System.Windows.Forms.CheckBox value7 = this.checkBox19;
		base.Controls.Add(value7);
		System.Windows.Forms.CheckBox value8 = this.checkBox31;
		base.Controls.Add(value8);
		System.Windows.Forms.CheckBox value9 = this.checkBox29;
		base.Controls.Add(value9);
		System.Windows.Forms.CheckBox value10 = this.checkBox30;
		base.Controls.Add(value10);
		System.Windows.Forms.CheckBox value11 = this.checkBox27;
		base.Controls.Add(value11);
		System.Windows.Forms.CheckBox value12 = this.checkBox28;
		base.Controls.Add(value12);
		System.Windows.Forms.CheckBox value13 = this.checkBox25;
		base.Controls.Add(value13);
		System.Windows.Forms.CheckBox value14 = this.checkBox26;
		base.Controls.Add(value14);
		System.Windows.Forms.CheckBox value15 = this.checkBox24;
		base.Controls.Add(value15);
		System.Windows.Forms.CheckBox value16 = this.checkBox17;
		base.Controls.Add(value16);
		System.Windows.Forms.CheckBox value17 = this.checkBox15;
		base.Controls.Add(value17);
		System.Windows.Forms.CheckBox value18 = this.checkBox16;
		base.Controls.Add(value18);
		System.Windows.Forms.CheckBox value19 = this.checkBox5;
		base.Controls.Add(value19);
		System.Windows.Forms.CheckBox value20 = this.checkBox6;
		base.Controls.Add(value20);
		System.Windows.Forms.CheckBox value21 = this.checkBox3;
		base.Controls.Add(value21);
		System.Windows.Forms.CheckBox value22 = this.checkBox4;
		base.Controls.Add(value22);
		System.Windows.Forms.CheckBox value23 = this.checkBox1;
		base.Controls.Add(value23);
		System.Windows.Forms.CheckBox value24 = this.checkBox2;
		base.Controls.Add(value24);
		System.Windows.Forms.Button value25 = this.cmdcancel;
		base.Controls.Add(value25);
		System.Windows.Forms.Button value26 = this.cmdCheckAll;
		base.Controls.Add(value26);
		System.Windows.Forms.Button value27 = this.cmdUncheckAll;
		base.Controls.Add(value27);
		System.Windows.Forms.CheckBox value28 = this.checkBox14;
		base.Controls.Add(value28);
		System.Windows.Forms.CheckBox value29 = this.checkBox12;
		base.Controls.Add(value29);
		System.Windows.Forms.CheckBox value30 = this.checkBox13;
		base.Controls.Add(value30);
		System.Windows.Forms.CheckBox value31 = this.checkBox10;
		base.Controls.Add(value31);
		System.Windows.Forms.CheckBox value32 = this.checkBox11;
		base.Controls.Add(value32);
		System.Windows.Forms.CheckBox value33 = this.checkBox8;
		base.Controls.Add(value33);
		System.Windows.Forms.CheckBox value34 = this.checkBox9;
		base.Controls.Add(value34);
		System.Windows.Forms.CheckBox value35 = this.checkBox7;
		base.Controls.Add(value35);
		System.Windows.Forms.Label value36 = this.label2;
		base.Controls.Add(value36);
		System.Windows.Forms.Button value37 = this.cmdok;
		base.Controls.Add(value37);
		System.Windows.Forms.NumericUpDown value38 = this.numericUpDown_mask;
		base.Controls.Add(value38);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin34 = new System.Windows.Forms.Padding(4);
		base.Margin = margin34;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "NPCFlagsWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Combined services generator [Esc — Cancel]";
		base.Load += new System.EventHandler(NPCFlagsWindow_Load);
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void change_Bin(object sender, EventArgs e)
	{
		if (lockCheckBox)
		{
			return;
		}
		uint num = 0u;
		int num2 = 1;
		do
		{
			int num3 = num2;
			string text = "CheckBox";
			if (((CheckBox)base.Controls[text + num3]).Enabled)
			{
				int num4 = num2;
				string text2 = "CheckBox";
				if (((CheckBox)base.Controls[text2 + num4]).Checked)
				{
					num = (uint)Math.Pow(2.0, (uint)(num2 - 1)) + num;
				}
			}
			num2++;
		}
		while (num2 <= 32);
		lockCheckBox = true;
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
		int num = 1;
		do
		{
			int num2 = num;
			string text = "CheckBox";
			if (((CheckBox)base.Controls[text + num2]).Enabled)
			{
				int num3 = num;
				string text2 = "CheckBox";
				((CheckBox)base.Controls[text2 + num3]).Checked = true;
			}
			num++;
		}
		while (num <= 32);
		GC.KeepAlive(this);
	}

	private void cmdUncheckAll_Click(object sender, EventArgs e)
	{
		int num = 1;
		do
		{
			int num2 = num;
			string text = "CheckBox";
			((CheckBox)base.Controls[text + num2]).Checked = false;
			num++;
		}
		while (num <= 32);
		GC.KeepAlive(this);
	}

	private void change_Dec(object sender, EventArgs e)
	{
		if (!lockCheckBox)
		{
			lockCheckBox = true;
			uint num = (uint)numericUpDown_mask.Value;
			cmdUncheckAll_Click(null, null);
			if (num / (uint)Math.Pow(2.0, 31.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 31.0);
				checkBox32.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 30.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 30.0);
				checkBox31.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 29.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 29.0);
				checkBox30.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 28.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 28.0);
				checkBox29.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 27.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 27.0);
				checkBox28.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 26.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 26.0);
				checkBox27.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 25.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 25.0);
				checkBox26.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 24.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 24.0);
				checkBox25.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 23.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 23.0);
				checkBox24.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 22.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 22.0);
				checkBox23.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 21.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 21.0);
				checkBox22.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 20.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 20.0);
				checkBox21.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 19.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 19.0);
				checkBox20.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 18.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 18.0);
				checkBox19.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 17.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 17.0);
				checkBox18.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 16.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 16.0);
				checkBox17.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 15.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 15.0);
				checkBox16.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 14.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 14.0);
				checkBox15.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 13.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 13.0);
				checkBox14.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 12.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 12.0);
				checkBox13.Checked = true;
			}
			if (num / (uint)Math.Pow(2.0, 11.0) != 0)
			{
				num %= (uint)Math.Pow(2.0, 11.0);
				checkBox12.Checked = true;
			}
			if ((num & 0xFFFFFC00u) != 0)
			{
				num &= 0x3FF;
				checkBox11.Checked = true;
			}
			if ((num & 0xFFFFFE00u) != 0)
			{
				num &= 0x1FF;
				checkBox10.Checked = true;
			}
			if ((num & 0xFFFFFF00u) != 0)
			{
				num &= 0xFF;
				checkBox9.Checked = true;
			}
			if ((num & 0xFFFFFF80u) != 0)
			{
				num &= 0x7F;
				checkBox8.Checked = true;
			}
			if ((num & 0xFFFFFFC0u) != 0)
			{
				num &= 0x3F;
				checkBox7.Checked = true;
			}
			if ((num & 0xFFFFFFE0u) != 0)
			{
				num &= 0x1F;
				checkBox6.Checked = true;
			}
			if ((num & 0xFFFFFFF0u) != 0)
			{
				num &= 0xF;
				checkBox5.Checked = true;
			}
			if ((num & 0xFFFFFFF8u) != 0)
			{
				num &= 7;
				checkBox4.Checked = true;
			}
			if ((num & 0xFFFFFFFCu) != 0)
			{
				num &= 3;
				checkBox3.Checked = true;
			}
			if ((num & 0xFFFFFFFEu) != 0)
			{
				num &= 1;
				checkBox2.Checked = true;
			}
			if (num != 0)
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

	private void NPCFlagsWindow_Load(object sender, EventArgs e)
	{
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
