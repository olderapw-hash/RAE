using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using UdE;

public class ItemsWindow : Form
{
	public static MODEL_VIEWER ModelViewer;

	public IntPtr OwnerHandle = IntPtr.Zero;

	public IntPtr CallbackHandle = IntPtr.Zero;

	public SID_FLAGS Flags;

	public bool bUseMapping = false;

	public bool bClassJD = false;

	public int iResult;

	public bool IsShared;

	public bool norefresh;

	public bool bMultiSelect;

	public List<ITEMINFO> Shortcuts;

	public eListCollection eLC;

	public CommonStorage CStorage;

	public ItemsToolTip ItemsToolTip1;

	public int itemindex;

	public int itemlist;

	public int newitemindex;

	public int newitemlist;

	private int[] listsindices;

	public int[] newlistsindices;

	private int LastSelectedList;

	private Button cmdcancel;

	private Button cmdselectlast;

	private TextBox txtfind;

	private Button findnext;

	private ToolTip toolTip;

	private ListBox lists;

	private Label label1;

	private Button cmdok;

	private NumericUpDown id;

	private ListView items;

	private ColumnHeader clmID;

	private ColumnHeader clmName;

	private IContainer components;

	private bool right;

	private int SHORTCUTS_INDEX = -65535;

	public ItemsWindow(CommonStorage CStorage, ICONS Icons, IntPtr OwnerHandle, ItemsToolTip ItemsToolTip1)
	{
		try
		{
			this.OwnerHandle = OwnerHandle;
			norefresh = false;
			this.ItemsToolTip1 = ItemsToolTip1;
			InitializeComponent();
			this.CStorage = CStorage;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			LastSelectedList = -1;
			itemlist = -1;
			newitemlist = -1;
			itemindex = -1;
			items.SmallImageList = Icons.imageList;
			right = false;
			bMultiSelect = false;
			IsShared = false;
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	public void selectlist(int l)
	{
		int num = l;
		string value = "0";
		string text = num.ToString().PadLeft(3, Convert.ToChar(value));
		int num2 = 0;
		if (0 < lists.Items.Count)
		{
			do
			{
				if (lists.Items[num2].ToString().Substring(0, 3) == text)
				{
					lists.ClearSelected();
					lists.SelectedIndex = num2;
				}
				num2++;
			}
			while (num2 < lists.Items.Count);
		}
		GC.KeepAlive(this);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ItemsWindow));
		this.lists = new System.Windows.Forms.ListBox();
		this.label1 = new System.Windows.Forms.Label();
		this.cmdok = new System.Windows.Forms.Button();
		this.id = new System.Windows.Forms.NumericUpDown();
		this.items = new System.Windows.Forms.ListView();
		this.clmName = new System.Windows.Forms.ColumnHeader();
		this.clmID = new System.Windows.Forms.ColumnHeader();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdselectlast = new System.Windows.Forms.Button();
		this.txtfind = new System.Windows.Forms.TextBox();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.findnext = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.id).BeginInit();
		base.SuspendLayout();
		this.lists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.lists.BackColor = backColor;
		this.lists.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color lemonChiffon = System.Drawing.Color.LemonChiffon;
		this.lists.ForeColor = lemonChiffon;
		this.lists.FormattingEnabled = true;
		this.lists.ItemHeight = 17;
		System.Drawing.Point location = new System.Drawing.Point(3, 4);
		this.lists.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.lists.Margin = margin;
		this.lists.Name = "lists";
		System.Drawing.Size size = new System.Drawing.Size(232, 565);
		this.lists.Size = size;
		this.lists.TabIndex = 3;
		this.lists.SelectedIndexChanged += new System.EventHandler(lists_SelectedIndexChanged);
		this.lists.MouseMove += new System.Windows.Forms.MouseEventHandler(lists_MouseMove);
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location2 = new System.Drawing.Point(-282, 490);
		this.label1.Location = location2;
		this.label1.Name = "label1";
		System.Drawing.Size size2 = new System.Drawing.Size(189, 20);
		this.label1.Size = size2;
		this.label1.TabIndex = 2;
		this.label1.Text = "Select or enter ID:";
		this.label1.Visible = false;
		this.cmdok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Enabled = false;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = GetResourceImageSafe(resources, "cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location3 = new System.Drawing.Point(3, 573);
		this.cmdok.Location = location3;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size3 = new System.Drawing.Size(342, 41);
		this.cmdok.Size = size3;
		this.cmdok.TabIndex = 1;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Select [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.id.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location4 = new System.Drawing.Point(-88, 491);
		this.id.Location = location4;
		decimal maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		this.id.Maximum = maximum;
		this.id.Name = "id";
		System.Drawing.Size size4 = new System.Drawing.Size(100, 25);
		this.id.Size = size4;
		this.id.TabIndex = 5;
		this.id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value = new decimal(new int[4] { 123, 0, 0, 0 });
		this.id.Value = value;
		this.id.Visible = false;
		this.items.AllowColumnReorder = true;
		this.items.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.items.BackColor = backColor2;
		this.items.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.ColumnHeader[] values = new System.Windows.Forms.ColumnHeader[2] { this.clmName, this.clmID };
		this.items.Columns.AddRange(values);
		this.items.Cursor = System.Windows.Forms.Cursors.Default;
		this.items.Font = new System.Drawing.Font("Arial Unicode MS", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		this.items.ForeColor = white;
		this.items.FullRowSelect = true;
		this.items.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.items.HideSelection = false;
		this.items.LabelWrap = false;
		System.Drawing.Point location5 = new System.Drawing.Point(269, 30);
		this.items.Location = location5;
		this.items.Name = "items";
		this.items.ShowGroups = false;
		System.Drawing.Size size5 = new System.Drawing.Size(422, 539);
		this.items.Size = size5;
		this.items.TabIndex = 0;
		this.items.Tag = "-1";
		this.items.UseCompatibleStateImageBehavior = false;
		this.items.View = System.Windows.Forms.View.Details;
		this.items.VirtualMode = true;
		this.items.ItemMouseHover += new System.Windows.Forms.ListViewItemMouseHoverEventHandler(items_ItemMouseHover);
		this.items.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(items_RetrieveVirtualItem);
		this.items.SelectedIndexChanged += new System.EventHandler(items_SelectedIndexChanged);
		this.items.VirtualItemsSelectionRangeChanged += new System.Windows.Forms.ListViewVirtualItemsSelectionRangeChangedEventHandler(items_VirtualItemsSelectionRangeChanged);
		this.items.DoubleClick += new System.EventHandler(items_DoubleClick);
		this.items.MouseDown += new System.Windows.Forms.MouseEventHandler(items_MouseDown);
		this.items.MouseHover += new System.EventHandler(items_MouseHover);
		this.items.MouseMove += new System.Windows.Forms.MouseEventHandler(items_MouseMove);
		this.clmName.Text = "Name";
		this.clmName.Width = 338;
		this.clmID.Text = "ID";
		this.clmID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmID.Width = 57;
		this.toolTip.AutomaticDelay = 1500;
		this.toolTip.AutoPopDelay = 1500;
		this.toolTip.InitialDelay = 1500;
		this.toolTip.ReshowDelay = 1000;
		this.cmdselectlast.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdselectlast.AutoSize = true;
		this.cmdselectlast.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdselectlast.Image = GetResourceImageSafe(resources, "cmdselectlast.Image");
		System.Drawing.Point location6 = new System.Drawing.Point(236, 4);
		this.cmdselectlast.Location = location6;
		this.cmdselectlast.Name = "cmdselectlast";
		System.Drawing.Size size6 = new System.Drawing.Size(31, 565);
		this.cmdselectlast.Size = size6;
		this.cmdselectlast.TabIndex = 7;
		this.cmdselectlast.TabStop = false;
		this.cmdselectlast.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
		this.cmdselectlast.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdselectlast, "Scroll to the last element");
		this.cmdselectlast.UseVisualStyleBackColor = true;
		this.cmdselectlast.Click += new System.EventHandler(cmdselectlast_Click);
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(220, 255, 255);
		this.txtfind.BackColor = backColor3;
		System.Drawing.Point location7 = new System.Drawing.Point(269, 4);
		this.txtfind.Location = location7;
		this.txtfind.Name = "txtfind";
		System.Drawing.Size size7 = new System.Drawing.Size(335, 22);
		this.txtfind.Size = size7;
		this.txtfind.TabIndex = 8;
		this.txtfind.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtfind, "Begin typing the element name for quick navigation");
		this.txtfind.TextChanged += new System.EventHandler(txtfind_TextChanged);
		this.txtfind.Enter += new System.EventHandler(txtfind_Enter);
		this.txtfind.Leave += new System.EventHandler(txtfind_Leave);
		this.cmdcancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = GetResourceImageSafe(resources, "cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location8 = new System.Drawing.Point(351, 573);
		this.cmdcancel.Location = location8;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size8 = new System.Drawing.Size(340, 41);
		this.cmdcancel.Size = size8;
		this.cmdcancel.TabIndex = 6;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.findnext.Image = GetResourceImageSafe(resources, "findnext.Image");
		this.findnext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location9 = new System.Drawing.Point(610, 3);
		this.findnext.Location = location9;
		this.findnext.Name = "findnext";
		System.Drawing.Size size9 = new System.Drawing.Size(81, 23);
		this.findnext.Size = size9;
		this.findnext.TabIndex = 9;
		this.findnext.Text = "Next";
		this.findnext.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.findnext.UseVisualStyleBackColor = true;
		this.findnext.Click += new System.EventHandler(findnext_Click);
		base.AcceptButton = this.cmdok;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor4;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(694, 618);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value2 = this.findnext;
		base.Controls.Add(value2);
		System.Windows.Forms.TextBox value3 = this.txtfind;
		base.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdok;
		base.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdselectlast;
		base.Controls.Add(value5);
		System.Windows.Forms.Button value6 = this.cmdcancel;
		base.Controls.Add(value6);
		System.Windows.Forms.ListView value7 = this.items;
		base.Controls.Add(value7);
		System.Windows.Forms.NumericUpDown value8 = this.id;
		base.Controls.Add(value8);
		System.Windows.Forms.Label value9 = this.label1;
		base.Controls.Add(value9);
		System.Windows.Forms.ListBox value10 = this.lists;
		base.Controls.Add(value10);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = GetResourceIconSafe(resources, "$Icon");
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin2;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ItemsWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select element... [Esc — Cancel]";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(ItemsWindow_FormClosing);
		base.Load += new System.EventHandler(ItemsWindow_Load);
		base.Shown += new System.EventHandler(ItemsWindow_Shown);
		((System.ComponentModel.ISupportInitialize)this.id).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		Done();
	}

	private void lists_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (norefresh)
		{
			return;
		}
		int num = (LastSelectedList = GetSelectedList());
		if (num == SHORTCUTS_INDEX)
		{
			List<ITEMINFO> shortcuts = Shortcuts;
			if (shortcuts != null)
			{
				if (shortcuts.Count != items.VirtualListSize)
				{
					items.VirtualListSize = Shortcuts.Count;
				}
				else
				{
					items.Refresh();
				}
			}
			else
			{
				items.VirtualListSize = 0;
			}
		}
		else if (eLC.GetItemsCount(num) != items.VirtualListSize)
		{
			items.VirtualListSize = eLC.GetItemsCount(num);
		}
		else
		{
			items.Refresh();
		}
		if (items.VirtualListSize > 0)
		{
			items.Items[0].EnsureVisible();
		}
		if (items.SelectedIndices.Count != 0 && items.SelectedIndices[0] > -1)
		{
			object[] vars = new object[3]
			{
				items.SelectedIndices[0],
				items.SelectedIndices.Count,
				items.VirtualListSize
			};
			string text = TextStorage.TEXTS._GetText(162, 0, vars);
			clmName.Text = text;
		}
		else
		{
			object[] vars2 = new object[3] { 0, 0, 0 };
			string text2 = TextStorage.TEXTS._GetText(162, 0, vars2);
			clmName.Text = text2;
		}
		byte b = ((items.SelectedIndices.Count > 0) ? ((byte)1) : ((byte)0));
		cmdok.Enabled = b != 0;
		GC.KeepAlive(this);
	}

