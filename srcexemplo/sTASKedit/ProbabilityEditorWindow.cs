using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using tasks;
using UdE;

namespace sTASKedit;

public class ProbabilityEditorWindow : Form
{
	public ElementProbability[] Elements;

	private int ElenetType;

	private int LeaveIndex = 0;

	private float Prob0Items = 0f;

	private bool FormLoaded = false;

	private bool EnableTrackBarValueChange = false;

	private bool EnableNumericUpDownValueChange = false;

	private bool EnableNumericUpDown_Prob0ItemsValueChange = false;

	private bool EnableDataGridViewCellValueChange = false;

	private bool Scrolling = false;

	private IContainer components = null;

	private DataGridView dataGridView_Elements;

	private NumericUpDown numericUpDown_Probability;

	private TrackBar trackBar_Probability;

	private Button button_Ok;

	private Button button_Cancel;

	private Button button1;

	private ToolTip toolTip;

	private NumericUpDown numericUpDown_Prob0Items;

	private CheckBox checkBox_UseProb0Items;

	private CheckBox checkBox_FixedProb0Items;

	private GroupBox groupBox_Prob0Items;

	private DataGridViewTextBoxColumn Column_Id;

	private DataGridViewImageColumn Column_Icon;

	private DataGridViewButtonColumn Column_Name;

	private DataGridViewTextBoxColumn Column_Probability;

	private DataGridViewImageColumn Column_Progress;

	private DataGridViewCheckBoxColumn Column_Fixed;

