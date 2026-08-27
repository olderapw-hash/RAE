using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public class ClassMaskGenerator : Form
{
	private uint combo;

	private bool onLoad = true;

	private MainForm f;

	private IContainer components = null;

	private CheckBox checkBox1;

	private CheckBox checkBox2;

	private CheckBox checkBox3;

	private CheckBox checkBox4;

	private CheckBox checkBox5;

	private CheckBox checkBox6;

	private CheckBox checkBox7;

	private CheckBox checkBox8;

	private CheckBox checkBox9;

	private CheckBox checkBox10;

	private CheckBox checkBox11;

	private CheckBox checkBox12;

	public ClassMaskGenerator(MainForm f)
	{
		combo = Convert.ToUInt32(f.target_param.Text);
		this.f = f;
		InitializeComponent();
		LoadCombo();
	}

	private void Cb_CheckedChanged(object sender, EventArgs e)
	{
		if (!onLoad)
		{
			CheckBox checkBox = (CheckBox)sender;
			combo = (checkBox.Checked ? (combo += Convert.ToUInt32(checkBox.Tag)) : (combo -= Convert.ToUInt32(checkBox.Tag)));
			f.target_param.Text = combo.ToString();
		}
	}

	private void LoadCombo()
	{
		onLoad = true;
		for (int i = 0; i < base.Controls.Count - 1; i++)
		{
			CheckBox checkBox = (CheckBox)base.Controls[i];
			checkBox.Checked = false;
		}
		List<uint> list = new List<uint>(GetPowers(combo));
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] != 0)
			{
				CheckBox checkBox2 = (CheckBox)base.Controls["checkBox" + j];
				checkBox2.Checked = true;
			}
		}
		onLoad = false;
	}

	private IEnumerable<uint> GetPowers(uint value)
	{
		for (uint num = value; num != 0; num >>= 1)
		{
			yield return num & 1;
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
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.checkBox4 = new System.Windows.Forms.CheckBox();
		this.checkBox5 = new System.Windows.Forms.CheckBox();
		this.checkBox6 = new System.Windows.Forms.CheckBox();
		this.checkBox7 = new System.Windows.Forms.CheckBox();
		this.checkBox8 = new System.Windows.Forms.CheckBox();
		this.checkBox9 = new System.Windows.Forms.CheckBox();
		this.checkBox10 = new System.Windows.Forms.CheckBox();
		this.checkBox11 = new System.Windows.Forms.CheckBox();
		this.checkBox12 = new System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this.checkBox1.AutoSize = true;
		this.checkBox1.Location = new System.Drawing.Point(12, 12);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(84, 17);
		this.checkBox1.TabIndex = 0;
		this.checkBox1.Tag = "1";
		this.checkBox1.Text = "Blademaster";
		this.checkBox1.UseVisualStyleBackColor = true;
		this.checkBox1.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox2.AutoSize = true;
		this.checkBox2.Location = new System.Drawing.Point(12, 35);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(59, 17);
		this.checkBox2.TabIndex = 1;
		this.checkBox2.Tag = "2";
		this.checkBox2.Text = "Wizard";
		this.checkBox2.UseVisualStyleBackColor = true;
		this.checkBox2.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox3.AutoSize = true;
		this.checkBox3.Location = new System.Drawing.Point(12, 58);
		this.checkBox3.Name = "checkBox3";
		this.checkBox3.Size = new System.Drawing.Size(63, 17);
		this.checkBox3.TabIndex = 2;
		this.checkBox3.Tag = "4";
		this.checkBox3.Text = "Psychic";
		this.checkBox3.UseVisualStyleBackColor = true;
		this.checkBox3.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox4.AutoSize = true;
		this.checkBox4.Location = new System.Drawing.Point(12, 81);
		this.checkBox4.Name = "checkBox4";
		this.checkBox4.Size = new System.Drawing.Size(86, 17);
		this.checkBox4.TabIndex = 3;
		this.checkBox4.Tag = "8";
		this.checkBox4.Text = "Venomancer";
		this.checkBox4.UseVisualStyleBackColor = true;
		this.checkBox4.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox5.AutoSize = true;
		this.checkBox5.Location = new System.Drawing.Point(12, 104);
		this.checkBox5.Name = "checkBox5";
		this.checkBox5.Size = new System.Drawing.Size(71, 17);
		this.checkBox5.TabIndex = 4;
		this.checkBox5.Tag = "16";
		this.checkBox5.Text = "Barbarian";
		this.checkBox5.UseVisualStyleBackColor = true;
		this.checkBox5.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox6.AutoSize = true;
		this.checkBox6.Location = new System.Drawing.Point(12, 127);
		this.checkBox6.Name = "checkBox6";
		this.checkBox6.Size = new System.Drawing.Size(67, 17);
		this.checkBox6.TabIndex = 5;
		this.checkBox6.Tag = "32";
		this.checkBox6.Text = "Assassin";
		this.checkBox6.UseVisualStyleBackColor = true;
		this.checkBox6.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox7.AutoSize = true;
		this.checkBox7.Location = new System.Drawing.Point(12, 150);
		this.checkBox7.Name = "checkBox7";
		this.checkBox7.Size = new System.Drawing.Size(57, 17);
		this.checkBox7.TabIndex = 6;
		this.checkBox7.Tag = "64";
		this.checkBox7.Text = "Archer";
		this.checkBox7.UseVisualStyleBackColor = true;
		this.checkBox7.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox8.AutoSize = true;
		this.checkBox8.Location = new System.Drawing.Point(12, 173);
		this.checkBox8.Name = "checkBox8";
		this.checkBox8.Size = new System.Drawing.Size(52, 17);
		this.checkBox8.TabIndex = 7;
		this.checkBox8.Tag = "128";
		this.checkBox8.Text = "Cleric";
		this.checkBox8.UseVisualStyleBackColor = true;
		this.checkBox8.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox9.AutoSize = true;
		this.checkBox9.Location = new System.Drawing.Point(12, 196);
		this.checkBox9.Name = "checkBox9";
		this.checkBox9.Size = new System.Drawing.Size(60, 17);
		this.checkBox9.TabIndex = 8;
		this.checkBox9.Tag = "256";
		this.checkBox9.Text = "Seeker";
		this.checkBox9.UseVisualStyleBackColor = true;
		this.checkBox9.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox10.AutoSize = true;
		this.checkBox10.Location = new System.Drawing.Point(12, 219);
		this.checkBox10.Name = "checkBox10";
		this.checkBox10.Size = new System.Drawing.Size(56, 17);
		this.checkBox10.TabIndex = 9;
		this.checkBox10.Tag = "512";
		this.checkBox10.Text = "Mystic";
		this.checkBox10.UseVisualStyleBackColor = true;
		this.checkBox10.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox11.AutoSize = true;
		this.checkBox11.Location = new System.Drawing.Point(12, 242);
		this.checkBox11.Name = "checkBox11";
		this.checkBox11.Size = new System.Drawing.Size(77, 17);
		this.checkBox11.TabIndex = 10;
		this.checkBox11.Tag = "1024";
		this.checkBox11.Text = "Duskblade";
		this.checkBox11.UseVisualStyleBackColor = true;
		this.checkBox11.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		this.checkBox12.AutoSize = true;
		this.checkBox12.Location = new System.Drawing.Point(12, 265);
		this.checkBox12.Name = "checkBox12";
		this.checkBox12.Size = new System.Drawing.Size(85, 17);
		this.checkBox12.TabIndex = 11;
		this.checkBox12.Tag = "2048";
		this.checkBox12.Text = "Stormbringer";
		this.checkBox12.UseVisualStyleBackColor = true;
		this.checkBox12.CheckedChanged += new System.EventHandler(Cb_CheckedChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(166, 296);
		base.Controls.Add(this.checkBox12);
		base.Controls.Add(this.checkBox11);
		base.Controls.Add(this.checkBox10);
		base.Controls.Add(this.checkBox9);
		base.Controls.Add(this.checkBox8);
		base.Controls.Add(this.checkBox7);
		base.Controls.Add(this.checkBox6);
		base.Controls.Add(this.checkBox5);
		base.Controls.Add(this.checkBox4);
		base.Controls.Add(this.checkBox3);
		base.Controls.Add(this.checkBox2);
		base.Controls.Add(this.checkBox1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ClassMaskGenerator";
		this.Text = "Class Mask";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
