using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class OperationsByID : Form
{
	private CommonStorage CStorage;

	private eListCollection eLC;

	private SettingsClass Settings;

	public string[] result;

	private TextBox txtIDs;

	private ComboBox cmbIDVariantes;

	private ComboBox cmbListsVariantes;

	private TextBox txtListsindices;

	private RadioButton optDeleteItems;

	private RadioButton optSelectItems;

	private GroupBox grpAction;

	private RadioButton optAddItemsToSearchResult;

	private ToolTip toolTip;

	private Button cmdCancel;

	private Button cmdOk;

	private IContainer components;

	public OperationsByID(eListCollection ref_eLC, CommonStorage ref_CStorage, int SelectedList)
	{
		try
		{
			InitializeComponent();
			CStorage = ref_CStorage;
			Settings = CommonStorage.Profile;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			eLC = ref_eLC;
			Settings.DefaultSection = "OperationsByID";
			string settingName = "Action";
			switch (Settings.GetSetting(settingName, 0, int.MinValue, int.MaxValue))
			{
			case 0:
				optSelectItems.Checked = true;
				break;
			case 1:
				optAddItemsToSearchResult.Checked = true;
				break;
			case 2:
				optDeleteItems.Checked = true;
				break;
			}
			string settingName2 = "cmbListsVariantes";
			int setting = Settings.GetSetting(settingName2, 0, int.MinValue, int.MaxValue);
			cmbListsVariantes.SelectedIndex = setting;
			string settingName3 = "cmbIDVariantes";
			int setting2 = Settings.GetSetting(settingName3, 0, int.MinValue, int.MaxValue);
			cmbIDVariantes.SelectedIndex = setting2;
			Settings.DefaultSection = "Main";
			if (SelectedList > -1)
			{
				int num = SelectedList;
				txtListsindices.Text = num.ToString();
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
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OperationsByID));
		this.cmdCancel = new System.Windows.Forms.Button();
		this.cmdOk = new System.Windows.Forms.Button();
		this.txtIDs = new System.Windows.Forms.TextBox();
		this.cmbIDVariantes = new System.Windows.Forms.ComboBox();
		this.cmbListsVariantes = new System.Windows.Forms.ComboBox();
		this.txtListsindices = new System.Windows.Forms.TextBox();
		this.optDeleteItems = new System.Windows.Forms.RadioButton();
		this.optSelectItems = new System.Windows.Forms.RadioButton();
		this.grpAction = new System.Windows.Forms.GroupBox();
		this.optAddItemsToSearchResult = new System.Windows.Forms.RadioButton();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.grpAction.SuspendLayout();
		base.SuspendLayout();
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(328, 128);
		this.cmdCancel.Location = location;
		this.cmdCancel.Name = "cmdCancel";
		System.Drawing.Size size = new System.Drawing.Size(308, 38);
		this.cmdCancel.Size = size;
		this.cmdCancel.TabIndex = 33;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel [Esc]";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdOk.AutoSize = true;
		this.cmdOk.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdOk.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOk.Image = (System.Drawing.Image)resources.GetObject("cmdOk.Image");
		this.cmdOk.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(3, 128);
		this.cmdOk.Location = location2;
		this.cmdOk.Name = "cmdOk";
		System.Drawing.Size size2 = new System.Drawing.Size(318, 38);
		this.cmdOk.Size = size2;
		this.cmdOk.TabIndex = 0;
		this.cmdOk.TabStop = false;
		this.cmdOk.Text = "Accept [Enter]";
		this.cmdOk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdOk.UseVisualStyleBackColor = true;
		this.cmdOk.Click += new System.EventHandler(cmdok_Click);
		System.Drawing.Point location3 = new System.Drawing.Point(337, 12);
		this.txtIDs.Location = location3;
		this.txtIDs.MaxLength = 2000000000;
		this.txtIDs.Name = "txtIDs";
		System.Drawing.Size size3 = new System.Drawing.Size(296, 22);
		this.txtIDs.Size = size3;
		this.txtIDs.TabIndex = 58;
		this.cmbIDVariantes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbIDVariantes.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbIDVariantes.FormattingEnabled = true;
		object[] items = new object[2] { "Work with ID list (comma separated):", "Work with ID ranges (e.g., 10-20):" };
		this.cmbIDVariantes.Items.AddRange(items);
		System.Drawing.Point location4 = new System.Drawing.Point(4, 12);
		this.cmbIDVariantes.Location = location4;
		this.cmbIDVariantes.Name = "cmbIDVariantes";
		System.Drawing.Size size4 = new System.Drawing.Size(327, 25);
		this.cmbIDVariantes.Size = size4;
		this.cmbIDVariantes.TabIndex = 63;
		this.cmbListsVariantes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbListsVariantes.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbListsVariantes.FormattingEnabled = true;
		object[] items2 = new object[3] { "Search ID in all lists", "Search ID only in lists with items", "Search only in specified lists (comma separated):" };
		this.cmbListsVariantes.Items.AddRange(items2);
		System.Drawing.Point location5 = new System.Drawing.Point(4, 43);
		this.cmbListsVariantes.Location = location5;
		this.cmbListsVariantes.Name = "cmbListsVariantes";
		System.Drawing.Size size5 = new System.Drawing.Size(327, 25);
		this.cmbListsVariantes.Size = size5;
		this.cmbListsVariantes.TabIndex = 64;
		this.cmbListsVariantes.SelectedIndexChanged += new System.EventHandler(cmbListsVariantes_SelectedIndexChanged);
		System.Drawing.Point location6 = new System.Drawing.Point(337, 43);
		this.txtListsindices.Location = location6;
		this.txtListsindices.Name = "txtListsindices";
		System.Drawing.Size size6 = new System.Drawing.Size(296, 22);
		this.txtListsindices.Size = size6;
		this.txtListsindices.TabIndex = 65;
		this.optDeleteItems.AutoSize = true;
		this.optDeleteItems.Checked = true;
		System.Drawing.Point location7 = new System.Drawing.Point(527, 19);
		this.optDeleteItems.Location = location7;
		this.optDeleteItems.Name = "optDeleteItems";
		System.Drawing.Size size7 = new System.Drawing.Size(67, 17);
		this.optDeleteItems.Size = size7;
		this.optDeleteItems.TabIndex = 66;
		this.optDeleteItems.TabStop = true;
		this.optDeleteItems.Text = "Delete";
		this.optDeleteItems.UseVisualStyleBackColor = true;
		this.optSelectItems.AutoSize = true;
		System.Drawing.Point location8 = new System.Drawing.Point(38, 19);
		this.optSelectItems.Location = location8;
		this.optSelectItems.Name = "optSelectItems";
		System.Drawing.Size size8 = new System.Drawing.Size(220, 17);
		this.optSelectItems.Size = size8;
		this.optSelectItems.TabIndex = 67;
		this.optSelectItems.Text = "Select elements in main window";
		this.optSelectItems.UseVisualStyleBackColor = true;
		this.optSelectItems.Click += new System.EventHandler(optSelectItems_Click);
		System.Windows.Forms.RadioButton value = this.optAddItemsToSearchResult;
		this.grpAction.Controls.Add(value);
		System.Windows.Forms.RadioButton value2 = this.optSelectItems;
		this.grpAction.Controls.Add(value2);
		System.Windows.Forms.RadioButton value3 = this.optDeleteItems;
		this.grpAction.Controls.Add(value3);
		System.Drawing.Point location9 = new System.Drawing.Point(4, 75);
		this.grpAction.Location = location9;
		this.grpAction.Name = "grpAction";
		System.Drawing.Size size9 = new System.Drawing.Size(630, 47);
		this.grpAction.Size = size9;
		this.grpAction.TabIndex = 68;
		this.grpAction.TabStop = false;
		this.grpAction.Text = "Action with found elements";
		this.optAddItemsToSearchResult.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(267, 19);
		this.optAddItemsToSearchResult.Location = location10;
		this.optAddItemsToSearchResult.Name = "optAddItemsToSearchResult";
		System.Drawing.Size size10 = new System.Drawing.Size(243, 17);
		this.optAddItemsToSearchResult.Size = size10;
		this.optAddItemsToSearchResult.TabIndex = 68;
		this.optAddItemsToSearchResult.Text = "Add elements to search results";
		this.optAddItemsToSearchResult.UseVisualStyleBackColor = true;
		base.AcceptButton = this.cmdOk;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdCancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(639, 168);
		base.ClientSize = clientSize;
		System.Windows.Forms.GroupBox value4 = this.grpAction;
		base.Controls.Add(value4);
		System.Windows.Forms.TextBox value5 = this.txtListsindices;
		base.Controls.Add(value5);
		System.Windows.Forms.ComboBox value6 = this.cmbListsVariantes;
		base.Controls.Add(value6);
		System.Windows.Forms.ComboBox value7 = this.cmbIDVariantes;
		base.Controls.Add(value7);
		System.Windows.Forms.TextBox value8 = this.txtIDs;
		base.Controls.Add(value8);
		System.Windows.Forms.Button value9 = this.cmdCancel;
		base.Controls.Add(value9);
		System.Windows.Forms.Button value10 = this.cmdOk;
		base.Controls.Add(value10);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "OperationsByID";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Work with elements by ID";
		this.grpAction.ResumeLayout(false);
		this.grpAction.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
			return;
		}
		if (optSelectItems.Checked)
		{
			Settings.SaveSetting("OperationsByID", "Action", "0");
		}
		else if (optAddItemsToSearchResult.Checked)
		{
			Settings.SaveSetting("OperationsByID", "Action", "1");
		}
		else if (optDeleteItems.Checked)
		{
			Settings.SaveSetting("OperationsByID", "Action", "2");
		}
		string settingName = "cmbIDVariantes";
		string section = "OperationsByID";
		Settings.SaveSetting(section, settingName, cmbIDVariantes.SelectedIndex);
		string settingName2 = "cmbListsVariantes";
		string section2 = "OperationsByID";
		Settings.SaveSetting(section2, settingName2, cmbListsVariantes.SelectedIndex);
		int[] array = null;
		int[] array2 = null;
		if (string.IsNullOrEmpty(txtIDs.Text))
		{
			GC.KeepAlive(this);
			return;
		}
		try
		{
			string value = ",";
			if (txtIDs.Text.Contains(value))
			{
				cmbIDVariantes.SelectedIndex = 0;
			}
			else
			{
				string value2 = "-";
				if (txtIDs.Text.Contains(value2))
				{
					cmbIDVariantes.SelectedIndex = 1;
				}
				else
				{
					cmbIDVariantes.SelectedIndex = 0;
				}
			}
			array = global::RSGlobal.RSGlobal.TryParseInts(txtIDs.Text);
			switch (cmbListsVariantes.SelectedIndex)
			{
			case 2:
				array2 = eLC.ParseLists(txtListsindices.Text);
				break;
			case 1:
				array2 = eLC.MattersLists;
				break;
			case 0:
			{
				int endval = (int)((nint)eLC.Lists.LongLength - 1);
				array2 = global::RSGlobal.RSGlobal.IntArray(0, endval, 1);
				break;
			}
			}
		}
		catch (Exception)
		{
		}
		if (array2 != null && array2.Length != 0)
		{
			if (optSelectItems.Checked && (nint)array2.LongLength > 1)
			{
				TextStorage.TEXTS.ShowErrorMessage(143);
				GC.KeepAlive(this);
				return;
			}
			object[] vars2 = new object[0];
			eLC.ActionsHistory.SubStagesBegin(-1, null, 146, vars2);
			List<ITEMPOS> list = new List<ITEMPOS>(50);
			int num = 0;
			int num2 = 0;
			if (0 < (nint)array2.LongLength)
			{
				do
				{
					int num3 = array2[num2];
					eListCollection eListCollection2 = eLC;
					if (num3 != eListCollection2.ConversationListIndex && num3 >= 0 && num3 <= (nint)eListCollection2.Lists.LongLength - 1)
					{
						int num4 = 0;
						if (0 < eListCollection2.GetItemsCount(num3))
						{
							do
							{
								int value3 = eLC.getid(num3, num4);
								if (array != null && array.Length != 0 && Array.IndexOf(array, value3) > -1)
								{
									if (optDeleteItems.Checked)
									{
										int[] itemsindices = new int[1] { num4 };
										eLC.ActionsHistory.stDeleteItems(num3, itemsindices);
										eLC.RemoveItem(num3, num4);
										eLC.ActionsHistory.Complete();
										num++;
										num4--;
									}
									else
									{
										list.Add(new ITEMPOS(num3, num4));
										num++;
									}
								}
								num4++;
							}
							while (num4 < eLC.GetItemsCount(num3));
						}
					}
					num2++;
				}
				while (num2 < (nint)array2.LongLength);
			}
			eLC.ActionsHistory.SubStagesComplete(-1, null);
			if (optDeleteItems.Checked)
			{
				object[] vars3 = new object[1] { num };
				TextStorage.TEXTS.ShowMessage(144, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars3);
			}
			else if (optSelectItems.Checked)
			{
				CommonStorage.iData = 1;
				CommonStorage.oData = list;
				object[] vars4 = new object[1] { num };
				TextStorage.TEXTS.ShowMessage(145, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars4);
			}
			else if (optAddItemsToSearchResult != null)
			{
				CommonStorage.iData = 2;
				CommonStorage.oData = list;
				object[] vars5 = new object[1] { num };
				TextStorage.TEXTS.ShowMessage(145, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars5);
			}
			base.DialogResult = DialogResult.OK;
			Close();
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(142);
			GC.KeepAlive(this);
		}
	}

	private void cmbListsVariantes_SelectedIndexChanged(object sender, EventArgs e)
	{
		byte b = ((cmbListsVariantes.SelectedIndex == 2) ? ((byte)1) : ((byte)0));
		txtListsindices.Enabled = b != 0;
		GC.KeepAlive(this);
	}

	private void optSelectItems_Click(object sender, EventArgs e)
	{
		cmbListsVariantes.SelectedIndex = 2;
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
