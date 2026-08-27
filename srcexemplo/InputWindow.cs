using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class InputWindow : Form
{
	public static CommonStorage CStorage;

	private Label lblCaption;

	private Button cmdCancel;

	private Button cmdAccept;

	private TextBox txtData;

	public Container components;

	public static string InputText(Form owner, string Caption, string sData, [MarshalAs(UnmanagedType.U1)] bool bMultiline)
	{
		object obj = null;
		if (new InputWindow(Caption, sData, bMultiline).ShowDialog(owner) == DialogResult.OK)
		{
			obj = CommonStorage.sData;
		}
		return (string)obj;
	}

	public InputWindow(string Caption, string sData, [MarshalAs(UnmanagedType.U1)] bool bMultiline)
	{
		try
		{
			InitializeComponent();
			TextStorage.TEXTS.SetFormLanguage(this, null);
			txtData.Multiline = bMultiline;
			int num = (bMultiline ? 262 : 133);
			base.Height = num;
			if (sData != null)
			{
				txtData.Text = sData;
			}
			if (Caption != null)
			{
				lblCaption.Text = Caption;
			}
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
		((IDisposable)components)?.Dispose();
		GC.KeepAlive(this);
	}

	private Image GetResourceImageSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Image;
		}
		catch
		{
			return null;
		}
	}

	private Icon GetResourceIconSafe(ComponentResourceManager resources, string key)
	{
		try
		{
			object @object = resources.GetObject(key);
			return @object as Icon;
		}
		catch
		{
			return null;
		}
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InputWindow));
		this.cmdCancel = new System.Windows.Forms.Button();
		this.cmdAccept = new System.Windows.Forms.Button();
		this.txtData = new System.Windows.Forms.TextBox();
		this.lblCaption = new System.Windows.Forms.Label();
		base.SuspendLayout();
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = GetResourceImageSafe(resources, "cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(320, 53);
		this.cmdCancel.Location = location;
		this.cmdCancel.Name = "cmdCancel";
		System.Drawing.Size size = new System.Drawing.Size(316, 38);
		this.cmdCancel.Size = size;
		this.cmdCancel.TabIndex = 33;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel [ESC]";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdCancel_Click);
		this.cmdAccept.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdAccept.AutoSize = true;
		this.cmdAccept.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdAccept.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAccept.Image = GetResourceImageSafe(resources, "cmdAccept.Image");
		this.cmdAccept.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(3, 53);
		this.cmdAccept.Location = location2;
		this.cmdAccept.Name = "cmdAccept";
		System.Drawing.Size size2 = new System.Drawing.Size(311, 38);
		this.cmdAccept.Size = size2;
		this.cmdAccept.TabIndex = 0;
		this.cmdAccept.TabStop = false;
		this.cmdAccept.Text = "Accept [Enter]";
		this.cmdAccept.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAccept.UseVisualStyleBackColor = true;
		this.cmdAccept.Click += new System.EventHandler(cmdAccept_Click);
		this.txtData.AcceptsReturn = true;
		this.txtData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtData.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(3, 23);
		this.txtData.Location = location3;
		this.txtData.MaxLength = 1000000;
		this.txtData.Multiline = true;
		this.txtData.Name = "txtData";
		this.txtData.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		System.Drawing.Size size3 = new System.Drawing.Size(633, 24);
		this.txtData.Size = size3;
		this.txtData.TabIndex = 1;
		this.txtData.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.lblCaption.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location4 = new System.Drawing.Point(3, 3);
		this.lblCaption.Location = location4;
		this.lblCaption.Name = "lblCaption";
		System.Drawing.Size size4 = new System.Drawing.Size(633, 17);
		this.lblCaption.Size = size4;
		this.lblCaption.TabIndex = 71;
		this.lblCaption.Text = "Please enter your data in this field:";
		this.lblCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AcceptButton = this.cmdAccept;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdCancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(640, 94);
		base.ClientSize = clientSize;
		System.Windows.Forms.Label value = this.lblCaption;
		base.Controls.Add(value);
		System.Windows.Forms.TextBox value2 = this.txtData;
		base.Controls.Add(value2);
		System.Windows.Forms.Button value3 = this.cmdCancel;
		base.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdAccept;
		base.Controls.Add(value4);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = GetResourceIconSafe(resources, "$Icon");
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "InputWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Data entry";
		base.Shown += new System.EventHandler(InputWindow_Shown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdCancel_Click(object sender, EventArgs e)
	{
		CommonStorage.sData = null;
		Close();
	}

	private void cmdAccept_Click(object sender, EventArgs e)
	{
		CommonStorage.sData = txtData.Text;
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void InputWindow_Shown(object sender, EventArgs e)
	{
		txtData.Focus();
		txtData.SelectAll();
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
