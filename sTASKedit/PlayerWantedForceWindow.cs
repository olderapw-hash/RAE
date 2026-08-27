using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class PlayerWantedForceWindow : Form
{
	private uint value = 0u;

	private IContainer components = null;

	private CheckBox checkBox_Force_1;

	private CheckBox checkBox_Force_2;

	private CheckBox checkBox_Force_3;

	private Button button_Ok;

	private Button button_Cancel;

	public TextBox textBox_Force;

	public PlayerWantedForceWindow(int Force)
	{
		InitializeComponent();
		SetLocalization();
		textBox_Force.Text = Force.ToString();
		Force_ClickChanged();
	}

	private void Force_CheckedChanged(object sender, EventArgs e)
	{
		if (((CheckBox)sender).Checked)
		{
			value += uint.Parse(((CheckBox)sender).Tag.ToString());
		}
		else
		{
			value -= uint.Parse(((CheckBox)sender).Tag.ToString());
		}
		textBox_Force.Text = value.ToString();
	}

	public void Force_ClickChanged()
	{
		if (!uint.TryParse(textBox_Force.Text, out var result))
		{
			throw new Exception(GlobalProgramData.TX(403));
		}
		for (int i = 0; i < base.Controls.Count; i++)
		{
			if (base.Controls[i].GetType().Name == "CheckBox")
			{
				((CheckBox)base.Controls[i]).Checked = false;
			}
		}
		List<int> list = new List<int>(GlobalFunctions.GetPowers((int)result));
		for (int j = 0; j < list.Count; j++)
		{
			switch (list[j])
			{
			case 0:
				checkBox_Force_1.Checked = true;
				break;
			case 1:
				checkBox_Force_2.Checked = true;
				break;
			case 2:
				checkBox_Force_3.Checked = true;
				break;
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

	public void SetLocalization()
	{
		Text = GlobalProgramData.TX(6007);
		checkBox_Force_1.Text = GlobalProgramData.TX(6008);
		checkBox_Force_2.Text = GlobalProgramData.TX(6009);
		checkBox_Force_3.Text = GlobalProgramData.TX(6010);
		button_Ok.Text = GlobalProgramData.TX(6011);
		button_Cancel.Text = GlobalProgramData.TX(6012);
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
		this.textBox_Force = new System.Windows.Forms.TextBox();
		this.checkBox_Force_1 = new System.Windows.Forms.CheckBox();
		this.checkBox_Force_2 = new System.Windows.Forms.CheckBox();
		this.checkBox_Force_3 = new System.Windows.Forms.CheckBox();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.textBox_Force.Location = new System.Drawing.Point(10, 12);
		this.textBox_Force.Name = "textBox_Force";
		this.textBox_Force.Size = new System.Drawing.Size(234, 20);
		this.textBox_Force.TabIndex = 0;
		this.textBox_Force.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.checkBox_Force_1.AutoSize = true;
		this.checkBox_Force_1.Location = new System.Drawing.Point(10, 48);
		this.checkBox_Force_1.Name = "checkBox_Force_1";
		this.checkBox_Force_1.Size = new System.Drawing.Size(60, 17);
		this.checkBox_Force_1.TabIndex = 1;
		this.checkBox_Force_1.Tag = "1";
		this.checkBox_Force_1.Text = "Corona";
		this.checkBox_Force_1.UseVisualStyleBackColor = true;
		this.checkBox_Force_1.CheckedChanged += new System.EventHandler(Force_CheckedChanged);
		this.checkBox_Force_2.AutoSize = true;
		this.checkBox_Force_2.Location = new System.Drawing.Point(150, 48);
		this.checkBox_Force_2.Name = "checkBox_Force_2";
		this.checkBox_Force_2.Size = new System.Drawing.Size(60, 17);
		this.checkBox_Force_2.TabIndex = 2;
		this.checkBox_Force_2.Tag = "2";
		this.checkBox_Force_2.Text = "Shroud";
		this.checkBox_Force_2.UseVisualStyleBackColor = true;
		this.checkBox_Force_2.CheckedChanged += new System.EventHandler(Force_CheckedChanged);
		this.checkBox_Force_3.AutoSize = true;
		this.checkBox_Force_3.Location = new System.Drawing.Point(10, 74);
		this.checkBox_Force_3.Name = "checkBox_Force_3";
		this.checkBox_Force_3.Size = new System.Drawing.Size(78, 17);
		this.checkBox_Force_3.TabIndex = 3;
		this.checkBox_Force_3.Tag = "4";
		this.checkBox_Force_3.Text = "Luminance";
		this.checkBox_Force_3.UseVisualStyleBackColor = true;
		this.checkBox_Force_3.CheckedChanged += new System.EventHandler(Force_CheckedChanged);
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Ok.Location = new System.Drawing.Point(19, -84);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(100, 23);
		this.button_Ok.TabIndex = 13;
		this.button_Ok.Text = "OK";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button_Cancel.Location = new System.Drawing.Point(135, -84);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(100, 23);
		this.button_Cancel.TabIndex = 14;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(254, 134);
		base.ControlBox = false;
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.checkBox_Force_3);
		base.Controls.Add(this.checkBox_Force_2);
		base.Controls.Add(this.checkBox_Force_1);
		base.Controls.Add(this.textBox_Force);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(270, 173);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(270, 173);
		base.Name = "PlayerWantedForceWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Player Wanted Force";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
