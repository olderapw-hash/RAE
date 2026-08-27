using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class ClassMaskWindow : Form
{
	private CommonStorage CStorage;

	protected bool lockCheckBox;

	private CheckBox checkBox_BM;

	private CheckBox checkBox_WIZ;

	private CheckBox checkBox_PSY;

	private CheckBox checkBox_VEN;

	private CheckBox checkBox_BAR;

	private CheckBox checkBox_AS;

	private CheckBox checkBox_AR;

	private CheckBox checkBox_CLE;

	private CheckBox checkBox_SE;

	private CheckBox checkBox_MY;

	private NumericUpDown numericUpDown_mask;

	public Label label1;

	private Button cmdok;

	private Label label2;

	private Button cmdCheckAll;

	private Button cmdUncheckAll;

	private CheckBox checkBox_new2;

	private CheckBox checkBox_new1;

	private CheckBox checkBox_new4;

	private CheckBox checkBox_new3;

	public Container components;

	public ClassMaskWindow(string mask, CommonStorage ref_CStorage)
	{
		try
		{
			CStorage = ref_CStorage;
			InitializeComponent();
			TextStorage.TEXTS.SetFormLanguage(this, null);
			decimal value = Convert.ToDecimal(mask);
			numericUpDown_mask.Value = value;
			lockCheckBox = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClassMaskWindow));
		this.checkBox_BM = new System.Windows.Forms.CheckBox();
		this.checkBox_WIZ = new System.Windows.Forms.CheckBox();
		this.checkBox_PSY = new System.Windows.Forms.CheckBox();
		this.checkBox_VEN = new System.Windows.Forms.CheckBox();
		this.checkBox_BAR = new System.Windows.Forms.CheckBox();
		this.checkBox_AS = new System.Windows.Forms.CheckBox();
		this.checkBox_AR = new System.Windows.Forms.CheckBox();
		this.checkBox_CLE = new System.Windows.Forms.CheckBox();
		this.checkBox_SE = new System.Windows.Forms.CheckBox();
		this.checkBox_MY = new System.Windows.Forms.CheckBox();
		this.numericUpDown_mask = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.cmdCheckAll = new System.Windows.Forms.Button();
		this.cmdUncheckAll = new System.Windows.Forms.Button();
		this.checkBox_new2 = new System.Windows.Forms.CheckBox();
		this.checkBox_new1 = new System.Windows.Forms.CheckBox();
		this.checkBox_new4 = new System.Windows.Forms.CheckBox();
		this.checkBox_new3 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).BeginInit();
		base.SuspendLayout();
		this.checkBox_BM.AutoSize = true;
		System.Drawing.Point location = new System.Drawing.Point(19, 11);
		this.checkBox_BM.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		this.checkBox_BM.Margin = margin;
		this.checkBox_BM.Name = "checkBox_BM";
		System.Drawing.Size size = new System.Drawing.Size(56, 21);
		this.checkBox_BM.Size = size;
		this.checkBox_BM.TabIndex = 0;
		this.checkBox_BM.Text = "Warrior";
		this.checkBox_BM.UseVisualStyleBackColor = true;
		this.checkBox_BM.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_WIZ.AutoSize = true;
		System.Drawing.Point location2 = new System.Drawing.Point(163, 11);
		this.checkBox_WIZ.Location = location2;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(4);
		this.checkBox_WIZ.Margin = margin2;
		this.checkBox_WIZ.Name = "checkBox_WIZ";
		System.Drawing.Size size2 = new System.Drawing.Size(51, 21);
		this.checkBox_WIZ.Size = size2;
		this.checkBox_WIZ.TabIndex = 1;
		this.checkBox_WIZ.Text = "Mage";
		this.checkBox_WIZ.UseVisualStyleBackColor = true;
		this.checkBox_WIZ.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_PSY.AutoSize = true;
		System.Drawing.Point location3 = new System.Drawing.Point(163, 101);
		this.checkBox_PSY.Location = location3;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(4);
		this.checkBox_PSY.Margin = margin3;
		this.checkBox_PSY.Name = "checkBox_PSY";
		System.Drawing.Size size3 = new System.Drawing.Size(70, 21);
		this.checkBox_PSY.Size = size3;
		this.checkBox_PSY.TabIndex = 2;
		this.checkBox_PSY.Text = "Shaman";
		this.checkBox_PSY.UseVisualStyleBackColor = true;
		this.checkBox_PSY.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_VEN.AutoSize = true;
		System.Drawing.Point location4 = new System.Drawing.Point(163, 41);
		this.checkBox_VEN.Location = location4;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(4);
		this.checkBox_VEN.Margin = margin4;
		this.checkBox_VEN.Name = "checkBox_VEN";
		System.Drawing.Size size4 = new System.Drawing.Size(64, 21);
		this.checkBox_VEN.Size = size4;
		this.checkBox_VEN.TabIndex = 3;
		this.checkBox_VEN.Text = "Druid";
		this.checkBox_VEN.UseVisualStyleBackColor = true;
		this.checkBox_VEN.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_BAR.AutoSize = true;
		System.Drawing.Point location5 = new System.Drawing.Point(19, 41);
		this.checkBox_BAR.Location = location5;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(4);
		this.checkBox_BAR.Margin = margin5;
		this.checkBox_BAR.Name = "checkBox_BAR";
		System.Drawing.Size size5 = new System.Drawing.Size(95, 21);
		this.checkBox_BAR.Size = size5;
		this.checkBox_BAR.TabIndex = 4;
		this.checkBox_BAR.Text = "Werewolf";
		this.checkBox_BAR.UseVisualStyleBackColor = true;
		this.checkBox_BAR.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_AS.AutoSize = true;
		System.Drawing.Point location6 = new System.Drawing.Point(19, 101);
		this.checkBox_AS.Location = location6;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(4);
		this.checkBox_AS.Margin = margin6;
		this.checkBox_AS.Name = "checkBox_AS";
		System.Drawing.Size size6 = new System.Drawing.Size(74, 21);
		this.checkBox_AS.Size = size6;
		this.checkBox_AS.TabIndex = 5;
		this.checkBox_AS.Text = "Assassin";
		this.checkBox_AS.UseVisualStyleBackColor = true;
		this.checkBox_AS.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_AR.AutoSize = true;
		System.Drawing.Point location7 = new System.Drawing.Point(19, 71);
		this.checkBox_AR.Location = location7;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(4);
		this.checkBox_AR.Margin = margin7;
		this.checkBox_AR.Name = "checkBox_AR";
		System.Drawing.Size size7 = new System.Drawing.Size(69, 21);
		this.checkBox_AR.Size = size7;
		this.checkBox_AR.TabIndex = 6;
		this.checkBox_AR.Text = "Archer";
		this.checkBox_AR.UseVisualStyleBackColor = true;
		this.checkBox_AR.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_CLE.AutoSize = true;
		System.Drawing.Point location8 = new System.Drawing.Point(163, 71);
		this.checkBox_CLE.Location = location8;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(4);
		this.checkBox_CLE.Margin = margin8;
		this.checkBox_CLE.Name = "checkBox_CLE";
		System.Drawing.Size size8 = new System.Drawing.Size(60, 21);
		this.checkBox_CLE.Size = size8;
		this.checkBox_CLE.TabIndex = 7;
		this.checkBox_CLE.Text = "Priest";
		this.checkBox_CLE.UseVisualStyleBackColor = true;
		this.checkBox_CLE.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_SE.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(19, 131);
		this.checkBox_SE.Location = location9;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(4);
		this.checkBox_SE.Margin = margin9;
		this.checkBox_SE.Name = "checkBox_SE";
		System.Drawing.Size size9 = new System.Drawing.Size(64, 21);
		this.checkBox_SE.Size = size9;
		this.checkBox_SE.TabIndex = 8;
		this.checkBox_SE.Text = "Guard";
		this.checkBox_SE.UseVisualStyleBackColor = true;
		this.checkBox_SE.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_MY.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(163, 131);
		this.checkBox_MY.Location = location10;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(4);
		this.checkBox_MY.Margin = margin10;
		this.checkBox_MY.Name = "checkBox_MY";
		System.Drawing.Size size10 = new System.Drawing.Size(70, 21);
		this.checkBox_MY.Size = size10;
		this.checkBox_MY.TabIndex = 9;
		this.checkBox_MY.Text = "Mystic";
		this.checkBox_MY.UseVisualStyleBackColor = true;
		this.checkBox_MY.CheckedChanged += new System.EventHandler(change_Bin);
		this.numericUpDown_mask.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.numericUpDown_mask.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location11 = new System.Drawing.Point(62, 219);
		this.numericUpDown_mask.Location = location11;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(4);
		this.numericUpDown_mask.Margin = margin11;
		decimal maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.numericUpDown_mask.Maximum = maximum;
		this.numericUpDown_mask.Name = "numericUpDown_mask";
		System.Drawing.Size size11 = new System.Drawing.Size(75, 22);
		this.numericUpDown_mask.Size = size11;
		this.numericUpDown_mask.TabIndex = 10;
		this.numericUpDown_mask.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_mask.ValueChanged += new System.EventHandler(change_Dec);
		this.cmdok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdok.AutoSize = true;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location12 = new System.Drawing.Point(7, 246);
		this.cmdok.Location = location12;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size12 = new System.Drawing.Size(287, 27);
		this.cmdok.Size = size12;
		this.cmdok.TabIndex = 11;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "OK [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location13 = new System.Drawing.Point(4, 219);
		this.label2.Location = location13;
		this.label2.Name = "label2";
		System.Drawing.Size size13 = new System.Drawing.Size(55, 20);
		this.label2.Size = size13;
		this.label2.TabIndex = 12;
		this.label2.Text = "Mask:";
		this.cmdCheckAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color blue = System.Drawing.Color.Blue;
		this.cmdCheckAll.ForeColor = blue;
		System.Drawing.Point location14 = new System.Drawing.Point(220, 219);
		this.cmdCheckAll.Location = location14;
		this.cmdCheckAll.Name = "cmdCheckAll";
		System.Drawing.Size size14 = new System.Drawing.Size(72, 22);
		this.cmdCheckAll.Size = size14;
		this.cmdCheckAll.TabIndex = 32;
		this.cmdCheckAll.Text = "all";
		this.cmdCheckAll.UseVisualStyleBackColor = true;
		this.cmdCheckAll.Click += new System.EventHandler(cmdCheckAll_Click);
		this.cmdUncheckAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdUncheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdUncheckAll.ForeColor = foreColor;
		System.Drawing.Point location15 = new System.Drawing.Point(144, 219);
		this.cmdUncheckAll.Location = location15;
		this.cmdUncheckAll.Name = "cmdUncheckAll";
		System.Drawing.Size size15 = new System.Drawing.Size(70, 22);
		this.cmdUncheckAll.Size = size15;
		this.cmdUncheckAll.TabIndex = 31;
		this.cmdUncheckAll.Text = "nothing";
		this.cmdUncheckAll.UseVisualStyleBackColor = true;
		this.cmdUncheckAll.Click += new System.EventHandler(cmdUncheckAll_Click);
		this.checkBox_new2.AutoSize = true;
		System.Drawing.Point location16 = new System.Drawing.Point(163, 160);
		this.checkBox_new2.Location = location16;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(4);
		this.checkBox_new2.Margin = margin12;
		this.checkBox_new2.Name = "checkBox_new2";
		System.Drawing.Size size16 = new System.Drawing.Size(59, 21);
		this.checkBox_new2.Size = size16;
		this.checkBox_new2.TabIndex = 34;
		this.checkBox_new2.Text = "Harvester";
		this.checkBox_new2.UseVisualStyleBackColor = true;
		this.checkBox_new2.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_new1.AutoSize = true;
		System.Drawing.Point location17 = new System.Drawing.Point(19, 160);
		this.checkBox_new1.Location = location17;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(4);
		this.checkBox_new1.Margin = margin13;
		this.checkBox_new1.Name = "checkBox_new1";
		System.Drawing.Size size17 = new System.Drawing.Size(78, 21);
		this.checkBox_new1.Size = size17;
		this.checkBox_new1.TabIndex = 33;
		this.checkBox_new1.Text = "Ghost";
		this.checkBox_new1.UseVisualStyleBackColor = true;
		this.checkBox_new1.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_new4.AutoSize = true;
		System.Drawing.Point location18 = new System.Drawing.Point(163, 189);
		this.checkBox_new4.Location = location18;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(4);
		this.checkBox_new4.Margin = margin14;
		this.checkBox_new4.Name = "checkBox_new4";
		System.Drawing.Size size18 = new System.Drawing.Size(117, 21);
		this.checkBox_new4.Size = size18;
		this.checkBox_new4.TabIndex = 36;
		this.checkBox_new4.Text = "Paladin [1.6.0]";
		this.checkBox_new4.UseVisualStyleBackColor = true;
		this.checkBox_new4.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBox_new3.AutoSize = true;
		System.Drawing.Point location19 = new System.Drawing.Point(19, 189);
		this.checkBox_new3.Location = location19;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(4);
		this.checkBox_new3.Margin = margin15;
		this.checkBox_new3.Name = "checkBox_new3";
		System.Drawing.Size size19 = new System.Drawing.Size(115, 21);
		this.checkBox_new3.Size = size19;
		this.checkBox_new3.TabIndex = 35;
		this.checkBox_new3.Text = "Shooter [1.6.0]";
		this.checkBox_new3.UseVisualStyleBackColor = true;
		this.checkBox_new3.CheckedChanged += new System.EventHandler(change_Bin);
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		System.Drawing.Size clientSize = new System.Drawing.Size(297, 276);
		base.ClientSize = clientSize;
		System.Windows.Forms.CheckBox value = this.checkBox_new4;
		base.Controls.Add(value);
		System.Windows.Forms.CheckBox value2 = this.checkBox_new3;
		base.Controls.Add(value2);
		System.Windows.Forms.CheckBox value3 = this.checkBox_new2;
		base.Controls.Add(value3);
		System.Windows.Forms.CheckBox value4 = this.checkBox_new1;
		base.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdCheckAll;
		base.Controls.Add(value5);
		System.Windows.Forms.Button value6 = this.cmdUncheckAll;
		base.Controls.Add(value6);
		System.Windows.Forms.Label value7 = this.label2;
		base.Controls.Add(value7);
		System.Windows.Forms.Button value8 = this.cmdok;
		base.Controls.Add(value8);
		System.Windows.Forms.NumericUpDown value9 = this.numericUpDown_mask;
		base.Controls.Add(value9);
		System.Windows.Forms.CheckBox value10 = this.checkBox_MY;
		base.Controls.Add(value10);
		System.Windows.Forms.CheckBox value11 = this.checkBox_SE;
		base.Controls.Add(value11);
		System.Windows.Forms.CheckBox value12 = this.checkBox_CLE;
		base.Controls.Add(value12);
		System.Windows.Forms.CheckBox value13 = this.checkBox_AR;
		base.Controls.Add(value13);
		System.Windows.Forms.CheckBox value14 = this.checkBox_AS;
		base.Controls.Add(value14);
		System.Windows.Forms.CheckBox value15 = this.checkBox_VEN;
		base.Controls.Add(value15);
		System.Windows.Forms.CheckBox value16 = this.checkBox_PSY;
		base.Controls.Add(value16);
		System.Windows.Forms.CheckBox value17 = this.checkBox_WIZ;
		base.Controls.Add(value17);
		System.Windows.Forms.CheckBox value18 = this.checkBox_BM;
		base.Controls.Add(value18);
		System.Windows.Forms.CheckBox value19 = this.checkBox_BAR;
		base.Controls.Add(value19);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(4);
		base.Margin = margin16;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ClassMaskWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Class selection";
		base.Load += new System.EventHandler(ClassMaskWindow_Load);
		base.LocationChanged += new System.EventHandler(ClassMaskWindow_LocationChanged);
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_mask).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void change_Dec(object sender, EventArgs e)
	{
		lockCheckBox = true;
		ushort num = (ushort)Convert.ToInt16(numericUpDown_mask.Value);
		if ((ushort)(num & 0xE000) != 0)
		{
			num %= 8192;
			checkBox_new4.Checked = true;
		}
		else
		{
			checkBox_new4.Checked = false;
		}
		if ((ushort)(num & 0xF000) != 0)
		{
			num %= 4096;
			checkBox_new3.Checked = true;
		}
		else
		{
			checkBox_new3.Checked = false;
		}
		if ((ushort)(num & 0xF800) != 0)
		{
			num %= 2048;
			checkBox_new2.Checked = true;
		}
		else
		{
			checkBox_new2.Checked = false;
		}
		if ((ushort)(num & 0xFC00) != 0)
		{
			num %= 1024;
			checkBox_new1.Checked = true;
		}
		else
		{
			checkBox_new1.Checked = false;
		}
		if ((ushort)(num & 0xFE00) != 0)
		{
			num %= 512;
			checkBox_MY.Checked = true;
		}
		else
		{
			checkBox_MY.Checked = false;
		}
		if ((ushort)(num & 0xFF00) != 0)
		{
			num %= 256;
			checkBox_SE.Checked = true;
		}
		else
		{
			checkBox_SE.Checked = false;
		}
		if ((ushort)(num & 0xFF80) != 0)
		{
			num %= 128;
			checkBox_CLE.Checked = true;
		}
		else
		{
			checkBox_CLE.Checked = false;
		}
		if ((ushort)(num & 0xFFC0) != 0)
		{
			num %= 64;
			checkBox_AR.Checked = true;
		}
		else
		{
			checkBox_AR.Checked = false;
		}
		if ((ushort)(num & 0xFFE0) != 0)
		{
			num %= 32;
			checkBox_AS.Checked = true;
		}
		else
		{
			checkBox_AS.Checked = false;
		}
		if ((ushort)(num & 0xFFF0) != 0)
		{
			num %= 16;
			checkBox_BAR.Checked = true;
		}
		else
		{
			checkBox_BAR.Checked = false;
		}
		if ((ushort)(num & 0xFFF8) != 0)
		{
			num %= 8;
			checkBox_VEN.Checked = true;
		}
		else
		{
			checkBox_VEN.Checked = false;
		}
		if ((ushort)(num & 0xFFFC) != 0)
		{
			num %= 4;
			checkBox_PSY.Checked = true;
		}
		else
		{
			checkBox_PSY.Checked = false;
		}
		if ((ushort)(num & 0xFFFE) != 0)
		{
			num %= 2;
			checkBox_WIZ.Checked = true;
		}
		else
		{
			checkBox_WIZ.Checked = false;
		}
		if (num != 0)
		{
			checkBox_BM.Checked = true;
		}
		else
		{
			checkBox_BM.Checked = false;
		}
		lockCheckBox = false;
	}

	private void change_Bin(object sender, EventArgs e)
	{
		if (!lockCheckBox)
		{
			ushort num = 0;
			num = (ushort)(checkBox_BM.Checked ? 1 : num);
			if (checkBox_WIZ.Checked)
			{
				num += 2;
			}
			if (checkBox_PSY.Checked)
			{
				num += 4;
			}
			if (checkBox_VEN.Checked)
			{
				num += 8;
			}
			if (checkBox_BAR.Checked)
			{
				num += 16;
			}
			if (checkBox_AS.Checked)
			{
				num += 32;
			}
			if (checkBox_AR.Checked)
			{
				num += 64;
			}
			if (checkBox_CLE.Checked)
			{
				num += 128;
			}
			if (checkBox_SE.Checked)
			{
				num += 256;
			}
			if (checkBox_MY.Checked)
			{
				num += 512;
			}
			if (checkBox_new1.Checked)
			{
				num += 1024;
			}
			if (checkBox_new2.Checked)
			{
				num += 2048;
			}
			if (checkBox_new3.Checked)
			{
				num += 4096;
			}
			if (checkBox_new4.Checked)
			{
				num += 8192;
			}
			decimal value = Convert.ToDecimal(num);
			numericUpDown_mask.Value = value;
		}
		GC.KeepAlive(this);
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (CStorage != null)
		{
			CommonStorage.sData = numericUpDown_mask.Value.ToString();
		}
		Close();
	}

	private void ClassMaskWindow_Load(object sender, EventArgs e)
	{
	}

	private void cmdCheckAll_Click(object sender, EventArgs e)
	{
		checkBox_BM.Checked = true;
		checkBox_BAR.Checked = true;
		checkBox_AR.Checked = true;
		checkBox_AS.Checked = true;
		checkBox_SE.Checked = true;
		checkBox_WIZ.Checked = true;
		checkBox_VEN.Checked = true;
		checkBox_CLE.Checked = true;
		checkBox_PSY.Checked = true;
		checkBox_MY.Checked = true;
		checkBox_new1.Checked = true;
		checkBox_new2.Checked = true;
		checkBox_new3.Checked = true;
		checkBox_new4.Checked = true;
		GC.KeepAlive(this);
	}

	private void cmdUncheckAll_Click(object sender, EventArgs e)
	{
		checkBox_BM.Checked = false;
		checkBox_BAR.Checked = false;
		checkBox_AR.Checked = false;
		checkBox_AS.Checked = false;
		checkBox_SE.Checked = false;
		checkBox_WIZ.Checked = false;
		checkBox_VEN.Checked = false;
		checkBox_CLE.Checked = false;
		checkBox_PSY.Checked = false;
		checkBox_MY.Checked = false;
		checkBox_new1.Checked = false;
		checkBox_new2.Checked = false;
		checkBox_new3.Checked = false;
		checkBox_new4.Checked = false;
		GC.KeepAlive(this);
	}

	private void ClassMaskWindow_LocationChanged(object sender, EventArgs e)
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
