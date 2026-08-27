using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class SelectTransformedFormIdWindow : Form
{
	private int CurrentId;

	private bool Scrolling = false;

	private IContainer components = null;

	private Button button_Ok;

	private Button button_Cancel;

	public DataGridView dataGridView_TransformedForms;

	private ToolTip toolTip;

	private DataGridViewTextBoxColumn Column_TransformedFormId;

	private DataGridViewTextBoxColumn Column_TransformedFormName;

	public SelectTransformedFormIdWindow(int currentid)
	{
		InitializeComponent();
		CurrentId = currentid;
		SetLocalization();
		if (Settings.Fields.SelectTransformedFormIdWindow_Size.Width > 0 && Settings.Fields.SelectTransformedFormIdWindow_Size.Height > 0)
		{
			base.Size = Settings.Fields.SelectTransformedFormIdWindow_Size;
		}
	}

	private void SelectTransformedFormIdWindow_Load(object sender, EventArgs e)
	{
		Dictionary<int, int>.KeyCollection keys = GlobalProgramData.transformedformslist.Keys;
		dataGridView_TransformedForms.Rows.Clear();
		DataGridViewRowCollection rows = dataGridView_TransformedForms.Rows;
		object[] values = new string[2]
		{
			"0",
			GlobalProgramData.TX(402)
		};
		rows.Add(values);
		for (int i = 0; i < GlobalProgramData.transformedformslist.Count - 1; i++)
		{
			try
			{
				DataGridViewRowCollection rows2 = dataGridView_TransformedForms.Rows;
				values = new string[2]
				{
					keys.ElementAt(i).ToString(),
					GlobalProgramData.GetTransformedFormName(keys.ElementAt(i))
				};
				rows2.Add(values);
			}
			catch
			{
				MessageBox.Show(GlobalProgramData.TX(465));
			}
		}
		if (GlobalProgramData.SelectTransformedFormIdWindow_SelectedItemIndex < dataGridView_TransformedForms.RowCount)
		{
			dataGridView_TransformedForms.CurrentCell = dataGridView_TransformedForms.Rows[GlobalProgramData.SelectTransformedFormIdWindow_SelectedItemIndex].Cells[0];
		}
		if (CurrentId == 0)
		{
			return;
		}
		for (int j = 0; j < dataGridView_TransformedForms.Rows.Count; j++)
		{
			if (Convert.ToInt32(dataGridView_TransformedForms.Rows[j].Cells[0].Value) == CurrentId)
			{
				dataGridView_TransformedForms.CurrentCell = dataGridView_TransformedForms.Rows[j].Cells[0];
				break;
			}
		}
	}

	private void dataGridView_TransformedForms_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
	{
		if (Scrolling || e.ColumnIndex < 0 || e.ColumnIndex >= 2 || e.RowIndex <= -1)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(dataGridView_TransformedForms.Rows[e.RowIndex].Cells[0].Value);
			if (num > 0 && Settings.Fields.EnableShowInfo)
			{
				string text = "";
				text += GlobalFunctions.ColorClean(GlobalProgramData.GetTransformedFormName(num));
				Point point = Extensions.SetToolTipPos((Control)sender);
				toolTip.Show(text, (Control)sender, point.X, point.Y);
			}
		}
		catch
		{
		}
	}

	private void dataGridView_TransformedForms_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
	{
		toolTip.Hide((Control)sender);
	}

	private void dataGridView_TransformedForms_Scroll(object sender, ScrollEventArgs e)
	{
		Scrolling = true;
	}

	private void dataGridView_TransformedForms_MouseMove(object sender, MouseEventArgs e)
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

	private void SelectTransformedFormIdWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		GlobalProgramData.SelectTransformedFormIdWindow_SelectedItemIndex = dataGridView_TransformedForms.CurrentCell.RowIndex;
	}

	private void SelectTransformedFormIdWindow_SizeChanged(object sender, EventArgs e)
	{
		if (base.WindowState != FormWindowState.Maximized)
		{
			Settings.Fields.SelectTransformedFormIdWindow_Size = base.Size;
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
		Text = GlobalProgramData.TX(6104);
		Column_TransformedFormId.HeaderText = GlobalProgramData.TX(6105);
		Column_TransformedFormName.HeaderText = GlobalProgramData.TX(6025);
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
		this.dataGridView_TransformedForms = new System.Windows.Forms.DataGridView();
		this.Column_TransformedFormId = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column_TransformedFormName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_TransformedForms).BeginInit();
		base.SuspendLayout();
		this.dataGridView_TransformedForms.AllowUserToAddRows = false;
		this.dataGridView_TransformedForms.AllowUserToDeleteRows = false;
		this.dataGridView_TransformedForms.AllowUserToResizeColumns = false;
		this.dataGridView_TransformedForms.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dataGridView_TransformedForms.BackgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_TransformedForms.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_TransformedForms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.dataGridView_TransformedForms.Columns.AddRange(this.Column_TransformedFormId, this.Column_TransformedFormName);
		this.dataGridView_TransformedForms.Location = new System.Drawing.Point(12, 12);
		this.dataGridView_TransformedForms.Name = "dataGridView_TransformedForms";
		this.dataGridView_TransformedForms.ReadOnly = true;
		this.dataGridView_TransformedForms.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_TransformedForms.RowHeadersVisible = false;
		this.dataGridView_TransformedForms.RowTemplate.Height = 18;
		this.dataGridView_TransformedForms.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_TransformedForms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView_TransformedForms.ShowCellToolTips = false;
		this.dataGridView_TransformedForms.Size = new System.Drawing.Size(312, 202);
		this.dataGridView_TransformedForms.TabIndex = 0;
		this.dataGridView_TransformedForms.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_TransformedForms_CellMouseEnter);
		this.dataGridView_TransformedForms.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(dataGridView_TransformedForms_CellMouseLeave);
		this.dataGridView_TransformedForms.Scroll += new System.Windows.Forms.ScrollEventHandler(dataGridView_TransformedForms_Scroll);
		this.dataGridView_TransformedForms.MouseEnter += new System.EventHandler(SetFocus);
		this.dataGridView_TransformedForms.MouseMove += new System.Windows.Forms.MouseEventHandler(dataGridView_TransformedForms_MouseMove);
		this.Column_TransformedFormId.HeaderText = "Id";
		this.Column_TransformedFormId.Name = "Column_TransformedFormId";
		this.Column_TransformedFormId.ReadOnly = true;
		this.Column_TransformedFormId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column_TransformedFormId.Width = 60;
		this.Column_TransformedFormName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column_TransformedFormName.HeaderText = "Name";
		this.Column_TransformedFormName.Name = "Column_TransformedFormName";
		this.Column_TransformedFormName.ReadOnly = true;
		this.Column_TransformedFormName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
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
		base.Controls.Add(this.dataGridView_TransformedForms);
		this.MinimumSize = new System.Drawing.Size(352, 294);
		base.Name = "SelectTransformedFormIdWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SelectTransformedFormIdWindow";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SelectTransformedFormIdWindow_FormClosing);
		base.Load += new System.EventHandler(SelectTransformedFormIdWindow_Load);
		base.SizeChanged += new System.EventHandler(SelectTransformedFormIdWindow_SizeChanged);
		((System.ComponentModel.ISupportInitialize)this.dataGridView_TransformedForms).EndInit();
		base.ResumeLayout(false);
	}
}
