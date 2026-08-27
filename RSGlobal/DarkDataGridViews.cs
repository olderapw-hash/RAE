using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Drawing;

namespace RSGlobal;

public static class DarkDataGridViews
{
	private static bool enabled;

	private static int lastScanTick;

	private static readonly ConditionalWeakTable<DataGridView, object> themed = new ConditionalWeakTable<DataGridView, object>();

	public static void Enable()
	{
		if (enabled)
		{
			return;
		}
		enabled = true;
		Application.Idle += Application_Idle;
	}

	private static void Application_Idle(object sender, EventArgs e)
	{
		int tickCount = Environment.TickCount;
		if (tickCount - lastScanTick < 400)
		{
			return;
		}
		lastScanTick = tickCount;
		for (int i = 0; i < Application.OpenForms.Count; i++)
		{
			Form form = Application.OpenForms[i];
			if (form != null && form.IsHandleCreated)
			{
				ApplyToControl(form);
			}
		}
	}

	private static void ApplyToControl(Control control)
	{
		if (control is DataGridView dataGridView)
		{
			if (!themed.TryGetValue(dataGridView, out var _))
			{
				themed.Add(dataGridView, new object());
				dataGridView.DataBindingComplete += DataGridView_DataBindingComplete;
				dataGridView.ColumnAdded += DataGridView_ColumnAdded;
				dataGridView.HandleCreated += DataGridView_HandleCreated;
			}
			Apply(dataGridView);
		}
		for (int i = 0; i < control.Controls.Count; i++)
		{
			Control child = control.Controls[i];
			if (child != null)
			{
				ApplyToControl(child);
			}
		}
	}

	private static void DataGridView_HandleCreated(object sender, EventArgs e)
	{
		if (sender is DataGridView dataGridView)
		{
			Apply(dataGridView);
		}
	}

	private static void DataGridView_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
	{
		if (sender is DataGridView dataGridView)
		{
			Apply(dataGridView);
		}
	}

	private static void DataGridView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
	{
		if (sender is DataGridView dataGridView)
		{
			Apply(dataGridView);
		}
	}

	private static void Apply(DataGridView dataGridView)
	{
		Color backColor = Color.FromArgb(32, 32, 32);
		Color altBackColor = Color.FromArgb(26, 26, 26);
		Color headerBackColor = Color.FromArgb(22, 22, 22);
		Color borderColor = Color.FromArgb(55, 55, 55);
		Color foreColor = Color.White;
		Color selectionBackColor = Color.FromArgb(66, 66, 66);
		Color selectionForeColor = Color.White;

		dataGridView.BackgroundColor = backColor;
		dataGridView.GridColor = borderColor;
		dataGridView.EnableHeadersVisualStyles = false;
		dataGridView.BorderStyle = BorderStyle.FixedSingle;

		dataGridView.DefaultCellStyle.BackColor = backColor;
		dataGridView.DefaultCellStyle.ForeColor = foreColor;
		dataGridView.DefaultCellStyle.SelectionBackColor = selectionBackColor;
		dataGridView.DefaultCellStyle.SelectionForeColor = selectionForeColor;

		dataGridView.RowsDefaultCellStyle.BackColor = backColor;
		dataGridView.RowsDefaultCellStyle.ForeColor = foreColor;
		dataGridView.RowsDefaultCellStyle.SelectionBackColor = selectionBackColor;
		dataGridView.RowsDefaultCellStyle.SelectionForeColor = selectionForeColor;

		dataGridView.AlternatingRowsDefaultCellStyle.BackColor = altBackColor;
		dataGridView.AlternatingRowsDefaultCellStyle.ForeColor = foreColor;
		dataGridView.AlternatingRowsDefaultCellStyle.SelectionBackColor = selectionBackColor;
		dataGridView.AlternatingRowsDefaultCellStyle.SelectionForeColor = selectionForeColor;

		dataGridView.RowTemplate.DefaultCellStyle.BackColor = backColor;
		dataGridView.RowTemplate.DefaultCellStyle.ForeColor = foreColor;
		dataGridView.RowTemplate.DefaultCellStyle.SelectionBackColor = selectionBackColor;
		dataGridView.RowTemplate.DefaultCellStyle.SelectionForeColor = selectionForeColor;

		dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
		dataGridView.ColumnHeadersDefaultCellStyle.BackColor = headerBackColor;
		dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = foreColor;
		dataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBackColor;
		dataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = foreColor;

		dataGridView.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
		dataGridView.RowHeadersDefaultCellStyle.BackColor = headerBackColor;
		dataGridView.RowHeadersDefaultCellStyle.ForeColor = foreColor;
		dataGridView.RowHeadersDefaultCellStyle.SelectionBackColor = headerBackColor;
		dataGridView.RowHeadersDefaultCellStyle.SelectionForeColor = foreColor;

		dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

		for (int i = 0; i < dataGridView.Columns.Count; i++)
		{
			DataGridViewColumn column = dataGridView.Columns[i];
			if (column == null)
			{
				continue;
			}
			DataGridViewCellStyle style = column.DefaultCellStyle;
			if (IsLightColor(style.BackColor) || style.BackColor == SystemColors.Window)
			{
				style.BackColor = Color.Empty;
			}
			if (IsLightColor(style.SelectionBackColor) || style.SelectionBackColor == SystemColors.Highlight)
			{
				style.SelectionBackColor = Color.Empty;
			}
			if (style.ForeColor == Color.Black || style.ForeColor == SystemColors.WindowText)
			{
				style.ForeColor = Color.Empty;
			}
			if (style.SelectionForeColor == Color.Black || style.SelectionForeColor == SystemColors.HighlightText)
			{
				style.SelectionForeColor = Color.Empty;
			}
		}
	}

	private static bool IsLightColor(Color color)
	{
		if (color == Color.Empty || color.A == 0)
		{
			return false;
		}
		return color.R + color.G + color.B >= 600;
	}
}

