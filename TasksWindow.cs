using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class TasksWindow : Form
{
	public QUEST_INFO[] CachedTasks;

	public TASKS Tasks;

	public CommonStorage CStorage;

	public int currentid;

	public int taskindex;

	private Button cmdCancel;

	private ToolTip toolTip1;

	private Label label1;

	private Button cmdOk;

	private ListView items;

	private ColumnHeader clmID;

	private ColumnHeader clmName;

	private IContainer components;

	public TasksWindow(TASKS ref_Tasks, CommonStorage ref_CStorage, string current_id)
	{
		try
		{
			InitializeComponent();
			CStorage = ref_CStorage;
			Tasks = ref_Tasks;
			CachedTasks = ref_Tasks.GetTasksInfo();
			items.SmallImageList = TASKS.QuestImageList;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			taskindex = 0;
			int num = (currentid = Convert.ToInt32(current_id));
			int num2 = 0;
			QUEST_INFO[] cachedTasks = CachedTasks;
			int num3 = cachedTasks.Length;
			if (0 < num3)
			{
				do
				{
					if (cachedTasks[num2].id != num)
					{
						num2++;
						continue;
					}
					taskindex = num2;
					break;
				}
				while (num2 < num3);
			}
			items.VirtualListSize = cachedTasks.Length;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TasksWindow));
		this.label1 = new System.Windows.Forms.Label();
		this.cmdOk = new System.Windows.Forms.Button();
		this.items = new System.Windows.Forms.ListView();
		this.clmName = new System.Windows.Forms.ColumnHeader();
		this.clmID = new System.Windows.Forms.ColumnHeader();
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.cmdCancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label1.Location = new System.Drawing.Point(-282, 490);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(127, 20);
		this.label1.TabIndex = 2;
		this.label1.Text = "Select or enter ID:";
		this.label1.Visible = false;
		this.cmdOk.AutoSize = true;
		this.cmdOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOk.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOk.Location = new System.Drawing.Point(4, 567);
		this.cmdOk.Name = "cmdOk";
		this.cmdOk.Size = new System.Drawing.Size(169, 38);
		this.cmdOk.TabIndex = 1;
		this.cmdOk.TabStop = false;
		this.cmdOk.Text = "Select [Enter]";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = true;
		this.cmdOk.Click += new System.EventHandler(cmdok_Click);
		this.items.AllowColumnReorder = true;
		this.items.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.items.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.items.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this.clmName, this.clmID });
		this.items.Cursor = System.Windows.Forms.Cursors.Default;
		this.items.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.items.ForeColor = System.Drawing.Color.White;
		this.items.FullRowSelect = true;
		this.items.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.items.HideSelection = false;
		this.items.LabelWrap = false;
		this.items.Location = new System.Drawing.Point(4, 2);
		this.items.Name = "items";
		this.items.ShowGroups = false;
		this.items.Size = new System.Drawing.Size(340, 562);
		this.items.TabIndex = 0;
		this.items.Tag = "-1";
		this.toolTip1.SetToolTip(this.items, "Click 2 times to select");
		this.items.UseCompatibleStateImageBehavior = false;
		this.items.View = System.Windows.Forms.View.Details;
		this.items.VirtualMode = true;
		this.items.ItemMouseHover += new System.Windows.Forms.ListViewItemMouseHoverEventHandler(items_ItemMouseHover);
		this.items.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(items_RetrieveVirtualItem);
		this.items.DoubleClick += new System.EventHandler(items_DoubleClick);
		this.clmName.DisplayIndex = 1;
		this.clmName.Tag = "clmName";
		this.clmName.Text = "Name";
		this.clmName.Width = 261;
		this.clmID.DisplayIndex = 0;
		this.clmID.Tag = "clmID";
		this.clmID.Text = "ID";
		this.clmID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmID.Width = 57;
		this.toolTip1.AutomaticDelay = 1500;
		this.toolTip1.AutoPopDelay = 1500;
		this.toolTip1.InitialDelay = 1500;
		this.toolTip1.ReshowDelay = 1000;
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCancel.Location = new System.Drawing.Point(177, 567);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(167, 38);
		this.cmdCancel.TabIndex = 6;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel [Esc]";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdcancel_Click);
		base.AcceptButton = this.cmdOk;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.CancelButton = this.cmdCancel;
		base.ClientSize = new System.Drawing.Size(348, 607);
		base.Controls.Add(this.cmdOk);
		base.Controls.Add(this.cmdCancel);
		base.Controls.Add(this.items);
		base.Controls.Add(this.label1);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "TasksWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select quest... [Esc — Cancel]";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(TasksWindow_FormClosing);
		base.Shown += new System.EventHandler(TasksWindow_Shown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		doselect();
	}

	private void items_DoubleClick(object sender, EventArgs e)
	{
		doselect();
	}

	private void doselect()
	{
		if (items.SelectedIndices.Count > 0)
		{
			CommonStorage.sarr1 = new string[items.SelectedIndices.Count];
			int num = 0;
			if (0 < (nint)CommonStorage.sarr1.LongLength)
			{
				do
				{
					_ = items.SelectedIndices[num];
					int id = CachedTasks[items.SelectedIndices[num]].id;
					ref string reference = ref CommonStorage.sarr1[num];
					reference = id.ToString();
					num++;
				}
				while (num < (nint)CommonStorage.sarr1.LongLength);
			}
			CommonStorage.sData = CommonStorage.sarr1[0];
			base.DialogResult = DialogResult.OK;
		}
		Close();
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void items_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int itemIndex = e.ItemIndex;
		ListViewItem listViewItem = new ListViewItem();
		listViewItem.UseItemStyleForSubItems = false;
		string name = CachedTasks[itemIndex].name;
		listViewItem.SubItems[0].Text = name;
		int id = CachedTasks[itemIndex].id;
		listViewItem.SubItems.Add(id.ToString());
		Color silver = Color.Silver;
		listViewItem.SubItems[1].ForeColor = silver;
		QUEST_INFO qUEST_INFO = CachedTasks[itemIndex];
		listViewItem.SubItems[0].ForeColor = qUEST_INFO.color;
		listViewItem.ImageIndex = CachedTasks[itemIndex].ImageIndex;
		e.Item = listViewItem;
		GC.KeepAlive(this);
	}

	private void TasksWindow_Shown(object sender, EventArgs e)
	{
		int index = taskindex;
		items.Items[index].Selected = true;
		int index2 = taskindex;
		items.Items[index2].Focused = true;
		int index3 = taskindex;
		items.Items[index3].EnsureVisible();
		GC.KeepAlive(this);
	}

	private void TasksWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (base.DialogResult != DialogResult.OK)
		{
			e.Cancel = true;
			Hide();
		}
	}

	private void items_ItemMouseHover(object sender, ListViewItemMouseHoverEventArgs e)
	{
		int num = Convert.ToInt32(e.Item.SubItems[1].Text);
		if (num > 0)
		{
			TASKS_HINT.ShowTaskToolTip(items, num, CommonStorage.CurrentItemPos);
		}
		else
		{
			TASKS_HINT.ToolTipWindow.Hide();
		}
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
