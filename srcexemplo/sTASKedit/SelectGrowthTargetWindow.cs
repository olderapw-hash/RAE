using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sTASKedit;

public class SelectGrowthTargetWindow : Form
{
	[CLSCompliant(false)]
	public uint GrowthTarget;

	private bool Scrolling = false;

	private IContainer components = null;

	private DataGridView dataGridView_GrowthTargets;

	private Button button_Ok;

	private Button button_Cancel;

	private ToolTip toolTip;

	private DataGridViewTextBoxColumn Column_GrowthTargetMask;

	private DataGridViewCheckBoxColumn Column_GrowthTargetUse;

	private DataGridViewTextBoxColumn Column_GrowthTargetDescription;

	public SelectGrowthTargetWindow(int growthtarget)
	{
		InitializeComponent();
		GrowthTarget = (uint)growthtarget;
		SetLocalization();
		if (Settings.Fields.SelectGrowthTargetWindow_Size.Width > 0 && Settings.Fields.SelectGrowthTargetWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectGrowthTargetWindow_Size;
		}
	}

	private void SelectGrowthTargetWindow_Load(object sender, EventArgs e)
	{
		uint num = 1u;
		for (int i = 1; i <= 24; i++)
		{
			bool flag = false;
			if ((GrowthTarget & num) != 0)
			{
				flag = true;
			}
			DataGridViewRowCollection rows = dataGridView_GrowthTargets.Rows;
			object[] values = new string[3]
			{
				num.ToString(),
				flag.ToString(),
				GlobalProgramData.TX(3800 + i)
			};
			rows.Add(values);
			num *= 2;
		}
	}

	private void dataGridView_GrowthTargets_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (!Scrolling && e.ColumnIndex >= 0 && e.ColumnIndex < 3 && e.RowIndex > -1)
		{
			try
			{
				string text = dataGridView_GrowthTargets.Rows[e.RowIndex].Cells[2].Value.ToString();
				Point point = Extensions.SetToolTipPos((Control)sender);
				toolTip.Show(text, (Control)sender, point.X, point.Y);
			}
			catch
			{
			}
		}
	}

	private void dataGridView_RelayStations_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_RelayStations_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_RelayStations_MouseMove(object sender, MouseEventArgs e)
	{
		if (Scrolling)
		{
			Scrolling = false;
		}
	}

	private void button_Ok_Click(object sender, EventArgs e)
	{
		GrowthTarget = 0u;
		for (int i = 0; i < dataGridView_GrowthTargets.RowCount; i++)
		{
			if (Convert.ToBoolean(dataGridView_GrowthTargets.Rows[i].Cells[1].Value))
			{
				GrowthTarget += Convert.ToUInt32(dataGridView_GrowthTargets.Rows[i].Cells[0].Value);
			}
		}
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void button_Cancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	private void SelectGrowthTargetWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectGrowthTargetWindow_Size = base.Size;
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
		Text = GlobalProgramData.TX(6041);
		Column_GrowthTargetMask.HeaderText = GlobalProgramData.TX(6042);
		Column_GrowthTargetUse.HeaderText = GlobalProgramData.TX(6043);
		Column_GrowthTargetDescription.HeaderText = GlobalProgramData.TX(6020);
		button_Ok.Text = GlobalProgramData.TX(6033);
		button_Cancel.Text = GlobalProgramData.TX(6034);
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
		this.dataGridView_GrowthTargets = new System.Windows.Forms.DataGridView();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.Column_GrowthTargetMask = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_GrowthTargetUse = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.Column_GrowthTargetDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_GrowthTargets).BeginInit();
		base.SuspendLayout();
		this.dataGridView_GrowthTargets.AllowUserToAddRows = false;
		this.dataGridView_GrowthTargets.AllowUserToDeleteRows = false;
		this.dataGridView_GrowthTargets.AllowUserToResizeColumns = false;
		this.dataGridView_GrowthTargets.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataGridView_GrowthTargets.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_GrowthTargets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_GrowthTargets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_GrowthTargets.Columns.AddRange(this.Column_GrowthTargetMask, this.Column_GrowthTargetUse, this.Column_GrowthTargetDescription);
		this.dataGridView_GrowthTargets.Location = new System.Drawing.Point(12, 12);
		this.dataGridView_GrowthTargets.Name = "dataGridView_GrowthTargets";
		this.dataGridView_GrowthTargets.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_GrowthTargets.RowHeadersVisible = false;
		this.dataGridView_GrowthTargets.RowTemplate.Height = 18;
		this.dataGridView_GrowthTargets.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_GrowthTargets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_GrowthTargets.ShowCellToolTips = false;
		this.dataGridView_GrowthTargets.Size = new System.Drawing.Size(312, 202);
		this.dataGridView_GrowthTargets.TabIndex = 0;
		this.dataGridView_GrowthTargets.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_GrowthTargets_CellMouseEnter);
		this.dataGridView_GrowthTargets.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_RelayStations_CellMouseLeave);
		this.dataGridView_GrowthTargets.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_RelayStations_Scroll);
		this.dataGridView_GrowthTargets.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_GrowthTargets.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_RelayStations_MouseMove);
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.button_Ok.Location = new System.Drawing.Point(11, 221);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(150, 23);
		this.button_Ok.TabIndex = 2;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
		this.button_Cancel.Location = new System.Drawing.Point(175, 221);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(150, 23);
		this.button_Cancel.TabIndex = 3;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.toolTip.AutoPopDelay = 90000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.toolTip.UseAnimation = false;
		this.toolTip.UseFading = false;
		this.Column_GrowthTargetMask.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column_GrowthTargetMask.HeaderText = "Mask";
		this.Column_GrowthTargetMask.Name = "Column_GrowthTargetMask";
		this.Column_GrowthTargetMask.ReadOnly = true;
		this.Column_GrowthTargetMask.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_GrowthTargetMask.Width = 39;
		this.Column_GrowthTargetUse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column_GrowthTargetUse.HeaderText = "Use";
		this.Column_GrowthTargetUse.Name = "Column_GrowthTargetUse";
		this.Column_GrowthTargetUse.Width = 32;
		this.Column_GrowthTargetDescription.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_GrowthTargetDescription.HeaderText = "Description";
		this.Column_GrowthTargetDescription.Name = "Column_GrowthTargetDescription";
		this.Column_GrowthTargetDescription.ReadOnly = true;
		this.Column_GrowthTargetDescription.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(336, 255);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.dataGridView_GrowthTargets);
		this.MinimumSize = new System.Drawing.Size(352, 294);
		base.Name = "SelectGrowthTargetWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectGrowthTargetWindow";
		base.Load += new System.EventHandler(SelectGrowthTargetWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectGrowthTargetWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_GrowthTargets).EndInit();
		base.ResumeLayout(false);
	}
}
