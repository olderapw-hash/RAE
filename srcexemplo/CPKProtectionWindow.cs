using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class CPKProtectionWindow : Form
{
	public CommonStorage CStorage;

	private ToolTip toolTip1;

	private CheckBox chkIgnoreProtectionChecking;

	public Form ElementsWindow;

	private Label lblKey;

	private TextBox txtCpkKey;

	private Button cmdBrowse;

	private Label lblPath;

	private TextBox txtCpkFN;

	private GroupBox grpCPKProtection;

	private Button cmdUnprotectCPK;

	private Button cmdProtectCPK;

	private IContainer components;

	public CPKProtectionWindow(CommonStorage CStorage, Form ElementsWindow)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			this.ElementsWindow = ElementsWindow;
			TextStorage.TEXTS.SetFormLanguage(this, null);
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CPKProtectionWindow));
		this.cmdUnprotectCPK = new System.Windows.Forms.Button();
		this.cmdProtectCPK = new System.Windows.Forms.Button();
		this.grpCPKProtection = new System.Windows.Forms.GroupBox();
		this.chkIgnoreProtectionChecking = new System.Windows.Forms.CheckBox();
		this.lblKey = new System.Windows.Forms.Label();
		this.txtCpkKey = new System.Windows.Forms.TextBox();
		this.cmdBrowse = new System.Windows.Forms.Button();
		this.lblPath = new System.Windows.Forms.Label();
		this.txtCpkFN = new System.Windows.Forms.TextBox();
		this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.grpCPKProtection.SuspendLayout();
		base.SuspendLayout();
		this.cmdUnprotectCPK.AutoSize = true;
		this.cmdUnprotectCPK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdUnprotectCPK.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdUnprotectCPK.Image = (System.Drawing.Image)resources.GetObject("cmdUnprotectCPK.Image");
		this.cmdUnprotectCPK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdUnprotectCPK.Location = new System.Drawing.Point(226, 90);
		this.cmdUnprotectCPK.Name = "cmdUnprotectCPK";
		this.cmdUnprotectCPK.Size = new System.Drawing.Size(227, 38);
		this.cmdUnprotectCPK.TabIndex = 35;
		this.cmdUnprotectCPK.TabStop = false;
		this.cmdUnprotectCPK.Text = "Unprotect CPK";
		this.cmdUnprotectCPK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdUnprotectCPK.UseVisualStyleBackColor = true;
		this.cmdUnprotectCPK.Click += new System.EventHandler(cmdUnprotectCPK_Click);
		this.cmdProtectCPK.AutoSize = true;
		this.cmdProtectCPK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdProtectCPK.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdProtectCPK.Image = (System.Drawing.Image)resources.GetObject("cmdProtectCPK.Image");
		this.cmdProtectCPK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdProtectCPK.Location = new System.Drawing.Point(5, 90);
		this.cmdProtectCPK.Name = "cmdProtectCPK";
		this.cmdProtectCPK.Size = new System.Drawing.Size(215, 38);
		this.cmdProtectCPK.TabIndex = 34;
		this.cmdProtectCPK.TabStop = false;
		this.cmdProtectCPK.Text = "ProtectCPK";
		this.cmdProtectCPK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdProtectCPK.UseVisualStyleBackColor = true;
		this.cmdProtectCPK.Click += new System.EventHandler(cmdProtectCPK_Click);
		this.grpCPKProtection.Controls.Add(this.chkIgnoreProtectionChecking);
		this.grpCPKProtection.Controls.Add(this.lblKey);
		this.grpCPKProtection.Controls.Add(this.txtCpkKey);
		this.grpCPKProtection.Controls.Add(this.cmdBrowse);
		this.grpCPKProtection.Controls.Add(this.lblPath);
		this.grpCPKProtection.Controls.Add(this.txtCpkFN);
		this.grpCPKProtection.Controls.Add(this.cmdProtectCPK);
		this.grpCPKProtection.Controls.Add(this.cmdUnprotectCPK);
		this.grpCPKProtection.Location = new System.Drawing.Point(6, 0);
		this.grpCPKProtection.Name = "grpCPKProtection";
		this.grpCPKProtection.Size = new System.Drawing.Size(453, 133);
		this.grpCPKProtection.TabIndex = 40;
		this.grpCPKProtection.TabStop = false;
		this.grpCPKProtection.Text = "CPK Protect";
		this.chkIgnoreProtectionChecking.AutoSize = true;
		this.chkIgnoreProtectionChecking.Location = new System.Drawing.Point(338, 71);
		this.chkIgnoreProtectionChecking.Name = "chkIgnoreProtectionChecking";
		this.chkIgnoreProtectionChecking.Size = new System.Drawing.Size(107, 17);
		this.chkIgnoreProtectionChecking.TabIndex = 47;
		this.chkIgnoreProtectionChecking.Text = "Ignore Protection";
		this.chkIgnoreProtectionChecking.UseVisualStyleBackColor = true;
		this.lblKey.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblKey.Location = new System.Drawing.Point(2, 48);
		this.lblKey.Name = "lblKey";
		this.lblKey.Size = new System.Drawing.Size(41, 15);
		this.lblKey.TabIndex = 46;
		this.lblKey.Text = "Key";
		this.lblKey.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtCpkKey.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.txtCpkKey.Location = new System.Drawing.Point(49, 45);
		this.txtCpkKey.Name = "txtCpkKey";
		this.txtCpkKey.Size = new System.Drawing.Size(396, 23);
		this.txtCpkKey.TabIndex = 45;
		this.txtCpkKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip1.SetToolTip(this.txtCpkKey, "CPK KEY");
		this.cmdBrowse.Image = (System.Drawing.Image)resources.GetObject("cmdBrowse.Image");
		this.cmdBrowse.Location = new System.Drawing.Point(419, 15);
		this.cmdBrowse.Name = "cmdBrowse";
		this.cmdBrowse.Size = new System.Drawing.Size(26, 24);
		this.cmdBrowse.TabIndex = 44;
		this.cmdBrowse.UseVisualStyleBackColor = true;
		this.cmdBrowse.Click += new System.EventHandler(cmdBrowse_Click);
		this.lblPath.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblPath.Location = new System.Drawing.Point(7, 20);
		this.lblPath.Name = "lblPath";
		this.lblPath.Size = new System.Drawing.Size(36, 15);
		this.lblPath.TabIndex = 43;
		this.lblPath.Text = "Path";
		this.lblPath.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtCpkFN.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.txtCpkFN.Location = new System.Drawing.Point(49, 16);
		this.txtCpkFN.Name = "txtCpkFN";
		this.txtCpkFN.Size = new System.Drawing.Size(368, 23);
		this.txtCpkFN.TabIndex = 42;
		this.txtCpkFN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip1.SetToolTip(this.txtCpkFN, "CPK PATH, C:\\)");
		this.txtCpkFN.TextChanged += new System.EventHandler(txtCpkFN_TextChanged);
		this.txtCpkFN.DoubleClick += new System.EventHandler(txtCpkFN_DoubleClick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.CancelButton = this.cmdUnprotectCPK;
		base.ClientSize = new System.Drawing.Size(464, 136);
		base.Controls.Add(this.grpCPKProtection);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "CPKProtectionWindow";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "RodySoft CPK Protector";
		base.TopMost = true;
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(CPKProtectionWindow_FormClosing);
		base.Shown += new System.EventHandler(CPKProtectionWindow_Shown);
		this.grpCPKProtection.ResumeLayout(false);
		this.grpCPKProtection.PerformLayout();
		base.ResumeLayout(false);
	}

	private void cmdBrowse_Click(object sender, EventArgs e)
	{
		SelectFile();
	}

	private void txtCpkFN_TextChanged(object sender, EventArgs e)
	{
	}

	private void txtCpkFN_DoubleClick(object sender, EventArgs e)
	{
		SelectFile();
	}

	private void CPKProtectionWindow_Shown(object sender, EventArgs e)
	{
		if (CommonStorage.License.UserName == "daizy" || CommonStorage.License.UserName == "Rody")
		{
			txtCpkKey.Text = "1926904353";
		}
		GC.KeepAlive(this);
	}

	private void cmdUnprotectCPK_Click(object sender, EventArgs e)
	{
		string text = txtCpkFN.Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			GC.KeepAlive(this);
			return;
		}
		if (!global::RSGlobal.RSGlobal.IsUIntFast(txtCpkKey.Text))
		{
			TextStorage.TEXTS.ShowErrorMessage(530);
			GC.KeepAlive(this);
			return;
		}
		if (text.StartsWith("\""))
		{
			text = text.Replace("\"", "");
		}
		bool flag = File.Exists(text);
		bool flag2 = Directory.Exists(text);
		if (flag)
		{
			CheckBox checkBox = chkIgnoreProtectionChecking;
			TextBox textBox = txtCpkKey;
			if (CPK.UnprotectCPK(text, global::RSGlobal.RSGlobal.UIntParseFast(textBox.Text), checkBox.Checked))
			{
				TextStorage.TEXTS.ShowMessage(544, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			}
		}
		else if (flag2)
		{
			bool flag3 = false;
			string[] files = Directory.GetFiles(text, "*.cpk");
			int num = 0;
			if (0 < (nint)files.LongLength)
			{
				do
				{
					string fn = files[num];
					CheckBox checkBox2 = chkIgnoreProtectionChecking;
					TextBox textBox2 = txtCpkKey;
					int num2 = ((CPK.UnprotectCPK(fn, global::RSGlobal.RSGlobal.UIntParseFast(textBox2.Text), checkBox2.Checked) || flag3) ? 1 : 0);
					flag3 = (byte)num2 != 0;
					num++;
				}
				while (num < (nint)files.LongLength);
				if (flag3)
				{
					TextStorage.TEXTS.ShowMessage(544, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
				}
			}
		}
		else
		{
			object[] vars = new object[1] { text };
			TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		}
		GC.KeepAlive(this);
	}

	private void cmdProtectCPK_Click(object sender, EventArgs e)
	{
		string text = txtCpkFN.Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			GC.KeepAlive(this);
			return;
		}
		if (!global::RSGlobal.RSGlobal.IsUIntFast(txtCpkKey.Text))
		{
			TextStorage.TEXTS.ShowErrorMessage(530);
			GC.KeepAlive(this);
			return;
		}
		Cursor = Cursors.WaitCursor;
		cmdProtectCPK.Enabled = false;
		cmdUnprotectCPK.Enabled = false;
		if (text.StartsWith("\""))
		{
			text = text.Replace("\"", "");
		}
		bool flag = File.Exists(text);
		bool flag2 = Directory.Exists(text);
		if (flag)
		{
			if (global::RSGlobal.RSGlobal.IsUIntFast(txtCpkKey.Text))
			{
				string userName = CommonStorage.License.UserName;
				if (CPK.ProtectCPK(text, bAddTrash: true, global::RSGlobal.RSGlobal.UIntParseFast(txtCpkKey.Text), userName))
				{
					global::RSGlobal.RSGlobal.Sleep(2000u);
					TextStorage.TEXTS.ShowMessage(532, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
				}
			}
			else
			{
				TextStorage.TEXTS.ShowErrorMessage(530);
			}
		}
		else if (flag2)
		{
			bool flag3 = false;
			string[] files = Directory.GetFiles(text, "*.cpk");
			int num = 0;
			if (0 < (nint)files.LongLength)
			{
				do
				{
					int num2 = ((CPK.ProtectCPK(files[num], bAddTrash: true, UserName: CommonStorage.License.UserName, ProtectionKey: global::RSGlobal.RSGlobal.UIntParseFast(txtCpkKey.Text)) || flag3) ? 1 : 0);
					flag3 = (byte)num2 != 0;
					num++;
				}
				while (num < (nint)files.LongLength);
				if (flag3)
				{
					TextStorage.TEXTS.ShowMessage(532, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
				}
			}
		}
		else
		{
			object[] vars = new object[1] { text };
			TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
		}
		cmdProtectCPK.Enabled = true;
		cmdUnprotectCPK.Enabled = true;
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void SelectFile()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "CPK Archive (*.cpk)|*.cpk|All Files (*.*)|*.*";
		openFileDialog.Multiselect = true;
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtCpkFN.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void CPKProtectionWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		Form elementsWindow = ElementsWindow;
		if (elementsWindow != null && !elementsWindow.Visible)
		{
			RAE.RSGlobal.End(null, null);
		}
		GC.KeepAlive(this);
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
