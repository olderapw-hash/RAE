using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class SaveAsWindow : Form
{
	private IContainer components = null;

	private Label label_SaveVersion;

	private Button button_Ok;

	private Button button_Cancel;

	public ComboBox comboBox_SaveVersion;

	public CheckBox checkBox_MakeBackup;

	public SaveAsWindow(int version)
	{
		InitializeComponent();
		for (int i = 0; i < GlobalData.Versions.Count - 1; i++)
		{
			comboBox_SaveVersion.Items.Add((int)GlobalData.Versions[i]);
		}
		comboBox_SaveVersion.Text = version.ToString();
		SetLocalization();
	}

	private void comboBox_SaveVersion_DrawItem(object sender, DrawItemEventArgs e)
	{
		if (e.Index >= 0)
		{
			SolidBrush solidBrush = new SolidBrush(Color.FromArgb(0, 0, 0));
			solidBrush = new SolidBrush(Extensions.GetVersionColor((int)GlobalData.Versions[e.Index]));
			e.DrawBackground();
			e.Graphics.DrawString(GlobalData.Versions[e.Index].ToString(), e.Font, solidBrush, new RectangleF(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height));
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
		Text = GlobalProgramData.TX(6044);
		label_SaveVersion.Text = GlobalProgramData.TX(6045, appendsymbols: true);
		checkBox_MakeBackup.Text = GlobalProgramData.TX(6046);
		button_Ok.Text = GlobalProgramData.TX(6001);
		button_Cancel.Text = GlobalProgramData.TX(6002);
	}

	private void SaveAsWindow_Shown(object sender, EventArgs e)
	{
		label_SaveVersion.Focus();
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
		this.label_SaveVersion = new System.Windows.Forms.Label();
		this.comboBox_SaveVersion = new System.Windows.Forms.ComboBox();
		this.checkBox_MakeBackup = new System.Windows.Forms.CheckBox();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label_SaveVersion.AutoSize = true;
		this.label_SaveVersion.Location = new System.Drawing.Point(9, 16);
		this.label_SaveVersion.Name = "label_SaveVersion";
		this.label_SaveVersion.Size = new System.Drawing.Size(73, 13);
		this.label_SaveVersion.TabIndex = 0;
		this.label_SaveVersion.Text = "Save Version:";
		this.comboBox_SaveVersion.BackColor = System.Drawing.SystemColors.Window;
		this.comboBox_SaveVersion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
		this.comboBox_SaveVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_SaveVersion.FormattingEnabled = true;
		this.comboBox_SaveVersion.Location = new System.Drawing.Point(101, 12);
		this.comboBox_SaveVersion.Name = "comboBox_SaveVersion";
		this.comboBox_SaveVersion.Size = new System.Drawing.Size(73, 21);
		this.comboBox_SaveVersion.TabIndex = 1;
		this.comboBox_SaveVersion.DrawItem += new System.Windows.Forms.DrawItemEventHandler(comboBox_SaveVersion_DrawItem);
		this.checkBox_MakeBackup.AutoSize = true;
		this.checkBox_MakeBackup.Location = new System.Drawing.Point(12, 41);
		this.checkBox_MakeBackup.Name = "checkBox_MakeBackup";
		this.checkBox_MakeBackup.Size = new System.Drawing.Size(93, 17);
		this.checkBox_MakeBackup.TabIndex = 2;
		this.checkBox_MakeBackup.Text = "Make Backup";
		this.checkBox_MakeBackup.UseVisualStyleBackColor = true;
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Ok.Location = new System.Drawing.Point(11, 64);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(75, 23);
		this.button_Ok.TabIndex = 3;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button_Cancel.Location = new System.Drawing.Point(100, 64);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(75, 23);
		this.button_Cancel.TabIndex = 4;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(186, 98);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.checkBox_MakeBackup);
		base.Controls.Add(this.comboBox_SaveVersion);
		base.Controls.Add(this.label_SaveVersion);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(202, 137);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(202, 137);
		base.Name = "SaveAsWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SaveAsWindow";
		base.Shown += new System.EventHandler(SaveAsWindow_Shown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
