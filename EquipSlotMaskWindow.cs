using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class EquipSlotMaskWindow : Form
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

	private CheckBox checkBox21;

	private CheckBox checkBox22;

	private CheckBox checkBox19;

	private CheckBox checkBox20;

	private CheckBox checkBox24;

	private CheckBox checkBox25;

	private CheckBox checkBox23;

	private CheckBox checkBox26;

	private CheckBox checkBox27;

	private CheckBox checkBox31;

	private CheckBox checkBox32;

	private CheckBox checkBox29;

	private CheckBox checkBox30;

	private CheckBox checkBox28;

	private CheckBox checkBox33;

	public IContainer components;

	public EquipSlotMaskWindow(string mask, CommonStorage ref_CStorage)
	{
		try
		{
			CStorage = ref_CStorage;
			InitializeComponent();
			if (CommonStorage.Texts.Lang.Prefix != "ru")
			{
				TextStorage.TEXTS.SetFormLanguage(this, null);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EquipSlotMaskWindow));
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
		this.checkBox21 = new System.Windows.Forms.CheckBox();
		this.checkBox22 = new System.Windows.Forms.CheckBox();
		this.checkBox19 = new System.Windows.Forms.CheckBox();
		this.checkBox20 = new System.Windows.Forms.CheckBox();
		this.checkBox24 = new System.Windows.Forms.CheckBox();
		this.checkBox25 = new System.Windows.Forms.CheckBox();
		this.checkBox23 = new System.Windows.Forms.CheckBox();
		this.checkBox26 = new System.Windows.Forms.CheckBox();
		this.checkBox27 = new System.Windows.Forms.CheckBox();
		this.checkBox31 = new System.Windows.Forms.CheckBox();
		this.checkBox32 = new System.Windows.Forms.CheckBox();
		this.checkBox29 = new System.Windows.Forms.CheckBox();
		this.checkBox30 = new System.Windows.Forms.CheckBox();
		this.checkBox28 = new System.Windows.Forms.CheckBox();
		this.checkBox33 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).BeginInit();
		base.SuspendLayout();
		this.numericUpDown_mask.BackColor = System.Drawing.Color.White;
		this.numericUpDown_mask.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.numericUpDown_mask.ForeColor = System.Drawing.Color.Black;
		this.numericUpDown_mask.Location = new System.Drawing.Point(91, 275);
		this.numericUpDown_mask.Margin = new System.Windows.Forms.Padding(4);
		this.numericUpDown_mask.Maximum = new decimal(new int[4] { -1, 0, 0, 0 });
		this.numericUpDown_mask.Name = "numericUpDown_mask";
		this.numericUpDown_mask.Size = new System.Drawing.Size(176, 22);
		this.numericUpDown_mask.TabIndex = 10;
		this.numericUpDown_mask.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_mask.ValueChanged += new System.EventHandler(change_Dec);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdok.Location = new System.Drawing.Point(6, 304);
		this.cmdok.Name = "cmdok";
		this.cmdok.Size = new System.Drawing.Size(195, 32);
		this.cmdok.TabIndex = 11;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "OK [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label2.Location = new System.Drawing.Point(12, 275);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(72, 20);
		this.label2.TabIndex = 12;
		this.label2.Text = "Mask:";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.checkBox7.AutoSize = true;
		this.checkBox7.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox7.ForeColor = System.Drawing.Color.Black;
		this.checkBox7.Location = new System.Drawing.Point(15, 151);
		this.checkBox7.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox7.Name = "checkBox7";
		this.checkBox7.Size = new System.Drawing.Size(71, 21);
		this.checkBox7.TabIndex = 19;
		this.checkBox7.Text = "Bridges";
		this.checkBox7.UseVisualStyleBackColor = true;
		this.checkBox7.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox14.AutoSize = true;
		this.checkBox14.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox14.ForeColor = System.Drawing.Color.Black;
		this.checkBox14.Location = new System.Drawing.Point(120, 59);
		this.checkBox14.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox14.Name = "checkBox14";
		this.checkBox14.Size = new System.Drawing.Size(79, 21);
		this.checkBox14.TabIndex = 27;
		this.checkBox14.Text = "Style cap";
		this.checkBox14.UseVisualStyleBackColor = true;
		this.checkBox14.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox12.AutoSize = true;
		this.checkBox12.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox12.ForeColor = System.Drawing.Color.Black;
		this.checkBox12.Location = new System.Drawing.Point(120, 13);
		this.checkBox12.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox12.Name = "checkBox12";
		this.checkBox12.Size = new System.Drawing.Size(96, 21);
		this.checkBox12.TabIndex = 25;
		this.checkBox12.Text = "Ammunition";
		this.checkBox12.UseVisualStyleBackColor = true;
		this.checkBox12.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox13.AutoSize = true;
		this.checkBox13.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox13.ForeColor = System.Drawing.Color.Black;
		this.checkBox13.Location = new System.Drawing.Point(120, 36);
		this.checkBox13.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox13.Name = "checkBox13";
		this.checkBox13.Size = new System.Drawing.Size(58, 21);
		this.checkBox13.TabIndex = 26;
		this.checkBox13.Text = "Flight";
		this.checkBox13.UseVisualStyleBackColor = true;
		this.checkBox13.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox10.AutoSize = true;
		this.checkBox10.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox10.ForeColor = System.Drawing.Color.Black;
		this.checkBox10.Location = new System.Drawing.Point(15, 219);
		this.checkBox10.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox10.Name = "checkBox10";
		this.checkBox10.Size = new System.Drawing.Size(64, 21);
		this.checkBox10.TabIndex = 23;
		this.checkBox10.Text = "Ring 1";
		this.checkBox10.UseVisualStyleBackColor = true;
		this.checkBox10.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox11.AutoSize = true;
		this.checkBox11.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox11.ForeColor = System.Drawing.Color.Black;
		this.checkBox11.Location = new System.Drawing.Point(15, 242);
		this.checkBox11.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox11.Name = "checkBox11";
		this.checkBox11.Size = new System.Drawing.Size(64, 21);
		this.checkBox11.TabIndex = 24;
		this.checkBox11.Text = "Ring 2";
		this.checkBox11.UseVisualStyleBackColor = true;
		this.checkBox11.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox8.AutoSize = true;
		this.checkBox8.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox8.ForeColor = System.Drawing.Color.Black;
		this.checkBox8.Location = new System.Drawing.Point(15, 174);
		this.checkBox8.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox8.Name = "checkBox8";
		this.checkBox8.Size = new System.Drawing.Size(60, 21);
		this.checkBox8.TabIndex = 21;
		this.checkBox8.Text = "Boots";
		this.checkBox8.UseVisualStyleBackColor = true;
		this.checkBox8.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox9.AutoSize = true;
		this.checkBox9.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox9.ForeColor = System.Drawing.Color.Black;
		this.checkBox9.Location = new System.Drawing.Point(15, 198);
		this.checkBox9.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox9.Name = "checkBox9";
		this.checkBox9.Size = new System.Drawing.Size(79, 21);
		this.checkBox9.TabIndex = 22;
		this.checkBox9.Text = "Bracelets";
		this.checkBox9.UseVisualStyleBackColor = true;
		this.checkBox9.CheckedChanged += new System.EventHandler(change_Bin);
		this.cmdUncheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdUncheckAll.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdUncheckAll.Location = new System.Drawing.Point(274, 274);
		this.cmdUncheckAll.Name = "cmdUncheckAll";
		this.cmdUncheckAll.Size = new System.Drawing.Size(55, 22);
		this.cmdUncheckAll.TabIndex = 29;
		this.cmdUncheckAll.Text = "nothing";
		this.cmdUncheckAll.UseVisualStyleBackColor = true;
		this.cmdUncheckAll.Click += new System.EventHandler(cmdUncheckAll_Click);
		this.cmdCheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCheckAll.ForeColor = System.Drawing.Color.Blue;
		this.cmdCheckAll.Location = new System.Drawing.Point(335, 274);
		this.cmdCheckAll.Name = "cmdCheckAll";
		this.cmdCheckAll.Size = new System.Drawing.Size(55, 22);
		this.cmdCheckAll.TabIndex = 30;
		this.cmdCheckAll.Text = "all (?)";
		this.cmdCheckAll.UseVisualStyleBackColor = true;
		this.cmdCheckAll.Click += new System.EventHandler(cmdCheckAll_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdcancel.Location = new System.Drawing.Point(207, 304);
		this.cmdcancel.Name = "cmdcancel";
		this.cmdcancel.Size = new System.Drawing.Size(183, 32);
		this.cmdcancel.TabIndex = 31;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.checkBox5.AutoSize = true;
		this.checkBox5.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox5.ForeColor = System.Drawing.Color.Black;
		this.checkBox5.Location = new System.Drawing.Point(15, 105);
		this.checkBox5.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox5.Name = "checkBox5";
		this.checkBox5.Size = new System.Drawing.Size(60, 21);
		this.checkBox5.TabIndex = 36;
		this.checkBox5.Text = "Torso";
		this.checkBox5.UseVisualStyleBackColor = true;
		this.checkBox5.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox6.AutoSize = true;
		this.checkBox6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox6.ForeColor = System.Drawing.Color.Black;
		this.checkBox6.Location = new System.Drawing.Point(15, 128);
		this.checkBox6.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox6.Name = "checkBox6";
		this.checkBox6.Size = new System.Drawing.Size(65, 21);
		this.checkBox6.TabIndex = 37;
		this.checkBox6.Text = "Charm";
		this.checkBox6.UseVisualStyleBackColor = true;
		this.checkBox6.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox3.AutoSize = true;
		this.checkBox3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox3.ForeColor = System.Drawing.Color.Black;
		this.checkBox3.Location = new System.Drawing.Point(15, 59);
		this.checkBox3.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox3.Name = "checkBox3";
		this.checkBox3.Size = new System.Drawing.Size(79, 21);
		this.checkBox3.TabIndex = 34;
		this.checkBox3.Text = "Necklace";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox4.AutoSize = true;
		this.checkBox4.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox4.ForeColor = System.Drawing.Color.Black;
		this.checkBox4.Location = new System.Drawing.Point(15, 82);
		this.checkBox4.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox4.Name = "checkBox4";
		this.checkBox4.Size = new System.Drawing.Size(60, 21);
		this.checkBox4.TabIndex = 35;
		this.checkBox4.Text = "Dress";
		this.checkBox4.UseVisualStyleBackColor = true;
		this.checkBox4.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox1.AutoSize = true;
		this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox1.ForeColor = System.Drawing.Color.Black;
		this.checkBox1.Location = new System.Drawing.Point(15, 13);
		this.checkBox1.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(75, 21);
		this.checkBox1.TabIndex = 32;
		this.checkBox1.Text = "Weapon";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox2.AutoSize = true;
		this.checkBox2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox2.ForeColor = System.Drawing.Color.Black;
		this.checkBox2.Location = new System.Drawing.Point(15, 36);
		this.checkBox2.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(57, 21);
		this.checkBox2.TabIndex = 33;
		this.checkBox2.Text = "Helm";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox15.AutoSize = true;
		this.checkBox15.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox15.ForeColor = System.Drawing.Color.Black;
		this.checkBox15.Location = new System.Drawing.Point(120, 82);
		this.checkBox15.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox15.Name = "checkBox15";
		this.checkBox15.Size = new System.Drawing.Size(90, 21);
		this.checkBox15.TabIndex = 38;
		this.checkBox15.Text = "Style pants";
		this.checkBox15.UseVisualStyleBackColor = true;
		this.checkBox15.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox16.AutoSize = true;
		this.checkBox16.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox16.ForeColor = System.Drawing.Color.Black;
		this.checkBox16.Location = new System.Drawing.Point(120, 105);
		this.checkBox16.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox16.Name = "checkBox16";
		this.checkBox16.Size = new System.Drawing.Size(92, 21);
		this.checkBox16.TabIndex = 39;
		this.checkBox16.Text = "Style shoes";
		this.checkBox16.UseVisualStyleBackColor = true;
		this.checkBox16.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox17.AutoSize = true;
		this.checkBox17.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox17.ForeColor = System.Drawing.Color.Black;
		this.checkBox17.Location = new System.Drawing.Point(120, 128);
		this.checkBox17.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox17.Name = "checkBox17";
		this.checkBox17.Size = new System.Drawing.Size(96, 21);
		this.checkBox17.TabIndex = 40;
		this.checkBox17.Text = "Style gloves";
		this.checkBox17.UseVisualStyleBackColor = true;
		this.checkBox17.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox18.AutoSize = true;
		this.checkBox18.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox18.ForeColor = System.Drawing.Color.Black;
		this.checkBox18.Location = new System.Drawing.Point(120, 151);
		this.checkBox18.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox18.Name = "checkBox18";
		this.checkBox18.Size = new System.Drawing.Size(66, 21);
		this.checkBox18.TabIndex = 41;
		this.checkBox18.Text = "Bangle";
		this.checkBox18.UseVisualStyleBackColor = true;
		this.checkBox18.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox21.AutoSize = true;
		this.checkBox21.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox21.ForeColor = System.Drawing.Color.Black;
		this.checkBox21.Location = new System.Drawing.Point(120, 220);
		this.checkBox21.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox21.Name = "checkBox21";
		this.checkBox21.Size = new System.Drawing.Size(70, 21);
		this.checkBox21.TabIndex = 44;
		this.checkBox21.Text = "Hirk HP";
		this.checkBox21.UseVisualStyleBackColor = true;
		this.checkBox21.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox22.AutoSize = true;
		this.checkBox22.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox22.ForeColor = System.Drawing.Color.Black;
		this.checkBox22.Location = new System.Drawing.Point(120, 243);
		this.checkBox22.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox22.Name = "checkBox22";
		this.checkBox22.Size = new System.Drawing.Size(73, 21);
		this.checkBox22.TabIndex = 45;
		this.checkBox22.Text = "Hirk MP";
		this.checkBox22.UseVisualStyleBackColor = true;
		this.checkBox22.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox19.AutoSize = true;
		this.checkBox19.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox19.ForeColor = System.Drawing.Color.Black;
		this.checkBox19.Location = new System.Drawing.Point(120, 174);
		this.checkBox19.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox19.Name = "checkBox19";
		this.checkBox19.Size = new System.Drawing.Size(56, 21);
		this.checkBox19.TabIndex = 42;
		this.checkBox19.Text = "Book";
		this.checkBox19.UseVisualStyleBackColor = true;
		this.checkBox19.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox20.AutoSize = true;
		this.checkBox20.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox20.ForeColor = System.Drawing.Color.Black;
		this.checkBox20.Location = new System.Drawing.Point(120, 197);
		this.checkBox20.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox20.Name = "checkBox20";
		this.checkBox20.Size = new System.Drawing.Size(64, 21);
		this.checkBox20.TabIndex = 43;
		this.checkBox20.Text = "Smiles";
		this.checkBox20.UseVisualStyleBackColor = true;
		this.checkBox20.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox24.AutoSize = true;
		this.checkBox24.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox24.Location = new System.Drawing.Point(252, 36);
		this.checkBox24.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox24.Name = "checkBox24";
		this.checkBox24.Size = new System.Drawing.Size(60, 21);
		this.checkBox24.TabIndex = 47;
		this.checkBox24.Text = "Genie";
		this.checkBox24.UseVisualStyleBackColor = true;
		this.checkBox24.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox25.AutoSize = true;
		this.checkBox25.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox25.Location = new System.Drawing.Point(252, 59);
		this.checkBox25.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox25.Name = "checkBox25";
		this.checkBox25.Size = new System.Drawing.Size(93, 21);
		this.checkBox25.TabIndex = 48;
		this.checkBox25.Text = "Trade shop";
		this.checkBox25.UseVisualStyleBackColor = true;
		this.checkBox25.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox23.AutoSize = true;
		this.checkBox23.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox23.Location = new System.Drawing.Point(252, 13);
		this.checkBox23.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox23.Name = "checkBox23";
		this.checkBox23.Size = new System.Drawing.Size(128, 21);
		this.checkBox23.TabIndex = 46;
		this.checkBox23.Text = "Quotes collection";
		this.checkBox23.UseVisualStyleBackColor = true;
		this.checkBox23.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox26.AutoSize = true;
		this.checkBox26.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox26.Location = new System.Drawing.Point(252, 82);
		this.checkBox26.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox26.Name = "checkBox26";
		this.checkBox26.Size = new System.Drawing.Size(79, 21);
		this.checkBox26.TabIndex = 49;
		this.checkBox26.Text = "Style cap";
		this.checkBox26.UseVisualStyleBackColor = true;
		this.checkBox26.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox27.AutoSize = true;
		this.checkBox27.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox27.Location = new System.Drawing.Point(252, 105);
		this.checkBox27.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox27.Name = "checkBox27";
		this.checkBox27.Size = new System.Drawing.Size(131, 21);
		this.checkBox27.TabIndex = 50;
		this.checkBox27.Text = "Alliance certificate";
		this.checkBox27.UseVisualStyleBackColor = true;
		this.checkBox27.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox31.AutoSize = true;
		this.checkBox31.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox31.Location = new System.Drawing.Point(252, 197);
		this.checkBox31.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox31.Name = "checkBox31";
		this.checkBox31.Size = new System.Drawing.Size(97, 21);
		this.checkBox31.TabIndex = 54;
		this.checkBox31.Text = "Unknown 30";
		this.checkBox31.UseVisualStyleBackColor = true;
		this.checkBox31.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox32.AutoSize = true;
		this.checkBox32.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox32.Location = new System.Drawing.Point(252, 220);
		this.checkBox32.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox32.Name = "checkBox32";
		this.checkBox32.Size = new System.Drawing.Size(97, 21);
		this.checkBox32.TabIndex = 55;
		this.checkBox32.Text = "Unknown 31";
		this.checkBox32.UseVisualStyleBackColor = true;
		this.checkBox32.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox29.AutoSize = true;
		this.checkBox29.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox29.Location = new System.Drawing.Point(252, 151);
		this.checkBox29.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox29.Name = "checkBox29";
		this.checkBox29.Size = new System.Drawing.Size(122, 21);
		this.checkBox29.TabIndex = 52;
		this.checkBox29.Text = "Warrior's print 2";
		this.checkBox29.UseVisualStyleBackColor = true;
		this.checkBox29.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox30.AutoSize = true;
		this.checkBox30.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox30.Location = new System.Drawing.Point(252, 174);
		this.checkBox30.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox30.Name = "checkBox30";
		this.checkBox30.Size = new System.Drawing.Size(74, 21);
		this.checkBox30.TabIndex = 53;
		this.checkBox30.Text = "Style fur";
		this.checkBox30.UseVisualStyleBackColor = true;
		this.checkBox30.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox28.AutoSize = true;
		this.checkBox28.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox28.Location = new System.Drawing.Point(252, 128);
		this.checkBox28.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox28.Name = "checkBox28";
		this.checkBox28.Size = new System.Drawing.Size(122, 21);
		this.checkBox28.TabIndex = 51;
		this.checkBox28.Text = "Warrior's print 1";
		this.checkBox28.UseVisualStyleBackColor = true;
		this.checkBox28.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox33.AutoSize = true;
		this.checkBox33.Enabled = false;
		this.checkBox33.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, 204);
		this.checkBox33.Location = new System.Drawing.Point(252, 245);
		this.checkBox33.Margin = new System.Windows.Forms.Padding(4);
		this.checkBox33.Name = "checkBox33";
		this.checkBox33.Size = new System.Drawing.Size(44, 21);
		this.checkBox33.TabIndex = 56;
		this.checkBox33.Text = "No";
		this.checkBox33.UseVisualStyleBackColor = true;
		this.checkBox33.CheckedChanged += new System.EventHandler(change_Bin);
		base.AcceptButton = this.cmdok;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.CancelButton = this.cmdcancel;
		base.ClientSize = new System.Drawing.Size(397, 343);
		base.Controls.Add(this.checkBox33);
		base.Controls.Add(this.checkBox31);
		base.Controls.Add(this.checkBox32);
		base.Controls.Add(this.checkBox29);
		base.Controls.Add(this.checkBox30);
		base.Controls.Add(this.checkBox28);
		base.Controls.Add(this.checkBox26);
		base.Controls.Add(this.checkBox27);
		base.Controls.Add(this.checkBox24);
		base.Controls.Add(this.checkBox25);
		base.Controls.Add(this.checkBox23);
		base.Controls.Add(this.checkBox21);
		base.Controls.Add(this.checkBox22);
		base.Controls.Add(this.checkBox19);
		base.Controls.Add(this.checkBox20);
		base.Controls.Add(this.checkBox17);
		base.Controls.Add(this.checkBox18);
		base.Controls.Add(this.checkBox15);
		base.Controls.Add(this.checkBox16);
		base.Controls.Add(this.checkBox5);
		base.Controls.Add(this.checkBox6);
		base.Controls.Add(this.checkBox3);
		base.Controls.Add(this.checkBox4);
		base.Controls.Add(this.checkBox1);
		base.Controls.Add(this.checkBox2);
		base.Controls.Add(this.cmdcancel);
		base.Controls.Add(this.cmdCheckAll);
		base.Controls.Add(this.cmdUncheckAll);
		base.Controls.Add(this.checkBox14);
		base.Controls.Add(this.checkBox12);
		base.Controls.Add(this.checkBox13);
		base.Controls.Add(this.checkBox10);
		base.Controls.Add(this.checkBox11);
		base.Controls.Add(this.checkBox8);
		base.Controls.Add(this.checkBox9);
		base.Controls.Add(this.checkBox7);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.cmdok);
		base.Controls.Add(this.numericUpDown_mask);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "EquipSlotMaskWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Choose slot mask [Esc — Cancel]";
		base.Load += new System.EventHandler(EquipSlotMaskWindow_Load);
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

	private void EquipSlotMaskWindow_Load(object sender, EventArgs e)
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
