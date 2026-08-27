using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using sTASKedit.Classes.DataGridView;
using tasks;

namespace sTASKedit;

public class SelectIdWindow : Form
{
	private int CurrentId;

	private int Type;

	private bool Loced = false;

	private bool Scrolling = false;

	public ArrayList ids;

	private List<int> ListIndexes;

	private IContainer components = null;

	private ComboBox comboBox_Lists;

	private Button button_Ok;

	private Button button_Cancel;

	private TextBox textBox_SearchElementId;

	private TextBox textBox_SearchElementName;

	private Label label1;

	private Label label2;

	private CheckBox checkBox_SearchAllLists;

	private DataGridView dataGridView_Props;

	private DataGridViewTextBoxColumn Column_Parameter;

	private DataGridViewTextBoxColumn Column_Value;

	public DataGridView dataGridView_Elements;

	private ToolTip toolTip;

	private DataGridViewTextBoxColumn Column_ElementId;

	private DataGridViewImageColumn Column_ElementIcon;

	private DataGridViewTextBoxColumn Column_ElementName;

	public SelectIdWindow(int currentid, List<int> listindexes, int type = -1)
	{
		InitializeComponent();
		CurrentId = currentid;
		ListIndexes = listindexes;
		Type = type;
		SetLocalization();
		if (Settings.Fields.SelectIdWindow_Size.Width > 0 && Settings.Fields.SelectIdWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectIdWindow_Size;
		}
		dataGridView_Elements.Columns[0].DataPropertyName = "Id";
		dataGridView_Elements.Columns[1].DataPropertyName = "Icon";
		dataGridView_Elements.Columns[2].DataPropertyName = "Name";
		dataGridView_Props.Columns[0].DataPropertyName = "Prop";
		dataGridView_Props.Columns[1].DataPropertyName = "Val";
		if (Type == 2)
		{
			dataGridView_Elements.Columns[1].Width = GlobalProgramData.ElementIconWidth + 1;
			dataGridView_Elements.RowTemplate.Height = GlobalProgramData.ElementIconHeight + 1;
			dataGridView_Elements.Columns[1].Visible = true;
		}
		else
		{
			dataGridView_Elements.Columns[1].Visible = false;
		}
	}

	private void SelectIdWindow_Load(object sender, EventArgs e)
	{
		comboBox_Lists.Items.Clear();
		for (int i = 0; i < ListIndexes.Count; i++)
		{
			int num = ListIndexes[i];
			if (GlobalProgramData.eLC.Version >= 191 && num >= 58)
			{
				num--;
			}
			comboBox_Lists.Items.Add(GlobalProgramData.eLC.Lists[num].ListName + " (" + GlobalProgramData.eLC.Lists[num].elementValues.Length + ")");
		}
		if (comboBox_Lists.Items.Count > 0)
		{
			comboBox_Lists.SelectedIndex = 0;
			dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[0].Cells[0];
			dataGridView_Elements_SelectionChanged(null, null);
			if (CurrentId != 0)
			{
				textBox_SearchElementId.Text = CurrentId.ToString();
			}
			else
			{
				textBox_SearchElementId.Text = GlobalProgramData.SelectId.ToString();
			}
		}
	}

