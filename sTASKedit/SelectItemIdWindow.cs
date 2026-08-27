using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using sTASKedit.Classes.DataGridView;
using tasks;

namespace sTASKedit;

public class SelectItemIdWindow : Form
{
	private int CurrentId;

	public bool CommonItem;

	private bool Loced = false;

	private bool Scrolling = false;

	public ArrayList ids;

	private List<int> ListIndexes;

	private IContainer components = null;

	private ComboBox comboBox_ItemsLists;

	private Button button_Ok;

	private Button button_Cancel;

	private TextBox textBox_SearchItemId;

	private TextBox textBox_SearchItemName;

	private Label label1;

	private Label label2;

	private RichTextBox richTextBox_Desc;

	private CheckBox checkBox_SearchAllLists;

	private DataGridView dataGridView_Props;

	private DataGridViewTextBoxColumn Column_Parameter;

	private DataGridViewTextBoxColumn Column_Value;

	private ToolTip toolTip;

	private SplitContainer splitContainer1;

	public DataGridView dataGridView_Items;

	private DataGridViewTextBoxColumn Column_ItemId;

	private DataGridViewImageColumn Column_ItemIcon;

	private DataGridViewTextBoxColumn Column_ItemName;

	public SelectItemIdWindow(int currentid, List<int> listindexes)
	{
		InitializeComponent();
		CurrentId = currentid;
		ListIndexes = listindexes;
		SetLocalization();
		try
		{
			richTextBox_Desc.Font = new Font(GlobalProgramData.PWUIFont.Families[0], 8f, FontStyle.Bold);
		}
		catch
		{
		}
		if (Settings.Fields.SelectItemIdWindow_Size.Width > 0 && Settings.Fields.SelectItemIdWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectItemIdWindow_Size;
		}
		dataGridView_Items.Columns[0].DataPropertyName = "Id";
		dataGridView_Items.Columns[1].DataPropertyName = "Icon";
		dataGridView_Items.Columns[2].DataPropertyName = "Name";
		dataGridView_Props.Columns[0].DataPropertyName = "Prop";
		dataGridView_Props.Columns[1].DataPropertyName = "Val";
		dataGridView_Items.Columns[1].Width = GlobalProgramData.ElementIconWidth + 1;
		dataGridView_Items.RowTemplate.Height = GlobalProgramData.ElementIconHeight + 1;
	}

	private void SelectItemIdWindow_Load(object sender, EventArgs e)
	{
		for (int i = 0; i < ListIndexes.Count; i += 2)
		{
			if (GlobalProgramData.eLC.Version >= ListIndexes[i + 1])
			{
				comboBox_ItemsLists.Items.Add(GlobalProgramData.eLC.Lists[ListIndexes[i]].ListName + " (" + GlobalProgramData.eLC.Lists[ListIndexes[i]].elementValues.Length + ")");
			}
		}
		if (comboBox_ItemsLists.Items.Count > 0)
		{
			comboBox_ItemsLists.SelectedIndex = GlobalProgramData.SelectItemIdWindow_SelectedListIndex;
			dataGridView_Items.CurrentCell = dataGridView_Items.Rows[GlobalProgramData.SelectItemIdWindow_SelectedItemIndex].Cells[0];
			dataGridView_Items_SelectionChanged(null, null);
			if (CurrentId != 0)
			{
				textBox_SearchItemId.Text = CurrentId.ToString();
			}
		}
	}

