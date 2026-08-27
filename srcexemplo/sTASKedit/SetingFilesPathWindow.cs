using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using RAE.Properties;

namespace sTASKedit;

public class SetingFilesPathWindow : Form
{
	public string[] FilePaths = new string[7];

	private IContainer components = null;

	private Label label1;

	private TextBox textBox_ElementsPath;

	private Label label2;

	private TextBox textBox_TasksPath;

	private Label label3;

	private TextBox textBox_ConfigsPath;

	private Button button_Ok;

	private Button button_Cancel;

	private Button button_SetElementsPath;

	private Button button_SetTasksPath;

	private Button button_SetConfigsPath;

	private Label label4;

	private TextBox textBox_WorldTargetsPath;

	private Button button_SetWorldTargetsPath;

	private Label label5;

	private TextBox textBox_ElementPath;

	private Button button_SetElementPath;

	private Label label6;

	private TextBox textBox_SurfacesPath;

	private Button button_SetSurfacesPath;

	private Label label7;

	private TextBox textBox_InterfacesPath;

	private Button button_SetInterfacesPath;

	public SetingFilesPathWindow()
	{
		InitializeComponent();
		SetLocalization();
		textBox_ElementPath.Text = Settings.Fields.FilesPath.ElementPath;
		textBox_ElementsPath.Text = Settings.Fields.FilesPath.ElementsPath;
		textBox_TasksPath.Text = Settings.Fields.FilesPath.TasksPath;
		textBox_ConfigsPath.Text = Settings.Fields.FilesPath.ConfigsPath;
		textBox_InterfacesPath.Text = Settings.Fields.FilesPath.InterfacesPath;
		textBox_SurfacesPath.Text = Settings.Fields.FilesPath.SurfacesPath;
		textBox_WorldTargetsPath.Text = Settings.Fields.FilesPath.WorldTargetsPath;
	}