	private void comboBox_Lists_SelectedIndexChanged(object sender, EventArgs e)
	{
		Loced = true;
		int num = ListIndexes[comboBox_Lists.SelectedIndex];
		if (GlobalProgramData.eLC.Version >= 191 && num >= 58)
		{
			num--;
		}
		if (num != GlobalProgramData.eLC.ConversationListIndex)
		{
			List<DGW_Element_Row> list = new List<DGW_Element_Row>();
			list.Add(new DGW_Element_Row("0", GlobalProgramData.GetItemIcon(""), GlobalProgramData.TX(402)));
			if (ListIndexes[comboBox_Lists.SelectedIndex] == 150)
			{
				list.Add(new DGW_Element_Row("-1", GlobalProgramData.GetItemIcon(""), GlobalProgramData.TX(2531)));
			}
			int fieldIndex = -1;
			int fieldIndex2 = -1;
			for (int i = 0; i < GlobalProgramData.eLC.Lists[num].elementFields.Length; i++)
			{
				if (GlobalProgramData.eLC.Lists[num].elementFields[i] == "Name")
				{
					fieldIndex = i;
					break;
				}
			}
			for (int j = 0; j < GlobalProgramData.eLC.Lists[num].elementFields.Length; j++)
			{
				if (GlobalProgramData.eLC.Lists[num].elementFields[j] == "file_icon")
				{
					fieldIndex2 = j;
					break;
				}
			}
			if (GlobalProgramData.eLC.Lists[num].elementFields[0] == "ID")
			{
				for (int k = 0; k < GlobalProgramData.eLC.Lists[num].elementValues.Length; k++)
				{
					if (Type == 2)
					{
						list.Add(new DGW_Element_Row(GlobalProgramData.eLC.GetValue(num, k, 0), GlobalProgramData.GetItemIcon(GlobalProgramData.eLC.GetValue(num, k, fieldIndex2)), GlobalProgramData.eLC.GetValue(num, k, fieldIndex)));
					}
					else
					{
						list.Add(new DGW_Element_Row(GlobalProgramData.eLC.GetValue(num, k, 0), null, GlobalProgramData.eLC.GetValue(num, k, fieldIndex)));
					}
				}
			}
			dataGridView_Elements.DataSource = list;
		}
		Loced = false;
	}

	private void dataGridView_Elements_SelectionChanged(object sender, EventArgs e)
	{
		int num = ListIndexes[comboBox_Lists.SelectedIndex];
		if (GlobalProgramData.eLC.Version >= 191 && num >= 58)
		{
			num--;
		}
		int num2 = dataGridView_Elements.CurrentCell.RowIndex - 1;
		if (ListIndexes[comboBox_Lists.SelectedIndex] == 150)
		{
			num2--;
		}
		int firstDisplayedScrollingRowIndex = dataGridView_Props.FirstDisplayedScrollingRowIndex;
		if (num2 >= 0 && !Loced)
		{
			List<DGW_Prop_Row> list = new List<DGW_Prop_Row>();
			for (int i = 0; i < GlobalProgramData.eLC.Lists[num].elementValues[num2].Length; i++)
			{
				list.Add(new DGW_Prop_Row(GlobalProgramData.eLC.Lists[num].elementFields[i], GlobalProgramData.eLC.GetValue(num, num2, i)));
			}
			dataGridView_Props.DataSource = list;
		}
		else
		{
			dataGridView_Props.DataSource = new List<DGW_Prop_Row>();
		}
		if (firstDisplayedScrollingRowIndex > -1 && num2 > -1 && dataGridView_Props.RowCount > 0)
		{
			dataGridView_Props.FirstDisplayedScrollingRowIndex = firstDisplayedScrollingRowIndex;
		}
	}

