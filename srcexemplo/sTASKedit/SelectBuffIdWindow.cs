using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class SelectBuffIdWindow : Form
{
	private int CurrentId;

	private bool Scrolling = false;

	private IContainer components = null;

	private Button button_Ok;

	private Button button_Cancel;

	public DataGridView dataGridView_Buffs;

	private ToolTip toolTip;

	private DataGridViewTextBoxColumn Column_BuffId;

	private DataGridViewTextBoxColumn Column_BuffDesc;

	public SelectBuffIdWindow(int currentid)
	{
		InitializeComponent();
		CurrentId = currentid;
		SetLocalization();
		if (Settings.Fields.SelectBuffIdWindow_Size.Width > 0 && Settings.Fields.SelectBuffIdWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectBuffIdWindow_Size;
		}
	}

	private void SelectBuffIdWindow_Load(object sender, EventArgs e)
	{
		dataGridView_Buffs.Rows.Clear();
		DataGridViewRowCollection rows = dataGridView_Buffs.Rows;
		object[] values = new string[2]
		{
			"0",
			GlobalProgramData.TX(402)
		};
		rows.Add(values);
		if (GlobalProgramData.buff_str != null)
		{
			Dictionary<int, string>.KeyCollection keys = GlobalProgramData.buff_str.Keys;
			Dictionary<int, string>.ValueCollection values2 = GlobalProgramData.buff_str.Values;
			for (int i = 0; i < GlobalProgramData.buff_str.Count; i++)
			{
				try
				{
					DataGridViewRowCollection rows2 = dataGridView_Buffs.Rows;
					values = new string[2]
					{
						keys.ElementAt(i).ToString(),
						values2.ElementAt(i).Replace("\\r", Environment.NewLine).Replace("\\n", Environment.NewLine)
					};
					rows2.Add(values);
				}
				catch
				{
					MessageBox.Show(GlobalProgramData.TX(465));
				}
			}
		}
		if (GlobalProgramData.SelectBuffIdWindow_SelectedItemIndex < dataGridView_Buffs.RowCount)
		{
			dataGridView_Buffs.CurrentCell = dataGridView_Buffs.Rows[GlobalProgramData.SelectBuffIdWindow_SelectedItemIndex].Cells[0];
		}
		if (CurrentId == 0)
		{
			return;
		}
		for (int j = 0; j < dataGridView_Buffs.Rows.Count; j++)
		{
			if (Convert.ToInt32(dataGridView_Buffs.Rows[j].Cells[0].Value) == CurrentId)
			{
				dataGridView_Buffs.CurrentCell = dataGridView_Buffs.Rows[j].Cells[0];
				break;
			}
		}
	}

	private void dataGridView_Buffs_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (Scrolling || e.ColumnIndex < 0 || e.ColumnIndex >= 2 || e.RowIndex <= -1)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(dataGridView_Buffs.Rows[e.RowIndex].Cells[0].Value);
			if (num > 0 && Settings.Fields.EnableShowInfo)
			{
				string text = "";
				text += GlobalFunctions.ColorClean(GlobalProgramData.GetBuffDesc(num));
				Point point = Extensions.SetToolTipPos((Control)sender);
				toolTip.Show(text, (Control)sender, point.X, point.Y);
			}
		}
		catch
		{
		}
	}

	private void dataGridView_Buffs_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_Buffs_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_Buffs_MouseMove(object sender, MouseEventArgs e)
	{
		if (Scrolling)
		{
			Scrolling = false;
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

	private void SelectBuffIdWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (dataGridView_Buffs.RowCount > 0)
		{
			GlobalProgramData.SelectBuffIdWindow_SelectedItemIndex = dataGridView_Buffs.CurrentCell.RowIndex;
		}
	}

	private void SelectBuffIdWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectBuffIdWindow_Size = base.Size;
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
		Text = GlobalProgramData.TX(6018);
		Column_BuffId.HeaderText = GlobalProgramData.TX(6019);
		Column_BuffDesc.HeaderText = GlobalProgramData.TX(6020);
		button_Ok.Text = GlobalProgramData.TX(6021);
		button_Cancel.Text = GlobalProgramData.TX(6022);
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
		this.dataGridView_Buffs = new System.Windows.Forms.DataGridView();
		this.Column_BuffId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_BuffDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Buffs).BeginInit();
		base.SuspendLayout();
		this.dataGridView_Buffs.AllowUserToAddRows = false;
		this.dataGridView_Buffs.AllowUserToDeleteRows = false;
		this.dataGridView_Buffs.AllowUserToResizeColumns = false;
		this.dataGridView_Buffs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataGridView_Buffs.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_Buffs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Buffs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_Buffs.Columns.AddRange(this.Column_BuffId, this.Column_BuffDesc);
		this.dataGridView_Buffs.Location = new System.Drawing.Point(12, 12);
		this.dataGridView_Buffs.Name = "dataGridView_Buffs";
		this.dataGridView_Buffs.ReadOnly = true;
		this.dataGridView_Buffs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_Buffs.RowHeadersVisible = false;
		this.dataGridView_Buffs.RowTemplate.Height = 18;
		this.dataGridView_Buffs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_Buffs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_Buffs.ShowCellToolTips = false;
		this.dataGridView_Buffs.Size = new System.Drawing.Size(312, 202);
		this.dataGridView_Buffs.TabIndex = 0;
		this.dataGridView_Buffs.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Buffs_CellMouseEnter);
		this.dataGridView_Buffs.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_Buffs_CellMouseLeave);
		this.dataGridView_Buffs.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_Buffs_Scroll);
		this.dataGridView_Buffs.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_Buffs.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_Buffs_MouseMove);
		this.Column_BuffId.HeaderText = "Buff\u00a0Id";
		this.Column_BuffId.Name = "Column_BuffId";
		this.Column_BuffId.ReadOnly = true;
		this.Column_BuffId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_BuffId.Width = 60;
		this.Column_BuffDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_BuffDesc.HeaderText = "Description";
		this.Column_BuffDesc.Name = "Column_BuffDesc";
		this.Column_BuffDesc.ReadOnly = true;
		this.Column_BuffDesc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.button_Ok.Location = new System.Drawing.Point(11, 221);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(150, 23);
		this.button_Ok.TabIndex = 1;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.button_Cancel.Location = new System.Drawing.Point(175, 221);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(150, 23);
		this.button_Cancel.TabIndex = 2;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.toolTip.AutoPopDelay = 90000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.toolTip.UseAnimation = false;
		this.toolTip.UseFading = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(336, 255);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.dataGridView_Buffs);
		this.MinimumSize = new System.Drawing.Size(352, 294);
		base.Name = "SelectBuffIdWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectBuffIdWindow";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SelectBuffIdWindow_FormClosing);
		base.Load += new System.EventHandler(SelectBuffIdWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectBuffIdWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_Buffs).EndInit();
		base.ResumeLayout(false);
	}
}
