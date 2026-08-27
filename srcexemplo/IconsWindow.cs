using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class IconsWindow : Form
{
	public ICONS Icons;

	public CommonStorage CStorage;

	public int HIconsCount;

	public bool Sorted;

	public Point mousemove_prevpos;

	public int VIconsCount;

	public bool IsShopFWorJD;

	public bool IsShopPW;

	public PATH_DATA PathData;

	private PanelEx panel1;

	private GroupBox grp;

	private PictureBox picIcons;

	private PictureBox hbottom;

	private PictureBox htop;

	private PictureBox hright;

	private PictureBox hleft;

	private PictureBox pictureBox4;

	private PictureBox pictureBox3;

	private PictureBox pictureBox2;

	private Button cmdCancel;

	private Button cmdOK;

	private PictureBox highlighter;

	private ToolTip toolTip;

	private Timer timer1;

	public eListCollection eLC;

	public string CurrentIconName;

	private IContainer components;

	public bool IsScrollChanged;

	public IconsWindow(CommonStorage CStorage, ICONS Icons)
	{
		try
		{
			InitializeComponent();
			Sorted = false;
			VIconsCount = 20;
			this.CStorage = CStorage;
			this.Icons = Icons;
			IsShopFWorJD = false;
			IsShopPW = false;
			TextStorage.TEXTS.SetFormLanguage(this, null);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	public void RefreshSizes()
	{
		panel1.scroll_step = (short)Icons.icon_height;
		highlighter.Width = Icons.icon_width;
		hleft.Height = Icons.icon_height;
		htop.Width = Icons.icon_width;
		hright.Height = Icons.icon_height;
		hbottom.Width = Icons.icon_width;
		GC.KeepAlive(this);
	}

	public void IconsLoaded()
	{
		ICONS icons = Icons;
		if (icons.MainImage != null)
		{
			int vIconsCount = ((icons.icon_height >= 48) ? 16 : 20);
			VIconsCount = vIconsCount;
			HIconsCount = icons.icons_per_line;
			picIcons.Image = icons.MainImage;
			Size size = picIcons.Image.Size;
			grp.Size = size;
			int num = Icons.icon_height * VIconsCount + SystemInformation.HorizontalScrollBarHeight + 1;
			int num2 = Icons.icon_width * VIconsCount;
			Size clientSize = new Size(num2 + SystemInformation.VerticalScrollBarWidth + 1, num);
			base.ClientSize = clientSize;
			RefreshSizes();
			base.FormBorderStyle = FormBorderStyle.Sizable;
			base.MaximizeBox = true;
		}
	}

	public void SortedIconsLoaded(int HIconsCount)
	{
		ICONS icons = Icons;
		if (icons.SortedImage != null)
		{
			this.HIconsCount = HIconsCount;
			picIcons.Image = icons.SortedImage;
			Size size = picIcons.Image.Size;
			grp.Size = size;
			ICONS icons2 = Icons;
			int num = icons2.icon_height * VIconsCount + 1;
			int num2 = icons2.icon_width * HIconsCount;
			Size clientSize = new Size(num2 + SystemInformation.VerticalScrollBarWidth + 1, num);
			base.ClientSize = clientSize;
			Sorted = true;
			RefreshSizes();
			base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
			base.MaximizeBox = false;
		}
	}

	public void SetVIconsCount(int NewCount)
	{
		if (VIconsCount != NewCount)
		{
			VIconsCount = NewCount;
			if (Sorted)
			{
				ICONS icons = Icons;
				int num = icons.icon_height * NewCount + 1;
				int num2 = icons.icon_width * HIconsCount;
				Size clientSize = new Size(num2 + SystemInformation.VerticalScrollBarWidth + 1, num);
				base.ClientSize = clientSize;
			}
			else
			{
				int num3 = Icons.icon_height * NewCount + SystemInformation.HorizontalScrollBarHeight + 1;
				int num4 = Icons.icon_width * VIconsCount;
				Size clientSize2 = new Size(num4 + SystemInformation.VerticalScrollBarWidth + 1, num3);
				base.ClientSize = clientSize2;
			}
			GC.KeepAlive(this);
		}
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private Image GetResourceImageSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Image;
		}
		catch
		{
			return null;
		}
	}

	private Icon GetResourceIconSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Icon;
		}
		catch
		{
			return null;
		}
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IconsWindow));
		this.panel1 = new RSGlobal.PanelEx();
		this.grp = new System.Windows.Forms.GroupBox();
		this.highlighter = new System.Windows.Forms.PictureBox();
		this.pictureBox4 = new System.Windows.Forms.PictureBox();
		this.pictureBox3 = new System.Windows.Forms.PictureBox();
		this.htop = new System.Windows.Forms.PictureBox();
		this.pictureBox2 = new System.Windows.Forms.PictureBox();
		this.hright = new System.Windows.Forms.PictureBox();
		this.hleft = new System.Windows.Forms.PictureBox();
		this.hbottom = new System.Windows.Forms.PictureBox();
		this.picIcons = new System.Windows.Forms.PictureBox();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.cmdOK = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.timer1 = new System.Windows.Forms.Timer(this.components);
		this.panel1.SuspendLayout();
		this.grp.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.highlighter).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.htop).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.hright).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.hleft).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.hbottom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.picIcons).BeginInit();
		base.SuspendLayout();
		this.panel1.AutoScroll = true;
		System.Windows.Forms.GroupBox value = this.grp;
		this.panel1.Controls.Add(value);
		this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		this.panel1.Location = location;
		this.panel1.Name = "panel1";
		System.Drawing.Size size = new System.Drawing.Size(786, 641);
		this.panel1.Size = size;
		this.panel1.TabIndex = 0;
		System.Windows.Forms.PictureBox value2 = this.highlighter;
		this.grp.Controls.Add(value2);
		System.Windows.Forms.PictureBox value3 = this.pictureBox4;
		this.grp.Controls.Add(value3);
		System.Windows.Forms.PictureBox value4 = this.pictureBox3;
		this.grp.Controls.Add(value4);
		System.Windows.Forms.PictureBox value5 = this.htop;
		this.grp.Controls.Add(value5);
		System.Windows.Forms.PictureBox value6 = this.pictureBox2;
		this.grp.Controls.Add(value6);
		System.Windows.Forms.PictureBox value7 = this.hright;
		this.grp.Controls.Add(value7);
		System.Windows.Forms.PictureBox value8 = this.hleft;
		this.grp.Controls.Add(value8);
		System.Windows.Forms.PictureBox value9 = this.hbottom;
		this.grp.Controls.Add(value9);
		System.Windows.Forms.PictureBox value10 = this.picIcons;
		this.grp.Controls.Add(value10);
		System.Windows.Forms.Button value11 = this.cmdCancel;
		this.grp.Controls.Add(value11);
		System.Windows.Forms.Button value12 = this.cmdOK;
		this.grp.Controls.Add(value12);
		this.grp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Drawing.Point location2 = new System.Drawing.Point(0, 0);
		this.grp.Location = location2;
		this.grp.Name = "grp";
		System.Drawing.Size size2 = new System.Drawing.Size(678, 532);
		this.grp.Size = size2;
		this.grp.TabIndex = 5;
		this.grp.TabStop = false;
		this.highlighter.Image = GetResourceImageSafe(resources, "highlighter.Image");
		System.Drawing.Point location3 = new System.Drawing.Point(422, 410);
		this.highlighter.Location = location3;
		this.highlighter.Name = "highlighter";
		System.Drawing.Size size3 = new System.Drawing.Size(32, 3);
		this.highlighter.Size = size3;
		this.highlighter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.highlighter.TabIndex = 14;
		this.highlighter.TabStop = false;
		this.toolTip.SetToolTip(this.highlighter, "Current icon");
		System.Drawing.Color transparent = System.Drawing.Color.Transparent;
		this.pictureBox4.BackColor = transparent;
		this.pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
		this.pictureBox4.Image = GetResourceImageSafe(resources, "pictureBox4.Image");
		System.Drawing.Point location4 = new System.Drawing.Point(534, 328);
		this.pictureBox4.Location = location4;
		this.pictureBox4.Name = "pictureBox4";
		System.Drawing.Size size4 = new System.Drawing.Size(32, 2);
		this.pictureBox4.Size = size4;
		this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox4.TabIndex = 11;
		this.pictureBox4.TabStop = false;
		this.pictureBox4.Visible = false;
		System.Drawing.Color transparent2 = System.Drawing.Color.Transparent;
		this.pictureBox3.BackColor = transparent2;
		this.pictureBox3.Cursor = System.Windows.Forms.Cursors.Hand;
		this.pictureBox3.Image = GetResourceImageSafe(resources, "pictureBox3.Image");
		System.Drawing.Point location5 = new System.Drawing.Point(564, 328);
		this.pictureBox3.Location = location5;
		this.pictureBox3.Name = "pictureBox3";
		System.Drawing.Size size5 = new System.Drawing.Size(2, 32);
		this.pictureBox3.Size = size5;
		this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox3.TabIndex = 10;
		this.pictureBox3.TabStop = false;
		this.pictureBox3.Visible = false;
		System.Drawing.Color transparent3 = System.Drawing.Color.Transparent;
		this.htop.BackColor = transparent3;
		this.htop.Cursor = System.Windows.Forms.Cursors.Hand;
		this.htop.Image = GetResourceImageSafe(resources, "htop.Image");
		System.Drawing.Point location6 = new System.Drawing.Point(534, 328);
		this.htop.Location = location6;
		this.htop.Name = "htop";
		System.Drawing.Size size6 = new System.Drawing.Size(32, 2);
		this.htop.Size = size6;
		this.htop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.htop.TabIndex = 11;
		this.htop.TabStop = false;
		this.htop.Visible = false;
		System.Drawing.Color transparent4 = System.Drawing.Color.Transparent;
		this.pictureBox2.BackColor = transparent4;
		this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
		this.pictureBox2.Image = GetResourceImageSafe(resources, "pictureBox2.Image");
		System.Drawing.Point location7 = new System.Drawing.Point(534, 328);
		this.pictureBox2.Location = location7;
		this.pictureBox2.Name = "pictureBox2";
		System.Drawing.Size size7 = new System.Drawing.Size(2, 32);
		this.pictureBox2.Size = size7;
		this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pictureBox2.TabIndex = 9;
		this.pictureBox2.TabStop = false;
		this.pictureBox2.Visible = false;
		System.Drawing.Color transparent5 = System.Drawing.Color.Transparent;
		this.hright.BackColor = transparent5;
		this.hright.Cursor = System.Windows.Forms.Cursors.Hand;
		this.hright.Image = GetResourceImageSafe(resources, "hright.Image");
		if (this.hright.Image == null)
		{
			this.hright.Image = new Bitmap(2, 2);
		}
		System.Drawing.Point location8 = new System.Drawing.Point(564, 328);
		this.hright.Location = location8;
		this.hright.Name = "hright";
		System.Drawing.Size size8 = new System.Drawing.Size(2, 32);
		this.hright.Size = size8;
		this.hright.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.hright.TabIndex = 10;
		this.hright.TabStop = false;
		this.hright.Visible = false;
		System.Drawing.Color transparent6 = System.Drawing.Color.Transparent;
		this.hleft.BackColor = transparent6;
		this.hleft.Cursor = System.Windows.Forms.Cursors.Hand;
		this.hleft.Image = GetResourceImageSafe(resources, "hleft.Image");
		System.Drawing.Point location9 = new System.Drawing.Point(534, 328);
		this.hleft.Location = location9;
		this.hleft.Name = "hleft";
		System.Drawing.Size size9 = new System.Drawing.Size(2, 32);
		this.hleft.Size = size9;
		this.hleft.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.hleft.TabIndex = 9;
		this.hleft.TabStop = false;
		this.hleft.Visible = false;
		System.Drawing.Color transparent7 = System.Drawing.Color.Transparent;
		this.hbottom.BackColor = transparent7;
		this.hbottom.Cursor = System.Windows.Forms.Cursors.Hand;
		this.hbottom.Image = GetResourceImageSafe(resources, "hbottom.Image");
		if (this.hbottom.Image == null)
		{
			this.hbottom.Image = new Bitmap(2, 2);
		}
		System.Drawing.Point location10 = new System.Drawing.Point(534, 358);
		this.hbottom.Location = location10;
		this.hbottom.Name = "hbottom";
		System.Drawing.Size size10 = new System.Drawing.Size(32, 2);
		this.hbottom.Size = size10;
		this.hbottom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.hbottom.TabIndex = 8;
		this.hbottom.TabStop = false;
		this.hbottom.Visible = false;
		this.picIcons.Cursor = System.Windows.Forms.Cursors.Hand;
		System.Drawing.Point location11 = new System.Drawing.Point(0, 0);
		this.picIcons.Location = location11;
		this.picIcons.Name = "picIcons";
		System.Drawing.Size size11 = new System.Drawing.Size(357, 233);
		this.picIcons.Size = size11;
		this.picIcons.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
		this.picIcons.TabIndex = 7;
		this.picIcons.TabStop = false;
		this.picIcons.MouseClick += new System.Windows.Forms.MouseEventHandler(picIcons_MouseClick);
		this.picIcons.MouseDown += new System.Windows.Forms.MouseEventHandler(picIcons_MouseDown);
		this.picIcons.MouseHover += new System.EventHandler(picIcons_MouseHover);
		this.picIcons.MouseMove += new System.Windows.Forms.MouseEventHandler(picIcons_MouseMove);
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = GetResourceImageSafe(resources, "cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location12 = new System.Drawing.Point(-271, -28);
		this.cmdCancel.Location = location12;
		this.cmdCancel.Name = "cmdCancel";
		System.Drawing.Size size12 = new System.Drawing.Size(285, 38);
		this.cmdCancel.Size = size12;
		this.cmdCancel.TabIndex = 13;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOK.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOK.Image = GetResourceImageSafe(resources, "cmdOK.Image");
		this.cmdOK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location13 = new System.Drawing.Point(-563, -28);
		this.cmdOK.Location = location13;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdOK.Margin = margin;
		this.cmdOK.Name = "cmdOK";
		System.Drawing.Size size13 = new System.Drawing.Size(287, 38);
		this.cmdOK.Size = size13;
		this.cmdOK.TabIndex = 12;
		this.cmdOK.Text = "OK";
		this.cmdOK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOK.UseVisualStyleBackColor = true;
		this.cmdOK.Click += new System.EventHandler(cmdOK_Click);
		this.toolTip.AutoPopDelay = 10000;
		this.toolTip.InitialDelay = 100;
		this.toolTip.ReshowDelay = 100;
		this.timer1.Interval = 30;
		this.timer1.Tick += new System.EventHandler(timer1_Tick);
		base.AcceptButton = this.cmdOK;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.BackColor = backColor;
		base.CancelButton = this.cmdCancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(786, 641);
		base.ClientSize = clientSize;
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = GetResourceIconSafe(resources, "$Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "IconsWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Choose icon... [Esc — Cancel]";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(IconsWindow_FormClosing);
		base.Shown += new System.EventHandler(IconsWindow_Shown);
		this.panel1.ResumeLayout(false);
		this.grp.ResumeLayout(false);
		this.grp.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.highlighter).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.htop).EndInit();
		((System.ComponentModel.ISupportInitialize)this.pictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.hright).EndInit();
		((System.ComponentModel.ISupportInitialize)this.hleft).EndInit();
		((System.ComponentModel.ISupportInitialize)this.hbottom).EndInit();
		((System.ComponentModel.ISupportInitialize)this.picIcons).EndInit();
		base.ResumeLayout(false);
	}

	private void picIcons_MouseClick(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			Point location = e.Location;
			RefreshHighliter(e.Location.X, location.Y);
			DoSelect();
		}
	}

	private void picIcons_MouseMove(object sender, MouseEventArgs e)
	{
		if (!RAE.RSGlobal.antirecurse_picIcons_MouseMove && !IsScrollChanged)
		{
			RAE.RSGlobal.antirecurse_picIcons_MouseMove = true;
			Point location = e.Location;
			mousemove_prevpos = location;
			Point location2 = e.Location;
			RefreshHighliter(e.Location.X, int16_to_int(location2.Y));
			RAE.RSGlobal.antirecurse_picIcons_MouseMove = false;
			GC.KeepAlive(this);
		}
		else
		{
			Point location3 = e.Location;
			mousemove_prevpos = location3;
			GC.KeepAlive(this);
		}
	}

	private void IconsWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		Hide();
		if (!Sorted)
		{
			panel1.VerticalScroll.Value = 0;
			panel1.HorizontalScroll.Value = 0;
		}
		e.Cancel = true;
		GC.KeepAlive(this);
	}

	private void IconsWindow_Shown(object sender, EventArgs e)
	{
		panel1.Focus();
		RefreshCurrentIconPos();
		timer1.Enabled = true;
		GC.KeepAlive(this);
	}

	private void RefreshHighliter(int real_x, int real_y)
	{
		ICONS icons = Icons;
		int icon_width = icons.icon_width;
		int num = real_x / icon_width * icon_width + 1;
		int icon_height = icons.icon_height;
		int intv = real_y / icon_height * icon_height + 1;
		intv = int_to_int16(intv);
		if (htop.Left != num || htop.Top != intv)
		{
			htop.Left = num;
			htop.Top = intv;
			hleft.Left = num;
			hleft.Top = intv;
			hbottom.Left = num;
			int num2 = intv - hbottom.Image.Height;
			hbottom.Top = Icons.icon_height + num2;
			int num3 = num - hright.Image.Width;
			hright.Left = Icons.icon_width + num3;
			hright.Top = intv;
			RefreshToolTip();
		}
		if (!htop.Visible)
		{
			htop.Visible = true;
			hleft.Visible = true;
			hbottom.Visible = true;
			hright.Visible = true;
		}
		GC.KeepAlive(this);
	}

	private void cmdOK_Click(object sender, EventArgs e)
	{
		DoSelect();
	}

	private void DoSelect()
	{
		if (Icons.icon_height >= 60)
		{
			if (IsShopFWorJD)
			{
				PictureBox pictureBox = htop;
				PictureBox pictureBox2 = htop;
				int hIconsCount = HIconsCount;
				string iconName = Icons.GetIconName(hIconsCount, pictureBox2.Left, pictureBox.Top);
				CommonStorage.iData = (int)PathData.GetPathID(iconName, bContains: false);
			}
			else
			{
				PictureBox pictureBox3 = htop;
				PictureBox pictureBox4 = htop;
				int hIconsCount2 = HIconsCount;
				CommonStorage.sData = Icons.GetIconName(hIconsCount2, pictureBox4.Left, pictureBox3.Top);
			}
		}
		else
		{
			PictureBox pictureBox5 = htop;
			PictureBox pictureBox6 = htop;
			int hIconsCount3 = HIconsCount;
			CommonStorage.sData = eLC.GetIconValue(hIconsCount3, pictureBox6.Left, pictureBox5.Top);
		}
		Hide();
		if (!Sorted)
		{
			panel1.VerticalScroll.Value = 0;
			panel1.HorizontalScroll.Value = 0;
		}
		GC.KeepAlive(this);
	}

	private void timer1_Tick(object sender, EventArgs e)
	{
		RefreshCurrentIconPos();
		timer1.Enabled = false;
		GC.KeepAlive(this);
	}

	private void RefreshCurrentIconPos()
	{
		Point iconCoords = Icons.GetIconCoords(CurrentIconName, HIconsCount);
		highlighter.Left = iconCoords.X;
		int top = Icons.icon_height - 3 + iconCoords.Y;
		highlighter.Top = top;
		if (highlighter.Top > 61 || highlighter.Left > 31)
		{
			int num = panel1.Width / 2 - panel1.Width;
			int num2 = iconCoords.X + num;
			if (!Sorted && num2 > 0 && num2 < panel1.HorizontalScroll.Maximum)
			{
				panel1.HorizontalScroll.Value = num2;
			}
			int num3 = panel1.Height / 2 - panel1.Height;
			int num4 = Icons.icon_height + num3;
			int num5 = iconCoords.Y + num4;
			if (num5 > 0 && num5 < panel1.VerticalScroll.Maximum)
			{
				panel1.VerticalScroll.Value = num5;
			}
		}
		GC.KeepAlive(this);
	}

	private int int16_to_int(int int16v)
	{
		if (int16v < 0)
		{
			int16v = 32767 - int16v;
		}
		return int16v;
	}

	private int int_to_int16(int intv)
	{
		if (intv > 65535)
		{
			CommonStorage.AParams.ExperimentalIcons = true;
			throw new InvalidOperationException("Too many icons: int_to_int16: intv > UInt16::MaxValue. Please restart the program.");
		}
		if (intv > 32767)
		{
			intv -= 65534;
		}
		GC.KeepAlive(this);
		return intv;
	}

	private void RefreshToolTip()
	{
		if (IsShopFWorJD || IsShopPW)
		{
			return;
		}
		int num = int16_to_int(htop.Top);
		if (htop.Left != RAE.RSGlobal.prevx_refreshtooltip || num != RAE.RSGlobal.prevy_refreshtooltip)
		{
			RAE.RSGlobal.antirecurse_refreshtooltip = false;
			RAE.RSGlobal.prevx_refreshtooltip = htop.Left;
			RAE.RSGlobal.prevy_refreshtooltip = num;
			string text = null;
			int hIconsCount = HIconsCount;
			string iconName = Icons.GetIconName(hIconsCount, htop.Left, num);
			int num2 = 0;
			int num3 = 0;
			eListCollection eListCollection2 = eLC;
			eList[] lists = eListCollection2.Lists;
			if (0 < (nint)lists.LongLength)
			{
				do
				{
					if (lists[num3].IconFieldIndex >= 1)
					{
						int num4 = 0;
						if (0 < eListCollection2.GetItemsCount(num3))
						{
							do
							{
								if (!RAE.RSGlobal.antirecurse_refreshtooltip)
								{
									if (eLC.GetIconNameStrict(num3, num4) == iconName)
									{
										num2++;
										if (num2 <= 3)
										{
											string text2 = eLC.GetParsedItemName(num3, num4, bRealAddonName: true);
											if (text2 == "")
											{
												text2 = eLC.GetItemID(num3, num4);
											}
											text = string.Concat(text, "; " + text2);
										}
									}
									Application.DoEvents();
									num4++;
									continue;
								}
								GC.KeepAlive(this);
								return;
							}
							while (num4 < eLC.GetItemsCount(num3));
						}
					}
					num3++;
					eListCollection2 = eLC;
					lists = eListCollection2.Lists;
				}
				while (num3 < (nint)lists.LongLength);
			}
			if (text != null)
			{
				text = text.Substring(2);
			}
			toolTip.ToolTipTitle = text;
			object[] vars = new object[3]
			{
				Icons.GetIconIndexInFile(iconName),
				iconName,
				num2
			};
			string caption = TextStorage.TEXTS._GetText(109, 0, vars);
			toolTip.SetToolTip(picIcons, caption);
			RAE.RSGlobal.antirecurse_refreshtooltip = true;
		}
		GC.KeepAlive(this);
	}

	private void picIcons_MouseHover(object sender, EventArgs e)
	{
	}

	private void picIcons_MouseDown(object sender, MouseEventArgs e)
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