	private void dataGridView_Elements_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (!Scrolling && e.ColumnIndex >= 0 && e.ColumnIndex < 3 && e.RowIndex > -1)
		{
			try
			{
				int num = Convert.ToInt32(dataGridView_Elements.Rows[e.RowIndex].Cells[0].Value);
				if (num > 0 && Settings.Fields.EnableShowInfo)
				{
					string text = "";
					string text2 = "";
					((DataGridView)sender).ShowCellToolTips = false;
					if (MainEditor.LoadedElements)
					{
						switch (Type)
						{
						case 0:
							text += GlobalFunctions.ColorClean(GlobalProgramData.GetMonsterNPCMineName(num));
							text2 = text2 + GlobalFunctions.ColorClean(GlobalProgramData.GetMonsterNPCMineProps(num)) + "\n";
							break;
						case 1:
							text += GlobalFunctions.ColorClean(GlobalProgramData.GetTitleName(num));
							text2 = text2 + GlobalFunctions.ColorClean(GlobalProgramData.GetTitleProps(num)) + "\n";
							break;
						case 2:
							text += GlobalFunctions.ColorClean(GlobalProgramData.GetHomeItemName(num));
							text2 = text2 + GlobalFunctions.ColorClean(GlobalProgramData.GetHomeItemProps(num)) + "\n";
							break;
						}
					}
					toolTip.ToolTipTitle = text;
					Point point = Extensions.SetToolTipPos((Control)sender);
					toolTip.Show(text2, (Control)sender, point.X, point.Y);
				}
				return;
			}
			catch
			{
				((DataGridView)sender).ShowCellToolTips = true;
				return;
			}
		}
		((DataGridView)sender).ShowCellToolTips = true;
	}

	private void dataGridView_Elements_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_Elements_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_Elements_MouseMove(object sender, MouseEventArgs e)
	{
		if (Scrolling)
		{
			Scrolling = false;
		}
	}

	private void textBox_SearchElementId_TextChanged(object sender, EventArgs e)
	{
		if (checkBox_SearchAllLists.Checked)
		{
			for (int i = 0; i < ListIndexes.Count; i++)
			{
				int num = 1;
				if (ListIndexes[i] == 150)
				{
					if (textBox_SearchElementId.Text == "-1")
					{
						comboBox_Lists.SelectedIndex = i;
						dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[1].Cells[0];
						dataGridView_Elements_SelectionChanged(null, null);
						break;
					}
					num++;
				}
				int num2 = ListIndexes[i];
				if (GlobalProgramData.eLC.Version >= 191 && num2 >= 58)
				{
					num2--;
				}
				for (int j = 0; j < GlobalProgramData.eLC.Lists[num2].elementValues.Length; j++)
				{
					if (GlobalProgramData.eLC.GetValue(num2, j, 0) == textBox_SearchElementId.Text)
					{
						comboBox_Lists.SelectedIndex = i;
						dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[j + num].Cells[0];
						dataGridView_Elements_SelectionChanged(null, null);
						return;
					}
				}
			}
			return;
		}
		for (int k = 0; k <= dataGridView_Elements.Rows.Count - 1; k++)
		{
			if (dataGridView_Elements.Rows[k].Cells[0].FormattedValue.ToString() == textBox_SearchElementId.Text)
			{
				dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[k].Cells[0];
				dataGridView_Elements_SelectionChanged(null, null);
				break;
			}
		}
	}

	private void textBox_SearchElementName_TextChanged(object sender, EventArgs e)
	{
		if (checkBox_SearchAllLists.Checked)
		{
			int num = 0;
			int selectedIndex = comboBox_Lists.SelectedIndex;
			int num2 = dataGridView_Elements.CurrentCell.RowIndex - 1;
			if (num2 < 0)
			{
				num2 = 0;
			}
			for (int i = selectedIndex; i < ListIndexes.Count; i++)
			{
				int num3 = 1;
				if (ListIndexes[i] == 150)
				{
					if (GlobalProgramData.TX(2531).ToLower().Contains(textBox_SearchElementName.Text.ToLower()))
					{
						comboBox_Lists.SelectedIndex = i;
						dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[1].Cells[0];
						dataGridView_Elements_SelectionChanged(null, null);
						break;
					}
					num3++;
				}
				int num4 = ListIndexes[i];
				if (GlobalProgramData.eLC.Version >= 191 && num4 >= 58)
				{
					num4--;
				}
				int fieldIndex = 0;
				for (int j = 0; j < GlobalProgramData.eLC.Lists[num4].elementFields.Length; j++)
				{
					if (GlobalProgramData.eLC.Lists[num4].elementFields[j] == "Name")
					{
						fieldIndex = j;
						break;
					}
				}
				for (int k = num2; k < GlobalProgramData.eLC.Lists[num4].elementValues.Length; k++)
				{
					if (GlobalProgramData.eLC.GetValue(num4, k, fieldIndex).ToLower().Contains(textBox_SearchElementName.Text.ToLower()))
					{
						comboBox_Lists.SelectedIndex = i;
						dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[k + num3].Cells[0];
						dataGridView_Elements_SelectionChanged(null, null);
						return;
					}
				}
				num2 = 0;
				if (i == ListIndexes.Count - 1 && num == 0)
				{
					num = 1;
					i = -1;
				}
			}
			return;
		}
		int num5 = 0;
		int rowIndex = dataGridView_Elements.CurrentCell.RowIndex;
		for (int l = rowIndex; l <= dataGridView_Elements.Rows.Count - 1; l++)
		{
			if (dataGridView_Elements.Rows[l].Cells[2].FormattedValue.ToString().ToLower().Contains(textBox_SearchElementName.Text.ToLower()))
			{
				dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[l].Cells[2];
				dataGridView_Elements_SelectionChanged(null, null);
				break;
			}
			if (l == dataGridView_Elements.Rows.Count - 1 && num5 == 0)
			{
				num5 = 1;
				l = 0;
			}
		}
	}

	private void textBox_SearchElementId_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			textBox_SearchElementId_TextChanged(null, null);
		}
	}

	private void textBox_SearchElementName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar != '\r')
		{
			return;
		}
		if (checkBox_SearchAllLists.Checked)
		{
			int num = 0;
			int selectedIndex = comboBox_Lists.SelectedIndex;
			int num2 = dataGridView_Elements.CurrentCell.RowIndex;
			if (num2 < 0)
			{
				num2 = 0;
			}
			for (int i = selectedIndex; i < ListIndexes.Count; i++)
			{
				int num3 = ListIndexes[i];
				if (GlobalProgramData.eLC.Version >= 191 && num3 >= 58)
				{
					num3--;
				}
				int fieldIndex = 0;
				for (int j = 0; j < GlobalProgramData.eLC.Lists[num3].elementFields.Length; j++)
				{
					if (GlobalProgramData.eLC.Lists[num3].elementFields[j] == "Name")
					{
						fieldIndex = j;
						break;
					}
				}
				for (int k = num2; k < GlobalProgramData.eLC.Lists[num3].elementValues.Length; k++)
				{
					if (GlobalProgramData.eLC.GetValue(num3, k, fieldIndex).ToLower().Contains(textBox_SearchElementName.Text.ToLower()))
					{
						comboBox_Lists.SelectedIndex = i;
						dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[k + 1].Cells[0];
						dataGridView_Elements_SelectionChanged(null, null);
						return;
					}
				}
				num2 = 0;
				if (i == ListIndexes.Count - 1 && num == 0)
				{
					num = 1;
					i = -1;
				}
			}
			return;
		}
		int num4 = 0;
		int num5 = dataGridView_Elements.CurrentCell.RowIndex + 1;
		for (int l = num5; l <= dataGridView_Elements.Rows.Count - 1; l++)
		{
			if (dataGridView_Elements.Rows[l].Cells[1].FormattedValue.ToString().ToLower().Contains(textBox_SearchElementName.Text.ToLower()))
			{
				dataGridView_Elements.CurrentCell = dataGridView_Elements.Rows[l].Cells[1];
				dataGridView_Elements_SelectionChanged(null, null);
				break;
			}
			if (l == dataGridView_Elements.Rows.Count - 1 && num4 == 0)
			{
				num4 = 1;
				l = 0;
			}
		}
	}

	private void button_Ok_Click(object sender, EventArgs e)
	{
		if (dataGridView_Elements.Rows.Count > 0)
		{
			ArrayList arrayList = new ArrayList();
			ids = new ArrayList();
			arrayList = Extensions.SetIndexesRows(dataGridView_Elements.SelectedCells);
			for (int i = 0; i < arrayList.Count; i++)
			{
				ids.Add(dataGridView_Elements.Rows[Convert.ToInt32(arrayList[i])].Cells[0].Value);
			}
			base.DialogResult = DialogResult.OK;
		}
		Close();
	}

	private void button_Cancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void SelectIdWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (dataGridView_Elements.Rows.Count > 0)
		{
			GlobalProgramData.SelectId = Convert.ToInt32(dataGridView_Elements.Rows[dataGridView_Elements.CurrentCell.RowIndex].Cells[0].Value);
		}
	}

	private void SelectIdWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectIdWindow_Size = base.Size;
		}
	}

	private void SetFocus(object sender, EventArgs e)
	{
		if (Form.ActiveForm == this)
		{
			((Control)sender).Focus();
		}
	}

	public void SetLocalization()
	{
		Text = GlobalProgramData.TX(6039);
		Column_ElementId.HeaderText = GlobalProgramData.TX(6040);
		Column_ElementName.HeaderText = GlobalProgramData.TX(6025);
		Column_Parameter.HeaderText = GlobalProgramData.TX(6049);
		Column_Value.HeaderText = GlobalProgramData.TX(6050);
		label1.Text = GlobalProgramData.TX(6026);
		label2.Text = GlobalProgramData.TX(6027);
		checkBox_SearchAllLists.Text = GlobalProgramData.TX(6048);
		button_Ok.Text = GlobalProgramData.TX(6001);
		button_Cancel.Text = GlobalProgramData.TX(6002);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.comboBox_Lists = new System.Windows.Forms.ComboBox();
		this.dataGridView_Elements = new System.Windows.Forms.DataGridView();
		this.Column_ElementId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_ElementIcon = new System.Windows.Forms.DataGridViewImageColumn();
		this.Column_ElementName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.textBox_SearchElementId = new System.Windows.Forms.TextBox();
		this.textBox_SearchElementName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.checkBox_SearchAllLists = new System.Windows.Forms.CheckBox();
		this.dataGridView_Props = new System.Windows.Forms.DataGridView();
		this.Column_Parameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Elements).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Props).BeginInit();
		base.SuspendLayout();
		this.comboBox_Lists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_Lists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_Lists.FormattingEnabled = true;
		this.comboBox_Lists.Location = new System.Drawing.Point(12, 12);
		this.comboBox_Lists.Name = "comboBox_Lists";
		this.comboBox_Lists.Size = new System.Drawing.Size(630, 21);
		this.comboBox_Lists.TabIndex = 999;
		this.comboBox_Lists.SelectedIndexChanged += new System.EventHandler(comboBox_Lists_SelectedIndexChanged);
		this.dataGridView_Elements.AllowUserToAddRows = false;
		this.dataGridView_Elements.AllowUserToDeleteRows = false;
		this.dataGridView_Elements.AllowUserToResizeColumns = false;
		this.dataGridView_Elements.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.dataGridView_Elements.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_Elements.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Elements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_Elements.Columns.AddRange(this.Column_ElementId, this.Column_ElementIcon, this.Column_ElementName);
		this.dataGridView_Elements.Location = new System.Drawing.Point(12, 41);
		this.dataGridView_Elements.Name = "dataGridView_Elements";
		this.dataGridView_Elements.ReadOnly = true;
		this.dataGridView_Elements.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Elements.RowHeadersVisible = false;
		this.dataGridView_Elements.RowTemplate.Height = 18;
		this.dataGridView_Elements.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Elements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_Elements.Size = new System.Drawing.Size(312, 220);
		this.dataGridView_Elements.TabIndex = 1;
		this.dataGridView_Elements.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Elements_CellMouseEnter);
		this.dataGridView_Elements.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Elements_CellMouseLeave);
		this.dataGridView_Elements.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_Elements_Scroll);
		this.dataGridView_Elements.SelectionChanged += new System.EventHandler(dataGridView_Elements_SelectionChanged);
		this.dataGridView_Elements.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_Elements.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_Elements_MouseMove);
		this.Column_ElementId.HeaderText = "Element \u00a0Id";
		this.Column_ElementId.Name = "Column_ElementId";
		this.Column_ElementId.ReadOnly = true;
		this.Column_ElementId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_ElementId.Width = 60;
		this.Column_ElementIcon.HeaderText = "";
		this.Column_ElementIcon.Name = "Column_ElementIcon";
		this.Column_ElementIcon.ReadOnly = true;
		this.Column_ElementIcon.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column_ElementIcon.Width = 20;
		this.Column_ElementName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_ElementName.HeaderText = "Name";
		this.Column_ElementName.Name = "Column_ElementName";
		this.Column_ElementName.ReadOnly = true;
		this.Column_ElementName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Ok.Location = new System.Drawing.Point(11, 355);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(150, 23);
		this.button_Ok.TabIndex = 2;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Cancel.Location = new System.Drawing.Point(175, 355);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(150, 23);
		this.button_Cancel.TabIndex = 3;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.textBox_SearchElementId.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_SearchElementId.Location = new System.Drawing.Point(124, 269);
		this.textBox_SearchElementId.Name = "textBox_SearchElementId";
		this.textBox_SearchElementId.Size = new System.Drawing.Size(200, 20);
		this.textBox_SearchElementId.TabIndex = 4;
		this.textBox_SearchElementId.TextChanged += new System.EventHandler(textBox_SearchElementId_TextChanged);
		this.textBox_SearchElementId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox_SearchElementId_KeyPress);
		this.textBox_SearchElementName.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_SearchElementName.Location = new System.Drawing.Point(124, 298);
		this.textBox_SearchElementName.Name = "textBox_SearchElementName";
		this.textBox_SearchElementName.Size = new System.Drawing.Size(200, 20);
		this.textBox_SearchElementName.TabIndex = 5;
		this.textBox_SearchElementName.TextChanged += new System.EventHandler(textBox_SearchElementName_TextChanged);
		this.textBox_SearchElementName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox_SearchElementName_KeyPress);
		this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(8, 273);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(71, 13);
		this.label1.TabIndex = 6;
		this.label1.Text = "Search By Id:";
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(8, 302);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(90, 13);
		this.label2.TabIndex = 7;
		this.label2.Text = "Search By Name:";
		this.checkBox_SearchAllLists.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.checkBox_SearchAllLists.AutoSize = true;
		this.checkBox_SearchAllLists.Checked = true;
		this.checkBox_SearchAllLists.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkBox_SearchAllLists.Location = new System.Drawing.Point(12, 330);
		this.checkBox_SearchAllLists.Name = "checkBox_SearchAllLists";
		this.checkBox_SearchAllLists.Size = new System.Drawing.Size(115, 17);
		this.checkBox_SearchAllLists.TabIndex = 8;
		this.checkBox_SearchAllLists.Text = "Search On All Lists";
		this.checkBox_SearchAllLists.UseVisualStyleBackColor = true;
		this.dataGridView_Props.AllowUserToAddRows = false;
		this.dataGridView_Props.AllowUserToDeleteRows = false;
		this.dataGridView_Props.AllowUserToResizeColumns = false;
		this.dataGridView_Props.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataGridView_Props.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_Props.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Props.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_Props.Columns.AddRange(this.Column_Parameter, this.Column_Value);
		this.dataGridView_Props.Location = new System.Drawing.Point(330, 41);
		this.dataGridView_Props.Name = "dataGridView_Props";
		this.dataGridView_Props.ReadOnly = true;
		this.dataGridView_Props.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Props.RowHeadersVisible = false;
		this.dataGridView_Props.RowTemplate.Height = 18;
		this.dataGridView_Props.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Props.Size = new System.Drawing.Size(312, 336);
		this.dataGridView_Props.TabIndex = 9;
		this.dataGridView_Props.MouseEnter += new System.EventHandler(SetFocus);
		this.Column_Parameter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column_Parameter.HeaderText = "Parameter";
		this.Column_Parameter.Name = "Column_Parameter";
		this.Column_Parameter.ReadOnly = true;
		this.Column_Parameter.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_Parameter.Width = 61;
		this.Column_Value.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_Value.HeaderText = "Value";
		this.Column_Value.Name = "Column_Value";
		this.Column_Value.ReadOnly = true;
		this.Column_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.toolTip.AutoPopDelay = 90000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.toolTip.UseAnimation = false;
		this.toolTip.UseFading = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(654, 389);
		base.Controls.Add(this.dataGridView_Props);
		base.Controls.Add(this.checkBox_SearchAllLists);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.textBox_SearchElementName);
		base.Controls.Add(this.textBox_SearchElementId);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.dataGridView_Elements);
		base.Controls.Add(this.comboBox_Lists);
		this.MinimumSize = new System.Drawing.Size(670, 428);
		base.Name = "SelectIdWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectMonsterNPCMineIdWindow";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SelectIdWindow_FormClosing);
		base.Load += new System.EventHandler(SelectIdWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectIdWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Elements).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Props).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
