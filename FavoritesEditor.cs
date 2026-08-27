using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class FavoritesEditor : Form
{
	private eListCollection eLC;

	private Button cmdPaste;

	private ComboBox listsb;

	private CommonStorage CStorage;

	private Button cmdcancel;

	private Button cmdok;

	private TextBox txtFavorites;

	public Container components;

	public FavoritesEditor(eListCollection ref_eLC, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			CStorage = ref_CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			eLC = ref_eLC;
			int num = 0;
			if (0 < (nint)ref_eLC.Lists.LongLength)
			{
				do
				{
					eListCollection eListCollection2 = eLC;
					if (num != eListCollection2.ConversationListIndex)
					{
						eList eList2 = eListCollection2.Lists[num];
						string text = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
						string text2 = ")";
						string text3 = " (";
						string text4 = "]: ";
						string text5 = "[";
						listsb.Items.Add(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text5 + num, text4), text), text3), eListCollection2.GetItemsCount(num)), text2));
					}
					else
					{
						string item = TextStorage.TEXTS._GetText(76, 0, null);
						listsb.Items.Add(item);
					}
					num++;
				}
				while (num < (nint)eLC.Lists.LongLength);
			}
			listsb.SelectedIndex = 0;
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

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FavoritesEditor));
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdok = new System.Windows.Forms.Button();
		this.txtFavorites = new System.Windows.Forms.TextBox();
		this.cmdPaste = new System.Windows.Forms.Button();
		this.listsb = new System.Windows.Forms.ComboBox();
		base.SuspendLayout();
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdcancel.Location = new System.Drawing.Point(187, 493);
		this.cmdcancel.Name = "cmdcancel";
		this.cmdcancel.Size = new System.Drawing.Size(177, 38);
		this.cmdcancel.TabIndex = 35;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdok.AutoSize = true;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = (System.Drawing.Image)resources.GetObject("cmdok.Image");
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdok.Location = new System.Drawing.Point(4, 493);
		this.cmdok.Name = "cmdok";
		this.cmdok.Size = new System.Drawing.Size(177, 38);
		this.cmdok.TabIndex = 34;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Save [Enter]";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.txtFavorites.AcceptsReturn = true;
		this.txtFavorites.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtFavorites.Location = new System.Drawing.Point(4, 38);
		this.txtFavorites.Multiline = true;
		this.txtFavorites.Name = "txtFavorites";
		this.txtFavorites.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.txtFavorites.Size = new System.Drawing.Size(360, 449);
		this.txtFavorites.TabIndex = 36;
		this.cmdPaste.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdPaste.Location = new System.Drawing.Point(285, 6);
		this.cmdPaste.Name = "cmdPaste";
		this.cmdPaste.Size = new System.Drawing.Size(79, 26);
		this.cmdPaste.TabIndex = 54;
		this.cmdPaste.Text = "Paste";
		this.cmdPaste.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdPaste.UseVisualStyleBackColor = true;
		this.cmdPaste.Click += new System.EventHandler(cmdPasteList_Click);
		this.listsb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.listsb.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.listsb.FormattingEnabled = true;
		this.listsb.Location = new System.Drawing.Point(4, 7);
		this.listsb.Name = "listsb";
		this.listsb.Size = new System.Drawing.Size(277, 25);
		this.listsb.TabIndex = 53;
		base.AcceptButton = this.cmdok;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.CancelButton = this.cmdcancel;
		base.ClientSize = new System.Drawing.Size(368, 536);
		base.Controls.Add(this.cmdPaste);
		base.Controls.Add(this.listsb);
		base.Controls.Add(this.txtFavorites);
		base.Controls.Add(this.cmdcancel);
		base.Controls.Add(this.cmdok);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FavoritesEditor";
		base.ShowIcon = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Favorite editor";
		base.TopMost = true;
		base.Shown += new System.EventHandler(FavoritesEditor_Shown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		CommonStorage.sData = txtFavorites.Text;
		GC.KeepAlive(this);
	}

	private void cmdPasteList_Click(object sender, EventArgs e)
	{
		int selectionStart = txtFavorites.SelectionStart;
		string text = txtFavorites.Text;
		int selectedIndex = listsb.SelectedIndex;
		eList eList2 = eLC.Lists[selectedIndex];
		string text2 = ((!global::RSGlobal.RSGlobal.SHOW_UNIVERSAL_NAMES) ? eList2.ListName : eList2.uListName);
		string text3 = "\r\n";
		TextBox textBox = txtFavorites;
		txtFavorites.Text = text.Insert(textBox.SelectionStart, string.Concat(text3 + text2, text3));
		int selectionStart2 = selectionStart + listsb.SelectedIndex.ToString().Length + 4;
		txtFavorites.SelectionStart = selectionStart2;
		txtFavorites.Focus();
		GC.KeepAlive(this);
	}

	private void FavoritesEditor_Shown(object sender, EventArgs e)
	{
		txtFavorites.Text = CommonStorage.sData;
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
