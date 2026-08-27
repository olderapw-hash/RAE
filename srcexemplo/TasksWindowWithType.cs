using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class TasksWindowWithType : Form
{
	public QUEST_INFO[] CachedTasks;

	public TASKS Tasks;

	public CommonStorage CStorage;

	private Button cmdCancel;

	private ColumnHeader clmType;

	private ToolTip toolTip1;

	private Label label1;

	private ListView items;

	private ColumnHeader clmID;

	private ColumnHeader clmName;

	private IContainer components;

	public TasksWindowWithType(TASKS ref_Tasks, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			CStorage = ref_CStorage;
			Tasks = ref_Tasks;
			QUEST_INFO[] array = (CachedTasks = ref_Tasks.GetTasksInfo());
			items.VirtualListSize = array.Length;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TasksWindowWithType));
		this.label1 = new System.Windows.Forms.Label();
		this.items = new System.Windows.Forms.ListView();
		this.clmName = new System.Windows.Forms.ColumnHeader();
		this.clmID = new System.Windows.Forms.ColumnHeader();
		this.clmType = new System.Windows.Forms.ColumnHeader();
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.cmdCancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location = new System.Drawing.Point(-282, 490);
		this.label1.Location = location;
		this.label1.Name = "label1";
		System.Drawing.Size size = new System.Drawing.Size(189, 20);
		this.label1.Size = size;
		this.label1.TabIndex = 2;
		this.label1.Text = "Select or enter ID:";
		this.label1.Visible = false;
		this.items.AllowColumnReorder = true;
		this.items.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.items.BackColor = backColor;
		this.items.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.ColumnHeader[] values = new System.Windows.Forms.ColumnHeader[3] { this.clmName, this.clmID, this.clmType };
		this.items.Columns.AddRange(values);
		this.items.Cursor = System.Windows.Forms.Cursors.Default;
		this.items.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		this.items.ForeColor = white;
		this.items.FullRowSelect = true;
		this.items.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.items.HideSelection = false;
		this.items.LabelWrap = false;
		System.Drawing.Point location2 = new System.Drawing.Point(4, 2);
		this.items.Location = location2;
		this.items.Name = "items";
		this.items.ShowGroups = false;
		System.Drawing.Size size2 = new System.Drawing.Size(507, 747);
		this.items.Size = size2;
		this.items.TabIndex = 0;
		this.items.Tag = "-1";
		this.toolTip1.SetToolTip(this.items, "Click 2 times to select");
		this.items.UseCompatibleStateImageBehavior = false;
		this.items.View = System.Windows.Forms.View.Details;
		this.items.VirtualMode = true;
		this.items.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(items_RetrieveVirtualItem);
		this.clmName.DisplayIndex = 1;
		this.clmName.Tag = "clmName";
		this.clmName.Text = "Name";
		this.clmName.Width = 261;
		this.clmID.DisplayIndex = 0;
		this.clmID.Tag = "clmID";
		this.clmID.Text = "ID";
		this.clmID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmID.Width = 57;
		this.clmType.Text = "Type:";
		this.clmType.Width = 160;
		this.toolTip1.AutomaticDelay = 1500;
		this.toolTip1.AutoPopDelay = 1500;
		this.toolTip1.InitialDelay = 1500;
		this.toolTip1.ReshowDelay = 1000;
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location3 = new System.Drawing.Point(4, 752);
		this.cmdCancel.Location = location3;
		this.cmdCancel.Name = "cmdCancel";
		System.Drawing.Size size3 = new System.Drawing.Size(507, 38);
		this.cmdCancel.Size = size3;
		this.cmdCancel.TabIndex = 6;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Close";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdcancel_Click);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor2;
		base.CancelButton = this.cmdCancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(515, 792);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value = this.cmdCancel;
		base.Controls.Add(value);
		System.Windows.Forms.ListView value2 = this.items;
		base.Controls.Add(value2);
		System.Windows.Forms.Label value3 = this.label1;
		base.Controls.Add(value3);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "TasksWindowWithType";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Select quest... [Esc — Cancel]";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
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
		int ulType = Tasks.quests[CachedTasks[itemIndex].id].m_ulType;
		string text2;
		if (TASKS.TaskTypes.ContainsKey(ulType))
		{
			string text = "] ";
			text2 = string.Concat(string.Concat("[" + ulType, text), TASKS.TaskTypes[ulType]);
		}
		else
		{
			string text3 = "] UNKNOWN!";
			text2 = string.Concat("[" + ulType, text3);
		}
		listViewItem.SubItems.Add(text2);
		e.Item = listViewItem;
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