	private void items_DoubleClick(object sender, EventArgs e)
	{
		Done();
	}

	private void Done()
	{
		int[] array = null;
		if (items.SelectedIndices.Count > 0)
		{
			int selectedList = GetSelectedList();
			if (bUseMapping)
			{
				array = new int[items.SelectedIndices.Count];
				if (selectedList != SHORTCUTS_INDEX)
				{
					itemlist = selectedList;
					itemindex = items.SelectedIndices[0];
					int num = 0;
					if (0 < (nint)array.LongLength)
					{
						do
						{
							int e = items.SelectedIndices[num];
							array[num] = eLC.getid(selectedList, e);
							num++;
						}
						while (num < (nint)array.LongLength);
					}
				}
				else
				{
					List<ITEMINFO> shortcuts = Shortcuts;
					itemlist = shortcuts[items.SelectedIndices[0]].pos.l;
					List<ITEMINFO> shortcuts2 = Shortcuts;
					itemindex = shortcuts2[items.SelectedIndices[0]].pos.e;
					int num2 = 0;
					if (0 < (nint)array.LongLength)
					{
						do
						{
							int num3 = Shortcuts[items.SelectedIndices[num2]].id;
							array[num2] = num3;
							num2++;
						}
						while (num2 < (nint)array.LongLength);
					}
				}
			}
			else
			{
				CommonStorage.sarr1 = new string[items.SelectedIndices.Count];
				List<int> list = new List<int>();
				if (selectedList != SHORTCUTS_INDEX)
				{
					itemlist = selectedList;
					itemindex = items.SelectedIndices[0];
					int num4 = 0;
					if (0 < (nint)CommonStorage.sarr1.LongLength)
					{
						do
						{
							int e2 = items.SelectedIndices[num4];
							string itemID = eLC.GetItemID(selectedList, e2);
							CommonStorage.sarr1[num4] = itemID;
							num4++;
						}
						while (num4 < (nint)CommonStorage.sarr1.LongLength);
					}
					list.Add(selectedList);
				}
				else
				{
					List<ITEMINFO> shortcuts3 = Shortcuts;
					itemlist = shortcuts3[items.SelectedIndices[0]].pos.l;
					List<ITEMINFO> shortcuts4 = Shortcuts;
					itemindex = shortcuts4[items.SelectedIndices[0]].pos.e;
					int num5 = 0;
					if (0 < (nint)CommonStorage.sarr1.LongLength)
					{
						do
						{
							string iD = Shortcuts[items.SelectedIndices[num5]].ID;
							CommonStorage.sarr1[num5] = iD;
							int l = Shortcuts[items.SelectedIndices[num5]].pos.l;
							if (!list.Contains(l))
							{
								list.Add(l);
							}
							num5++;
						}
						while (num5 < (nint)CommonStorage.sarr1.LongLength);
					}
				}
				CommonStorage.sData = CommonStorage.sarr1[0];
				CommonStorage.iarr1 = list.ToArray();
			}
			iResult = eLC.getid(itemlist, itemindex);
		}
		IntPtr intPtr = ((!(CallbackHandle != IntPtr.Zero)) ? OwnerHandle : CallbackHandle);
		if (intPtr != IntPtr.Zero)
		{
			MODEL_VIEWER.SKIPreview.Hide();
			if (array != null)
			{
				if (bClassJD)
				{
					int num6 = 0;
					if (0 < (nint)array.LongLength)
					{
						do
						{
							array[num6] = eLC.GetClassIdByClassItem(array[num6]);
							num6++;
						}
						while (num6 < (nint)array.LongLength);
					}
				}
				if (bUseMapping)
				{
					MemoryMappedViewStream memoryMappedViewStream = MemoryMappedFile.CreateOrOpen("UdE_SID_" + base.Handle, 20012L).CreateViewStream();
					BinaryWriter binaryWriter = new BinaryWriter(memoryMappedViewStream);
					binaryWriter.Write(0);
					binaryWriter.Write(itemlist);
					binaryWriter.Write(array.Length);
					int num7 = 0;
					if (0 < (nint)array.LongLength)
					{
						do
						{
							binaryWriter.Write(array[num7]);
							num7++;
						}
						while (num7 < (nint)array.LongLength);
					}
					binaryWriter.Seek(0, SeekOrigin.Begin);
					binaryWriter.Write(1);
					binaryWriter.Close();
					memoryMappedViewStream.Close();
				}
			}
			if (bClassJD)
			{
				int num8 = iResult;
				if (num8 > 0)
				{
					iResult = eLC.GetClassIdByClassItem(num8);
				}
			}
			global::RSGlobal.RSGlobal.SendMessage(intPtr, global::RSGlobal.RSGlobal.WM_UDE_SID_ITEMSELECTED, iResult, 0);
			bClassJD = false;
		}
		base.DialogResult = DialogResult.OK;
		Hide();
	}

