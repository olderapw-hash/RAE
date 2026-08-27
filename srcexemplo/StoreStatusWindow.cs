using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class StoreStatusWindow : Form
{
	private CommonStorage CStorage;

	protected bool lockCheckBox;

	private NumericUpDown numericUpDown_status;

	public Label label1;

	private Button cmdok;

	private Label label2;

	private CheckBox checkBoxStoreNormal;

	private CheckBox checkBoxStoreNew;

	private CheckBox checkBoxStoreRecommended;

	private CheckBox checkBoxStoreHighlight;

	private CheckBox checkBoxStoreClassic;

	private CheckBox checkBoxStoreReturn;

	private CheckBox checkBoxPercent80_4096;

	private CheckBox checkBoxPercent80_2048;

	private CheckBox checkBoxPercent80_1024;

	private CheckBox checkBoxPercent60;

	private CheckBox checkBoxPercent50;

	private CheckBox checkBoxPercent40;

	private CheckBox checkBoxPercent30;

	private CheckBox checkBoxPercent20;

	private CheckBox checkBoxPercent10;

	private CheckBox checkBoxVip1;

	private CheckBox checkBoxVip2;

	private CheckBox checkBoxVip3;

	private CheckBox checkBoxVip4;

	private CheckBox checkBoxVip5;

	private CheckBox checkBoxVip6;

	private Button cmdUncheckAll;

	private ToolTip toolTip;

	private Button cmdCheckAll;

	private Button cmdcancel;

	private GroupBox groupBoxStoreType;

	private GroupBox groupBoxPercentage;

	private GroupBox groupBoxVIP;

	private IContainer components;

	public StoreStatusWindow(string status, CommonStorage ref_CStorage)
	{
		try
		{
			CStorage = ref_CStorage;
			InitializeComponent();
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			numericUpDown_status.Text = status;
			GC.KeepAlive(this);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void method_0()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		this.numericUpDown_status = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.cmdUncheckAll = new System.Windows.Forms.Button();
		this.cmdCheckAll = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdcancel = new System.Windows.Forms.Button();
		this.groupBoxStoreType = new System.Windows.Forms.GroupBox();
		this.checkBoxStoreNormal = new System.Windows.Forms.CheckBox();
		this.checkBoxStoreNew = new System.Windows.Forms.CheckBox();
		this.checkBoxStoreRecommended = new System.Windows.Forms.CheckBox();
		this.checkBoxStoreHighlight = new System.Windows.Forms.CheckBox();
		this.checkBoxStoreClassic = new System.Windows.Forms.CheckBox();
		this.checkBoxStoreReturn = new System.Windows.Forms.CheckBox();
		this.groupBoxPercentage = new System.Windows.Forms.GroupBox();
		this.checkBoxPercent80_4096 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent80_2048 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent80_1024 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent60 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent50 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent40 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent30 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent20 = new System.Windows.Forms.CheckBox();
		this.checkBoxPercent10 = new System.Windows.Forms.CheckBox();
		this.groupBoxVIP = new System.Windows.Forms.GroupBox();
		this.checkBoxVip1 = new System.Windows.Forms.CheckBox();
		this.checkBoxVip2 = new System.Windows.Forms.CheckBox();
		this.checkBoxVip3 = new System.Windows.Forms.CheckBox();
		this.checkBoxVip4 = new System.Windows.Forms.CheckBox();
		this.checkBoxVip5 = new System.Windows.Forms.CheckBox();
		this.checkBoxVip6 = new System.Windows.Forms.CheckBox();
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_status).BeginInit();
		this.groupBoxStoreType.SuspendLayout();
		this.groupBoxPercentage.SuspendLayout();
		this.groupBoxVIP.SuspendLayout();
		base.SuspendLayout();
		this.numericUpDown_status.BackColor = System.Drawing.Color.White;
		this.numericUpDown_status.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.numericUpDown_status.ForeColor = System.Drawing.Color.Black;
		this.numericUpDown_status.Location = new System.Drawing.Point(75, 360);
		this.numericUpDown_status.Margin = new System.Windows.Forms.Padding(4);
		this.numericUpDown_status.Maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.numericUpDown_status.Name = "numericUpDown_status";
		this.numericUpDown_status.Size = new System.Drawing.Size(190, 25);
		this.numericUpDown_status.TabIndex = 10;
		this.numericUpDown_status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.numericUpDown_status.ValueChanged += new System.EventHandler(change_Dec);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdok.Location = new System.Drawing.Point(12, 390);
		this.cmdok.Name = "cmdok";
		this.cmdok.Size = new System.Drawing.Size(195, 33);
		this.cmdok.TabIndex = 11;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "OK [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.label2.Location = new System.Drawing.Point(10, 360);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(66, 25);
		this.label2.TabIndex = 12;
		this.label2.Text = "Status:";
		this.cmdUncheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdUncheckAll.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		this.cmdUncheckAll.Location = new System.Drawing.Point(272, 359);
		this.cmdUncheckAll.Name = "cmdUncheckAll";
		this.cmdUncheckAll.Size = new System.Drawing.Size(55, 22);
		this.cmdUncheckAll.TabIndex = 29;
		this.cmdUncheckAll.Text = "none";
		this.toolTip.SetToolTip(this.cmdUncheckAll, "Desmarcar todos...");
		this.cmdUncheckAll.UseVisualStyleBackColor = true;
		this.cmdUncheckAll.Click += new System.EventHandler(cmdUncheckAll_Click);
		this.cmdCheckAll.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCheckAll.ForeColor = System.Drawing.Color.Blue;
		this.cmdCheckAll.Location = new System.Drawing.Point(333, 359);
		this.cmdCheckAll.Name = "cmdCheckAll";
		this.cmdCheckAll.Size = new System.Drawing.Size(55, 22);
		this.cmdCheckAll.TabIndex = 30;
		this.cmdCheckAll.Text = "all";
		this.toolTip.SetToolTip(this.cmdCheckAll, "Selecionar todos...");
		this.cmdCheckAll.UseVisualStyleBackColor = true;
		this.cmdCheckAll.Click += new System.EventHandler(cmdCheckAll_Click);
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdcancel.Location = new System.Drawing.Point(213, 390);
		this.cmdcancel.Name = "cmdcancel";
		this.cmdcancel.Size = new System.Drawing.Size(183, 33);
		this.cmdcancel.TabIndex = 31;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.groupBoxStoreType.Controls.Add(this.checkBoxStoreNormal);
		this.groupBoxStoreType.Controls.Add(this.checkBoxStoreNew);
		this.groupBoxStoreType.Controls.Add(this.checkBoxStoreRecommended);
		this.groupBoxStoreType.Controls.Add(this.checkBoxStoreHighlight);
		this.groupBoxStoreType.Controls.Add(this.checkBoxStoreClassic);
		this.groupBoxStoreType.Controls.Add(this.checkBoxStoreReturn);
		this.groupBoxStoreType.Location = new System.Drawing.Point(12, 12);
		this.groupBoxStoreType.Name = "groupBoxStoreType";
		this.groupBoxStoreType.Size = new System.Drawing.Size(253, 206);
		this.groupBoxStoreType.TabIndex = 0;
		this.groupBoxStoreType.TabStop = false;
		this.groupBoxStoreType.Text = "Tipo de Loja";
		this.checkBoxStoreNormal.AutoSize = true;
		this.checkBoxStoreNormal.Location = new System.Drawing.Point(15, 20);
		this.checkBoxStoreNormal.Name = "checkBoxStoreNormal";
		this.checkBoxStoreNormal.Size = new System.Drawing.Size(149, 27);
		this.checkBoxStoreNormal.TabIndex = 0;
		this.checkBoxStoreNormal.Text = "Loja Normal (0)";
		this.checkBoxStoreNormal.UseVisualStyleBackColor = true;
		this.checkBoxStoreNormal.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxStoreNew.AutoSize = true;
		this.checkBoxStoreNew.Location = new System.Drawing.Point(15, 45);
		this.checkBoxStoreNew.Name = "checkBoxStoreNew";
		this.checkBoxStoreNew.Size = new System.Drawing.Size(133, 27);
		this.checkBoxStoreNew.TabIndex = 1;
		this.checkBoxStoreNew.Text = "Loja Novo (1)";
		this.checkBoxStoreNew.UseVisualStyleBackColor = true;
		this.checkBoxStoreNew.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxStoreRecommended.AutoSize = true;
		this.checkBoxStoreRecommended.Location = new System.Drawing.Point(15, 70);
		this.checkBoxStoreRecommended.Name = "checkBoxStoreRecommended";
		this.checkBoxStoreRecommended.Size = new System.Drawing.Size(202, 27);
		this.checkBoxStoreRecommended.TabIndex = 2;
		this.checkBoxStoreRecommended.Text = "Loja Recomendado (2)";
		this.checkBoxStoreRecommended.UseVisualStyleBackColor = true;
		this.checkBoxStoreRecommended.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxStoreHighlight.AutoSize = true;
		this.checkBoxStoreHighlight.Location = new System.Drawing.Point(15, 95);
		this.checkBoxStoreHighlight.Name = "checkBoxStoreHighlight";
		this.checkBoxStoreHighlight.Size = new System.Drawing.Size(237, 27);
		this.checkBoxStoreHighlight.TabIndex = 3;
		this.checkBoxStoreHighlight.Text = "Loja Destaque - Roupas (3)";
		this.checkBoxStoreHighlight.UseVisualStyleBackColor = true;
		this.checkBoxStoreHighlight.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxStoreClassic.AutoSize = true;
		this.checkBoxStoreClassic.Location = new System.Drawing.Point(15, 120);
		this.checkBoxStoreClassic.Name = "checkBoxStoreClassic";
		this.checkBoxStoreClassic.Size = new System.Drawing.Size(224, 27);
		this.checkBoxStoreClassic.TabIndex = 4;
		this.checkBoxStoreClassic.Text = "Loja Clássica - Roupas (9)";
		this.checkBoxStoreClassic.UseVisualStyleBackColor = true;
		this.checkBoxStoreClassic.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxStoreReturn.AutoSize = true;
		this.checkBoxStoreReturn.Location = new System.Drawing.Point(15, 145);
		this.checkBoxStoreReturn.Name = "checkBoxStoreReturn";
		this.checkBoxStoreReturn.Size = new System.Drawing.Size(235, 27);
		this.checkBoxStoreReturn.TabIndex = 5;
		this.checkBoxStoreReturn.Text = "Loja Retorno - Roupas (15)";
		this.checkBoxStoreReturn.UseVisualStyleBackColor = true;
		this.checkBoxStoreReturn.CheckedChanged += new System.EventHandler(change_Bin);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent80_4096);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent80_2048);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent80_1024);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent60);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent50);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent40);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent30);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent20);
		this.groupBoxPercentage.Controls.Add(this.checkBoxPercent10);
		this.groupBoxPercentage.Location = new System.Drawing.Point(268, 12);
		this.groupBoxPercentage.Name = "groupBoxPercentage";
		this.groupBoxPercentage.Size = new System.Drawing.Size(162, 266);
		this.groupBoxPercentage.TabIndex = 1;
		this.groupBoxPercentage.TabStop = false;
		this.groupBoxPercentage.Text = "Porcentagem";
		this.checkBoxPercent80_4096.AutoSize = true;
		this.checkBoxPercent80_4096.Location = new System.Drawing.Point(15, 20);
		this.checkBoxPercent80_4096.Name = "checkBoxPercent80_4096";
		this.checkBoxPercent80_4096.Size = new System.Drawing.Size(115, 27);
		this.checkBoxPercent80_4096.TabIndex = 0;
		this.checkBoxPercent80_4096.Text = "80% (4096)";
		this.checkBoxPercent80_4096.UseVisualStyleBackColor = true;
		this.checkBoxPercent80_4096.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent80_2048.AutoSize = true;
		this.checkBoxPercent80_2048.Location = new System.Drawing.Point(15, 45);
		this.checkBoxPercent80_2048.Name = "checkBoxPercent80_2048";
		this.checkBoxPercent80_2048.Size = new System.Drawing.Size(115, 27);
		this.checkBoxPercent80_2048.TabIndex = 1;
		this.checkBoxPercent80_2048.Text = "80% (2048)";
		this.checkBoxPercent80_2048.UseVisualStyleBackColor = true;
		this.checkBoxPercent80_2048.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent80_1024.AutoSize = true;
		this.checkBoxPercent80_1024.Location = new System.Drawing.Point(15, 70);
		this.checkBoxPercent80_1024.Name = "checkBoxPercent80_1024";
		this.checkBoxPercent80_1024.Size = new System.Drawing.Size(115, 27);
		this.checkBoxPercent80_1024.TabIndex = 2;
		this.checkBoxPercent80_1024.Text = "80% (1024)";
		this.checkBoxPercent80_1024.UseVisualStyleBackColor = true;
		this.checkBoxPercent80_1024.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent60.AutoSize = true;
		this.checkBoxPercent60.Location = new System.Drawing.Point(15, 95);
		this.checkBoxPercent60.Name = "checkBoxPercent60";
		this.checkBoxPercent60.Size = new System.Drawing.Size(106, 27);
		this.checkBoxPercent60.TabIndex = 3;
		this.checkBoxPercent60.Text = "60% (512)";
		this.checkBoxPercent60.UseVisualStyleBackColor = true;
		this.checkBoxPercent60.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent50.AutoSize = true;
		this.checkBoxPercent50.Location = new System.Drawing.Point(15, 120);
		this.checkBoxPercent50.Name = "checkBoxPercent50";
		this.checkBoxPercent50.Size = new System.Drawing.Size(106, 27);
		this.checkBoxPercent50.TabIndex = 4;
		this.checkBoxPercent50.Text = "50% (256)";
		this.checkBoxPercent50.UseVisualStyleBackColor = true;
		this.checkBoxPercent50.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent40.AutoSize = true;
		this.checkBoxPercent40.Location = new System.Drawing.Point(15, 145);
		this.checkBoxPercent40.Name = "checkBoxPercent40";
		this.checkBoxPercent40.Size = new System.Drawing.Size(106, 27);
		this.checkBoxPercent40.TabIndex = 5;
		this.checkBoxPercent40.Text = "40% (128)";
		this.checkBoxPercent40.UseVisualStyleBackColor = true;
		this.checkBoxPercent40.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent30.AutoSize = true;
		this.checkBoxPercent30.Location = new System.Drawing.Point(15, 170);
		this.checkBoxPercent30.Name = "checkBoxPercent30";
		this.checkBoxPercent30.Size = new System.Drawing.Size(97, 27);
		this.checkBoxPercent30.TabIndex = 6;
		this.checkBoxPercent30.Text = "30% (64)";
		this.checkBoxPercent30.UseVisualStyleBackColor = true;
		this.checkBoxPercent30.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent20.AutoSize = true;
		this.checkBoxPercent20.Location = new System.Drawing.Point(15, 195);
		this.checkBoxPercent20.Name = "checkBoxPercent20";
		this.checkBoxPercent20.Size = new System.Drawing.Size(97, 27);
		this.checkBoxPercent20.TabIndex = 7;
		this.checkBoxPercent20.Text = "20% (32)";
		this.checkBoxPercent20.UseVisualStyleBackColor = true;
		this.checkBoxPercent20.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxPercent10.AutoSize = true;
		this.checkBoxPercent10.Location = new System.Drawing.Point(15, 220);
		this.checkBoxPercent10.Name = "checkBoxPercent10";
		this.checkBoxPercent10.Size = new System.Drawing.Size(97, 27);
		this.checkBoxPercent10.TabIndex = 8;
		this.checkBoxPercent10.Text = "10% (16)";
		this.checkBoxPercent10.UseVisualStyleBackColor = true;
		this.checkBoxPercent10.CheckedChanged += new System.EventHandler(change_Bin);
		this.groupBoxVIP.Controls.Add(this.checkBoxVip1);
		this.groupBoxVIP.Controls.Add(this.checkBoxVip2);
		this.groupBoxVIP.Controls.Add(this.checkBoxVip3);
		this.groupBoxVIP.Controls.Add(this.checkBoxVip4);
		this.groupBoxVIP.Controls.Add(this.checkBoxVip5);
		this.groupBoxVIP.Controls.Add(this.checkBoxVip6);
		this.groupBoxVIP.Location = new System.Drawing.Point(450, 12);
		this.groupBoxVIP.Name = "groupBoxVIP";
		this.groupBoxVIP.Size = new System.Drawing.Size(150, 180);
		this.groupBoxVIP.TabIndex = 2;
		this.groupBoxVIP.TabStop = false;
		this.groupBoxVIP.Text = "VIP";
		this.checkBoxVip1.AutoSize = true;
		this.checkBoxVip1.Location = new System.Drawing.Point(15, 20);
		this.checkBoxVip1.Name = "checkBoxVip1";
		this.checkBoxVip1.Size = new System.Drawing.Size(132, 27);
		this.checkBoxVip1.TabIndex = 0;
		this.checkBoxVip1.Text = "VIP 1 (16384)";
		this.checkBoxVip1.UseVisualStyleBackColor = true;
		this.checkBoxVip1.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxVip2.AutoSize = true;
		this.checkBoxVip2.Location = new System.Drawing.Point(15, 45);
		this.checkBoxVip2.Name = "checkBoxVip2";
		this.checkBoxVip2.Size = new System.Drawing.Size(132, 27);
		this.checkBoxVip2.TabIndex = 1;
		this.checkBoxVip2.Text = "VIP 2 (32768)";
		this.checkBoxVip2.UseVisualStyleBackColor = true;
		this.checkBoxVip2.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxVip3.AutoSize = true;
		this.checkBoxVip3.Location = new System.Drawing.Point(15, 70);
		this.checkBoxVip3.Name = "checkBoxVip3";
		this.checkBoxVip3.Size = new System.Drawing.Size(132, 27);
		this.checkBoxVip3.TabIndex = 2;
		this.checkBoxVip3.Text = "VIP 3 (65536)";
		this.checkBoxVip3.UseVisualStyleBackColor = true;
		this.checkBoxVip3.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxVip4.AutoSize = true;
		this.checkBoxVip4.Location = new System.Drawing.Point(15, 95);
		this.checkBoxVip4.Name = "checkBoxVip4";
		this.checkBoxVip4.Size = new System.Drawing.Size(141, 27);
		this.checkBoxVip4.TabIndex = 3;
		this.checkBoxVip4.Text = "VIP 4 (131072)";
		this.checkBoxVip4.UseVisualStyleBackColor = true;
		this.checkBoxVip4.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxVip5.AutoSize = true;
		this.checkBoxVip5.Location = new System.Drawing.Point(15, 120);
		this.checkBoxVip5.Name = "checkBoxVip5";
		this.checkBoxVip5.Size = new System.Drawing.Size(141, 27);
		this.checkBoxVip5.TabIndex = 4;
		this.checkBoxVip5.Text = "VIP 5 (262144)";
		this.checkBoxVip5.UseVisualStyleBackColor = true;
		this.checkBoxVip5.CheckedChanged += new System.EventHandler(change_Bin);
		this.checkBoxVip6.AutoSize = true;
		this.checkBoxVip6.Location = new System.Drawing.Point(15, 145);
		this.checkBoxVip6.Name = "checkBoxVip6";
		this.checkBoxVip6.Size = new System.Drawing.Size(141, 27);
		this.checkBoxVip6.TabIndex = 5;
		this.checkBoxVip6.Text = "VIP 6 (524288)";
		this.checkBoxVip6.UseVisualStyleBackColor = true;
		this.checkBoxVip6.CheckedChanged += new System.EventHandler(change_Bin);
		base.AcceptButton = this.cmdok;
		base.AutoScaleDimensions = new System.Drawing.SizeF(9f, 21f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.CancelButton = this.cmdcancel;
		base.ClientSize = new System.Drawing.Size(620, 435);
		base.Controls.Add(this.cmdcancel);
		base.Controls.Add(this.cmdCheckAll);
		base.Controls.Add(this.cmdUncheckAll);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.cmdok);
		base.Controls.Add(this.numericUpDown_status);
		base.Controls.Add(this.groupBoxStoreType);
		base.Controls.Add(this.groupBoxPercentage);
		base.Controls.Add(this.groupBoxVIP);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "StoreStatusWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Configurações de Status da Loja [Esc — Cancel]";
		((System.ComponentModel.ISupportInitialize)this.numericUpDown_status).EndInit();
		this.groupBoxStoreType.ResumeLayout(false);
		this.groupBoxStoreType.PerformLayout();
		this.groupBoxPercentage.ResumeLayout(false);
		this.groupBoxPercentage.PerformLayout();
		this.groupBoxVIP.ResumeLayout(false);
		this.groupBoxVIP.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void change_Bin(object sender, EventArgs e)
	{
		if (lockCheckBox)
		{
			return;
		}
		lockCheckBox = true;
		if (sender is CheckBox { Checked: not false } checkBox)
		{
			if (checkBox == checkBoxStoreNormal || checkBox == checkBoxStoreNew || checkBox == checkBoxStoreRecommended || checkBox == checkBoxStoreHighlight || checkBox == checkBoxStoreClassic || checkBox == checkBoxStoreReturn)
			{
				checkBoxStoreNormal.Checked = checkBox == checkBoxStoreNormal;
				checkBoxStoreNew.Checked = checkBox == checkBoxStoreNew;
				checkBoxStoreRecommended.Checked = checkBox == checkBoxStoreRecommended;
				checkBoxStoreHighlight.Checked = checkBox == checkBoxStoreHighlight;
				checkBoxStoreClassic.Checked = checkBox == checkBoxStoreClassic;
				checkBoxStoreReturn.Checked = checkBox == checkBoxStoreReturn;
			}
			if (checkBox == checkBoxPercent10 || checkBox == checkBoxPercent20 || checkBox == checkBoxPercent30 || checkBox == checkBoxPercent40 || checkBox == checkBoxPercent50 || checkBox == checkBoxPercent60 || checkBox == checkBoxPercent80_1024 || checkBox == checkBoxPercent80_2048 || checkBox == checkBoxPercent80_4096)
			{
				checkBoxPercent10.Checked = checkBox == checkBoxPercent10;
				checkBoxPercent20.Checked = checkBox == checkBoxPercent20;
				checkBoxPercent30.Checked = checkBox == checkBoxPercent30;
				checkBoxPercent40.Checked = checkBox == checkBoxPercent40;
				checkBoxPercent50.Checked = checkBox == checkBoxPercent50;
				checkBoxPercent60.Checked = checkBox == checkBoxPercent60;
				checkBoxPercent80_1024.Checked = checkBox == checkBoxPercent80_1024;
				checkBoxPercent80_2048.Checked = checkBox == checkBoxPercent80_2048;
				checkBoxPercent80_4096.Checked = checkBox == checkBoxPercent80_4096;
			}
			if (checkBox == checkBoxVip1 || checkBox == checkBoxVip2 || checkBox == checkBoxVip3 || checkBox == checkBoxVip4 || checkBox == checkBoxVip5 || checkBox == checkBoxVip6)
			{
				checkBoxVip1.Checked = checkBox == checkBoxVip1;
				checkBoxVip2.Checked = checkBox == checkBoxVip2;
				checkBoxVip3.Checked = checkBox == checkBoxVip3;
				checkBoxVip4.Checked = checkBox == checkBoxVip4;
				checkBoxVip5.Checked = checkBox == checkBoxVip5;
				checkBoxVip6.Checked = checkBox == checkBoxVip6;
			}
		}
		int num = 0;
		if (checkBoxStoreNormal.Checked)
		{
			num = 0;
		}
		else if (checkBoxStoreNew.Checked)
		{
			num = 1;
		}
		else if (checkBoxStoreRecommended.Checked)
		{
			num = 2;
		}
		else if (checkBoxStoreHighlight.Checked)
		{
			num = 3;
		}
		else if (checkBoxStoreClassic.Checked)
		{
			num = 9;
		}
		else if (checkBoxStoreReturn.Checked)
		{
			num = 15;
		}
		if (checkBoxPercent10.Checked)
		{
			num += 16;
		}
		else if (checkBoxPercent20.Checked)
		{
			num += 32;
		}
		else if (checkBoxPercent30.Checked)
		{
			num += 64;
		}
		else if (checkBoxPercent40.Checked)
		{
			num += 128;
		}
		else if (checkBoxPercent50.Checked)
		{
			num += 256;
		}
		else if (checkBoxPercent60.Checked)
		{
			num += 512;
		}
		else if (checkBoxPercent80_1024.Checked)
		{
			num += 1024;
		}
		else if (checkBoxPercent80_2048.Checked)
		{
			num += 2048;
		}
		else if (checkBoxPercent80_4096.Checked)
		{
			num += 4096;
		}
		if (checkBoxVip1.Checked)
		{
			num += 16384;
		}
		else if (checkBoxVip2.Checked)
		{
			num += 32768;
		}
		else if (checkBoxVip3.Checked)
		{
			num += 65536;
		}
		else if (checkBoxVip4.Checked)
		{
			num += 131072;
		}
		else if (checkBoxVip5.Checked)
		{
			num += 262144;
		}
		else if (checkBoxVip6.Checked)
		{
			num += 524288;
		}
		decimal value = Convert.ToDecimal(num);
		numericUpDown_status.Value = value;
		lockCheckBox = false;
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (CStorage != null)
		{
			CommonStorage.sData = numericUpDown_status.Value.ToString();
		}
		Close();
	}

	private void cmdCheckAll_Click(object sender, EventArgs e)
	{
		checkBoxStoreNormal.Checked = true;
		checkBoxPercent10.Checked = true;
		checkBoxVip1.Checked = true;
		GC.KeepAlive(this);
	}

	private void cmdUncheckAll_Click(object sender, EventArgs e)
	{
		checkBoxStoreNormal.Checked = false;
		checkBoxStoreNew.Checked = false;
		checkBoxStoreRecommended.Checked = false;
		checkBoxStoreHighlight.Checked = false;
		checkBoxStoreClassic.Checked = false;
		checkBoxStoreReturn.Checked = false;
		checkBoxPercent10.Checked = false;
		checkBoxPercent20.Checked = false;
		checkBoxPercent30.Checked = false;
		checkBoxPercent40.Checked = false;
		checkBoxPercent50.Checked = false;
		checkBoxPercent60.Checked = false;
		checkBoxPercent80_1024.Checked = false;
		checkBoxPercent80_2048.Checked = false;
		checkBoxPercent80_4096.Checked = false;
		checkBoxVip1.Checked = false;
		checkBoxVip2.Checked = false;
		checkBoxVip3.Checked = false;
		checkBoxVip4.Checked = false;
		checkBoxVip5.Checked = false;
		checkBoxVip6.Checked = false;
		GC.KeepAlive(this);
	}

	private void change_Dec(object sender, EventArgs e)
	{
		if (!lockCheckBox)
		{
			lockCheckBox = true;
			int num = (int)numericUpDown_status.Value;
			cmdUncheckAll_Click(null, null);
			if (num >= 524288)
			{
				checkBoxVip6.Checked = true;
				num -= 524288;
			}
			else if (num >= 262144)
			{
				checkBoxVip5.Checked = true;
				num -= 262144;
			}
			else if (num >= 131072)
			{
				checkBoxVip4.Checked = true;
				num -= 131072;
			}
			else if (num >= 65536)
			{
				checkBoxVip3.Checked = true;
				num -= 65536;
			}
			else if (num >= 32768)
			{
				checkBoxVip2.Checked = true;
				num -= 32768;
			}
			else if (num >= 16384)
			{
				checkBoxVip1.Checked = true;
				num -= 16384;
			}
			if (num >= 4096)
			{
				checkBoxPercent80_4096.Checked = true;
				num -= 4096;
			}
			else if (num >= 2048)
			{
				checkBoxPercent80_2048.Checked = true;
				num -= 2048;
			}
			else if (num >= 1024)
			{
				checkBoxPercent80_1024.Checked = true;
				num -= 1024;
			}
			else if (num >= 512)
			{
				checkBoxPercent60.Checked = true;
				num -= 512;
			}
			else if (num >= 256)
			{
				checkBoxPercent50.Checked = true;
				num -= 256;
			}
			else if (num >= 128)
			{
				checkBoxPercent40.Checked = true;
				num -= 128;
			}
			else if (num >= 64)
			{
				checkBoxPercent30.Checked = true;
				num -= 64;
			}
			else if (num >= 32)
			{
				checkBoxPercent20.Checked = true;
				num -= 32;
			}
			else if (num >= 16)
			{
				checkBoxPercent10.Checked = true;
				num -= 16;
			}
			switch (num)
			{
			case 15:
				checkBoxStoreReturn.Checked = true;
				break;
			case 9:
				checkBoxStoreClassic.Checked = true;
				break;
			case 3:
				checkBoxStoreHighlight.Checked = true;
				break;
			case 2:
				checkBoxStoreRecommended.Checked = true;
				break;
			case 1:
				checkBoxStoreNew.Checked = true;
				break;
			case 0:
				checkBoxStoreNormal.Checked = true;
				break;
			}
			lockCheckBox = false;
		}
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	[HandleProcessCorruptedStateExceptions]
	protected override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				method_0();
				return;
			}
			finally
			{
				base.Dispose(true);
			}
		}
		base.Dispose(false);
	}
}
