using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;
using UdE;

public class ModelSelector : Form
{
	public static CommonStorage CStorage;

	public static MODEL_VIEWER ModelViewer;

	public static PCK_LIST PCKs;

	public static ItemsToolTip ItemsToolTip1;

	public DialogResult dialogResult;

	public string currentPath;

	public int currentIndex;

	public int l;

	public ItemType listType;

	public GENDER gender;

	public bool dontrefresh = false;

	private ColumnHeader clmNum;

	private ComboBox cmbGender;

	private ContextMenuStrip contextMenuStrip_Items;

	private ToolStripMenuItem mnuOk;

	private ToolStripMenuItem mnuGoToItem;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem mnuCopyPath;

	private ToolStripMenuItem mnuGoToPath;

	private Button cmdHelp;

	private CheckBox chkOnlyFreeModels;

	private ToolTip toolTip;

	private TextBox txtFind;

	private Button cmdFindNext;

	private ComboBox cmbPCKs;

	private ListView lwPaths;

	private ColumnHeader clmName;

	private ColumnHeader clmID;

	private ColumnHeader clmPath;

	private ColumnHeader clmUses;

	private Button cmdOk;

	private Button cmdCancel;

	private TableLayoutPanel tableLayoutPanel1;

	private GroupBox groupBox1;

	private IContainer components;

	private string PrevShowedPath;

	private string PathUnderCursor;

