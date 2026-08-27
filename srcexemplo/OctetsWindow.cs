using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class OctetsWindow : Form
{
	private string Octets;

	private string XML;

	private string HTML;

	private eListCollection eLC;

	public CommonStorage CStorage;

	private int l;

	private ToolTip toolTip;

	private TextBox txtCreater;

	private Label lblCreator;

	private int[] itemsindices;

	private Button cmdCopyOctets;

	private Button cmdCopyAsHtml;

	private WebBrowser wb;

	private SettingsClass Settings;

	private Button cmdGenerate;

	private TextBox Result;

	private NumericUpDown Count;

	private Label lblItemsNum;

	private Button cmdCopyAsXml;

	private Button cmdCancel;

	private IContainer components;

	public OctetsWindow(CommonStorage CStorage, eListCollection ref_eLC, int ref_l, int[] ref_itemsindices)
	{
		try
		{
			InitializeComponent();
			TextStorage.TEXTS.SetFormLanguage(this, null);
			eLC = ref_eLC;
			l = ref_l;
			itemsindices = ref_itemsindices;
			SettingsClass settingsClass = (Settings = CommonStorage.Profile);
			string settingName = "Creater";
			string section = "OctetsWindow";
			string setting = settingsClass.GetSetting(section, settingName, "");
			txtCreater.Text = setting;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OctetsWindow));
		this.Result = new System.Windows.Forms.TextBox();
		this.Count = new System.Windows.Forms.NumericUpDown();
		this.lblItemsNum = new System.Windows.Forms.Label();
		this.cmdCopyAsXml = new System.Windows.Forms.Button();
		this.cmdCancel = new System.Windows.Forms.Button();
		this.cmdGenerate = new System.Windows.Forms.Button();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.txtCreater = new System.Windows.Forms.TextBox();
		this.lblCreator = new System.Windows.Forms.Label();
		this.cmdCopyOctets = new System.Windows.Forms.Button();
		this.cmdCopyAsHtml = new System.Windows.Forms.Button();
		this.wb = new System.Windows.Forms.WebBrowser();
		((System.ComponentModel.ISupportInitialize)this.Count).BeginInit();
		base.SuspendLayout();
		this.Result.AcceptsReturn = true;
		this.Result.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Result.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
		this.Result.Location = new System.Drawing.Point(2, 491);
		this.Result.MaxLength = 1000000;
		this.Result.Multiline = true;
		this.Result.Name = "Result";
		this.Result.ScrollBars = System.Windows.Forms.ScrollBars.Both;
		this.Result.Size = new System.Drawing.Size(861, 84);
		this.Result.TabIndex = 0;
		this.Count.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.Count.Location = new System.Drawing.Point(145, 581);
		this.Count.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.Count.Name = "Count";
		this.Count.Size = new System.Drawing.Size(109, 20);
		this.Count.TabIndex = 1;
		this.Count.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Count.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		this.lblItemsNum.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lblItemsNum.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblItemsNum.Location = new System.Drawing.Point(6, 584);
		this.lblItemsNum.Name = "lblItemsNum";
		this.lblItemsNum.Size = new System.Drawing.Size(136, 13);
		this.lblItemsNum.TabIndex = 2;
		this.lblItemsNum.Text = "Number of items:";
		this.lblItemsNum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCopyAsXml.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCopyAsXml.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdCopyAsXml.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCopyAsXml.Image = (System.Drawing.Image)resources.GetObject("cmdCopyAsXml.Image");
		this.cmdCopyAsXml.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCopyAsXml.Location = new System.Drawing.Point(2, 606);
		this.cmdCopyAsXml.Name = "cmdCopyAsXml";
		this.cmdCopyAsXml.Size = new System.Drawing.Size(201, 27);
		this.cmdCopyAsXml.TabIndex = 7;
		this.cmdCopyAsXml.TabStop = false;
		this.cmdCopyAsXml.Text = "Copy as XML";
		this.cmdCopyAsXml.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.toolTip.SetToolTip(this.cmdCopyAsXml, "Be careful! You can put the item in the preview, then the value in the <pos> tag will be changed to the nominal one.\r\nThe nominal items cannot be copied.");
		this.cmdCopyAsXml.UseVisualStyleBackColor = true;
		this.cmdCopyAsXml.Click += new System.EventHandler(cmdok_Click);
		this.cmdCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCancel.AutoSize = true;
		this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdCancel.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.cmdCancel.Image = (System.Drawing.Image)resources.GetObject("cmdCancel.Image");
		this.cmdCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCancel.Location = new System.Drawing.Point(695, 606);
		this.cmdCancel.Name = "cmdCancel";
		this.cmdCancel.Size = new System.Drawing.Size(170, 26);
		this.cmdCancel.TabIndex = 8;
		this.cmdCancel.TabStop = false;
		this.cmdCancel.Text = "Cancel";
		this.cmdCancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCancel.UseVisualStyleBackColor = true;
		this.cmdCancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdGenerate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdGenerate.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdGenerate.Image = (System.Drawing.Image)resources.GetObject("cmdGenerate.Image");
		this.cmdGenerate.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdGenerate.Location = new System.Drawing.Point(738, 579);
		this.cmdGenerate.Name = "cmdGenerate";
		this.cmdGenerate.Size = new System.Drawing.Size(127, 23);
		this.cmdGenerate.TabIndex = 9;
		this.cmdGenerate.Text = "Generate";
		this.cmdGenerate.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdGenerate.UseVisualStyleBackColor = true;
		this.cmdGenerate.Click += new System.EventHandler(cmdGenerate_Click);
		this.toolTip.AutoPopDelay = 10000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.txtCreater.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtCreater.Location = new System.Drawing.Point(339, 581);
		this.txtCreater.MaxLength = 127;
		this.txtCreater.Name = "txtCreater";
		this.txtCreater.Size = new System.Drawing.Size(393, 20);
		this.txtCreater.TabIndex = 10;
		this.toolTip.SetToolTip(this.txtCreater, "Creator of the item can be specified for non-standard items.");
		this.lblCreator.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.lblCreator.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblCreator.Location = new System.Drawing.Point(268, 584);
		this.lblCreator.Name = "lblCreator";
		this.lblCreator.Size = new System.Drawing.Size(66, 13);
		this.lblCreator.TabIndex = 11;
		this.lblCreator.Text = "Creator:";
		this.lblCreator.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCopyOctets.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCopyOctets.AutoSize = true;
		this.cmdCopyOctets.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCopyOctets.Image = (System.Drawing.Image)resources.GetObject("cmdCopyOctets.Image");
		this.cmdCopyOctets.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCopyOctets.Location = new System.Drawing.Point(209, 606);
		this.cmdCopyOctets.Name = "cmdCopyOctets";
		this.cmdCopyOctets.Size = new System.Drawing.Size(236, 27);
		this.cmdCopyOctets.TabIndex = 13;
		this.cmdCopyOctets.TabStop = false;
		this.cmdCopyOctets.Text = "Copy only octets";
		this.cmdCopyOctets.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCopyOctets.UseVisualStyleBackColor = true;
		this.cmdCopyOctets.Click += new System.EventHandler(cmdCopyOctets_Click);
		this.cmdCopyAsHtml.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdCopyAsHtml.AutoSize = true;
		this.cmdCopyAsHtml.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdCopyAsHtml.Image = (System.Drawing.Image)resources.GetObject("cmdCopyAsHtml.Image");
		this.cmdCopyAsHtml.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdCopyAsHtml.Location = new System.Drawing.Point(450, 606);
		this.cmdCopyAsHtml.Name = "cmdCopyAsHtml";
		this.cmdCopyAsHtml.Size = new System.Drawing.Size(236, 27);
		this.cmdCopyAsHtml.TabIndex = 14;
		this.cmdCopyAsHtml.TabStop = false;
		this.cmdCopyAsHtml.Text = "Copy as HTML";
		this.cmdCopyAsHtml.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdCopyAsHtml.UseVisualStyleBackColor = true;
		this.cmdCopyAsHtml.Click += new System.EventHandler(cmdCopyAsHtml_Click);
		this.wb.AllowNavigation = false;
		this.wb.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.wb.IsWebBrowserContextMenuEnabled = false;
		this.wb.Location = new System.Drawing.Point(0, 0);
		this.wb.MinimumSize = new System.Drawing.Size(20, 20);
		this.wb.Name = "wb";
		this.wb.Size = new System.Drawing.Size(868, 485);
		this.wb.TabIndex = 12;
		this.wb.Url = new System.Uri("about:blank", System.UriKind.Absolute);
		this.wb.WebBrowserShortcutsEnabled = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(868, 637);
		base.Controls.Add(this.wb);
		base.Controls.Add(this.cmdCopyAsHtml);
		base.Controls.Add(this.cmdCopyOctets);
		base.Controls.Add(this.lblCreator);
		base.Controls.Add(this.txtCreater);
		base.Controls.Add(this.cmdGenerate);
		base.Controls.Add(this.cmdCopyAsXml);
		base.Controls.Add(this.cmdCancel);
		base.Controls.Add(this.lblItemsNum);
		base.Controls.Add(this.Count);
		base.Controls.Add(this.Result);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MinimizeBox = false;
		base.Name = "OctetsWindow";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Octet's Generator";
		base.Shown += new System.EventHandler(OctetsWindow_Shown);
		((System.ComponentModel.ISupportInitialize)this.Count).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void cmdok_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.CtrlC(Result.Text);
		Close();
	}

	private void cmdGenerate_Click(object sender, EventArgs e)
	{
		GenerateXML();
	}

	private void OctetsWindow_Shown(object sender, EventArgs e)
	{
		wb.Document.BackColor = SpecialColors.ItemDark;
		Color white = Color.White;
		wb.Document.ForeColor = white;
		GenerateXML();
	}

	private unsafe void GenerateXML()
	{
		string text = null;
		DESC_EX dESC_EX = null;
		XML = "";
		Octets = "";
		HTML = "";
		ITEMDATA data = default(ITEMDATA);
		RAE.RSGlobal.ITEMDATA(&data);
		int[] array = itemsindices;
		int num = 0;
		if (0 < (nint)array.LongLength)
		{
			do
			{
				int itemIndex = array[num];
				ITEMPOS itemPos = new ITEMPOS(l, itemIndex);
				text = null;
				decimal value = Count.Value;
				string text2 = "\r\n";
				TextBox textBox = txtCreater;
				eListCollection eListCollection2 = eLC;
				string xML = XML;
				XML = string.Concat(xML, eListCollection2.GenerateXML(itemPos, (int)value, textBox.Text, &data, ref text) + text2);
				string text3 = (((nint)itemsindices.LongLength > 1) ? "\r\n\r\n" : "");
				string octets = Octets;
				Octets = string.Concat(octets, text + text3);
				dESC_EX = new DESC_EX(bBuild: true);
				eListCollection eListCollection3 = eLC;
				string hTML = HTML;
				HTML = hTML + eListCollection3.GenerateHTMLPreview(itemPos, data, txtCreater.Text, IsShopPrice: false, IsCleanHtml: true, bUnlimited: false, bViewIcon: false, ref dESC_EX);
				string text4 = (((nint)itemsindices.LongLength <= 1) ? "" : "<p/><hr>");
				string hTML2 = HTML;
				HTML = string.Concat(hTML2, text4 + "\r\n");
				num++;
			}
			while (num < (nint)array.LongLength);
		}
		Result.Text = XML;
		Result.Focus();
		Result.SelectAll();
		string hTML3 = HTML;
		wb.Document.Body.InnerHtml = hTML3;
		string settingName = "Creater";
		string section = "OctetsWindow";
		Settings.SaveSetting(section, settingName, txtCreater.Text);
		GC.KeepAlive(this);
	}

	private void cmdCopyAsHtml_Click(object sender, EventArgs e)
	{
		string text = "</body></html>";
		global::RSGlobal.RSGlobal.CtrlC(string.Concat("<html><body style='background-color: #202020; color: #ffffff; margin: 20px'>" + HTML, text));
		GC.KeepAlive(this);
	}

	private void cmdCopyOctets_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.CtrlC(Octets);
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
