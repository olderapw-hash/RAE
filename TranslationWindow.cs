using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class TranslationWindow : Form
{
	public eListCollection eLC;

	public ITEMS_COLLECTION Items;

	public bool bAbort;

	private ComboBox cmbFrom;

	private Label lblCurrentLang;

	private Label lblDestinationLang;

	private ComboBox cmbTo;

	private ProgressBar progressBar1;

	private Button cmdcancel;

	private Button cmdStart;

	private IContainer components;

	private Button cmdExchange;

	private ToolTip toolTip;

	private StatusStrip statusStrip1;

	private ToolStripStatusLabel status;

	private CheckBox chkTranslateItemDesc;

	public TranslationWindow(eListCollection eLC, ITEMS_COLLECTION Items)
	{
		try
		{
			InitializeComponent();
			this.eLC = eLC;
			this.Items = Items;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TranslationWindow));
		this.cmbFrom = new System.Windows.Forms.ComboBox();
		this.lblCurrentLang = new System.Windows.Forms.Label();
		this.lblDestinationLang = new System.Windows.Forms.Label();
		this.cmbTo = new System.Windows.Forms.ComboBox();
		this.progressBar1 = new System.Windows.Forms.ProgressBar();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdStart = new System.Windows.Forms.Button();
		this.cmdExchange = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.statusStrip1 = new System.Windows.Forms.StatusStrip();
		this.status = new System.Windows.Forms.ToolStripStatusLabel();
		this.chkTranslateItemDesc = new System.Windows.Forms.CheckBox();
		this.statusStrip1.SuspendLayout();
		base.SuspendLayout();
		this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFrom.Font = new System.Drawing.Font("Segoe UI", 9.75f);
		this.cmbFrom.FormattingEnabled = true;
		System.Drawing.Point location = new System.Drawing.Point(131, 6);
		this.cmbFrom.Location = location;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(4);
		this.cmbFrom.Margin = margin;
		this.cmbFrom.Name = "cmbFrom";
		System.Drawing.Size size = new System.Drawing.Size(414, 44);
		this.cmbFrom.Size = size;
		this.cmbFrom.TabIndex = 2;
		System.Drawing.Point location2 = new System.Drawing.Point(0, 9);
		this.lblCurrentLang.Location = location2;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.lblCurrentLang.Margin = margin2;
		this.lblCurrentLang.Name = "lblCurrentLang";
		System.Drawing.Size size2 = new System.Drawing.Size(131, 17);
		this.lblCurrentLang.Size = size2;
		this.lblCurrentLang.TabIndex = 3;
		this.lblCurrentLang.Text = "Current language:";
		this.lblCurrentLang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location3 = new System.Drawing.Point(0, 40);
		this.lblDestinationLang.Location = location3;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(4, 0, 4, 0);
		this.lblDestinationLang.Margin = margin3;
		this.lblDestinationLang.Name = "lblDestinationLang";
		System.Drawing.Size size3 = new System.Drawing.Size(131, 17);
		this.lblDestinationLang.Size = size3;
		this.lblDestinationLang.TabIndex = 5;
		this.lblDestinationLang.Text = "Required language:";
		this.lblDestinationLang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTo.Font = new System.Drawing.Font("Segoe UI", 9.75f);
		this.cmbTo.FormattingEnabled = true;
		System.Drawing.Point location4 = new System.Drawing.Point(131, 37);
		this.cmbTo.Location = location4;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(4);
		this.cmbTo.Margin = margin4;
		this.cmbTo.Name = "cmbTo";
		System.Drawing.Size size4 = new System.Drawing.Size(414, 44);
		this.cmbTo.Size = size4;
		this.cmbTo.TabIndex = 4;
		System.Drawing.Point location5 = new System.Drawing.Point(8, 69);
		this.progressBar1.Location = location5;
		this.progressBar1.Name = "progressBar1";
		System.Drawing.Size size5 = new System.Drawing.Size(569, 23);
		this.progressBar1.Size = size5;
		this.progressBar1.TabIndex = 40;
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location6 = new System.Drawing.Point(7, 160);
		this.cmdcancel.Location = location6;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size6 = new System.Drawing.Size(570, 46);
		this.cmdcancel.Size = size6;
		this.cmdcancel.TabIndex = 42;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel [Esc]";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdStart.AutoSize = true;
		this.cmdStart.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdStart.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdStart.Image = (System.Drawing.Image)resources.GetObject("cmdStart.Image");
		this.cmdStart.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location7 = new System.Drawing.Point(7, 127);
		this.cmdStart.Location = location7;
		this.cmdStart.Name = "cmdStart";
		System.Drawing.Size size7 = new System.Drawing.Size(570, 46);
		this.cmdStart.Size = size7;
		this.cmdStart.TabIndex = 41;
		this.cmdStart.TabStop = false;
		this.cmdStart.Text = "Start [Enter]";
		this.cmdStart.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdStart.UseVisualStyleBackColor = true;
		this.cmdStart.Click += new System.EventHandler(cmdStart_Click);
		this.cmdExchange.AutoSize = true;
		this.cmdExchange.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdExchange.Image = (System.Drawing.Image)resources.GetObject("cmdExchange.Image");
		System.Drawing.Point location8 = new System.Drawing.Point(552, 5);
		this.cmdExchange.Location = location8;
		this.cmdExchange.Name = "cmdExchange";
		System.Drawing.Size size8 = new System.Drawing.Size(25, 57);
		this.cmdExchange.Size = size8;
		this.cmdExchange.TabIndex = 43;
		this.cmdExchange.TabStop = false;
		this.cmdExchange.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdExchange, "Swap");
		this.cmdExchange.UseVisualStyleBackColor = true;
		this.cmdExchange.Click += new System.EventHandler(cmdExchange_Click);
		System.Drawing.Size imageScalingSize = new System.Drawing.Size(32, 32);
		this.statusStrip1.ImageScalingSize = imageScalingSize;
		System.Windows.Forms.ToolStripItem[] toolStripItems = new System.Windows.Forms.ToolStripItem[1] { this.status };
		this.statusStrip1.Items.AddRange(toolStripItems);
		System.Drawing.Point location9 = new System.Drawing.Point(0, 195);
		this.statusStrip1.Location = location9;
		this.statusStrip1.Name = "statusStrip1";
		System.Drawing.Size size9 = new System.Drawing.Size(586, 22);
		this.statusStrip1.Size = size9;
		this.statusStrip1.TabIndex = 44;
		this.statusStrip1.Text = "statusStrip1";
		this.status.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.status.Name = "status";
		System.Drawing.Size size10 = new System.Drawing.Size(0, 12);
		this.status.Size = size10;
		this.chkTranslateItemDesc.Appearance = System.Windows.Forms.Appearance.Button;
		this.chkTranslateItemDesc.Checked = true;
		this.chkTranslateItemDesc.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkTranslateItemDesc.Image = (System.Drawing.Image)resources.GetObject("chkTranslateItemDesc.Image");
		this.chkTranslateItemDesc.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location10 = new System.Drawing.Point(8, 98);
		this.chkTranslateItemDesc.Location = location10;
		this.chkTranslateItemDesc.Name = "chkTranslateItemDesc";
		System.Drawing.Size size11 = new System.Drawing.Size(569, 28);
		this.chkTranslateItemDesc.Size = size11;
		this.chkTranslateItemDesc.TabIndex = 45;
		this.chkTranslateItemDesc.Text = "Translate item descriptions (item_ext_desc.txt)";
		this.chkTranslateItemDesc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.chkTranslateItemDesc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.chkTranslateItemDesc.UseVisualStyleBackColor = true;
		base.AcceptButton = this.cmdStart;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(14f, 36f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(586, 217);
		base.ClientSize = clientSize;
		System.Windows.Forms.CheckBox value = this.chkTranslateItemDesc;
		base.Controls.Add(value);
		System.Windows.Forms.StatusStrip value2 = this.statusStrip1;
		base.Controls.Add(value2);
		System.Windows.Forms.Button value3 = this.cmdExchange;
		base.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdcancel;
		base.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdStart;
		base.Controls.Add(value5);
		System.Windows.Forms.ProgressBar value6 = this.progressBar1;
		base.Controls.Add(value6);
		System.Windows.Forms.Label value7 = this.lblDestinationLang;
		base.Controls.Add(value7);
		System.Windows.Forms.ComboBox value8 = this.cmbTo;
		base.Controls.Add(value8);
		System.Windows.Forms.Label value9 = this.lblCurrentLang;
		base.Controls.Add(value9);
		System.Windows.Forms.ComboBox value10 = this.cmbFrom;
		base.Controls.Add(value10);
		this.Font = new System.Drawing.Font("Segoe UI", 9.75f);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(4);
		base.Margin = margin5;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "TranslationWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Items Translator";
		base.Load += new System.EventHandler(TranslationWindow_Load);
		this.statusStrip1.ResumeLayout(false);
		this.statusStrip1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdStart_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(cmbFrom.Text) && !string.IsNullOrEmpty(cmbTo.Text))
		{
			ComboBox comboBox = cmbFrom;
			string settingName = "From";
			string section = "TranslationWindow";
			CommonStorage.Profile.SaveSetting(section, settingName, comboBox.Text);
			ComboBox comboBox2 = cmbTo;
			string settingName2 = "To";
			string section2 = "TranslationWindow";
			CommonStorage.Profile.SaveSetting(section2, settingName2, comboBox2.Text);
			int num = 0;
			List<vITEMPOS>.Enumerator enumerator = Items.GetListOfItems().GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					vITEMPOS current = enumerator.Current;
					object[] array = new object[2];
					num++;
					array[0] = num;
					array[1] = Items.Count;
					string text = TextStorage.TEXTS._GetText(519, 0, array);
					status.Text = text;
					int count = Items.Count;
					int value;
					if (num > 0)
					{
						if (count <= 0)
						{
							value = 100;
						}
						else
						{
							int num2 = 1 - (int)((double)num / (double)count * -99.0);
							num2 = ((num2 > 100) ? 100 : num2);
							value = num2;
						}
					}
					else
					{
						value = 0;
					}
					progressBar1.Value = value;
					Application.DoEvents();
					if (bAbort)
					{
						break;
					}
					CheckBox checkBox = chkTranslateItemDesc;
					ComboBox comboBox3 = cmbTo;
					ComboBox comboBox4 = cmbFrom;
					eLC.TranslateItem(current, comboBox4.SelectedIndex, comboBox3.SelectedIndex, checkBox.Checked);
				}
				while (enumerator.MoveNext());
			}
			GC.KeepAlive(this);
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void cmdExchange_Click(object sender, EventArgs e)
	{
		string text = cmbFrom.Text;
		cmbFrom.Text = cmbTo.Text;
		cmbTo.Text = text;
		GC.KeepAlive(this);
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		bAbort = true;
		Close();
	}

	private void TranslationWindow_Load(object sender, EventArgs e)
	{
		UniversalTranslator.YandexApiKey = CommonStorage.AParams.YandexApiKey;
		if (CommonStorage.License.Special.UseYandexTranslator || !string.IsNullOrWhiteSpace(CommonStorage.AParams.YandexApiKey))
		{
			UniversalTranslator.SwitchTranslator(bUseYandex: true);
		}
		if (UniversalTranslator.Init())
		{
			string[] languagesNames = UniversalTranslator.GetLanguagesNames();
			ComboBox.ObjectCollection items = cmbFrom.Items;
			object[] items2 = languagesNames;
			items.AddRange(items2);
			ComboBox.ObjectCollection items3 = cmbTo.Items;
			items2 = languagesNames;
			items3.AddRange(items2);
			string text = "zh-CHS";
			string settingName = "From";
			string section = "TranslationWindow";
			cmbFrom.SelectedItem = CommonStorage.Profile.GetSetting(section, settingName, text);
			string prefix = CommonStorage.Texts.Lang.Prefix;
			string settingName2 = "To";
			string section2 = "TranslationWindow";
			cmbTo.SelectedItem = CommonStorage.Profile.GetSetting(section2, settingName2, prefix);
			if (cmbFrom.SelectedIndex == -1)
			{
				cmbFrom.SelectedIndex = UniversalTranslator.cn_index;
			}
			if (cmbTo.SelectedIndex == -1)
			{
				int selectedIndex = ((!(CommonStorage.Texts.Lang.Prefix == "ru")) ? UniversalTranslator.en_index : UniversalTranslator.ru_index);
				cmbTo.SelectedIndex = selectedIndex;
			}
		}
		else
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