	public ProbabilityEditorWindow(ElementProbability[] elements, int element_type)
	{
		InitializeComponent();
		if (MainEditor.W_ProbabilityEditorSize.Width > 0 || MainEditor.W_ProbabilityEditorSize.Height > 0)
		{
			base.Size = MainEditor.W_ProbabilityEditorSize;
		}
		Elements = elements;
		ElenetType = element_type;
		SetLocalization();
		float num = 0f;
		for (int i = 0; i < Elements.Length; i++)
		{
			if (Elements[i].Probability != 1f)
			{
				num += Elements[i].Probability;
			}
		}
		if (num > 1f)
		{
			float num2 = num - 1f;
			num -= num2;
		}
		if (num != 1f && num != 0f)
		{
			Prob0Items = 1f - num;
			checkBox_UseProb0Items.Checked = true;
		}
		if (Settings.Fields.EnableShowPercents)
		{
			numericUpDown_Probability.Maximum = new decimal(new int[4] { 100, 0, 0, 0 });
			numericUpDown_Probability.Increment = new decimal(new int[4] { 1, 0, 0, 0 });
			numericUpDown_Probability.DecimalPlaces = 4;
			numericUpDown_Prob0Items.Maximum = new decimal(new int[4] { 100, 0, 0, 0 });
			numericUpDown_Prob0Items.Increment = new decimal(new int[4] { 1, 0, 0, 0 });
			numericUpDown_Prob0Items.DecimalPlaces = 4;
		}
		if (Settings.Fields.EnableShowPercents)
		{
			numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items * 100f);
		}
		else
		{
			numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items);
		}
	}

	private void ProbabilityEditorWindow_Load(object sender, EventArgs e)
	{
		switch (ElenetType)
		{
		case 0:
		{
			dataGridView_Elements.Columns[1].Width = GlobalProgramData.ElementIconWidth + 1;
			dataGridView_Elements.RowTemplate.Height = GlobalProgramData.ElementIconHeight + 1;
			dataGridView_Elements.Columns[1].Visible = true;
			for (int j = 0; j < Elements.Length; j++)
			{
				dataGridView_Elements.Rows.Add(Elements[j].Id, GlobalProgramData.GetItemIcon(Elements[j].Id), GlobalProgramData.GetItemName(Elements[j].Id), Elements[j].Probability.ToString(GlobalProgramData.ProbValueFormat), null, false);
				dataGridView_Elements.Rows[j].HeaderCell.Value = (j + 1).ToString();
			}
			dataGridView_Elements_SizeChanged(null, null);
			break;
		}
		case 1:
		{
			dataGridView_Elements.Columns[1].Visible = false;
			for (int i = 0; i < Elements.Length; i++)
			{
				dataGridView_Elements.Rows.Add(Elements[i].Id, null, GlobalProgramData.GetMonsterNPCMineName(Elements[i].Id), Elements[i].Probability.ToString(GlobalProgramData.ProbValueFormat), null, false);
				dataGridView_Elements.Rows[i].HeaderCell.Value = (i + 1).ToString();
			}
			dataGridView_Elements_SizeChanged(null, null);
			break;
		}
		}
		EnableTrackBarValueChange = true;
		EnableNumericUpDownValueChange = true;
		EnableNumericUpDown_Prob0ItemsValueChange = true;
		EnableDataGridViewCellValueChange = true;
		FormLoaded = true;
		dataGridView_Elements_SelectionChanged(null, null);
	}

	private void dataGridView_Elements_SelectionChanged(object sender, EventArgs e)
	{
		if (dataGridView_Elements.CurrentRow.Index > -1 && FormLoaded)
		{
			EnableTrackBarValueChange = false;
			EnableNumericUpDownValueChange = false;
			EnableNumericUpDown_Prob0ItemsValueChange = false;
			EnableDataGridViewCellValueChange = false;
			if (Settings.Fields.EnableShowPercents)
			{
				numericUpDown_Probability.Value = Convert.ToDecimal(Elements[dataGridView_Elements.CurrentRow.Index].Probability * 100f);
			}
			else
			{
				numericUpDown_Probability.Value = Convert.ToDecimal(Elements[dataGridView_Elements.CurrentRow.Index].Probability);
			}
			trackBar_Probability.Value = Convert.ToInt32(Elements[dataGridView_Elements.CurrentRow.Index].Probability * 100f);
			EnableTrackBarValueChange = true;
			EnableNumericUpDownValueChange = true;
			EnableNumericUpDown_Prob0ItemsValueChange = true;
			EnableDataGridViewCellValueChange = true;
		}
	}

	private void dataGridView_Elements_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (EnableDataGridViewCellValueChange && FormLoaded)
		{
			EnableDataGridViewCellValueChange = false;
			int columnIndex = dataGridView_Elements.CurrentCell.ColumnIndex;
			int num = columnIndex;
			if (num == 3)
			{
				Elements[dataGridView_Elements.CurrentRow.Index].Probability = mConvert.PercentNumberToSingle(dataGridView_Elements.Rows[dataGridView_Elements.CurrentRow.Index].Cells[3].Value, Settings.Fields.EnableShowPercents);
				dataGridView_Elements_SizeChanged(null, null);
			}
			EnableDataGridViewCellValueChange = true;
		}
	}

	private void trackBar_Probability_ValueChanged(object sender, EventArgs e)
	{
		if (EnableTrackBarValueChange)
		{
			EnableTrackBarValueChange = false;
			EnableNumericUpDownValueChange = false;
			EnableNumericUpDown_Prob0ItemsValueChange = false;
			EnableDataGridViewCellValueChange = false;
			RecalculateProbabilities();
			if (Settings.Fields.EnableShowPercents)
			{
				numericUpDown_Probability.Value = Convert.ToDecimal(Elements[dataGridView_Elements.CurrentRow.Index].Probability * 100f);
			}
			else
			{
				numericUpDown_Probability.Value = Convert.ToDecimal(Elements[dataGridView_Elements.CurrentRow.Index].Probability);
			}
			dataGridView_Elements_SizeChanged(null, null);
			EnableTrackBarValueChange = true;
			EnableNumericUpDownValueChange = true;
			EnableNumericUpDown_Prob0ItemsValueChange = true;
			EnableDataGridViewCellValueChange = true;
		}
	}

	private void numericUpDown_Probability_ValueChanged(object sender, EventArgs e)
	{
		if (EnableNumericUpDownValueChange)
		{
			EnableNumericUpDownValueChange = false;
			if (Settings.Fields.EnableShowPercents)
			{
				trackBar_Probability.Value = Convert.ToInt32(numericUpDown_Probability.Value);
			}
			else
			{
				trackBar_Probability.Value = Convert.ToInt32(numericUpDown_Probability.Value * 100m);
			}
			EnableNumericUpDownValueChange = true;
		}
	}

	private void RecalculateProbabilities()
	{
		if (dataGridView_Elements.RowCount == 0)
		{
			return;
		}
		int index = dataGridView_Elements.CurrentRow.Index;
		float num = (float)trackBar_Probability.Value / 100f;
		if (num < 1E-06f)
		{
			num = 0f;
		}
		else if (num > 1f)
		{
			num = 1f;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < Elements.Length; i++)
		{
			if (Elements[i].Probability == 1f && i != index)
			{
				list.Add(i);
			}
		}
		float num2 = 1f;
		float num3 = 0f;
		int num4 = 0;
		float num5 = 0f;
		for (int j = 0; j < Elements.Length; j++)
		{
			if (j != index && !CheckHundredPercentElement(list, j))
			{
				num5 += Elements[j].Probability;
				if ((bool)dataGridView_Elements[5, j].Value)
				{
					num2 -= Elements[j].Probability;
					num4++;
				}
				else
				{
					num3 += Elements[j].Probability;
				}
			}
		}
		if (checkBox_UseProb0Items.Checked)
		{
			num5 += Prob0Items;
			if (checkBox_FixedProb0Items.Checked)
			{
				num2 -= Prob0Items;
				num4++;
			}
			else
			{
				num3 += Prob0Items;
			}
		}
		if (!((double)Math.Abs(1f - num5) < 5E-07) || !((double)Elements[index].Probability > 5E-07))
		{
			if (num2 - num < 0f && num3 > 0f)
			{
				num = Elements[index].Probability + num3;
			}
			num2 -= num;
			if (checkBox_UseProb0Items.Checked)
			{
				if (num2 < 0f || (num3 == 0f && num4 >= Elements.Length))
				{
					trackBar_Probability.Value = Convert.ToInt32(Elements[index].Probability * 100f);
					return;
				}
			}
			else if (num2 < 0f || (num3 == 0f && num4 >= Elements.Length - 1))
			{
				trackBar_Probability.Value = Convert.ToInt32(Elements[index].Probability * 100f);
				return;
			}
			Elements[index].Probability = num;
			dataGridView_Elements[3, index].Value = Elements[index].Probability.ToString(GlobalProgramData.ProbValueFormat);
			for (int k = 0; k < Elements.Length; k++)
			{
				if (!(bool)dataGridView_Elements[5, k].Value && k != index && !CheckHundredPercentElement(list, k))
				{
					float num6 = ((num3 > 0f) ? (Elements[k].Probability / num3) : ((!checkBox_UseProb0Items.Checked) ? (1f / (float)Elements.Length) : (1f / (float)(Elements.Length + 1))));
					if (num2 <= 0f)
					{
						num6 = 0f;
					}
					Elements[k].Probability = num2 * num6;
					dataGridView_Elements[3, k].Value = Elements[k].Probability.ToString(GlobalProgramData.ProbValueFormat);
				}
			}
			if (checkBox_UseProb0Items.Checked && !checkBox_FixedProb0Items.Checked)
			{
				float num7 = ((!(num3 > 0f)) ? (1f / (float)(Elements.Length + 1)) : (Prob0Items / num3));
				if (num2 <= 0f)
				{
					num7 = 0f;
				}
				Prob0Items = num2 * num7;
				if (Settings.Fields.EnableShowPercents)
				{
					numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items * 100f);
				}
				else
				{
					numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items);
				}
			}
			num5 = 0f;
			for (int l = 0; l < Elements.Length; l++)
			{
				if (!CheckHundredPercentElement(list, l))
				{
					num5 += Elements[l].Probability;
				}
			}
			if (checkBox_UseProb0Items.Checked)
			{
				num5 += Prob0Items;
			}
		}
		if (num5 == 1f)
		{
			return;
		}
		int maxValueIndex = GetMaxValueIndex(Elements, list);
		if (checkBox_UseProb0Items.Checked)
		{
			int num8 = -1;
			float num9 = 0f;
			num9 = Prob0Items;
			for (int m = 0; m < Elements.Length; m++)
			{
				if (!CheckHundredPercentElement(list, m) && Elements[m].Probability > num9)
				{
					num8 = m;
					num9 = Elements[m].Probability;
				}
			}
			if (num8 == -1)
			{
				float prob0Items = Prob0Items;
				prob0Items += 1f - num5;
				if (prob0Items < 0f)
				{
					prob0Items = 0f;
				}
				if (Settings.Fields.EnableShowPercents)
				{
					numericUpDown_Prob0Items.Value = Convert.ToDecimal(prob0Items * 100f);
				}
				else
				{
					numericUpDown_Prob0Items.Value = Convert.ToDecimal(prob0Items);
				}
			}
			else
			{
				Elements[maxValueIndex].Probability += 1f - num5;
				if (Elements[maxValueIndex].Probability < 0f)
				{
					Elements[maxValueIndex].Probability = 0f;
				}
				dataGridView_Elements[3, maxValueIndex].Value = Elements[maxValueIndex].Probability.ToString(GlobalProgramData.ProbValueFormat);
			}
		}
		else
		{
			Elements[maxValueIndex].Probability += 1f - num5;
			if (Elements[maxValueIndex].Probability < 0f)
			{
				Elements[maxValueIndex].Probability = 0f;
			}
			dataGridView_Elements[3, maxValueIndex].Value = Elements[maxValueIndex].Probability.ToString(GlobalProgramData.ProbValueFormat);
		}
	}

	private void numericUpDown_Prob0Items_ValueChanged(object sender, EventArgs e)
	{
		if (!EnableNumericUpDown_Prob0ItemsValueChange)
		{
			return;
		}
		EnableTrackBarValueChange = false;
		EnableNumericUpDownValueChange = false;
		EnableNumericUpDown_Prob0ItemsValueChange = false;
		EnableDataGridViewCellValueChange = false;
		if (dataGridView_Elements.RowCount == 0)
		{
			return;
		}
		int num = -1;
		float num2 = 0f;
		if (Settings.Fields.EnableShowPercents)
		{
			num2 = (float)numericUpDown_Prob0Items.Value / 1000f;
			num2 *= 10f;
		}
		else
		{
			num2 = (float)numericUpDown_Prob0Items.Value;
		}
		if (num2 < 1E-06f)
		{
			num2 = 0f;
		}
		else if (num2 > 1f)
		{
			num2 = 1f;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < Elements.Length; i++)
		{
			if (Elements[i].Probability == 1f && i != num)
			{
				list.Add(i);
			}
		}
		float num3 = 1f;
		float num4 = 0f;
		int num5 = 0;
		float num6 = 0f;
		for (int j = 0; j < Elements.Length; j++)
		{
			if (j != num && !CheckHundredPercentElement(list, j))
			{
				num6 += Elements[j].Probability;
				if ((bool)dataGridView_Elements[5, j].Value)
				{
					num3 -= Elements[j].Probability;
					num5++;
				}
				else
				{
					num4 += Elements[j].Probability;
				}
			}
		}
		if (!((double)Math.Abs(1f - num6) < 5E-07) || !((double)Prob0Items > 5E-07))
		{
			if (num3 - num2 < 0f && num4 > 0f)
			{
				num2 = Prob0Items + num4;
			}
			num3 -= num2;
			if (num3 < 0f || (num4 == 0f && num5 >= Elements.Length))
			{
				if (Settings.Fields.EnableShowPercents)
				{
					numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items * 100f);
				}
				else
				{
					numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items);
				}
				return;
			}
			Prob0Items = num2;
			if (Settings.Fields.EnableShowPercents)
			{
				numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items * 100f);
			}
			else
			{
				numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items);
			}
			for (int k = 0; k < Elements.Length; k++)
			{
				if (!(bool)dataGridView_Elements[5, k].Value && k != num && !CheckHundredPercentElement(list, k))
				{
					float num7 = ((num4 > 0f) ? (Elements[k].Probability / num4) : ((!checkBox_UseProb0Items.Checked) ? (1f / (float)Elements.Length) : (1f / (float)(Elements.Length + 1))));
					if (num3 <= 0f)
					{
						num7 = 0f;
					}
					Elements[k].Probability = num3 * num7;
					dataGridView_Elements[3, k].Value = Elements[k].Probability.ToString(GlobalProgramData.ProbValueFormat);
				}
			}
			num6 = 0f;
			for (int l = 0; l < Elements.Length; l++)
			{
				if (!CheckHundredPercentElement(list, l))
				{
					num6 += Elements[l].Probability;
				}
			}
			if (checkBox_UseProb0Items.Checked)
			{
				num6 += Prob0Items;
			}
		}
		if (num6 != 1f)
		{
			int maxValueIndex = GetMaxValueIndex(Elements, list);
			if (checkBox_UseProb0Items.Checked)
			{
				int num8 = -1;
				float num9 = 0f;
				num9 = Prob0Items;
				for (int m = 0; m < Elements.Length; m++)
				{
					if (!CheckHundredPercentElement(list, m) && Elements[m].Probability > num9)
					{
						num8 = m;
						num9 = Elements[m].Probability;
					}
				}
				if (num8 == -1)
				{
					float prob0Items = Prob0Items;
					prob0Items += 1f - num6;
					if (prob0Items < 0f)
					{
						prob0Items = 0f;
					}
					if (Settings.Fields.EnableShowPercents)
					{
						numericUpDown_Prob0Items.Value = Convert.ToDecimal(prob0Items * 100f);
					}
					else
					{
						numericUpDown_Prob0Items.Value = Convert.ToDecimal(prob0Items);
					}
				}
				else
				{
					Elements[maxValueIndex].Probability += 1f - num6;
					if (Elements[maxValueIndex].Probability < 0f)
					{
						Elements[maxValueIndex].Probability = 0f;
					}
					dataGridView_Elements[3, maxValueIndex].Value = Elements[maxValueIndex].Probability.ToString(GlobalProgramData.ProbValueFormat);
				}
			}
			else
			{
				Elements[maxValueIndex].Probability += 1f - num6;
				if (Elements[maxValueIndex].Probability < 0f)
				{
					Elements[maxValueIndex].Probability = 0f;
				}
				dataGridView_Elements[3, maxValueIndex].Value = Elements[maxValueIndex].Probability.ToString(GlobalProgramData.ProbValueFormat);
			}
		}
		EnableTrackBarValueChange = true;
		EnableNumericUpDownValueChange = true;
		EnableNumericUpDown_Prob0ItemsValueChange = true;
		EnableDataGridViewCellValueChange = true;
	}

	private bool CheckHundredPercentElement(List<int> Indexes, int ElementIndex)
	{
		for (int i = 0; i < Indexes.Count; i++)
		{
			if (ElementIndex == Indexes[i])
			{
				return true;
			}
		}
		return false;
	}

	private int GetMaxValueIndex(ElementProbability[] Elements, List<int> HundredPercentElementIndexes)
	{
		int result = 0;
		float num = 0f;
		for (int i = 0; i < Elements.Length; i++)
		{
			if (!CheckHundredPercentElement(HundredPercentElementIndexes, i) && Elements[i].Probability > num)
			{
				result = i;
				num = Elements[i].Probability;
			}
		}
		return result;
	}

	private void dataGridView_Elements_SizeChanged(object sender, EventArgs e)
	{
		EnableDataGridViewCellValueChange = false;
		for (int i = 0; i < dataGridView_Elements.Rows.Count; i++)
		{
			dataGridView_Elements.Rows[i].Cells[4].Value = DrawProgress(Elements[i].Probability, dataGridView_Elements.Columns[4].Width, dataGridView_Elements.Rows[0].Height + 1);
		}
		MainEditor.W_ProbabilityEditorSize = base.Size;
		EnableDataGridViewCellValueChange = true;
	}

	private Image DrawProgress(float value, int width, int height)
	{
		height -= 2;
		Image image = new Bitmap(width, height);
		Graphics graphics = Graphics.FromImage(image);
		if (value < 0f)
		{
			value = 0f;
		}
		else if (value > 1f)
		{
			value = 1f;
		}
		graphics.FillRectangle(new SolidBrush(Color.LightGray), 0, 0, width, height);
		graphics.DrawRectangle(new Pen(Color.LightGray, 2f), 0, 0, width, height);
		if (value > 1E-06f)
		{
			int num = (int)(value * (float)width);
			if (num < 1)
			{
				num = 1;
			}
			graphics.FillRectangle(new SolidBrush(Color.DarkGreen), 0, 0, num, height);
		}
		return image;
	}

	private void button1_Click(object sender, EventArgs e)
	{
		int num = 0;
		for (int i = 0; i < Elements.Length; i++)
		{
			if (!(bool)dataGridView_Elements.Rows[i].Cells[5].Value)
			{
				num++;
			}
		}
		if (checkBox_UseProb0Items.Checked && !checkBox_FixedProb0Items.Checked)
		{
			num++;
		}
		float num2 = 1f / (float)num;
		for (int j = 0; j < Elements.Length; j++)
		{
			if (!(bool)dataGridView_Elements.Rows[j].Cells[5].Value)
			{
				Elements[j].Probability = num2;
				dataGridView_Elements.Rows[j].Cells[3].Value = Elements[j].Probability.ToString(GlobalProgramData.ProbValueFormat);
			}
		}
		if (checkBox_UseProb0Items.Checked && !checkBox_FixedProb0Items.Checked)
		{
			Prob0Items = num2;
			if (Settings.Fields.EnableShowPercents)
			{
				numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items * 100f);
			}
			else
			{
				numericUpDown_Prob0Items.Value = Convert.ToDecimal(Prob0Items);
			}
		}
		dataGridView_Elements_SelectionChanged(null, null);
		dataGridView_Elements_SizeChanged(null, null);
	}

	private void dataGridView_Elements_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (!Scrolling && e.ColumnIndex >= 0 && e.ColumnIndex < 3 && e.RowIndex > -1 && (!Settings.Fields.UseUdE || !API.IsElementsEditorRunning) && Settings.Fields.EnableShowInfo)
		{
			try
			{
				int num = Convert.ToInt32(((DataGridView)sender).Rows[e.RowIndex].Cells[0].Value);
				if (num > 0)
				{
					string text = "";
					((DataGridView)sender).ShowCellToolTips = false;
					if (MainEditor.LoadedElements)
					{
						switch (ElenetType)
						{
						case 0:
							text = GlobalFunctions.ColorClean(GlobalProgramData.GetItemProps(num, 0u));
							toolTip.ToolTipTitle = GlobalFunctions.ColorClean(GlobalProgramData.GetItemName(num));
							break;
						case 1:
							text = GlobalFunctions.ColorClean(GlobalProgramData.GetMonsterNPCMineProps(num)) + "\n";
							toolTip.ToolTipTitle = GlobalFunctions.ColorClean(GlobalProgramData.GetMonsterNPCMineName(num));
							break;
						}
					}
					if (ElenetType == 0)
					{
						text = text + GlobalFunctions.ColorClean(GlobalProgramData.GetItemDesc(num)) + "\n";
					}
					Point point = Extensions.SetToolTipPos((Control)sender);
					toolTip.Show(text, (Control)sender, point.X, point.Y);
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
		if (Control.ModifierKeys == Keys.Alt && Control.MouseButtons == MouseButtons.Right)
		{
			LeaveIndex = e.RowIndex;
		}
	}

	private void dataGridView_Elements_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (Settings.Fields.UseUdE && API.IsElementsEditorRunning)
		{
			switch (ElenetType)
			{
			case 0:
				API.ShowToolTipUnderCell(sender, e, 0, ItemType.Matter);
				break;
			case 1:
				API.ShowToolTipUnderCell(sender, e, 0, ItemType.NpcOrMobOrMine);
				break;
			}
		}
	}

	private void dataGridView_Elements_MouseMove(object sender, MouseEventArgs e)
	{
		if (Scrolling)
		{
			Scrolling = false;
		}
	}

	private void dataGridView_Elements_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void checkBox_UseProb0Items_CheckedChanged(object sender, EventArgs e)
	{
		if (checkBox_UseProb0Items.Checked)
		{
			numericUpDown_Prob0Items.Enabled = true;
			checkBox_FixedProb0Items.Enabled = true;
		}
		else
		{
			numericUpDown_Prob0Items.Enabled = false;
			checkBox_FixedProb0Items.Enabled = false;
		}
	}

	private void button_Ok_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void button_Cancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	public void SetLocalization()
	{
		Text = GlobalProgramData.TX(6134);
		Column_Id.HeaderText = GlobalProgramData.TX(6135);
		Column_Name.HeaderText = GlobalProgramData.TX(6136);
		Column_Probability.HeaderText = GlobalProgramData.TX(6137);
		Column_Fixed.HeaderText = GlobalProgramData.TX(6138);
		checkBox_UseProb0Items.Text = GlobalProgramData.TX(6139);
		checkBox_FixedProb0Items.Text = GlobalProgramData.TX(6140);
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		this.dataGridView_Elements = new System.Windows.Forms.DataGridView();
		this.Column_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_Icon = new System.Windows.Forms.DataGridViewImageColumn();
		this.Column_Name = new System.Windows.Forms.DataGridViewButtonColumn();
		this.Column_Probability = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_Progress = new System.Windows.Forms.DataGridViewImageColumn();
		this.Column_Fixed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.numericUpDown_Probability = new System.Windows.Forms.NumericUpDown();
		this.trackBar_Probability = new System.Windows.Forms.TrackBar();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.button1 = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.numericUpDown_Prob0Items = new System.Windows.Forms.NumericUpDown();
		this.checkBox_UseProb0Items = new System.Windows.Forms.CheckBox();
		this.checkBox_FixedProb0Items = new System.Windows.Forms.CheckBox();
		this.groupBox_Prob0Items = new System.Windows.Forms.GroupBox();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Elements).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_Probability).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.trackBar_Probability).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_Prob0Items).BeginInit();
		this.groupBox_Prob0Items.SuspendLayout();
		base.SuspendLayout();
		this.dataGridView_Elements.AllowUserToAddRows = false;
		this.dataGridView_Elements.AllowUserToDeleteRows = false;
		this.dataGridView_Elements.AllowUserToResizeColumns = false;
		this.dataGridView_Elements.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataGridView_Elements.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_Elements.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridView_Elements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.dataGridView_Elements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_Elements.Columns.AddRange(this.Column_Id, this.Column_Icon, this.Column_Name, this.Column_Probability, this.Column_Progress, this.Column_Fixed);
		this.dataGridView_Elements.Location = new System.Drawing.Point(12, 12);
		this.dataGridView_Elements.MultiSelect = false;
		this.dataGridView_Elements.Name = "dataGridView_Elements";
		this.dataGridView_Elements.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 134);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Elements.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dataGridView_Elements.RowHeadersWidth = 52;
		this.dataGridView_Elements.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Elements.Size = new System.Drawing.Size(560, 250);
		this.dataGridView_Elements.TabIndex = 0;
		this.dataGridView_Elements.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Elements_CellMouseEnter);
		this.dataGridView_Elements.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Elements_CellMouseLeave);
		this.dataGridView_Elements.CellMouseMove += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dataGridView_Elements_CellMouseMove);
		this.dataGridView_Elements.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Elements_CellValueChanged);
		this.dataGridView_Elements.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_Elements_Scroll);
		this.dataGridView_Elements.SelectionChanged += new System.EventHandler(dataGridView_Elements_SelectionChanged);
		this.dataGridView_Elements.SizeChanged += new System.EventHandler(dataGridView_Elements_SizeChanged);
		this.dataGridView_Elements.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_Elements_MouseMove);
		this.Column_Id.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column_Id.DefaultCellStyle = dataGridViewCellStyle3;
		this.Column_Id.HeaderText = "ID";
		this.Column_Id.Name = "Column_Id";
		this.Column_Id.ReadOnly = true;
		this.Column_Id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_Id.Width = 24;
		this.Column_Icon.HeaderText = "";
		this.Column_Icon.Name = "Column_Icon";
		this.Column_Icon.Width = 33;
		this.Column_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column_Name.HeaderText = "Name";
		this.Column_Name.Name = "Column_Name";
		this.Column_Name.ReadOnly = true;
		this.Column_Name.Width = 41;
		this.Column_Probability.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
		this.Column_Probability.DefaultCellStyle = dataGridViewCellStyle4;
		this.Column_Probability.HeaderText = "Probability";
		this.Column_Probability.Name = "Column_Probability";
		this.Column_Probability.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_Probability.Width = 61;
		this.Column_Progress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_Progress.HeaderText = "";
		this.Column_Progress.Name = "Column_Progress";
		this.Column_Fixed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column_Fixed.HeaderText = "Fixed";
		this.Column_Fixed.Name = "Column_Fixed";
		this.Column_Fixed.Width = 38;
		this.numericUpDown_Probability.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.numericUpDown_Probability.DecimalPlaces = 6;
		this.numericUpDown_Probability.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.numericUpDown_Probability.Location = new System.Drawing.Point(12, 316);
		this.numericUpDown_Probability.Maximum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numericUpDown_Probability.Name = "numericUpDown_Probability";
		this.numericUpDown_Probability.Size = new System.Drawing.Size(70, 20);
		this.numericUpDown_Probability.TabIndex = 1;
		this.numericUpDown_Probability.ValueChanged += new System.EventHandler(numericUpDown_Probability_ValueChanged);
		this.trackBar_Probability.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.trackBar_Probability.LargeChange = 1;
		this.trackBar_Probability.Location = new System.Drawing.Point(89, 314);
		this.trackBar_Probability.Maximum = 100;
		this.trackBar_Probability.Name = "trackBar_Probability";
		this.trackBar_Probability.Size = new System.Drawing.Size(418, 45);
		this.trackBar_Probability.TabIndex = 2;
		this.trackBar_Probability.TickStyle = System.Windows.Forms.TickStyle.None;
		this.trackBar_Probability.ValueChanged += new System.EventHandler(trackBar_Probability_ValueChanged);
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.button_Ok.Location = new System.Drawing.Point(11, 343);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(274, 23);
		this.button_Ok.TabIndex = 3;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.button_Cancel.Location = new System.Drawing.Point(299, 343);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(274, 23);
		this.button_Cancel.TabIndex = 4;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button1.Location = new System.Drawing.Point(513, 315);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(60, 23);
		this.button1.TabIndex = 5;
		this.button1.Text = "Ʃ 100%";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(button1_Click);
		this.toolTip.AutoPopDelay = 90000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.toolTip.UseAnimation = false;
		this.toolTip.UseFading = false;
		this.numericUpDown_Prob0Items.DecimalPlaces = 6;
		this.numericUpDown_Prob0Items.Enabled = false;
		this.numericUpDown_Prob0Items.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		this.numericUpDown_Prob0Items.Location = new System.Drawing.Point(9, 15);
		this.numericUpDown_Prob0Items.Maximum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.numericUpDown_Prob0Items.Name = "numericUpDown_Prob0Items";
		this.numericUpDown_Prob0Items.Size = new System.Drawing.Size(70, 20);
		this.numericUpDown_Prob0Items.TabIndex = 6;
		this.numericUpDown_Prob0Items.ValueChanged += new System.EventHandler(numericUpDown_Prob0Items_ValueChanged);
		this.checkBox_UseProb0Items.AutoSize = true;
		this.checkBox_UseProb0Items.Location = new System.Drawing.Point(9, -1);
		this.checkBox_UseProb0Items.Name = "checkBox_UseProb0Items";
		this.checkBox_UseProb0Items.Size = new System.Drawing.Size(133, 17);
		this.checkBox_UseProb0Items.TabIndex = 7;
		this.checkBox_UseProb0Items.Text = "Use Probability 0 Items";
		this.checkBox_UseProb0Items.UseVisualStyleBackColor = true;
		this.checkBox_UseProb0Items.CheckedChanged += new System.EventHandler(checkBox_UseProb0Items_CheckedChanged);
		this.checkBox_FixedProb0Items.AutoSize = true;
		this.checkBox_FixedProb0Items.Enabled = false;
		this.checkBox_FixedProb0Items.Location = new System.Drawing.Point(85, 18);
		this.checkBox_FixedProb0Items.Name = "checkBox_FixedProb0Items";
		this.checkBox_FixedProb0Items.Size = new System.Drawing.Size(139, 17);
		this.checkBox_FixedProb0Items.TabIndex = 8;
		this.checkBox_FixedProb0Items.Text = "Fixed Probability 0 Items";
		this.checkBox_FixedProb0Items.UseVisualStyleBackColor = true;
		this.groupBox_Prob0Items.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.groupBox_Prob0Items.Controls.Add(this.numericUpDown_Prob0Items);
		this.groupBox_Prob0Items.Controls.Add(this.checkBox_FixedProb0Items);
		this.groupBox_Prob0Items.Controls.Add(this.checkBox_UseProb0Items);
		this.groupBox_Prob0Items.Location = new System.Drawing.Point(12, 264);
		this.groupBox_Prob0Items.Name = "groupBox_Prob0Items";
		this.groupBox_Prob0Items.Size = new System.Drawing.Size(560, 44);
		this.groupBox_Prob0Items.TabIndex = 9;
		this.groupBox_Prob0Items.TabStop = false;
		this.groupBox_Prob0Items.Text = "Probability 0 Items";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(584, 377);
		base.Controls.Add(this.groupBox_Prob0Items);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.trackBar_Probability);
		base.Controls.Add(this.numericUpDown_Probability);
		base.Controls.Add(this.dataGridView_Elements);
		this.MinimumSize = new System.Drawing.Size(600, 416);
		base.Name = "ProbabilityEditorWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "ProbabilityEditorWindow";
		base.Load += new System.EventHandler(ProbabilityEditorWindow_Load);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Elements).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_Probability).EndInit();
		((System.ComponentModel.ISupportInitialize)this.trackBar_Probability).EndInit();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_Prob0Items).EndInit();
		this.groupBox_Prob0Items.ResumeLayout(false);
		this.groupBox_Prob0Items.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
