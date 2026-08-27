using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using sTASKedit.Classes.DataGridView;
using tasks;

namespace sTASKedit;

public class SelectSkillIdWindow : Form
{
	private int CurrentId;

	private bool loaded = false;

	private bool Scrolling = false;

	private IContainer components = null;

	private RichTextBox richTextBox_SkillDesc;

	private Button button_Ok;

	private Button button_Cancel;

	private TextBox textBox_SearchSkillId;

	private TextBox textBox_SearchSkillName;

	private Label label1;

	private Label label2;

	public DataGridView dataGridView_Skills;

	private ToolTip toolTip;

	private DataGridViewTextBoxColumn Column_SkillId;

	private DataGridViewTextBoxColumn Column_SkillName;

	public SelectSkillIdWindow(int currentid)
	{
		InitializeComponent();
		CurrentId = currentid;
		SetLocalization();
		dataGridView_Skills.Columns[0].DataPropertyName = "Prop";
		dataGridView_Skills.Columns[1].DataPropertyName = "Val";
		try
		{
			richTextBox_SkillDesc.Font = new Font(GlobalProgramData.PWUIFont.Families[0], 8f, FontStyle.Bold);
		}
		catch
		{
		}
		if (Settings.Fields.SelectSkillIdWindow_Size.Width > 0 && Settings.Fields.SelectSkillIdWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectSkillIdWindow_Size;
		}
	}

	private void SelectSkillIdWindow_Load(object sender, EventArgs e)
	{
		List<DGW_Prop_Row> list = new List<DGW_Prop_Row>();
		if (GlobalProgramData.skillstr != null)
		{
			Dictionary<int, string>.KeyCollection keys = GlobalProgramData.skillstr.Keys;
			Dictionary<int, string>.ValueCollection values = GlobalProgramData.skillstr.Values;
			for (int i = 0; i < GlobalProgramData.skillstr.Count - 1; i += 2)
			{
				try
				{
					list.Add(new DGW_Prop_Row((keys.ElementAt(i) / 10).ToString(), values.ElementAt(i)));
				}
				catch
				{
					MessageBox.Show(GlobalProgramData.TX(465));
				}
			}
		}
		dataGridView_Skills.DataSource = list;
		loaded = true;
		if (GlobalProgramData.SelectSkillIdWindow_SelectedItemIndex < dataGridView_Skills.RowCount && dataGridView_Skills.RowCount > 0)
		{
			dataGridView_Skills.CurrentCell = dataGridView_Skills.Rows[GlobalProgramData.SelectSkillIdWindow_SelectedItemIndex].Cells[0];
		}
		if (CurrentId != 0)
		{
			textBox_SearchSkillId.Text = CurrentId.ToString();
		}
	}

	private void dataGridView_Skills_SelectionChanged(object sender, EventArgs e)
	{
		if (loaded)
		{
			int rowIndex = dataGridView_Skills.CurrentCell.RowIndex;
			int num = Convert.ToInt32(dataGridView_Skills.Rows[rowIndex].Cells[0].Value);
			if (num != 0)
			{
				richTextBox_SkillDesc.Rtf = mConvert.StringToRTF(GlobalProgramData.GetSkillDesc(num), richTextBox_SkillDesc.ForeColor, richTextBox_SkillDesc.Font);
				return;
			}
			richTextBox_SkillDesc.Text = GlobalProgramData.TX(402);
			richTextBox_SkillDesc.Select(0, richTextBox_SkillDesc.Text.Length);
			richTextBox_SkillDesc.SelectionColor = Color.White;
		}
	}

