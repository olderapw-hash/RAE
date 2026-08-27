using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class SkillsWindow : Form
{
	private struct SKILLUSEDBY
	{
		public int e;

		public int level;
	}

	private eListCollection eLC;

	private CommonStorage CStorage;

	private SkillInfo[] SkillArray;

	private SkillsBase SkillsDB;

	private int currentlist;

	private int currentid;

	private SKILLUSEDBY[] SkillUsedBy;

	private Button cmdFind;

	private TextBox txtFind;

	private List<int> SkillFields;

	private Button cmdCancel;

	private ListView skillsbase;

	private ColumnHeader clmSource;

	private ColumnHeader clmID;

	private ListView usedby;

	private ColumnHeader clmUsages;

	private WebBrowser wb;

	private ToolTip toolTip;

	private Label label1;

	private Button cmdOk;

	private NumericUpDown id;

	private ListView skills;

	private ColumnHeader clmsID;

	private ColumnHeader clmName;

	private IContainer components;

	public SkillsWindow(int ref_currentid, int l, SkillsBase ref_SkillsDB, eListCollection ref_eLC, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			currentlist = l;
			eLC = ref_eLC;
			CStorage = ref_CStorage;
			SkillsDB = ref_SkillsDB;
			currentid = ref_currentid;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (ref_eLC != null)
			{
				SkillsBase skillsDB = SkillsDB;
				if (skillsDB != null && skillsDB.Skills != null)
				{
					SkillFields = eLC.GetFieldsWithSkills(currentlist);
					int virtualListSize = eLC.GetItemsCount(currentlist) + 1;
					skillsbase.VirtualListSize = virtualListSize;
					GC.KeepAlive(this);
				}
				else
				{
					TextStorage.TEXTS.ShowErrorMessage(450);
					GC.KeepAlive(this);
				}
			}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SkillsWindow));
		this.label1 = new System.Windows.Forms.Label();
		this.cmdOk = new System.Windows.Forms.Button();
		this.id = new System.Windows.Forms.NumericUpDown();
		this.skills = new System.Windows.Forms.ListView();
		this.clmName = new System.Windows.Forms.ColumnHeader();
		this.clmsID = new System.Windows.Forms.ColumnHeader();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.skillsbase = new System.Windows.Forms.ListView();
		this.clmSource = new System.Windows.Forms.ColumnHeader();
		this.clmID = new System.Windows.Forms.ColumnHeader();
		this.usedby = new System.Windows.Forms.ListView();
		this.clmUsages = new System.Windows.Forms.ColumnHeader();
		this.cmdFind = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.wb = new System.Windows.Forms.WebBrowser();
		this.txtFind = new System.Windows.Forms.TextBox();
		((System.ComponentModel.ISupportInitialize)this.id).BeginInit();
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
		this.cmdOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdOk.AutoSize = true;
		this.cmdOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOk.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(3, 539);
		this.cmdOk.Location = location2;
		this.cmdOk.Name = "cmdOk";
		System.Drawing.Size size2 = new System.Drawing.Size(444, 41);
		this.cmdOk.Size = size2;
		this.cmdOk.TabIndex = 1;
		this.cmdOk.TabStop = false;
		this.cmdOk.Text = "Select [Enter]";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = true;
		this.cmdOk.Click += new System.EventHandler(cmdok_Click);
		this.id.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(-88, 491);
		this.id.Location = location3;
		decimal maximum = new decimal(new int[4] { 999999, 0, 0, 0 });
		this.id.Maximum = maximum;
		this.id.Name = "id";
		System.Drawing.Size size3 = new System.Drawing.Size(100, 25);
		this.id.Size = size3;
		this.id.TabIndex = 5;
		this.id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		decimal value = new decimal(new int[4] { 123, 0, 0, 0 });
		this.id.Value = value;
		this.id.Visible = false;
		this.skills.AllowColumnReorder = true;
		this.skills.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.skills.BackColor = backColor;
		this.skills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.ColumnHeader[] values = new System.Windows.Forms.ColumnHeader[2] { this.clmName, this.clmsID };
		this.skills.Columns.AddRange(values);
		this.skills.Cursor = System.Windows.Forms.Cursors.Default;
		this.skills.Font = new System.Drawing.Font("Arial Unicode MS", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color gold = System.Drawing.Color.Gold;
		this.skills.ForeColor = gold;
		this.skills.FullRowSelect = true;
		this.skills.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.skills.HideSelection = false;
		this.skills.LabelWrap = false;
		System.Drawing.Point location4 = new System.Drawing.Point(263, 30);
		this.skills.Location = location4;
		this.skills.MultiSelect = false;
		this.skills.Name = "skills";
		System.Drawing.Size size4 = new System.Drawing.Size(357, 396);
		this.skills.Size = size4;
		this.skills.TabIndex = 0;
		this.skills.Tag = "-1";
		this.toolTip.SetToolTip(this.skills, "Double click to make a selection");
		this.skills.UseCompatibleStateImageBehavior = false;
		this.skills.View = System.Windows.Forms.View.Details;
		this.skills.VirtualMode = true;
		this.skills.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(skills_RetrieveVirtualItem);
		this.skills.SelectedIndexChanged += new System.EventHandler(skills_SelectedIndexChanged);
		this.skills.DoubleClick += new System.EventHandler(skills_DoubleClick);
		this.skills.Enter += new System.EventHandler(skills_Enter);
		this.skills.MouseMove += new System.Windows.Forms.MouseEventHandler(skills_MouseMove);
		this.clmName.Tag = "clmName";
		this.clmName.Text = "Name";
		this.clmName.Width = 277;
		this.clmsID.Tag = "clmsID";
		this.clmsID.Text = "ID";
		this.clmsID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmsID.Width = 58;
		this.toolTip.AutomaticDelay = 1500;
		this.toolTip.AutoPopDelay = 1500;
		this.toolTip.InitialDelay = 1500;
		this.toolTip.ReshowDelay = 3000;
		this.skillsbase.AllowColumnReorder = true;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.skillsbase.BackColor = backColor2;
		this.skillsbase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.ColumnHeader[] values2 = new System.Windows.Forms.ColumnHeader[2] { this.clmSource, this.clmID };
		this.skillsbase.Columns.AddRange(values2);
		this.skillsbase.Cursor = System.Windows.Forms.Cursors.Default;
		this.skillsbase.Font = new System.Drawing.Font("Arial Unicode MS", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		this.skillsbase.ForeColor = white;
		this.skillsbase.FullRowSelect = true;
		this.skillsbase.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.skillsbase.HideSelection = false;
		this.skillsbase.LabelWrap = false;
		System.Drawing.Point location5 = new System.Drawing.Point(3, 7);
		this.skillsbase.Location = location5;
		this.skillsbase.MultiSelect = false;
		this.skillsbase.Name = "skillsbase";
		System.Drawing.Size size5 = new System.Drawing.Size(254, 419);
		this.skillsbase.Size = size5;
		this.skillsbase.TabIndex = 8;
		this.skillsbase.Tag = "-1";
		this.toolTip.SetToolTip(this.skillsbase, "Select the base (element), from which you need to load skills");
		this.skillsbase.UseCompatibleStateImageBehavior = false;
		this.skillsbase.View = System.Windows.Forms.View.Details;
		this.skillsbase.VirtualMode = true;
		this.skillsbase.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(skillsbase_RetrieveVirtualItem);
		this.skillsbase.SelectedIndexChanged += new System.EventHandler(skillsbase_SelectedIndexChanged);
		this.skillsbase.MouseMove += new System.Windows.Forms.MouseEventHandler(skillsbase_MouseMove);
		this.clmSource.DisplayIndex = 1;
		this.clmSource.Tag = "clmSource";
		this.clmSource.Text = "Skills base from ...";
		this.clmSource.Width = 182;
		this.clmID.DisplayIndex = 0;
		this.clmID.Tag = "clmID";
		this.clmID.Text = "ID";
		this.clmID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.clmID.Width = 48;
		this.usedby.AllowColumnReorder = true;
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.usedby.BackColor = backColor3;
		this.usedby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.ColumnHeader[] values3 = new System.Windows.Forms.ColumnHeader[1] { this.clmUsages };
		this.usedby.Columns.AddRange(values3);
		this.usedby.Cursor = System.Windows.Forms.Cursors.Default;
		this.usedby.Font = new System.Drawing.Font("Arial Unicode MS", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white2 = System.Drawing.Color.White;
		this.usedby.ForeColor = white2;
		this.usedby.FullRowSelect = true;
		this.usedby.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.usedby.LabelWrap = false;
		System.Drawing.Point location6 = new System.Drawing.Point(626, 7);
		this.usedby.Location = location6;
		this.usedby.MultiSelect = false;
		this.usedby.Name = "usedby";
		System.Drawing.Size size6 = new System.Drawing.Size(257, 419);
		this.usedby.Size = size6;
		this.usedby.TabIndex = 9;
		this.usedby.Tag = "-1";
		this.toolTip.SetToolTip(this.usedby, "Double click to go to the selected element");
		this.usedby.UseCompatibleStateImageBehavior = false;
		this.usedby.View = System.Windows.Forms.View.Details;
		this.usedby.VirtualMode = true;
		this.usedby.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(usedby_RetrieveVirtualItem);
		this.usedby.DoubleClick += new System.EventHandler(usedby_DoubleClick);
		this.usedby.MouseMove += new System.Windows.Forms.MouseEventHandler(usedby_MouseMove);
		this.clmUsages.Tag = "clmUsages";
		this.clmUsages.Text = "Used in ...";
		this.clmUsages.Width = 236;
		this.cmdFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdFind.Image = (System.Drawing.Image)resources.GetObject("cmdFind.Image");
		System.Drawing.Point location7 = new System.Drawing.Point(591, 7);
		this.cmdFind.Location = location7;
		this.cmdFind.Name = "cmdFind";
		System.Drawing.Size size7 = new System.Drawing.Size(30, 23);
		this.cmdFind.Size = size7;
		this.cmdFind.TabIndex = 12;
		this.cmdFind.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdFind, "Find next");
		this.cmdFind.UseVisualStyleBackColor = true;
		this.cmdFind.Click += new System.EventHandler(cmdFind_Click);
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location8 = new System.Drawing.Point(453, 539);
		this.cmdCancel.Location = location8;
		this.cmdCancel.Name = "cmdCancel";
		System.Drawing.Size size8 = new System.Drawing.Size(431, 41);
		this.cmdCancel.Size = size8;
		this.cmdCancel.TabIndex = 6;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel [Esc]";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdcancel_Click);
		this.wb.AllowNavigation = false;
		System.Drawing.Point location9 = new System.Drawing.Point(3, 432);
		this.wb.Location = location9;
		System.Drawing.Size minimumSize = new System.Drawing.Size(20, 20);
		this.wb.MinimumSize = minimumSize;
		this.wb.Name = "wb";
		System.Drawing.Size size9 = new System.Drawing.Size(880, 101);
		this.wb.Size = size9;
		this.wb.TabIndex = 10;
		this.wb.Url = new System.Uri("about:blank", System.UriKind.Absolute);
		this.wb.WebBrowserShortcutsEnabled = false;
		this.txtFind.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white3 = System.Drawing.Color.White;
		this.txtFind.BackColor = white3;
		System.Drawing.Point location10 = new System.Drawing.Point(263, 7);
		this.txtFind.Location = location10;
		this.txtFind.Name = "txtFind";
		System.Drawing.Size size10 = new System.Drawing.Size(326, 22);
		this.txtFind.Size = size10;
		this.txtFind.TabIndex = 11;
		this.txtFind.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFind.TextChanged += new System.EventHandler(txtFind_TextChanged);
		this.txtFind.Enter += new System.EventHandler(txtFind_Enter);
		base.AcceptButton = this.cmdOk;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSize = true;
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor4;
		base.CancelButton = this.cmdCancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(887, 584);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value2 = this.cmdFind;
		base.Controls.Add(value2);
		System.Windows.Forms.TextBox value3 = this.txtFind;
		base.Controls.Add(value3);
		System.Windows.Forms.WebBrowser value4 = this.wb;
		base.Controls.Add(value4);
		System.Windows.Forms.ListView value5 = this.usedby;
		base.Controls.Add(value5);
		System.Windows.Forms.ListView value6 = this.skillsbase;
		base.Controls.Add(value6);
		System.Windows.Forms.Button value7 = this.cmdOk;
		base.Controls.Add(value7);
		System.Windows.Forms.Button value8 = this.cmdCancel;
		base.Controls.Add(value8);
		System.Windows.Forms.ListView value9 = this.skills;
		base.Controls.Add(value9);
		System.Windows.Forms.NumericUpDown value10 = this.id;
		base.Controls.Add(value10);
		System.Windows.Forms.Label value11 = this.label1;
		base.Controls.Add(value11);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SkillsWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select skill... [ESC — Exit]";
		base.Load += new System.EventHandler(SkillsWindow_Load);
		base.Shown += new System.EventHandler(SkillsWindow_Shown);
		((System.ComponentModel.ISupportInitialize)this.id).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		doselect();
	}

	private void skills_DoubleClick(object sender, EventArgs e)
	{
		doselect();
	}

	private void doselect()
	{
		if (skills.SelectedIndices.Count > 0)
		{
			int num = SkillArray[skills.SelectedIndices[0]].id;
			CommonStorage.sData = num.ToString();
		}
		base.Visible = false;
	}

	private void SkillsWindow_Load(object sender, EventArgs e)
	{
		if (skillsbase.VirtualListSize == 0)
		{
			Close();
		}
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void skills_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int itemIndex = e.ItemIndex;
		ListViewItem listViewItem = new ListViewItem();
		listViewItem.UseItemStyleForSubItems = false;
		string name = SkillArray[itemIndex].Name;
		listViewItem.SubItems[0].Text = name;
		int num = SkillArray[itemIndex].id;
		listViewItem.SubItems.Add(num.ToString());
		Color silver = Color.Silver;
		listViewItem.SubItems[1].ForeColor = silver;
		e.Item = listViewItem;
		GC.KeepAlive(this);
	}

	private void selectbase(int index)
	{
		skillsbase.Items[index].Selected = true;
		skillsbase.Items[index].Focused = true;
		skillsbase.Items[index].EnsureVisible();
		GC.KeepAlive(this);
	}

	private void selectskill(int index)
	{
		skills.Items[index].Selected = true;
		skills.Items[index].Focused = true;
		skills.Items[index].EnsureVisible();
		GC.KeepAlive(this);
	}

	private void SkillsWindow_Shown(object sender, EventArgs e)
	{
		wb.Document.BackColor = SpecialColors.ItemDark;
		Color white = Color.White;
		wb.Document.ForeColor = white;
		selectbase(0);
		int num = currentid;
		if (num <= 0)
		{
			return;
		}
		int num2 = 0;
		SkillInfo[] skillArray = SkillArray;
		int num3 = skillArray.Length;
		if (0 >= num3)
		{
			return;
		}
		do
		{
			if (skillArray[num2].id != num)
			{
				num2++;
				continue;
			}
			selectskill(num2);
			break;
		}
		while (num2 < num3);
	}

	private void skills_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (skills.SelectedIndices != null && skills.SelectedIndices.Count != 0 && skills.SelectedIndices[0] != -1)
		{
			int num = skills.SelectedIndices[0];
			string value = SkillArray[num].Desciption;
			if (string.IsNullOrWhiteSpace(value))
			{
				value = SkillArray[num].Name;
			}
			string innerHtml = global::RSGlobal.RSGlobal.ToHTML(value, bCutLine: false);
			wb.Document.Body.InnerHtml = innerHtml;
			ref int reference = ref SkillArray[num].id;
			int num2 = 0;
			int num3 = eLC.GetItemsCount(currentlist) - 1;
			if (num3 >= 0)
			{
				int num4 = -1;
				do
				{
					List<int>.Enumerator enumerator = SkillFields.GetEnumerator();
					if (enumerator.MoveNext())
					{
						do
						{
							int current = enumerator.Current;
							int l = currentlist;
							FIELDTYPE fieldType = eLC.GetFieldType(l, num3, current);
							int num5 = ((fieldType == (FIELDTYPE)85 || fieldType == (FIELDTYPE)81 || fieldType == (FIELDTYPE)82 || fieldType == (FIELDTYPE)83 || fieldType == (FIELDTYPE)84 || fieldType == (FIELDTYPE)80) ? 1 : 0);
							if ((byte)num5 == 0)
							{
								continue;
							}
							int num6 = reference;
							if (eLC.GetIDinField(currentlist, num3, current) == num6)
							{
								num2++;
								num4++;
								Array.Resize(ref SkillUsedBy, num2);
								SkillUsedBy[num4].e = num3;
								int num7 = currentlist;
								eListCollection eListCollection2 = eLC;
								FIELD_DATA_TYPE_ENUM data_type = eListCollection2.Lists[num7].FieldDataTypes[current + 1].data_type;
								if (data_type != FIELD_DATA_TYPE_ENUM.Int && data_type != FIELD_DATA_TYPE_ENUM.UInt)
								{
									SkillUsedBy[num4].level = 1;
								}
								else
								{
									SkillUsedBy[num4].level = eListCollection2.GetValueI(num7, num3, current + 1);
								}
								break;
							}
						}
						while (enumerator.MoveNext());
					}
					num3--;
				}
				while (num3 >= 0);
			}
			usedby.VirtualListSize = num2;
			usedby.Refresh();
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void skillsbase_SelectedIndexChanged(object sender, EventArgs e)
	{
		SkillInfo skillInfo = null;
		if (skillsbase.SelectedIndices != null && skillsbase.SelectedIndices.Count != 0 && skillsbase.SelectedIndices[0] != -1)
		{
			int num = skillsbase.SelectedIndices[0];
			skills.VirtualListSize = 0;
			if (num == 0)
			{
				SkillsBase skillsDB = SkillsDB;
				if (skillsDB != null)
				{
					SkillArray = skillsDB.GetSkillArray();
				}
			}
			else
			{
				SkillsBase skillsBase = new SkillsBase();
				int e2 = eLC.GetItemsCount(currentlist) - num;
				List<int>.Enumerator enumerator = SkillFields.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						int current = enumerator.Current;
						int iDinField = eLC.GetIDinField(currentlist, e2, current);
						if (iDinField <= 0)
						{
							continue;
						}
						int l = currentlist;
						FIELDTYPE fieldType = eLC.GetFieldType(l, e2, current);
						int num2 = ((fieldType == (FIELDTYPE)85 || fieldType == (FIELDTYPE)81 || fieldType == (FIELDTYPE)82 || fieldType == (FIELDTYPE)83 || fieldType == (FIELDTYPE)84 || fieldType == (FIELDTYPE)80) ? 1 : 0);
						if ((byte)num2 != 0)
						{
							skillInfo = null;
							if (!skillsBase.Skills.ContainsKey(iDinField) && SkillsDB.Skills.TryGetValue(iDinField, out skillInfo))
							{
								skillsBase.Skills.Add(iDinField, skillInfo);
							}
						}
					}
					while (enumerator.MoveNext());
				}
				SkillArray = skillsBase.GetSkillArray();
			}
			SkillInfo[] skillArray = SkillArray;
			if (skillArray != null)
			{
				skills.VirtualListSize = skillArray.Length;
				string innerHtml = "";
				wb.Document.Body.InnerHtml = innerHtml;
				usedby.VirtualListSize = 0;
			}
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void skillsbase_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int itemIndex = e.ItemIndex;
		ListViewItem listViewItem = new ListViewItem();
		if (itemIndex == 0)
		{
			string text = TextStorage.TEXTS._GetText(438, 0, null);
			listViewItem.Text = text;
			listViewItem.Font = new Font(listViewItem.Font, FontStyle.Bold);
			Color aqua = Color.Aqua;
			listViewItem.ForeColor = aqua;
			string text2 = "—";
			listViewItem.SubItems.Add(text2);
			e.Item = listViewItem;
		}
		else
		{
			int itemIndex2 = eLC.GetItemsCount(currentlist) - itemIndex;
			int listIndex = currentlist;
			eListCollection eListCollection2 = eLC;
			ListViewItem item = eListCollection2.CreateListViewItem(eListCollection2.GetItemInfo(new ITEMPOS(listIndex, itemIndex2), bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst: true);
			e.Item = item;
		}
		GC.KeepAlive(this);
	}

	private void usedby_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
	{
		int e2 = SkillUsedBy[e.ItemIndex].e;
		int listIndex = currentlist;
		eListCollection eListCollection2 = eLC;
		ListViewItem listViewItem = eListCollection2.CreateListViewItem(eListCollection2.GetItemInfo(new ITEMPOS(listIndex, e2), bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true), NameIsFirst: true);
		listViewItem.SubItems.RemoveAt(1);
		object[] array = new object[1];
		int level = SkillUsedBy[e.ItemIndex].level;
		array[0] = level;
		string text = TextStorage.TEXTS._GetText(439, 0, array);
		listViewItem.Text += text;
		e.Item = listViewItem;
		GC.KeepAlive(this);
	}

	private void usedby_DoubleClick(object sender, EventArgs e)
	{
		if (usedby.SelectedIndices.Count != 0)
		{
			ListView listView = usedby;
			CommonStorage.oData = usedby.Items[listView.SelectedIndices[0]].Tag;
			base.Visible = false;
		}
	}

	private void skillsbase_MouseMove(object sender, MouseEventArgs e)
	{
		if (!txtFind.Focused)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		GC.KeepAlive(this);
	}

	private void skills_MouseMove(object sender, MouseEventArgs e)
	{
		if (!txtFind.Focused)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		GC.KeepAlive(this);
	}

	private void usedby_MouseMove(object sender, MouseEventArgs e)
	{
		if (!txtFind.Focused)
		{
			IntPtr handle = base.Handle;
			if (global::RSGlobal.RSGlobal.GetForegroundWindow() == handle && !((Control)sender).Focused)
			{
				((Control)sender).Focus();
			}
		}
		GC.KeepAlive(this);
	}

	private void cmdFind_Click(object sender, EventArgs e)
	{
		if (skillsbase.SelectedIndices != null && skillsbase.SelectedIndices.Count != 0 && skillsbase.SelectedIndices[0] != -1)
		{
			if (skillsbase.SelectedIndices[0] != 0)
			{
				selectbase(0);
			}
			string text = txtFind.Text;
			skills.VirtualListSize = 0;
			SkillInfo[] array = (SkillArray = SkillsDB.GetSkillArray(text));
			skills.VirtualListSize = array.Length;
			string innerHtml = "";
			wb.Document.Body.InnerHtml = innerHtml;
			usedby.VirtualListSize = 0;
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void txtFind_TextChanged(object sender, EventArgs e)
	{
		if (txtFind.TextLength == 0 || txtFind.TextLength >= 3)
		{
			cmdFind_Click(null, null);
		}
	}

	private void skills_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdOk;
	}

	private void txtFind_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdFind;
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
