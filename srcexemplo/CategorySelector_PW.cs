using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class CategorySelector_PW : Form
{
	public CommonStorage CStorage;

	public GSHOP GShop;

	public int FocusedCatDeep;

	public int Cat1;

	public int Cat2;

	private TextBox txtCatName;

	private ToolTip toolTip;

	private GroupBox groupBox1;

	private ContextMenuStrip contextMenuStrip_Categories;

	private ToolStripMenuItem mnuChangeName;

	private ToolStripMenuItem mnuDelete;

	private ToolStripSeparator csep1;

	private ToolStripMenuItem mnuAdd;

	private Button cmdOk;

	private ListBox lstCat1;

	private ListBox lstCat2;

	private IContainer components;

	private static bool DontRefresh;

	public CategorySelector_PW(CommonStorage CStorage, GSHOP GShop, int Cat1, int Cat2)
	{
		try
		{
			InitializeComponent();
			TextStorage.TEXTS.SetFormLanguage(this, null);
			this.CStorage = CStorage;
			this.Cat1 = Cat1;
			this.Cat2 = Cat2;
			this.GShop = GShop;
			string[] array = new string[8];
			if (GShop != null)
			{
				int num = 0;
				do
				{
					array[num] = GShop.Categories[num].name;
					num++;
				}
				while (num < 8);
				ListBox.ObjectCollection items = lstCat1.Items;
				object[] items2 = array;
				items.AddRange(items2);
				if (Cat1 < 0)
				{
					Cat1 = 0;
				}
				else if (Cat1 <= -1)
				{
					goto IL_00f0;
				}
				lstCat1.SelectedIndex = Cat1;
				if (Cat2 > -1 && Cat2 < lstCat2.Items.Count)
				{
					lstCat2.SelectedIndex = Cat2;
				}
			}
			goto IL_00f0;
			IL_00f0:
			_ = Cursor;
			Point position = Cursor.Position;
			int num2 = base.Width / 2;
			base.Left = position.X - num2;
			_ = Cursor;
			Point position2 = Cursor.Position;
			int num3 = base.Height / 2;
			base.Top = position2.Y - num3;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategorySelector_PW));
		this.cmdOk = new System.Windows.Forms.Button();
		this.lstCat1 = new System.Windows.Forms.ListBox();
		this.contextMenuStrip_Categories = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuChangeName = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
		this.csep1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAdd = new System.Windows.Forms.ToolStripMenuItem();
		this.lstCat2 = new System.Windows.Forms.ListBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.txtCatName = new System.Windows.Forms.TextBox();
		this.contextMenuStrip_Categories.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.cmdOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(3, 200);
		this.cmdOk.Location = location;
		this.cmdOk.Name = "cmdOk";
		System.Drawing.Size size = new System.Drawing.Size(334, 23);
		this.cmdOk.Size = size;
		this.cmdOk.TabIndex = 109;
		this.cmdOk.Text = "OK";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = true;
		this.cmdOk.Click += new System.EventHandler(cmdOk_Click);
		this.lstCat1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCat1.ContextMenuStrip = this.contextMenuStrip_Categories;
		this.lstCat1.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lstCat1.FormattingEnabled = true;
		this.lstCat1.ItemHeight = 20;
		System.Drawing.Point location2 = new System.Drawing.Point(5, 13);
		this.lstCat1.Location = location2;
		this.lstCat1.Name = "lstCat1";
		System.Drawing.Size size2 = new System.Drawing.Size(159, 184);
		this.lstCat1.Size = size2;
		this.lstCat1.TabIndex = 110;
		this.lstCat1.SelectedIndexChanged += new System.EventHandler(lstCat1_SelectedIndexChanged);
		this.lstCat1.DoubleClick += new System.EventHandler(lstCat1_DoubleClick);
		this.lstCat1.MouseDown += new System.Windows.Forms.MouseEventHandler(lstCat1_MouseDown);
		this.lstCat1.MouseUp += new System.Windows.Forms.MouseEventHandler(lstCat1_MouseUp);
		this.contextMenuStrip_Categories.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Windows.Forms.ToolStripItem[] toolStripItems = new System.Windows.Forms.ToolStripItem[4] { this.mnuChangeName, this.mnuDelete, this.csep1, this.mnuAdd };
		this.contextMenuStrip_Categories.Items.AddRange(toolStripItems);
		this.contextMenuStrip_Categories.Name = "contextMenuStrip_Items";
		System.Drawing.Size size3 = new System.Drawing.Size(167, 76);
		this.contextMenuStrip_Categories.Size = size3;
		this.contextMenuStrip_Categories.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip_Categories_Opening);
		this.mnuChangeName.Image = (System.Drawing.Image)resources.GetObject("mnuChangeName.Image");
		this.mnuChangeName.Name = "mnuChangeName";
		System.Drawing.Size size4 = new System.Drawing.Size(166, 22);
		this.mnuChangeName.Size = size4;
		this.mnuChangeName.Text = "Change name";
		this.mnuChangeName.Click += new System.EventHandler(mnuChangeName_Click);
		System.Drawing.Color red = System.Drawing.Color.Red;
		this.mnuDelete.ForeColor = red;
		this.mnuDelete.Image = (System.Drawing.Image)resources.GetObject("mnuDelete.Image");
		this.mnuDelete.Name = "mnuDelete";
		System.Drawing.Size size5 = new System.Drawing.Size(166, 22);
		this.mnuDelete.Size = size5;
		this.mnuDelete.Text = "Delete";
		this.mnuDelete.Click += new System.EventHandler(mnuDelete_Click);
		this.csep1.Name = "csep1";
		System.Drawing.Size size6 = new System.Drawing.Size(163, 6);
		this.csep1.Size = size6;
		this.mnuAdd.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.mnuAdd.Image = (System.Drawing.Image)resources.GetObject("mnuAdd.Image");
		this.mnuAdd.Name = "mnuAdd";
		System.Drawing.Size size7 = new System.Drawing.Size(166, 22);
		this.mnuAdd.Size = size7;
		this.mnuAdd.Text = "Add";
		this.mnuAdd.Click += new System.EventHandler(mnuAdd_Click);
		this.lstCat2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lstCat2.ContextMenuStrip = this.contextMenuStrip_Categories;
		this.lstCat2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lstCat2.FormattingEnabled = true;
		this.lstCat2.ItemHeight = 20;
		System.Drawing.Point location3 = new System.Drawing.Point(170, 13);
		this.lstCat2.Location = location3;
		this.lstCat2.Name = "lstCat2";
		System.Drawing.Size size8 = new System.Drawing.Size(159, 184);
		this.lstCat2.Size = size8;
		this.lstCat2.TabIndex = 111;
		this.lstCat2.SelectedIndexChanged += new System.EventHandler(lstCat2_SelectedIndexChanged);
		this.lstCat2.DoubleClick += new System.EventHandler(lstCat2_DoubleClick);
		this.lstCat2.MouseDown += new System.Windows.Forms.MouseEventHandler(lstCat2_MouseDown);
		this.lstCat2.MouseUp += new System.Windows.Forms.MouseEventHandler(lstCat2_MouseUp);
		System.Windows.Forms.TextBox value = this.txtCatName;
		this.groupBox1.Controls.Add(value);
		System.Windows.Forms.ListBox value2 = this.lstCat1;
		this.groupBox1.Controls.Add(value2);
		System.Windows.Forms.ListBox value3 = this.lstCat2;
		this.groupBox1.Controls.Add(value3);
		System.Drawing.Point location4 = new System.Drawing.Point(3, -4);
		this.groupBox1.Location = location4;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size9 = new System.Drawing.Size(335, 202);
		this.groupBox1.Size = size9;
		this.groupBox1.TabIndex = 114;
		this.groupBox1.TabStop = false;
		System.Drawing.Point location5 = new System.Drawing.Point(155, 122);
		this.txtCatName.Location = location5;
		this.txtCatName.MaxLength = 10;
		this.txtCatName.Name = "txtCatName";
		System.Drawing.Size size10 = new System.Drawing.Size(124, 22);
		this.txtCatName.Size = size10;
		this.txtCatName.TabIndex = 0;
		this.txtCatName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCatName.Visible = false;
		this.txtCatName.KeyUp += new System.Windows.Forms.KeyEventHandler(txtCatName_KeyUp);
		this.txtCatName.Leave += new System.EventHandler(txtCatName_Leave);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 16f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		System.Drawing.Size clientSize = new System.Drawing.Size(341, 227);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value4 = this.cmdOk;
		base.Controls.Add(value4);
		System.Windows.Forms.GroupBox value5 = this.groupBox1;
		base.Controls.Add(value5);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "CategorySelector_PW";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Category selector";
		this.contextMenuStrip_Categories.ResumeLayout(false);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void lstCat1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!DontRefresh)
		{
			int num = (Cat1 = lstCat1.SelectedIndex);
			string[] subCats = GShop.Categories[num].SubCats;
			lstCat2.Items.Clear();
			if ((nint)subCats.LongLength > 0)
			{
				ListBox.ObjectCollection items = lstCat2.Items;
				object[] items2 = subCats;
				items.AddRange(items2);
				lstCat2.SelectedIndex = 0;
			}
			else
			{
				Cat2 = -1;
			}
		}
	}

	private void lstCat2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!DontRefresh)
		{
			Cat2 = lstCat2.SelectedIndex;
			GC.KeepAlive(this);
		}
	}

	private void cmdOk_Click(object sender, EventArgs e)
	{
		int cat = Cat1;
		if (cat > -1)
		{
			int cat2 = Cat2;
			if (cat2 > -1)
			{
				CommonStorage.iarr1 = RAE.RSGlobal.iarr(cat, cat2);
				base.DialogResult = DialogResult.OK;
				Close();
				goto IL_0051;
			}
		}
		TextStorage.TEXTS.ShowErrorMessage(245);
		goto IL_0051;
		IL_0051:
		GC.KeepAlive(this);
	}

	private void mnuDelete_Click(object sender, EventArgs e)
	{
		GShop.DeleteSubCat((uint)Cat1, (uint)Cat2);
		lstCat1_SelectedIndexChanged(null, null);
	}

	private void mnuAdd_Click(object sender, EventArgs e)
	{
		string text = TextStorage.TEXTS._GetText(231, 0, null);
		Category category = GShop.Categories[Cat1];
		if ((nint)category.SubCats.LongLength < 8)
		{
			global::RSGlobal.RSGlobal.AddElementToArray(ref category.SubCats, text);
			lstCat2.Items.Add(text);
			Category category2 = GShop.Categories[Cat1];
			category2.SubCatsCount = (uint)category2.SubCats.Length;
			lstCat2.SelectedIndex = (int)(GShop.Categories[Cat1].SubCatsCount - 1);
		}
		else
		{
			TextStorage.TEXTS.ShowMessage(232, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		}
		GC.KeepAlive(this);
	}

	private void mnuChangeName_Click(object sender, EventArgs e)
	{
		ChangeCatName();
	}

	private void contextMenuStrip_Categories_Opening(object sender, CancelEventArgs e)
	{
		byte b = (((FocusedCatDeep = (lstCat1.Focused ? 1 : 2)) == 2) ? ((byte)1) : ((byte)0));
		csep1.Visible = b != 0;
		byte b2 = ((FocusedCatDeep == 2) ? ((byte)1) : ((byte)0));
		mnuAdd.Visible = b2 != 0;
		byte b3 = ((FocusedCatDeep == 2) ? ((byte)1) : ((byte)0));
		mnuDelete.Visible = b3 != 0;
		GC.KeepAlive(this);
	}

	private void lstCat2_MouseUp(object sender, MouseEventArgs e)
	{
		FocusedCatDeep = 2;
	}

	private void lstCat1_MouseUp(object sender, MouseEventArgs e)
	{
		FocusedCatDeep = 1;
	}

	private void txtCatName_Leave(object sender, EventArgs e)
	{
		txtCatName.Visible = false;
		DontRefresh = true;
		if (FocusedCatDeep == 1)
		{
			string name = txtCatName.Text;
			GShop.Categories[Cat1].name = name;
			TextBox textBox = txtCatName;
			int cat = Cat1;
			lstCat1.Items[cat] = textBox.Text;
		}
		else
		{
			int cat2 = Cat2;
			GShop.Categories[Cat1].SubCats[cat2] = txtCatName.Text;
			TextBox textBox2 = txtCatName;
			int cat3 = Cat2;
			lstCat2.Items[cat3] = textBox2.Text;
		}
		DontRefresh = false;
		GC.KeepAlive(this);
	}

	private void lstCat1_DoubleClick(object sender, EventArgs e)
	{
		ChangeCatName();
	}

	private void lstCat2_DoubleClick(object sender, EventArgs e)
	{
		cmdOk_Click(null, null);
	}

	private void ChangeCatName()
	{
		_ = Cursor;
		Point position = Cursor.Position;
		int left = -20 - base.Left + position.X;
		txtCatName.Left = left;
		_ = Cursor;
		Point position2 = Cursor.Position;
		int top = -5 - base.Top - SystemInformation.CaptionHeight + position2.Y;
		txtCatName.Top = top;
		if (FocusedCatDeep == 1)
		{
			txtCatName.Text = GShop.Categories[Cat1].name;
		}
		else
		{
			txtCatName.Text = GShop.Categories[Cat1].SubCats[Cat2];
		}
		txtCatName.Visible = true;
		txtCatName.Focus();
		txtCatName.SelectAll();
		GC.KeepAlive(this);
	}

	private void txtCatName_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCatName_Leave(null, null);
		}
	}

	private void lstCat1_MouseDown(object sender, MouseEventArgs e)
	{
		lstCat1.Focus();
		GC.KeepAlive(this);
	}

	private void lstCat2_MouseDown(object sender, MouseEventArgs e)
	{
		lstCat2.Focus();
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