	private int GetSelectedList()
	{
		string text = TextStorage.TEXTS._GetText(258, 0, null);
		if (lists.Text == text)
		{
			GC.KeepAlive(this);
			return SHORTCUTS_INDEX;
		}
		if (lists.Text.Length > 3)
		{
			int result = Convert.ToInt32(lists.Text.Substring(0, 3));
			GC.KeepAlive(this);
			return result;
		}
		GC.KeepAlive(this);
		return -1;
	}

	private void ItemsWindow_Load(object sender, EventArgs e)
	{
	}

	private void ItemsWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing)
		{
			Hide();
			if (OwnerHandle != IntPtr.Zero)
			{
				global::RSGlobal.RSGlobal.SendMessage(OwnerHandle, global::RSGlobal.RSGlobal.WM_UDE_SID_ITEMSELECTED, 0, 0);
			}
			e.Cancel = true;
		}
		Form mainWindowForm = CStorage.MainWindowForm;
		ModelViewer.SetOwner(mainWindowForm);
		GC.KeepAlive(this);
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Hide();
		if (OwnerHandle != IntPtr.Zero)
		{
			global::RSGlobal.RSGlobal.SendMessage(OwnerHandle, global::RSGlobal.RSGlobal.WM_UDE_SID_ITEMSELECTED, 0, 0);
		}
		GC.KeepAlive(this);
	}

	private void items_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int selectedList = GetSelectedList();
		if (selectedList == -1)
		{
			items.VirtualListSize = 0;
		}
		if (selectedList == SHORTCUTS_INDEX)
		{
			int count = Shortcuts.Count;
			if (items.VirtualListSize != count)
			{
				items.VirtualListSize = Shortcuts.Count;
			}
			else
			{
				List<ITEMINFO> shortcuts = Shortcuts;
				eListCollection eListCollection2 = eLC;
				e.Item = eListCollection2.CreateListViewItem(shortcuts[e.ItemIndex], NameIsFirst: true);
			}
		}
		else
		{
			eListCollection eListCollection3 = eLC;
			int lastSelectedList = LastSelectedList;
			if (lastSelectedList < eListCollection3.ListCount)
			{
				int listIndex = lastSelectedList;
				int itemIndex = e.ItemIndex;
				eListCollection eListCollection4 = eLC;
				ListViewItem item = eListCollection4.CreateListViewItem(eListCollection4.GetItemInfo(new ITEMPOS(listIndex, itemIndex), bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst: true);
				e.Item = item;
			}
			else
			{
				ListViewItem item2 = eListCollection3.CreateListViewItem(eListCollection3.GetItemInfo(new ITEMPOS(0, 0), bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst: true);
				e.Item = item2;
				items.Clear();
			}
		}
		GC.KeepAlive(this);
	}

	private void cmdselectlast_Click(object sender, EventArgs e)
	{
		int num = items.VirtualListSize - 1;
		if (num < 0)
		{
			GC.KeepAlive(this);
			return;
		}
		ClearSelection();
		items.Items[num].Selected = true;
		items.Items[num].Focused = true;
		items.Items[num].EnsureVisible();
		items.Focus();
		GC.KeepAlive(this);
	}

	private void txtfind_TextChanged(object sender, EventArgs e)
	{
		finditem(bFromBegining: true);
	}

	private void findnext_Click(object sender, EventArgs e)
	{
		finditem(bFromBegining: false);
	}

	private void finditem([MarshalAs(UnmanagedType.U1)] bool bFromBegining)
	{
		string text = txtfind.Text.ToLowerInvariant();
		if (text == "")
		{
			GC.KeepAlive(this);
			return;
		}
		int result = 0;
		int.TryParse(text, out result);
		if (bFromBegining)
		{
			List<ITEMINFO> shortcuts = Shortcuts;
			if (shortcuts != null && shortcuts.Count != 0 && (nint)listsindices.LongLength > 2)
			{
				int num = 0;
				if (0 < Shortcuts.Count)
				{
					do
					{
						if (result <= 0)
						{
							if (RAE.RSGlobal.ContainsIgnoreCase(Shortcuts[num].name, text))
							{
								lists.SelectedIndex = 0;
								ClearSelection();
								items.Items[num].Selected = true;
								items.Items[num].EnsureVisible();
								Color backColor = Color.FromArgb(220, 255, 255);
								txtfind.BackColor = backColor;
								return;
							}
						}
						else if (Shortcuts[num].id == result)
						{
							lists.SelectedIndex = 0;
							ClearSelection();
							items.Items[num].Selected = true;
							items.Items[num].EnsureVisible();
							Color backColor2 = Color.FromArgb(220, 255, 255);
							txtfind.BackColor = backColor2;
							return;
						}
						num++;
					}
					while (num < Shortcuts.Count);
				}
			}
		}
		int num2 = 0;
		int num3 = 0;
		if (!bFromBegining)
		{
			num2 = lists.SelectedIndex;
			if ((nint)listsindices.LongLength > 2)
			{
				num2--;
			}
			num2 = ((num2 >= 0) ? num2 : 0);
			if (items.SelectedIndices.Count != 0)
			{
				num3 = items.SelectedIndices[0];
			}
			num3++;
		}
		int num4 = num2;
		int[] array = listsindices;
		if (num2 < (nint)array.LongLength)
		{
			do
			{
				int l = array[num4];
				int num5 = num3;
				if (num3 < eLC.GetItemsCount(l))
				{
					do
					{
						if (result <= 0)
						{
							if (RAE.RSGlobal.ContainsIgnoreCase(eLC.GetRealItemName(l, num5), text))
							{
								selectlist(l);
								ClearSelection();
								items.Items[num5].Selected = true;
								items.Items[num5].EnsureVisible();
								Color backColor3 = Color.FromArgb(220, 255, 255);
								txtfind.BackColor = backColor3;
								GC.KeepAlive(this);
								return;
							}
						}
						else if (eLC.getid(l, num5) == result)
						{
							selectlist(l);
							ClearSelection();
							items.Items[num5].Selected = true;
							items.Items[num5].EnsureVisible();
							Color backColor4 = Color.FromArgb(220, 255, 255);
							txtfind.BackColor = backColor4;
							GC.KeepAlive(this);
							return;
						}
						num5++;
					}
					while (num5 < eLC.GetItemsCount(l));
				}
				num3 = 0;
				num4++;
				array = listsindices;
			}
			while (num4 < (nint)array.LongLength);
		}
		if (!bFromBegining)
		{
			finditem(bFromBegining: true);
			return;
		}
		Color backColor5 = Color.FromArgb(255, 100, 100);
		txtfind.BackColor = backColor5;
		GC.KeepAlive(this);
	}

	private void txtfind_Enter(object sender, EventArgs e)
	{
	}

	private void txtfind_Leave(object sender, EventArgs e)
	{
	}

	private void items_MouseMove(object sender, MouseEventArgs e)
	{
		if (!txtfind.Focused)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		Point mousePosition = Control.MousePosition;
		Point point = items.PointToClient(mousePosition);
		ListViewItem itemAt = items.GetItemAt(point.X, point.Y);
		if (itemAt == null)
		{
			GC.KeepAlive(this);
			return;
		}
		if (e.Button == MouseButtons.Right || e.Button == MouseButtons.Left)
		{
			itemAt.Selected = true;
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsSomeFieldsExists(int l)
	{
		bool result = eLC.GetFieldsCount(l) > 2;
		GC.KeepAlive(this);
		return result;
	}

	private void items_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			right = false;
		}
		if (e.Button == MouseButtons.Right)
		{
			if (!right)
			{
				int[] array = new int[items.SelectedIndices.Count];
				items.SelectedIndices.CopyTo(array, 0);
				int num = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						int index = array[num];
						items.Items[index].Selected = false;
						num++;
					}
					while (num < (nint)array.LongLength);
				}
				right = true;
			}
			ListViewItem itemAt = items.GetItemAt(e.X, e.Y);
			if (itemAt == null)
			{
				GC.KeepAlive(this);
				return;
			}
			itemAt.Selected = true;
		}
		GC.KeepAlive(this);
	}

	private void ClearSelection()
	{
		items.VirtualListSize = 0;
		int lastSelectedList = LastSelectedList;
		int virtualListSize = ((lastSelectedList <= -1) ? Shortcuts.Count : eLC.GetItemsCount(lastSelectedList));
		items.VirtualListSize = virtualListSize;
		GC.KeepAlive(this);
	}

	private void lists_MouseMove(object sender, MouseEventArgs e)
	{
	}

	private void items_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (items.SelectedIndices.Count != 0 && items.SelectedIndices[0] > -1)
		{
			object[] vars = new object[3]
			{
				items.SelectedIndices[0],
				items.SelectedIndices.Count,
				items.VirtualListSize
			};
			string text = TextStorage.TEXTS._GetText(162, 0, vars);
			clmName.Text = text;
			if (CommonStorage.License.Special.ModelPreview && CommonStorage.Params.ShowModelPreview)
			{
				ModelViewer.ShowModelPreview(GetSelectedItem());
			}
		}
		else
		{
			object[] vars2 = new object[3] { 0, 0, 0 };
			string text2 = TextStorage.TEXTS._GetText(162, 0, vars2);
			clmName.Text = text2;
		}
		byte b = ((items.SelectedIndices.Count > 0) ? ((byte)1) : ((byte)0));
		cmdok.Enabled = b != 0;
		GC.KeepAlive(this);
	}

	private ITEMPOS GetSelectedItem()
	{
		ITEMPOS iTEMPOS = null;
		if (items.SelectedIndices.Count != 0 && items.SelectedIndices[0] > -1)
		{
			int num = GetSelectedList();
			int itemIndex;
			if (num != SHORTCUTS_INDEX)
			{
				itemIndex = items.SelectedIndices[0];
			}
			else
			{
				num = Shortcuts[items.SelectedIndices[0]].pos.l;
				itemIndex = Shortcuts[items.SelectedIndices[0]].pos.e;
			}
			iTEMPOS = new ITEMPOS(num, itemIndex);
			if (!eLC.IsItemExist(iTEMPOS))
			{
				iTEMPOS = null;
			}
		}
		GC.KeepAlive(this);
		return iTEMPOS;
	}

	private void items_VirtualItemsSelectionRangeChanged(object sender, ListViewVirtualItemsSelectionRangeChangedEventArgs e)
	{
		if (items.SelectedIndices.Count != 0 && items.SelectedIndices[0] > -1)
		{
			object[] vars = new object[3]
			{
				items.SelectedIndices[0],
				items.SelectedIndices.Count,
				items.VirtualListSize
			};
			string text = TextStorage.TEXTS._GetText(162, 0, vars);
			clmName.Text = text;
			if (CommonStorage.License.Special.ModelPreview && CommonStorage.Params.ShowModelPreview)
			{
				ModelViewer.ShowModelPreview(GetSelectedItem());
			}
			cmdok.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	protected override void WndProc(ref Message m)
	{
		if (IsShared && (m.Msg == global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID || m.Msg == global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID_MULTI))
		{
			if (m.Msg == global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID_MULTI)
			{
				bUseMapping = true;
			}
			ItemType itemType = (ItemType)(int)m.WParam;
			int classID = (int)m.LParam;
			if (itemType == ItemType.EXTRA_CLASS_JD)
			{
				bClassJD = true;
				itemType = ItemType.JD_CHARACTER_CLASS_CONFIG;
				classID = eLC.GetClassItemIdByClassId(classID);
			}
			eListCollection eListCollection2 = eLC;
			ITEMPOS iTEMPOS = eListCollection2.FindItemPos(eListCollection2.GetLists(itemType), classID);
			if (iTEMPOS != null)
			{
				newitemlist = iTEMPOS.l;
				newitemindex = iTEMPOS.e;
			}
			else
			{
				newitemlist = -1;
				newitemindex = -1;
			}
			if ((newlistsindices = global::RSGlobal.RSGlobal.CloneArray(eLC.GetLists(itemType)))[0] >= eLC.ListCount)
			{
				IntPtr result = (IntPtr)(-1);
				m.Result = result;
				GC.KeepAlive(this);
				return;
			}
			int num = ((m.Msg == global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYID_MULTI) ? 1 : 0);
			bMultiSelect = (byte)num != 0;
			global::RSGlobal.RSGlobal.ShowWindow(this);
			if (RAE.RSGlobal.antirecurse_SelectItemDialog_WndProc)
			{
				SelectItem();
			}
			RAE.RSGlobal.antirecurse_SelectItemDialog_WndProc = true;
			IntPtr result2 = (IntPtr)1;
			m.Result = result2;
		}
		else if (IsShared && m.Msg == global::RSGlobal.RSGlobal.WM_UDE_SID_SHOW_BYLIST)
		{
			int num2 = (int)m.WParam;
			int num3 = (int)m.LParam;
			eListCollection eListCollection3 = eLC;
			if (num2 >= eListCollection3.ListCount)
			{
				IntPtr result3 = (IntPtr)(-1);
				m.Result = result3;
				GC.KeepAlive(this);
				return;
			}
			ITEMPOS iTEMPOS2 = null;
			int num4 = eListCollection3.FindItemIndexByID(num2, num3);
			if (num4 > -1)
			{
				iTEMPOS2 = new ITEMPOS(num2, num4);
			}
			if (iTEMPOS2 != null)
			{
				newitemlist = iTEMPOS2.l;
				newitemindex = iTEMPOS2.e;
			}
			else
			{
				newitemlist = -1;
				newitemindex = -1;
			}
			newlistsindices = new int[1] { num2 };
			bMultiSelect = false;
			global::RSGlobal.RSGlobal.ShowWindow(this);
			if (RAE.RSGlobal.antirecurse_SelectItemDialog_WndProc)
			{
				SelectItem();
			}
			RAE.RSGlobal.antirecurse_SelectItemDialog_WndProc = true;
			IntPtr result4 = (IntPtr)1;
			m.Result = result4;
		}
		else
		{
			base.WndProc(ref m);
		}
	}

	private void SelectItem()
	{
		items.MultiSelect = bMultiSelect;
		Array.Sort(newlistsindices);
		int[] array = listsindices;
		if (array == null || !RAE.RSGlobal.IsArraysEquals(array, newlistsindices))
		{
			itemlist = -1;
			listsindices = global::RSGlobal.RSGlobal.CloneArray(newlistsindices);
			items.VirtualListSize = 0;
			lists.Items.Clear();
			if ((nint)newlistsindices.LongLength > 2)
			{
				string item = TextStorage.TEXTS._GetText(258, 0, null);
				lists.Items.Add(item);
			}
			int[] array2 = listsindices;
			int num = 0;
			if (0 < (nint)array2.LongLength)
			{
				do
				{
					int num2 = array2[num];
					eList eList2 = eLC.Lists[num2];
					string text = (global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES ? eList2.uListName : eList2.ListName);
					int num3 = num2;
					string text2 = num3.ToString("D3");
					string text3 = ": ";
					lists.Items.Add(string.Concat(text2 + text3, text));
					num++;
				}
				while (num < (nint)array2.LongLength);
			}
		}
		int num4 = newitemlist;
		if (num4 > -1 && itemlist != num4)
		{
			itemlist = num4;
			itemindex = -1;
			newitemlist = -1;
		}
		int num5 = newitemindex;
		if (num5 > -1)
		{
			itemindex = num5;
			newitemindex = -1;
		}
		List<ITEMINFO> shortcuts = Shortcuts;
		if (shortcuts != null && shortcuts.Count != 0)
		{
			int num6 = 0;
			if (0 < Shortcuts.Count)
			{
				while (Shortcuts[num6].pos.l != itemlist || Shortcuts[num6].pos.e != itemindex)
				{
					num6++;
					if (num6 < Shortcuts.Count)
					{
						continue;
					}
					goto IL_02b0;
				}
				lists.SelectedIndex = 0;
				items.Focus();
				items.Items[num6].Selected = true;
				items.Items[num6].EnsureVisible();
				goto IL_038c;
			}
		}
		goto IL_02b0;
		IL_02b0:
		int num7 = itemlist;
		if (num7 > -1)
		{
			selectlist(num7);
			if (items.Items.Count > 0 && itemindex > -1)
			{
				int num8 = items.Items.Count - 1;
				if (itemindex > num8)
				{
					itemindex = 0;
				}
				int index = itemindex;
				items.Items[index].Selected = true;
				int index2 = itemindex;
				items.Items[index2].EnsureVisible();
			}
		}
		if (lists.SelectedIndex == -1)
		{
			lists.SelectedIndex = 0;
		}
		goto IL_038c;
		IL_038c:
		int selectedList = GetSelectedList();
		if (selectedList == SHORTCUTS_INDEX)
		{
			List<ITEMINFO> shortcuts2 = Shortcuts;
			if (shortcuts2 == null || shortcuts2.Count == 0)
			{
				items.VirtualListSize = 0;
				GC.KeepAlive(this);
				return;
			}
			if (Shortcuts.Count != items.VirtualListSize)
			{
				items.VirtualListSize = Shortcuts.Count;
			}
			else
			{
				items.Refresh();
			}
		}
		else
		{
			if (eLC.GetItemsCount(selectedList) != items.VirtualListSize)
			{
				items.VirtualListSize = eLC.GetItemsCount(selectedList);
			}
			else
			{
				items.Refresh();
			}
			items.Focus();
		}
		GC.KeepAlive(this);
	}

	private void ItemsWindow_Shown(object sender, EventArgs e)
	{
		if (LastSelectedList >= eLC.ListCount)
		{
			LastSelectedList = -1;
		}
		ModelViewer.SetOwner(this);
		SelectItem();
	}

	private void items_MouseHover(object sender, EventArgs e)
	{
	}

	private void items_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
	{
		if (!txtfind.Focused)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		if (e.Item == null)
		{
			GC.KeepAlive(this);
			return;
		}
		int selectedList = GetSelectedList();
		int index = e.Item.Index;
		ITEMPOS itemPos = ((selectedList == SHORTCUTS_INDEX) ? Shortcuts[index].pos : new ITEMPOS(selectedList, index));
		if (HINTS.ToolTipWindow != null)
		{
			HINTS.ShowElementToolTip(((Control)sender).Handle, itemPos, IsShopPrice: false, bUnlimited: false, null);
		}
		GC.KeepAlive(this);
	}

	public void SetIcons(ICONS icons)
	{
		items.SmallImageList = icons.imageList;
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