	private void button_SetElementPath_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = GlobalProgramData.TX(6133);
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK && Directory.Exists(folderBrowserDialog.SelectedPath))
		{
			textBox_ElementPath.Text = folderBrowserDialog.SelectedPath;
			textBox_ElementsPath.Text = folderBrowserDialog.SelectedPath + "\\data\\elements.data";
			textBox_TasksPath.Text = folderBrowserDialog.SelectedPath + "\\data\\tasks.data";
			textBox_ConfigsPath.Text = folderBrowserDialog.SelectedPath + "\\configs.pck";
			textBox_InterfacesPath.Text = folderBrowserDialog.SelectedPath + "\\interfacess.pck";
			textBox_SurfacesPath.Text = folderBrowserDialog.SelectedPath + "\\surfaces.pck";
			textBox_WorldTargetsPath.Text = folderBrowserDialog.SelectedPath + "\\world_targets.txt";
		}
	}

	private void SetFilePath(TextBox targetTextBox, string filter)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = filter
		};
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			targetTextBox.Text = openFileDialog.FileName;
		}
	}

	private void button_SetElementsPath_Click(object sender, EventArgs e)
	{
		SetFilePath(textBox_ElementsPath, "Elements File|elements.data|Data Files|*.data|Todos Arquivos|*.*");
	}

	private void button_SetTasksPath_Click(object sender, EventArgs e)
	{
		SetFilePath(textBox_TasksPath, "Tasks File|tasks.data|Data Files|*.data|Todos Arquivos|*.*");
	}

	private void button_SetConfigsPath_Click(object sender, EventArgs e)
	{
		SetFilePath(textBox_ConfigsPath, "Configs Package File|configs.pck|Package Files|*.pck|Todos Arquivos|*.*");
	}

	private void button_SetInterfacesPath_Click(object sender, EventArgs e)
	{
		SetFilePath(textBox_InterfacesPath, "Interfaces Package File|interfaces.pck|Package Files|*.pck|Todos Arquivos|*.*");
	}

	private void button_SetSurfacesPath_Click(object sender, EventArgs e)
	{
		SetFilePath(textBox_SurfacesPath, "Surfaces Package File|surfaces.pck|Package Files|*.pck|Todos Arquivos|*.*");
	}

	private void button_SetWorldTargetsPath_Click(object sender, EventArgs e)
	{
		SetFilePath(textBox_WorldTargetsPath, "World Targets File|world_targets.txt|Todos Arquivos|*.*");
	}

	private void button_Ok_Click(object sender, EventArgs e)
	{
		FilePaths[0] = textBox_ElementPath.Text;
		FilePaths[1] = textBox_ElementsPath.Text;
		FilePaths[2] = textBox_TasksPath.Text;
		FilePaths[3] = textBox_ConfigsPath.Text;
		FilePaths[4] = textBox_InterfacesPath.Text;
		FilePaths[5] = textBox_SurfacesPath.Text;
		FilePaths[6] = textBox_WorldTargetsPath.Text;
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
		Text = GlobalProgramData.TX(6130);
		label5.Text = GlobalProgramData.TX(6132, appendsymbols: true);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(sTASKedit.SetingFilesPathWindow));
		this.label1 = new System.Windows.Forms.Label();
		this.textBox_ElementsPath = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.textBox_TasksPath = new System.Windows.Forms.TextBox();
		this.label3 = new System.Windows.Forms.Label();
		this.textBox_ConfigsPath = new System.Windows.Forms.TextBox();
		this.button_Ok = new System.Windows.Forms.Button();
		this.button_Cancel = new System.Windows.Forms.Button();
		this.button_SetElementsPath = new System.Windows.Forms.Button();
		this.button_SetTasksPath = new System.Windows.Forms.Button();
		this.button_SetConfigsPath = new System.Windows.Forms.Button();
		this.label4 = new System.Windows.Forms.Label();
		this.textBox_WorldTargetsPath = new System.Windows.Forms.TextBox();
		this.button_SetWorldTargetsPath = new System.Windows.Forms.Button();
		this.label5 = new System.Windows.Forms.Label();
		this.textBox_ElementPath = new System.Windows.Forms.TextBox();
		this.button_SetElementPath = new System.Windows.Forms.Button();
		this.label6 = new System.Windows.Forms.Label();
		this.textBox_SurfacesPath = new System.Windows.Forms.TextBox();
		this.button_SetSurfacesPath = new System.Windows.Forms.Button();
		this.label7 = new System.Windows.Forms.Label();
		this.textBox_InterfacesPath = new System.Windows.Forms.TextBox();
		this.button_SetInterfacesPath = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new System.Drawing.Point(9, 42);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(76, 13);
		this.label1.TabIndex = 4;
		this.label1.Text = "elements.data:";
		this.textBox_ElementsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_ElementsPath.Location = new System.Drawing.Point(102, 38);
		this.textBox_ElementsPath.Name = "textBox_ElementsPath";
		this.textBox_ElementsPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_ElementsPath.TabIndex = 5;
		this.label2.AutoSize = true;
		this.label2.Location = new System.Drawing.Point(9, 68);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(59, 13);
		this.label2.TabIndex = 7;
		this.label2.Text = "tasks.data:";
		this.textBox_TasksPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_TasksPath.Location = new System.Drawing.Point(102, 64);
		this.textBox_TasksPath.Name = "textBox_TasksPath";
		this.textBox_TasksPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_TasksPath.TabIndex = 8;
		this.label3.AutoSize = true;
		this.label3.Location = new System.Drawing.Point(9, 94);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(65, 13);
		this.label3.TabIndex = 10;
		this.label3.Text = "configs.pck:";
		this.textBox_ConfigsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_ConfigsPath.Location = new System.Drawing.Point(102, 90);
		this.textBox_ConfigsPath.Name = "textBox_ConfigsPath";
		this.textBox_ConfigsPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_ConfigsPath.TabIndex = 11;
		this.button_Ok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.button_Ok.Location = new System.Drawing.Point(185, 196);
		this.button_Ok.Name = "button_Ok";
		this.button_Ok.Size = new System.Drawing.Size(100, 23);
		this.button_Ok.TabIndex = 22;
		this.button_Ok.Text = "Ok";
		this.button_Ok.UseVisualStyleBackColor = true;
		this.button_Ok.Click += new System.EventHandler(button_Ok_Click);
		this.button_Cancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.button_Cancel.Location = new System.Drawing.Point(299, 196);
		this.button_Cancel.Name = "button_Cancel";
		this.button_Cancel.Size = new System.Drawing.Size(100, 23);
		this.button_Cancel.TabIndex = 0;
		this.button_Cancel.Text = "Cancel";
		this.button_Cancel.UseVisualStyleBackColor = true;
		this.button_Cancel.Click += new System.EventHandler(button_Cancel_Click);
		this.button_SetElementsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button_SetElementsPath.Image = RAE.Properties.Resources.folder;
		this.button_SetElementsPath.Location = new System.Drawing.Point(549, 37);
		this.button_SetElementsPath.Name = "button_SetElementsPath";
		this.button_SetElementsPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetElementsPath.TabIndex = 6;
		this.button_SetElementsPath.UseVisualStyleBackColor = true;
		this.button_SetElementsPath.Click += new System.EventHandler(button_SetElementsPath_Click);
		this.button_SetTasksPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button_SetTasksPath.Image = (System.Drawing.Image)resources.GetObject("button_SetTasksPath.Image");
		this.button_SetTasksPath.Location = new System.Drawing.Point(549, 63);
		this.button_SetTasksPath.Name = "button_SetTasksPath";
		this.button_SetTasksPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetTasksPath.TabIndex = 9;
		this.button_SetTasksPath.UseVisualStyleBackColor = true;
		this.button_SetTasksPath.Click += new System.EventHandler(button_SetTasksPath_Click);
		this.button_SetConfigsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button_SetConfigsPath.Image = (System.Drawing.Image)resources.GetObject("button_SetConfigsPath.Image");
		this.button_SetConfigsPath.Location = new System.Drawing.Point(549, 89);
		this.button_SetConfigsPath.Name = "button_SetConfigsPath";
		this.button_SetConfigsPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetConfigsPath.TabIndex = 12;
		this.button_SetConfigsPath.UseVisualStyleBackColor = true;
		this.button_SetConfigsPath.Click += new System.EventHandler(button_SetConfigsPath_Click);
		this.label4.AutoSize = true;
		this.label4.Location = new System.Drawing.Point(9, 172);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(87, 13);
		this.label4.TabIndex = 19;
		this.label4.Text = "world_targets.txt:";
		this.textBox_WorldTargetsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_WorldTargetsPath.Location = new System.Drawing.Point(102, 168);
		this.textBox_WorldTargetsPath.Name = "textBox_WorldTargetsPath";
		this.textBox_WorldTargetsPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_WorldTargetsPath.TabIndex = 20;
		this.button_SetWorldTargetsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button_SetWorldTargetsPath.Image = (System.Drawing.Image)resources.GetObject("button_SetWorldTargetsPath.Image");
		this.button_SetWorldTargetsPath.Location = new System.Drawing.Point(549, 167);
		this.button_SetWorldTargetsPath.Name = "button_SetWorldTargetsPath";
		this.button_SetWorldTargetsPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetWorldTargetsPath.TabIndex = 21;
		this.button_SetWorldTargetsPath.UseVisualStyleBackColor = true;
		this.button_SetWorldTargetsPath.Click += new System.EventHandler(button_SetWorldTargetsPath_Click);
		this.label5.AutoSize = true;
		this.label5.Location = new System.Drawing.Point(9, 16);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(36, 13);
		this.label5.TabIndex = 1;
		this.label5.Text = "Client:";
		this.textBox_ElementPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_ElementPath.Location = new System.Drawing.Point(102, 12);
		this.textBox_ElementPath.Name = "textBox_ElementPath";
		this.textBox_ElementPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_ElementPath.TabIndex = 2;
		this.button_SetElementPath.Image = RAE.Properties.Resources.folder;
		this.button_SetElementPath.Location = new System.Drawing.Point(549, 11);
		this.button_SetElementPath.Name = "button_SetElementPath";
		this.button_SetElementPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetElementPath.TabIndex = 3;
		this.button_SetElementPath.UseVisualStyleBackColor = true;
		this.button_SetElementPath.Click += new System.EventHandler(button_SetElementPath_Click);
		this.label6.AutoSize = true;
		this.label6.Location = new System.Drawing.Point(9, 146);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(71, 13);
		this.label6.TabIndex = 16;
		this.label6.Text = "surfaces.pck:";
		this.textBox_SurfacesPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_SurfacesPath.Location = new System.Drawing.Point(102, 142);
		this.textBox_SurfacesPath.Name = "textBox_SurfacesPath";
		this.textBox_SurfacesPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_SurfacesPath.TabIndex = 17;
		this.button_SetSurfacesPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button_SetSurfacesPath.Image = RAE.Properties.Resources.folder;
		this.button_SetSurfacesPath.Location = new System.Drawing.Point(549, 141);
		this.button_SetSurfacesPath.Name = "button_SetSurfacesPath";
		this.button_SetSurfacesPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetSurfacesPath.TabIndex = 18;
		this.button_SetSurfacesPath.UseVisualStyleBackColor = true;
		this.button_SetSurfacesPath.Click += new System.EventHandler(button_SetSurfacesPath_Click);
		this.label7.AutoSize = true;
		this.label7.Location = new System.Drawing.Point(9, 120);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(77, 13);
		this.label7.TabIndex = 13;
		this.label7.Text = "interfaces.pck:";
		this.textBox_InterfacesPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.textBox_InterfacesPath.Location = new System.Drawing.Point(102, 116);
		this.textBox_InterfacesPath.Name = "textBox_InterfacesPath";
		this.textBox_InterfacesPath.Size = new System.Drawing.Size(442, 20);
		this.textBox_InterfacesPath.TabIndex = 14;
		this.button_SetInterfacesPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.button_SetInterfacesPath.Image = (System.Drawing.Image)resources.GetObject("button_SetInterfacesPath.Image");
		this.button_SetInterfacesPath.Location = new System.Drawing.Point(549, 115);
		this.button_SetInterfacesPath.Name = "button_SetInterfacesPath";
		this.button_SetInterfacesPath.Size = new System.Drawing.Size(24, 22);
		this.button_SetInterfacesPath.TabIndex = 15;
		this.button_SetInterfacesPath.UseVisualStyleBackColor = true;
		this.button_SetInterfacesPath.Click += new System.EventHandler(button_SetInterfacesPath_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.SystemColors.Window;
		base.ClientSize = new System.Drawing.Size(584, 230);
		base.Controls.Add(this.button_SetInterfacesPath);
		base.Controls.Add(this.textBox_InterfacesPath);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.button_SetSurfacesPath);
		base.Controls.Add(this.textBox_SurfacesPath);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.button_SetElementPath);
		base.Controls.Add(this.textBox_ElementPath);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.button_SetWorldTargetsPath);
		base.Controls.Add(this.textBox_WorldTargetsPath);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.button_SetConfigsPath);
		base.Controls.Add(this.button_SetTasksPath);
		base.Controls.Add(this.button_SetElementsPath);
		base.Controls.Add(this.button_Cancel);
		base.Controls.Add(this.button_Ok);
		base.Controls.Add(this.textBox_ConfigsPath);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.textBox_TasksPath);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.textBox_ElementsPath);
		base.Controls.Add(this.label1);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(600, 269);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(600, 269);
		base.Name = "SetingFilesPathWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SetingFilesPathWindow";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
