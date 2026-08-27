using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NpcGenDataEditor;

public class MobsNpcsForm : Form
{
	private new Button AcceptButton;

	private new Button CancelButton;

	private DataGridViewTextBoxColumn Column4;

	private IContainer components = null;

	private Button ContinueMobsSearch;

	private Button ContinueNpcsSearch;

	private Button ContinueResourcesSearch;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;

	private Label label1;

	private Label label2;

	private Label label3;

	private NPCGenEditorLukaForm Main_form;

	private int MainAction;

	private List<NpcMonster> MobsAndNpcs;

	private DataGridView MobsGrid;

	private List<int> MobsSearchIndexes = new List<int>();

	private int MobsSearchPosition;

	private TextBox MobsSearchTextbox;

	private int Monsters;

	private int Npcs;

	private DataGridView NpcsGrid;

	private List<int> NpcsSearchIndexes = new List<int>();

	private int NpcsSearchPosition;

	private TextBox NpcsSearchTextbox;

	private List<NpcMonster> resources;

	private DataGridView ResourcesGrid;

	private List<int> ResourcesSearchIndexes = new List<int>();

	private int ResourcesSearchPosition;

	private TextBox ResourcesSearchTextbox;

	private TabControl tabControl1;

	private TabPage tabPage1;

	private TabPage tabPage2;

	private TabPage tabPage3;

	private int Window;

	public int SetAction
	{
		set
		{
			MainAction = value;
		}
	}

	public int SetWindow
	{
		set
		{
			Window = value;
		}
	}

	public MobsNpcsForm(NPCGenEditorLukaForm fm, List<NpcMonster> ls, List<NpcMonster> rs, int Monsters, int Npcs)
	{
		resources = rs;
		InitializeComponent();
		Main_form = fm;
		MobsAndNpcs = ls;
		this.Monsters = Monsters;
		this.Npcs = Npcs;
		RefreshGrids();
	}

	public void FindRow(int Index, string act)
	{
		switch (act)
		{
		case "Mob":
			tabControl1.SelectedIndex = 0;
			MobsGrid.CurrentCell = MobsGrid.Rows[Index].Cells[1];
			break;
		case "Npc":
			tabControl1.SelectedIndex = 1;
			NpcsGrid.CurrentCell = NpcsGrid.Rows[Index].Cells[1];
			break;
		case "Resource":
			tabControl1.SelectedIndex = 2;
			ResourcesGrid.CurrentCell = ResourcesGrid.Rows[Index].Cells[1];
			break;
		}
	}

	public void RefreshGrids()
	{
		NpcsGrid.ScrollBars = ScrollBars.None;
		MobsGrid.ScrollBars = ScrollBars.None;
		ResourcesGrid.ScrollBars = ScrollBars.None;
		for (int i = 0; i < Monsters; i++)
		{
			MobsGrid.Rows.Add(i + 1, MobsAndNpcs[i].Id, MobsAndNpcs[i].Name);
		}
		for (int j = Monsters; j < Npcs + Monsters; j++)
		{
			NpcsGrid.Rows.Add(j + 1 - Monsters, MobsAndNpcs[j].Id, MobsAndNpcs[j].Name);
		}
		for (int k = 0; k < resources.Count; k++)
		{
			ResourcesGrid.Rows.Add(k + 1, resources[k].Id, resources[k].Name);
		}
		MobsGrid.ScrollBars = ScrollBars.Vertical;
		NpcsGrid.ScrollBars = ScrollBars.Vertical;
		ResourcesGrid.ScrollBars = ScrollBars.Vertical;
	}

