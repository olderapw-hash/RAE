using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class PlayerWantedOccupationsWindow : Form
{
	private uint value = 0u;

	private IContainer components = null;

	private CheckBox checkBox_Occupation_1;

	private CheckBox checkBox_Occupation_2;

	private CheckBox checkBox_Occupation_3;

	private CheckBox checkBox_Occupation_4;

	private CheckBox checkBox_Occupation_5;

	private CheckBox checkBox_Occupation_6;

	private CheckBox checkBox_Occupation_7;

	private CheckBox checkBox_Occupation_8;

	private CheckBox checkBox_Occupation_9;

	private CheckBox checkBox_Occupation_10;

	private CheckBox checkBox_Occupation_11;

	private CheckBox checkBox_Occupation_12;

	private Button button_Ok;

	private Button button_Cancel;

	public TextBox textBox_Occupations;

	private CheckBox checkBox_Occupation_13;

	private CheckBox checkBox_Occupation_14;

	private CheckBox checkBox_Occupation_15;

	private CheckBox checkBox_Occupation_16;

	private CheckBox checkBox_Occupation_17;

	public PlayerWantedOccupationsWindow(int Occupations)
	{
		InitializeComponent();
		SetLocalization();
		textBox_Occupations.Text = Occupations.ToString();
		Occupations_ClickChanged();
	}

	private void Occupations_CheckedChanged(object sender, EventArgs e)
	{
		if (((CheckBox)sender).Checked)
		{
			value += uint.Parse(((CheckBox)sender).Tag.ToString());
		}
		else
		{
			value -= uint.Parse(((CheckBox)sender).Tag.ToString());
		}
		textBox_Occupations.Text = value.ToString();
	}

	public void Occupations_ClickChanged()
	{
		if (!uint.TryParse(textBox_Occupations.Text, out var result))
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
		for (int j = 0; j <= 16; j++)
		{
			if (base.Controls.Find($"checkBox_Occupation_{j + 1}", searchAllChildren: true).FirstOrDefault() is CheckBox checkBox && list.Contains(j))
			{
				checkBox.Checked = true;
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
		Text = GlobalProgramData.TX(6000);
		for (int i = 1; i <= 17; i++)
		{
			if (base.Controls.Find($"checkBox_Occupation_{i}", searchAllChildren: true).FirstOrDefault() is CheckBox checkBox)
			{
				checkBox.Text = GlobalProgramData.TX(1119 + i);
			}
		}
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
		this.textBox_Occupations = new System.Windows.Forms.TextBox();
		this.checkBox_Occupation_1 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_2 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_3 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_4 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_5 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_6 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_7 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_8 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_9 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_10 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_11 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_12 = new System.Windows.Forms.CheckBox();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.checkBox_Occupation_13 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_14 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_15 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_16 = new System.Windows.Forms.CheckBox();
		this.checkBox_Occupation_17 = new System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this.textBox_Occupations.Location = new System.Drawing.Point(10, 12);
		this.textBox_Occupations.Name = "textBox_Occupations";
		this.textBox_Occupations.Size = new System.Drawing.Size(234, 20);
		this.textBox_Occupations.TabIndex = 0;
		this.textBox_Occupations.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.checkBox_Occupation_1.AutoSize = true;
		this.checkBox_Occupation_1.Location = new System.Drawing.Point(10, 48);
		this.checkBox_Occupation_1.Name = "checkBox_Occupation_1";
		this.checkBox_Occupation_1.Size = new System.Drawing.Size(84, 17);
		this.checkBox_Occupation_1.TabIndex = 1;
		this.checkBox_Occupation_1.Tag = "1";
		this.checkBox_Occupation_1.Text = "Blademaster";
		this.checkBox_Occupation_1.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_1.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_2.AutoSize = true;
		this.checkBox_Occupation_2.Location = new System.Drawing.Point(150, 48);
		this.checkBox_Occupation_2.Name = "checkBox_Occupation_2";
		this.checkBox_Occupation_2.Size = new System.Drawing.Size(59, 17);
		this.checkBox_Occupation_2.TabIndex = 2;
		this.checkBox_Occupation_2.Tag = "2";
		this.checkBox_Occupation_2.Text = "Wizard";
		this.checkBox_Occupation_2.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_2.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_3.AutoSize = true;
		this.checkBox_Occupation_3.Location = new System.Drawing.Point(150, 126);
		this.checkBox_Occupation_3.Name = "checkBox_Occupation_3";
		this.checkBox_Occupation_3.Size = new System.Drawing.Size(63, 17);
		this.checkBox_Occupation_3.TabIndex = 3;
		this.checkBox_Occupation_3.Tag = "4";
		this.checkBox_Occupation_3.Text = "Psychic";
		this.checkBox_Occupation_3.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_3.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_4.AutoSize = true;
		this.checkBox_Occupation_4.Location = new System.Drawing.Point(150, 74);
		this.checkBox_Occupation_4.Name = "checkBox_Occupation_4";
		this.checkBox_Occupation_4.Size = new System.Drawing.Size(86, 17);
		this.checkBox_Occupation_4.TabIndex = 4;
		this.checkBox_Occupation_4.Tag = "8";
		this.checkBox_Occupation_4.Text = "Venomancer";
		this.checkBox_Occupation_4.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_4.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_5.AutoSize = true;
		this.checkBox_Occupation_5.Location = new System.Drawing.Point(10, 74);
		this.checkBox_Occupation_5.Name = "checkBox_Occupation_5";
		this.checkBox_Occupation_5.Size = new System.Drawing.Size(71, 17);
		this.checkBox_Occupation_5.TabIndex = 5;
		this.checkBox_Occupation_5.Tag = "16";
		this.checkBox_Occupation_5.Text = "Barbarian";
		this.checkBox_Occupation_5.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_5.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_6.AutoSize = true;
		this.checkBox_Occupation_6.Location = new System.Drawing.Point(10, 126);
		this.checkBox_Occupation_6.Name = "checkBox_Occupation_6";
		this.checkBox_Occupation_6.Size = new System.Drawing.Size(67, 17);
		this.checkBox_Occupation_6.TabIndex = 6;
		this.checkBox_Occupation_6.Tag = "32";
		this.checkBox_Occupation_6.Text = "Assassin";
		this.checkBox_Occupation_6.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_6.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_7.AutoSize = true;
		this.checkBox_Occupation_7.Location = new System.Drawing.Point(10, 100);
		this.checkBox_Occupation_7.Name = "checkBox_Occupation_7";
		this.checkBox_Occupation_7.Size = new System.Drawing.Size(57, 17);
		this.checkBox_Occupation_7.TabIndex = 7;
		this.checkBox_Occupation_7.Tag = "64";
		this.checkBox_Occupation_7.Text = "Archer";
		this.checkBox_Occupation_7.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_7.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_8.AutoSize = true;
		this.checkBox_Occupation_8.Location = new System.Drawing.Point(150, 100);
		this.checkBox_Occupation_8.Name = "checkBox_Occupation_8";
		this.checkBox_Occupation_8.Size = new System.Drawing.Size(52, 17);
		this.checkBox_Occupation_8.TabIndex = 8;
		this.checkBox_Occupation_8.Tag = "128";
		this.checkBox_Occupation_8.Text = "Cleric";
		this.checkBox_Occupation_8.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_8.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_9.AutoSize = true;
		this.checkBox_Occupation_9.Location = new System.Drawing.Point(10, 152);
		this.checkBox_Occupation_9.Name = "checkBox_Occupation_9";
		this.checkBox_Occupation_9.Size = new System.Drawing.Size(60, 17);
		this.checkBox_Occupation_9.TabIndex = 9;
		this.checkBox_Occupation_9.Tag = "256";
		this.checkBox_Occupation_9.Text = "Seeker";
		this.checkBox_Occupation_9.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_9.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_10.AutoSize = true;
		this.checkBox_Occupation_10.Location = new System.Drawing.Point(150, 152);
		this.checkBox_Occupation_10.Name = "checkBox_Occupation_10";
		this.checkBox_Occupation_10.Size = new System.Drawing.Size(56, 17);
		this.checkBox_Occupation_10.TabIndex = 10;
		this.checkBox_Occupation_10.Tag = "512";
		this.checkBox_Occupation_10.Text = "Mystic";
		this.checkBox_Occupation_10.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_10.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_11.AutoSize = true;
		this.checkBox_Occupation_11.Location = new System.Drawing.Point(10, 178);
		this.checkBox_Occupation_11.Name = "checkBox_Occupation_11";
		this.checkBox_Occupation_11.Size = new System.Drawing.Size(77, 17);
		this.checkBox_Occupation_11.TabIndex = 11;
		this.checkBox_Occupation_11.Tag = "1024";
		this.checkBox_Occupation_11.Text = "Duskblade";
		this.checkBox_Occupation_11.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_11.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_12.AutoSize = true;
		this.checkBox_Occupation_12.Location = new System.Drawing.Point(150, 178);
		this.checkBox_Occupation_12.Name = "checkBox_Occupation_12";
		this.checkBox_Occupation_12.Size = new System.Drawing.Size(85, 17);
		this.checkBox_Occupation_12.TabIndex = 12;
		this.checkBox_Occupation_12.Tag = "2048";
		this.checkBox_Occupation_12.Text = "Stormbringer";
		this.checkBox_Occupation_12.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_12.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Ok.Location = new System.Drawing.Point(10, 232);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(100, 23);
		this.button_Ok.TabIndex = 16;
		this.button_Ok.Text = "OK";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button_Cancel.Location = new System.Drawing.Point(136, 232);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(100, 23);
		this.button_Cancel.TabIndex = 17;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.checkBox_Occupation_13.AutoSize = true;
		this.checkBox_Occupation_13.Location = new System.Drawing.Point(10, 204);
		this.checkBox_Occupation_13.Name = "checkBox_Occupation_13";
		this.checkBox_Occupation_13.Size = new System.Drawing.Size(73, 17);
		this.checkBox_Occupation_13.TabIndex = 13;
		this.checkBox_Occupation_13.Tag = "4096";
		this.checkBox_Occupation_13.Text = "Occup 13";
		this.checkBox_Occupation_13.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_13.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_14.AutoSize = true;
		this.checkBox_Occupation_14.Location = new System.Drawing.Point(150, 204);
		this.checkBox_Occupation_14.Name = "checkBox_Occupation_14";
		this.checkBox_Occupation_14.Size = new System.Drawing.Size(73, 17);
		this.checkBox_Occupation_14.TabIndex = 14;
		this.checkBox_Occupation_14.Tag = "8192";
		this.checkBox_Occupation_14.Text = "Occup 14";
		this.checkBox_Occupation_14.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_14.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_15.AutoSize = true;
		this.checkBox_Occupation_15.Location = new System.Drawing.Point(10, 230);
		this.checkBox_Occupation_15.Name = "checkBox_Occupation_15";
		this.checkBox_Occupation_15.Size = new System.Drawing.Size(73, 17);
		this.checkBox_Occupation_15.TabIndex = 15;
		this.checkBox_Occupation_15.Tag = "16384";
		this.checkBox_Occupation_15.Text = "Occup 15";
		this.checkBox_Occupation_15.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_15.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_16.AutoSize = true;
		this.checkBox_Occupation_16.Location = new System.Drawing.Point(150, 230);
		this.checkBox_Occupation_16.Name = "checkBox_Occupation_16";
		this.checkBox_Occupation_16.Size = new System.Drawing.Size(48, 17);
		this.checkBox_Occupation_16.TabIndex = 18;
		this.checkBox_Occupation_16.Tag = "32768";
		this.checkBox_Occupation_16.Text = "Bard";
		this.checkBox_Occupation_16.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_16.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		this.checkBox_Occupation_17.AutoSize = true;
		this.checkBox_Occupation_17.Location = new System.Drawing.Point(150, 230);
		this.checkBox_Occupation_17.Name = "checkBox_Occupation_17";
		this.checkBox_Occupation_17.Size = new System.Drawing.Size(61, 17);
		this.checkBox_Occupation_17.TabIndex = 18;
		this.checkBox_Occupation_17.Tag = "65536";
		this.checkBox_Occupation_17.Text = "Reaper";
		this.checkBox_Occupation_17.UseVisualStyleBackColor = true;
		this.checkBox_Occupation_17.CheckedChanged += new System.EventHandler(Occupations_CheckedChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(254, 290);
		base.ControlBox = false;
		base.Controls.Add(this.checkBox_Occupation_17);
		base.Controls.Add(this.checkBox_Occupation_16);
		base.Controls.Add(this.checkBox_Occupation_15);
		base.Controls.Add(this.checkBox_Occupation_14);
		base.Controls.Add(this.checkBox_Occupation_13);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.checkBox_Occupation_12);
		base.Controls.Add(this.checkBox_Occupation_11);
		base.Controls.Add(this.checkBox_Occupation_10);
		base.Controls.Add(this.checkBox_Occupation_9);
		base.Controls.Add(this.checkBox_Occupation_8);
		base.Controls.Add(this.checkBox_Occupation_7);
		base.Controls.Add(this.checkBox_Occupation_6);
		base.Controls.Add(this.checkBox_Occupation_5);
		base.Controls.Add(this.checkBox_Occupation_4);
		base.Controls.Add(this.checkBox_Occupation_3);
		base.Controls.Add(this.checkBox_Occupation_2);
		base.Controls.Add(this.checkBox_Occupation_1);
		base.Controls.Add(this.textBox_Occupations);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(270, 329);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(270, 329);
		base.Name = "PlayerWantedOccupationsWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Player Wanted Occupations";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