	private void comboBox_ItemsLists_SelectedIndexChanged(object sender, EventArgs e)
	{
		Loced = true;
		int num = 3;
		int selectedIndex = comboBox_ItemsLists.SelectedIndex;
		num = ListIndexes[selectedIndex * 2];
		if (num == 28)
		{
			CommonItem = false;
		}
		else
		{
			CommonItem = true;
		}
		int num2 = 297;
		if (GlobalProgramData.eLC.Version >= 191 && num2 >= 58)
		{
			num2--;
		}
		if (num != GlobalProgramData.eLC.ConversationListIndex)
		{
			List<DGW_Element_Row> list = new List<DGW_Element_Row>();
			list.Add(new DGW_Element_Row("0", GlobalProgramData.GetItemIcon(""), GlobalProgramData.TX(402)));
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
			if (num != num2)
			{
				for (int j = 0; j < GlobalProgramData.eLC.Lists[num].elementFields.Length; j++)
				{
					string text = GlobalProgramData.eLC.Lists[num].elementFields[j];
					if (text == "file_icon" || text == "file_icon1")
					{
						fieldIndex2 = j;
						break;
					}
				}
			}
			else
			{
				for (int k = 0; k < GlobalProgramData.eLC.Lists[num].elementFields.Length; k++)
				{
					string text2 = GlobalProgramData.eLC.Lists[num].elementFields[k];
					if (text2 == "file_icons_1")
					{
						fieldIndex2 = k;
						break;
					}
				}
			}
			if (GlobalProgramData.eLC.Lists[num].elementFields[0] == "ID")
			{
				for (int l = 0; l < GlobalProgramData.eLC.Lists[num].elementValues.Length; l++)
				{
					list.Add(new DGW_Element_Row(GlobalProgramData.eLC.GetValue(num, l, 0), GlobalProgramData.GetItemIcon(GlobalProgramData.eLC.GetValue(num, l, fieldIndex2)), GlobalProgramData.eLC.GetValue(num, l, fieldIndex)));
				}
			}
			dataGridView_Items.DataSource = list;
		}
		Loced = false;
	}