	public void RefreshLanguage(int Language)
	{
		switch (Language)
		{
		case 1:
			tabPage1.Text = "Мобы";
			tabPage2.Text = "Нипа";
			tabPage3.Text = "Ресурсы";
			AcceptButton.Text = "Выбрать";
			CancelButton.Text = "Отменить";
			label1.Text = "Поиск:";
			label2.Text = "Поиск:";
			label3.Text = "Поиск:";
			break;
		case 2:
			tabPage1.Text = "Monsters";
			tabPage2.Text = "Npcs";
			tabPage3.Text = "Resources";
			AcceptButton.Text = "Select";
			CancelButton.Text = "Cancel";
			label1.Text = "Search:";
			label2.Text = "Search:";
			label3.Text = "Search:";
			break;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void AcceptButton_Click(object sender, EventArgs e)
	{
		if (tabControl1.SelectedIndex == 0 && Window == 1)
		{
			Main_form.SetId(Convert.ToInt32(MobsGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		}
		else if (tabControl1.SelectedIndex == 0 && Window == 2)
		{
			Main_form.SetId(Convert.ToInt32(MobsGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		}
		else if (tabControl1.SelectedIndex == 1 && Window == 1)
		{
			Main_form.SetId(Convert.ToInt32(NpcsGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		}
		else if (tabControl1.SelectedIndex == 1 && Window == 2)
		{
			Main_form.SetId(Convert.ToInt32(NpcsGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		}
		else if (tabControl1.SelectedIndex == 2 && Window == 1)
		{
			Main_form.SetId(Convert.ToInt32(ResourcesGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		}
		else if (tabControl1.SelectedIndex == 2 && Window == 2)
		{
			Main_form.SetId(Convert.ToInt32(ResourcesGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		}
		Hide();
	}

	private void CancelButton_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void ContinueMobsSearch_Click(object sender, EventArgs e)
	{
		if (MobsSearchIndexes != null && MobsSearchPosition != MobsSearchIndexes.Count)
		{
			MobsGrid.CurrentCell = MobsGrid.Rows[MobsSearchIndexes[MobsSearchPosition]].Cells[1];
			MobsGrid.FirstDisplayedScrollingRowIndex = MobsGrid.Rows[MobsSearchIndexes[MobsSearchPosition]].Index;
			MobsSearchPosition++;
		}
	}

	private void ContinueNpcsSearch_Click(object sender, EventArgs e)
	{
		if (NpcsSearchIndexes != null && NpcsSearchPosition != NpcsSearchIndexes.Count)
		{
			NpcsGrid.CurrentCell = NpcsGrid.Rows[NpcsSearchIndexes[NpcsSearchPosition]].Cells[1];
			NpcsGrid.FirstDisplayedScrollingRowIndex = NpcsGrid.Rows[NpcsSearchIndexes[NpcsSearchPosition]].Index;
			NpcsSearchPosition++;
		}
	}

	private void ContinueResourcesSearch_Click(object sender, EventArgs e)
	{
		if (ResourcesSearchIndexes != null && ResourcesSearchPosition != ResourcesSearchIndexes.Count)
		{
			ResourcesGrid.CurrentCell = ResourcesGrid.Rows[ResourcesSearchIndexes[ResourcesSearchPosition]].Cells[1];
			ResourcesGrid.FirstDisplayedScrollingRowIndex = ResourcesGrid.Rows[ResourcesSearchIndexes[ResourcesSearchPosition]].Index;
			ResourcesSearchPosition++;
		}
	}

	private void InitializeComponent()
	{
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NpcGenDataEditor.MobsNpcsForm));
		this.tabControl1 = new System.Windows.Forms.TabControl();
		this.tabPage1 = new System.Windows.Forms.TabPage();
		this.MobsSearchTextbox = new System.Windows.Forms.TextBox();
		this.ContinueMobsSearch = new System.Windows.Forms.Button();
		this.MobsGrid = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.label1 = new System.Windows.Forms.Label();
		this.tabPage2 = new System.Windows.Forms.TabPage();
		this.NpcsSearchTextbox = new System.Windows.Forms.TextBox();
		this.ContinueNpcsSearch = new System.Windows.Forms.Button();
		this.NpcsGrid = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.label2 = new System.Windows.Forms.Label();
		this.tabPage3 = new System.Windows.Forms.TabPage();
		this.ResourcesSearchTextbox = new System.Windows.Forms.TextBox();
		this.ContinueResourcesSearch = new System.Windows.Forms.Button();
		this.ResourcesGrid = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.label3 = new System.Windows.Forms.Label();
		this.CancelButton = new System.Windows.Forms.Button();
		this.AcceptButton = new System.Windows.Forms.Button();
		this.tabControl1.SuspendLayout();
		this.tabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.MobsGrid).BeginInit();
		this.tabPage2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.NpcsGrid).BeginInit();
		this.tabPage3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.ResourcesGrid).BeginInit();
		base.SuspendLayout();
		this.tabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.tabControl1.Controls.Add(this.tabPage1);
		this.tabControl1.Controls.Add(this.tabPage2);
		this.tabControl1.Controls.Add(this.tabPage3);
		this.tabControl1.Location = new System.Drawing.Point(1, 1);
		this.tabControl1.Name = "tabControl1";
		this.tabControl1.SelectedIndex = 0;
		this.tabControl1.Size = new System.Drawing.Size(364, 493);
		this.tabControl1.TabIndex = 0;
		this.tabPage1.Controls.Add(this.MobsSearchTextbox);
		this.tabPage1.Controls.Add(this.ContinueMobsSearch);
		this.tabPage1.Controls.Add(this.MobsGrid);
		this.tabPage1.Controls.Add(this.label1);
		this.tabPage1.Location = new System.Drawing.Point(4, 22);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage1.Size = new System.Drawing.Size(356, 467);
		this.tabPage1.TabIndex = 0;
		this.tabPage1.Text = "Mobs";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.MobsSearchTextbox.Location = new System.Drawing.Point(48, 445);
		this.MobsSearchTextbox.Name = "MobsSearchTextbox";
		this.MobsSearchTextbox.Size = new System.Drawing.Size(278, 20);
		this.MobsSearchTextbox.TabIndex = 18;
		this.MobsSearchTextbox.Text = "Search:Enter name or ID";
		this.MobsSearchTextbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.MobsSearchTextbox.TextChanged += new System.EventHandler(MobsSearchTextbox_TextChanged);
		this.MobsSearchTextbox.DoubleClick += new System.EventHandler(MobsSearchTextbox_DoubleClick);
		this.ContinueMobsSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.ContinueMobsSearch.Location = new System.Drawing.Point(328, 445);
		this.ContinueMobsSearch.Name = "ContinueMobsSearch";
		this.ContinueMobsSearch.Size = new System.Drawing.Size(26, 20);
		this.ContinueMobsSearch.TabIndex = 17;
		this.ContinueMobsSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.ContinueMobsSearch.UseVisualStyleBackColor = true;
		this.ContinueMobsSearch.Click += new System.EventHandler(ContinueMobsSearch_Click);
		this.MobsGrid.AllowUserToAddRows = false;
		this.MobsGrid.AllowUserToDeleteRows = false;
		this.MobsGrid.AllowUserToResizeColumns = false;
		this.MobsGrid.AllowUserToResizeRows = false;
		this.MobsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.MobsGrid.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.MobsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.MobsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.MobsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.MobsGrid.Columns.AddRange(this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn5);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.MobsGrid.DefaultCellStyle = dataGridViewCellStyle;
		this.MobsGrid.EnableHeadersVisualStyles = false;
		this.MobsGrid.Location = new System.Drawing.Point(0, 0);
		this.MobsGrid.MultiSelect = false;
		this.MobsGrid.Name = "MobsGrid";
		this.MobsGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.MobsGrid.RowHeadersVisible = false;
		this.MobsGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.MobsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.MobsGrid.ShowCellErrors = false;
		this.MobsGrid.ShowCellToolTips = false;
		this.MobsGrid.ShowEditingIcon = false;
		this.MobsGrid.ShowRowErrors = false;
		this.MobsGrid.Size = new System.Drawing.Size(356, 443);
		this.MobsGrid.TabIndex = 15;
		this.MobsGrid.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(MobsGrid_CellMouseDoubleClick);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dataGridViewTextBoxColumn3.DefaultCellStyle = dataGridViewCellStyle2;
		this.dataGridViewTextBoxColumn3.FillWeight = 6.912442f;
		this.dataGridViewTextBoxColumn3.HeaderText = "#";
		this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
		this.dataGridViewTextBoxColumn3.ReadOnly = true;
		this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn3.Width = 45;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(77, 255, 143);
		this.dataGridViewTextBoxColumn4.DefaultCellStyle = dataGridViewCellStyle3;
		this.dataGridViewTextBoxColumn4.FillWeight = 44.7233f;
		this.dataGridViewTextBoxColumn4.HeaderText = "  ID";
		this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
		this.dataGridViewTextBoxColumn4.ReadOnly = true;
		this.dataGridViewTextBoxColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn4.Width = 60;
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
		this.dataGridViewTextBoxColumn5.DefaultCellStyle = dataGridViewCellStyle4;
		this.dataGridViewTextBoxColumn5.HeaderText = "Name";
		this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
		this.dataGridViewTextBoxColumn5.ReadOnly = true;
		this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn5.Width = 250;
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label1.Location = new System.Drawing.Point(1, 447);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(49, 15);
		this.label1.TabIndex = 19;
		this.label1.Text = "Search:";
		this.tabPage2.BackColor = System.Drawing.Color.Transparent;
		this.tabPage2.Controls.Add(this.NpcsSearchTextbox);
		this.tabPage2.Controls.Add(this.ContinueNpcsSearch);
		this.tabPage2.Controls.Add(this.NpcsGrid);
		this.tabPage2.Controls.Add(this.label2);
		this.tabPage2.Location = new System.Drawing.Point(4, 22);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new System.Drawing.Size(356, 467);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "NPCs";
		this.NpcsSearchTextbox.Location = new System.Drawing.Point(48, 445);
		this.NpcsSearchTextbox.Name = "NpcsSearchTextbox";
		this.NpcsSearchTextbox.Size = new System.Drawing.Size(278, 20);
		this.NpcsSearchTextbox.TabIndex = 21;
		this.NpcsSearchTextbox.Text = "Search:Enter name or ID";
		this.NpcsSearchTextbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.NpcsSearchTextbox.TextChanged += new System.EventHandler(NpcsSearchTextbox_TextChanged);
		this.NpcsSearchTextbox.DoubleClick += new System.EventHandler(NpcsSearchTextbox_DoubleClick);
		this.ContinueNpcsSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.ContinueNpcsSearch.Location = new System.Drawing.Point(328, 445);
		this.ContinueNpcsSearch.Name = "ContinueNpcsSearch";
		this.ContinueNpcsSearch.Size = new System.Drawing.Size(26, 20);
		this.ContinueNpcsSearch.TabIndex = 20;
		this.ContinueNpcsSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.ContinueNpcsSearch.UseVisualStyleBackColor = true;
		this.ContinueNpcsSearch.Click += new System.EventHandler(ContinueNpcsSearch_Click);
		this.NpcsGrid.AllowUserToAddRows = false;
		this.NpcsGrid.AllowUserToDeleteRows = false;
		this.NpcsGrid.AllowUserToResizeColumns = false;
		this.NpcsGrid.AllowUserToResizeRows = false;
		this.NpcsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.NpcsGrid.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.NpcsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.NpcsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.NpcsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.NpcsGrid.Columns.AddRange(this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.Column4);
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.NpcsGrid.DefaultCellStyle = dataGridViewCellStyle5;
		this.NpcsGrid.EnableHeadersVisualStyles = false;
		this.NpcsGrid.Location = new System.Drawing.Point(0, 0);
		this.NpcsGrid.MultiSelect = false;
		this.NpcsGrid.Name = "NpcsGrid";
		this.NpcsGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.NpcsGrid.RowHeadersVisible = false;
		this.NpcsGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.NpcsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.NpcsGrid.ShowCellErrors = false;
		this.NpcsGrid.ShowCellToolTips = false;
		this.NpcsGrid.ShowEditingIcon = false;
		this.NpcsGrid.ShowRowErrors = false;
		this.NpcsGrid.Size = new System.Drawing.Size(356, 443);
		this.NpcsGrid.TabIndex = 14;
		this.NpcsGrid.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(NpcsGrid_CellMouseDoubleClick);
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle6;
		this.dataGridViewTextBoxColumn1.FillWeight = 6.912442f;
		this.dataGridViewTextBoxColumn1.HeaderText = "#";
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.dataGridViewTextBoxColumn1.ReadOnly = true;
		this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn1.Width = 45;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(251, 251, 107);
		this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle7;
		this.dataGridViewTextBoxColumn2.FillWeight = 44.7233f;
		this.dataGridViewTextBoxColumn2.HeaderText = "  ID";
		this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		this.dataGridViewTextBoxColumn2.ReadOnly = true;
		this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn2.Width = 60;
		dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(251, 251, 107);
		this.Column4.DefaultCellStyle = dataGridViewCellStyle8;
		this.Column4.HeaderText = "Name";
		this.Column4.Name = "Column4";
		this.Column4.ReadOnly = true;
		this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column4.Width = 250;
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label2.Location = new System.Drawing.Point(1, 447);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(45, 15);
		this.label2.TabIndex = 22;
		this.label2.Text = "Search:";
		this.tabPage3.BackColor = System.Drawing.Color.Transparent;
		this.tabPage3.Controls.Add(this.ResourcesSearchTextbox);
		this.tabPage3.Controls.Add(this.ContinueResourcesSearch);
		this.tabPage3.Controls.Add(this.ResourcesGrid);
		this.tabPage3.Controls.Add(this.label3);
		this.tabPage3.Location = new System.Drawing.Point(4, 22);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
		this.tabPage3.Size = new System.Drawing.Size(356, 467);
		this.tabPage3.TabIndex = 2;
		this.tabPage3.Text = "Resources";
		this.ResourcesSearchTextbox.Location = new System.Drawing.Point(48, 445);
		this.ResourcesSearchTextbox.Name = "ResourcesSearchTextbox";
		this.ResourcesSearchTextbox.Size = new System.Drawing.Size(278, 20);
		this.ResourcesSearchTextbox.TabIndex = 21;
		this.ResourcesSearchTextbox.Text = "Search:Enter name or ID";
		this.ResourcesSearchTextbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.ResourcesSearchTextbox.TextChanged += new System.EventHandler(ResourcesSearchTextbox_TextChanged);
		this.ResourcesSearchTextbox.DoubleClick += new System.EventHandler(ResourcesSearchTextbox_DoubleClick);
		this.ContinueResourcesSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.ContinueResourcesSearch.Location = new System.Drawing.Point(328, 445);
		this.ContinueResourcesSearch.Name = "ContinueResourcesSearch";
		this.ContinueResourcesSearch.Size = new System.Drawing.Size(26, 20);
		this.ContinueResourcesSearch.TabIndex = 20;
		this.ContinueResourcesSearch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.ContinueResourcesSearch.UseVisualStyleBackColor = true;
		this.ContinueResourcesSearch.Click += new System.EventHandler(ContinueResourcesSearch_Click);
		this.ResourcesGrid.AllowUserToAddRows = false;
		this.ResourcesGrid.AllowUserToDeleteRows = false;
		this.ResourcesGrid.AllowUserToResizeColumns = false;
		this.ResourcesGrid.AllowUserToResizeRows = false;
		this.ResourcesGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.ResourcesGrid.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.ResourcesGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.ResourcesGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.ResourcesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.ResourcesGrid.Columns.AddRange(this.dataGridViewTextBoxColumn6, this.dataGridViewTextBoxColumn7, this.dataGridViewTextBoxColumn8);
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.ResourcesGrid.DefaultCellStyle = dataGridViewCellStyle9;
		this.ResourcesGrid.EnableHeadersVisualStyles = false;
		this.ResourcesGrid.Location = new System.Drawing.Point(0, 0);
		this.ResourcesGrid.MultiSelect = false;
		this.ResourcesGrid.Name = "ResourcesGrid";
		this.ResourcesGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.ResourcesGrid.RowHeadersVisible = false;
		this.ResourcesGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.ResourcesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.ResourcesGrid.ShowCellErrors = false;
		this.ResourcesGrid.ShowCellToolTips = false;
		this.ResourcesGrid.ShowEditingIcon = false;
		this.ResourcesGrid.ShowRowErrors = false;
		this.ResourcesGrid.Size = new System.Drawing.Size(356, 443);
		this.ResourcesGrid.TabIndex = 15;
		this.ResourcesGrid.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(ResourcesGrid_CellMouseDoubleClick);
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dataGridViewTextBoxColumn6.DefaultCellStyle = dataGridViewCellStyle10;
		this.dataGridViewTextBoxColumn6.FillWeight = 6.912442f;
		this.dataGridViewTextBoxColumn6.HeaderText = "#";
		this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
		this.dataGridViewTextBoxColumn6.ReadOnly = true;
		this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn6.Width = 45;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(77, 255, 143);
		this.dataGridViewTextBoxColumn7.DefaultCellStyle = dataGridViewCellStyle11;
		this.dataGridViewTextBoxColumn7.FillWeight = 44.7233f;
		this.dataGridViewTextBoxColumn7.HeaderText = "  ID";
		this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
		this.dataGridViewTextBoxColumn7.ReadOnly = true;
		this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn7.Width = 60;
		dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
		this.dataGridViewTextBoxColumn8.DefaultCellStyle = dataGridViewCellStyle12;
		this.dataGridViewTextBoxColumn8.HeaderText = "Name";
		this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
		this.dataGridViewTextBoxColumn8.ReadOnly = true;
		this.dataGridViewTextBoxColumn8.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn8.Width = 250;
		this.label3.AutoSize = true;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label3.Location = new System.Drawing.Point(1, 447);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(45, 15);
		this.label3.TabIndex = 22;
		this.label3.Text = "Search:";
		this.CancelButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.CancelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.CancelButton.Image = (System.Drawing.Image)resources.GetObject("CancelButton.Image");
		this.CancelButton.Location = new System.Drawing.Point(182, 493);
		this.CancelButton.Name = "CancelButton";
		this.CancelButton.Size = new System.Drawing.Size(181, 37);
		this.CancelButton.TabIndex = 2;
		this.CancelButton.Text = "Cancel";
		this.CancelButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CancelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.CancelButton.UseVisualStyleBackColor = true;
		this.CancelButton.Click += new System.EventHandler(CancelButton_Click);
		this.AcceptButton.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.AcceptButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.AcceptButton.Image = (System.Drawing.Image)resources.GetObject("AcceptButton.Image");
		this.AcceptButton.Location = new System.Drawing.Point(2, 493);
		this.AcceptButton.Name = "AcceptButton";
		this.AcceptButton.Size = new System.Drawing.Size(181, 37);
		this.AcceptButton.TabIndex = 1;
		this.AcceptButton.Text = "Choose";
		this.AcceptButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.AcceptButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.AcceptButton.UseVisualStyleBackColor = true;
		this.AcceptButton.Click += new System.EventHandler(AcceptButton_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(366, 531);
		base.Controls.Add(this.CancelButton);
		base.Controls.Add(this.AcceptButton);
		base.Controls.Add(this.tabControl1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "MobsNpcsForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Choose Mobs or Npcs";
		this.tabControl1.ResumeLayout(false);
		this.tabPage1.ResumeLayout(false);
		this.tabPage1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.MobsGrid).EndInit();
		this.tabPage2.ResumeLayout(false);
		this.tabPage2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.NpcsGrid).EndInit();
		this.tabPage3.ResumeLayout(false);
		this.tabPage3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.ResourcesGrid).EndInit();
		base.ResumeLayout(false);
	}

	private void MobsGrid_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		Main_form.SetId(Convert.ToInt32(MobsGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		Hide();
	}

	private void MobsSearchTextbox_DoubleClick(object sender, EventArgs e)
	{
		MobsSearchTextbox.SelectAll();
	}

	private void MobsSearchTextbox_TextChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(MobsSearchTextbox.Text))
		{
			MobsSearchPosition = 0;
			MobsSearchIndexes = (from DataGridViewRow v in MobsGrid.Rows
				where v.Cells[1].Value.ToString().Contains(MobsSearchTextbox.Text) || v.Cells[2].Value.ToString().ToLower().Contains(MobsSearchTextbox.Text.ToLower())
				select v.Index).ToList();
			if (MobsSearchIndexes.Count != 0)
			{
				MobsGrid.CurrentCell = MobsGrid.Rows[MobsSearchIndexes[0]].Cells[1];
				MobsGrid.FirstDisplayedScrollingRowIndex = MobsGrid.Rows[MobsSearchIndexes[0]].Index;
				MobsSearchPosition++;
			}
		}
	}

	private void NpcsGrid_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		Main_form.SetId(Convert.ToInt32(NpcsGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		Hide();
	}

	private void NpcsSearchTextbox_DoubleClick(object sender, EventArgs e)
	{
		NpcsSearchTextbox.SelectAll();
	}

	private void NpcsSearchTextbox_TextChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(NpcsSearchTextbox.Text))
		{
			NpcsSearchPosition = 0;
			NpcsSearchIndexes = (from DataGridViewRow v in NpcsGrid.Rows
				where v.Cells[1].Value.ToString().Contains(NpcsSearchTextbox.Text) || v.Cells[2].Value.ToString().ToLower().Contains(NpcsSearchTextbox.Text.ToLower())
				select v.Index).ToList();
			if (NpcsSearchIndexes.Count != 0)
			{
				NpcsGrid.CurrentCell = NpcsGrid.Rows[NpcsSearchIndexes[0]].Cells[1];
				NpcsGrid.FirstDisplayedScrollingRowIndex = NpcsGrid.Rows[NpcsSearchIndexes[0]].Index;
				NpcsSearchPosition++;
			}
		}
	}

	private void ResourcesGrid_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		Main_form.SetId(Convert.ToInt32(ResourcesGrid.CurrentRow.Cells[1].Value), MainAction, Window);
		Hide();
	}

	private void ResourcesSearchTextbox_DoubleClick(object sender, EventArgs e)
	{
		ResourcesSearchTextbox.SelectAll();
	}

	private void ResourcesSearchTextbox_TextChanged(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(ResourcesSearchTextbox.Text))
		{
			ResourcesSearchPosition = 0;
			ResourcesSearchIndexes = (from DataGridViewRow v in ResourcesGrid.Rows
				where v.Cells[1].Value.ToString().Contains(ResourcesSearchTextbox.Text) || v.Cells[2].Value.ToString().ToLower().Contains(ResourcesSearchTextbox.Text.ToLower())
				select v.Index).ToList();
			if (ResourcesSearchIndexes.Count != 0)
			{
				ResourcesGrid.CurrentCell = ResourcesGrid.Rows[ResourcesSearchIndexes[0]].Cells[1];
				ResourcesGrid.FirstDisplayedScrollingRowIndex = ResourcesGrid.Rows[ResourcesSearchIndexes[0]].Index;
				ResourcesSearchPosition++;
			}
		}
	}
}
