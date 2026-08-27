using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class ConfigsComparer : Form
{
	private string c1;

	private string c2;

	private List<string> c1l;

	private List<string> c2l;

	private Button button3;

	private RichTextBox config1;

	private RichTextBox config2;

	private Button button1;

	private Button button2;

	public Container components;

	public ConfigsComparer()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConfigsComparer));
		this.config1 = new System.Windows.Forms.RichTextBox();
		this.config2 = new System.Windows.Forms.RichTextBox();
		this.button1 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this.config1.Location = new System.Drawing.Point(0, 85);
		this.config1.Name = "config1";
		this.config1.Size = new System.Drawing.Size(611, 597);
		this.config1.TabIndex = 0;
		this.config1.Text = "";
		this.config2.Location = new System.Drawing.Point(617, 85);
		this.config2.Name = "config2";
		this.config2.Size = new System.Drawing.Size(576, 597);
		this.config2.TabIndex = 1;
		this.config2.Text = "";
		this.button1.AllowDrop = true;
		this.button1.Location = new System.Drawing.Point(0, -1);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(611, 53);
		this.button1.TabIndex = 2;
		this.button1.Text = "Transfer file 1";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.DragDrop += new System.Windows.Forms.DragEventHandler(button1_DragDrop);
		this.button1.DragEnter += new System.Windows.Forms.DragEventHandler(button1_DragEnter);
		this.button2.AllowDrop = true;
		this.button2.Location = new System.Drawing.Point(617, -1);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(576, 53);
		this.button2.TabIndex = 3;
		this.button2.Text = "Transfer file 2";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.DragDrop += new System.Windows.Forms.DragEventHandler(button2_DragDrop);
		this.button2.DragEnter += new System.Windows.Forms.DragEventHandler(button2_DragEnter);
		this.button3.AllowDrop = true;
		this.button3.Location = new System.Drawing.Point(0, 56);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(1193, 23);
		this.button3.TabIndex = 4;
		this.button3.Text = "Current difference";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new System.EventHandler(button3_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(1193, 682);
		base.Controls.Add(this.button3);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.config2);
		base.Controls.Add(this.config1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "ConfigsComparer";
		this.Text = "Configs comparer";
		base.ResumeLayout(false);
	}

	private void button1_DragDrop(object sender, DragEventArgs e)
	{
		StreamReader streamReader = new StreamReader(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
		c1l = new List<string>(500);
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				c1l.Add(text);
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		string text2 = (c1 = string.Join("\r\n", c1l));
		config1.Text = text2;
		streamReader.Close();
		GC.KeepAlive(this);
	}

	private void button1_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop, autoConvert: false))
		{
			e.Effect = DragDropEffects.All;
		}
		GC.KeepAlive(this);
	}

	private void button2_DragEnter(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop, autoConvert: false))
		{
			e.Effect = DragDropEffects.All;
		}
		GC.KeepAlive(this);
	}

	private void button2_DragDrop(object sender, DragEventArgs e)
	{
		StreamReader streamReader = new StreamReader(((string[])e.Data.GetData(DataFormats.FileDrop))[0]);
		c2l = new List<string>(500);
		string text = streamReader.ReadLine();
		if (text != null)
		{
			do
			{
				c2l.Add(text);
				text = streamReader.ReadLine();
			}
			while (text != null);
		}
		string text2 = (c2 = string.Join("\r\n", c2l));
		config2.Text = text2;
		streamReader.Close();
		GC.KeepAlive(this);
	}

	private void button3_Click(object sender, EventArgs e)
	{
		int num = 0;
		int num2 = 0;
		if (0 < c1l.Count)
		{
			do
			{
				if (num <= c2l.Count - 1)
				{
					string search = ";";
					List<string> list = c2l;
					string search2 = ";";
					if (global::RSGlobal.RSGlobal.CountWords(c1l[num], search2) == global::RSGlobal.RSGlobal.CountWords(list[num], search))
					{
						num++;
						continue;
					}
					num2 = num + 1;
					break;
				}
				return;
			}
			while (num < c1l.Count);
		}
		int firstCharIndexFromLine = config1.GetFirstCharIndexFromLine(num2);
		config1.Select(firstCharIndexFromLine, c1l[num2 - 1].Length);
		config1.ScrollToCaret();
		config1.Focus();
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
