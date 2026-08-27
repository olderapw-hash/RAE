using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class FoodMaskWindow : Form
{
	private CommonStorage CStorage;

	protected bool lockCheckBox;

	private NumericUpDown numericUpDown_mask;

	public Label label1;

	private Button cmdok;

	private Label label2;

	private Button cmdUncheckAll;

	private ToolTip toolTip;

	private Button cmdCheckAll;

	private Button cmdcancel;

	private CheckBox checkBox5;

	private CheckBox checkBox3;

	private CheckBox checkBox4;

	private CheckBox checkBox1;

	private CheckBox checkBox2;

	private IContainer components;

	public FoodMaskWindow(string mask, CommonStorage ref_CStorage)
	{
		try
		{
			CStorage = ref_CStorage;
			InitializeComponent();
			TextStorage.TEXTS.SetFormLanguage(this, null);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FoodMaskWindow));
		this.numericUpDown_mask = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.cmdUncheckAll = new System.Windows.Forms.Button();
		this.cmdCheckAll = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdcancel = new System.Windows.Forms.Button();
		this.checkBox5 = new System.Windows.Forms.CheckBox();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.checkBox4 = new System.Windows.Forms.CheckBox();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).BeginInit();
		base.SuspendLayout();
		System.Drawing.Color white = System.Drawing.Color.White;
		this.numericUpDown_mask.BackColor = white;
		this.numericUpDown_mask.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black = System.Drawing.Color.Black;
		this.numericUpDown_mask.ForeColor = black;
		System.Drawing.Point location = new System.Drawing.Point(70, 74);
		this.numericUpDown_mask.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		this.numericUpDown_mask.Margin = margin;
		decimal maximum = new decimal(new int[4] { 31, 0, 0, 0 });
		this.numericUpDown_mask.Maximum = maximum;
		this.numericUpDown_mask.Name = "numericUpDown_mask";
		System.Drawing.Size size = new System.Drawing.Size(57, 22);
		this.numericUpDown_mask.Size = size;
		this.numericUpDown_mask.TabIndex = 10;
		this.numericUpDown_mask.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_mask.ValueChanged += new System.EventHandler(change_Dec);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(7, 103);
		this.cmdok.Location = location2;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size2 = new System.Drawing.Size(120, 32);
		this.cmdok.Size = size2;
		this.cmdok.TabIndex = 11;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "OK [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(5, 74);
		this.label2.Location = location3;
		this.label2.Name = "label2";
		System.Drawing.Size size3 = new System.Drawing.Size(58, 20);
		this.label2.Size = size3;
		this.label2.TabIndex = 12;
		this.label2.Text = "Mask:";
		this.cmdUncheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdUncheckAll.ForeColor = foreColor;
		System.Drawing.Point location4 = new System.Drawing.Point(141, 74);
		this.cmdUncheckAll.Location = location4;
		this.cmdUncheckAll.Name = "cmdUncheckAll";
		System.Drawing.Size size4 = new System.Drawing.Size(55, 22);
		this.cmdUncheckAll.Size = size4;
		this.cmdUncheckAll.TabIndex = 29;
		this.cmdUncheckAll.Text = "nothing";
		this.toolTip.SetToolTip(this.cmdUncheckAll, "Uncheck all...");
		this.cmdUncheckAll.UseVisualStyleBackColor = true;
		this.cmdUncheckAll.Click += new System.EventHandler(cmdUncheckAll_Click);
		this.cmdCheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color blue = System.Drawing.Color.Blue;
		this.cmdCheckAll.ForeColor = blue;
		System.Drawing.Point location5 = new System.Drawing.Point(200, 74);
		this.cmdCheckAll.Location = location5;
		this.cmdCheckAll.Name = "cmdCheckAll";
		System.Drawing.Size size5 = new System.Drawing.Size(55, 22);
		this.cmdCheckAll.Size = size5;
		this.cmdCheckAll.TabIndex = 30;
		this.cmdCheckAll.Text = "all";
		this.toolTip.SetToolTip(this.cmdCheckAll, "Check all...");
		this.cmdCheckAll.UseVisualStyleBackColor = true;
		this.cmdCheckAll.Click += new System.EventHandler(cmdCheckAll_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location6 = new System.Drawing.Point(135, 103);
		this.cmdcancel.Location = location6;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size6 = new System.Drawing.Size(120, 32);
		this.cmdcancel.Size = size6;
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
		System.Drawing.Point location7 = new System.Drawing.Point(155, 43);
		this.checkBox5.Location = location7;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(4);
		this.checkBox5.Margin = margin2;
		this.checkBox5.Name = "checkBox5";
		System.Drawing.Size size7 = new System.Drawing.Size(100, 21);
		this.checkBox5.Size = size7;
		this.checkBox5.TabIndex = 36;
		this.checkBox5.Text = "Water/oil";
		this.checkBox5.UseVisualStyleBackColor = true;
		this.checkBox5.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox3.AutoSize = true;
		this.checkBox3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black3 = System.Drawing.Color.Black;
		this.checkBox3.ForeColor = black3;
		System.Drawing.Point location8 = new System.Drawing.Point(155, 13);
		this.checkBox3.Location = location8;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(4);
		this.checkBox3.Margin = margin3;
		this.checkBox3.Name = "checkBox3";
		System.Drawing.Size size8 = new System.Drawing.Size(84, 21);
		this.checkBox3.Size = size8;
		this.checkBox3.TabIndex = 34;
		this.checkBox3.Text = "Mushroom";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox4.AutoSize = true;
		this.checkBox4.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black4 = System.Drawing.Color.Black;
		this.checkBox4.ForeColor = black4;
		System.Drawing.Point location9 = new System.Drawing.Point(13, 43);
		this.checkBox4.Location = location9;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(4);
		this.checkBox4.Margin = margin4;
		this.checkBox4.Name = "checkBox4";
		System.Drawing.Size size9 = new System.Drawing.Size(123, 21);
		this.checkBox4.Size = size9;
		this.checkBox4.TabIndex = 35;
		this.checkBox4.Text = "Fruits/vegetables";
		this.checkBox4.UseVisualStyleBackColor = true;
		this.checkBox4.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox1.AutoSize = true;
		this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black5 = System.Drawing.Color.Black;
		this.checkBox1.ForeColor = black5;
		System.Drawing.Point location10 = new System.Drawing.Point(13, 13);
		this.checkBox1.Location = location10;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(4);
		this.checkBox1.Margin = margin5;
		this.checkBox1.Name = "checkBox1";
		System.Drawing.Size size10 = new System.Drawing.Size(63, 21);
		this.checkBox1.Size = size10;
		this.checkBox1.TabIndex = 32;
		this.checkBox1.Text = "Grass";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox2.AutoSize = true;
		this.checkBox2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black6 = System.Drawing.Color.Black;
		this.checkBox2.ForeColor = black6;
		System.Drawing.Point location11 = new System.Drawing.Point(86, 13);
		this.checkBox2.Location = location11;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(4);
		this.checkBox2.Margin = margin6;
		this.checkBox2.Name = "checkBox2";
		System.Drawing.Size size11 = new System.Drawing.Size(59, 21);
		this.checkBox2.Size = size11;
		this.checkBox2.TabIndex = 33;
		this.checkBox2.Text = "Meat";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(change_Bin);
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(8f, 17f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(261, 141);
		base.ClientSize = clientSize;
		System.Windows.Forms.CheckBox value = this.checkBox5;
		base.Controls.Add(value);
		System.Windows.Forms.CheckBox value2 = this.checkBox3;
		base.Controls.Add(value2);
		System.Windows.Forms.CheckBox value3 = this.checkBox4;
		base.Controls.Add(value3);
		System.Windows.Forms.CheckBox value4 = this.checkBox1;
		base.Controls.Add(value4);
		System.Windows.Forms.CheckBox value5 = this.checkBox2;
		base.Controls.Add(value5);
		System.Windows.Forms.Button value6 = this.cmdcancel;
		base.Controls.Add(value6);
		System.Windows.Forms.Button value7 = this.cmdCheckAll;
		base.Controls.Add(value7);
		System.Windows.Forms.Button value8 = this.cmdUncheckAll;
		base.Controls.Add(value8);
		System.Windows.Forms.Label value9 = this.label2;
		base.Controls.Add(value9);
		System.Windows.Forms.Button value10 = this.cmdok;
		base.Controls.Add(value10);
		System.Windows.Forms.NumericUpDown value11 = this.numericUpDown_mask;
		base.Controls.Add(value11);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(4);
		base.Margin = margin7;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FoodMaskWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Choose food type";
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
		if (!lockCheckBox)
		{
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
			decimal value = Convert.ToDecimal(num);
			numericUpDown_mask.Value = value;
			lockCheckBox = false;
		}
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
		GC.KeepAlive(this);
	}

	private void cmdUncheckAll_Click(object sender, EventArgs e)
	{
		checkBox1.Checked = false;
		checkBox2.Checked = false;
		checkBox3.Checked = false;
		checkBox4.Checked = false;
		checkBox5.Checked = false;
		GC.KeepAlive(this);
	}

	private void change_Dec(object sender, EventArgs e)
	{
		if (!lockCheckBox)
		{
			lockCheckBox = true;
			int num = (int)numericUpDown_mask.Value;
			cmdUncheckAll_Click(null, null);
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
