using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class ListBoxWindow : Form
{
	public static CommonStorage CStorage;

	private NumericUpDown txtMask;

	private Button cmdOk;

	private bool IsMask;

	private bool bMultiplieSelection;

	private bool norefresh;

	private Button cmdAll;

	private Button cmdNone;

	private Button cmdCancel;

	private bool Loaded;

	private ListView variantes;

	public Container components;

	private int PrevCheckedIndex;

	private uint PrevCheckTime;

	public static DialogResult ShowSelectMaskDialog(Form owner, Size MaxWSize, string[] captions, decimal mask)
	{
		return new ListBoxWindow(MaxWSize, captions, 0, IsMask: true, mask, bMultiplieSelection: false).ShowDialog(owner);
	}

	public static DialogResult ShowSelectListDialog(Form owner, Size MaxWSize, string[] captions, int selected_index, [MarshalAs(UnmanagedType.U1)] bool bMultiplieSelection)
	{
		return new ListBoxWindow(MaxWSize, captions, selected_index, IsMask: false, default(decimal), bMultiplieSelection).ShowDialog(owner);
	}

	public ListBoxWindow(Size MaxWSize, string[] captions, int selected_index, [MarshalAs(UnmanagedType.U1)] bool IsMask, decimal mask, [MarshalAs(UnmanagedType.U1)] bool bMultiplieSelection)
	{
		try
		{
			Init(MaxWSize, captions, selected_index, IsMask, mask, bMultiplieSelection);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	public void Init(Size MaxWSize, string[] captions, int selected_index, [MarshalAs(UnmanagedType.U1)] bool IsMask, decimal mask, [MarshalAs(UnmanagedType.U1)] bool bMultiplieSelection)
	{
		norefresh = true;
		Loaded = false;
		InitializeComponent();
		TextStorage.TEXTS.SetFormLanguage(this, null);
		Size clientSize = new Size(203, 73);
		base.ClientSize = clientSize;
		this.IsMask = IsMask;
		this.bMultiplieSelection = bMultiplieSelection;
		PrevCheckedIndex = -1;
		PrevCheckTime = 0u;
		MaxWSize.Width -= 30;
		MaxWSize.Height -= 50;
		int num = 0;
		if (captions == null)
		{
			GC.KeepAlive(this);
			return;
		}
		int num2 = captions.Length;
		ListViewItem[] array = new ListViewItem[num2];
		int num3 = 0;
		if (0 < num2)
		{
			do
			{
				array[num3] = new ListViewItem(captions[num3]);
				int num4 = TextRenderer.MeasureText(captions[num3], variantes.Font).Width;
				num = ((num4 <= num) ? num : num4);
				num3++;
			}
			while (num3 < (nint)captions.LongLength);
		}
		variantes.Items.AddRange(array);
		int num5 = variantes.GetItemRect(0).Height + 1;
		int num6 = -50 - SystemInformation.CaptionHeight;
		int num7 = (MaxWSize.Height + num6) / num5;
		num = ((num < 180) ? 180 : num);
		if ((IsMask || bMultiplieSelection) && (nint)captions.LongLength >= num7)
		{
			num = num * 2 + 40;
		}
		num2 = captions.Length;
		if (num2 >= num7 && !IsMask && !bMultiplieSelection)
		{
			num = (int)Math.Ceiling((double)num2 / (double)num7) * num + 15;
			int num8 = ((num >= MaxWSize.Width) ? MaxWSize.Width : num);
			base.Width = num8;
			base.Height = MaxWSize.Height - 50;
			variantes.Dock = DockStyle.Fill;
		}
		else
		{
			base.Width = num + variantes.Left + 20;
			int num9 = (int)((variantes.Top + SystemInformation.HorizontalScrollBarHeight + (nint)captions.LongLength * num5 + 25 >= MaxWSize.Height) ? MaxWSize.Height : (variantes.Top + SystemInformation.HorizontalScrollBarHeight + (nint)captions.LongLength * num5 + 25));
			base.Height = num9;
			if (IsMask || bMultiplieSelection)
			{
				string text = TextStorage.TEXTS._GetText(121, 1, null);
				Text = text;
				base.Width += 10;
				if (base.Width < 262)
				{
					base.Width = 262;
				}
				base.Height += 80;
				variantes.CheckBoxes = true;
				variantes.Cursor = Cursors.Default;
				txtMask.Visible = true;
				cmdOk.Visible = true;
				cmdAll.Visible = true;
				cmdNone.Visible = true;
				if (IsMask)
				{
					ulong num10 = (ulong)array.LongLength;
					ulong num11;
					if (num10 == 0)
					{
						num11 = 1uL;
					}
					else
					{
						ulong num12 = 2uL;
						int num13 = 1;
						if (1 < num10)
						{
							do
							{
								num12 *= 2;
								num13++;
							}
							while ((ulong)num13 < num10);
						}
						num11 = num12;
					}
					decimal maximum = num11 + ulong.MaxValue;
					txtMask.Maximum = maximum;
					if (mask < default(decimal))
					{
						mask = default(decimal);
					}
					decimal maximum2 = txtMask.Maximum;
					if (mask > maximum2)
					{
						mask = txtMask.Maximum;
					}
					txtMask.Value = mask;
					RefreshCheckBoxes();
				}
				else
				{
					txtMask.Enabled = false;
					if (CommonStorage.iarr1 != null && (nint)CommonStorage.iarr1.LongLength > 0)
					{
						int[] iarr = CommonStorage.iarr1;
						int num14 = 0;
						if (0 < (nint)iarr.LongLength)
						{
							do
							{
								int num15 = iarr[num14];
								if (num15 > -1 && num15 < variantes.Items.Count)
								{
									variantes.Items[num15].Checked = true;
								}
								num14++;
							}
							while (num14 < (nint)iarr.LongLength);
						}
						CommonStorage.iarr1 = null;
					}
				}
				goto IL_04c8;
			}
			variantes.Dock = DockStyle.Fill;
		}
		string text2 = TextStorage.TEXTS._GetText(121, 0, null);
		Text = text2;
		goto IL_04c8;
		IL_04c8:
		if (selected_index < 0 || selected_index >= variantes.Items.Count)
		{
			selected_index = 0;
		}
		byte b = (byte)(((nint)captions.LongLength < 40) ? 1 : 0);
		variantes.HotTracking = b != 0;
		byte b2 = (byte)(((nint)captions.LongLength < 40) ? 1 : 0);
		variantes.HoverSelection = b2 != 0;
		variantes.Items[selected_index].Selected = true;
		variantes.Items[selected_index].EnsureVisible();
		variantes.Items[selected_index].Focused = true;
		GC.KeepAlive(this);
	}

	private void method_0()
	{
		((IDisposable)components)?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ListBoxWindow));
		this.variantes = new System.Windows.Forms.ListView();
		this.txtMask = new System.Windows.Forms.NumericUpDown();
		this.cmdOk = new System.Windows.Forms.Button();
		this.cmdAll = new System.Windows.Forms.Button();
		this.cmdNone = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.txtMask).BeginInit();
		base.SuspendLayout();
		this.variantes.Activation = System.Windows.Forms.ItemActivation.OneClick;
		this.variantes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.variantes.AutoArrange = false;
		this.variantes.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.variantes.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.variantes.Cursor = System.Windows.Forms.Cursors.Hand;
		this.variantes.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.variantes.ForeColor = System.Drawing.Color.White;
		this.variantes.FullRowSelect = true;
		this.variantes.GridLines = true;
		this.variantes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.variantes.HideSelection = false;
		this.variantes.HotTracking = true;
		this.variantes.HoverSelection = true;
		this.variantes.LabelWrap = false;
		this.variantes.Location = new System.Drawing.Point(10, 9);
		this.variantes.MultiSelect = false;
		this.variantes.Name = "variantes";
		this.variantes.ShowGroups = false;
		this.variantes.Size = new System.Drawing.Size(231, 264);
		this.variantes.TabIndex = 12;
		this.variantes.Tag = "";
		this.variantes.UseCompatibleStateImageBehavior = false;
		this.variantes.View = System.Windows.Forms.View.List;
		this.variantes.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(variantes_ItemCheck);
		this.variantes.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(variantes_ItemChecked);
		this.variantes.KeyUp += new System.Windows.Forms.KeyEventHandler(variantes_KeyUp);
		this.variantes.MouseClick += new System.Windows.Forms.MouseEventHandler(variantes_MouseClick);
		this.txtMask.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtMask.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtMask.Location = new System.Drawing.Point(0, 279);
		this.txtMask.Maximum = new decimal(new int[4] { 0, 1, 0, 0 });
		this.txtMask.Name = "txtMask";
		this.txtMask.Size = new System.Drawing.Size(125, 25);
		this.txtMask.TabIndex = 13;
		this.txtMask.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtMask.ThousandsSeparator = true;
		this.txtMask.Visible = false;
		this.txtMask.ValueChanged += new System.EventHandler(txtMask_ValueChanged);
		this.txtMask.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtMask_KeyPress);
		this.txtMask.KeyUp += new System.Windows.Forms.KeyEventHandler(txtMask_KeyUp);
		this.cmdOk.BackColor = System.Drawing.Color.Transparent;
		this.cmdOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOk.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.cmdOk.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdOk.Location = new System.Drawing.Point(0, 304);
		this.cmdOk.Name = "cmdOk";
		this.cmdOk.Size = new System.Drawing.Size(250, 35);
		this.cmdOk.TabIndex = 14;
		this.cmdOk.Text = "Selection [Enter]";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = false;
		this.cmdOk.Visible = false;
		this.cmdOk.Click += new System.EventHandler(cmdOk_Click);
		this.cmdAll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdAll.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAll.ForeColor = System.Drawing.Color.Blue;
		this.cmdAll.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAll.Location = new System.Drawing.Point(125, 279);
		this.cmdAll.Name = "cmdAll";
		this.cmdAll.Size = new System.Drawing.Size(62, 25);
		this.cmdAll.TabIndex = 15;
		this.cmdAll.Text = "All";
		this.cmdAll.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAll.UseVisualStyleBackColor = true;
		this.cmdAll.Visible = false;
		this.cmdAll.Click += new System.EventHandler(cmdAll_Click);
		this.cmdNone.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdNone.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdNone.ForeColor = System.Drawing.Color.Red;
		this.cmdNone.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdNone.Location = new System.Drawing.Point(186, 279);
		this.cmdNone.Name = "cmdNone";
		this.cmdNone.Size = new System.Drawing.Size(63, 25);
		this.cmdNone.TabIndex = 16;
		this.cmdNone.Text = "Nothing";
		this.cmdNone.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdNone.UseVisualStyleBackColor = true;
		this.cmdNone.Visible = false;
		this.cmdNone.Click += new System.EventHandler(cmdNone_Click);
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCancel.Location = new System.Drawing.Point(125, 219);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(125, 23);
		this.cmdCancel.TabIndex = 17;
		this.cmdCancel.Text = "Cancel";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Visible = false;
		this.cmdCancel.Click += new System.EventHandler(cmdCancel_Click_1);
		base.AcceptButton = this.cmdOk;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		base.CancelButton = this.cmdCancel;
		base.ClientSize = new System.Drawing.Size(250, 339);
		base.Controls.Add(this.cmdOk);
		base.Controls.Add(this.cmdCancel);
		base.Controls.Add(this.cmdNone);
		base.Controls.Add(this.cmdAll);
		base.Controls.Add(this.txtMask);
		base.Controls.Add(this.variantes);
		this.Font = new System.Drawing.Font("Segoe UI", 10f);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(4);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ListBoxWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select value...";
		base.Shown += new System.EventHandler(ListBoxWindow_Shown);
		base.KeyUp += new System.Windows.Forms.KeyEventHandler(ListBoxWindow_KeyUp);
		((System.ComponentModel.ISupportInitialize)this.txtMask).EndInit();
		base.ResumeLayout(false);
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void variantes_MouseClick(object sender, MouseEventArgs e)
	{
		if (!IsMask && !variantes.CheckBoxes)
		{
			if (variantes.SelectedIndices != null && variantes.SelectedIndices.Count > 0)
			{
				base.DialogResult = DialogResult.OK;
				CommonStorage.iData = variantes.SelectedIndices[0];
			}
			Close();
			return;
		}
		ListViewItem itemAt = variantes.GetItemAt(e.X, e.Y);
		if (itemAt != null)
		{
			byte b = ((!itemAt.Checked) ? ((byte)1) : ((byte)0));
			itemAt.Checked = b != 0;
		}
		GC.KeepAlive(this);
	}

	private void variantes_ItemCheck(object sender, ItemCheckEventArgs e)
	{
		if (PrevCheckedIndex == e.Index)
		{
			uint prevCheckTime = PrevCheckTime;
			if (global::RSGlobal.RSGlobal.GetTickCount() - prevCheckTime < 200)
			{
				e.NewValue = e.CurrentValue;
			}
		}
		PrevCheckTime = global::RSGlobal.RSGlobal.GetTickCount();
		PrevCheckedIndex = e.Index;
		GC.KeepAlive(this);
	}

	private void variantes_ItemChecked(object sender, ItemCheckedEventArgs e)
	{
		if (!norefresh && Loaded)
		{
			RefreshMask();
		}
	}

	private void txtMask_ValueChanged(object sender, EventArgs e)
	{
		if (!norefresh)
		{
			RefreshCheckBoxes();
		}
	}

	private void cmdOk_Click(object sender, EventArgs e)
	{
		if (IsMask)
		{
			CommonStorage.sData = txtMask.Value.ToString();
		}
		else if (bMultiplieSelection)
		{
			List<int> list = new List<int>();
			int num = 0;
			if (0 < variantes.Items.Count)
			{
				do
				{
					if (variantes.Items[num].Checked)
					{
						list.Add(num);
					}
					num++;
				}
				while (num < variantes.Items.Count);
			}
			CommonStorage.iarr1 = list.ToArray();
		}
		Close();
	}

	private void RefreshCheckBoxes()
	{
		if (!IsMask)
		{
			return;
		}
		ulong num = (ulong)txtMask.Value;
		norefresh = true;
		int num2 = variantes.Items.Count - 1;
		if (num2 >= 0)
		{
			do
			{
				ulong num3 = (ulong)num2;
				ulong num4 = num3;
				ulong num7;
				if (num4 != 0)
				{
					ulong num5 = 2uL;
					int num6 = 1;
					if (1 < num4)
					{
						do
						{
							num5 *= 2;
							num6++;
						}
						while ((ulong)num6 < num4);
					}
					num7 = num5;
				}
				else
				{
					num7 = 1uL;
				}
				if (num / num7 != 0)
				{
					variantes.Items[num2].Checked = true;
					ulong num8 = num3;
					ulong num9;
					if (num8 == 0)
					{
						num9 = 1uL;
					}
					else
					{
						ulong num10 = 2uL;
						int num11 = 1;
						if (1 < num8)
						{
							do
							{
								num10 *= 2;
								num11++;
							}
							while ((ulong)num11 < num8);
						}
						num9 = num10;
					}
					num %= num9;
				}
				else
				{
					variantes.Items[num2].Checked = false;
				}
				num2--;
			}
			while (num2 >= 0);
		}
		norefresh = false;
	}

	private void RefreshMask()
	{
		if (!IsMask)
		{
			return;
		}
		ulong num = 0uL;
		int num2 = 0;
		if (0 < variantes.Items.Count)
		{
			do
			{
				if (variantes.Items[num2].Checked)
				{
					ulong num3 = (ulong)num2;
					ulong num4;
					if (num3 == 0)
					{
						num4 = 1uL;
					}
					else
					{
						ulong num5 = 2uL;
						int num6 = 1;
						if (1 < num3)
						{
							do
							{
								num5 *= 2;
								num6++;
							}
							while ((ulong)num6 < num3);
						}
						num4 = num5;
					}
					num += num4;
				}
				num2++;
			}
			while (num2 < variantes.Items.Count);
		}
		norefresh = true;
		decimal value = num;
		txtMask.Value = value;
		norefresh = false;
	}

	private void ListBoxWindow_Shown(object sender, EventArgs e)
	{
		Loaded = true;
		norefresh = false;
	}

	private void txtMask_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void txtMask_KeyUp(object sender, KeyEventArgs e)
	{
		RefreshCheckBoxes();
	}

	private void cmdAll_Click(object sender, EventArgs e)
	{
		norefresh = true;
		int num = variantes.Items.Count - 1;
		if (num >= 0)
		{
			do
			{
				variantes.Items[num].Checked = true;
				num--;
			}
			while (num >= 0);
		}
		norefresh = false;
		RefreshMask();
	}

	private void cmdNone_Click(object sender, EventArgs e)
	{
		norefresh = true;
		int num = variantes.Items.Count - 1;
		if (num >= 0)
		{
			do
			{
				variantes.Items[num].Checked = false;
				num--;
			}
			while (num >= 0);
		}
		norefresh = false;
		RefreshMask();
	}

	private void cmdCancel_Click_1(object sender, EventArgs e)
	{
		Close();
	}

	private void ListBoxWindow_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void variantes_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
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
