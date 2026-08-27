using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class CategorySelector_FW : Form
{
	public int FocusedCatDeep;

	public int[] IDs;

	public ShopDirLua Categories;

	public ITEM_CATEGORY_POS CatPos;

	public ITEM_CATEGORY_POS NewCatPos;

	public SHOP_CATEGORY_FW Cat1;

	public SHOP_CATEGORY_FW Cat2;

	public SHOP_CATEGORY_FW Cat3;

	public SHOP_CATEGORY_FW SelectedCat;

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

	private ListBox lstCat3;

	private ListBox lstItemPos;

	private IContainer components;

	private static bool DontRefresh;

	public CategorySelector_FW(CommonStorage CStorage, ShopDirLua Categories, ITEM_CATEGORY_POS CatPos, int[] IDs)
	{
		try
		{
			InitializeComponent();
			TextStorage.TEXTS.SetFormLanguage(this, null);
			this.Categories = Categories;
			this.CatPos = CatPos;
			this.IDs = IDs;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategorySelector_FW));
		this.cmdOk = new System.Windows.Forms.Button();
		this.lstCat1 = new System.Windows.Forms.ListBox();
		this.contextMenuStrip_Categories = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuChangeName = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
		this.csep1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuAdd = new System.Windows.Forms.ToolStripMenuItem();
		this.lstCat2 = new System.Windows.Forms.ListBox();
		this.lstCat3 = new System.Windows.Forms.ListBox();
		this.lstItemPos = new System.Windows.Forms.ListBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.txtCatName = new System.Windows.Forms.TextBox();
		this.contextMenuStrip_Categories.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.cmdOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(3, 178);
		this.cmdOk.Location = location;
		this.cmdOk.Name = "cmdOk";
		System.Drawing.Size size = new System.Drawing.Size(554, 23);
		this.cmdOk.Size = size;
		this.cmdOk.TabIndex = 109;
		this.cmdOk.Text = "OK";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = true;
		this.cmdOk.Click += new System.EventHandler(cmdOk_Click);
		this.lstCat1.ContextMenuStrip = this.contextMenuStrip_Categories;
		this.lstCat1.FormattingEnabled = true;
		System.Drawing.Point location2 = new System.Drawing.Point(5, 13);
		this.lstCat1.Location = location2;
		this.lstCat1.Name = "lstCat1";
		System.Drawing.Size size2 = new System.Drawing.Size(159, 160);
		this.lstCat1.Size = size2;
		this.lstCat1.TabIndex = 110;
		this.lstCat1.SelectedIndexChanged += new System.EventHandler(lstCat1_SelectedIndexChanged);
		this.lstCat1.DoubleClick += new System.EventHandler(lstCat1_DoubleClick);
		this.lstCat1.MouseUp += new System.Windows.Forms.MouseEventHandler(lstCat1_MouseUp);
		this.contextMenuStrip_Categories.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Windows.Forms.ToolStripItem[] toolStripItems = new System.Windows.Forms.ToolStripItem[4] { this.mnuChangeName, this.mnuDelete, this.csep1, this.mnuAdd };
		this.contextMenuStrip_Categories.Items.AddRange(toolStripItems);
		this.contextMenuStrip_Categories.Name = "contextMenuStrip_Items";
		System.Drawing.Size size3 = new System.Drawing.Size(127, 76);
		this.contextMenuStrip_Categories.Size = size3;
		this.contextMenuStrip_Categories.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip_Categories_Opening);
		this.mnuChangeName.Image = (System.Drawing.Image)resources.GetObject("mnuChangeName.Image");
		this.mnuChangeName.Name = "mnuChangeName";
		System.Drawing.Size size4 = new System.Drawing.Size(126, 22);
		this.mnuChangeName.Size = size4;
		this.mnuChangeName.Text = "Change";
		this.mnuChangeName.Click += new System.EventHandler(mnuChangeName_Click);
		System.Drawing.Color red = System.Drawing.Color.Red;
		this.mnuDelete.ForeColor = red;
		this.mnuDelete.Image = (System.Drawing.Image)resources.GetObject("mnuDelete.Image");
		this.mnuDelete.Name = "mnuDelete";
		System.Drawing.Size size5 = new System.Drawing.Size(126, 22);
		this.mnuDelete.Size = size5;
		this.mnuDelete.Text = "Delete";
		this.mnuDelete.Click += new System.EventHandler(mnuDelete_Click);
		this.csep1.Name = "csep1";
		System.Drawing.Size size6 = new System.Drawing.Size(123, 6);
		this.csep1.Size = size6;
		this.mnuAdd.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.mnuAdd.Image = (System.Drawing.Image)resources.GetObject("mnuAdd.Image");
		this.mnuAdd.Name = "mnuAdd";
		System.Drawing.Size size7 = new System.Drawing.Size(126, 22);
		this.mnuAdd.Size = size7;
		this.mnuAdd.Text = "Add";
		this.mnuAdd.Click += new System.EventHandler(mnuAdd_Click);
		this.lstCat2.ContextMenuStrip = this.contextMenuStrip_Categories;
		this.lstCat2.FormattingEnabled = true;
		System.Drawing.Point location3 = new System.Drawing.Point(170, 13);
		this.lstCat2.Location = location3;
		this.lstCat2.Name = "lstCat2";
		System.Drawing.Size size8 = new System.Drawing.Size(159, 160);
		this.lstCat2.Size = size8;
		this.lstCat2.TabIndex = 111;
		this.lstCat2.SelectedIndexChanged += new System.EventHandler(lstCat2_SelectedIndexChanged);
		this.lstCat2.DoubleClick += new System.EventHandler(lstCat2_DoubleClick);
		this.lstCat2.MouseUp += new System.Windows.Forms.MouseEventHandler(lstCat2_MouseUp);
		this.lstCat3.ContextMenuStrip = this.contextMenuStrip_Categories;
		this.lstCat3.FormattingEnabled = true;
		System.Drawing.Point location4 = new System.Drawing.Point(335, 13);
		this.lstCat3.Location = location4;
		this.lstCat3.Name = "lstCat3";
		System.Drawing.Size size9 = new System.Drawing.Size(159, 160);
		this.lstCat3.Size = size9;
		this.lstCat3.TabIndex = 112;
		this.lstCat3.SelectedIndexChanged += new System.EventHandler(lstCat3_SelectedIndexChanged);
		this.lstCat3.DoubleClick += new System.EventHandler(lstCat3_DoubleClick);
		this.lstCat3.MouseUp += new System.Windows.Forms.MouseEventHandler(lstCat3_MouseUp);
		this.lstItemPos.FormattingEnabled = true;
		System.Drawing.Point location5 = new System.Drawing.Point(500, 13);
		this.lstItemPos.Location = location5;
		this.lstItemPos.Name = "lstItemPos";
		System.Drawing.Size size10 = new System.Drawing.Size(49, 160);
		this.lstItemPos.Size = size10;
		this.lstItemPos.TabIndex = 113;
		this.toolTip.SetToolTip(this.lstItemPos, "Position of the item");
		System.Windows.Forms.TextBox value = this.txtCatName;
		this.groupBox1.Controls.Add(value);
		System.Windows.Forms.ListBox value2 = this.lstCat3;
		this.groupBox1.Controls.Add(value2);
		System.Windows.Forms.ListBox value3 = this.lstCat1;
		this.groupBox1.Controls.Add(value3);
		System.Windows.Forms.ListBox value4 = this.lstCat2;
		this.groupBox1.Controls.Add(value4);
		System.Windows.Forms.ListBox value5 = this.lstItemPos;
		this.groupBox1.Controls.Add(value5);
		System.Drawing.Point location6 = new System.Drawing.Point(3, -4);
		this.groupBox1.Location = location6;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size11 = new System.Drawing.Size(554, 180);
		this.groupBox1.Size = size11;
		this.groupBox1.TabIndex = 114;
		this.groupBox1.TabStop = false;
		System.Drawing.Point location7 = new System.Drawing.Point(155, 122);
		this.txtCatName.Location = location7;
		this.txtCatName.MaxLength = 32;
		this.txtCatName.Name = "txtCatName";
		System.Drawing.Size size12 = new System.Drawing.Size(124, 22);
		this.txtCatName.Size = size12;
		this.txtCatName.TabIndex = 0;
		this.txtCatName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCatName.Visible = false;
		this.txtCatName.KeyUp += new System.Windows.Forms.KeyEventHandler(txtCatName_KeyUp);
		this.txtCatName.Leave += new System.EventHandler(txtCatName_Leave);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		System.Drawing.Size clientSize = new System.Drawing.Size(561, 205);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value6 = this.cmdOk;
		base.Controls.Add(value6);
		System.Windows.Forms.GroupBox value7 = this.groupBox1;
		base.Controls.Add(value7);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin;
		base.Name = "CategorySelector_FW";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Category selector";
		base.Load += new System.EventHandler(CategorySelector_FW_Load);
		this.contextMenuStrip_Categories.ResumeLayout(false);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void lstCat1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DontRefresh)
		{
			return;
		}
		string[] subCategories = (Cat1 = Categories.Root.SubCategories[lstCat1.SelectedIndex]).GetSubCategories();
		lstCat2.Items.Clear();
		if ((nint)subCategories.LongLength > 0)
		{
			ListBox.ObjectCollection items = lstCat2.Items;
			object[] items2 = subCategories;
			items.AddRange(items2);
			lstCat2.SelectedIndex = 0;
			if (!lstCat2.Visible)
			{
				lstCat2.Visible = true;
				int num = lstCat2.Width;
				base.Width += num;
			}
		}
		else
		{
			Cat2 = null;
			Cat3 = null;
			lstCat2.Items.Clear();
			lstCat3.Items.Clear();
			FillItemsindices(Cat1);
		}
	}

	private void FillItemsindices(SHOP_CATEGORY_FW Cat)
	{
		lstItemPos.Items.Clear();
		int num = 0;
		if (0 < Cat.Items.Count)
		{
			do
			{
				int num2 = num + 1;
				int num3 = num2;
				lstItemPos.Items.Add(num3.ToString());
				num = num2;
			}
			while (num < Cat.Items.Count);
		}
		ITEM_CATEGORY_POS catPos = CatPos;
		if (catPos != null && Cat == catPos.Category)
		{
			lstItemPos.SelectedIndex = catPos.item_pos;
		}
		else
		{
			int num4 = Cat.Items.Count + 1;
			lstItemPos.Items.Add(num4.ToString());
			int selectedIndex = lstItemPos.Items.Count - 1;
			lstItemPos.SelectedIndex = selectedIndex;
		}
		SelectedCat = Cat;
	}

	private void lstCat2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (DontRefresh)
		{
			return;
		}
		string[] subCategories = (Cat2 = Cat1.SubCategories[lstCat2.SelectedIndex]).GetSubCategories();
		lstCat3.Items.Clear();
		if ((nint)subCategories.LongLength > 0)
		{
			ListBox.ObjectCollection items = lstCat3.Items;
			object[] items2 = subCategories;
			items.AddRange(items2);
			lstCat3.SelectedIndex = 0;
			if (!lstCat3.Visible)
			{
				lstCat3.Visible = true;
				int num = lstCat3.Width;
				base.Width += num;
			}
		}
		else
		{
			Cat3 = null;
			lstCat3.Items.Clear();
			FillItemsindices(Cat2);
		}
	}

	private void lstCat3_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!DontRefresh)
		{
			FillItemsindices(Cat3 = Cat2.SubCategories[lstCat3.SelectedIndex]);
		}
	}

	private void cmdOk_Click(object sender, EventArgs e)
	{
		if (Cat3 != null)
		{
			ListBox listBox = lstItemPos;
			ListBox listBox2 = lstCat3;
			ListBox listBox3 = lstCat2;
			ListBox listBox4 = lstCat1;
			SHOP_CATEGORY_FW selectedCat = SelectedCat;
			NewCatPos = new ITEM_CATEGORY_POS(selectedCat, listBox4.SelectedIndex, listBox3.SelectedIndex, listBox2.SelectedIndex, listBox.SelectedIndex);
		}
		else if (Cat2 != null)
		{
			ListBox listBox5 = lstItemPos;
			ListBox listBox6 = lstCat2;
			ListBox listBox7 = lstCat1;
			SHOP_CATEGORY_FW selectedCat2 = SelectedCat;
			NewCatPos = new ITEM_CATEGORY_POS(selectedCat2, listBox7.SelectedIndex, listBox6.SelectedIndex, -1, listBox5.SelectedIndex);
		}
		else
		{
			ListBox listBox8 = lstItemPos;
			ListBox listBox9 = lstCat1;
			SHOP_CATEGORY_FW selectedCat3 = SelectedCat;
			NewCatPos = new ITEM_CATEGORY_POS(selectedCat3, listBox9.SelectedIndex, -1, -1, listBox8.SelectedIndex);
		}
		ITEM_CATEGORY_POS catPos = CatPos;
		if (catPos != null)
		{
			ITEM_CATEGORY_POS newCatPos = NewCatPos;
			SHOP_CATEGORY_FW category = catPos.Category;
			if (category == newCatPos.Category)
			{
				category.ChangeItemPos(catPos.item_pos, newCatPos.item_pos);
				goto IL_01cb;
			}
		}
		if (catPos != null)
		{
			SHOP_CATEGORY_FW category2 = catPos.Category;
			if (category2 != null && category2.Items != null)
			{
				category2.DeleteItem(catPos.item_pos);
			}
		}
		int[] iDs = IDs;
		int num = 0;
		if (0 < (nint)iDs.LongLength)
		{
			do
			{
				ITEM_CATEGORY_POS newCatPos2 = NewCatPos;
				newCatPos2.Category.AddItem(iDs[num], newCatPos2.item_pos);
				num++;
			}
			while (num < (nint)iDs.LongLength);
		}
		goto IL_01cb;
		IL_01cb:
		Categories.FileChanged = true;
	}

	private void CategorySelector_FW_Load(object sender, EventArgs e)
	{
		ShopDirLua categories = Categories;
		if (categories != null)
		{
			SHOP_CATEGORY_FW root = categories.Root;
			if (root != null)
			{
				ListBox.ObjectCollection items = lstCat1.Items;
				object[] subCategories = root.GetSubCategories();
				items.AddRange(subCategories);
				ITEM_CATEGORY_POS catPos = CatPos;
				if (catPos != null)
				{
					lstCat1.SelectedIndex = catPos.pos1;
					int pos = CatPos.pos2;
					if (pos > -1)
					{
						lstCat2.SelectedIndex = pos;
					}
					int pos2 = CatPos.pos3;
					if (pos2 > -1)
					{
						lstCat3.SelectedIndex = pos2;
					}
					FillItemsindices(CatPos.Category);
					lstItemPos.SelectedIndex = CatPos.item_pos;
				}
				else
				{
					lstCat1.SelectedIndex = 0;
				}
				_ = Cursor;
				Point position = Cursor.Position;
				int num = base.Width / 2;
				base.Left = position.X - num;
				_ = Cursor;
				Point position2 = Cursor.Position;
				int num2 = base.Height / 2;
				base.Top = position2.Y - num2;
				return;
			}
		}
		TextStorage.TEXTS.ShowErrorMessage(903);
		Close();
	}

	private void mnuDelete_Click(object sender, EventArgs e)
	{
		switch (FocusedCatDeep)
		{
		case 1:
		{
			if (Categories.Root.SubCategories.Count == 1)
			{
				global::RSGlobal.RSGlobal.msgbox("At least one cat have to stay");
				GC.KeepAlive(this);
				return;
			}
			Categories.Root.DeleteCategory(lstCat1.SelectedIndex);
			lstCat1.Items.Clear();
			SHOP_CATEGORY_FW root = Categories.Root;
			ListBox.ObjectCollection items = lstCat1.Items;
			object[] subCategories = root.GetSubCategories();
			items.AddRange(subCategories);
			lstCat1.SelectedIndex = 0;
			break;
		}
		case 2:
			Cat1.DeleteCategory(lstCat2.SelectedIndex);
			lstCat1_SelectedIndexChanged(null, null);
			break;
		case 3:
			Cat2.DeleteCategory(lstCat3.SelectedIndex);
			lstCat2_SelectedIndexChanged(null, null);
			break;
		}
		Categories.FileChanged = true;
	}

	private void mnuAdd_Click(object sender, EventArgs e)
	{
		string text = "New";
		switch (FocusedCatDeep)
		{
		case 1:
		{
			Categories.Root.AddCategory(text);
			lstCat1.Items.Add(text);
			int selectedIndex2 = Categories.Root.SubCategories.Count - 1;
			lstCat1.SelectedIndex = selectedIndex2;
			break;
		}
		case 2:
		{
			SHOP_CATEGORY_FW cat2 = Cat1;
			if (cat2 != null)
			{
				cat2.AddCategory(text);
				lstCat2.Items.Add(text);
				int selectedIndex3 = Cat1.SubCategories.Count - 1;
				lstCat2.SelectedIndex = selectedIndex3;
				break;
			}
			return;
		}
		case 3:
		{
			SHOP_CATEGORY_FW cat = Cat2;
			if (cat != null)
			{
				cat.AddCategory(text);
				lstCat3.Items.Add(text);
				int selectedIndex = Cat2.SubCategories.Count - 1;
				lstCat3.SelectedIndex = selectedIndex;
				break;
			}
			return;
		}
		}
		Categories.FileChanged = true;
	}

	private void mnuChangeName_Click(object sender, EventArgs e)
	{
		ChangeCatName();
	}

	private void contextMenuStrip_Categories_Opening(object sender, CancelEventArgs e)
	{
		if (lstCat1.Focused)
		{
			FocusedCatDeep = 1;
		}
		else if (lstCat2.Focused)
		{
			FocusedCatDeep = 2;
		}
		if (lstCat3.Focused)
		{
			FocusedCatDeep = 3;
		}
	}

	private void lstCat2_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			FocusedCatDeep = 2;
		}
	}

	private void lstCat1_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			FocusedCatDeep = 1;
		}
	}

	private void lstCat3_MouseUp(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Right)
		{
			FocusedCatDeep = 3;
		}
	}

	private void txtCatName_Leave(object sender, EventArgs e)
	{
		txtCatName.Visible = false;
		DontRefresh = true;
		switch (FocusedCatDeep)
		{
		case 1:
		{
			Cat1.Name = txtCatName.Text;
			TextBox textBox3 = txtCatName;
			ListBox listBox3 = lstCat1;
			lstCat1.Items[listBox3.SelectedIndex] = textBox3.Text;
			break;
		}
		case 2:
		{
			Cat2.Name = txtCatName.Text;
			TextBox textBox2 = txtCatName;
			ListBox listBox2 = lstCat2;
			lstCat2.Items[listBox2.SelectedIndex] = textBox2.Text;
			break;
		}
		case 3:
		{
			Cat3.Name = txtCatName.Text;
			TextBox textBox = txtCatName;
			ListBox listBox = lstCat3;
			lstCat3.Items[listBox.SelectedIndex] = textBox.Text;
			break;
		}
		}
		DontRefresh = false;
		GC.KeepAlive(this);
	}

	private void lstCat1_DoubleClick(object sender, EventArgs e)
	{
		FocusedCatDeep = 1;
		ChangeCatName();
	}

	private void lstCat2_DoubleClick(object sender, EventArgs e)
	{
		FocusedCatDeep = 2;
		ChangeCatName();
	}

	private void lstCat3_DoubleClick(object sender, EventArgs e)
	{
		FocusedCatDeep = 3;
		ChangeCatName();
	}

	private void ChangeCatName()
	{
		_ = Cursor;
		Point position = Cursor.Position;
		int left = -20 - base.Left + position.X;
		txtCatName.Left = left;
		_ = Cursor;
		Point position2 = Cursor.Position;
		int top = -5 - base.Top - SystemInformation.ToolWindowCaptionHeight + position2.Y;
		txtCatName.Top = top;
		switch (FocusedCatDeep)
		{
		case 1:
		{
			SHOP_CATEGORY_FW cat2 = Cat1;
			if (cat2 != null)
			{
				txtCatName.Text = cat2.Name;
				break;
			}
			return;
		}
		case 2:
		{
			SHOP_CATEGORY_FW cat3 = Cat2;
			if (cat3 != null)
			{
				txtCatName.Text = cat3.Name;
				break;
			}
			return;
		}
		case 3:
		{
			SHOP_CATEGORY_FW cat = Cat3;
			if (cat != null)
			{
				txtCatName.Text = cat.Name;
				break;
			}
			return;
		}
		}
		txtCatName.Visible = true;
		txtCatName.Focus();
		txtCatName.SelectAll();
		Categories.FileChanged = true;
	}

	private void txtCatName_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			txtCatName_Leave(null, null);
		}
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
