using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class SelectTaskDescriptionIdWindow : Form
{
	private int CurrentId;

	private bool Scrolling = false;

	private IContainer components = null;

	private Button button_Ok;

	private Button button_Cancel;

	public DataGridView dataGridView_TaskDescriptions;

	private ToolTip toolTip;

	private DataGridViewTextBoxColumn Column_TaskDescriptionId;

	private DataGridViewTextBoxColumn Column_TaskDescriptionDesc;

	public SelectTaskDescriptionIdWindow(int currentid)
	{
		InitializeComponent();
		CurrentId = currentid;
		SetLocalization();
		if (Settings.Fields.SelectTaskDescriptionIdWindow_Size.Width > 0 && Settings.Fields.SelectTaskDescriptionIdWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectTaskDescriptionIdWindow_Size;
		}
	}

	private void SelectTaskDescriptionIdWindow_Load(object sender, EventArgs e)
	{
		dataGridView_TaskDescriptions.Rows.Clear();
		DataGridViewRowCollection rows = dataGridView_TaskDescriptions.Rows;
		object[] values = new string[2]
		{
			"0",
			GlobalProgramData.TX(402)
		};
		rows.Add(values);
		if (GlobalProgramData.taskdescriptions != null)
		{
			Dictionary<int, string>.KeyCollection keys = GlobalProgramData.taskdescriptions.Keys;
			Dictionary<int, string>.ValueCollection values2 = GlobalProgramData.taskdescriptions.Values;
			for (int i = 0; i < GlobalProgramData.taskdescriptions.Count; i++)
			{
				try
				{
					DataGridViewRowCollection rows2 = dataGridView_TaskDescriptions.Rows;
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
		if (GlobalProgramData.SelectTaskDescriptionIdWindow_SelectedItemIndex < dataGridView_TaskDescriptions.RowCount)
		{
			dataGridView_TaskDescriptions.CurrentCell = dataGridView_TaskDescriptions.Rows[GlobalProgramData.SelectTaskDescriptionIdWindow_SelectedItemIndex].Cells[0];
		}
		if (CurrentId == 0)
		{
			return;
		}
		for (int j = 0; j < dataGridView_TaskDescriptions.Rows.Count; j++)
		{
			if (Convert.ToInt32(dataGridView_TaskDescriptions.Rows[j].Cells[0].Value) == CurrentId)
			{
				dataGridView_TaskDescriptions.CurrentCell = dataGridView_TaskDescriptions.Rows[j].Cells[0];
				break;
			}
		}
	}

	private void dataGridView_TaskDescriptions_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (Scrolling || e.ColumnIndex < 0 || e.ColumnIndex >= 2 || e.RowIndex <= -1)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(dataGridView_TaskDescriptions.Rows[e.RowIndex].Cells[0].Value);
			if (num > 0 && Settings.Fields.EnableShowInfo)
			{
				string text = "";
				text += GlobalFunctions.ColorClean(GlobalProgramData.GetTaskDescriptionDesc(num));
				Point point = Extensions.SetToolTipPos((Control)sender);
				toolTip.Show(text, (Control)sender, point.X, point.Y);
			}
		}
		catch
		{
		}
	}

	private void dataGridView_TaskDescriptions_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_TaskDescriptions_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_TaskDescriptions_MouseMove(object sender, MouseEventArgs e)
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

	private void SelectTaskDescriptionIdWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (dataGridView_TaskDescriptions.RowCount > 0)
		{
			GlobalProgramData.SelectTaskDescriptionIdWindow_SelectedItemIndex = dataGridView_TaskDescriptions.CurrentCell.RowIndex;
		}
	}

	private void SelectTaskDescriptionIdWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectTaskDescriptionIdWindow_Size = base.Size;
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
		Text = GlobalProgramData.TX(6037);
		Column_TaskDescriptionId.HeaderText = GlobalProgramData.TX(6038);
		Column_TaskDescriptionDesc.HeaderText = GlobalProgramData.TX(6020);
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
		this.dataGridView_TaskDescriptions = new System.Windows.Forms.DataGridView();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.Column_TaskDescriptionId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_TaskDescriptionDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_TaskDescriptions).BeginInit();
		base.SuspendLayout();
		this.dataGridView_TaskDescriptions.AllowUserToAddRows = false;
		this.dataGridView_TaskDescriptions.AllowUserToDeleteRows = false;
		this.dataGridView_TaskDescriptions.AllowUserToResizeColumns = false;
		this.dataGridView_TaskDescriptions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataGridView_TaskDescriptions.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_TaskDescriptions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_TaskDescriptions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_TaskDescriptions.Columns.AddRange(this.Column_TaskDescriptionId, this.Column_TaskDescriptionDesc);
		this.dataGridView_TaskDescriptions.Location = new System.Drawing.Point(12, 12);
		this.dataGridView_TaskDescriptions.Name = "dataGridView_TaskDescriptions";
		this.dataGridView_TaskDescriptions.ReadOnly = true;
		this.dataGridView_TaskDescriptions.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_TaskDescriptions.RowHeadersVisible = false;
		this.dataGridView_TaskDescriptions.RowTemplate.Height = 18;
		this.dataGridView_TaskDescriptions.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_TaskDescriptions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_TaskDescriptions.ShowCellToolTips = false;
		this.dataGridView_TaskDescriptions.Size = new System.Drawing.Size(312, 202);
		this.dataGridView_TaskDescriptions.TabIndex = 0;
		this.dataGridView_TaskDescriptions.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_TaskDescriptions_CellMouseEnter);
		this.dataGridView_TaskDescriptions.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_TaskDescriptions_CellMouseLeave);
		this.dataGridView_TaskDescriptions.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_TaskDescriptions_Scroll);
		this.dataGridView_TaskDescriptions.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_TaskDescriptions.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_TaskDescriptions_MouseMove);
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
		this.Column_TaskDescriptionId.HeaderText = "Task\u00a0Description\u00a0Id";
		this.Column_TaskDescriptionId.Name = "Column_TaskDescriptionId";
		this.Column_TaskDescriptionId.ReadOnly = true;
		this.Column_TaskDescriptionId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_TaskDescriptionId.Width = 60;
		this.Column_TaskDescriptionDesc.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_TaskDescriptionDesc.HeaderText = "Description";
		this.Column_TaskDescriptionDesc.Name = "Column_TaskDescriptionDesc";
		this.Column_TaskDescriptionDesc.ReadOnly = true;
		this.Column_TaskDescriptionDesc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(336, 255);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.dataGridView_TaskDescriptions);
		this.MinimumSize = new System.Drawing.Size(352, 294);
		base.Name = "SelectTaskDescriptionIdWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectTaskDescriptionIdWindow";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SelectTaskDescriptionIdWindow_FormClosing);
		base.Load += new System.EventHandler(SelectTaskDescriptionIdWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectTaskDescriptionIdWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_TaskDescriptions).EndInit();
		base.ResumeLayout(false);
	}
}
