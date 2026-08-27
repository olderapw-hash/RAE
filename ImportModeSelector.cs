using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class ImportModeSelector : Form
{
	private CommonStorage CStorage;

	private Button cmdCancel;

	private Button cmdAccept;

	private Label lblText;

	private RadioButton optReplaceTheExistingItem;

	private RadioButton optSetUniqueIDForNewItemAndAddIt;

	private RadioButton optSkipNewItem;

	private RadioButton optAddNewItem;

	public Container components;

	public ImportModeSelector(CommonStorage CStorage)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			string text = TextStorage.TEXTS._GetText(502, 0, null);
			Text = text;
			string text2 = TextStorage.TEXTS._GetText(503, 0, null);
			lblText.Text = text2;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportModeSelector));
		this.cmdCancel = new System.Windows.Forms.Button();
		this.cmdAccept = new System.Windows.Forms.Button();
		this.lblText = new System.Windows.Forms.Label();
		this.optReplaceTheExistingItem = new System.Windows.Forms.RadioButton();
		this.optSetUniqueIDForNewItemAndAddIt = new System.Windows.Forms.RadioButton();
		this.optSkipNewItem = new System.Windows.Forms.RadioButton();
		this.optAddNewItem = new System.Windows.Forms.RadioButton();
		base.SuspendLayout();
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCancel.Location = new System.Drawing.Point(201, 118);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(191, 38);
		this.cmdCancel.TabIndex = 35;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel [Esc]";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdAccept.AutoSize = true;
		this.cmdAccept.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdAccept.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAccept.Image = (System.Drawing.Image)resources.GetObject("cmdAccept.Image");
		this.cmdAccept.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAccept.Location = new System.Drawing.Point(4, 118);
		this.cmdAccept.Name = "cmdAccept";
		this.cmdAccept.Size = new System.Drawing.Size(191, 38);
		this.cmdAccept.TabIndex = 34;
		this.cmdAccept.TabStop = false;
		this.cmdAccept.Text = "OK [Enter]";
		this.cmdAccept.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAccept.UseVisualStyleBackColor = true;
		this.cmdAccept.Click += new System.EventHandler(cmdAccept_Click);
		this.lblText.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblText.Location = new System.Drawing.Point(5, -2);
		this.lblText.Name = "lblText";
		this.lblText.Size = new System.Drawing.Size(388, 44);
		this.lblText.TabIndex = 36;
		this.lblText.Text = "Some items already exist. Select the action to be taken if the imported item already exists:";
		this.lblText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.optReplaceTheExistingItem.AutoSize = true;
		this.optReplaceTheExistingItem.Checked = true;
		this.optReplaceTheExistingItem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optReplaceTheExistingItem.Location = new System.Drawing.Point(21, 38);
		this.optReplaceTheExistingItem.Name = "optReplaceTheExistingItem";
		this.optReplaceTheExistingItem.Size = new System.Drawing.Size(156, 19);
		this.optReplaceTheExistingItem.TabIndex = 37;
		this.optReplaceTheExistingItem.TabStop = true;
		this.optReplaceTheExistingItem.Text = "Replace the existing item";
		this.optReplaceTheExistingItem.UseVisualStyleBackColor = true;
		this.optSetUniqueIDForNewItemAndAddIt.AutoSize = true;
		this.optSetUniqueIDForNewItemAndAddIt.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSetUniqueIDForNewItemAndAddIt.Location = new System.Drawing.Point(21, 93);
		this.optSetUniqueIDForNewItemAndAddIt.Name = "optSetUniqueIDForNewItemAndAddIt";
		this.optSetUniqueIDForNewItemAndAddIt.Size = new System.Drawing.Size(234, 19);
		this.optSetUniqueIDForNewItemAndAddIt.TabIndex = 38;
		this.optSetUniqueIDForNewItemAndAddIt.Text = "Set a unique id for new items and add it";
		this.optSetUniqueIDForNewItemAndAddIt.UseVisualStyleBackColor = true;
		this.optSkipNewItem.AutoSize = true;
		this.optSkipNewItem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optSkipNewItem.Location = new System.Drawing.Point(21, 56);
		this.optSkipNewItem.Name = "optSkipNewItem";
		this.optSkipNewItem.Size = new System.Drawing.Size(99, 19);
		this.optSkipNewItem.TabIndex = 39;
		this.optSkipNewItem.Text = "Skip new item";
		this.optSkipNewItem.UseVisualStyleBackColor = true;
		this.optAddNewItem.AutoSize = true;
		this.optAddNewItem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.optAddNewItem.Location = new System.Drawing.Point(21, 75);
		this.optAddNewItem.Name = "optAddNewItem";
		this.optAddNewItem.Size = new System.Drawing.Size(99, 19);
		this.optAddNewItem.TabIndex = 40;
		this.optAddNewItem.Text = "Add new item";
		this.optAddNewItem.UseVisualStyleBackColor = true;
		base.AcceptButton = this.cmdAccept;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.cmdCancel;
		base.ClientSize = new System.Drawing.Size(397, 161);
		base.Controls.Add(this.optAddNewItem);
		base.Controls.Add(this.optSkipNewItem);
		base.Controls.Add(this.optSetUniqueIDForNewItemAndAddIt);
		base.Controls.Add(this.optReplaceTheExistingItem);
		base.Controls.Add(this.lblText);
		base.Controls.Add(this.cmdCancel);
		base.Controls.Add(this.cmdAccept);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ImportModeSelector";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select Replace Mode";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdAccept_Click(object sender, EventArgs e)
	{
		if (optReplaceTheExistingItem.Checked)
		{
			CommonStorage.iData = 1;
		}
		else if (optSkipNewItem.Checked)
		{
			CommonStorage.iData = 2;
		}
		else if (optAddNewItem.Checked)
		{
			CommonStorage.iData = 3;
		}
		else if (optSetUniqueIDForNewItemAndAddIt.Checked)
		{
			CommonStorage.iData = 4;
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