	private void dataGridView_Items_SelectionChanged(object sender, EventArgs e)
	{
		int num = 3;
		richTextBox_Desc.Text = "";
		richTextBox_Desc.SelectionColor = Color.White;
		int selectedIndex = comboBox_ItemsLists.SelectedIndex;
		num = ListIndexes[selectedIndex * 2];
		int num2 = dataGridView_Items.CurrentCell.RowIndex - 1;
		if (num2 >= 0)
		{
			if (num != GlobalProgramData.eLC.ConversationListIndex && !Loced)
			{
				string text = "";
				if (GlobalProgramData.eLC.Lists[num].elementFields[0] == "ID")
				{
					int fieldIndex = -1;
					for (int i = 0; i < GlobalProgramData.eLC.Lists[num].elementFields.Length; i++)
					{
						if (GlobalProgramData.eLC.Lists[num].elementFields[i] == "proc_type")
						{
							fieldIndex = i;
							break;
						}
					}
					string value = GlobalProgramData.eLC.GetValue(num, num2, fieldIndex);
					if (value != "0" && value != null)
					{
						int result;
						bool flag = int.TryParse(value, out result);
						if ((result & 0x40) != 0)
						{
							text = text + GlobalProgramData.TX(4006) + "\r\n\r\n";
						}
						if ((result & 0x8000) != 0)
						{
							text += GlobalProgramData.TX(4015);
						}
						if ((result & 0x2000) != 0)
						{
							text += GlobalProgramData.TX(4013);
						}
					}
					if (GlobalProgramData.eLC.Version >= 191 && num >= 58)
					{
						num++;
					}
					if (num == 124)
					{
						int num3 = 124;
						if (GlobalProgramData.eLC.Version >= 191 && num3 >= 58)
						{
							num3--;
						}
						string elParamValue = Extensions.GetElParamValue(GlobalProgramData.eLC, num3, num2, "id_skill");
						if (elParamValue != null)
						{
							text = text + GlobalProgramData.GetSkillDesc(Convert.ToInt32(elParamValue)) + "\r\n\r\n";
						}
					}
					if (GlobalProgramData.eLC.Version >= 191 && num >= 58)
					{
						num--;
					}
					if (value != "0" && value != null)
					{
						text += Extensions.DecodingProcType(value);
					}
					text += GlobalProgramData.GetItemDesc(Convert.ToInt32(dataGridView_Items.Rows[num2 + 1].Cells[0].Value));
					richTextBox_Desc.Rtf = mConvert.StringToRTF(text, richTextBox_Desc.ForeColor, richTextBox_Desc.Font);
				}
			}
		}
		else
		{
			richTextBox_Desc.Text = "";
		}
		int firstDisplayedScrollingRowIndex = dataGridView_Props.FirstDisplayedScrollingRowIndex;
		if (num2 >= 0 && !Loced)
		{
			List<DGW_Prop_Row> list = new List<DGW_Prop_Row>();
			for (int j = 0; j < GlobalProgramData.eLC.Lists[num].elementValues[num2].Length; j++)
			{
				list.Add(new DGW_Prop_Row(GlobalProgramData.eLC.Lists[num].elementFields[j], GlobalProgramData.eLC.GetValue(num, num2, j)));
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

	private void dataGridView_Items_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (!Scrolling && e.ColumnIndex >= 0 && e.ColumnIndex < 3 && e.RowIndex > -1)
		{
			try
			{
				int num = Convert.ToInt32(dataGridView_Items.Rows[e.RowIndex].Cells[0].Value);
				if (num > 0 && Settings.Fields.EnableShowInfo)
				{
					string text = "";
					string text2 = "";
					((DataGridView)sender).ShowCellToolTips = false;
					if (MainEditor.LoadedElements)
					{
						text += GlobalFunctions.ColorClean(GlobalProgramData.GetItemName(num));
					}
					text2 += GlobalFunctions.ColorClean(GlobalProgramData.GetItemProps(num, 0u));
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

	private void dataGridView_Items_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_Items_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_Items_MouseMove(object sender, MouseEventArgs e)
	{
		if (Scrolling)
		{
			Scrolling = false;
		}
	}

	private void textBox_SearchItemId_TextChanged(object sender, EventArgs e)
	{
		if (checkBox_SearchAllLists.Checked)
		{
			for (int i = 0; i < ListIndexes.Count; i += 2)
			{
				if (GlobalProgramData.eLC.Version < ListIndexes[i + 1])
				{
					continue;
				}
				int num = ListIndexes[i];
				for (int j = 0; j < GlobalProgramData.eLC.Lists[num].elementValues.Length; j++)
				{
					if (GlobalProgramData.eLC.GetValue(num, j, 0) == textBox_SearchItemId.Text)
					{
						comboBox_ItemsLists.SelectedIndex = i / 2;
						dataGridView_Items.CurrentCell = dataGridView_Items.Rows[j + 1].Cells[0];
						dataGridView_Items_SelectionChanged(null, null);
						return;
					}
				}
			}
			return;
		}
		for (int k = 0; k <= dataGridView_Items.Rows.Count - 1; k++)
		{
			if (dataGridView_Items.Rows[k].Cells[0].FormattedValue.ToString() == textBox_SearchItemId.Text)
			{
				dataGridView_Items.CurrentCell = dataGridView_Items.Rows[k].Cells[0];
				dataGridView_Items_SelectionChanged(null, null);
				break;
			}
		}
	}

	private void textBox_SearchItemName_TextChanged(object sender, EventArgs e)
	{
		if (checkBox_SearchAllLists.Checked)
		{
			int num = 0;
			int selectedIndex = comboBox_ItemsLists.SelectedIndex;
			int num2 = dataGridView_Items.CurrentCell.RowIndex - 1;
			if (num2 < 0)
			{
				num2 = 0;
			}
			for (int i = selectedIndex * 2; i < ListIndexes.Count; i += 2)
			{
				if (GlobalProgramData.eLC.Version >= ListIndexes[i + 1])
				{
					int num3 = ListIndexes[i];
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
						if (GlobalProgramData.eLC.GetValue(num3, k, fieldIndex).ToLower().Contains(textBox_SearchItemName.Text.ToLower()))
						{
							comboBox_ItemsLists.SelectedIndex = i / 2;
							dataGridView_Items.CurrentCell = dataGridView_Items.Rows[k + 1].Cells[0];
							dataGridView_Items_SelectionChanged(null, null);
							return;
						}
					}
				}
				num2 = 0;
				if (i == ListIndexes.Count - 2 && num == 0)
				{
					num = 1;
					i = -2;
				}
			}
			return;
		}
		int num4 = 0;
		int rowIndex = dataGridView_Items.CurrentCell.RowIndex;
		for (int l = rowIndex; l <= dataGridView_Items.Rows.Count - 1; l++)
		{
			if (dataGridView_Items.Rows[l].Cells[2].FormattedValue.ToString().ToLower().Contains(textBox_SearchItemName.Text.ToLower()))
			{
				dataGridView_Items.CurrentCell = dataGridView_Items.Rows[l].Cells[2];
				dataGridView_Items_SelectionChanged(null, null);
				break;
			}
			if (l == dataGridView_Items.Rows.Count - 1 && num4 == 0)
			{
				num4 = 1;
				l = 0;
			}
		}
	}

	private void textBox_SearchItemId_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			textBox_SearchItemId_TextChanged(null, null);
		}
	}

	private void textBox_SearchItemName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar != '\r')
		{
			return;
		}
		if (checkBox_SearchAllLists.Checked)
		{
			int num = 0;
			int selectedIndex = comboBox_ItemsLists.SelectedIndex;
			int num2 = dataGridView_Items.CurrentCell.RowIndex;
			if (num2 < 0)
			{
				num2 = 0;
			}
			for (int i = selectedIndex * 2; i < ListIndexes.Count; i += 2)
			{
				if (GlobalProgramData.eLC.Version >= ListIndexes[i + 1])
				{
					int num3 = ListIndexes[i];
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
						if (GlobalProgramData.eLC.GetValue(num3, k, fieldIndex).ToLower().Contains(textBox_SearchItemName.Text.ToLower()))
						{
							comboBox_ItemsLists.SelectedIndex = i / 2;
							dataGridView_Items.CurrentCell = dataGridView_Items.Rows[k + 1].Cells[0];
							dataGridView_Items_SelectionChanged(null, null);
							return;
						}
					}
				}
				num2 = 0;
				if (i == ListIndexes.Count - 2 && num == 0)
				{
					num = 1;
					i = -2;
				}
			}
			return;
		}
		int num4 = 0;
		int num5 = dataGridView_Items.CurrentCell.RowIndex + 1;
		for (int l = num5; l <= dataGridView_Items.Rows.Count - 1; l++)
		{
			if (dataGridView_Items.Rows[l].Cells[1].FormattedValue.ToString().ToLower().Contains(textBox_SearchItemName.Text.ToLower()))
			{
				dataGridView_Items.CurrentCell = dataGridView_Items.Rows[l].Cells[1];
				dataGridView_Items_SelectionChanged(null, null);
				break;
			}
			if (l == dataGridView_Items.Rows.Count - 1 && num4 == 0)
			{
				num4 = 1;
				l = 0;
			}
		}
	}

