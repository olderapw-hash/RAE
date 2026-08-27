using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class DebugWindow : Form
{
	private TextBox message;

	public Container components;

	public DebugWindow(string Title, string Message)
	{
		try
		{
			InitializeComponent();
			Text = Title;
			message.Text = Message;
			message.SelectionStart = 0;
			message.SelectionLength = 0;
			Show();
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	public DebugWindow()
	{
		try
		{
			InitializeComponent();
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

	private void InitializeComponent()
	{
		this.message = new System.Windows.Forms.TextBox();
		base.SuspendLayout();
		this.message.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.message.Font = new System.Drawing.Font("Lucida Console", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Drawing.Point location = new System.Drawing.Point(0, 2);
		this.message.Location = location;
		this.message.Multiline = true;
		this.message.Name = "message";
		this.message.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		System.Drawing.Size size = new System.Drawing.Size(320, 478);
		this.message.Size = size;
		this.message.TabIndex = 0;
		this.message.WordWrap = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Size clientSize = new System.Drawing.Size(320, 480);
		base.ClientSize = clientSize;
		System.Windows.Forms.TextBox value = this.message;
		base.Controls.Add(value);
		base.Name = "DebugWindow";
		base.ShowIcon = false;
		this.Text = "DebugWindow";
		base.ResumeLayout(false);
		base.PerformLayout();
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
