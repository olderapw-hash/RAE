using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RAE_Octets;
using RSGlobal;
using UdE;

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

	private GroupBox grpEquipment;

	private NumericUpDown numRefine;

	private ComboBox cmbSocketCount;

	private NumericUpDown[] stoneIds;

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
		InitializeEquipmentEditor();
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
		this.wb.Size = new System.Drawing.Size(868, 417);
		this.wb.TabIndex = 12;
		this.wb.Url = new System.Uri("about:blank", System.UriKind.Absolute);
		this.wb.WebBrowserShortcutsEnabled = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(868, 637);
		base.Controls.Add(this.wb);
		base.Controls.Add(this.grpEquipment);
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

	private void InitializeEquipmentEditor()
	{
		grpEquipment = new GroupBox
		{
			Text = "Equipamento: refino, slots e pedras",
			Location = new Point(2, 418),
			Size = new Size(861, 70),
			Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
		};
		grpEquipment.Controls.Add(new Label { Text = "Refino:", Location = new Point(12, 30), AutoSize = true });
		numRefine = new NumericUpDown { Location = new Point(60, 27), Size = new Size(52, 22), Minimum = 0, Maximum = 12, TextAlign = HorizontalAlignment.Center };
		grpEquipment.Controls.Add(numRefine);
		grpEquipment.Controls.Add(new Label { Text = "Slots:", Location = new Point(126, 30), AutoSize = true });
		cmbSocketCount = new ComboBox { Location = new Point(168, 27), Size = new Size(58, 22), DropDownStyle = ComboBoxStyle.DropDownList };
		for (int i = 0; i <= 4; i++) cmbSocketCount.Items.Add(i.ToString());
		cmbSocketCount.SelectedIndex = 0;
		cmbSocketCount.SelectedIndexChanged += delegate { UpdateStoneEditors(); };
		grpEquipment.Controls.Add(cmbSocketCount);

		stoneIds = new NumericUpDown[4];
		for (int i = 0; i < stoneIds.Length; i++)
		{
			int left = 248 + i * 150;
			grpEquipment.Controls.Add(new Label { Text = "Pedra " + (i + 1) + ":", Location = new Point(left, 30), AutoSize = true });
			stoneIds[i] = new NumericUpDown
			{
				Location = new Point(left + 52, 27),
				Size = new Size(91, 22),
				Minimum = 0,
				Maximum = int.MaxValue,
				ThousandsSeparator = false,
				TextAlign = HorizontalAlignment.Center,
				Enabled = false
			};
			int stoneIndex = i;
			stoneIds[i].DoubleClick += delegate { SearchStone(stoneIndex); };
			grpEquipment.Controls.Add(stoneIds[i]);
		}
		toolTip.SetToolTip(numRefine, "Aplica o refino real no octeto gerado (+0 a +12). Não altera o molde do elements.data.");
		toolTip.SetToolTip(cmbSocketCount, "Quantidade de slots da instância gerada.");
		foreach (NumericUpDown stone in stoneIds) toolTip.SetToolTip(stone, "ID da pedra no elements.data. Clique duas vezes para pesquisar por nome ou ID.");
	}

	private void SearchStone(int index)
	{
		int stoneList = eLC.get_LI("STONE_ESSENCE");
		if (stoneList < 0) return;
		using (Form dialog = new Form { Text = "Pesquisar pedra", StartPosition = FormStartPosition.CenterParent, Size = new Size(620, 480), MinimizeBox = false, MaximizeBox = false })
		{
			TextBox search = new TextBox { Dock = DockStyle.Top, Height = 28 };
			ListBox results = new ListBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10f) };
			Button select = new Button { Dock = DockStyle.Bottom, Height = 38, Text = "Usar pedra selecionada" };
			dialog.Controls.Add(results); dialog.Controls.Add(search); dialog.Controls.Add(select);
			Action fill = delegate
			{
				string query = search.Text.Trim();
				results.BeginUpdate(); results.Items.Clear();
				int idField = eLC.Lists[stoneList].get_fields("ID");
				int nameField = eLC.Lists[stoneList].get_fields("Name");
				for (int e = 0; e < eLC.GetItemsCount(stoneList); e++)
				{
					int id = Convert.ToInt32(eLC.GetValueO(stoneList, e, idField));
					// O campo Name do elements.data e armazenado como byte[] UTF-16.
					// Use o conversor nativo da eList para preservar acentos, remover o
					// terminador nulo e aplicar exatamente a mesma leitura da lista principal.
					string name = nameField >= 0 ? eLC.Lists[stoneList].GetValue(e, nameField) : "";
					if (string.IsNullOrWhiteSpace(name)) name = "Pedra sem nome";
					string caption = id + " — " + name;
					if (query.Length == 0 || caption.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
						results.Items.Add(new StoneChoice(id, caption));
				}
				results.EndUpdate();
			};
			Action accept = delegate
			{
				StoneChoice choice = results.SelectedItem as StoneChoice;
				if (choice == null) return;
				stoneIds[index].Value = choice.Id;
				dialog.DialogResult = DialogResult.OK;
			};
			search.TextChanged += delegate { fill(); };
			select.Click += delegate { accept(); };
			results.DoubleClick += delegate { accept(); };
			fill(); dialog.ShowDialog(this);
		}
	}

	private sealed class StoneChoice
	{
		public int Id { get; private set; }
		private string Caption { get; set; }
		public StoneChoice(int id, string caption) { Id = id; Caption = caption; }
		public override string ToString() { return Caption; }
	}

	private void UpdateStoneEditors()
	{
		int count = cmbSocketCount.SelectedIndex;
		for (int i = 0; i < stoneIds.Length; i++) stoneIds[i].Enabled = i < count;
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
		try
		{
			GenerateXML();
		}
		catch (InvalidDataException ex)
		{
			MessageBox.Show(this, ex.Message, "Equipamento inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		}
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
		bool oldPreviewRefine = eLC.Params.PreviewRefine;
		int oldPreviewRefineLevel = eLC.Params.PreviewRefineLevel;
		// O PreviewRefine altera apenas os valores da essencia usados na visualizacao.
		// O servidor espera o refino como addon real (valor ajustado + nivel).
		eLC.Params.PreviewRefine = false;
		eLC.Params.PreviewRefineLevel = (int)numRefine.Value;
		int[] array = itemsindices;
		int num = 0;
		try
		{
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
				string generatedXml = eListCollection2.GenerateXML(itemPos, (int)value, textBox.Text, &data, ref text);
				string originalOctet = text;
				text = ApplyEquipmentOptions(text, itemPos);
				if (!string.Equals(originalOctet, text, StringComparison.Ordinal)) generatedXml = generatedXml.Replace(originalOctet, text);
				XML = string.Concat(xML, generatedXml + text2);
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
		}
		finally
		{
			eLC.Params.PreviewRefine = oldPreviewRefine;
			eLC.Params.PreviewRefineLevel = oldPreviewRefineLevel;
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

	private string ApplyEquipmentOptions(string octet, ITEMPOS equipmentPos)
	{
		if (string.IsNullOrWhiteSpace(octet)) return octet;
		try
		{
			var manager = new OctetManager();
			RAE_Octets.ITEMDATA item = manager.ReadOctet(octet, ITEMTYPE.auto);
			if (item.addons == null) item.addons = new List<RAE_Octets.ADDON>();

			// Ao trocar slots, remova os addons embutidos das pedras antigas. Manter
			// esses addons sem o respectivo socket produz item inconsistente no GS.
			item.addons = item.addons.Where(a => !a.mosaic_15th).ToList();

			int refineAddonId = eLC.GetValueByFieldNameI(equipmentPos, "levelup_addon", 0);
			if (refineAddonId > 0)
				item.addons = item.addons.Where(a => a.id != (refineAddonId & 0x1FFF)).ToList();
			int count = cmbSocketCount.SelectedIndex;
			item.socket_count = (short)count;
			item.sockets_id = new int[count];
			for (int i = 0; i < count; i++)
			{
				int stoneId = (int)stoneIds[i].Value;
				if (stoneId != 0 && eLC.FindItemPos(ItemType.PW_STONE_ESSENCE, stoneId) == null)
					throw new InvalidDataException("O ID " + stoneId + " informado na Pedra " + (i + 1) + " não existe na lista de pedras deste elements.data.");
				item.sockets_id[i] = stoneId;
				if (stoneId != 0)
				{
					ITEMPOS stonePos = eLC.FindItemPos(ItemType.PW_STONE_ESSENCE, stoneId);
					int stoneMask = eLC.GetValueByFieldNameI(stonePos, "combined_switch", 0);
					bool fits = item.type == ITEMTYPE.weapon ? (stoneMask & 1) == 0 :
						(item.type == ITEMTYPE.ornament ? (stoneMask & 12) != 0 : (stoneMask & 2) == 0);
					if (!fits)
						throw new InvalidDataException("A pedra " + stoneId + " não pode ser usada neste tipo de equipamento segundo combined_switch.");
					string addonField = item.type == ITEMTYPE.weapon ? "id_addon_damage" :
						(item.type == ITEMTYPE.ornament ? "id_addon_decoration" : "id_addon_defence");
					int stoneAddonId = eLC.GetValueByFieldNameI(stonePos, addonField, 0);
					if (stoneAddonId <= 0)
						throw new InvalidDataException("A pedra " + stoneId + " não possui addon compatível com este tipo de equipamento.");
					RAE_Octets.ADDON embedded = CreateAddon(stoneAddonId);
					embedded.mosaic_15th = true;
					embedded.MakeData();
					item.addons.Add(embedded);
				}
			}

			int refineLevel = (int)numRefine.Value;
			if (refineLevel > 0)
			{
				if (refineAddonId <= 0)
					throw new InvalidDataException("Este equipamento não possui levelup_addon e não pode receber refino válido.");
				RAE_Octets.ADDON refine = CreateAddon(refineAddonId);
				// No elements.data, vários addons de refino (por exemplo 1783) são
				// definidos com um único parâmetro de entrada. No GS 1.7.4, porém,
				// refine_addon_template::GenerateParam converte esse registro em dois
				// parâmetros no item: valor efetivo e nível do refino. Como aqui o
				// octeto já representa o item gerado, precisamos reproduzir a saída
				// do servidor e codificar dois parâmetros no cabeçalho do addon.
				if (refine.num_params < 1)
					throw new InvalidDataException("O addon de refino " + refineAddonId + " não possui o parâmetro base necessário.");
				refine.num_params = 2;
				refine.param1 = (int)(refine.param1 * RefineFactor(refineLevel) + 0.1f);
				refine.param2 = refineLevel;
				refine.MakeData();
				item.addons.Add(refine);
			}
			item.addon_count = item.addons.Count;
			string result = manager.GenerateOctetS(item);
			RAE_Octets.ITEMDATA verified = manager.ReadOctet(result, item.type);
			if (verified.socket_count != count || verified.sockets_id.Length != count)
				throw new InvalidDataException("Falha ao validar slots do octeto gerado.");
			if (verified.addon_count != item.addons.Count)
				throw new InvalidDataException("Falha ao validar os addons do octeto gerado.");
			if (refineLevel > 0)
			{
				RAE_Octets.ADDON verifiedRefine = verified.addons.FirstOrDefault(a => a.id == (refineAddonId & 0x1FFF));
				if (verifiedRefine.id == 0 || verifiedRefine.num_params != 2 || verifiedRefine.param2 != refineLevel)
					throw new InvalidDataException("Falha ao validar o refino do octeto gerado.");
			}
			return result;
		}
		catch (ArgumentOutOfRangeException)
		{
			return octet;
		}
		catch (EndOfStreamException)
		{
			return octet;
		}
	}

	private RAE_Octets.ADDON CreateAddon(int addonId)
	{
		ITEMPOS addonPos = eLC.FindItemPos("EQUIPMENT_ADDON", addonId);
		if (addonPos == null)
			throw new InvalidDataException("Addon " + addonId + " não encontrado em EQUIPMENT_ADDON.");
		int numParams = eLC.GetValueByFieldNameI(addonPos, "num_params", 0);
		if (numParams < 0 || numParams > 3)
			throw new InvalidDataException("Addon " + addonId + " possui quantidade de parâmetros inválida: " + numParams + ".");
		RAE_Octets.ADDON addon = new RAE_Octets.ADDON
		{
			id = addonId & 0x1FFF,
			num_params = numParams,
			param1 = eLC.GetValueByFieldNameI(addonPos, "param1", 0),
			param2 = eLC.GetValueByFieldNameI(addonPos, "param2", 0),
			param3 = eLC.GetValueByFieldNameI(addonPos, "param3", 0)
		};
		addon.MakeData();
		return addon;
	}

	private static float RefineFactor(int level)
	{
		float[] factors = { 0f, 1f, 2f, 3.05f, 4.3f, 5.75f, 7.55f, 9.95f, 13f, 17.05f, 22.3f, 29f, 37.5f };
		if (level < 0 || level >= factors.Length) throw new InvalidDataException("Nível de refino inválido: " + level + ".");
		return factors[level];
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