	private void button_Ok_Click(object sender, EventArgs e)
	{
		if (comboBox_ItemsLists.Items.Count > 0 && dataGridView_Items.Rows.Count > 0)
		{
			ArrayList arrayList = new ArrayList();
			ids = new ArrayList();
			arrayList = Extensions.SetIndexesRows(dataGridView_Items.SelectedCells);
			for (int i = 0; i < arrayList.Count; i++)
			{
				ids.Add(dataGridView_Items.Rows[Convert.ToInt32(arrayList[i])].Cells[0].Value);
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

	private void SelectItemIdWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (comboBox_ItemsLists.Items.Count > 0)
		{
			GlobalProgramData.SelectItemIdWindow_SelectedListIndex = comboBox_ItemsLists.SelectedIndex;
			if (dataGridView_Items.Rows.Count > 0)
			{
				GlobalProgramData.SelectItemIdWindow_SelectedItemIndex = dataGridView_Items.CurrentCell.RowIndex;
			}
		}
	}

	private void SelectItemIdWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectItemIdWindow_Size = base.Size;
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
		Text = GlobalProgramData.TX(6035);
		Column_ItemId.HeaderText = GlobalProgramData.TX(6036);
		Column_ItemName.HeaderText = GlobalProgramData.TX(6025);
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.comboBox_ItemsLists = new System.Windows.Forms.ComboBox();
		this.dataGridView_Items = new System.Windows.Forms.DataGridView();
		this.Column_ItemId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_ItemIcon = new System.Windows.Forms.DataGridViewImageColumn();
		this.Column_ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.textBox_SearchItemId = new System.Windows.Forms.TextBox();
		this.textBox_SearchItemName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.richTextBox_Desc = new System.Windows.Forms.RichTextBox();
		this.checkBox_SearchAllLists = new System.Windows.Forms.CheckBox();
		this.dataGridView_Props = new System.Windows.Forms.DataGridView();
		this.Column_Parameter = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.splitContainer1 = new System.Windows.Forms.SplitContainer();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Items).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Props).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).BeginInit();
		this.splitContainer1.Panel1.SuspendLayout();
		this.splitContainer1.Panel2.SuspendLayout();
		this.splitContainer1.SuspendLayout();
		base.SuspendLayout();
		this.comboBox_ItemsLists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_ItemsLists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_ItemsLists.FormattingEnabled = true;
		this.comboBox_ItemsLists.Location = new System.Drawing.Point(12, 12);
		this.comboBox_ItemsLists.Name = "comboBox_ItemsLists";
		this.comboBox_ItemsLists.Size = new System.Drawing.Size(630, 21);
		this.comboBox_ItemsLists.TabIndex = 999;
		this.comboBox_ItemsLists.SelectedIndexChanged += new System.EventHandler(comboBox_ItemsLists_SelectedIndexChanged);
		this.dataGridView_Items.AllowUserToAddRows = false;
		this.dataGridView_Items.AllowUserToDeleteRows = false;
		this.dataGridView_Items.AllowUserToResizeColumns = false;
		this.dataGridView_Items.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.dataGridView_Items.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_Items.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Items.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_Items.Columns.AddRange(this.Column_ItemId, this.Column_ItemIcon, this.Column_ItemName);
		this.dataGridView_Items.Location = new System.Drawing.Point(12, 41);
		this.dataGridView_Items.Name = "dataGridView_Items";
		this.dataGridView_Items.ReadOnly = true;
		this.dataGridView_Items.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridView_Items.RowHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.dataGridView_Items.RowHeadersVisible = false;
		this.dataGridView_Items.RowTemplate.Height = 20;
		this.dataGridView_Items.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Items.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_Items.Size = new System.Drawing.Size(312, 220);
		this.dataGridView_Items.TabIndex = 1;
		this.dataGridView_Items.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Items_CellMouseEnter);
		this.dataGridView_Items.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Items_CellMouseLeave);
		this.dataGridView_Items.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_Items_Scroll);
		this.dataGridView_Items.SelectionChanged += new System.EventHandler(dataGridView_Items_SelectionChanged);
		this.dataGridView_Items.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_Items.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_Items_MouseMove);
		this.Column_ItemId.HeaderText = "Item \u00a0Id";
		this.Column_ItemId.Name = "Column_ItemId";
		this.Column_ItemId.ReadOnly = true;
		this.Column_ItemId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_ItemId.Width = 60;
		this.Column_ItemIcon.HeaderText = "";
		this.Column_ItemIcon.Name = "Column_ItemIcon";
		this.Column_ItemIcon.ReadOnly = true;
		this.Column_ItemIcon.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.Column_ItemIcon.Width = 20;
		this.Column_ItemName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_ItemName.HeaderText = "Name";
		this.Column_ItemName.Name = "Column_ItemName";
		this.Column_ItemName.ReadOnly = true;
		this.Column_ItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
		this.textBox_SearchItemId.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_SearchItemId.Location = new System.Drawing.Point(124, 269);
		this.textBox_SearchItemId.Name = "textBox_SearchItemId";
		this.textBox_SearchItemId.Size = new System.Drawing.Size(200, 20);
		this.textBox_SearchItemId.TabIndex = 4;
		this.textBox_SearchItemId.TextChanged += new System.EventHandler(textBox_SearchItemId_TextChanged);
		this.textBox_SearchItemId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox_SearchItemId_KeyPress);
		this.textBox_SearchItemName.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_SearchItemName.Location = new System.Drawing.Point(124, 298);
		this.textBox_SearchItemName.Name = "textBox_SearchItemName";
		this.textBox_SearchItemName.Size = new System.Drawing.Size(200, 20);
		this.textBox_SearchItemName.TabIndex = 5;
		this.textBox_SearchItemName.TextChanged += new System.EventHandler(textBox_SearchItemName_TextChanged);
		this.textBox_SearchItemName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox_SearchItemName_KeyPress);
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
		this.richTextBox_Desc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.richTextBox_Desc.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.richTextBox_Desc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.richTextBox_Desc.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.richTextBox_Desc.ForeColor = System.Drawing.Color.White;
		this.richTextBox_Desc.Location = new System.Drawing.Point(0, 0);
		this.richTextBox_Desc.MinimumSize = new System.Drawing.Size(313, 109);
		this.richTextBox_Desc.Name = "richTextBox_Desc";
		this.richTextBox_Desc.Size = new System.Drawing.Size(313, 109);
		this.richTextBox_Desc.TabIndex = 8;
		this.richTextBox_Desc.Text = "";
		this.checkBox_SearchAllLists.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.checkBox_SearchAllLists.AutoSize = true;
		this.checkBox_SearchAllLists.Checked = true;
		this.checkBox_SearchAllLists.CheckState = System.Windows.Forms.CheckState.Checked;
		this.checkBox_SearchAllLists.Location = new System.Drawing.Point(12, 330);
		this.checkBox_SearchAllLists.Name = "checkBox_SearchAllLists";
		this.checkBox_SearchAllLists.Size = new System.Drawing.Size(115, 17);
		this.checkBox_SearchAllLists.TabIndex = 9;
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
		this.dataGridView_Props.Location = new System.Drawing.Point(0, 0);
		this.dataGridView_Props.Name = "dataGridView_Props";
		this.dataGridView_Props.ReadOnly = true;
		this.dataGridView_Props.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Props.RowHeadersVisible = false;
		this.dataGridView_Props.RowTemplate.Height = 18;
		this.dataGridView_Props.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Props.Size = new System.Drawing.Size(312, 220);
		this.dataGridView_Props.TabIndex = 10;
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
		this.splitContainer1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.splitContainer1.Location = new System.Drawing.Point(330, 41);
		this.splitContainer1.MinimumSize = new System.Drawing.Size(312, 337);
		this.splitContainer1.Name = "splitContainer1";
		this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
		this.splitContainer1.Panel1.Controls.Add(this.dataGridView_Props);
		this.splitContainer1.Panel2.Controls.Add(this.richTextBox_Desc);
		this.splitContainer1.Panel2MinSize = 109;
		this.splitContainer1.Size = new System.Drawing.Size(312, 337);
		this.splitContainer1.SplitterDistance = 220;
		this.splitContainer1.SplitterWidth = 8;
		this.splitContainer1.TabIndex = 1000;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(654, 389);
		base.Controls.Add(this.splitContainer1);
		base.Controls.Add(this.checkBox_SearchAllLists);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.textBox_SearchItemName);
		base.Controls.Add(this.textBox_SearchItemId);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.dataGridView_Items);
		base.Controls.Add(this.comboBox_ItemsLists);
		this.MinimumSize = new System.Drawing.Size(670, 428);
		base.Name = "SelectItemIdWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectItemIdWindow";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SelectItemIdWindow_FormClosing);
		base.Load += new System.EventHandler(SelectItemIdWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectItemIdWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Items).EndInit();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Props).EndInit();
		this.splitContainer1.Panel1.ResumeLayout(false);
		this.splitContainer1.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.splitContainer1).EndInit();
		this.splitContainer1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