	private void dataGridView_Skills_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (!Scrolling && e.ColumnIndex >= 0 && e.ColumnIndex < 2 && e.RowIndex > -1)
		{
			try
			{
				int num = Convert.ToInt32(dataGridView_Skills.Rows[e.RowIndex].Cells[0].Value);
				if (num > 0 && Settings.Fields.EnableShowInfo)
				{
					string text = "";
					string text2 = GlobalProgramData.TX(402);
					((DataGridView)sender).ShowCellToolTips = false;
					string skillName = GlobalProgramData.GetSkillName(num);
					text2 = GlobalFunctions.ColorClean(GlobalProgramData.GetSkillDesc(num));
					if (text != GlobalProgramData.TX(404) && text2 != GlobalProgramData.TX(404))
					{
						text = skillName;
					}
					if (text2 == "")
					{
						text2 = " ";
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

	private void dataGridView_Skills_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_Skills_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_Skills_MouseMove(object sender, MouseEventArgs e)
	{
		if (Scrolling)
		{
			Scrolling = false;
		}
	}

	private void textBox_SearchSkillId_TextChanged(object sender, EventArgs e)
	{
		for (int i = 0; i <= dataGridView_Skills.Rows.Count - 1; i++)
		{
			if (dataGridView_Skills.Rows[i].Cells[0].FormattedValue.ToString() == textBox_SearchSkillId.Text)
			{
				dataGridView_Skills.CurrentCell = dataGridView_Skills.Rows[i].Cells[0];
				dataGridView_Skills_SelectionChanged(null, null);
				break;
			}
		}
	}

	private void textBox_SearchSkillName_TextChanged(object sender, EventArgs e)
	{
		int num = 0;
		int rowIndex = dataGridView_Skills.CurrentCell.RowIndex;
		for (int i = rowIndex; i <= dataGridView_Skills.Rows.Count - 1; i++)
		{
			if (dataGridView_Skills.Rows[i].Cells[1].FormattedValue.ToString().ToLower().Contains(textBox_SearchSkillName.Text.ToLower()))
			{
				dataGridView_Skills.CurrentCell = dataGridView_Skills.Rows[i].Cells[1];
				dataGridView_Skills_SelectionChanged(null, null);
				break;
			}
			if (i == dataGridView_Skills.Rows.Count - 1 && num == 0)
			{
				num = 1;
				i = 0;
			}
		}
	}

	private void textBox_SearchSkillId_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar == '\r')
		{
			textBox_SearchSkillId_TextChanged(null, null);
		}
	}

	private void textBox_SearchSkillName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (e.KeyChar != '\r')
		{
			return;
		}
		int num = 0;
		int num2 = dataGridView_Skills.CurrentCell.RowIndex + 1;
		for (int i = num2; i <= dataGridView_Skills.Rows.Count - 1; i++)
		{
			if (dataGridView_Skills.Rows[i].Cells[1].FormattedValue.ToString().ToLower().Contains(textBox_SearchSkillName.Text.ToLower()))
			{
				dataGridView_Skills.CurrentCell = dataGridView_Skills.Rows[i].Cells[1];
				dataGridView_Skills_SelectionChanged(null, null);
				break;
			}
			if (i == dataGridView_Skills.Rows.Count - 1 && num == 0)
			{
				num = 1;
				i = 0;
			}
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

	private void SelectSkillIdWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (dataGridView_Skills.RowCount > 0)
		{
			GlobalProgramData.SelectSkillIdWindow_SelectedItemIndex = dataGridView_Skills.CurrentCell.RowIndex;
		}
	}

	private void SelectSkillIdWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectSkillIdWindow_Size = base.Size;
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
		Text = GlobalProgramData.TX(6023);
		Column_SkillId.HeaderText = GlobalProgramData.TX(6024);
		Column_SkillName.HeaderText = GlobalProgramData.TX(6025);
		label1.Text = GlobalProgramData.TX(6026);
		label2.Text = GlobalProgramData.TX(6027);
		button_Ok.Text = GlobalProgramData.TX(6028);
		button_Cancel.Text = GlobalProgramData.TX(6029);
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
		this.dataGridView_Skills = new System.Windows.Forms.DataGridView();
		this.Column_SkillId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_SkillName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.richTextBox_SkillDesc = new System.Windows.Forms.RichTextBox();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.textBox_SearchSkillId = new System.Windows.Forms.TextBox();
		this.textBox_SearchSkillName = new System.Windows.Forms.TextBox();
		this.label1 = new System.Windows.Forms.Label();
		this.label2 = new System.Windows.Forms.Label();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Skills).BeginInit();
		base.SuspendLayout();
		this.dataGridView_Skills.AllowUserToAddRows = false;
		this.dataGridView_Skills.AllowUserToDeleteRows = false;
		this.dataGridView_Skills.AllowUserToResizeColumns = false;
		this.dataGridView_Skills.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.dataGridView_Skills.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_Skills.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Skills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_Skills.Columns.AddRange(this.Column_SkillId, this.Column_SkillName);
		this.dataGridView_Skills.Location = new System.Drawing.Point(12, 12);
		this.dataGridView_Skills.Name = "dataGridView_Skills";
		this.dataGridView_Skills.ReadOnly = true;
		this.dataGridView_Skills.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Skills.RowHeadersVisible = false;
		this.dataGridView_Skills.RowTemplate.Height = 18;
		this.dataGridView_Skills.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Skills.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_Skills.Size = new System.Drawing.Size(392, 382);
		this.dataGridView_Skills.TabIndex = 0;
		this.dataGridView_Skills.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Skills_CellMouseEnter);
		this.dataGridView_Skills.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Skills_CellMouseLeave);
		this.dataGridView_Skills.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_Skills_Scroll);
		this.dataGridView_Skills.SelectionChanged += new System.EventHandler(dataGridView_Skills_SelectionChanged);
		this.dataGridView_Skills.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_Skills.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_Skills_MouseMove);
		this.Column_SkillId.HeaderText = "Skill\u00a0Id";
		this.Column_SkillId.Name = "Column_SkillId";
		this.Column_SkillId.ReadOnly = true;
		this.Column_SkillId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_SkillId.Width = 60;
		this.Column_SkillName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_SkillName.HeaderText = "Name";
		this.Column_SkillName.Name = "Column_SkillName";
		this.Column_SkillName.ReadOnly = true;
		this.Column_SkillName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.richTextBox_SkillDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.richTextBox_SkillDesc.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.richTextBox_SkillDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.richTextBox_SkillDesc.Font = new System.Drawing.Font("Calibri", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.richTextBox_SkillDesc.ForeColor = System.Drawing.Color.White;
		this.richTextBox_SkillDesc.Location = new System.Drawing.Point(410, 12);
		this.richTextBox_SkillDesc.Name = "richTextBox_SkillDesc";
		this.richTextBox_SkillDesc.Size = new System.Drawing.Size(392, 470);
		this.richTextBox_SkillDesc.TabIndex = 1;
		this.richTextBox_SkillDesc.Text = "";
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Ok.Location = new System.Drawing.Point(11, 459);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(190, 23);
		this.button_Ok.TabIndex = 2;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Cancel.Location = new System.Drawing.Point(215, 459);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(190, 23);
		this.button_Cancel.TabIndex = 3;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.textBox_SearchSkillId.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_SearchSkillId.Location = new System.Drawing.Point(124, 402);
		this.textBox_SearchSkillId.Name = "textBox_SearchSkillId";
		this.textBox_SearchSkillId.Size = new System.Drawing.Size(280, 20);
		this.textBox_SearchSkillId.TabIndex = 4;
		this.textBox_SearchSkillId.TextChanged += new System.EventHandler(textBox_SearchSkillId_TextChanged);
		this.textBox_SearchSkillId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox_SearchSkillId_KeyPress);
		this.textBox_SearchSkillName.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.textBox_SearchSkillName.Location = new System.Drawing.Point(124, 431);
		this.textBox_SearchSkillName.Name = "textBox_SearchSkillName";
		this.textBox_SearchSkillName.Size = new System.Drawing.Size(280, 20);
		this.textBox_SearchSkillName.TabIndex = 5;
		this.textBox_SearchSkillName.TextChanged += new System.EventHandler(textBox_SearchSkillName_TextChanged);
		this.textBox_SearchSkillName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(textBox_SearchSkillName_KeyPress);
		this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(8, 406);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(71, 13);
		this.label1.TabIndex = 6;
		this.label1.Text = "Search By Id:";
		this.label2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(8, 435);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(90, 13);
		this.label2.TabIndex = 7;
		this.label2.Text = "Search By Name:";
		this.toolTip.AutoPopDelay = 90000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.toolTip.UseAnimation = false;
		this.toolTip.UseFading = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(812, 493);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.textBox_SearchSkillName);
		base.Controls.Add(this.textBox_SearchSkillId);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.richTextBox_SkillDesc);
		base.Controls.Add(this.dataGridView_Skills);
		this.MinimumSize = new System.Drawing.Size(828, 532);
		base.Name = "SelectSkillIdWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectSkillIdWindow";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SelectSkillIdWindow_FormClosing);
		base.Load += new System.EventHandler(SelectSkillIdWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectSkillIdWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Skills).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
