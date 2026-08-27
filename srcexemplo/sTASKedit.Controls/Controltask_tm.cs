using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using tasks;

namespace sTASKedit.Controls;

public class Controltask_tm : UserControl
{
	private task_tm task_Tm = new task_tm();

	private IContainer components = null;

	private Label label_year;

	private Label label_month;

	private Label label_day;

	private Label label_hour;

	private Label label_min;

	private Label label_wday;

	private ComboBox comboBox_wday;

	private TextBox textBox_year;

	private TextBox textBox_month;

	private TextBox textBox_day;

	private TextBox textBox_hour;

	private TextBox textBox_min;

	public Controltask_tm()
	{
		InitializeComponent();
		UpdateControl(new task_tm());
	}

	[CLSCompliant(false)]
	public void UpdateControl(task_tm TaskTm)
	{
		task_Tm = TaskTm;
		textBox_year.Text = task_Tm.year.ToString();
		textBox_month.Text = task_Tm.month.ToString();
		textBox_day.Text = task_Tm.day.ToString();
		textBox_hour.Text = task_Tm.hour.ToString();
		textBox_min.Text = task_Tm.min.ToString();
		comboBox_wday.SelectedIndex = task_Tm.wday + 1;
	}

	private void textBox_year_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_year.Text))
		{
			textBox_year.Text = "0";
		}
		if (int.TryParse(textBox_year.Text, out var result))
		{
			task_Tm.year = result;
			return;
		}
		textBox_year.Text = "0";
		task_Tm.year = 0;
	}

	private void textBox_month_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_month.Text))
		{
			textBox_month.Text = "0";
		}
		if (int.TryParse(textBox_month.Text, out var result))
		{
			task_Tm.month = result;
			return;
		}
		textBox_month.Text = "0";
		task_Tm.month = 0;
	}

	private void textBox_day_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_day.Text))
		{
			textBox_day.Text = "0";
		}
		if (int.TryParse(textBox_day.Text, out var result))
		{
			task_Tm.day = result;
			return;
		}
		textBox_day.Text = "0";
		task_Tm.day = 0;
	}

	private void textBox_hour_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_hour.Text))
		{
			textBox_hour.Text = "0";
		}
		if (int.TryParse(textBox_hour.Text, out var result))
		{
			task_Tm.hour = result;
			return;
		}
		textBox_hour.Text = "0";
		task_Tm.hour = 0;
	}

	private void textBox_min_Leave(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(textBox_min.Text))
		{
			textBox_min.Text = "0";
		}
		if (int.TryParse(textBox_min.Text, out var result))
		{
			task_Tm.min = result;
			return;
		}
		textBox_min.Text = "0";
		task_Tm.min = 0;
	}

	private void comboBox_wday_SelectedIndexChanged(object sender, EventArgs e)
	{
		task_Tm.wday = comboBox_wday.SelectedIndex - 1;
	}

	public void SetLocalization()
	{
		string[] array = new string[9]
		{
			GlobalProgramData.TX(2099),
			GlobalProgramData.TX(2100),
			GlobalProgramData.TX(2101),
			GlobalProgramData.TX(2102),
			GlobalProgramData.TX(2103),
			GlobalProgramData.TX(2104),
			GlobalProgramData.TX(2105),
			GlobalProgramData.TX(2106),
			GlobalProgramData.TX(2107)
		};
		label_year.Text = GlobalProgramData.TX(5000);
		label_month.Text = GlobalProgramData.TX(5001);
		label_day.Text = GlobalProgramData.TX(5002);
		label_hour.Text = GlobalProgramData.TX(5003);
		label_min.Text = GlobalProgramData.TX(5004);
		label_wday.Text = GlobalProgramData.TX(5005);
		comboBox_wday.Items.Clear();
		ComboBox.ObjectCollection items = comboBox_wday.Items;
		object[] items2 = array;
		items.AddRange(items2);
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
		this.label_year = new System.Windows.Forms.Label();
		this.label_month = new System.Windows.Forms.Label();
		this.label_day = new System.Windows.Forms.Label();
		this.label_hour = new System.Windows.Forms.Label();
		this.label_min = new System.Windows.Forms.Label();
		this.label_wday = new System.Windows.Forms.Label();
		this.textBox_year = new System.Windows.Forms.TextBox();
		this.textBox_month = new System.Windows.Forms.TextBox();
		this.textBox_day = new System.Windows.Forms.TextBox();
		this.textBox_hour = new System.Windows.Forms.TextBox();
		this.textBox_min = new System.Windows.Forms.TextBox();
		this.comboBox_wday = new System.Windows.Forms.ComboBox();
		base.SuspendLayout();
		this.label_year.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_year.Location = new System.Drawing.Point(0, 0);
		this.label_year.Name = "label_year";
		this.label_year.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_year.Size = new System.Drawing.Size(48, 20);
		this.label_year.TabIndex = 0;
		this.label_year.Text = "year";
		this.label_year.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_month.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_month.Location = new System.Drawing.Point(47, 0);
		this.label_month.Name = "label_month";
		this.label_month.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_month.Size = new System.Drawing.Size(48, 20);
		this.label_month.TabIndex = 1;
		this.label_month.Text = "month";
		this.label_month.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_day.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_day.Location = new System.Drawing.Point(94, 0);
		this.label_day.Name = "label_day";
		this.label_day.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_day.Size = new System.Drawing.Size(48, 20);
		this.label_day.TabIndex = 2;
		this.label_day.Text = "day";
		this.label_day.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_hour.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_hour.Location = new System.Drawing.Point(141, 0);
		this.label_hour.Name = "label_hour";
		this.label_hour.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_hour.Size = new System.Drawing.Size(48, 20);
		this.label_hour.TabIndex = 3;
		this.label_hour.Text = "hour";
		this.label_hour.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_min.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_min.Location = new System.Drawing.Point(188, 0);
		this.label_min.Name = "label_min";
		this.label_min.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_min.Size = new System.Drawing.Size(48, 20);
		this.label_min.TabIndex = 4;
		this.label_min.Text = "min";
		this.label_min.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.label_wday.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.label_wday.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.label_wday.Location = new System.Drawing.Point(235, 0);
		this.label_wday.Name = "label_wday";
		this.label_wday.Padding = new System.Windows.Forms.Padding(0, 1, 0, 0);
		this.label_wday.Size = new System.Drawing.Size(48, 20);
		this.label_wday.TabIndex = 5;
		this.label_wday.Text = "wday";
		this.label_wday.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.textBox_year.Location = new System.Drawing.Point(0, 18);
		this.textBox_year.Multiline = true;
		this.textBox_year.Name = "textBox_year";
		this.textBox_year.Size = new System.Drawing.Size(48, 21);
		this.textBox_year.TabIndex = 6;
		this.textBox_year.Leave += new System.EventHandler(textBox_year_Leave);
		this.textBox_month.Location = new System.Drawing.Point(47, 18);
		this.textBox_month.Multiline = true;
		this.textBox_month.Name = "textBox_month";
		this.textBox_month.Size = new System.Drawing.Size(48, 21);
		this.textBox_month.TabIndex = 7;
		this.textBox_month.Leave += new System.EventHandler(textBox_month_Leave);
		this.textBox_day.Location = new System.Drawing.Point(94, 18);
		this.textBox_day.Multiline = true;
		this.textBox_day.Name = "textBox_day";
		this.textBox_day.Size = new System.Drawing.Size(48, 21);
		this.textBox_day.TabIndex = 8;
		this.textBox_day.Leave += new System.EventHandler(textBox_day_Leave);
		this.textBox_hour.Location = new System.Drawing.Point(141, 18);
		this.textBox_hour.Multiline = true;
		this.textBox_hour.Name = "textBox_hour";
		this.textBox_hour.Size = new System.Drawing.Size(48, 21);
		this.textBox_hour.TabIndex = 9;
		this.textBox_hour.Leave += new System.EventHandler(textBox_hour_Leave);
		this.textBox_min.Location = new System.Drawing.Point(188, 18);
		this.textBox_min.Multiline = true;
		this.textBox_min.Name = "textBox_min";
		this.textBox_min.Size = new System.Drawing.Size(48, 21);
		this.textBox_min.TabIndex = 10;
		this.textBox_min.Leave += new System.EventHandler(textBox_min_Leave);
		this.comboBox_wday.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_wday.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_wday.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.comboBox_wday.FormattingEnabled = true;
		this.comboBox_wday.Items.AddRange(new object[9] { "NULL", "ALL", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" });
		this.comboBox_wday.Location = new System.Drawing.Point(235, 18);
		this.comboBox_wday.Name = "comboBox_wday";
		this.comboBox_wday.Size = new System.Drawing.Size(48, 21);
		this.comboBox_wday.TabIndex = 11;
		this.comboBox_wday.SelectedIndexChanged += new System.EventHandler(comboBox_wday_SelectedIndexChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		base.Controls.Add(this.comboBox_wday);
		base.Controls.Add(this.textBox_min);
		base.Controls.Add(this.textBox_hour);
		base.Controls.Add(this.textBox_day);
		base.Controls.Add(this.textBox_month);
		base.Controls.Add(this.textBox_year);
		base.Controls.Add(this.label_wday);
		base.Controls.Add(this.label_min);
		base.Controls.Add(this.label_hour);
		base.Controls.Add(this.label_day);
		base.Controls.Add(this.label_month);
		base.Controls.Add(this.label_year);
		this.MinimumSize = new System.Drawing.Size(285, 41);
		base.Name = "Controltask_tm";
		base.Size = new System.Drawing.Size(285, 41);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
