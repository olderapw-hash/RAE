using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public class SearchUI : Form
{
	private List<object[]> res = new List<object[]>();

	private MainForm f;

	private IContainer components = null;

	private ListBox Result;

	public SearchUI(List<object[]> res, MainForm f)
	{
		this.res = res;
		this.f = f;
		InitializeComponent();
		foreach (object[] re in res)
		{
			switch (Convert.ToInt32(re[0]))
			{
			case 0:
				Result.Items.Add("Триггер ID: " + (re[1] as CPolicyData).ID);
				break;
			case 1:
				Result.Items.Add($"Триггер ID: {(re[1] as CPolicyData).ID}; Контроллер: [{(re[2] as CTriggerData).uID}] {(re[2] as CTriggerData).szName}");
				break;
			case 2:
				Result.Items.Add($"Триггер ID: {(re[1] as CPolicyData).ID}; Контроллер: {(re[2] as CTriggerData).uID}; Операция: {re[3].ToString()}");
				break;
			}
		}
	}

	private void Result_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Result.SelectedIndex > -1)
		{
			int num = Convert.ToInt32(res[Result.SelectedIndex][0]);
			f.triggers_list.ClearSelected();
			f.controllers_list.ClearSelected();
			f.operations_list.ClearSelected();
			switch (num)
			{
			case 0:
				f.triggers_list.SelectedIndex = Convert.ToInt32(res[Result.SelectedIndex][2]);
				break;
			case 1:
				f.triggers_list.SelectedIndex = Convert.ToInt32(res[Result.SelectedIndex][3]);
				f.controllers_list.SelectedIndex = Convert.ToInt32(res[Result.SelectedIndex][4]);
				break;
			case 2:
				f.triggers_list.SelectedIndex = Convert.ToInt32(res[Result.SelectedIndex][4]);
				f.controllers_list.SelectedIndex = Convert.ToInt32(res[Result.SelectedIndex][5]);
				f.operations_list.SelectedIndex = Convert.ToInt32(res[Result.SelectedIndex][6]);
				break;
			}
			f.Focus();
		}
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
		this.Result = new System.Windows.Forms.ListBox();
		base.SuspendLayout();
		this.Result.Dock = System.Windows.Forms.DockStyle.Fill;
		this.Result.FormattingEnabled = true;
		this.Result.Location = new System.Drawing.Point(0, 0);
		this.Result.Name = "Result";
		this.Result.Size = new System.Drawing.Size(384, 261);
		this.Result.TabIndex = 0;
		this.Result.SelectedIndexChanged += new System.EventHandler(Result_SelectedIndexChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(384, 261);
		base.Controls.Add(this.Result);
		base.Name = "SearchUI";
		this.Text = "SearchUI";
		base.ResumeLayout(false);
	}
}