	public ModelSelector()
	{
		try
		{
			InitializeComponent();
			global::RSGlobal.RSGlobal.SetDoubleBuffered(lwPaths, value: true);
			PCKs = MODEL_VIEWER.PCKs;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			string text = TextStorage.TEXTS._GetText(681, 0, null);
			txtFind.Text = text;
			GC.KeepAlive(this);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	public void RefreshPckList()
	{
		dontrefresh = true;
		cmbPCKs.Items.Clear();
		ComboBox.ObjectCollection items = cmbPCKs.Items;
		object[] pckNames = PCKs.GetPckNames();
		items.AddRange(pckNames);
		cmbPCKs.Text = ModelViewer.pck_name;
		dontrefresh = false;
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModelSelector));
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.chkOnlyFreeModels = new System.Windows.Forms.CheckBox();
		this.cmdHelp = new System.Windows.Forms.Button();
		this.cmbGender = new System.Windows.Forms.ComboBox();
		this.cmbPCKs = new System.Windows.Forms.ComboBox();
		this.txtFind = new System.Windows.Forms.TextBox();
		this.cmdFindNext = new System.Windows.Forms.Button();
		this.lwPaths = new System.Windows.Forms.ListView();
		this.clmName = new System.Windows.Forms.ColumnHeader();
		this.clmNum = new System.Windows.Forms.ColumnHeader();
		this.clmPath = new System.Windows.Forms.ColumnHeader();
		this.clmID = new System.Windows.Forms.ColumnHeader();
		this.clmUses = new System.Windows.Forms.ColumnHeader();
		this.contextMenuStrip_Items = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.mnuOk = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuGoToItem = new System.Windows.Forms.ToolStripMenuItem();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.mnuCopyPath = new System.Windows.Forms.ToolStripMenuItem();
		this.mnuGoToPath = new System.Windows.Forms.ToolStripMenuItem();
		this.cmdOk = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.groupBox1.SuspendLayout();
		this.contextMenuStrip_Items.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.groupBox1.Controls.Add(this.chkOnlyFreeModels);
		this.groupBox1.Controls.Add(this.cmdHelp);
		this.groupBox1.Controls.Add(this.cmbGender);
		this.groupBox1.Controls.Add(this.cmbPCKs);
		this.groupBox1.Controls.Add(this.txtFind);
		this.groupBox1.Controls.Add(this.cmdFindNext);
		this.groupBox1.Location = new System.Drawing.Point(3, -3);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(783, 40);
		this.groupBox1.TabIndex = 80;
		this.groupBox1.TabStop = false;
		this.chkOnlyFreeModels.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkOnlyFreeModels.AutoSize = true;
		this.chkOnlyFreeModels.Location = new System.Drawing.Point(635, 14);
		this.chkOnlyFreeModels.Name = "chkOnlyFreeModels";
		this.chkOnlyFreeModels.Size = new System.Drawing.Size(113, 17);
		this.chkOnlyFreeModels.TabIndex = 143;
		this.chkOnlyFreeModels.Text = "Only free models";
		this.chkOnlyFreeModels.UseVisualStyleBackColor = true;
		this.chkOnlyFreeModels.CheckedChanged += new System.EventHandler(chkOnlyFreeModels_CheckedChanged);
		this.cmdHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdHelp.Image = (System.Drawing.Image)resources.GetObject("cmdHelp.Image");
		this.cmdHelp.Location = new System.Drawing.Point(753, 12);
		this.cmdHelp.Name = "cmdHelp";
		this.cmdHelp.Size = new System.Drawing.Size(28, 22);
		this.cmdHelp.TabIndex = 138;
		this.cmdHelp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdHelp.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdHelp.UseVisualStyleBackColor = true;
		this.cmdHelp.Click += new System.EventHandler(cmdHelp_Click);
		this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGender.Enabled = false;
		this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbGender.FormattingEnabled = true;
		this.cmbGender.Items.AddRange(new object[2] { "Male", "Female" });
		this.cmbGender.Location = new System.Drawing.Point(113, 12);
		this.cmbGender.Name = "cmbGender";
		this.cmbGender.Size = new System.Drawing.Size(102, 21);
		this.cmbGender.TabIndex = 141;
		this.cmbGender.SelectedIndexChanged += new System.EventHandler(cmbGender_SelectedIndexChanged);
		this.cmbPCKs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPCKs.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbPCKs.FormattingEnabled = true;
		this.cmbPCKs.Location = new System.Drawing.Point(5, 12);
		this.cmbPCKs.Name = "cmbPCKs";
		this.cmbPCKs.Size = new System.Drawing.Size(102, 21);
		this.cmbPCKs.TabIndex = 139;
		this.cmbPCKs.SelectedIndexChanged += new System.EventHandler(cmbPCKs_SelectedIndexChanged);
		this.txtFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtFind.BackColor = System.Drawing.Color.White;
		this.txtFind.Location = new System.Drawing.Point(222, 12);
		this.txtFind.Name = "txtFind";
		this.txtFind.Size = new System.Drawing.Size(332, 22);
		this.txtFind.TabIndex = 136;
		this.txtFind.Text = "Search: # or path or ID or name";
		this.txtFind.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtFind, "Leave the field empty to go to the next unused model");
		this.txtFind.Click += new System.EventHandler(txtFind_Click);
		this.txtFind.TextChanged += new System.EventHandler(txtFind_TextChanged);
		this.txtFind.Enter += new System.EventHandler(txtFind_Enter);
		this.txtFind.Leave += new System.EventHandler(txtFind_Leave);
		this.cmdFindNext.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdFindNext.Image = (System.Drawing.Image)resources.GetObject("cmdFindNext.Image");
		this.cmdFindNext.Location = new System.Drawing.Point(557, 12);
		this.cmdFindNext.Name = "cmdFindNext";
		this.cmdFindNext.Size = new System.Drawing.Size(28, 22);
		this.cmdFindNext.TabIndex = 137;
		this.cmdFindNext.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdFindNext.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdFindNext.UseVisualStyleBackColor = true;
		this.cmdFindNext.Click += new System.EventHandler(cmdFindNext_Click);
		this.lwPaths.AllowColumnReorder = true;
		this.lwPaths.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.lwPaths.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.lwPaths.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lwPaths.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this.clmName, this.clmNum, this.clmPath, this.clmID, this.clmUses });
		this.lwPaths.ContextMenuStrip = this.contextMenuStrip_Items;
		this.lwPaths.Cursor = System.Windows.Forms.Cursors.Default;
		this.lwPaths.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lwPaths.ForeColor = System.Drawing.Color.White;
		this.lwPaths.FullRowSelect = true;
		this.lwPaths.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.lwPaths.HideSelection = false;
		this.lwPaths.LabelWrap = false;
		this.lwPaths.Location = new System.Drawing.Point(3, 39);
		this.lwPaths.MultiSelect = false;
		this.lwPaths.Name = "lwPaths";
		this.lwPaths.ShowGroups = false;
		this.lwPaths.ShowItemToolTips = true;
		this.lwPaths.Size = new System.Drawing.Size(783, 500);
		this.lwPaths.TabIndex = 113;
		this.lwPaths.Tag = "-1";
		this.lwPaths.UseCompatibleStateImageBehavior = false;
		this.lwPaths.View = System.Windows.Forms.View.Details;
		this.lwPaths.VirtualMode = true;
		this.lwPaths.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(lwPaths_RetrieveVirtualItem);
		this.lwPaths.SelectedIndexChanged += new System.EventHandler(lwPaths_SelectedIndexChanged);
		this.lwPaths.DoubleClick += new System.EventHandler(lwPaths_DoubleClick);
		this.lwPaths.MouseHover += new System.EventHandler(lwPaths_MouseHover);
		this.lwPaths.MouseMove += new System.Windows.Forms.MouseEventHandler(lwPaths_MouseMove);
		this.clmName.DisplayIndex = 2;
		this.clmName.Tag = "clmName";
		this.clmName.Text = "Name";
		this.clmName.Width = 220;
		this.clmNum.DisplayIndex = 0;
		this.clmNum.Text = "#";
		this.clmPath.DisplayIndex = 1;
		this.clmPath.Tag = "clmPath";
		this.clmPath.Text = "Path";
		this.clmPath.Width = 385;
		this.clmID.Tag = "clmID";
		this.clmID.Text = "ID";
		this.clmID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmID.Width = 57;
		this.clmUses.Tag = "clmUses";
		this.clmUses.Text = "Uses";
		this.clmUses.Width = 40;
		this.contextMenuStrip_Items.Items.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.mnuOk, this.mnuGoToItem, this.toolStripSeparator1, this.mnuCopyPath, this.mnuGoToPath });
		this.contextMenuStrip_Items.Name = "contextMenuStrip_Items";
		this.contextMenuStrip_Items.Size = new System.Drawing.Size(232, 98);
		this.contextMenuStrip_Items.Opening += new System.ComponentModel.CancelEventHandler(contextMenuStrip_Items_Opening);
		this.mnuOk.Image = (System.Drawing.Image)resources.GetObject("mnuOk.Image");
		this.mnuOk.Name = "mnuOk";
		this.mnuOk.Size = new System.Drawing.Size(231, 22);
		this.mnuOk.Text = "Select model";
		this.mnuOk.Click += new System.EventHandler(mnuOk_Click);
		this.mnuGoToItem.Image = (System.Drawing.Image)resources.GetObject("mnuGoToItem.Image");
		this.mnuGoToItem.Name = "mnuGoToItem";
		this.mnuGoToItem.Size = new System.Drawing.Size(231, 22);
		this.mnuGoToItem.Text = "Go to this item";
		this.mnuGoToItem.Visible = false;
		this.mnuGoToItem.Click += new System.EventHandler(mnuGoToItem_Click);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		this.toolStripSeparator1.Size = new System.Drawing.Size(228, 6);
		this.mnuCopyPath.Image = (System.Drawing.Image)resources.GetObject("mnuCopyPath.Image");
		this.mnuCopyPath.Name = "mnuCopyPath";
		this.mnuCopyPath.Size = new System.Drawing.Size(231, 22);
		this.mnuCopyPath.Text = "Copy path to clipboard";
		this.mnuCopyPath.Click += new System.EventHandler(mnuCopyPath_Click);
		this.mnuGoToPath.Name = "mnuGoToPath";
		this.mnuGoToPath.Size = new System.Drawing.Size(231, 22);
		this.mnuGoToPath.Text = "Go to this path in PCKModule";
		this.mnuGoToPath.Visible = false;
		this.cmdOk.AutoSize = true;
		this.cmdOk.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdOk.Enabled = false;
		this.cmdOk.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOk.Location = new System.Drawing.Point(3, 3);
		this.cmdOk.Name = "cmdOk";
		this.cmdOk.Size = new System.Drawing.Size(388, 42);
		this.cmdOk.TabIndex = 114;
		this.cmdOk.TabStop = false;
		this.cmdOk.Text = "Select [Enter]";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = true;
		this.cmdOk.Click += new System.EventHandler(cmdOk_Click);
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Dock = System.Windows.Forms.DockStyle.Fill;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCancel.Location = new System.Drawing.Point(397, 3);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(388, 42);
		this.cmdCancel.TabIndex = 115;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel [Esc]";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tableLayoutPanel1.Controls.Add(this.cmdOk, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.cmdCancel, 1, 0);
		this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 542);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 1;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(788, 48);
		this.tableLayoutPanel1.TabIndex = 116;
		base.AcceptButton = this.cmdOk;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.CancelButton = this.cmdCancel;
		base.ClientSize = new System.Drawing.Size(788, 590);
		base.Controls.Add(this.tableLayoutPanel1);
		base.Controls.Add(this.lwPaths);
		base.Controls.Add(this.groupBox1);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.MinimizeBox = false;
		base.Name = "ModelSelector";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Select model";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(ModelSelector_FormClosing);
		base.Load += new System.EventHandler(ModelSelector_Load);
		base.Shown += new System.EventHandler(ModelSelector_Shown);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.contextMenuStrip_Items.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void RefreshModels()
	{
		int modelsCount = ModelViewer.GetModelsCount();
		if (modelsCount > -1)
		{
			if (modelsCount != lwPaths.VirtualListSize)
			{
				lwPaths.VirtualListSize = modelsCount;
			}
			else
			{
				lwPaths.Refresh();
			}
		}
		GC.KeepAlive(this);
	}

	private void ModelSelector_Load(object sender, EventArgs e)
	{
		if (MODEL_VIEWER.PCKs != null)
		{
			RefreshModels();
		}
		if (CommonStorage.Params.ShowThumbs)
		{
			ICONS icons = DataFiles.Elements.Icons;
			if (icons != null)
			{
				lwPaths.SmallImageList = icons.imageList;
			}
		}
		GC.KeepAlive(this);
	}

	public DialogResult ShowDialog(Form owner, string path, int l, int e, int f)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			currentPath = PCK.FixPath(path);
		}
		this.l = l;
		eListCollection elements = DataFiles.Elements;
		listType = elements.Lists[l].ListType;
		PrevShowedPath = null;
		dontrefresh = true;
		ItemType itemType = listType;
		int num;
		if (itemType == ItemType.PW_ARMOR_ESSENCE || itemType == ItemType.PW_NEW_ARMOR_ESSENCE || itemType == ItemType.PW_FASHION_ESSENCE || itemType == ItemType.PW_FASHION2_ESSENCE)
		{
			eList eList2 = DataFiles.Elements.Lists[l];
			if (f == eList2.get_fields("realname"))
			{
				num = 1;
				goto IL_00ab;
			}
		}
		num = 0;
		goto IL_00ab;
		IL_00ab:
		if ((byte)num != 0)
		{
			ModelViewer.SetPackage(CommonStorage.AParams.ModelsPckBaseName);
			cmbPCKs.Enabled = false;
			cmbGender.Enabled = true;
			if (l == DataFiles.LI("FASHION_ESSENCE") || l == DataFiles.LI("FASHION2_ESSENCE"))
			{
				int f2 = DataFiles.Elements.Lists[l].get_fields("gender");
				int num2 = (int)(gender = (GENDER)DataFiles.Elements.GetValueI(l, e, f2));
				ModelViewer.SetGender((GENDER)num2, bUpdateCache: true);
			}
			cmbGender.SelectedIndex = (int)gender;
		}
		else
		{
			cmbPCKs.Enabled = true;
			cmbGender.SelectedIndex = -1;
			cmbGender.Enabled = false;
			string package = CommonStorage.AParams.ModelsPckBaseName;
			if (!string.IsNullOrWhiteSpace(currentPath))
			{
				if (currentPath.Contains("\\"))
				{
					package = global::RSGlobal.RSGlobal.GetPathRoot(currentPath);
				}
				ModelViewer.SetPackage(package);
			}
		}
		cmbPCKs.Text = ModelViewer.pck_name;
		dontrefresh = false;
		ModelViewer.SetSource(l, e, f);
		string settingName = "ShowOnlyFreeModels";
		chkOnlyFreeModels.Checked = CommonStorage.Profile.GetSetting(settingName, Default: false);
		if (chkOnlyFreeModels.Checked)
		{
			ModelViewer.FilterPaths();
		}
		if (!MODEL_VIEWER.SKIPreview.IsWindowVisible())
		{
			ModelViewer.Show();
		}
		dialogResult = DialogResult.None;
		ShowDialog(owner);
		return dialogResult;
	}

	private void ModelSelector_Shown(object sender, EventArgs e)
	{
		string modelName = currentPath;
		GENDER modelGender = ModelViewer.GetModelGender(modelName);
		if (modelGender != ModelViewer.gender)
		{
			gender = modelGender;
			ModelViewer.SetGender(modelGender, bUpdateCache: true);
			dontrefresh = true;
			cmbGender.SelectedIndex = (int)gender;
			dontrefresh = false;
			RefreshModels();
		}
		string modelName2 = currentPath;
		int num = ModelViewer.GetModelIndex(modelName2, bContains: false, 0);
		if (num < 0 && currentIndex > -1)
		{
			int num2 = currentIndex;
			num = ((num2 >= lwPaths.VirtualListSize) ? (lwPaths.VirtualListSize - 1) : ((num2 > -1) ? num2 : num));
		}
		if (num > -1)
		{
			SelectRow(num);
		}
		byte b = ((lwPaths.SelectedIndices.Count > 0) ? ((byte)1) : ((byte)0));
		cmdOk.Enabled = b != 0;
		lwPaths.Focus();
		GC.KeepAlive(this);
	}

	private void SelectRow(int index)
	{
		if (index < lwPaths.VirtualListSize)
		{
			lwPaths.Items[index].Selected = true;
			lwPaths.Items[index].Focused = true;
			lwPaths.Items[index].EnsureVisible();
		}
		GC.KeepAlive(this);
	}

	private void cmdClose_Click(object sender, EventArgs e)
	{
		if (lwPaths.SelectedItems.Count > 0)
		{
			CommonStorage.sData = lwPaths.SelectedItems[0].SubItems[0].Text;
		}
		dialogResult = DialogResult.Cancel;
		Hide();
	}

	private void ModelSelector_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (lwPaths.SelectedIndices.Count > 0)
		{
			int index = (currentIndex = lwPaths.SelectedIndices[0]);
			currentPath = ModelViewer.GetModelName(index);
		}
		object value = chkOnlyFreeModels.Checked;
		string settingName = "ShowOnlyFreeModels";
		SettingsClass profile = CommonStorage.Profile;
		profile.SaveSetting(profile.DefaultSection, settingName, value);
		Hide();
		e.Cancel = true;
		GC.KeepAlive(this);
	}

	private void lwPaths_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int num = l;
		e.Item = ModelViewer.CreateListViewItem(e.ItemIndex, num);
		GC.KeepAlive(this);
	}

	private void lwPaths_MouseMove(object sender, MouseEventArgs e)
	{
		ListViewItem itemAt = lwPaths.GetItemAt(e.X, e.Y);
		if (itemAt == null)
		{
			GC.KeepAlive(this);
			return;
		}
		PathUnderCursor = ModelViewer.GetModelName(itemAt.Index);
		if (e.Button == MouseButtons.Right)
		{
			ITEMPOS itemPos = null;
			if (itemAt.Tag != null)
			{
				itemPos = (ITEMPOS)itemAt.Tag;
			}
			if (PrevShowedPath != PathUnderCursor)
			{
				string pathUnderCursor = PathUnderCursor;
				ModelViewer.ShowModelPreview(pathUnderCursor, itemPos, itemAt.Index);
			}
			PrevShowedPath = PathUnderCursor;
		}
	}

	private void lwPaths_SelectedIndexChanged(object sender, EventArgs e)
	{
		ShowModelPreview();
	}

	private void cmdOk_Click(object sender, EventArgs e)
	{
		Done();
	}

	private void Done()
	{
		if (lwPaths.SelectedIndices.Count > 0)
		{
			int index = lwPaths.SelectedIndices[0];
			CommonStorage.sData = ModelViewer.GetModelName(index);
			CommonStorage.iData = cmbGender.SelectedIndex;
			dialogResult = DialogResult.OK;
		}
		Hide();
	}

	private void lwPaths_DoubleClick(object sender, EventArgs e)
	{
		Done();
	}

	private void txtFind_TextChanged(object sender, EventArgs e)
	{
		_ = txtFind.TextLength;
		GC.KeepAlive(this);
	}

	private void cmdFindNext_Click(object sender, EventArgs e)
	{
		int num = 0;
		if (lwPaths.SelectedIndices.Count > 0)
		{
			num = lwPaths.SelectedIndices[0];
		}
		FindNext(num + 1);
	}

	private void FindNext(int start_i)
	{
		List<vITEMPOS> list = null;
		if (MODEL_VIEWER.CurrentPck == null || !MODEL_VIEWER.CurrentPck.FileLoaded)
		{
			return;
		}
		int num = 0;
		int num2 = -1;
		string text = txtFind.Text;
		if (global::RSGlobal.RSGlobal.IsUIntFast(text))
		{
			num = Convert.ToInt32(text);
			if (num > 0 && num < ModelViewer.Paths.Count)
			{
				num2 = num;
				goto IL_020d;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			num2 = ModelViewer.GetModelIndex(text, bContains: true, start_i);
			if (num2 >= 0)
			{
				goto IL_020d;
			}
		}
		int count = ModelViewer.Paths.Count;
		int num3 = start_i;
		if (start_i >= count)
		{
			goto IL_020d;
		}
		while (true)
		{
			string key = ModelViewer.Paths[num3];
			list = null;
			if (string.IsNullOrEmpty(text))
			{
				num2 = ((!MODEL_VIEWER.ModelsCache.ContainsKey(key)) ? num3 : num2);
			}
			else if (MODEL_VIEWER.ModelsCache.TryGetValue(key, out list))
			{
				int count2 = list.Count;
				int num4 = 0;
				if (0 < count2)
				{
					do
					{
						vITEMPOS vITEMPOS2 = list[num4];
						ITEMPOS iTEMPOS = new ITEMPOS(vITEMPOS2.l, vITEMPOS2.e);
						if (DataFiles.Elements.IsItemExist(iTEMPOS))
						{
							if (num > 0)
							{
								if (DataFiles.Elements.getid(iTEMPOS.l, iTEMPOS.e) == num)
								{
									num2 = num3;
									break;
								}
							}
							else if (RAE.RSGlobal.ContainsIgnoreCase(DataFiles.Elements.GetParsedItemName(iTEMPOS), text))
							{
								num2 = num3;
								break;
							}
						}
						num4++;
					}
					while (num4 < count2);
				}
			}
			if (num2 > -1)
			{
				break;
			}
			num3++;
			if (num3 < count)
			{
				continue;
			}
			goto IL_020d;
		}
		goto IL_025d;
		IL_0253:
		GC.KeepAlive(this);
		return;
		IL_020d:
		if (num2 > -1)
		{
			goto IL_025d;
		}
		if (start_i != 0)
		{
			FindNext(0);
		}
		else
		{
			Color backColor = Color.FromArgb(255, 100, 100);
			txtFind.BackColor = backColor;
		}
		goto IL_0253;
		IL_025d:
		Color backColor2 = Color.FromArgb(220, 255, 255);
		txtFind.BackColor = backColor2;
		SelectRow(num2);
		goto IL_0253;
	}

	private void txtFind_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdFindNext;
		string text = TextStorage.TEXTS._GetText(681, 0, null);
		if (txtFind.Text == text)
		{
			txtFind.SelectAll();
		}
		GC.KeepAlive(this);
	}

	private void txtFind_Leave(object sender, EventArgs e)
	{
		base.AcceptButton = cmdOk;
	}

	private void ShowModelPreview()
	{
		if (lwPaths.SelectedIndices.Count > 0)
		{
			cmdOk.Enabled = true;
			int index = lwPaths.SelectedIndices[0];
			string modelName = ModelViewer.GetModelName(index);
			ITEMPOS itemPos = null;
			if (lwPaths.Items[index].Tag != null)
			{
				itemPos = (ITEMPOS)lwPaths.Items[index].Tag;
			}
			ModelViewer.ShowModelPreview(modelName, itemPos, index);
		}
		else
		{
			cmdOk.Enabled = false;
		}
		GC.KeepAlive(this);
	}

	private void cmbGender_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!dontrefresh && cmbGender.SelectedIndex > -1)
		{
			string text = null;
			if (lwPaths.SelectedIndices.Count > 0)
			{
				int index = lwPaths.SelectedIndices[0];
				text = ModelViewer.GetModelName(index);
			}
			int num = (int)(gender = (GENDER)cmbGender.SelectedIndex);
			ModelViewer.SetGender((GENDER)num, bUpdateCache: true);
			RefreshModels();
			if (text != null)
			{
				int modelIndex = ModelViewer.GetModelIndex(text, bContains: false, 0);
				modelIndex = ((modelIndex >= 0) ? modelIndex : 0);
				SelectRow(modelIndex);
			}
			lwPaths.Focus();
			ModelViewer.LastShowedModel = null;
			ShowModelPreview();
		}
	}

	private void cmbPCKs_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!dontrefresh)
		{
			ComboBox comboBox = cmbPCKs;
			ModelViewer.SetPackage(comboBox.Text);
			RefreshModels();
			if (lwPaths.Items.Count > 0)
			{
				SelectRow(0);
			}
			lwPaths.Focus();
			ShowModelPreview();
		}
	}

	private void contextMenuStrip_Items_Opening(object sender, CancelEventArgs e)
	{
		if (lwPaths.SelectedIndices.Count > 0)
		{
			contextMenuStrip_Items.Enabled = true;
			int index = lwPaths.SelectedIndices[0];
			byte b = ((lwPaths.Items[index].Tag != null) ? ((byte)1) : ((byte)0));
			mnuGoToItem.Visible = b != 0;
		}
		else
		{
			contextMenuStrip_Items.Enabled = false;
		}
		GC.KeepAlive(this);
	}

	private void mnuOk_Click(object sender, EventArgs e)
	{
		Done();
	}

	private void mnuGoToItem_Click(object sender, EventArgs e)
	{
		if (lwPaths.SelectedIndices.Count > 0)
		{
			int index = lwPaths.SelectedIndices[0];
			if (lwPaths.Items[index].Tag != null)
			{
				CommonStorage.oData = (ITEMPOS)lwPaths.Items[index].Tag;
				dialogResult = DialogResult.Retry;
				Hide();
			}
		}
	}

	private void mnuCopyPath_Click(object sender, EventArgs e)
	{
		if (lwPaths.SelectedIndices.Count > 0)
		{
			int index = lwPaths.SelectedIndices[0];
			string text = ModelViewer.GetModelName(index);
			if (ModelViewer.model_type == MODEL_TYPE.FASHION)
			{
				text = ModelViewer.ArmorPath + text;
			}
			global::RSGlobal.RSGlobal.CtrlC(text);
		}
		GC.KeepAlive(this);
	}

	private void cmdHelp_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(680, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void txtFind_Click(object sender, EventArgs e)
	{
		string text = TextStorage.TEXTS._GetText(681, 0, null);
		if (txtFind.Text == text)
		{
			txtFind.SelectAll();
		}
		GC.KeepAlive(this);
	}

	private void lwPaths_MouseHover(object sender, EventArgs e)
	{
	}

	private void chkOnlyFreeModels_CheckedChanged(object sender, EventArgs e)
	{
		string text = null;
		if (lwPaths.SelectedIndices.Count > 0)
		{
			int index = lwPaths.SelectedIndices[0];
			text = ModelViewer.GetModelName(index);
		}
		if (chkOnlyFreeModels.Checked)
		{
			ModelViewer.FilterPaths();
		}
		else
		{
			MODEL_VIEWER modelViewer = ModelViewer;
			modelViewer.SetModelType(modelViewer.model_type);
		}
		RefreshModels();
		if (text != null)
		{
			int modelIndex = ModelViewer.GetModelIndex(text, bContains: false, 0);
			modelIndex = ((modelIndex >= 0) ? modelIndex : 0);
			SelectRow(modelIndex);
		}
		lwPaths.Focus();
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
