using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class SettingsWindow : Form
{
	private CommonStorage CStorage;

	private int PrevLangIndex;

	private bool DontChange = false;

	private CheckBox chkloadlastfile;

	private CheckBox chkloadlastlist;

	private CheckBox chkautochechid;

	private CheckBox chkusealternativerecipesnames;

	private ToolTip toolTip;

	private CheckBox chkDontChangeUniqueID;

	private CheckBox chkShowRealValues;

	private CheckBox chkShowUnknownFields;

	private Button cmdcancel;

	private Button cmdBrowseDesc;

	private TextBox txtDescriptionsPath;

	private Label lblitem_ext_desc;

	private Button cmdBrowseColor;

	private TextBox txtColorsPath;

	private Label lblitem_color;

	private Button cmdBrowseTasks;

	private TextBox txtTasksPath;

	private Label lbltasks;

	private Button cmdExtDescInfo;

	private Button cmdTasksInfo;

	private Button cmdItemColorInfo;

	private CheckBox chkCutFullText;

	private TextBox txtDefaultCreator;

	private Label lblDefaultCreater;

	private CheckBox chkSortIcons;

	private NumericUpDown txtThumbSize;

	private Label lblThumbSize;

	private CheckBox chkShowThumbs;

	private CheckBox chkShowIcons;

	private Button cmdIconsTXTInfo;

	private Button cmdBrowseIconsTXT;

	private TextBox txtIconsNamesPath;

	private Label iconlist_ivtr_txt;

	private Button cmdIconsDDSInfo;

	private Button cmdBrowseIconsDDS;

	private TextBox txtIconsPath;

	private Label iconlist_ivtr_dds;

	private Button cmdPathDataInfo;

	private Button cmdBrowsePathData;

	private TextBox txtPathDataPath;

	private NumericUpDown maxmoblevel;

	private Label lblMaxMobLevel;

	private GroupBox grpMobsColor;

	private GroupBox lblLanguage;

	private ComboBox cmbLanguages;

	private NumericUpDown txtFieldHeight;

	private Label lblIconSizeInFields;

	private TabControl Settings_Tabs;

	private TabPage tabInterface;

	private TabPage tabGeneral;

	private CheckBox chkUseAltFont;

	private TabPage tabIcons;

	private TabPage tabFiles;

	private GroupBox grpAutoMoveNewItems;

	private ComboBox cmbNewItemsPlace;

	private GroupBox grpShopFW;

	private Button cmdBrowseShopDesc;

	private Label lblshopdesc;

	private TextBox txtShopDesc;

	private Button cmdBrowseShopdirLua;

	private Label lblshopdir_lua;

	private TextBox txtShopdirLua;

	private Button cmdGShopInfo;

	private Button cmdBrowseGShop;

	private Label lblgshop;

	private TextBox txtGShopPath;

	private GroupBox grpDataFiles;

	private GroupBox grpDescriptionsAndColorsOfItems;

	private Button cmdNPCGenInfo;

	private Button cmdBrowseNPCGen;

	private Label lblnpcgen;

	private TextBox txtNPCGenPath;

	private ParamsClass Params;

	private Label lblpath;

	private CheckBox chkAutoUpdate;

	private ComboBox cmbOrpheaUpdateChannel;

	private CheckBox chkWarmWhenDeletingItemWithEntries;

	private NumericUpDown txtPreviewRefineLevel;

	private CheckBox chkPreviewRefine;

	private NumericUpDown txtAHistoryDropDownMenuLimit;

	private Label lblAHistoryDropDownMenuLimit;

	private NumericUpDown txtActionsHistoryLimit;

	private Label lblActionsHistoryLimit;

	private CheckBox chkSaveActionsHistory;

	private TabPage tabServer;

	private GroupBox grpServer;

	private Label lbsElements;

	private TextBox txtSSHElementsPath;

	private GroupBox grpCommands;

	private Label lblCustomCommand;

	private TextBox txtCustomCommand;

	private Label lblRestartGS;

	private TextBox txtRestartGS;

	private Label lblServer;

	private TextBox txtSSHServer;

	private TextBox txtSSHLogin;

	private NumericUpDown txtSSHPort;

	private Label lblLogin;

	private Label lblPort;

	private TextBox txtSSHPass;

	private Label lblPass;

	private ComboBox cmbServerButtonAction;

	private Label lblSeverAction;

	private GroupBox grpPaths;

	private CheckBox chkSSHUseCompression;

	private Button cmdSetConfigPath;

	private TextBox txtSSHConfigPath;

	private Label lbsConfig;

	private Button cmdSSHCompressInfo;

	private TextBox txtSSHTasksPath;

	private Label lbsSSHTasksPath;

	private TextBox txtSSHGshopSevPath;

	private Label lbsSSHGshopSev;

	private TextBox txtSSHDomainSevPath;

	private Label lbsSSHDomainSev;

	private TextBox txtSSHNpcGenPath;

	private Label lbsSSHNPCGEN;

	private TextBox txtSSHAIPolicyPath;

	private Label lbsSSHAI;

	private TextBox txtSSHDomain2SevPath;

	private Label lbsSSHDomain2Sev;

	private Button cmdBrowseClientPath;

	private Button cmdClientInfo;

	private Label lblClientPath;

	private TextBox txtClientPath;

	private GroupBox grpMainPaths;

	private Button cmdBrowseConfigsPck;

	private TextBox txtConfigsPckPath;

	private Button cmdAboutConfigsPck;

	private Label lbsConfigPck;

	private Button cmdSurfacesDirInfo;

	private Button cmdBrowseSurfacesPckDir;

	private Label lblqshop;

	private TextBox txtSurfacesPckDir;

	private Button cmdBrowseModelsPck;

	private TextBox txtModelsPckPath;

	private Button cmdAboutModelsPck;

	private Label lbsModelsPck;

	private Button cmdBrowseSurfacesPck;

	private TextBox txtSurfacesPckPath;

	private Button cmdAboutSurfacesPck;

	private Label lbsSurfacesPck;

	private CheckBox chkUsePck;

	private ComboBox cmbGame;

	private Label lblGame;

	private TextBox txtFileIconTitle;

	private Label lblIconFileTitle;

	private GroupBox grpIconPaths;

	private Button cmdAboutFileIcon;

	private TextBox txtSSHExtraDrop;

	private Label lbsSSHExtraDrop;

	private Button cmdAboutGShopSev;

	private Button cmdBrowseGShopSev;

	private Label lbsGShopSev;

	private TextBox txtGShopSevPath;

	private TextBox txtAIPolicyPath;

	private Label lbsAI;

	private Button cmdBrowseAIPolicy;

	private Button cmdAboutAIPolicy;

	private TextBox txtExtraDropPath;

	private Label lbsExtraDropSev;

	private Button cmdBrowseExtraDrop;

	private Button cmdAboutExtraDrop;

	private TextBox txtDomain2SevPath;

	private Label lbsDom2Sev;

	private Button cmdBrowseDomain2Sev;

	private Button cmdAboutDomain2Sev;

	private TextBox txtDomainSevPath;

	private Label lbsDomSev;

	private Button cmdBrowseDomainSev;

	private Button cmdAboutDomainSev;

	private Button cmdAboutElements;

	private Button cmdBrowseElements;

	private Label lbsElementsPath;

	private TextBox txtElementsPath;

	private Button cmdSetDefaultPaths;

	private CheckBox chkSaveDescAndColor;

	private BindingSource bindingSource1;

	private GroupBox grpKeys;

	private ComboBox cmbPckKey;

	private TextBox txtPckProtectedKey;

	private NumericUpDown txtPckKey2;

	private NumericUpDown txtPckKey1;

	private NumericUpDown txtToolTipFieldsNumLimit;

	private Label lblToolTipFieldsNumLimit;

	private CheckBox chkShowModelViewer;

	private DataGridView dgvPCKs;

	private DataGridViewTextBoxColumn clmUsername;

	private LinkLabel lblGeneratePcks;

	private TabPage tabMisc;

	private PropertyGrid propSettings;

	private string ActionToDo;

	private TableLayoutPanel tableLayoutPanel1;

	private CheckBox chkShowMainPreviewWindow;

	private CheckBox chkWarnAboutUnsavedElements;

	private CheckBox chkCompressBackups;

	private CheckBox chkIgnoreApiFileNameDifference;

	private CheckBox chkExportIconsWithName;

	private NumericUpDown txtMaxBackupsCount;

	private GroupBox grpOtherEditors;

	private Button cmdBrowseTasksEditor;

	private Button cmdBrowseNpcGenEditor;

	private Button cmdOtherEditorInfoTasks;

	private Label lblTasksEditor;

	private TextBox txtNPCGenEditor;

	private TextBox txtTasksEditor;

	private Button cmdOtherEditorInfoNpcGen;

	private Label lblNpcGenEditor;

	private CheckBox chkFirstListIndexIs1;

	private CheckBox chkDisableFastSearch;

	private GroupBox grpFilters;

	private Button cmdAboutFilters;

	private CheckBox chkUseAddonsFilter;

	private CheckBox chkUseSkillsFilter;

	private Label lblMaxBackupsCount;

	private GroupBox grpFieldDoubleClickAction;

	private ComboBox cmbFieldDoubleClickAction;

	private Button cmdRestoreByDefault;

	private TabPage tabNpcgen;

	private GroupBox grpNpcgenList;

	private LinkLabel lblGenerateNpcgenList;

	private DataGridView dgvNpcgenList;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;

	private GroupBox grpPrecinctList;

	private LinkLabel lblGeneratePreinctList;

	private DataGridView dgvPrecinctList;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;

	private TextBox txtSSHGshopSev2Path;

	private Label lbsgs2;

	private TextBox txtSSHGshopSev1Path;

	private Label lbsgs1;

	private Button cmdAboutGShopSev2;

	private Button cmdBrowseGShopSev2;

	private Label lbsgsh2;

	private TextBox txtGShopSev2Path;

	private Button cmdAboutGShopSev1;

	private Button cmdBrowseGShop1Sev;

	private Label lbsgsh1;

	private TextBox txtGShopSev1Path;

	private Button cmdAboutGShop2;

	private Button cmdBrowseGShop2;

	private Label lbsgshop2;

	private TextBox txtGShop2Path;

	private Button cmdAboutGShop1;

	private Button cmdBrowseGShop1;

	private Label lbsgshop1;

	private TextBox txtGShop1Path;

	private Label lblTrueFalseHint;

	private Timer tmrHintSave;

	private Label lblIconsLoadingFromPCK;

	private ADDITIONAL_PARAMS AParams;

	private int LangBefore;

	private GroupBox grpColors;

	private CheckBox chkshowitemscolor;

	private CheckBox chkshowmobscolor;

	private Button cmdsave;

	private IContainer components;

	private Button cmdAboutGShop3;

	private Button cmdBrowseGShop3;

	private Label lbsgshop3;

	private TextBox txtGShop3Path;

	private Button cmdAboutGShopSev3;

	private Button cmdBrowseGShopSev3;

	private Label lbsgsh3;

	private TextBox txtGShopSev3Path;

	private TextBox txtSSHGshopSev3Path;

	private Label lbsgs3;

	private bool SaveButtonPressed = false;

	public SettingsWindow(CommonStorage CStorage, string ActionToDo)
	{
		try
		{
			DontChange = true;
			InitializeComponent();
			DontChange = false;
			this.CStorage = CStorage;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			InitializeOrpheaUpdatesTab();
			Params = CommonStorage.Params;
			ADDITIONAL_PARAMS aParams = CommonStorage.AParams;
			aParams.PrevParams = aParams;
			ADDITIONAL_PARAMS selectedObject = (AParams = CommonStorage.AParams.GetClone());
			propSettings.SelectedObject = selectedObject;
			this.ActionToDo = ActionToDo;
			PrevLangIndex = LANG_INFO.CurrentLang.Index;
			LANGUAGES languages = CommonStorage.Texts.Languages;
			ComboBox.ObjectCollection items = cmbLanguages.Items;
			object[] languages2 = languages.GetLanguages();
			items.AddRange(languages2);
			cmbLanguages.SelectedIndex = CommonStorage.LangIndex;
			LangBefore = CommonStorage.LangIndex;
			chkloadlastfile.Checked = Params.LoadLastElements;
			chkloadlastlist.Checked = Params.LoadLastList;
			chkautochechid.Checked = Params.AutoCheckID;
			chkshowitemscolor.Checked = Params.ShowItemsColor;
			chkshowmobscolor.Checked = Params.ShowMobsColor;
			decimal value = Params.MaxMobLevel;
			maxmoblevel.Value = value;
			chkusealternativerecipesnames.Checked = Params.UseAlternativeRecipesNames;
			chkDontChangeUniqueID.Checked = Params.DontChangeUniqueID;
			chkShowRealValues.Checked = Params.ShowRealValues;
			chkUseAddonsFilter.Checked = Params.UseAddonsFilter;
			chkUseSkillsFilter.Checked = Params.UseSkillsFilter;
			chkShowUnknownFields.Checked = Params.ShowUnknownFields;
			txtDescriptionsPath.Text = Params.DescriptionsPath;
			txtColorsPath.Text = Params.ColorsPath;
			chkShowMainPreviewWindow.Checked = Params.ShowMainPreviewWindow;
			txtDefaultCreator.Text = Params.DefaultCreator;
			chkShowIcons.Checked = Params.ShowIcons;
			chkShowThumbs.Checked = Params.ShowThumbs;
			chkSortIcons.Checked = Params.SortIcons;
			decimal value2 = Params.ThumbSize;
			txtThumbSize.Value = value2;
			txtIconsPath.Text = Params.IconsPath;
			txtIconsNamesPath.Text = Params.IconsNamesPath;
			cmbFieldDoubleClickAction.SelectedIndex = Params.FieldDoubleClickAction;
			decimal value3 = Params.FieldHeight;
			txtFieldHeight.Value = value3;
			chkUseAltFont.Checked = Params.UseAltFont;
			cmbNewItemsPlace.SelectedIndex = Params.NewItemsPlace;
			chkFirstListIndexIs1.Checked = Params.FirstListIndexIs1;
			chkDisableFastSearch.Checked = Params.DisableFastSearch;
			txtShopDesc.Text = Params.ShopDescPath;
			txtShopdirLua.Text = Params.ShopdirLua;
			txtSurfacesPckDir.Text = Params.SurfacesPckDir;
			decimal value4 = Params.MaxBackupsCount;
			txtMaxBackupsCount.Value = value4;
			chkAutoUpdate.Checked = Params.AutoUpdate;
			cmbOrpheaUpdateChannel.SelectedIndex = OrpheaUpdatePreferences.IsBeta ? 1 : 0;
			chkWarmWhenDeletingItemWithEntries.Checked = Params.WarnWhenDeletingItemWithEntries;
			txtTasksEditor.Text = Params.OutEditorsPath.TasksEditor;
			txtNPCGenEditor.Text = Params.OutEditorsPath.NPCGenEditor;
			decimal value5 = Params.PreviewRefineLevel;
			txtPreviewRefineLevel.Value = value5;
			chkExportIconsWithName.Checked = Params.ExportIconsWithName;
			chkCompressBackups.Checked = Params.CompressBackups;
			chkIgnoreApiFileNameDifference.Checked = Params.IgnoreApiFileNameDifference;
			byte b = (byte)((CommonStorage.License.Special.PW.PreviewRefine && Params.PreviewRefine) ? 1u : 0u);
			chkPreviewRefine.Checked = b != 0;
			chkSaveActionsHistory.Checked = Params.SaveActionsHistory;
			decimal value6 = Params.ActionsHistoryLimit;
			txtActionsHistoryLimit.Value = value6;
			decimal value7 = Params.AHistoryDropDownMenuLimit;
			txtAHistoryDropDownMenuLimit.Value = value7;
			chkWarnAboutUnsavedElements.Checked = Params.WarnAboutUnsavedElements;
			txtSSHServer.Text = Params.SSH.Address;
			txtSSHLogin.Text = Params.SSH.Login;
			txtSSHPort.Text = Params.SSH.Port;
			if (!string.IsNullOrEmpty(Params.SSH.Pass))
			{
				txtSSHPass.Text = "      ";
			}
			txtSSHConfigPath.Text = Params.SSH.ConfigPath;
			txtSSHElementsPath.Text = Params.SSH.ElementsPath;
			txtSSHTasksPath.Text = Params.SSH.TasksPath;
			txtSSHGshopSevPath.Text = Params.SSH.GShopSevPath;
			txtSSHGshopSev1Path.Text = Params.SSH.GShopSev1Path;
			txtSSHGshopSev2Path.Text = Params.SSH.GShopSev2Path;
			txtSSHAIPolicyPath.Text = Params.SSH.AIPolicyPath;
			txtSSHNpcGenPath.Text = Params.SSH.NPCGenPath;
			txtSSHDomainSevPath.Text = Params.SSH.DomainSevPath;
			txtSSHDomain2SevPath.Text = Params.SSH.Domain2SevPath;
			txtSSHExtraDrop.Text = Params.SSH.ExtraDropPath;
			string text = "\\ssh";
			if (Directory.Exists(Application.StartupPath + text))
			{
				if (File.Exists(Params.SSH._restart_txt))
				{
					txtRestartGS.Text = File.ReadAllText(Params.SSH._restart_txt);
				}
				else
				{
					txtRestartGS.Text = string.Empty;
				}
				if (File.Exists(Params.SSH._custom_txt))
				{
					txtCustomCommand.Text = File.ReadAllText(Params.SSH._custom_txt);
				}
				else
				{
					txtCustomCommand.Text = string.Empty;
				}
			}
			cmbServerButtonAction.SelectedIndex = (int)Params.SSH.ServerButtonAction;
			DontChange = true;
			cmbGame.SelectedIndex = (int)Params.Game;
			DontChange = false;
			chkUsePck.Checked = Params.UsePck;
			txtFileIconTitle.Text = Params.FileIconTitle;
			chkSSHUseCompression.Checked = Params.SSH.UseCompression;
			UpdatePaths(Params);
			chkSaveDescAndColor.Checked = Params.SaveDescAndColors;
			cmbPckKey.SelectedIndex = (int)Params.PckKeyMode;
			decimal value8 = Params.PckKey1;
			txtPckKey1.Value = value8;
			decimal value9 = Params.PckKey2;
			txtPckKey2.Value = value9;
			txtPckProtectedKey.Text = Params.PckProtectedKey;
			decimal value10 = Params.ToolTipFieldsNumLimit;
			txtToolTipFieldsNumLimit.Value = value10;
			chkShowModelViewer.Checked = Params.ShowModelPreview;
			string[] pckFiles = Params.PckFiles;
			if (pckFiles != null)
			{
				string[] array = pckFiles;
				int num = 0;
				if (0 < (nint)array.LongLength)
				{
					do
					{
						string text2 = array[num];
						object[] values = new object[1] { text2 };
						dgvPCKs.Rows.Add(values);
						num++;
					}
					while (num < (nint)array.LongLength);
				}
			}
			if (AParams.NpcGenPaths != null)
			{
				string[] npcGenPaths = AParams.NpcGenPaths;
				int num2 = 0;
				if (0 < (nint)npcGenPaths.LongLength)
				{
					do
					{
						string text3 = npcGenPaths[num2];
						object[] values2 = new object[1] { text3 };
						dgvNpcgenList.Rows.Add(values2);
						num2++;
					}
					while (num2 < (nint)npcGenPaths.LongLength);
				}
			}
			if (AParams.PreinctPaths != null)
			{
				string[] preinctPaths = AParams.PreinctPaths;
				int num3 = 0;
				if (0 < (nint)preinctPaths.LongLength)
				{
					do
					{
						string text4 = preinctPaths[num3];
						object[] values3 = new object[1] { text4 };
						dgvPrecinctList.Rows.Add(values3);
						num3++;
					}
					while (num3 < (nint)preinctPaths.LongLength);
				}
			}
			GC.KeepAlive(this);
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void InitializeOrpheaUpdatesTab()
	{
		var tabUpdates = new TabPage
		{
			Name = "tabOrpheaUpdates",
			Text = "Atualizações",
			UseVisualStyleBackColor = true,
			Padding = new Padding(22)
		};

		var title = new Label
		{
			AutoSize = true,
			Location = new Point(24, 24),
			Font = new Font("Segoe UI Semibold", 14f, FontStyle.Bold),
			Text = "Atualizações do Orphea Core"
		};

		var description = new Label
		{
			Location = new Point(27, 62),
			Size = new Size(500, 42),
			Font = new Font("Segoe UI", 9f),
			ForeColor = Color.FromArgb(86, 100, 122),
			Text = "Escolha o canal que este computador utilizará. O canal Estável é recomendado para ambientes de produção."
		};

		var channelLabel = new Label
		{
			AutoSize = true,
			Location = new Point(27, 127),
			Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold),
			Text = "Canal de atualização"
		};

		cmbOrpheaUpdateChannel = new ComboBox
		{
			DropDownStyle = ComboBoxStyle.DropDownList,
			Location = new Point(30, 151),
			Size = new Size(505, 29),
			Font = new Font("Segoe UI", 9f)
		};
		cmbOrpheaUpdateChannel.Items.AddRange(new object[]
		{
			"Estável (recomendado)",
			"Beta (recursos em validação)"
		});

		var stableInfo = new Label
		{
			Location = new Point(30, 201),
			Size = new Size(505, 65),
			Padding = new Padding(12),
			BackColor = Color.FromArgb(235, 247, 241),
			ForeColor = Color.FromArgb(32, 111, 73),
			Font = new Font("Segoe UI", 9f),
			Text = "Estável: versões aprovadas para uso diário.\r\nBeta: versões antecipadas destinadas a testes e validação."
		};

		var securityInfo = new Label
		{
			Location = new Point(30, 287),
			Size = new Size(505, 58),
			Font = new Font("Segoe UI", 8.5f),
			ForeColor = Color.FromArgb(86, 100, 122),
			Text = "Todos os pacotes continuam protegidos por assinatura digital, SHA-256 e restauração automática caso a atualização falhe."
		};

		tabUpdates.Controls.Add(title);
		tabUpdates.Controls.Add(description);
		tabUpdates.Controls.Add(channelLabel);
		tabUpdates.Controls.Add(cmbOrpheaUpdateChannel);
		tabUpdates.Controls.Add(stableInfo);
		tabUpdates.Controls.Add(securityInfo);
		Settings_Tabs.TabPages.Add(tabUpdates);
	}

	private void _007ESettingsWindow()
	{
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsWindow));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
		this.grpColors = new System.Windows.Forms.GroupBox();
		this.chkshowmobscolor = new System.Windows.Forms.CheckBox();
		this.chkshowitemscolor = new System.Windows.Forms.CheckBox();
		this.chkCutFullText = new System.Windows.Forms.CheckBox();
		this.cmdsave = new System.Windows.Forms.Button();
		this.chkloadlastfile = new System.Windows.Forms.CheckBox();
		this.chkloadlastlist = new System.Windows.Forms.CheckBox();
		this.chkautochechid = new System.Windows.Forms.CheckBox();
		this.chkDontChangeUniqueID = new System.Windows.Forms.CheckBox();
		this.chkShowUnknownFields = new System.Windows.Forms.CheckBox();
		this.chkShowRealValues = new System.Windows.Forms.CheckBox();
		this.chkusealternativerecipesnames = new System.Windows.Forms.CheckBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdExtDescInfo = new System.Windows.Forms.Button();
		this.cmdItemColorInfo = new System.Windows.Forms.Button();
		this.cmdTasksInfo = new System.Windows.Forms.Button();
		this.chkSortIcons = new System.Windows.Forms.CheckBox();
		this.cmdIconsDDSInfo = new System.Windows.Forms.Button();
		this.cmdIconsTXTInfo = new System.Windows.Forms.Button();
		this.cmdPathDataInfo = new System.Windows.Forms.Button();
		this.cmdGShopInfo = new System.Windows.Forms.Button();
		this.cmdNPCGenInfo = new System.Windows.Forms.Button();
		this.chkWarmWhenDeletingItemWithEntries = new System.Windows.Forms.CheckBox();
		this.txtActionsHistoryLimit = new System.Windows.Forms.NumericUpDown();
		this.cmdSSHCompressInfo = new System.Windows.Forms.Button();
		this.txtSSHConfigPath = new System.Windows.Forms.TextBox();
		this.cmdSetConfigPath = new System.Windows.Forms.Button();
		this.txtSSHPass = new System.Windows.Forms.TextBox();
		this.cmdAboutConfigsPck = new System.Windows.Forms.Button();
		this.cmdClientInfo = new System.Windows.Forms.Button();
		this.cmdAboutSurfacesPck = new System.Windows.Forms.Button();
		this.cmdAboutModelsPck = new System.Windows.Forms.Button();
		this.cmdSurfacesDirInfo = new System.Windows.Forms.Button();
		this.cmdAboutFileIcon = new System.Windows.Forms.Button();
		this.cmdAboutAIPolicy = new System.Windows.Forms.Button();
		this.cmdAboutGShopSev = new System.Windows.Forms.Button();
		this.cmdAboutDomainSev = new System.Windows.Forms.Button();
		this.cmdAboutDomain2Sev = new System.Windows.Forms.Button();
		this.cmdAboutExtraDrop = new System.Windows.Forms.Button();
		this.cmdAboutElements = new System.Windows.Forms.Button();
		this.cmdSetDefaultPaths = new System.Windows.Forms.Button();
		this.txtPckKey1 = new System.Windows.Forms.NumericUpDown();
		this.txtPckKey2 = new System.Windows.Forms.NumericUpDown();
		this.txtToolTipFieldsNumLimit = new System.Windows.Forms.NumericUpDown();
		this.cmdOtherEditorInfoTasks = new System.Windows.Forms.Button();
		this.cmdOtherEditorInfoNpcGen = new System.Windows.Forms.Button();
		this.chkDisableFastSearch = new System.Windows.Forms.CheckBox();
		this.cmdAboutFilters = new System.Windows.Forms.Button();
		this.cmdAboutGShopSev1 = new System.Windows.Forms.Button();
		this.cmdAboutGShopSev2 = new System.Windows.Forms.Button();
		this.cmdAboutGShop1 = new System.Windows.Forms.Button();
		this.cmdAboutGShop2 = new System.Windows.Forms.Button();
		this.cmdAboutGShop3 = new System.Windows.Forms.Button();
		this.cmdAboutGShopSev3 = new System.Windows.Forms.Button();
		this.chkUseAltFont = new System.Windows.Forms.CheckBox();
		this.cmdBrowsePathData = new System.Windows.Forms.Button();
		this.txtPathDataPath = new System.Windows.Forms.TextBox();
		this.lblpath = new System.Windows.Forms.Label();
		this.cmdBrowseTasks = new System.Windows.Forms.Button();
		this.txtTasksPath = new System.Windows.Forms.TextBox();
		this.lbltasks = new System.Windows.Forms.Label();
		this.cmdBrowseColor = new System.Windows.Forms.Button();
		this.txtColorsPath = new System.Windows.Forms.TextBox();
		this.lblitem_color = new System.Windows.Forms.Label();
		this.cmdBrowseDesc = new System.Windows.Forms.Button();
		this.txtDescriptionsPath = new System.Windows.Forms.TextBox();
		this.lblitem_ext_desc = new System.Windows.Forms.Label();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.txtDefaultCreator = new System.Windows.Forms.TextBox();
		this.lblDefaultCreater = new System.Windows.Forms.Label();
		this.txtFieldHeight = new System.Windows.Forms.NumericUpDown();
		this.lblIconSizeInFields = new System.Windows.Forms.Label();
		this.cmdBrowseIconsTXT = new System.Windows.Forms.Button();
		this.txtIconsNamesPath = new System.Windows.Forms.TextBox();
		this.iconlist_ivtr_txt = new System.Windows.Forms.Label();
		this.cmdBrowseIconsDDS = new System.Windows.Forms.Button();
		this.txtIconsPath = new System.Windows.Forms.TextBox();
		this.iconlist_ivtr_dds = new System.Windows.Forms.Label();
		this.txtThumbSize = new System.Windows.Forms.NumericUpDown();
		this.lblThumbSize = new System.Windows.Forms.Label();
		this.chkShowThumbs = new System.Windows.Forms.CheckBox();
		this.chkShowIcons = new System.Windows.Forms.CheckBox();
		this.grpMobsColor = new System.Windows.Forms.GroupBox();
		this.lblMaxMobLevel = new System.Windows.Forms.Label();
		this.maxmoblevel = new System.Windows.Forms.NumericUpDown();
		this.lblLanguage = new System.Windows.Forms.GroupBox();
		this.cmbLanguages = new System.Windows.Forms.ComboBox();
		this.Settings_Tabs = new System.Windows.Forms.TabControl();
		this.tabInterface = new System.Windows.Forms.TabPage();
		this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
		this.chkShowMainPreviewWindow = new System.Windows.Forms.CheckBox();
		this.txtPreviewRefineLevel = new System.Windows.Forms.NumericUpDown();
		this.chkPreviewRefine = new System.Windows.Forms.CheckBox();
		this.chkShowModelViewer = new System.Windows.Forms.CheckBox();
		this.lblToolTipFieldsNumLimit = new System.Windows.Forms.Label();
		this.tabGeneral = new System.Windows.Forms.TabPage();
		this.chkWarnAboutUnsavedElements = new System.Windows.Forms.CheckBox();
		this.chkCompressBackups = new System.Windows.Forms.CheckBox();
		this.chkIgnoreApiFileNameDifference = new System.Windows.Forms.CheckBox();
		this.chkExportIconsWithName = new System.Windows.Forms.CheckBox();
		this.txtMaxBackupsCount = new System.Windows.Forms.NumericUpDown();
		this.grpOtherEditors = new System.Windows.Forms.GroupBox();
		this.cmdBrowseTasksEditor = new System.Windows.Forms.Button();
		this.cmdBrowseNpcGenEditor = new System.Windows.Forms.Button();
		this.lblTasksEditor = new System.Windows.Forms.Label();
		this.txtNPCGenEditor = new System.Windows.Forms.TextBox();
		this.txtTasksEditor = new System.Windows.Forms.TextBox();
		this.lblNpcGenEditor = new System.Windows.Forms.Label();
		this.chkFirstListIndexIs1 = new System.Windows.Forms.CheckBox();
		this.grpFilters = new System.Windows.Forms.GroupBox();
		this.chkUseAddonsFilter = new System.Windows.Forms.CheckBox();
		this.chkUseSkillsFilter = new System.Windows.Forms.CheckBox();
		this.lblMaxBackupsCount = new System.Windows.Forms.Label();
		this.grpFieldDoubleClickAction = new System.Windows.Forms.GroupBox();
		this.cmbFieldDoubleClickAction = new System.Windows.Forms.ComboBox();
		this.cmbGame = new System.Windows.Forms.ComboBox();
		this.lblGame = new System.Windows.Forms.Label();
		this.txtAHistoryDropDownMenuLimit = new System.Windows.Forms.NumericUpDown();
		this.lblAHistoryDropDownMenuLimit = new System.Windows.Forms.Label();
		this.lblActionsHistoryLimit = new System.Windows.Forms.Label();
		this.chkSaveActionsHistory = new System.Windows.Forms.CheckBox();
		this.chkAutoUpdate = new System.Windows.Forms.CheckBox();
		this.grpAutoMoveNewItems = new System.Windows.Forms.GroupBox();
		this.cmbNewItemsPlace = new System.Windows.Forms.ComboBox();
		this.tabIcons = new System.Windows.Forms.TabPage();
		this.txtFileIconTitle = new System.Windows.Forms.TextBox();
		this.lblIconFileTitle = new System.Windows.Forms.Label();
		this.grpIconPaths = new System.Windows.Forms.GroupBox();
		this.lblIconsLoadingFromPCK = new System.Windows.Forms.Label();
		this.tabFiles = new System.Windows.Forms.TabPage();
		this.chkUsePck = new System.Windows.Forms.CheckBox();
		this.cmdBrowseSurfacesPckDir = new System.Windows.Forms.Button();
		this.lblqshop = new System.Windows.Forms.Label();
		this.grpDescriptionsAndColorsOfItems = new System.Windows.Forms.GroupBox();
		this.chkSaveDescAndColor = new System.Windows.Forms.CheckBox();
		this.txtSurfacesPckDir = new System.Windows.Forms.TextBox();
		this.cmdBrowseClientPath = new System.Windows.Forms.Button();
		this.lblClientPath = new System.Windows.Forms.Label();
		this.txtClientPath = new System.Windows.Forms.TextBox();
		this.grpMainPaths = new System.Windows.Forms.GroupBox();
		this.lblGeneratePcks = new System.Windows.Forms.LinkLabel();
		this.dgvPCKs = new System.Windows.Forms.DataGridView();
		this.clmUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.grpKeys = new System.Windows.Forms.GroupBox();
		this.txtPckProtectedKey = new System.Windows.Forms.TextBox();
		this.cmbPckKey = new System.Windows.Forms.ComboBox();
		this.cmdBrowseModelsPck = new System.Windows.Forms.Button();
		this.txtModelsPckPath = new System.Windows.Forms.TextBox();
		this.lbsModelsPck = new System.Windows.Forms.Label();
		this.cmdBrowseSurfacesPck = new System.Windows.Forms.Button();
		this.txtSurfacesPckPath = new System.Windows.Forms.TextBox();
		this.lbsSurfacesPck = new System.Windows.Forms.Label();
		this.cmdBrowseConfigsPck = new System.Windows.Forms.Button();
		this.txtConfigsPckPath = new System.Windows.Forms.TextBox();
		this.lbsConfigPck = new System.Windows.Forms.Label();
		this.grpDataFiles = new System.Windows.Forms.GroupBox();
		this.cmdBrowseGShopSev3 = new System.Windows.Forms.Button();
		this.lbsgsh3 = new System.Windows.Forms.Label();
		this.txtGShopSev3Path = new System.Windows.Forms.TextBox();
		this.cmdBrowseGShop3 = new System.Windows.Forms.Button();
		this.lbsgshop3 = new System.Windows.Forms.Label();
		this.txtGShop3Path = new System.Windows.Forms.TextBox();
		this.cmdBrowseGShop2 = new System.Windows.Forms.Button();
		this.lbsgshop2 = new System.Windows.Forms.Label();
		this.txtGShop2Path = new System.Windows.Forms.TextBox();
		this.cmdBrowseGShop1 = new System.Windows.Forms.Button();
		this.lbsgshop1 = new System.Windows.Forms.Label();
		this.txtGShop1Path = new System.Windows.Forms.TextBox();
		this.cmdBrowseGShopSev2 = new System.Windows.Forms.Button();
		this.lbsgsh2 = new System.Windows.Forms.Label();
		this.txtGShopSev2Path = new System.Windows.Forms.TextBox();
		this.cmdBrowseGShop1Sev = new System.Windows.Forms.Button();
		this.lbsgsh1 = new System.Windows.Forms.Label();
		this.txtGShopSev1Path = new System.Windows.Forms.TextBox();
		this.cmdBrowseElements = new System.Windows.Forms.Button();
		this.lbsElementsPath = new System.Windows.Forms.Label();
		this.txtElementsPath = new System.Windows.Forms.TextBox();
		this.txtExtraDropPath = new System.Windows.Forms.TextBox();
		this.lbsExtraDropSev = new System.Windows.Forms.Label();
		this.cmdBrowseExtraDrop = new System.Windows.Forms.Button();
		this.txtDomain2SevPath = new System.Windows.Forms.TextBox();
		this.lbsDom2Sev = new System.Windows.Forms.Label();
		this.cmdBrowseDomain2Sev = new System.Windows.Forms.Button();
		this.txtDomainSevPath = new System.Windows.Forms.TextBox();
		this.lbsDomSev = new System.Windows.Forms.Label();
		this.cmdBrowseDomainSev = new System.Windows.Forms.Button();
		this.cmdBrowseGShopSev = new System.Windows.Forms.Button();
		this.lbsGShopSev = new System.Windows.Forms.Label();
		this.txtGShopSevPath = new System.Windows.Forms.TextBox();
		this.txtAIPolicyPath = new System.Windows.Forms.TextBox();
		this.lbsAI = new System.Windows.Forms.Label();
		this.cmdBrowseAIPolicy = new System.Windows.Forms.Button();
		this.cmdBrowseNPCGen = new System.Windows.Forms.Button();
		this.lblnpcgen = new System.Windows.Forms.Label();
		this.txtNPCGenPath = new System.Windows.Forms.TextBox();
		this.cmdBrowseGShop = new System.Windows.Forms.Button();
		this.lblgshop = new System.Windows.Forms.Label();
		this.txtGShopPath = new System.Windows.Forms.TextBox();
		this.grpShopFW = new System.Windows.Forms.GroupBox();
		this.txtShopDesc = new System.Windows.Forms.TextBox();
		this.cmdBrowseShopdirLua = new System.Windows.Forms.Button();
		this.lblshopdir_lua = new System.Windows.Forms.Label();
		this.txtShopdirLua = new System.Windows.Forms.TextBox();
		this.cmdBrowseShopDesc = new System.Windows.Forms.Button();
		this.lblshopdesc = new System.Windows.Forms.Label();
		this.tabNpcgen = new System.Windows.Forms.TabPage();
		this.grpPrecinctList = new System.Windows.Forms.GroupBox();
		this.lblGeneratePreinctList = new System.Windows.Forms.LinkLabel();
		this.dgvPrecinctList = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.grpNpcgenList = new System.Windows.Forms.GroupBox();
		this.lblGenerateNpcgenList = new System.Windows.Forms.LinkLabel();
		this.dgvNpcgenList = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.tabServer = new System.Windows.Forms.TabPage();
		this.grpPaths = new System.Windows.Forms.GroupBox();
		this.txtSSHGshopSev3Path = new System.Windows.Forms.TextBox();
		this.lbsgs3 = new System.Windows.Forms.Label();
		this.txtSSHGshopSev2Path = new System.Windows.Forms.TextBox();
		this.lbsgs2 = new System.Windows.Forms.Label();
		this.txtSSHGshopSev1Path = new System.Windows.Forms.TextBox();
		this.lbsgs1 = new System.Windows.Forms.Label();
		this.txtSSHExtraDrop = new System.Windows.Forms.TextBox();
		this.lbsSSHExtraDrop = new System.Windows.Forms.Label();
		this.txtSSHDomain2SevPath = new System.Windows.Forms.TextBox();
		this.lbsSSHDomain2Sev = new System.Windows.Forms.Label();
		this.txtSSHDomainSevPath = new System.Windows.Forms.TextBox();
		this.lbsSSHDomainSev = new System.Windows.Forms.Label();
		this.txtSSHNpcGenPath = new System.Windows.Forms.TextBox();
		this.lbsSSHNPCGEN = new System.Windows.Forms.Label();
		this.txtSSHAIPolicyPath = new System.Windows.Forms.TextBox();
		this.lbsSSHAI = new System.Windows.Forms.Label();
		this.txtSSHTasksPath = new System.Windows.Forms.TextBox();
		this.lbsSSHTasksPath = new System.Windows.Forms.Label();
		this.txtSSHGshopSevPath = new System.Windows.Forms.TextBox();
		this.lbsSSHGshopSev = new System.Windows.Forms.Label();
		this.lbsConfig = new System.Windows.Forms.Label();
		this.chkSSHUseCompression = new System.Windows.Forms.CheckBox();
		this.txtSSHElementsPath = new System.Windows.Forms.TextBox();
		this.lbsElements = new System.Windows.Forms.Label();
		this.grpServer = new System.Windows.Forms.GroupBox();
		this.lblServer = new System.Windows.Forms.Label();
		this.txtSSHServer = new System.Windows.Forms.TextBox();
		this.txtSSHLogin = new System.Windows.Forms.TextBox();
		this.txtSSHPort = new System.Windows.Forms.NumericUpDown();
		this.lblLogin = new System.Windows.Forms.Label();
		this.lblPort = new System.Windows.Forms.Label();
		this.lblPass = new System.Windows.Forms.Label();
		this.grpCommands = new System.Windows.Forms.GroupBox();
		this.cmbServerButtonAction = new System.Windows.Forms.ComboBox();
		this.lblCustomCommand = new System.Windows.Forms.Label();
		this.txtCustomCommand = new System.Windows.Forms.TextBox();
		this.lblRestartGS = new System.Windows.Forms.Label();
		this.txtRestartGS = new System.Windows.Forms.TextBox();
		this.lblSeverAction = new System.Windows.Forms.Label();
		this.tabMisc = new System.Windows.Forms.TabPage();
		this.lblTrueFalseHint = new System.Windows.Forms.Label();
		this.cmdRestoreByDefault = new System.Windows.Forms.Button();
		this.propSettings = new System.Windows.Forms.PropertyGrid();
		this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
		this.tmrHintSave = new System.Windows.Forms.Timer(this.components);
		this.grpColors.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtActionsHistoryLimit).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPckKey1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtPckKey2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtToolTipFieldsNumLimit).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtFieldHeight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtThumbSize).BeginInit();
		this.grpMobsColor.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.maxmoblevel).BeginInit();
		this.lblLanguage.SuspendLayout();
		this.Settings_Tabs.SuspendLayout();
		this.tabInterface.SuspendLayout();
		this.tableLayoutPanel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtPreviewRefineLevel).BeginInit();
		this.tabGeneral.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMaxBackupsCount).BeginInit();
		this.grpOtherEditors.SuspendLayout();
		this.grpFilters.SuspendLayout();
		this.grpFieldDoubleClickAction.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtAHistoryDropDownMenuLimit).BeginInit();
		this.grpAutoMoveNewItems.SuspendLayout();
		this.tabIcons.SuspendLayout();
		this.grpIconPaths.SuspendLayout();
		this.tabFiles.SuspendLayout();
		this.grpDescriptionsAndColorsOfItems.SuspendLayout();
		this.grpMainPaths.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvPCKs).BeginInit();
		this.grpKeys.SuspendLayout();
		this.grpDataFiles.SuspendLayout();
		this.grpShopFW.SuspendLayout();
		this.tabNpcgen.SuspendLayout();
		this.grpPrecinctList.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvPrecinctList).BeginInit();
		this.grpNpcgenList.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvNpcgenList).BeginInit();
		this.tabServer.SuspendLayout();
		this.grpPaths.SuspendLayout();
		this.grpServer.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtSSHPort).BeginInit();
		this.grpCommands.SuspendLayout();
		this.tabMisc.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.bindingSource1).BeginInit();
		base.SuspendLayout();
		this.grpColors.Controls.Add(this.chkshowmobscolor);
		this.grpColors.Controls.Add(this.chkshowitemscolor);
		this.grpColors.Controls.Add(this.chkCutFullText);
		this.grpColors.Location = new System.Drawing.Point(1176, 400);
		this.grpColors.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpColors.Name = "grpColors";
		this.grpColors.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpColors.Size = new System.Drawing.Size(277, 72);
		this.grpColors.TabIndex = 0;
		this.grpColors.TabStop = false;
		this.grpColors.Visible = false;
		this.chkshowmobscolor.AutoSize = true;
		this.chkshowmobscolor.Checked = true;
		this.chkshowmobscolor.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkshowmobscolor.Location = new System.Drawing.Point(11, 21);
		this.chkshowmobscolor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkshowmobscolor.Name = "chkshowmobscolor";
		this.chkshowmobscolor.Size = new System.Drawing.Size(175, 23);
		this.chkshowmobscolor.TabIndex = 1;
		this.chkshowmobscolor.Text = "Mobs backlight by level";
		this.chkshowmobscolor.UseVisualStyleBackColor = true;
		this.chkshowitemscolor.AutoSize = true;
		this.chkshowitemscolor.Checked = true;
		this.chkshowitemscolor.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkshowitemscolor.Location = new System.Drawing.Point(7, 0);
		this.chkshowitemscolor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkshowitemscolor.Name = "chkshowitemscolor";
		this.chkshowitemscolor.Size = new System.Drawing.Size(146, 23);
		this.chkshowitemscolor.TabIndex = 4;
		this.chkshowitemscolor.Text = "Display item colors";
		this.chkshowitemscolor.UseVisualStyleBackColor = true;
		this.chkshowitemscolor.CheckedChanged += new System.EventHandler(chkshowitemscolor_CheckedChanged);
		this.chkCutFullText.AutoSize = true;
		this.chkCutFullText.Checked = true;
		this.chkCutFullText.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkCutFullText.Enabled = false;
		this.chkCutFullText.Location = new System.Drawing.Point(-5, 0);
		this.chkCutFullText.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkCutFullText.Name = "chkCutFullText";
		this.chkCutFullText.Size = new System.Drawing.Size(217, 23);
		this.chkCutFullText.TabIndex = 13;
		this.chkCutFullText.Text = "Cut long texts (recommended)";
		this.chkCutFullText.UseVisualStyleBackColor = true;
		this.chkCutFullText.Visible = false;
		this.cmdsave.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdsave.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdsave.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdsave.Image = (System.Drawing.Image)resources.GetObject("cmdsave.Image");
		this.cmdsave.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdsave.Location = new System.Drawing.Point(5, 597);
		this.cmdsave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdsave.Name = "cmdsave";
		this.cmdsave.Size = new System.Drawing.Size(295, 38);
		this.cmdsave.TabIndex = 6;
		this.cmdsave.Text = "Save";
		this.cmdsave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdsave.UseVisualStyleBackColor = true;
		this.cmdsave.Click += new System.EventHandler(cmdsave_Click);
		this.chkloadlastfile.AutoSize = true;
		this.chkloadlastfile.Checked = true;
		this.chkloadlastfile.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkloadlastfile.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkloadlastfile.Location = new System.Drawing.Point(15, 11);
		this.chkloadlastfile.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkloadlastfile.Name = "chkloadlastfile";
		this.chkloadlastfile.Size = new System.Drawing.Size(157, 23);
		this.chkloadlastfile.TabIndex = 2;
		this.chkloadlastfile.Text = "Load last opened file";
		this.chkloadlastfile.UseVisualStyleBackColor = true;
		this.chkloadlastlist.AutoSize = true;
		this.chkloadlastlist.Checked = true;
		this.chkloadlastlist.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkloadlastlist.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkloadlastlist.Location = new System.Drawing.Point(15, 30);
		this.chkloadlastlist.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkloadlastlist.Name = "chkloadlastlist";
		this.chkloadlastlist.Size = new System.Drawing.Size(176, 23);
		this.chkloadlastlist.TabIndex = 5;
		this.chkloadlastlist.Text = "Load last selected sheet";
		this.chkloadlastlist.UseVisualStyleBackColor = true;
		this.chkautochechid.AutoSize = true;
		this.chkautochechid.Checked = true;
		this.chkautochechid.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkautochechid.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkautochechid.Location = new System.Drawing.Point(282, 78);
		this.chkautochechid.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkautochechid.Name = "chkautochechid";
		this.chkautochechid.Size = new System.Drawing.Size(256, 23);
		this.chkautochechid.TabIndex = 6;
		this.chkautochechid.Text = "Automatically check ID for duplicates";
		this.chkautochechid.UseVisualStyleBackColor = true;
		this.chkDontChangeUniqueID.AutoSize = true;
		this.chkDontChangeUniqueID.Checked = true;
		this.chkDontChangeUniqueID.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkDontChangeUniqueID.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkDontChangeUniqueID.Location = new System.Drawing.Point(282, 97);
		this.chkDontChangeUniqueID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkDontChangeUniqueID.Name = "chkDontChangeUniqueID";
		this.chkDontChangeUniqueID.Size = new System.Drawing.Size(266, 23);
		this.chkDontChangeUniqueID.TabIndex = 9;
		this.chkDontChangeUniqueID.Text = "Do not change ID for unique elements";
		this.toolTip.SetToolTip(this.chkDontChangeUniqueID, "If this option is enabled, then when the <Set unique ID> button is pressed, the ID of elements with a unique ID will not be changed.\r\nOtherwise, the ID of all selected elements will be changed.");
		this.chkDontChangeUniqueID.UseVisualStyleBackColor = true;
		this.chkShowUnknownFields.AutoSize = true;
		this.chkShowUnknownFields.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkShowUnknownFields.Location = new System.Drawing.Point(358, 54);
		this.chkShowUnknownFields.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkShowUnknownFields.Name = "chkShowUnknownFields";
		this.chkShowUnknownFields.Size = new System.Drawing.Size(160, 17);
		this.chkShowUnknownFields.TabIndex = 12;
		this.chkShowUnknownFields.Text = "Show unknown fields";
		this.chkShowUnknownFields.UseVisualStyleBackColor = true;
		this.chkShowRealValues.AutoSize = true;
		this.chkShowRealValues.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkShowRealValues.Location = new System.Drawing.Point(3, 54);
		this.chkShowRealValues.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkShowRealValues.Name = "chkShowRealValues";
		this.chkShowRealValues.Size = new System.Drawing.Size(171, 17);
		this.chkShowRealValues.TabIndex = 10;
		this.chkShowRealValues.Text = "Show in the real values";
		this.toolTip.SetToolTip(this.chkShowRealValues, "If this option is enabled, then the real value of the decoded parameters will be displayed on the left side\r\nFor example, ID");
		this.chkShowRealValues.UseVisualStyleBackColor = true;
		this.chkusealternativerecipesnames.AutoSize = true;
		this.chkusealternativerecipesnames.Checked = true;
		this.chkusealternativerecipesnames.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkusealternativerecipesnames.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkusealternativerecipesnames.Location = new System.Drawing.Point(358, 29);
		this.chkusealternativerecipesnames.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkusealternativerecipesnames.Name = "chkusealternativerecipesnames";
		this.chkusealternativerecipesnames.Size = new System.Drawing.Size(184, 17);
		this.chkusealternativerecipesnames.TabIndex = 8;
		this.chkusealternativerecipesnames.Text = "Recipe names from items";
		this.toolTip.SetToolTip(this.chkusealternativerecipesnames, resources.GetString("chkusealternativerecipesnames.ToolTip"));
		this.chkusealternativerecipesnames.UseVisualStyleBackColor = true;
		this.toolTip.AutoPopDelay = 20000;
		this.toolTip.InitialDelay = 500;
		this.toolTip.ReshowDelay = 100;
		this.cmdExtDescInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdExtDescInfo.Image = (System.Drawing.Image)resources.GetObject("cmdExtDescInfo.Image");
		this.cmdExtDescInfo.Location = new System.Drawing.Point(5, 39);
		this.cmdExtDescInfo.Name = "cmdExtDescInfo";
		this.cmdExtDescInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdExtDescInfo.TabIndex = 16;
		this.toolTip.SetToolTip(this.cmdExtDescInfo, "Additional information");
		this.cmdExtDescInfo.UseVisualStyleBackColor = true;
		this.cmdExtDescInfo.Click += new System.EventHandler(cmdExtDescInfo_Click);
		this.cmdItemColorInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdItemColorInfo.Image = (System.Drawing.Image)resources.GetObject("cmdItemColorInfo.Image");
		this.cmdItemColorInfo.Location = new System.Drawing.Point(5, 63);
		this.cmdItemColorInfo.Name = "cmdItemColorInfo";
		this.cmdItemColorInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdItemColorInfo.TabIndex = 17;
		this.toolTip.SetToolTip(this.cmdItemColorInfo, "Additional information");
		this.cmdItemColorInfo.UseVisualStyleBackColor = true;
		this.cmdItemColorInfo.Click += new System.EventHandler(cmdItemColorInfo_Click);
		this.cmdTasksInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdTasksInfo.Image = (System.Drawing.Image)resources.GetObject("cmdTasksInfo.Image");
		this.cmdTasksInfo.Location = new System.Drawing.Point(4, 240);
		this.cmdTasksInfo.Name = "cmdTasksInfo";
		this.cmdTasksInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdTasksInfo.TabIndex = 18;
		this.toolTip.SetToolTip(this.cmdTasksInfo, "Additional information");
		this.cmdTasksInfo.UseVisualStyleBackColor = true;
		this.cmdTasksInfo.Click += new System.EventHandler(cmdTasksInfo_Click);
		this.chkSortIcons.AutoSize = true;
		this.chkSortIcons.Checked = true;
		this.chkSortIcons.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkSortIcons.Location = new System.Drawing.Point(16, 77);
		this.chkSortIcons.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkSortIcons.Name = "chkSortIcons";
		this.chkSortIcons.Size = new System.Drawing.Size(372, 23);
		this.chkSortIcons.TabIndex = 22;
		this.chkSortIcons.Text = "Cut the file with icons for easy selection (recommended)";
		this.toolTip.SetToolTip(this.chkSortIcons, "If this option is enabled, then in the icon selection window there will only be vertical scrolling.");
		this.chkSortIcons.UseVisualStyleBackColor = true;
		this.cmdIconsDDSInfo.Image = (System.Drawing.Image)resources.GetObject("cmdIconsDDSInfo.Image");
		this.cmdIconsDDSInfo.Location = new System.Drawing.Point(13, 22);
		this.cmdIconsDDSInfo.Name = "cmdIconsDDSInfo";
		this.cmdIconsDDSInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdIconsDDSInfo.TabIndex = 26;
		this.toolTip.SetToolTip(this.cmdIconsDDSInfo, "Additional information");
		this.cmdIconsDDSInfo.UseVisualStyleBackColor = true;
		this.cmdIconsDDSInfo.Click += new System.EventHandler(cmdIconsDDSInfo_Click);
		this.cmdIconsTXTInfo.Image = (System.Drawing.Image)resources.GetObject("cmdIconsTXTInfo.Image");
		this.cmdIconsTXTInfo.Location = new System.Drawing.Point(13, 49);
		this.cmdIconsTXTInfo.Name = "cmdIconsTXTInfo";
		this.cmdIconsTXTInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdIconsTXTInfo.TabIndex = 30;
		this.toolTip.SetToolTip(this.cmdIconsTXTInfo, "Additional information");
		this.cmdIconsTXTInfo.UseVisualStyleBackColor = true;
		this.cmdIconsTXTInfo.Click += new System.EventHandler(cmdIconsTXTInfo_Click);
		this.cmdPathDataInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdPathDataInfo.Image = (System.Drawing.Image)resources.GetObject("cmdPathDataInfo.Image");
		this.cmdPathDataInfo.Location = new System.Drawing.Point(4, 265);
		this.cmdPathDataInfo.Name = "cmdPathDataInfo";
		this.cmdPathDataInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdPathDataInfo.TabIndex = 22;
		this.toolTip.SetToolTip(this.cmdPathDataInfo, "Additional information");
		this.cmdPathDataInfo.UseVisualStyleBackColor = true;
		this.cmdPathDataInfo.Click += new System.EventHandler(PathDataInfo_Click);
		this.cmdGShopInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdGShopInfo.Image = (System.Drawing.Image)resources.GetObject("cmdGShopInfo.Image");
		this.cmdGShopInfo.Location = new System.Drawing.Point(4, 43);
		this.cmdGShopInfo.Name = "cmdGShopInfo";
		this.cmdGShopInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdGShopInfo.TabIndex = 44;
		this.toolTip.SetToolTip(this.cmdGShopInfo, "Additional information");
		this.cmdGShopInfo.UseVisualStyleBackColor = true;
		this.cmdGShopInfo.Click += new System.EventHandler(cmdGShopInfo_Click);
		this.cmdNPCGenInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdNPCGenInfo.Image = (System.Drawing.Image)resources.GetObject("cmdNPCGenInfo.Image");
		this.cmdNPCGenInfo.Location = new System.Drawing.Point(4, 287);
		this.cmdNPCGenInfo.Name = "cmdNPCGenInfo";
		this.cmdNPCGenInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdNPCGenInfo.TabIndex = 48;
		this.toolTip.SetToolTip(this.cmdNPCGenInfo, "Additional information");
		this.cmdNPCGenInfo.UseVisualStyleBackColor = true;
		this.cmdNPCGenInfo.Click += new System.EventHandler(cmdNPCGenInfo_Click);
		this.chkWarmWhenDeletingItemWithEntries.AutoSize = true;
		this.chkWarmWhenDeletingItemWithEntries.Checked = true;
		this.chkWarmWhenDeletingItemWithEntries.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkWarmWhenDeletingItemWithEntries.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkWarmWhenDeletingItemWithEntries.Location = new System.Drawing.Point(282, 59);
		this.chkWarmWhenDeletingItemWithEntries.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkWarmWhenDeletingItemWithEntries.Name = "chkWarmWhenDeletingItemWithEntries";
		this.chkWarmWhenDeletingItemWithEntries.Size = new System.Drawing.Size(332, 23);
		this.chkWarmWhenDeletingItemWithEntries.TabIndex = 47;
		this.chkWarmWhenDeletingItemWithEntries.Text = "Warn when deleting an element with connections";
		this.toolTip.SetToolTip(this.chkWarmWhenDeletingItemWithEntries, "Warn when deleting an element with connections (only works if one element is selected)");
		this.chkWarmWhenDeletingItemWithEntries.UseVisualStyleBackColor = true;
		this.txtActionsHistoryLimit.Location = new System.Drawing.Point(223, 69);
		this.txtActionsHistoryLimit.Maximum = new decimal(new int[4] { 1000000, 0, 0, 0 });
		this.txtActionsHistoryLimit.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtActionsHistoryLimit.Name = "txtActionsHistoryLimit";
		this.txtActionsHistoryLimit.Size = new System.Drawing.Size(53, 25);
		this.txtActionsHistoryLimit.TabIndex = 50;
		this.txtActionsHistoryLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtActionsHistoryLimit, "0 - Unlimited");
		this.txtActionsHistoryLimit.Value = new decimal(new int[4] { 5000, 0, 0, 0 });
		this.cmdSSHCompressInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSSHCompressInfo.Image = (System.Drawing.Image)resources.GetObject("cmdSSHCompressInfo.Image");
		this.cmdSSHCompressInfo.Location = new System.Drawing.Point(141, 314);
		this.cmdSSHCompressInfo.Name = "cmdSSHCompressInfo";
		this.cmdSSHCompressInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdSSHCompressInfo.TabIndex = 19;
		this.toolTip.SetToolTip(this.cmdSSHCompressInfo, "Additional information");
		this.cmdSSHCompressInfo.UseVisualStyleBackColor = true;
		this.cmdSSHCompressInfo.Click += new System.EventHandler(cmdSSHCompressInfo_Click);
		this.txtSSHConfigPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHConfigPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHConfigPath.Location = new System.Drawing.Point(89, 17);
		this.txtSSHConfigPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHConfigPath.Name = "txtSSHConfigPath";
		this.txtSSHConfigPath.Size = new System.Drawing.Size(429, 25);
		this.txtSSHConfigPath.TabIndex = 21;
		this.toolTip.SetToolTip(this.txtSSHConfigPath, "Set the path to the config folder and you will not have to set the paths to the other folders");
		this.cmdSetConfigPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSetConfigPath.Image = (System.Drawing.Image)resources.GetObject("cmdSetConfigPath.Image");
		this.cmdSetConfigPath.Location = new System.Drawing.Point(521, 17);
		this.cmdSetConfigPath.Name = "cmdSetConfigPath";
		this.cmdSetConfigPath.Size = new System.Drawing.Size(26, 22);
		this.cmdSetConfigPath.TabIndex = 22;
		this.toolTip.SetToolTip(this.cmdSetConfigPath, "Set the default value for all fields below");
		this.cmdSetConfigPath.UseVisualStyleBackColor = true;
		this.cmdSetConfigPath.Click += new System.EventHandler(cmdSetConfigPath_Click);
		this.txtSSHPass.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHPass.Location = new System.Drawing.Point(324, 47);
		this.txtSSHPass.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHPass.Name = "txtSSHPass";
		this.txtSSHPass.PasswordChar = '*';
		this.txtSSHPass.Size = new System.Drawing.Size(223, 25);
		this.txtSSHPass.TabIndex = 42;
		this.toolTip.SetToolTip(this.txtSSHPass, "All SSH settings are stored in encrypted form");
		this.txtSSHPass.UseSystemPasswordChar = true;
		this.cmdAboutConfigsPck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutConfigsPck.Image = (System.Drawing.Image)resources.GetObject("cmdAboutConfigsPck.Image");
		this.cmdAboutConfigsPck.Location = new System.Drawing.Point(5, 22);
		this.cmdAboutConfigsPck.Name = "cmdAboutConfigsPck";
		this.cmdAboutConfigsPck.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutConfigsPck.TabIndex = 17;
		this.toolTip.SetToolTip(this.cmdAboutConfigsPck, "Additional information");
		this.cmdAboutConfigsPck.UseVisualStyleBackColor = true;
		this.cmdAboutConfigsPck.Visible = false;
		this.cmdAboutConfigsPck.Click += new System.EventHandler(cmdAboutConfigsPck_Click);
		this.cmdClientInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdClientInfo.Image = (System.Drawing.Image)resources.GetObject("cmdClientInfo.Image");
		this.cmdClientInfo.Location = new System.Drawing.Point(9, 7);
		this.cmdClientInfo.Name = "cmdClientInfo";
		this.cmdClientInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdClientInfo.TabIndex = 51;
		this.toolTip.SetToolTip(this.cmdClientInfo, "Additional information");
		this.cmdClientInfo.UseVisualStyleBackColor = true;
		this.cmdClientInfo.Click += new System.EventHandler(cmdClientInfo_Click);
		this.cmdAboutSurfacesPck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutSurfacesPck.Image = (System.Drawing.Image)resources.GetObject("cmdAboutSurfacesPck.Image");
		this.cmdAboutSurfacesPck.Location = new System.Drawing.Point(5, 46);
		this.cmdAboutSurfacesPck.Name = "cmdAboutSurfacesPck";
		this.cmdAboutSurfacesPck.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutSurfacesPck.TabIndex = 22;
		this.toolTip.SetToolTip(this.cmdAboutSurfacesPck, "Additional information");
		this.cmdAboutSurfacesPck.UseVisualStyleBackColor = true;
		this.cmdAboutSurfacesPck.Visible = false;
		this.cmdAboutSurfacesPck.Click += new System.EventHandler(cmdAboutSurfacesPck_Click);
		this.cmdAboutModelsPck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutModelsPck.Image = (System.Drawing.Image)resources.GetObject("cmdAboutModelsPck.Image");
		this.cmdAboutModelsPck.Location = new System.Drawing.Point(5, 70);
		this.cmdAboutModelsPck.Name = "cmdAboutModelsPck";
		this.cmdAboutModelsPck.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutModelsPck.TabIndex = 26;
		this.toolTip.SetToolTip(this.cmdAboutModelsPck, "Additional information");
		this.cmdAboutModelsPck.UseVisualStyleBackColor = true;
		this.cmdAboutModelsPck.Visible = false;
		this.cmdAboutModelsPck.Click += new System.EventHandler(cmdAboutModelsPck_Click);
		this.cmdSurfacesDirInfo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSurfacesDirInfo.Image = (System.Drawing.Image)resources.GetObject("cmdSurfacesDirInfo.Image");
		this.cmdSurfacesDirInfo.Location = new System.Drawing.Point(3, 975);
		this.cmdSurfacesDirInfo.Name = "cmdSurfacesDirInfo";
		this.cmdSurfacesDirInfo.Size = new System.Drawing.Size(26, 22);
		this.cmdSurfacesDirInfo.TabIndex = 34;
		this.toolTip.SetToolTip(this.cmdSurfacesDirInfo, "Additional information");
		this.cmdSurfacesDirInfo.UseVisualStyleBackColor = true;
		this.cmdSurfacesDirInfo.Click += new System.EventHandler(cmdSurfacesDirInfo_Click);
		this.cmdAboutFileIcon.Image = (System.Drawing.Image)resources.GetObject("cmdAboutFileIcon.Image");
		this.cmdAboutFileIcon.Location = new System.Drawing.Point(550, 9);
		this.cmdAboutFileIcon.Name = "cmdAboutFileIcon";
		this.cmdAboutFileIcon.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutFileIcon.TabIndex = 36;
		this.toolTip.SetToolTip(this.cmdAboutFileIcon, "Additional information");
		this.cmdAboutFileIcon.UseVisualStyleBackColor = true;
		this.cmdAboutFileIcon.Click += new System.EventHandler(cmdAboutFileIcon_Click);
		this.cmdAboutAIPolicy.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutAIPolicy.Image = (System.Drawing.Image)resources.GetObject("cmdAboutAIPolicy.Image");
		this.cmdAboutAIPolicy.Location = new System.Drawing.Point(4, 311);
		this.cmdAboutAIPolicy.Name = "cmdAboutAIPolicy";
		this.cmdAboutAIPolicy.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutAIPolicy.TabIndex = 52;
		this.toolTip.SetToolTip(this.cmdAboutAIPolicy, "Additional information");
		this.cmdAboutAIPolicy.UseVisualStyleBackColor = true;
		this.cmdAboutAIPolicy.Click += new System.EventHandler(cmdAboutAIPolicy_Click);
		this.cmdAboutGShopSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShopSev.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShopSev.Image");
		this.cmdAboutGShopSev.Location = new System.Drawing.Point(4, 141);
		this.cmdAboutGShopSev.Name = "cmdAboutGShopSev";
		this.cmdAboutGShopSev.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShopSev.TabIndex = 56;
		this.toolTip.SetToolTip(this.cmdAboutGShopSev, "Additional information");
		this.cmdAboutGShopSev.UseVisualStyleBackColor = true;
		this.cmdAboutGShopSev.Click += new System.EventHandler(cmdAboutGShopSev_Click);
		this.cmdAboutDomainSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutDomainSev.Image = (System.Drawing.Image)resources.GetObject("cmdAboutDomainSev.Image");
		this.cmdAboutDomainSev.Location = new System.Drawing.Point(4, 334);
		this.cmdAboutDomainSev.Name = "cmdAboutDomainSev";
		this.cmdAboutDomainSev.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutDomainSev.TabIndex = 60;
		this.toolTip.SetToolTip(this.cmdAboutDomainSev, "Additional information");
		this.cmdAboutDomainSev.UseVisualStyleBackColor = true;
		this.cmdAboutDomainSev.Click += new System.EventHandler(cmdAboutDomainSev_Click);
		this.cmdAboutDomain2Sev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutDomain2Sev.Image = (System.Drawing.Image)resources.GetObject("cmdAboutDomain2Sev.Image");
		this.cmdAboutDomain2Sev.Location = new System.Drawing.Point(4, 357);
		this.cmdAboutDomain2Sev.Name = "cmdAboutDomain2Sev";
		this.cmdAboutDomain2Sev.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutDomain2Sev.TabIndex = 64;
		this.toolTip.SetToolTip(this.cmdAboutDomain2Sev, "Additional information");
		this.cmdAboutDomain2Sev.UseVisualStyleBackColor = true;
		this.cmdAboutDomain2Sev.Click += new System.EventHandler(cmdAboutDomain2Sev_Click);
		this.cmdAboutExtraDrop.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutExtraDrop.Image = (System.Drawing.Image)resources.GetObject("cmdAboutExtraDrop.Image");
		this.cmdAboutExtraDrop.Location = new System.Drawing.Point(4, 380);
		this.cmdAboutExtraDrop.Name = "cmdAboutExtraDrop";
		this.cmdAboutExtraDrop.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutExtraDrop.TabIndex = 68;
		this.toolTip.SetToolTip(this.cmdAboutExtraDrop, "Additional information");
		this.cmdAboutExtraDrop.UseVisualStyleBackColor = true;
		this.cmdAboutExtraDrop.Click += new System.EventHandler(cmdAboutExtraDrop_Click);
		this.cmdAboutElements.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutElements.Image = (System.Drawing.Image)resources.GetObject("cmdAboutElements.Image");
		this.cmdAboutElements.Location = new System.Drawing.Point(4, 20);
		this.cmdAboutElements.Name = "cmdAboutElements";
		this.cmdAboutElements.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutElements.TabIndex = 72;
		this.toolTip.SetToolTip(this.cmdAboutElements, "Additional information");
		this.cmdAboutElements.UseVisualStyleBackColor = true;
		this.cmdAboutElements.Click += new System.EventHandler(cmdAboutElements_Click);
		this.cmdSetDefaultPaths.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSetDefaultPaths.Image = (System.Drawing.Image)resources.GetObject("cmdSetDefaultPaths.Image");
		this.cmdSetDefaultPaths.Location = new System.Drawing.Point(531, 8);
		this.cmdSetDefaultPaths.Name = "cmdSetDefaultPaths";
		this.cmdSetDefaultPaths.Size = new System.Drawing.Size(26, 22);
		this.cmdSetDefaultPaths.TabIndex = 52;
		this.toolTip.SetToolTip(this.cmdSetDefaultPaths, "Set the default value for all fields below");
		this.cmdSetDefaultPaths.UseVisualStyleBackColor = true;
		this.cmdSetDefaultPaths.Click += new System.EventHandler(cmdSetDefaultPaths_Click);
		this.txtPckKey1.Increment = new decimal(new int[4]);
		this.txtPckKey1.Location = new System.Drawing.Point(118, 17);
		this.txtPckKey1.Maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.txtPckKey1.Minimum = new decimal(new int[4] { 2147483647, 0, 0, -2147483648 });
		this.txtPckKey1.Name = "txtPckKey1";
		this.txtPckKey1.Size = new System.Drawing.Size(208, 25);
		this.txtPckKey1.TabIndex = 47;
		this.toolTip.SetToolTip(this.txtPckKey1, "KEY 1");
		this.txtPckKey2.Increment = new decimal(new int[4]);
		this.txtPckKey2.Location = new System.Drawing.Point(332, 17);
		this.txtPckKey2.Maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.txtPckKey2.Minimum = new decimal(new int[4] { 2147483647, 0, 0, -2147483648 });
		this.txtPckKey2.Name = "txtPckKey2";
		this.txtPckKey2.Size = new System.Drawing.Size(208, 25);
		this.txtPckKey2.TabIndex = 48;
		this.toolTip.SetToolTip(this.txtPckKey2, "KEY 2");
		this.txtToolTipFieldsNumLimit.Location = new System.Drawing.Point(358, 78);
		this.txtToolTipFieldsNumLimit.Maximum = new decimal(new int[4] { 999, 0, 0, 0 });
		this.txtToolTipFieldsNumLimit.Name = "txtToolTipFieldsNumLimit";
		this.txtToolTipFieldsNumLimit.Size = new System.Drawing.Size(81, 25);
		this.txtToolTipFieldsNumLimit.TabIndex = 60;
		this.txtToolTipFieldsNumLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtToolTipFieldsNumLimit, "0 - Disable tips in the element list area");
		this.txtToolTipFieldsNumLimit.Value = new decimal(new int[4] { 30, 0, 0, 0 });
		this.cmdOtherEditorInfoTasks.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOtherEditorInfoTasks.Image = (System.Drawing.Image)resources.GetObject("cmdOtherEditorInfoTasks.Image");
		this.cmdOtherEditorInfoTasks.Location = new System.Drawing.Point(6, 17);
		this.cmdOtherEditorInfoTasks.Name = "cmdOtherEditorInfoTasks";
		this.cmdOtherEditorInfoTasks.Size = new System.Drawing.Size(26, 22);
		this.cmdOtherEditorInfoTasks.TabIndex = 16;
		this.toolTip.SetToolTip(this.cmdOtherEditorInfoTasks, "Additional information");
		this.cmdOtherEditorInfoTasks.UseVisualStyleBackColor = true;
		this.cmdOtherEditorInfoTasks.Click += new System.EventHandler(cmdOtherEditorInfoTasks_Click);
		this.cmdOtherEditorInfoNpcGen.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdOtherEditorInfoNpcGen.Image = (System.Drawing.Image)resources.GetObject("cmdOtherEditorInfoNpcGen.Image");
		this.cmdOtherEditorInfoNpcGen.Location = new System.Drawing.Point(6, 41);
		this.cmdOtherEditorInfoNpcGen.Name = "cmdOtherEditorInfoNpcGen";
		this.cmdOtherEditorInfoNpcGen.Size = new System.Drawing.Size(26, 22);
		this.cmdOtherEditorInfoNpcGen.TabIndex = 17;
		this.toolTip.SetToolTip(this.cmdOtherEditorInfoNpcGen, "Additional information");
		this.cmdOtherEditorInfoNpcGen.UseVisualStyleBackColor = true;
		this.cmdOtherEditorInfoNpcGen.Click += new System.EventHandler(cmdOtherEditorInfoNpcGen_Click);
		this.chkDisableFastSearch.AutoSize = true;
		this.chkDisableFastSearch.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkDisableFastSearch.Location = new System.Drawing.Point(11, 249);
		this.chkDisableFastSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkDisableFastSearch.Name = "chkDisableFastSearch";
		this.chkDisableFastSearch.Size = new System.Drawing.Size(552, 23);
		this.chkDisableFastSearch.TabIndex = 59;
		this.chkDisableFastSearch.Text = "During fast search, do not search as you type characters (relevant for weak machines)";
		this.toolTip.SetToolTip(this.chkDisableFastSearch, "During fast search, do not search as you type characters (relevant for weak machines)");
		this.chkDisableFastSearch.UseVisualStyleBackColor = true;
		this.cmdAboutFilters.Image = (System.Drawing.Image)resources.GetObject("cmdAboutFilters.Image");
		this.cmdAboutFilters.Location = new System.Drawing.Point(208, 44);
		this.cmdAboutFilters.Name = "cmdAboutFilters";
		this.cmdAboutFilters.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutFilters.TabIndex = 14;
		this.toolTip.SetToolTip(this.cmdAboutFilters, "Additional information");
		this.cmdAboutFilters.UseVisualStyleBackColor = true;
		this.cmdAboutFilters.Click += new System.EventHandler(cmdAboutFilters_Click);
		this.cmdAboutGShopSev1.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShopSev1.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShopSev1.Image");
		this.cmdAboutGShopSev1.Location = new System.Drawing.Point(4, 164);
		this.cmdAboutGShopSev1.Name = "cmdAboutGShopSev1";
		this.cmdAboutGShopSev1.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShopSev1.TabIndex = 76;
		this.toolTip.SetToolTip(this.cmdAboutGShopSev1, "Additional information");
		this.cmdAboutGShopSev1.UseVisualStyleBackColor = true;
		this.cmdAboutGShopSev1.Click += new System.EventHandler(cmdAboutGShopSev1_Click);
		this.cmdAboutGShopSev2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShopSev2.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShopSev2.Image");
		this.cmdAboutGShopSev2.Location = new System.Drawing.Point(4, 187);
		this.cmdAboutGShopSev2.Name = "cmdAboutGShopSev2";
		this.cmdAboutGShopSev2.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShopSev2.TabIndex = 80;
		this.toolTip.SetToolTip(this.cmdAboutGShopSev2, "Additional information");
		this.cmdAboutGShopSev2.UseVisualStyleBackColor = true;
		this.cmdAboutGShopSev2.Click += new System.EventHandler(cmdAboutGShopSev2_Click);
		this.cmdAboutGShop1.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShop1.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShop1.Image");
		this.cmdAboutGShop1.Location = new System.Drawing.Point(4, 66);
		this.cmdAboutGShop1.Name = "cmdAboutGShop1";
		this.cmdAboutGShop1.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShop1.TabIndex = 84;
		this.toolTip.SetToolTip(this.cmdAboutGShop1, "Additional information");
		this.cmdAboutGShop1.UseVisualStyleBackColor = true;
		this.cmdAboutGShop1.Click += new System.EventHandler(cmdAboutGShop1_Click);
		this.cmdAboutGShop2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShop2.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShop2.Image");
		this.cmdAboutGShop2.Location = new System.Drawing.Point(4, 89);
		this.cmdAboutGShop2.Name = "cmdAboutGShop2";
		this.cmdAboutGShop2.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShop2.TabIndex = 88;
		this.toolTip.SetToolTip(this.cmdAboutGShop2, "Additional information");
		this.cmdAboutGShop2.UseVisualStyleBackColor = true;
		this.cmdAboutGShop2.Click += new System.EventHandler(cmdAboutGShop2_Click);
		this.cmdAboutGShop3.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShop3.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShop3.Image");
		this.cmdAboutGShop3.Location = new System.Drawing.Point(5, 116);
		this.cmdAboutGShop3.Name = "cmdAboutGShop3";
		this.cmdAboutGShop3.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShop3.TabIndex = 92;
		this.toolTip.SetToolTip(this.cmdAboutGShop3, "Additional information");
		this.cmdAboutGShop3.UseVisualStyleBackColor = true;
		this.cmdAboutGShop3.Click += new System.EventHandler(cmdAboutGShop3_Click);
		this.cmdAboutGShopSev3.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdAboutGShopSev3.Image = (System.Drawing.Image)resources.GetObject("cmdAboutGShopSev3.Image");
		this.cmdAboutGShopSev3.Location = new System.Drawing.Point(4, 213);
		this.cmdAboutGShopSev3.Name = "cmdAboutGShopSev3";
		this.cmdAboutGShopSev3.Size = new System.Drawing.Size(26, 22);
		this.cmdAboutGShopSev3.TabIndex = 96;
		this.toolTip.SetToolTip(this.cmdAboutGShopSev3, "Additional information");
		this.cmdAboutGShopSev3.UseVisualStyleBackColor = true;
		this.cmdAboutGShopSev3.Click += new System.EventHandler(cmdAboutGShopSev3_Click);
		this.chkUseAltFont.AutoSize = true;
		this.chkUseAltFont.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkUseAltFont.Location = new System.Drawing.Point(3, 29);
		this.chkUseAltFont.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkUseAltFont.Name = "chkUseAltFont";
		this.chkUseAltFont.Size = new System.Drawing.Size(220, 17);
		this.chkUseAltFont.TabIndex = 43;
		this.chkUseAltFont.Text = "Use an alternative font in fields";
		this.chkUseAltFont.UseVisualStyleBackColor = true;
		this.cmdBrowsePathData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowsePathData.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowsePathData.Image = (System.Drawing.Image)resources.GetObject("cmdBrowsePathData.Image");
		this.cmdBrowsePathData.Location = new System.Drawing.Point(528, 264);
		this.cmdBrowsePathData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowsePathData.Name = "cmdBrowsePathData";
		this.cmdBrowsePathData.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowsePathData.TabIndex = 21;
		this.cmdBrowsePathData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowsePathData.UseVisualStyleBackColor = true;
		this.cmdBrowsePathData.Click += new System.EventHandler(cmdBrowsePathData_Click);
		this.txtPathDataPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtPathDataPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtPathDataPath.Location = new System.Drawing.Point(124, 265);
		this.txtPathDataPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtPathDataPath.Name = "txtPathDataPath";
		this.txtPathDataPath.Size = new System.Drawing.Size(403, 25);
		this.txtPathDataPath.TabIndex = 20;
		this.lblpath.AutoSize = true;
		this.lblpath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblpath.Location = new System.Drawing.Point(30, 267);
		this.lblpath.Name = "lblpath";
		this.lblpath.Size = new System.Drawing.Size(67, 19);
		this.lblpath.TabIndex = 19;
		this.lblpath.Text = "path.data";
		this.cmdBrowseTasks.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseTasks.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseTasks.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseTasks.Image");
		this.cmdBrowseTasks.Location = new System.Drawing.Point(528, 241);
		this.cmdBrowseTasks.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseTasks.Name = "cmdBrowseTasks";
		this.cmdBrowseTasks.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseTasks.TabIndex = 15;
		this.cmdBrowseTasks.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseTasks.UseVisualStyleBackColor = true;
		this.cmdBrowseTasks.Click += new System.EventHandler(cmdBrowseTasks_Click);
		this.txtTasksPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtTasksPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtTasksPath.Location = new System.Drawing.Point(124, 241);
		this.txtTasksPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtTasksPath.Name = "txtTasksPath";
		this.txtTasksPath.Size = new System.Drawing.Size(403, 25);
		this.txtTasksPath.TabIndex = 14;
		this.lbltasks.AutoSize = true;
		this.lbltasks.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbltasks.Location = new System.Drawing.Point(30, 243);
		this.lbltasks.Name = "lbltasks";
		this.lbltasks.Size = new System.Drawing.Size(70, 19);
		this.lbltasks.TabIndex = 13;
		this.lbltasks.Text = "tasks.data";
		this.cmdBrowseColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseColor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseColor.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseColor.Image");
		this.cmdBrowseColor.Location = new System.Drawing.Point(524, 63);
		this.cmdBrowseColor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseColor.Name = "cmdBrowseColor";
		this.cmdBrowseColor.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseColor.TabIndex = 12;
		this.cmdBrowseColor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseColor.UseVisualStyleBackColor = true;
		this.cmdBrowseColor.Click += new System.EventHandler(cmdBrowseColor_Click);
		this.txtColorsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtColorsPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtColorsPath.Location = new System.Drawing.Point(123, 63);
		this.txtColorsPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtColorsPath.Name = "txtColorsPath";
		this.txtColorsPath.Size = new System.Drawing.Size(400, 25);
		this.txtColorsPath.TabIndex = 11;
		this.lblitem_color.AutoSize = true;
		this.lblitem_color.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblitem_color.Location = new System.Drawing.Point(31, 66);
		this.lblitem_color.Name = "lblitem_color";
		this.lblitem_color.Size = new System.Drawing.Size(82, 20);
		this.lblitem_color.TabIndex = 10;
		this.lblitem_color.Text = "item_color";
		this.cmdBrowseDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseDesc.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseDesc.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseDesc.Image");
		this.cmdBrowseDesc.Location = new System.Drawing.Point(524, 39);
		this.cmdBrowseDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseDesc.Name = "cmdBrowseDesc";
		this.cmdBrowseDesc.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseDesc.TabIndex = 9;
		this.cmdBrowseDesc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseDesc.UseVisualStyleBackColor = true;
		this.cmdBrowseDesc.Click += new System.EventHandler(cmdBrowseDesc_Click);
		this.txtDescriptionsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDescriptionsPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtDescriptionsPath.Location = new System.Drawing.Point(123, 39);
		this.txtDescriptionsPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtDescriptionsPath.Name = "txtDescriptionsPath";
		this.txtDescriptionsPath.Size = new System.Drawing.Size(400, 25);
		this.txtDescriptionsPath.TabIndex = 8;
		this.lblitem_ext_desc.AutoSize = true;
		this.lblitem_ext_desc.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		this.lblitem_ext_desc.Location = new System.Drawing.Point(31, 42);
		this.lblitem_ext_desc.Name = "lblitem_ext_desc";
		this.lblitem_ext_desc.Size = new System.Drawing.Size(102, 19);
		this.lblitem_ext_desc.TabIndex = 7;
		this.lblitem_ext_desc.Text = "item_ext_desc";
		this.cmdcancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdcancel.Location = new System.Drawing.Point(301, 597);
		this.cmdcancel.Name = "cmdcancel";
		this.cmdcancel.Size = new System.Drawing.Size(294, 38);
		this.cmdcancel.TabIndex = 9;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.txtDefaultCreator.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDefaultCreator.Location = new System.Drawing.Point(166, 118);
		this.txtDefaultCreator.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtDefaultCreator.Name = "txtDefaultCreator";
		this.txtDefaultCreator.Size = new System.Drawing.Size(403, 25);
		this.txtDefaultCreator.TabIndex = 15;
		this.lblDefaultCreater.Location = new System.Drawing.Point(13, 120);
		this.lblDefaultCreater.Name = "lblDefaultCreater";
		this.lblDefaultCreater.Size = new System.Drawing.Size(152, 16);
		this.lblDefaultCreater.TabIndex = 14;
		this.lblDefaultCreater.Text = "Default creator:";
		this.lblDefaultCreater.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtFieldHeight.Location = new System.Drawing.Point(243, 97);
		this.txtFieldHeight.Maximum = new decimal(new int[4] { 256, 0, 0, 0 });
		this.txtFieldHeight.Minimum = new decimal(new int[4] { 8, 0, 0, 0 });
		this.txtFieldHeight.Name = "txtFieldHeight";
		this.txtFieldHeight.Size = new System.Drawing.Size(62, 25);
		this.txtFieldHeight.TabIndex = 32;
		this.txtFieldHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtFieldHeight.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		this.lblIconSizeInFields.Location = new System.Drawing.Point(13, 99);
		this.lblIconSizeInFields.Name = "lblIconSizeInFields";
		this.lblIconSizeInFields.Size = new System.Drawing.Size(224, 16);
		this.lblIconSizeInFields.TabIndex = 31;
		this.lblIconSizeInFields.Text = "Icon size in fields (field height):";
		this.lblIconSizeInFields.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdBrowseIconsTXT.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseIconsTXT.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseIconsTXT.Image");
		this.cmdBrowseIconsTXT.Location = new System.Drawing.Point(531, 48);
		this.cmdBrowseIconsTXT.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseIconsTXT.Name = "cmdBrowseIconsTXT";
		this.cmdBrowseIconsTXT.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseIconsTXT.TabIndex = 29;
		this.cmdBrowseIconsTXT.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseIconsTXT.UseVisualStyleBackColor = true;
		this.cmdBrowseIconsTXT.Click += new System.EventHandler(cmdBrowseIconsTXT_Click);
		this.txtIconsNamesPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtIconsNamesPath.Location = new System.Drawing.Point(138, 49);
		this.txtIconsNamesPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtIconsNamesPath.Name = "txtIconsNamesPath";
		this.txtIconsNamesPath.Size = new System.Drawing.Size(391, 25);
		this.txtIconsNamesPath.TabIndex = 28;
		this.iconlist_ivtr_txt.AutoSize = true;
		this.iconlist_ivtr_txt.Location = new System.Drawing.Point(39, 51);
		this.iconlist_ivtr_txt.Name = "iconlist_ivtr_txt";
		this.iconlist_ivtr_txt.Size = new System.Drawing.Size(96, 19);
		this.iconlist_ivtr_txt.TabIndex = 27;
		this.iconlist_ivtr_txt.Text = "iconlist_ivtr.txt";
		this.cmdBrowseIconsDDS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseIconsDDS.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseIconsDDS.Image");
		this.cmdBrowseIconsDDS.Location = new System.Drawing.Point(531, 21);
		this.cmdBrowseIconsDDS.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseIconsDDS.Name = "cmdBrowseIconsDDS";
		this.cmdBrowseIconsDDS.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseIconsDDS.TabIndex = 25;
		this.cmdBrowseIconsDDS.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseIconsDDS.UseVisualStyleBackColor = true;
		this.cmdBrowseIconsDDS.Click += new System.EventHandler(cmdBrowseIconsDDS_Click);
		this.txtIconsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtIconsPath.Location = new System.Drawing.Point(138, 22);
		this.txtIconsPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtIconsPath.Name = "txtIconsPath";
		this.txtIconsPath.Size = new System.Drawing.Size(391, 25);
		this.txtIconsPath.TabIndex = 24;
		this.iconlist_ivtr_dds.AutoSize = true;
		this.iconlist_ivtr_dds.Location = new System.Drawing.Point(39, 24);
		this.iconlist_ivtr_dds.Name = "iconlist_ivtr_dds";
		this.iconlist_ivtr_dds.Size = new System.Drawing.Size(102, 19);
		this.iconlist_ivtr_dds.TabIndex = 23;
		this.iconlist_ivtr_dds.Text = "iconlist_ivtr.dds";
		this.txtThumbSize.Location = new System.Drawing.Point(243, 55);
		this.txtThumbSize.Maximum = new decimal(new int[4] { 256, 0, 0, 0 });
		this.txtThumbSize.Minimum = new decimal(new int[4] { 8, 0, 0, 0 });
		this.txtThumbSize.Name = "txtThumbSize";
		this.txtThumbSize.Size = new System.Drawing.Size(62, 25);
		this.txtThumbSize.TabIndex = 17;
		this.txtThumbSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtThumbSize.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		this.lblThumbSize.Location = new System.Drawing.Point(14, 55);
		this.lblThumbSize.Name = "lblThumbSize";
		this.lblThumbSize.Size = new System.Drawing.Size(223, 16);
		this.lblThumbSize.TabIndex = 16;
		this.lblThumbSize.Text = "Icon size in the element list:";
		this.lblThumbSize.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkShowThumbs.AutoSize = true;
		this.chkShowThumbs.Checked = true;
		this.chkShowThumbs.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkShowThumbs.Location = new System.Drawing.Point(16, 32);
		this.chkShowThumbs.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkShowThumbs.Name = "chkShowThumbs";
		this.chkShowThumbs.Size = new System.Drawing.Size(212, 23);
		this.chkShowThumbs.TabIndex = 13;
		this.chkShowThumbs.Text = "Show icons in the element list";
		this.chkShowThumbs.UseVisualStyleBackColor = true;
		this.chkShowIcons.AutoSize = true;
		this.chkShowIcons.Checked = true;
		this.chkShowIcons.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkShowIcons.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.chkShowIcons.Location = new System.Drawing.Point(16, 7);
		this.chkShowIcons.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkShowIcons.Name = "chkShowIcons";
		this.chkShowIcons.Size = new System.Drawing.Size(176, 24);
		this.chkShowIcons.TabIndex = 11;
		this.chkShowIcons.Text = "Load and show icons";
		this.chkShowIcons.UseVisualStyleBackColor = true;
		this.chkShowIcons.CheckedChanged += new System.EventHandler(chkShowIcons_CheckedChanged);
		this.grpMobsColor.Controls.Add(this.lblMaxMobLevel);
		this.grpMobsColor.Controls.Add(this.maxmoblevel);
		this.grpMobsColor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpMobsColor.Location = new System.Drawing.Point(287, 9);
		this.grpMobsColor.Name = "grpMobsColor";
		this.grpMobsColor.Size = new System.Drawing.Size(282, 51);
		this.grpMobsColor.TabIndex = 38;
		this.grpMobsColor.TabStop = false;
		this.grpMobsColor.Text = "Mobs highlighting";
		this.lblMaxMobLevel.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.lblMaxMobLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblMaxMobLevel.ForeColor = System.Drawing.Color.FromArgb(255, 120, 0);
		this.lblMaxMobLevel.Location = new System.Drawing.Point(10, 22);
		this.lblMaxMobLevel.Name = "lblMaxMobLevel";
		this.lblMaxMobLevel.Size = new System.Drawing.Size(183, 18);
		this.lblMaxMobLevel.TabIndex = 15;
		this.lblMaxMobLevel.Text = "Maximum mob level:";
		this.lblMaxMobLevel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.maxmoblevel.BackColor = System.Drawing.Color.White;
		this.maxmoblevel.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.maxmoblevel.ForeColor = System.Drawing.Color.Black;
		this.maxmoblevel.Location = new System.Drawing.Point(197, 20);
		this.maxmoblevel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.maxmoblevel.Maximum = new decimal(new int[4] { 99999, 0, 0, 0 });
		this.maxmoblevel.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.maxmoblevel.Name = "maxmoblevel";
		this.maxmoblevel.Size = new System.Drawing.Size(75, 27);
		this.maxmoblevel.TabIndex = 16;
		this.maxmoblevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.maxmoblevel.Value = new decimal(new int[4] { 150, 0, 0, 0 });
		this.lblLanguage.Controls.Add(this.cmbLanguages);
		this.lblLanguage.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblLanguage.Location = new System.Drawing.Point(11, 9);
		this.lblLanguage.Name = "lblLanguage";
		this.lblLanguage.Size = new System.Drawing.Size(270, 52);
		this.lblLanguage.TabIndex = 39;
		this.lblLanguage.TabStop = false;
		this.lblLanguage.Text = "Language";
		this.cmbLanguages.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbLanguages.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbLanguages.FormattingEnabled = true;
		this.cmbLanguages.Location = new System.Drawing.Point(8, 20);
		this.cmbLanguages.Name = "cmbLanguages";
		this.cmbLanguages.Size = new System.Drawing.Size(253, 25);
		this.cmbLanguages.TabIndex = 37;
		this.cmbLanguages.SelectedIndexChanged += new System.EventHandler(cmbLanguages_SelectedIndexChanged);
		this.Settings_Tabs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Settings_Tabs.Controls.Add(this.tabInterface);
		this.Settings_Tabs.Controls.Add(this.tabGeneral);
		this.Settings_Tabs.Controls.Add(this.tabIcons);
		this.Settings_Tabs.Controls.Add(this.tabFiles);
		this.Settings_Tabs.Controls.Add(this.tabNpcgen);
		this.Settings_Tabs.Controls.Add(this.tabServer);
		this.Settings_Tabs.Controls.Add(this.tabMisc);
		this.Settings_Tabs.Location = new System.Drawing.Point(5, 8);
		this.Settings_Tabs.Name = "Settings_Tabs";
		this.Settings_Tabs.SelectedIndex = 0;
		this.Settings_Tabs.Size = new System.Drawing.Size(590, 587);
		this.Settings_Tabs.TabIndex = 33;
		this.Settings_Tabs.SelectedIndexChanged += new System.EventHandler(Settings_Tabs_SelectedIndexChanged);
		this.tabInterface.Controls.Add(this.tableLayoutPanel1);
		this.tabInterface.Controls.Add(this.lblLanguage);
		this.tabInterface.Controls.Add(this.grpMobsColor);
		this.tabInterface.Location = new System.Drawing.Point(4, 26);
		this.tabInterface.Name = "tabInterface";
		this.tabInterface.Padding = new System.Windows.Forms.Padding(3);
		this.tabInterface.Size = new System.Drawing.Size(582, 557);
		this.tabInterface.TabIndex = 0;
		this.tabInterface.Text = "Interface";
		this.tabInterface.UseVisualStyleBackColor = true;
		this.tableLayoutPanel1.ColumnCount = 2;
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63f));
		this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37f));
		this.tableLayoutPanel1.Controls.Add(this.chkShowMainPreviewWindow, 0, 0);
		this.tableLayoutPanel1.Controls.Add(this.txtPreviewRefineLevel, 1, 4);
		this.tableLayoutPanel1.Controls.Add(this.txtToolTipFieldsNumLimit, 1, 3);
		this.tableLayoutPanel1.Controls.Add(this.chkPreviewRefine, 0, 4);
		this.tableLayoutPanel1.Controls.Add(this.chkUseAltFont, 0, 1);
		this.tableLayoutPanel1.Controls.Add(this.chkShowModelViewer, 1, 0);
		this.tableLayoutPanel1.Controls.Add(this.chkusealternativerecipesnames, 1, 1);
		this.tableLayoutPanel1.Controls.Add(this.chkShowRealValues, 0, 2);
		this.tableLayoutPanel1.Controls.Add(this.chkShowUnknownFields, 1, 2);
		this.tableLayoutPanel1.Controls.Add(this.lblToolTipFieldsNumLimit, 0, 3);
		this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 67);
		this.tableLayoutPanel1.Name = "tableLayoutPanel1";
		this.tableLayoutPanel1.RowCount = 5;
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
		this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20f));
		this.tableLayoutPanel1.Size = new System.Drawing.Size(565, 126);
		this.tableLayoutPanel1.TabIndex = 63;
		this.chkShowMainPreviewWindow.AutoSize = true;
		this.chkShowMainPreviewWindow.Checked = true;
		this.chkShowMainPreviewWindow.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkShowMainPreviewWindow.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.chkShowMainPreviewWindow.Location = new System.Drawing.Point(3, 4);
		this.chkShowMainPreviewWindow.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkShowMainPreviewWindow.Name = "chkShowMainPreviewWindow";
		this.chkShowMainPreviewWindow.Size = new System.Drawing.Size(308, 17);
		this.chkShowMainPreviewWindow.TabIndex = 62;
		this.chkShowMainPreviewWindow.Text = "Show preview window (boilers, traders)";
		this.chkShowMainPreviewWindow.UseVisualStyleBackColor = true;
		this.txtPreviewRefineLevel.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.txtPreviewRefineLevel.Location = new System.Drawing.Point(358, 103);
		this.txtPreviewRefineLevel.Maximum = new decimal(new int[4] { 12, 0, 0, 0 });
		this.txtPreviewRefineLevel.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtPreviewRefineLevel.Name = "txtPreviewRefineLevel";
		this.txtPreviewRefineLevel.Size = new System.Drawing.Size(81, 25);
		this.txtPreviewRefineLevel.TabIndex = 57;
		this.txtPreviewRefineLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtPreviewRefineLevel.Value = new decimal(new int[4] { 12, 0, 0, 0 });
		this.chkPreviewRefine.AutoSize = true;
		this.chkPreviewRefine.Checked = true;
		this.chkPreviewRefine.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkPreviewRefine.Dock = System.Windows.Forms.DockStyle.Right;
		this.chkPreviewRefine.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.chkPreviewRefine.Location = new System.Drawing.Point(168, 104);
		this.chkPreviewRefine.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkPreviewRefine.Name = "chkPreviewRefine";
		this.chkPreviewRefine.Size = new System.Drawing.Size(184, 18);
		this.chkPreviewRefine.TabIndex = 58;
		this.chkPreviewRefine.Text = "Default refinement: +";
		this.chkPreviewRefine.UseVisualStyleBackColor = true;
		this.chkPreviewRefine.CheckedChanged += new System.EventHandler(chkPreviewRefine_CheckedChanged);
		this.chkShowModelViewer.AutoSize = true;
		this.chkShowModelViewer.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.chkShowModelViewer.Location = new System.Drawing.Point(358, 4);
		this.chkShowModelViewer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkShowModelViewer.Name = "chkShowModelViewer";
		this.chkShowModelViewer.Size = new System.Drawing.Size(152, 17);
		this.chkShowModelViewer.TabIndex = 61;
		this.chkShowModelViewer.Text = "Show models (ski)";
		this.chkShowModelViewer.UseVisualStyleBackColor = true;
		this.lblToolTipFieldsNumLimit.AutoSize = true;
		this.lblToolTipFieldsNumLimit.Dock = System.Windows.Forms.DockStyle.Right;
		this.lblToolTipFieldsNumLimit.Location = new System.Drawing.Point(125, 75);
		this.lblToolTipFieldsNumLimit.Name = "lblToolTipFieldsNumLimit";
		this.lblToolTipFieldsNumLimit.Size = new System.Drawing.Size(227, 25);
		this.lblToolTipFieldsNumLimit.TabIndex = 59;
		this.lblToolTipFieldsNumLimit.Text = "Max. number of fields in the tooltip:";
		this.lblToolTipFieldsNumLimit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.tabGeneral.Controls.Add(this.chkWarnAboutUnsavedElements);
		this.tabGeneral.Controls.Add(this.chkCompressBackups);
		this.tabGeneral.Controls.Add(this.chkIgnoreApiFileNameDifference);
		this.tabGeneral.Controls.Add(this.chkExportIconsWithName);
		this.tabGeneral.Controls.Add(this.txtMaxBackupsCount);
		this.tabGeneral.Controls.Add(this.grpOtherEditors);
		this.tabGeneral.Controls.Add(this.chkFirstListIndexIs1);
		this.tabGeneral.Controls.Add(this.chkDisableFastSearch);
		this.tabGeneral.Controls.Add(this.grpFilters);
		this.tabGeneral.Controls.Add(this.lblMaxBackupsCount);
		this.tabGeneral.Controls.Add(this.grpFieldDoubleClickAction);
		this.tabGeneral.Controls.Add(this.cmbGame);
		this.tabGeneral.Controls.Add(this.lblGame);
		this.tabGeneral.Controls.Add(this.txtAHistoryDropDownMenuLimit);
		this.tabGeneral.Controls.Add(this.lblAHistoryDropDownMenuLimit);
		this.tabGeneral.Controls.Add(this.txtActionsHistoryLimit);
		this.tabGeneral.Controls.Add(this.lblActionsHistoryLimit);
		this.tabGeneral.Controls.Add(this.chkSaveActionsHistory);
		this.tabGeneral.Controls.Add(this.chkWarmWhenDeletingItemWithEntries);
		this.tabGeneral.Controls.Add(this.chkAutoUpdate);
		this.tabGeneral.Controls.Add(this.txtDefaultCreator);
		this.tabGeneral.Controls.Add(this.grpAutoMoveNewItems);
		this.tabGeneral.Controls.Add(this.lblDefaultCreater);
		this.tabGeneral.Controls.Add(this.chkloadlastfile);
		this.tabGeneral.Controls.Add(this.chkDontChangeUniqueID);
		this.tabGeneral.Controls.Add(this.chkautochechid);
		this.tabGeneral.Controls.Add(this.chkloadlastlist);
		this.tabGeneral.Location = new System.Drawing.Point(4, 26);
		this.tabGeneral.Name = "tabGeneral";
		this.tabGeneral.Padding = new System.Windows.Forms.Padding(3);
		this.tabGeneral.Size = new System.Drawing.Size(582, 557);
		this.tabGeneral.TabIndex = 1;
		this.tabGeneral.Text = "Parameters";
		this.tabGeneral.UseVisualStyleBackColor = true;
		this.chkWarnAboutUnsavedElements.AutoSize = true;
		this.chkWarnAboutUnsavedElements.Checked = true;
		this.chkWarnAboutUnsavedElements.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkWarnAboutUnsavedElements.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkWarnAboutUnsavedElements.Location = new System.Drawing.Point(11, 327);
		this.chkWarnAboutUnsavedElements.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkWarnAboutUnsavedElements.Name = "chkWarnAboutUnsavedElements";
		this.chkWarnAboutUnsavedElements.Size = new System.Drawing.Size(287, 23);
		this.chkWarnAboutUnsavedElements.TabIndex = 65;
		this.chkWarnAboutUnsavedElements.Text = "Warn about the presence of unsaved data";
		this.chkWarnAboutUnsavedElements.UseVisualStyleBackColor = true;
		this.chkCompressBackups.AutoSize = true;
		this.chkCompressBackups.Checked = true;
		this.chkCompressBackups.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkCompressBackups.Location = new System.Drawing.Point(11, 355);
		this.chkCompressBackups.Name = "chkCompressBackups";
		this.chkCompressBackups.Size = new System.Drawing.Size(256, 23);
		this.chkCompressBackups.TabIndex = 64;
		this.chkCompressBackups.Text = "Automatically archive backups (7zip) ";
		this.chkCompressBackups.UseVisualStyleBackColor = true;
		this.chkIgnoreApiFileNameDifference.AutoSize = true;
		this.chkIgnoreApiFileNameDifference.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkIgnoreApiFileNameDifference.Location = new System.Drawing.Point(11, 307);
		this.chkIgnoreApiFileNameDifference.Name = "chkIgnoreApiFileNameDifference";
		this.chkIgnoreApiFileNameDifference.Size = new System.Drawing.Size(244, 23);
		this.chkIgnoreApiFileNameDifference.TabIndex = 63;
		this.chkIgnoreApiFileNameDifference.Text = "[API] Ignore the difference in paths";
		this.chkIgnoreApiFileNameDifference.UseVisualStyleBackColor = true;
		this.chkExportIconsWithName.AutoSize = true;
		this.chkExportIconsWithName.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkExportIconsWithName.Location = new System.Drawing.Point(11, 287);
		this.chkExportIconsWithName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkExportIconsWithName.Name = "chkExportIconsWithName";
		this.chkExportIconsWithName.Size = new System.Drawing.Size(227, 23);
		this.chkExportIconsWithName.TabIndex = 62;
		this.chkExportIconsWithName.Text = "Export icons by name, not by ID";
		this.chkExportIconsWithName.UseVisualStyleBackColor = true;
		this.txtMaxBackupsCount.Location = new System.Drawing.Point(492, 355);
		this.txtMaxBackupsCount.Maximum = new decimal(new int[4] { 1000, 0, 0, 0 });
		this.txtMaxBackupsCount.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtMaxBackupsCount.Name = "txtMaxBackupsCount";
		this.txtMaxBackupsCount.Size = new System.Drawing.Size(78, 25);
		this.txtMaxBackupsCount.TabIndex = 57;
		this.txtMaxBackupsCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtMaxBackupsCount.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		this.grpOtherEditors.Controls.Add(this.cmdBrowseTasksEditor);
		this.grpOtherEditors.Controls.Add(this.cmdBrowseNpcGenEditor);
		this.grpOtherEditors.Controls.Add(this.cmdOtherEditorInfoTasks);
		this.grpOtherEditors.Controls.Add(this.lblTasksEditor);
		this.grpOtherEditors.Controls.Add(this.txtNPCGenEditor);
		this.grpOtherEditors.Controls.Add(this.txtTasksEditor);
		this.grpOtherEditors.Controls.Add(this.cmdOtherEditorInfoNpcGen);
		this.grpOtherEditors.Controls.Add(this.lblNpcGenEditor);
		this.grpOtherEditors.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpOtherEditors.Location = new System.Drawing.Point(11, 378);
		this.grpOtherEditors.Name = "grpOtherEditors";
		this.grpOtherEditors.Size = new System.Drawing.Size(559, 71);
		this.grpOtherEditors.TabIndex = 61;
		this.grpOtherEditors.TabStop = false;
		this.grpOtherEditors.Text = "Other editors";
		this.cmdBrowseTasksEditor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseTasksEditor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseTasksEditor.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseTasksEditor.Image");
		this.cmdBrowseTasksEditor.Location = new System.Drawing.Point(528, 17);
		this.cmdBrowseTasksEditor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseTasksEditor.Name = "cmdBrowseTasksEditor";
		this.cmdBrowseTasksEditor.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseTasksEditor.TabIndex = 9;
		this.cmdBrowseTasksEditor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseTasksEditor.UseVisualStyleBackColor = true;
		this.cmdBrowseTasksEditor.Click += new System.EventHandler(cmdBrowseTasksEditor_Click);
		this.cmdBrowseNpcGenEditor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseNpcGenEditor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseNpcGenEditor.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseNpcGenEditor.Image");
		this.cmdBrowseNpcGenEditor.Location = new System.Drawing.Point(528, 41);
		this.cmdBrowseNpcGenEditor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseNpcGenEditor.Name = "cmdBrowseNpcGenEditor";
		this.cmdBrowseNpcGenEditor.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseNpcGenEditor.TabIndex = 12;
		this.cmdBrowseNpcGenEditor.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseNpcGenEditor.UseVisualStyleBackColor = true;
		this.cmdBrowseNpcGenEditor.Click += new System.EventHandler(cmdBrowseNpcGenEditor_Click);
		this.lblTasksEditor.AutoSize = true;
		this.lblTasksEditor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		this.lblTasksEditor.Location = new System.Drawing.Point(32, 20);
		this.lblTasksEditor.Name = "lblTasksEditor";
		this.lblTasksEditor.Size = new System.Drawing.Size(120, 19);
		this.lblTasksEditor.TabIndex = 7;
		this.lblTasksEditor.Text = "Editor tasks.data";
		this.txtNPCGenEditor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtNPCGenEditor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtNPCGenEditor.Location = new System.Drawing.Point(176, 41);
		this.txtNPCGenEditor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtNPCGenEditor.Name = "txtNPCGenEditor";
		this.txtNPCGenEditor.Size = new System.Drawing.Size(351, 25);
		this.txtNPCGenEditor.TabIndex = 11;
		this.txtTasksEditor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtTasksEditor.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtTasksEditor.Location = new System.Drawing.Point(176, 17);
		this.txtTasksEditor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtTasksEditor.Name = "txtTasksEditor";
		this.txtTasksEditor.Size = new System.Drawing.Size(351, 25);
		this.txtTasksEditor.TabIndex = 8;
		this.lblNpcGenEditor.AutoSize = true;
		this.lblNpcGenEditor.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblNpcGenEditor.Location = new System.Drawing.Point(32, 44);
		this.lblNpcGenEditor.Name = "lblNpcGenEditor";
		this.lblNpcGenEditor.Size = new System.Drawing.Size(136, 19);
		this.lblNpcGenEditor.TabIndex = 10;
		this.lblNpcGenEditor.Text = "Editor npcgen.data";
		this.chkFirstListIndexIs1.AutoSize = true;
		this.chkFirstListIndexIs1.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkFirstListIndexIs1.Location = new System.Drawing.Point(11, 268);
		this.chkFirstListIndexIs1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkFirstListIndexIs1.Name = "chkFirstListIndexIs1";
		this.chkFirstListIndexIs1.Size = new System.Drawing.Size(292, 23);
		this.chkFirstListIndexIs1.TabIndex = 60;
		this.chkFirstListIndexIs1.Text = "Start numbering sheets from 1, not from 0";
		this.chkFirstListIndexIs1.UseVisualStyleBackColor = true;
		this.grpFilters.Controls.Add(this.cmdAboutFilters);
		this.grpFilters.Controls.Add(this.chkUseAddonsFilter);
		this.grpFilters.Controls.Add(this.chkUseSkillsFilter);
		this.grpFilters.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpFilters.Location = new System.Drawing.Point(326, 268);
		this.grpFilters.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpFilters.Name = "grpFilters";
		this.grpFilters.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.grpFilters.Size = new System.Drawing.Size(244, 76);
		this.grpFilters.TabIndex = 58;
		this.grpFilters.TabStop = false;
		this.grpFilters.Text = "Database filtering (recommended)";
		this.chkUseAddonsFilter.AutoSize = true;
		this.chkUseAddonsFilter.Checked = true;
		this.chkUseAddonsFilter.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkUseAddonsFilter.Location = new System.Drawing.Point(9, 47);
		this.chkUseAddonsFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkUseAddonsFilter.Name = "chkUseAddonsFilter";
		this.chkUseAddonsFilter.Size = new System.Drawing.Size(170, 23);
		this.chkUseAddonsFilter.TabIndex = 13;
		this.chkUseAddonsFilter.Text = "Equipment bonus filter";
		this.chkUseAddonsFilter.UseVisualStyleBackColor = true;
		this.chkUseSkillsFilter.AutoSize = true;
		this.chkUseSkillsFilter.Checked = true;
		this.chkUseSkillsFilter.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkUseSkillsFilter.Location = new System.Drawing.Point(9, 23);
		this.chkUseSkillsFilter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkUseSkillsFilter.Name = "chkUseSkillsFilter";
		this.chkUseSkillsFilter.Size = new System.Drawing.Size(214, 23);
		this.chkUseSkillsFilter.TabIndex = 11;
		this.chkUseSkillsFilter.Text = "Mob skills and pharmacy filter";
		this.chkUseSkillsFilter.UseVisualStyleBackColor = true;
		this.lblMaxBackupsCount.Location = new System.Drawing.Point(275, 356);
		this.lblMaxBackupsCount.Name = "lblMaxBackupsCount";
		this.lblMaxBackupsCount.Size = new System.Drawing.Size(214, 16);
		this.lblMaxBackupsCount.TabIndex = 56;
		this.lblMaxBackupsCount.Text = "Maximum number of backups:";
		this.lblMaxBackupsCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpFieldDoubleClickAction.Controls.Add(this.cmbFieldDoubleClickAction);
		this.grpFieldDoubleClickAction.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpFieldDoubleClickAction.Location = new System.Drawing.Point(11, 196);
		this.grpFieldDoubleClickAction.Name = "grpFieldDoubleClickAction";
		this.grpFieldDoubleClickAction.Size = new System.Drawing.Size(558, 46);
		this.grpFieldDoubleClickAction.TabIndex = 55;
		this.grpFieldDoubleClickAction.TabStop = false;
		this.grpFieldDoubleClickAction.Text = "Action by double click on the field (if the field is an item)";
		this.cmbFieldDoubleClickAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbFieldDoubleClickAction.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbFieldDoubleClickAction.FormattingEnabled = true;
		this.cmbFieldDoubleClickAction.Items.AddRange(new object[3] { "No", "Open the element selection window", "Go to the element specified in the field" });
		this.cmbFieldDoubleClickAction.Location = new System.Drawing.Point(5, 17);
		this.cmbFieldDoubleClickAction.Name = "cmbFieldDoubleClickAction";
		this.cmbFieldDoubleClickAction.Size = new System.Drawing.Size(547, 25);
		this.cmbFieldDoubleClickAction.TabIndex = 41;
		this.cmbGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGame.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbGame.FormattingEnabled = true;
		this.cmbGame.Items.AddRange(new object[11]
		{
			"Auto", "Perfect World", "Forsaken World", "Jade Dynasty", "Ether Saga Online", "HoTK(Chibi)", "Swordsman", "RWPD", "LOMA", "Rise Of God",
			"Tale Of Swords"
		});
		this.cmbGame.Location = new System.Drawing.Point(316, 19);
		this.cmbGame.Name = "cmbGame";
		this.cmbGame.Size = new System.Drawing.Size(260, 25);
		this.cmbGame.TabIndex = 53;
		this.cmbGame.SelectedIndexChanged += new System.EventHandler(cmbGame_SelectedIndexChanged);
		this.lblGame.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblGame.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblGame.Location = new System.Drawing.Point(276, 22);
		this.lblGame.Name = "lblGame";
		this.lblGame.Size = new System.Drawing.Size(43, 13);
		this.lblGame.TabIndex = 54;
		this.lblGame.Text = "Game:";
		this.lblGame.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtAHistoryDropDownMenuLimit.Location = new System.Drawing.Point(223, 93);
		this.txtAHistoryDropDownMenuLimit.Maximum = new decimal(new int[4] { 200, 0, 0, 0 });
		this.txtAHistoryDropDownMenuLimit.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		this.txtAHistoryDropDownMenuLimit.Name = "txtAHistoryDropDownMenuLimit";
		this.txtAHistoryDropDownMenuLimit.Size = new System.Drawing.Size(53, 25);
		this.txtAHistoryDropDownMenuLimit.TabIndex = 52;
		this.txtAHistoryDropDownMenuLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtAHistoryDropDownMenuLimit.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		this.lblAHistoryDropDownMenuLimit.Location = new System.Drawing.Point(6, 94);
		this.lblAHistoryDropDownMenuLimit.Name = "lblAHistoryDropDownMenuLimit";
		this.lblAHistoryDropDownMenuLimit.Size = new System.Drawing.Size(214, 16);
		this.lblAHistoryDropDownMenuLimit.TabIndex = 51;
		this.lblAHistoryDropDownMenuLimit.Text = "Number of actions in the dropdown menu:";
		this.lblAHistoryDropDownMenuLimit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblActionsHistoryLimit.Location = new System.Drawing.Point(6, 70);
		this.lblActionsHistoryLimit.Name = "lblActionsHistoryLimit";
		this.lblActionsHistoryLimit.Size = new System.Drawing.Size(214, 16);
		this.lblActionsHistoryLimit.TabIndex = 49;
		this.lblActionsHistoryLimit.Text = "Maximum number of actions:";
		this.lblActionsHistoryLimit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.chkSaveActionsHistory.AutoSize = true;
		this.chkSaveActionsHistory.Checked = true;
		this.chkSaveActionsHistory.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkSaveActionsHistory.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkSaveActionsHistory.Location = new System.Drawing.Point(15, 49);
		this.chkSaveActionsHistory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkSaveActionsHistory.Name = "chkSaveActionsHistory";
		this.chkSaveActionsHistory.Size = new System.Drawing.Size(281, 23);
		this.chkSaveActionsHistory.TabIndex = 48;
		this.chkSaveActionsHistory.Text = "Save the history of changes (Undo/Redo)";
		this.chkSaveActionsHistory.UseVisualStyleBackColor = true;
		this.chkAutoUpdate.AutoSize = true;
		this.chkAutoUpdate.Checked = true;
		this.chkAutoUpdate.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkAutoUpdate.Enabled = false;
		this.chkAutoUpdate.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.chkAutoUpdate.Location = new System.Drawing.Point(279, 22);
		this.chkAutoUpdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkAutoUpdate.Name = "chkAutoUpdate";
		this.chkAutoUpdate.Size = new System.Drawing.Size(226, 23);
		this.chkAutoUpdate.TabIndex = 46;
		this.chkAutoUpdate.Text = "Automatically check for updates";
		this.chkAutoUpdate.UseVisualStyleBackColor = true;
		this.chkAutoUpdate.Visible = false;
		this.grpAutoMoveNewItems.Controls.Add(this.cmbNewItemsPlace);
		this.grpAutoMoveNewItems.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpAutoMoveNewItems.Location = new System.Drawing.Point(11, 143);
		this.grpAutoMoveNewItems.Name = "grpAutoMoveNewItems";
		this.grpAutoMoveNewItems.Size = new System.Drawing.Size(558, 47);
		this.grpAutoMoveNewItems.TabIndex = 45;
		this.grpAutoMoveNewItems.TabStop = false;
		this.grpAutoMoveNewItems.Text = "Automatic movement of new elements";
		this.cmbNewItemsPlace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbNewItemsPlace.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbNewItemsPlace.FormattingEnabled = true;
		this.cmbNewItemsPlace.Items.AddRange(new object[3] { "Move to the end (as everywhere)", "Move to the beginning", "Place after the cloned element" });
		this.cmbNewItemsPlace.Location = new System.Drawing.Point(5, 18);
		this.cmbNewItemsPlace.Name = "cmbNewItemsPlace";
		this.cmbNewItemsPlace.Size = new System.Drawing.Size(547, 25);
		this.cmbNewItemsPlace.TabIndex = 41;
		this.tabIcons.Controls.Add(this.cmdAboutFileIcon);
		this.tabIcons.Controls.Add(this.txtFileIconTitle);
		this.tabIcons.Controls.Add(this.lblIconFileTitle);
		this.tabIcons.Controls.Add(this.grpIconPaths);
		this.tabIcons.Controls.Add(this.txtFieldHeight);
		this.tabIcons.Controls.Add(this.chkShowIcons);
		this.tabIcons.Controls.Add(this.lblIconSizeInFields);
		this.tabIcons.Controls.Add(this.chkShowThumbs);
		this.tabIcons.Controls.Add(this.lblThumbSize);
		this.tabIcons.Controls.Add(this.txtThumbSize);
		this.tabIcons.Controls.Add(this.chkSortIcons);
		this.tabIcons.Location = new System.Drawing.Point(4, 26);
		this.tabIcons.Name = "tabIcons";
		this.tabIcons.Padding = new System.Windows.Forms.Padding(3);
		this.tabIcons.Size = new System.Drawing.Size(582, 557);
		this.tabIcons.TabIndex = 2;
		this.tabIcons.Text = "Icons";
		this.tabIcons.UseVisualStyleBackColor = true;
		this.txtFileIconTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtFileIconTitle.Location = new System.Drawing.Point(392, 8);
		this.txtFileIconTitle.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtFileIconTitle.Name = "txtFileIconTitle";
		this.txtFileIconTitle.Size = new System.Drawing.Size(152, 25);
		this.txtFileIconTitle.TabIndex = 35;
		this.lblIconFileTitle.Location = new System.Drawing.Point(240, 9);
		this.lblIconFileTitle.Name = "lblIconFileTitle";
		this.lblIconFileTitle.Size = new System.Drawing.Size(146, 16);
		this.lblIconFileTitle.TabIndex = 34;
		this.lblIconFileTitle.Text = "File name in surfaces.pck:";
		this.lblIconFileTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpIconPaths.Controls.Add(this.lblIconsLoadingFromPCK);
		this.grpIconPaths.Controls.Add(this.txtIconsPath);
		this.grpIconPaths.Controls.Add(this.cmdBrowseIconsDDS);
		this.grpIconPaths.Controls.Add(this.cmdIconsDDSInfo);
		this.grpIconPaths.Controls.Add(this.iconlist_ivtr_dds);
		this.grpIconPaths.Controls.Add(this.iconlist_ivtr_txt);
		this.grpIconPaths.Controls.Add(this.cmdIconsTXTInfo);
		this.grpIconPaths.Controls.Add(this.txtIconsNamesPath);
		this.grpIconPaths.Controls.Add(this.cmdBrowseIconsTXT);
		this.grpIconPaths.Location = new System.Drawing.Point(6, 125);
		this.grpIconPaths.Name = "grpIconPaths";
		this.grpIconPaths.Size = new System.Drawing.Size(570, 81);
		this.grpIconPaths.TabIndex = 33;
		this.grpIconPaths.TabStop = false;
		this.grpIconPaths.Text = "Paths";
		this.lblIconsLoadingFromPCK.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblIconsLoadingFromPCK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.lblIconsLoadingFromPCK.ForeColor = System.Drawing.Color.Gray;
		this.lblIconsLoadingFromPCK.Location = new System.Drawing.Point(3, 21);
		this.lblIconsLoadingFromPCK.Name = "lblIconsLoadingFromPCK";
		this.lblIconsLoadingFromPCK.Size = new System.Drawing.Size(564, 57);
		this.lblIconsLoadingFromPCK.TabIndex = 31;
		this.lblIconsLoadingFromPCK.Text = "Icons are loaded directly from PCK archives";
		this.lblIconsLoadingFromPCK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblIconsLoadingFromPCK.Visible = false;
		this.tabFiles.AutoScroll = true;
		this.tabFiles.Controls.Add(this.chkUsePck);
		this.tabFiles.Controls.Add(this.cmdSurfacesDirInfo);
		this.tabFiles.Controls.Add(this.cmdSetDefaultPaths);
		this.tabFiles.Controls.Add(this.cmdBrowseSurfacesPckDir);
		this.tabFiles.Controls.Add(this.lblqshop);
		this.tabFiles.Controls.Add(this.grpDescriptionsAndColorsOfItems);
		this.tabFiles.Controls.Add(this.txtSurfacesPckDir);
		this.tabFiles.Controls.Add(this.cmdBrowseClientPath);
		this.tabFiles.Controls.Add(this.cmdClientInfo);
		this.tabFiles.Controls.Add(this.lblClientPath);
		this.tabFiles.Controls.Add(this.txtClientPath);
		this.tabFiles.Controls.Add(this.grpMainPaths);
		this.tabFiles.Controls.Add(this.grpDataFiles);
		this.tabFiles.Controls.Add(this.grpShopFW);
		this.tabFiles.Location = new System.Drawing.Point(4, 26);
		this.tabFiles.Name = "tabFiles";
		this.tabFiles.Padding = new System.Windows.Forms.Padding(3);
		this.tabFiles.Size = new System.Drawing.Size(582, 557);
		this.tabFiles.TabIndex = 3;
		this.tabFiles.Text = "Files";
		this.tabFiles.UseVisualStyleBackColor = true;
		this.chkUsePck.AutoSize = true;
		this.chkUsePck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.chkUsePck.Location = new System.Drawing.Point(8, 36);
		this.chkUsePck.Name = "chkUsePck";
		this.chkUsePck.Size = new System.Drawing.Size(86, 23);
		this.chkUsePck.TabIndex = 18;
		this.chkUsePck.Text = "Use PCK";
		this.chkUsePck.UseVisualStyleBackColor = true;
		this.chkUsePck.CheckedChanged += new System.EventHandler(chkUsePck_CheckedChanged);
		this.cmdBrowseSurfacesPckDir.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseSurfacesPckDir.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseSurfacesPckDir.Image");
		this.cmdBrowseSurfacesPckDir.Location = new System.Drawing.Point(531, 977);
		this.cmdBrowseSurfacesPckDir.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseSurfacesPckDir.Name = "cmdBrowseSurfacesPckDir";
		this.cmdBrowseSurfacesPckDir.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseSurfacesPckDir.TabIndex = 33;
		this.cmdBrowseSurfacesPckDir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseSurfacesPckDir.UseVisualStyleBackColor = true;
		this.cmdBrowseSurfacesPckDir.Click += new System.EventHandler(cmdBrowseSurfacesPckDir_Click);
		this.lblqshop.AutoSize = true;
		this.lblqshop.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblqshop.Location = new System.Drawing.Point(29, 979);
		this.lblqshop.Name = "lblqshop";
		this.lblqshop.Size = new System.Drawing.Size(68, 20);
		this.lblqshop.TabIndex = 31;
		this.lblqshop.Text = "Surfaces";
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.chkSaveDescAndColor);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.cmdBrowseDesc);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.cmdBrowseColor);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.cmdExtDescInfo);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.lblitem_ext_desc);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.txtColorsPath);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.txtDescriptionsPath);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.cmdItemColorInfo);
		this.grpDescriptionsAndColorsOfItems.Controls.Add(this.lblitem_color);
		this.grpDescriptionsAndColorsOfItems.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpDescriptionsAndColorsOfItems.Location = new System.Drawing.Point(6, 806);
		this.grpDescriptionsAndColorsOfItems.Name = "grpDescriptionsAndColorsOfItems";
		this.grpDescriptionsAndColorsOfItems.Size = new System.Drawing.Size(556, 93);
		this.grpDescriptionsAndColorsOfItems.TabIndex = 41;
		this.grpDescriptionsAndColorsOfItems.TabStop = false;
		this.grpDescriptionsAndColorsOfItems.Text = "Descriptions and colors of elements";
		this.chkSaveDescAndColor.AutoSize = true;
		this.chkSaveDescAndColor.Location = new System.Drawing.Point(9, 18);
		this.chkSaveDescAndColor.Name = "chkSaveDescAndColor";
		this.chkSaveDescAndColor.Size = new System.Drawing.Size(360, 23);
		this.chkSaveDescAndColor.TabIndex = 35;
		this.chkSaveDescAndColor.Text = "Overwrite these files even if they are loaded from PCK";
		this.chkSaveDescAndColor.UseVisualStyleBackColor = true;
		this.txtSurfacesPckDir.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSurfacesPckDir.Location = new System.Drawing.Point(85, 977);
		this.txtSurfacesPckDir.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSurfacesPckDir.Name = "txtSurfacesPckDir";
		this.txtSurfacesPckDir.Size = new System.Drawing.Size(445, 25);
		this.txtSurfacesPckDir.TabIndex = 32;
		this.cmdBrowseClientPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseClientPath.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseClientPath.Image");
		this.cmdBrowseClientPath.Location = new System.Drawing.Point(504, 8);
		this.cmdBrowseClientPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseClientPath.Name = "cmdBrowseClientPath";
		this.cmdBrowseClientPath.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseClientPath.TabIndex = 50;
		this.cmdBrowseClientPath.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseClientPath.UseVisualStyleBackColor = true;
		this.cmdBrowseClientPath.Click += new System.EventHandler(cmdBrowseClientPath_Click);
		this.lblClientPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold);
		this.lblClientPath.Location = new System.Drawing.Point(35, 10);
		this.lblClientPath.Name = "lblClientPath";
		this.lblClientPath.Size = new System.Drawing.Size(65, 19);
		this.lblClientPath.TabIndex = 48;
		this.lblClientPath.Text = "Client:";
		this.lblClientPath.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.txtClientPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtClientPath.Location = new System.Drawing.Point(101, 7);
		this.txtClientPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtClientPath.Name = "txtClientPath";
		this.txtClientPath.Size = new System.Drawing.Size(402, 25);
		this.txtClientPath.TabIndex = 49;
		this.txtClientPath.Enter += new System.EventHandler(txtClientPath_Enter);
		this.txtClientPath.Leave += new System.EventHandler(txtClientPath_Leave);
		this.grpMainPaths.Controls.Add(this.lblGeneratePcks);
		this.grpMainPaths.Controls.Add(this.dgvPCKs);
		this.grpMainPaths.Controls.Add(this.grpKeys);
		this.grpMainPaths.Controls.Add(this.cmdBrowseModelsPck);
		this.grpMainPaths.Controls.Add(this.txtModelsPckPath);
		this.grpMainPaths.Controls.Add(this.cmdAboutModelsPck);
		this.grpMainPaths.Controls.Add(this.lbsModelsPck);
		this.grpMainPaths.Controls.Add(this.cmdBrowseSurfacesPck);
		this.grpMainPaths.Controls.Add(this.txtSurfacesPckPath);
		this.grpMainPaths.Controls.Add(this.cmdAboutSurfacesPck);
		this.grpMainPaths.Controls.Add(this.lbsSurfacesPck);
		this.grpMainPaths.Controls.Add(this.cmdBrowseConfigsPck);
		this.grpMainPaths.Controls.Add(this.txtConfigsPckPath);
		this.grpMainPaths.Controls.Add(this.cmdAboutConfigsPck);
		this.grpMainPaths.Controls.Add(this.lbsConfigPck);
		this.grpMainPaths.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpMainPaths.Location = new System.Drawing.Point(3, 36);
		this.grpMainPaths.Name = "grpMainPaths";
		this.grpMainPaths.Size = new System.Drawing.Size(559, 351);
		this.grpMainPaths.TabIndex = 47;
		this.grpMainPaths.TabStop = false;
		this.grpMainPaths.Text = "                                        ";
		this.lblGeneratePcks.BackColor = System.Drawing.Color.White;
		this.lblGeneratePcks.Location = new System.Drawing.Point(377, 2);
		this.lblGeneratePcks.Name = "lblGeneratePcks";
		this.lblGeneratePcks.Size = new System.Drawing.Size(173, 13);
		this.lblGeneratePcks.TabIndex = 143;
		this.lblGeneratePcks.TabStop = true;
		this.lblGeneratePcks.Text = "Generate list of archives";
		this.lblGeneratePcks.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblGeneratePcks.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblGeneratePcks_LinkClicked);
		this.dgvPCKs.AllowUserToResizeColumns = false;
		this.dgvPCKs.AllowUserToResizeRows = false;
		this.dgvPCKs.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgvPCKs.BackgroundColor = System.Drawing.Color.White;
		this.dgvPCKs.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgvPCKs.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvPCKs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvPCKs.ColumnHeadersHeight = 29;
		this.dgvPCKs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this.dgvPCKs.ColumnHeadersVisible = false;
		this.dgvPCKs.Columns.AddRange(this.clmUsername);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPCKs.DefaultCellStyle = dataGridViewCellStyle;
		this.dgvPCKs.GridColor = System.Drawing.Color.Silver;
		this.dgvPCKs.Location = new System.Drawing.Point(3, 22);
		this.dgvPCKs.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvPCKs.MultiSelect = false;
		this.dgvPCKs.Name = "dgvPCKs";
		this.dgvPCKs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPCKs.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgvPCKs.RowHeadersVisible = false;
		this.dgvPCKs.RowHeadersWidth = 51;
		this.dgvPCKs.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvPCKs.RowsDefaultCellStyle = dataGridViewCellStyle3;
		this.dgvPCKs.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvPCKs.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPCKs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvPCKs.ShowCellToolTips = false;
		this.dgvPCKs.Size = new System.Drawing.Size(550, 271);
		this.dgvPCKs.TabIndex = 142;
		this.clmUsername.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmUsername.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmUsername.HeaderText = "Username";
		this.clmUsername.MinimumWidth = 6;
		this.clmUsername.Name = "clmUsername";
		this.clmUsername.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.grpKeys.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpKeys.Controls.Add(this.txtPckKey2);
		this.grpKeys.Controls.Add(this.txtPckKey1);
		this.grpKeys.Controls.Add(this.txtPckProtectedKey);
		this.grpKeys.Controls.Add(this.cmbPckKey);
		this.grpKeys.Location = new System.Drawing.Point(6, 297);
		this.grpKeys.Name = "grpKeys";
		this.grpKeys.Size = new System.Drawing.Size(547, 46);
		this.grpKeys.TabIndex = 27;
		this.grpKeys.TabStop = false;
		this.grpKeys.Text = "Keys";
		this.txtPckProtectedKey.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtPckProtectedKey.Enabled = false;
		this.txtPckProtectedKey.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtPckProtectedKey.Location = new System.Drawing.Point(118, 17);
		this.txtPckProtectedKey.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtPckProtectedKey.Name = "txtPckProtectedKey";
		this.txtPckProtectedKey.Size = new System.Drawing.Size(422, 25);
		this.txtPckProtectedKey.TabIndex = 44;
		this.txtPckProtectedKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.cmbPckKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPckKey.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbPckKey.FormattingEnabled = true;
		this.cmbPckKey.Items.AddRange(new object[3] { "Standard", "Custom:", "PCK Protection:" });
		this.cmbPckKey.Location = new System.Drawing.Point(6, 17);
		this.cmbPckKey.Name = "cmbPckKey";
		this.cmbPckKey.Size = new System.Drawing.Size(106, 25);
		this.cmbPckKey.TabIndex = 43;
		this.cmbPckKey.SelectedIndexChanged += new System.EventHandler(cmbPckKey_SelectedIndexChanged);
		this.cmdBrowseModelsPck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseModelsPck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseModelsPck.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseModelsPck.Image");
		this.cmdBrowseModelsPck.Location = new System.Drawing.Point(527, 70);
		this.cmdBrowseModelsPck.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseModelsPck.Name = "cmdBrowseModelsPck";
		this.cmdBrowseModelsPck.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseModelsPck.TabIndex = 25;
		this.cmdBrowseModelsPck.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseModelsPck.UseVisualStyleBackColor = true;
		this.cmdBrowseModelsPck.Visible = false;
		this.cmdBrowseModelsPck.Click += new System.EventHandler(cmdBrowseModelsPck_Click);
		this.txtModelsPckPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtModelsPckPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtModelsPckPath.Location = new System.Drawing.Point(124, 70);
		this.txtModelsPckPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtModelsPckPath.Name = "txtModelsPckPath";
		this.txtModelsPckPath.Size = new System.Drawing.Size(402, 25);
		this.txtModelsPckPath.TabIndex = 24;
		this.txtModelsPckPath.Visible = false;
		this.lbsModelsPck.AutoSize = true;
		this.lbsModelsPck.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsModelsPck.Location = new System.Drawing.Point(31, 73);
		this.lbsModelsPck.Name = "lbsModelsPck";
		this.lbsModelsPck.Size = new System.Drawing.Size(93, 20);
		this.lbsModelsPck.TabIndex = 23;
		this.lbsModelsPck.Text = "models.pck:";
		this.lbsModelsPck.Visible = false;
		this.cmdBrowseSurfacesPck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseSurfacesPck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseSurfacesPck.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseSurfacesPck.Image");
		this.cmdBrowseSurfacesPck.Location = new System.Drawing.Point(527, 46);
		this.cmdBrowseSurfacesPck.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseSurfacesPck.Name = "cmdBrowseSurfacesPck";
		this.cmdBrowseSurfacesPck.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseSurfacesPck.TabIndex = 21;
		this.cmdBrowseSurfacesPck.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseSurfacesPck.UseVisualStyleBackColor = true;
		this.cmdBrowseSurfacesPck.Visible = false;
		this.cmdBrowseSurfacesPck.Click += new System.EventHandler(cmdBrowseSurfacesPck_Click);
		this.txtSurfacesPckPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSurfacesPckPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSurfacesPckPath.Location = new System.Drawing.Point(124, 46);
		this.txtSurfacesPckPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSurfacesPckPath.Name = "txtSurfacesPckPath";
		this.txtSurfacesPckPath.Size = new System.Drawing.Size(402, 25);
		this.txtSurfacesPckPath.TabIndex = 20;
		this.txtSurfacesPckPath.Visible = false;
		this.lbsSurfacesPck.AutoSize = true;
		this.lbsSurfacesPck.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSurfacesPck.Location = new System.Drawing.Point(31, 49);
		this.lbsSurfacesPck.Name = "lbsSurfacesPck";
		this.lbsSurfacesPck.Size = new System.Drawing.Size(100, 20);
		this.lbsSurfacesPck.TabIndex = 19;
		this.lbsSurfacesPck.Text = "surfaces.pck:";
		this.lbsSurfacesPck.Visible = false;
		this.cmdBrowseConfigsPck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseConfigsPck.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseConfigsPck.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseConfigsPck.Image");
		this.cmdBrowseConfigsPck.Location = new System.Drawing.Point(527, 22);
		this.cmdBrowseConfigsPck.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseConfigsPck.Name = "cmdBrowseConfigsPck";
		this.cmdBrowseConfigsPck.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseConfigsPck.TabIndex = 12;
		this.cmdBrowseConfigsPck.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseConfigsPck.UseVisualStyleBackColor = true;
		this.cmdBrowseConfigsPck.Visible = false;
		this.cmdBrowseConfigsPck.Click += new System.EventHandler(cmdBrowseConfigsPck_Click);
		this.txtConfigsPckPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtConfigsPckPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtConfigsPckPath.Location = new System.Drawing.Point(124, 22);
		this.txtConfigsPckPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtConfigsPckPath.Name = "txtConfigsPckPath";
		this.txtConfigsPckPath.Size = new System.Drawing.Size(402, 25);
		this.txtConfigsPckPath.TabIndex = 11;
		this.txtConfigsPckPath.Visible = false;
		this.lbsConfigPck.AutoSize = true;
		this.lbsConfigPck.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsConfigPck.Location = new System.Drawing.Point(31, 25);
		this.lbsConfigPck.Name = "lbsConfigPck";
		this.lbsConfigPck.Size = new System.Drawing.Size(93, 20);
		this.lbsConfigPck.TabIndex = 10;
		this.lbsConfigPck.Text = "configs.pck:";
		this.lbsConfigPck.Visible = false;
		this.grpDataFiles.Controls.Add(this.cmdAboutGShopSev3);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShopSev3);
		this.grpDataFiles.Controls.Add(this.lbsgsh3);
		this.grpDataFiles.Controls.Add(this.txtGShopSev3Path);
		this.grpDataFiles.Controls.Add(this.cmdAboutGShop3);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShop3);
		this.grpDataFiles.Controls.Add(this.lbsgshop3);
		this.grpDataFiles.Controls.Add(this.txtGShop3Path);
		this.grpDataFiles.Controls.Add(this.cmdAboutGShop2);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShop2);
		this.grpDataFiles.Controls.Add(this.lbsgshop2);
		this.grpDataFiles.Controls.Add(this.txtGShop2Path);
		this.grpDataFiles.Controls.Add(this.cmdAboutGShop1);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShop1);
		this.grpDataFiles.Controls.Add(this.lbsgshop1);
		this.grpDataFiles.Controls.Add(this.txtGShop1Path);
		this.grpDataFiles.Controls.Add(this.cmdAboutGShopSev2);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShopSev2);
		this.grpDataFiles.Controls.Add(this.lbsgsh2);
		this.grpDataFiles.Controls.Add(this.txtGShopSev2Path);
		this.grpDataFiles.Controls.Add(this.cmdAboutGShopSev1);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShop1Sev);
		this.grpDataFiles.Controls.Add(this.lbsgsh1);
		this.grpDataFiles.Controls.Add(this.txtGShopSev1Path);
		this.grpDataFiles.Controls.Add(this.cmdAboutElements);
		this.grpDataFiles.Controls.Add(this.cmdBrowseElements);
		this.grpDataFiles.Controls.Add(this.lbsElementsPath);
		this.grpDataFiles.Controls.Add(this.txtElementsPath);
		this.grpDataFiles.Controls.Add(this.txtExtraDropPath);
		this.grpDataFiles.Controls.Add(this.lbsExtraDropSev);
		this.grpDataFiles.Controls.Add(this.cmdBrowseExtraDrop);
		this.grpDataFiles.Controls.Add(this.cmdAboutExtraDrop);
		this.grpDataFiles.Controls.Add(this.txtDomain2SevPath);
		this.grpDataFiles.Controls.Add(this.lbsDom2Sev);
		this.grpDataFiles.Controls.Add(this.cmdBrowseDomain2Sev);
		this.grpDataFiles.Controls.Add(this.cmdAboutDomain2Sev);
		this.grpDataFiles.Controls.Add(this.txtDomainSevPath);
		this.grpDataFiles.Controls.Add(this.lbsDomSev);
		this.grpDataFiles.Controls.Add(this.cmdBrowseDomainSev);
		this.grpDataFiles.Controls.Add(this.cmdAboutDomainSev);
		this.grpDataFiles.Controls.Add(this.cmdAboutGShopSev);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShopSev);
		this.grpDataFiles.Controls.Add(this.lbsGShopSev);
		this.grpDataFiles.Controls.Add(this.txtGShopSevPath);
		this.grpDataFiles.Controls.Add(this.txtAIPolicyPath);
		this.grpDataFiles.Controls.Add(this.lbsAI);
		this.grpDataFiles.Controls.Add(this.cmdBrowseAIPolicy);
		this.grpDataFiles.Controls.Add(this.cmdAboutAIPolicy);
		this.grpDataFiles.Controls.Add(this.cmdNPCGenInfo);
		this.grpDataFiles.Controls.Add(this.cmdBrowseNPCGen);
		this.grpDataFiles.Controls.Add(this.lblnpcgen);
		this.grpDataFiles.Controls.Add(this.txtNPCGenPath);
		this.grpDataFiles.Controls.Add(this.txtTasksPath);
		this.grpDataFiles.Controls.Add(this.cmdGShopInfo);
		this.grpDataFiles.Controls.Add(this.lbltasks);
		this.grpDataFiles.Controls.Add(this.cmdBrowseGShop);
		this.grpDataFiles.Controls.Add(this.cmdBrowseTasks);
		this.grpDataFiles.Controls.Add(this.lblgshop);
		this.grpDataFiles.Controls.Add(this.lblpath);
		this.grpDataFiles.Controls.Add(this.txtGShopPath);
		this.grpDataFiles.Controls.Add(this.txtPathDataPath);
		this.grpDataFiles.Controls.Add(this.cmdBrowsePathData);
		this.grpDataFiles.Controls.Add(this.cmdPathDataInfo);
		this.grpDataFiles.Controls.Add(this.cmdTasksInfo);
		this.grpDataFiles.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpDataFiles.Location = new System.Drawing.Point(3, 391);
		this.grpDataFiles.Name = "grpDataFiles";
		this.grpDataFiles.Size = new System.Drawing.Size(559, 409);
		this.grpDataFiles.TabIndex = 45;
		this.grpDataFiles.TabStop = false;
		this.grpDataFiles.Text = "Files";
		this.cmdBrowseGShopSev3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShopSev3.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShopSev3.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShopSev3.Image");
		this.cmdBrowseGShopSev3.Location = new System.Drawing.Point(528, 214);
		this.cmdBrowseGShopSev3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShopSev3.Name = "cmdBrowseGShopSev3";
		this.cmdBrowseGShopSev3.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShopSev3.TabIndex = 95;
		this.cmdBrowseGShopSev3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShopSev3.UseVisualStyleBackColor = true;
		this.cmdBrowseGShopSev3.Click += new System.EventHandler(cmdBrowseGShopSev3_Click);
		this.lbsgsh3.AutoSize = true;
		this.lbsgsh3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgsh3.Location = new System.Drawing.Point(30, 215);
		this.lbsgsh3.Name = "lbsgsh3";
		this.lbsgsh3.Size = new System.Drawing.Size(112, 20);
		this.lbsgsh3.TabIndex = 93;
		this.lbsgsh3.Text = "gshopsev3.data";
		this.txtGShopSev3Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShopSev3Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShopSev3Path.Location = new System.Drawing.Point(124, 215);
		this.txtGShopSev3Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShopSev3Path.Name = "txtGShopSev3Path";
		this.txtGShopSev3Path.Size = new System.Drawing.Size(403, 25);
		this.txtGShopSev3Path.TabIndex = 94;
		this.cmdBrowseGShop3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShop3.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShop3.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShop3.Image");
		this.cmdBrowseGShop3.Location = new System.Drawing.Point(529, 117);
		this.cmdBrowseGShop3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShop3.Name = "cmdBrowseGShop3";
		this.cmdBrowseGShop3.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShop3.TabIndex = 91;
		this.cmdBrowseGShop3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShop3.UseVisualStyleBackColor = true;
		this.cmdBrowseGShop3.Click += new System.EventHandler(cmdBrowseGShop3_Click);
		this.lbsgshop3.AutoSize = true;
		this.lbsgshop3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgshop3.Location = new System.Drawing.Point(31, 118);
		this.lbsgshop3.Name = "lbsgshop3";
		this.lbsgshop3.Size = new System.Drawing.Size(91, 20);
		this.lbsgshop3.TabIndex = 89;
		this.lbsgshop3.Text = "gshop3.data";
		this.txtGShop3Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShop3Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShop3Path.Location = new System.Drawing.Point(125, 118);
		this.txtGShop3Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShop3Path.Name = "txtGShop3Path";
		this.txtGShop3Path.Size = new System.Drawing.Size(403, 25);
		this.txtGShop3Path.TabIndex = 90;
		this.cmdBrowseGShop2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShop2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShop2.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShop2.Image");
		this.cmdBrowseGShop2.Location = new System.Drawing.Point(528, 90);
		this.cmdBrowseGShop2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShop2.Name = "cmdBrowseGShop2";
		this.cmdBrowseGShop2.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShop2.TabIndex = 87;
		this.cmdBrowseGShop2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShop2.UseVisualStyleBackColor = true;
		this.cmdBrowseGShop2.Click += new System.EventHandler(cmdBrowseGShop2_Click);
		this.lbsgshop2.AutoSize = true;
		this.lbsgshop2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgshop2.Location = new System.Drawing.Point(30, 91);
		this.lbsgshop2.Name = "lbsgshop2";
		this.lbsgshop2.Size = new System.Drawing.Size(91, 20);
		this.lbsgshop2.TabIndex = 85;
		this.lbsgshop2.Text = "gshop2.data";
		this.txtGShop2Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShop2Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShop2Path.Location = new System.Drawing.Point(124, 91);
		this.txtGShop2Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShop2Path.Name = "txtGShop2Path";
		this.txtGShop2Path.Size = new System.Drawing.Size(403, 25);
		this.txtGShop2Path.TabIndex = 86;
		this.cmdBrowseGShop1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShop1.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShop1.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShop1.Image");
		this.cmdBrowseGShop1.Location = new System.Drawing.Point(528, 67);
		this.cmdBrowseGShop1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShop1.Name = "cmdBrowseGShop1";
		this.cmdBrowseGShop1.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShop1.TabIndex = 83;
		this.cmdBrowseGShop1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShop1.UseVisualStyleBackColor = true;
		this.cmdBrowseGShop1.Click += new System.EventHandler(cmdBrowseGShop1_Click);
		this.lbsgshop1.AutoSize = true;
		this.lbsgshop1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgshop1.Location = new System.Drawing.Point(30, 68);
		this.lbsgshop1.Name = "lbsgshop1";
		this.lbsgshop1.Size = new System.Drawing.Size(91, 20);
		this.lbsgshop1.TabIndex = 81;
		this.lbsgshop1.Text = "gshop1.data";
		this.txtGShop1Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShop1Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShop1Path.Location = new System.Drawing.Point(124, 68);
		this.txtGShop1Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShop1Path.Name = "txtGShop1Path";
		this.txtGShop1Path.Size = new System.Drawing.Size(403, 25);
		this.txtGShop1Path.TabIndex = 82;
		this.cmdBrowseGShopSev2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShopSev2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShopSev2.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShopSev2.Image");
		this.cmdBrowseGShopSev2.Location = new System.Drawing.Point(528, 188);
		this.cmdBrowseGShopSev2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShopSev2.Name = "cmdBrowseGShopSev2";
		this.cmdBrowseGShopSev2.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShopSev2.TabIndex = 79;
		this.cmdBrowseGShopSev2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShopSev2.UseVisualStyleBackColor = true;
		this.cmdBrowseGShopSev2.Click += new System.EventHandler(cmdBrowseGShopSev2_Click);
		this.lbsgsh2.AutoSize = true;
		this.lbsgsh2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgsh2.Location = new System.Drawing.Point(30, 189);
		this.lbsgsh2.Name = "lbsgsh2";
		this.lbsgsh2.Size = new System.Drawing.Size(112, 20);
		this.lbsgsh2.TabIndex = 77;
		this.lbsgsh2.Text = "gshopsev2.data";
		this.txtGShopSev2Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShopSev2Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShopSev2Path.Location = new System.Drawing.Point(124, 189);
		this.txtGShopSev2Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShopSev2Path.Name = "txtGShopSev2Path";
		this.txtGShopSev2Path.Size = new System.Drawing.Size(403, 25);
		this.txtGShopSev2Path.TabIndex = 78;
		this.cmdBrowseGShop1Sev.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShop1Sev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShop1Sev.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShop1Sev.Image");
		this.cmdBrowseGShop1Sev.Location = new System.Drawing.Point(528, 165);
		this.cmdBrowseGShop1Sev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShop1Sev.Name = "cmdBrowseGShop1Sev";
		this.cmdBrowseGShop1Sev.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShop1Sev.TabIndex = 75;
		this.cmdBrowseGShop1Sev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShop1Sev.UseVisualStyleBackColor = true;
		this.cmdBrowseGShop1Sev.Click += new System.EventHandler(cmdBrowseGShop1Sev_Click);
		this.lbsgsh1.AutoSize = true;
		this.lbsgsh1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgsh1.Location = new System.Drawing.Point(30, 166);
		this.lbsgsh1.Name = "lbsgsh1";
		this.lbsgsh1.Size = new System.Drawing.Size(112, 20);
		this.lbsgsh1.TabIndex = 73;
		this.lbsgsh1.Text = "gshopsev1.data";
		this.txtGShopSev1Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShopSev1Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShopSev1Path.Location = new System.Drawing.Point(124, 166);
		this.txtGShopSev1Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShopSev1Path.Name = "txtGShopSev1Path";
		this.txtGShopSev1Path.Size = new System.Drawing.Size(403, 25);
		this.txtGShopSev1Path.TabIndex = 74;
		this.cmdBrowseElements.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseElements.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseElements.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseElements.Image");
		this.cmdBrowseElements.Location = new System.Drawing.Point(528, 21);
		this.cmdBrowseElements.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseElements.Name = "cmdBrowseElements";
		this.cmdBrowseElements.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseElements.TabIndex = 71;
		this.cmdBrowseElements.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseElements.UseVisualStyleBackColor = true;
		this.cmdBrowseElements.Click += new System.EventHandler(cmdBrowseElements_Click);
		this.lbsElementsPath.AutoSize = true;
		this.lbsElementsPath.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsElementsPath.Location = new System.Drawing.Point(30, 22);
		this.lbsElementsPath.Name = "lbsElementsPath";
		this.lbsElementsPath.Size = new System.Drawing.Size(102, 20);
		this.lbsElementsPath.TabIndex = 69;
		this.lbsElementsPath.Text = "elements.data";
		this.txtElementsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtElementsPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtElementsPath.Location = new System.Drawing.Point(124, 22);
		this.txtElementsPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtElementsPath.Name = "txtElementsPath";
		this.txtElementsPath.Size = new System.Drawing.Size(403, 25);
		this.txtElementsPath.TabIndex = 70;
		this.txtExtraDropPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtExtraDropPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtExtraDropPath.Location = new System.Drawing.Point(124, 381);
		this.txtExtraDropPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtExtraDropPath.Name = "txtExtraDropPath";
		this.txtExtraDropPath.Size = new System.Drawing.Size(403, 25);
		this.txtExtraDropPath.TabIndex = 66;
		this.lbsExtraDropSev.AutoSize = true;
		this.lbsExtraDropSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsExtraDropSev.Location = new System.Drawing.Point(30, 381);
		this.lbsExtraDropSev.Name = "lbsExtraDropSev";
		this.lbsExtraDropSev.Size = new System.Drawing.Size(103, 19);
		this.lbsExtraDropSev.TabIndex = 65;
		this.lbsExtraDropSev.Text = "extra_drops.sev";
		this.cmdBrowseExtraDrop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseExtraDrop.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseExtraDrop.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseExtraDrop.Image");
		this.cmdBrowseExtraDrop.Location = new System.Drawing.Point(528, 380);
		this.cmdBrowseExtraDrop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseExtraDrop.Name = "cmdBrowseExtraDrop";
		this.cmdBrowseExtraDrop.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseExtraDrop.TabIndex = 67;
		this.cmdBrowseExtraDrop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseExtraDrop.UseVisualStyleBackColor = true;
		this.cmdBrowseExtraDrop.Click += new System.EventHandler(cmdBrowseExtraDrop_Click);
		this.txtDomain2SevPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDomain2SevPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtDomain2SevPath.Location = new System.Drawing.Point(124, 358);
		this.txtDomain2SevPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtDomain2SevPath.Name = "txtDomain2SevPath";
		this.txtDomain2SevPath.Size = new System.Drawing.Size(403, 25);
		this.txtDomain2SevPath.TabIndex = 62;
		this.lbsDom2Sev.AutoSize = true;
		this.lbsDom2Sev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsDom2Sev.Location = new System.Drawing.Point(30, 360);
		this.lbsDom2Sev.Name = "lbsDom2Sev";
		this.lbsDom2Sev.Size = new System.Drawing.Size(86, 19);
		this.lbsDom2Sev.TabIndex = 61;
		this.lbsDom2Sev.Text = "domain2.sev";
		this.cmdBrowseDomain2Sev.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseDomain2Sev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseDomain2Sev.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseDomain2Sev.Image");
		this.cmdBrowseDomain2Sev.Location = new System.Drawing.Point(528, 357);
		this.cmdBrowseDomain2Sev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseDomain2Sev.Name = "cmdBrowseDomain2Sev";
		this.cmdBrowseDomain2Sev.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseDomain2Sev.TabIndex = 63;
		this.cmdBrowseDomain2Sev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseDomain2Sev.UseVisualStyleBackColor = true;
		this.cmdBrowseDomain2Sev.Click += new System.EventHandler(cmdBrowseDomain2Sev_Click);
		this.txtDomainSevPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtDomainSevPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtDomainSevPath.Location = new System.Drawing.Point(124, 335);
		this.txtDomainSevPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtDomainSevPath.Name = "txtDomainSevPath";
		this.txtDomainSevPath.Size = new System.Drawing.Size(403, 25);
		this.txtDomainSevPath.TabIndex = 58;
		this.lbsDomSev.AutoSize = true;
		this.lbsDomSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsDomSev.Location = new System.Drawing.Point(30, 337);
		this.lbsDomSev.Name = "lbsDomSev";
		this.lbsDomSev.Size = new System.Drawing.Size(78, 19);
		this.lbsDomSev.TabIndex = 57;
		this.lbsDomSev.Text = "domain.sev";
		this.cmdBrowseDomainSev.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseDomainSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseDomainSev.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseDomainSev.Image");
		this.cmdBrowseDomainSev.Location = new System.Drawing.Point(528, 334);
		this.cmdBrowseDomainSev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseDomainSev.Name = "cmdBrowseDomainSev";
		this.cmdBrowseDomainSev.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseDomainSev.TabIndex = 59;
		this.cmdBrowseDomainSev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseDomainSev.UseVisualStyleBackColor = true;
		this.cmdBrowseDomainSev.Click += new System.EventHandler(cmdBrowseDomainSev_Click);
		this.cmdBrowseGShopSev.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShopSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShopSev.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShopSev.Image");
		this.cmdBrowseGShopSev.Location = new System.Drawing.Point(528, 142);
		this.cmdBrowseGShopSev.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShopSev.Name = "cmdBrowseGShopSev";
		this.cmdBrowseGShopSev.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShopSev.TabIndex = 55;
		this.cmdBrowseGShopSev.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShopSev.UseVisualStyleBackColor = true;
		this.cmdBrowseGShopSev.Click += new System.EventHandler(cmdBrowseGShopSev_Click);
		this.lbsGShopSev.AutoSize = true;
		this.lbsGShopSev.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsGShopSev.Location = new System.Drawing.Point(30, 143);
		this.lbsGShopSev.Name = "lbsGShopSev";
		this.lbsGShopSev.Size = new System.Drawing.Size(104, 20);
		this.lbsGShopSev.TabIndex = 53;
		this.lbsGShopSev.Text = "gshopsev.data";
		this.txtGShopSevPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShopSevPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShopSevPath.Location = new System.Drawing.Point(124, 143);
		this.txtGShopSevPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShopSevPath.Name = "txtGShopSevPath";
		this.txtGShopSevPath.Size = new System.Drawing.Size(403, 25);
		this.txtGShopSevPath.TabIndex = 54;
		this.txtAIPolicyPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtAIPolicyPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtAIPolicyPath.Location = new System.Drawing.Point(124, 312);
		this.txtAIPolicyPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtAIPolicyPath.Name = "txtAIPolicyPath";
		this.txtAIPolicyPath.Size = new System.Drawing.Size(403, 25);
		this.txtAIPolicyPath.TabIndex = 50;
		this.lbsAI.AutoSize = true;
		this.lbsAI.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsAI.Location = new System.Drawing.Point(30, 314);
		this.lbsAI.Name = "lbsAI";
		this.lbsAI.Size = new System.Drawing.Size(84, 19);
		this.lbsAI.TabIndex = 49;
		this.lbsAI.Text = "aipolicy.data";
		this.cmdBrowseAIPolicy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseAIPolicy.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseAIPolicy.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseAIPolicy.Image");
		this.cmdBrowseAIPolicy.Location = new System.Drawing.Point(528, 311);
		this.cmdBrowseAIPolicy.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseAIPolicy.Name = "cmdBrowseAIPolicy";
		this.cmdBrowseAIPolicy.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseAIPolicy.TabIndex = 51;
		this.cmdBrowseAIPolicy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseAIPolicy.UseVisualStyleBackColor = true;
		this.cmdBrowseAIPolicy.Click += new System.EventHandler(cmdBrowseAIPolicy_Click);
		this.cmdBrowseNPCGen.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseNPCGen.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseNPCGen.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseNPCGen.Image");
		this.cmdBrowseNPCGen.Location = new System.Drawing.Point(528, 288);
		this.cmdBrowseNPCGen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseNPCGen.Name = "cmdBrowseNPCGen";
		this.cmdBrowseNPCGen.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseNPCGen.TabIndex = 47;
		this.cmdBrowseNPCGen.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseNPCGen.UseVisualStyleBackColor = true;
		this.cmdBrowseNPCGen.Click += new System.EventHandler(cmdBrowseNPCGen_Click);
		this.lblnpcgen.AutoSize = true;
		this.lblnpcgen.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblnpcgen.Location = new System.Drawing.Point(30, 289);
		this.lblnpcgen.Name = "lblnpcgen";
		this.lblnpcgen.Size = new System.Drawing.Size(84, 19);
		this.lblnpcgen.TabIndex = 45;
		this.lblnpcgen.Text = "npcgen.data";
		this.txtNPCGenPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtNPCGenPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtNPCGenPath.Location = new System.Drawing.Point(124, 289);
		this.txtNPCGenPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtNPCGenPath.Name = "txtNPCGenPath";
		this.txtNPCGenPath.Size = new System.Drawing.Size(403, 25);
		this.txtNPCGenPath.TabIndex = 46;
		this.cmdBrowseGShop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseGShop.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseGShop.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseGShop.Image");
		this.cmdBrowseGShop.Location = new System.Drawing.Point(528, 44);
		this.cmdBrowseGShop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseGShop.Name = "cmdBrowseGShop";
		this.cmdBrowseGShop.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseGShop.TabIndex = 43;
		this.cmdBrowseGShop.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseGShop.UseVisualStyleBackColor = true;
		this.cmdBrowseGShop.Click += new System.EventHandler(cmdBrowseGShop_Click);
		this.lblgshop.AutoSize = true;
		this.lblgshop.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblgshop.Location = new System.Drawing.Point(30, 45);
		this.lblgshop.Name = "lblgshop";
		this.lblgshop.Size = new System.Drawing.Size(83, 20);
		this.lblgshop.TabIndex = 41;
		this.lblgshop.Text = "gshop.data";
		this.txtGShopPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtGShopPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtGShopPath.Location = new System.Drawing.Point(124, 45);
		this.txtGShopPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtGShopPath.Name = "txtGShopPath";
		this.txtGShopPath.Size = new System.Drawing.Size(403, 25);
		this.txtGShopPath.TabIndex = 42;
		this.grpShopFW.Controls.Add(this.txtShopDesc);
		this.grpShopFW.Controls.Add(this.cmdBrowseShopdirLua);
		this.grpShopFW.Controls.Add(this.lblshopdir_lua);
		this.grpShopFW.Controls.Add(this.txtShopdirLua);
		this.grpShopFW.Controls.Add(this.cmdBrowseShopDesc);
		this.grpShopFW.Controls.Add(this.lblshopdesc);
		this.grpShopFW.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpShopFW.Location = new System.Drawing.Point(6, 903);
		this.grpShopFW.Name = "grpShopFW";
		this.grpShopFW.Size = new System.Drawing.Size(556, 69);
		this.grpShopFW.TabIndex = 40;
		this.grpShopFW.TabStop = false;
		this.grpShopFW.Text = "FW [Shop]";
		this.txtShopDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtShopDesc.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtShopDesc.Location = new System.Drawing.Point(79, 16);
		this.txtShopDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtShopDesc.Name = "txtShopDesc";
		this.txtShopDesc.Size = new System.Drawing.Size(445, 25);
		this.txtShopDesc.TabIndex = 20;
		this.cmdBrowseShopdirLua.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseShopdirLua.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseShopdirLua.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseShopdirLua.Image");
		this.cmdBrowseShopdirLua.Location = new System.Drawing.Point(525, 40);
		this.cmdBrowseShopdirLua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseShopdirLua.Name = "cmdBrowseShopdirLua";
		this.cmdBrowseShopdirLua.Size = new System.Drawing.Size(26, 22);
		this.cmdBrowseShopdirLua.TabIndex = 25;
		this.cmdBrowseShopdirLua.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseShopdirLua.UseVisualStyleBackColor = true;
		this.cmdBrowseShopdirLua.Click += new System.EventHandler(cmdBrowseShopdirLua_Click);
		this.lblshopdir_lua.AutoSize = true;
		this.lblshopdir_lua.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblshopdir_lua.Location = new System.Drawing.Point(6, 43);
		this.lblshopdir_lua.Name = "lblshopdir_lua";
		this.lblshopdir_lua.Size = new System.Drawing.Size(76, 19);
		this.lblshopdir_lua.TabIndex = 23;
		this.lblshopdir_lua.Text = "shopdir.lua";
		this.txtShopdirLua.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtShopdirLua.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtShopdirLua.Location = new System.Drawing.Point(79, 40);
		this.txtShopdirLua.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtShopdirLua.Name = "txtShopdirLua";
		this.txtShopdirLua.Size = new System.Drawing.Size(445, 25);
		this.txtShopdirLua.TabIndex = 24;
		this.cmdBrowseShopDesc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdBrowseShopDesc.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdBrowseShopDesc.Image = (System.Drawing.Image)resources.GetObject("cmdBrowseShopDesc.Image");
		this.cmdBrowseShopDesc.Location = new System.Drawing.Point(525, 15);
		this.cmdBrowseShopDesc.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.cmdBrowseShopDesc.Name = "cmdBrowseShopDesc";
		this.cmdBrowseShopDesc.Size = new System.Drawing.Size(26, 23);
		this.cmdBrowseShopDesc.TabIndex = 21;
		this.cmdBrowseShopDesc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdBrowseShopDesc.UseVisualStyleBackColor = true;
		this.cmdBrowseShopDesc.Click += new System.EventHandler(cmdBrowseShopDesc_Click);
		this.lblshopdesc.AutoSize = true;
		this.lblshopdesc.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblshopdesc.Location = new System.Drawing.Point(6, 16);
		this.lblshopdesc.Name = "lblshopdesc";
		this.lblshopdesc.Size = new System.Drawing.Size(66, 19);
		this.lblshopdesc.TabIndex = 19;
		this.lblshopdesc.Text = "shopdesc";
		this.tabNpcgen.Controls.Add(this.grpPrecinctList);
		this.tabNpcgen.Controls.Add(this.grpNpcgenList);
		this.tabNpcgen.Location = new System.Drawing.Point(4, 26);
		this.tabNpcgen.Name = "tabNpcgen";
		this.tabNpcgen.Padding = new System.Windows.Forms.Padding(3);
		this.tabNpcgen.Size = new System.Drawing.Size(582, 557);
		this.tabNpcgen.TabIndex = 5;
		this.tabNpcgen.Text = "npcgen, precinct";
		this.tabNpcgen.UseVisualStyleBackColor = true;
		this.grpPrecinctList.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpPrecinctList.Controls.Add(this.lblGeneratePreinctList);
		this.grpPrecinctList.Controls.Add(this.dgvPrecinctList);
		this.grpPrecinctList.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.grpPrecinctList.Location = new System.Drawing.Point(6, 433);
		this.grpPrecinctList.Name = "grpPrecinctList";
		this.grpPrecinctList.Size = new System.Drawing.Size(570, 125);
		this.grpPrecinctList.TabIndex = 55;
		this.grpPrecinctList.TabStop = false;
		this.grpPrecinctList.Text = "Files precinct.clt (client)";
		this.lblGeneratePreinctList.BackColor = System.Drawing.Color.White;
		this.lblGeneratePreinctList.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblGeneratePreinctList.Location = new System.Drawing.Point(274, 2);
		this.lblGeneratePreinctList.Name = "lblGeneratePreinctList";
		this.lblGeneratePreinctList.Size = new System.Drawing.Size(292, 13);
		this.lblGeneratePreinctList.TabIndex = 143;
		this.lblGeneratePreinctList.TabStop = true;
		this.lblGeneratePreinctList.Text = "Select the maps folder and generate a list of paths";
		this.lblGeneratePreinctList.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblGeneratePreinctList.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblGeneratePreinctList_LinkClicked);
		this.dgvPrecinctList.AllowUserToResizeColumns = false;
		this.dgvPrecinctList.AllowUserToResizeRows = false;
		this.dgvPrecinctList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgvPrecinctList.BackgroundColor = System.Drawing.Color.White;
		this.dgvPrecinctList.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgvPrecinctList.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvPrecinctList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvPrecinctList.ColumnHeadersHeight = 29;
		this.dgvPrecinctList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this.dgvPrecinctList.ColumnHeadersVisible = false;
		this.dgvPrecinctList.Columns.AddRange(this.dataGridViewTextBoxColumn2);
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPrecinctList.DefaultCellStyle = dataGridViewCellStyle5;
		this.dgvPrecinctList.GridColor = System.Drawing.Color.Silver;
		this.dgvPrecinctList.Location = new System.Drawing.Point(4, 22);
		this.dgvPrecinctList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvPrecinctList.MultiSelect = false;
		this.dgvPrecinctList.Name = "dgvPrecinctList";
		this.dgvPrecinctList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPrecinctList.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this.dgvPrecinctList.RowHeadersVisible = false;
		this.dgvPrecinctList.RowHeadersWidth = 51;
		this.dgvPrecinctList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvPrecinctList.RowsDefaultCellStyle = dataGridViewCellStyle7;
		this.dgvPrecinctList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvPrecinctList.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvPrecinctList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvPrecinctList.ShowCellToolTips = false;
		this.dgvPrecinctList.Size = new System.Drawing.Size(561, 96);
		this.dgvPrecinctList.TabIndex = 142;
		this.dataGridViewTextBoxColumn2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.dataGridViewTextBoxColumn2.DefaultCellStyle = dataGridViewCellStyle8;
		this.dataGridViewTextBoxColumn2.HeaderText = "Username";
		this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
		this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
		this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.grpNpcgenList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grpNpcgenList.Controls.Add(this.lblGenerateNpcgenList);
		this.grpNpcgenList.Controls.Add(this.dgvNpcgenList);
		this.grpNpcgenList.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.grpNpcgenList.Location = new System.Drawing.Point(6, 6);
		this.grpNpcgenList.Name = "grpNpcgenList";
		this.grpNpcgenList.Size = new System.Drawing.Size(570, 421);
		this.grpNpcgenList.TabIndex = 54;
		this.grpNpcgenList.TabStop = false;
		this.grpNpcgenList.Text = "Files npcgen.data (server)";
		this.lblGenerateNpcgenList.BackColor = System.Drawing.Color.White;
		this.lblGenerateNpcgenList.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblGenerateNpcgenList.Location = new System.Drawing.Point(271, 2);
		this.lblGenerateNpcgenList.Name = "lblGenerateNpcgenList";
		this.lblGenerateNpcgenList.Size = new System.Drawing.Size(295, 13);
		this.lblGenerateNpcgenList.TabIndex = 143;
		this.lblGenerateNpcgenList.TabStop = true;
		this.lblGenerateNpcgenList.Text = "Select the config folder and generate a list of paths";
		this.lblGenerateNpcgenList.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblGenerateNpcgenList.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(lblGenerateNpcgenList_LinkClicked);
		this.dgvNpcgenList.AllowUserToResizeColumns = false;
		this.dgvNpcgenList.AllowUserToResizeRows = false;
		this.dgvNpcgenList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.dgvNpcgenList.BackgroundColor = System.Drawing.Color.White;
		this.dgvNpcgenList.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgvNpcgenList.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgvNpcgenList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgvNpcgenList.ColumnHeadersHeight = 29;
		this.dgvNpcgenList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this.dgvNpcgenList.ColumnHeadersVisible = false;
		this.dgvNpcgenList.Columns.AddRange(this.dataGridViewTextBoxColumn1);
		dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
		dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
		dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
		dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvNpcgenList.DefaultCellStyle = dataGridViewCellStyle9;
		this.dgvNpcgenList.GridColor = System.Drawing.Color.Silver;
		this.dgvNpcgenList.Location = new System.Drawing.Point(4, 22);
		this.dgvNpcgenList.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgvNpcgenList.MultiSelect = false;
		this.dgvNpcgenList.Name = "dgvNpcgenList";
		this.dgvNpcgenList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvNpcgenList.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
		this.dgvNpcgenList.RowHeadersVisible = false;
		this.dgvNpcgenList.RowHeadersWidth = 51;
		this.dgvNpcgenList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		dataGridViewCellStyle11.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvNpcgenList.RowsDefaultCellStyle = dataGridViewCellStyle11;
		this.dgvNpcgenList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgvNpcgenList.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgvNpcgenList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgvNpcgenList.ShowCellToolTips = false;
		this.dgvNpcgenList.Size = new System.Drawing.Size(561, 392);
		this.dgvNpcgenList.TabIndex = 142;
		this.dataGridViewTextBoxColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.dataGridViewTextBoxColumn1.DefaultCellStyle = dataGridViewCellStyle12;
		this.dataGridViewTextBoxColumn1.HeaderText = "Username";
		this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
		this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
		this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.tabServer.AutoScroll = true;
		this.tabServer.Controls.Add(this.grpPaths);
		this.tabServer.Controls.Add(this.grpServer);
		this.tabServer.Controls.Add(this.grpCommands);
		this.tabServer.Location = new System.Drawing.Point(4, 26);
		this.tabServer.Name = "tabServer";
		this.tabServer.Padding = new System.Windows.Forms.Padding(3);
		this.tabServer.Size = new System.Drawing.Size(582, 557);
		this.tabServer.TabIndex = 5;
		this.tabServer.Text = "Server";
		this.tabServer.UseVisualStyleBackColor = true;
		this.grpPaths.Controls.Add(this.txtSSHGshopSev3Path);
		this.grpPaths.Controls.Add(this.lbsgs3);
		this.grpPaths.Controls.Add(this.txtSSHGshopSev2Path);
		this.grpPaths.Controls.Add(this.lbsgs2);
		this.grpPaths.Controls.Add(this.txtSSHGshopSev1Path);
		this.grpPaths.Controls.Add(this.lbsgs1);
		this.grpPaths.Controls.Add(this.txtSSHExtraDrop);
		this.grpPaths.Controls.Add(this.lbsSSHExtraDrop);
		this.grpPaths.Controls.Add(this.txtSSHDomain2SevPath);
		this.grpPaths.Controls.Add(this.lbsSSHDomain2Sev);
		this.grpPaths.Controls.Add(this.txtSSHDomainSevPath);
		this.grpPaths.Controls.Add(this.lbsSSHDomainSev);
		this.grpPaths.Controls.Add(this.txtSSHNpcGenPath);
		this.grpPaths.Controls.Add(this.lbsSSHNPCGEN);
		this.grpPaths.Controls.Add(this.txtSSHAIPolicyPath);
		this.grpPaths.Controls.Add(this.lbsSSHAI);
		this.grpPaths.Controls.Add(this.txtSSHTasksPath);
		this.grpPaths.Controls.Add(this.lbsSSHTasksPath);
		this.grpPaths.Controls.Add(this.txtSSHGshopSevPath);
		this.grpPaths.Controls.Add(this.lbsSSHGshopSev);
		this.grpPaths.Controls.Add(this.cmdSetConfigPath);
		this.grpPaths.Controls.Add(this.txtSSHConfigPath);
		this.grpPaths.Controls.Add(this.lbsConfig);
		this.grpPaths.Controls.Add(this.cmdSSHCompressInfo);
		this.grpPaths.Controls.Add(this.chkSSHUseCompression);
		this.grpPaths.Controls.Add(this.txtSSHElementsPath);
		this.grpPaths.Controls.Add(this.lbsElements);
		this.grpPaths.Location = new System.Drawing.Point(6, 191);
		this.grpPaths.Name = "grpPaths";
		this.grpPaths.Size = new System.Drawing.Size(554, 348);
		this.grpPaths.TabIndex = 47;
		this.grpPaths.TabStop = false;
		this.grpPaths.Text = "Paths";
		this.txtSSHGshopSev3Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHGshopSev3Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHGshopSev3Path.Location = new System.Drawing.Point(90, 139);
		this.txtSSHGshopSev3Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHGshopSev3Path.Name = "txtSSHGshopSev3Path";
		this.txtSSHGshopSev3Path.Size = new System.Drawing.Size(458, 25);
		this.txtSSHGshopSev3Path.TabIndex = 42;
		this.lbsgs3.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgs3.Location = new System.Drawing.Point(0, 143);
		this.lbsgs3.Name = "lbsgs3";
		this.lbsgs3.Size = new System.Drawing.Size(91, 13);
		this.lbsgs3.TabIndex = 41;
		this.lbsgs3.Text = "gshopsev2.data:";
		this.lbsgs3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHGshopSev2Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHGshopSev2Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHGshopSev2Path.Location = new System.Drawing.Point(89, 112);
		this.txtSSHGshopSev2Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHGshopSev2Path.Name = "txtSSHGshopSev2Path";
		this.txtSSHGshopSev2Path.Size = new System.Drawing.Size(458, 25);
		this.txtSSHGshopSev2Path.TabIndex = 40;
		this.lbsgs2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgs2.Location = new System.Drawing.Point(-1, 116);
		this.lbsgs2.Name = "lbsgs2";
		this.lbsgs2.Size = new System.Drawing.Size(91, 13);
		this.lbsgs2.TabIndex = 39;
		this.lbsgs2.Text = "gshopsev2.data:";
		this.lbsgs2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHGshopSev1Path.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHGshopSev1Path.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHGshopSev1Path.Location = new System.Drawing.Point(89, 89);
		this.txtSSHGshopSev1Path.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHGshopSev1Path.Name = "txtSSHGshopSev1Path";
		this.txtSSHGshopSev1Path.Size = new System.Drawing.Size(458, 25);
		this.txtSSHGshopSev1Path.TabIndex = 38;
		this.lbsgs1.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsgs1.Location = new System.Drawing.Point(-1, 93);
		this.lbsgs1.Name = "lbsgs1";
		this.lbsgs1.Size = new System.Drawing.Size(91, 13);
		this.lbsgs1.TabIndex = 37;
		this.lbsgs1.Text = "gshopsev1.data:";
		this.lbsgs1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHExtraDrop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHExtraDrop.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHExtraDrop.Location = new System.Drawing.Point(89, 281);
		this.txtSSHExtraDrop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHExtraDrop.Name = "txtSSHExtraDrop";
		this.txtSSHExtraDrop.Size = new System.Drawing.Size(458, 25);
		this.txtSSHExtraDrop.TabIndex = 36;
		this.lbsSSHExtraDrop.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHExtraDrop.Location = new System.Drawing.Point(1, 285);
		this.lbsSSHExtraDrop.Name = "lbsSSHExtraDrop";
		this.lbsSSHExtraDrop.Size = new System.Drawing.Size(91, 13);
		this.lbsSSHExtraDrop.TabIndex = 35;
		this.lbsSSHExtraDrop.Text = "extra_drop.sev:";
		this.lbsSSHExtraDrop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHDomain2SevPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHDomain2SevPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHDomain2SevPath.Location = new System.Drawing.Point(89, 258);
		this.txtSSHDomain2SevPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHDomain2SevPath.Name = "txtSSHDomain2SevPath";
		this.txtSSHDomain2SevPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHDomain2SevPath.TabIndex = 34;
		this.lbsSSHDomain2Sev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHDomain2Sev.Location = new System.Drawing.Point(1, 262);
		this.lbsSSHDomain2Sev.Name = "lbsSSHDomain2Sev";
		this.lbsSSHDomain2Sev.Size = new System.Drawing.Size(82, 13);
		this.lbsSSHDomain2Sev.TabIndex = 33;
		this.lbsSSHDomain2Sev.Text = "domain2.sev:";
		this.lbsSSHDomain2Sev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHDomainSevPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHDomainSevPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHDomainSevPath.Location = new System.Drawing.Point(89, 235);
		this.txtSSHDomainSevPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHDomainSevPath.Name = "txtSSHDomainSevPath";
		this.txtSSHDomainSevPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHDomainSevPath.TabIndex = 32;
		this.lbsSSHDomainSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHDomainSev.Location = new System.Drawing.Point(1, 239);
		this.lbsSSHDomainSev.Name = "lbsSSHDomainSev";
		this.lbsSSHDomainSev.Size = new System.Drawing.Size(82, 13);
		this.lbsSSHDomainSev.TabIndex = 31;
		this.lbsSSHDomainSev.Text = "domain.sev:";
		this.lbsSSHDomainSev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHNpcGenPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHNpcGenPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHNpcGenPath.Location = new System.Drawing.Point(89, 212);
		this.txtSSHNpcGenPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHNpcGenPath.Name = "txtSSHNpcGenPath";
		this.txtSSHNpcGenPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHNpcGenPath.TabIndex = 30;
		this.lbsSSHNPCGEN.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHNPCGEN.Location = new System.Drawing.Point(1, 216);
		this.lbsSSHNPCGEN.Name = "lbsSSHNPCGEN";
		this.lbsSSHNPCGEN.Size = new System.Drawing.Size(82, 13);
		this.lbsSSHNPCGEN.TabIndex = 29;
		this.lbsSSHNPCGEN.Text = "npcgen.data:";
		this.lbsSSHNPCGEN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHAIPolicyPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHAIPolicyPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHAIPolicyPath.Location = new System.Drawing.Point(89, 189);
		this.txtSSHAIPolicyPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHAIPolicyPath.Name = "txtSSHAIPolicyPath";
		this.txtSSHAIPolicyPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHAIPolicyPath.TabIndex = 28;
		this.lbsSSHAI.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHAI.Location = new System.Drawing.Point(1, 193);
		this.lbsSSHAI.Name = "lbsSSHAI";
		this.lbsSSHAI.Size = new System.Drawing.Size(82, 13);
		this.lbsSSHAI.TabIndex = 27;
		this.lbsSSHAI.Text = "aipolicy.data:";
		this.lbsSSHAI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHTasksPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHTasksPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHTasksPath.Location = new System.Drawing.Point(89, 166);
		this.txtSSHTasksPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHTasksPath.Name = "txtSSHTasksPath";
		this.txtSSHTasksPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHTasksPath.TabIndex = 26;
		this.lbsSSHTasksPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHTasksPath.Location = new System.Drawing.Point(1, 170);
		this.lbsSSHTasksPath.Name = "lbsSSHTasksPath";
		this.lbsSSHTasksPath.Size = new System.Drawing.Size(82, 13);
		this.lbsSSHTasksPath.TabIndex = 25;
		this.lbsSSHTasksPath.Text = "tasks.data:";
		this.lbsSSHTasksPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHGshopSevPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHGshopSevPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHGshopSevPath.Location = new System.Drawing.Point(89, 66);
		this.txtSSHGshopSevPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHGshopSevPath.Name = "txtSSHGshopSevPath";
		this.txtSSHGshopSevPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHGshopSevPath.TabIndex = 24;
		this.lbsSSHGshopSev.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsSSHGshopSev.Location = new System.Drawing.Point(1, 70);
		this.lbsSSHGshopSev.Name = "lbsSSHGshopSev";
		this.lbsSSHGshopSev.Size = new System.Drawing.Size(91, 13);
		this.lbsSSHGshopSev.TabIndex = 23;
		this.lbsSSHGshopSev.Text = "gshopsev.data:";
		this.lbsSSHGshopSev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lbsConfig.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsConfig.Location = new System.Drawing.Point(1, 21);
		this.lbsConfig.Name = "lbsConfig";
		this.lbsConfig.Size = new System.Drawing.Size(82, 13);
		this.lbsConfig.TabIndex = 20;
		this.lbsConfig.Text = "config:";
		this.lbsConfig.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.chkSSHUseCompression.AutoSize = true;
		this.chkSSHUseCompression.Checked = true;
		this.chkSSHUseCompression.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkSSHUseCompression.Location = new System.Drawing.Point(173, 318);
		this.chkSSHUseCompression.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkSSHUseCompression.Name = "chkSSHUseCompression";
		this.chkSSHUseCompression.Size = new System.Drawing.Size(277, 23);
		this.chkSSHUseCompression.TabIndex = 17;
		this.chkSSHUseCompression.Text = "Use compression (7z) when sending files";
		this.chkSSHUseCompression.UseVisualStyleBackColor = true;
		this.txtSSHElementsPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtSSHElementsPath.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHElementsPath.Location = new System.Drawing.Point(89, 43);
		this.txtSSHElementsPath.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHElementsPath.Name = "txtSSHElementsPath";
		this.txtSSHElementsPath.Size = new System.Drawing.Size(458, 25);
		this.txtSSHElementsPath.TabIndex = 16;
		this.lbsElements.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lbsElements.Location = new System.Drawing.Point(1, 47);
		this.lbsElements.Name = "lbsElements";
		this.lbsElements.Size = new System.Drawing.Size(82, 13);
		this.lbsElements.TabIndex = 15;
		this.lbsElements.Text = "elements.data:";
		this.lbsElements.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.grpServer.Controls.Add(this.lblServer);
		this.grpServer.Controls.Add(this.txtSSHServer);
		this.grpServer.Controls.Add(this.txtSSHLogin);
		this.grpServer.Controls.Add(this.txtSSHPort);
		this.grpServer.Controls.Add(this.lblLogin);
		this.grpServer.Controls.Add(this.lblPort);
		this.grpServer.Controls.Add(this.txtSSHPass);
		this.grpServer.Controls.Add(this.lblPass);
		this.grpServer.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.grpServer.Location = new System.Drawing.Point(6, 6);
		this.grpServer.Name = "grpServer";
		this.grpServer.Size = new System.Drawing.Size(553, 76);
		this.grpServer.TabIndex = 41;
		this.grpServer.TabStop = false;
		this.grpServer.Text = "Interaction with the server via SSH";
		this.lblServer.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblServer.Location = new System.Drawing.Point(8, 25);
		this.lblServer.Name = "lblServer";
		this.lblServer.Size = new System.Drawing.Size(49, 13);
		this.lblServer.TabIndex = 45;
		this.lblServer.Text = "Server:";
		this.lblServer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtSSHServer.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHServer.Location = new System.Drawing.Point(58, 22);
		this.txtSSHServer.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHServer.Name = "txtSSHServer";
		this.txtSSHServer.Size = new System.Drawing.Size(373, 25);
		this.txtSSHServer.TabIndex = 46;
		this.txtSSHLogin.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtSSHLogin.Location = new System.Drawing.Point(58, 47);
		this.txtSSHLogin.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtSSHLogin.Name = "txtSSHLogin";
		this.txtSSHLogin.Size = new System.Drawing.Size(210, 25);
		this.txtSSHLogin.TabIndex = 40;
		this.txtSSHPort.Location = new System.Drawing.Point(480, 22);
		this.txtSSHPort.Maximum = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.txtSSHPort.Name = "txtSSHPort";
		this.txtSSHPort.Size = new System.Drawing.Size(67, 25);
		this.txtSSHPort.TabIndex = 44;
		this.txtSSHPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtSSHPort.Value = new decimal(new int[4] { 22, 0, 0, 0 });
		this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblLogin.Location = new System.Drawing.Point(8, 53);
		this.lblLogin.Name = "lblLogin";
		this.lblLogin.Size = new System.Drawing.Size(43, 13);
		this.lblLogin.TabIndex = 39;
		this.lblLogin.Text = "Login:";
		this.lblLogin.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lblPort.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblPort.Location = new System.Drawing.Point(437, 25);
		this.lblPort.Name = "lblPort";
		this.lblPort.Size = new System.Drawing.Size(37, 13);
		this.lblPort.TabIndex = 43;
		this.lblPort.Text = "Port:";
		this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblPass.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblPass.Location = new System.Drawing.Point(274, 53);
		this.lblPass.Name = "lblPass";
		this.lblPass.Size = new System.Drawing.Size(50, 13);
		this.lblPass.TabIndex = 41;
		this.lblPass.Text = "Password:";
		this.lblPass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.grpCommands.Controls.Add(this.cmbServerButtonAction);
		this.grpCommands.Controls.Add(this.lblCustomCommand);
		this.grpCommands.Controls.Add(this.txtCustomCommand);
		this.grpCommands.Controls.Add(this.lblRestartGS);
		this.grpCommands.Controls.Add(this.txtRestartGS);
		this.grpCommands.Controls.Add(this.lblSeverAction);
		this.grpCommands.Location = new System.Drawing.Point(6, 88);
		this.grpCommands.Name = "grpCommands";
		this.grpCommands.Size = new System.Drawing.Size(554, 97);
		this.grpCommands.TabIndex = 38;
		this.grpCommands.TabStop = false;
		this.grpCommands.Text = "Commands";
		this.cmbServerButtonAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbServerButtonAction.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbServerButtonAction.FormattingEnabled = true;
		this.cmbServerButtonAction.Items.AddRange(new object[6] { "No", "Save elements and send to the server", "Restart GS", "Send elements and restart GS", "Custom command", "Open console (Putty)" });
		this.cmbServerButtonAction.Location = new System.Drawing.Point(173, 70);
		this.cmbServerButtonAction.Name = "cmbServerButtonAction";
		this.cmbServerButtonAction.Size = new System.Drawing.Size(375, 25);
		this.cmbServerButtonAction.TabIndex = 42;
		this.lblCustomCommand.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblCustomCommand.Location = new System.Drawing.Point(8, 46);
		this.lblCustomCommand.Name = "lblCustomCommand";
		this.lblCustomCommand.Size = new System.Drawing.Size(131, 13);
		this.lblCustomCommand.TabIndex = 17;
		this.lblCustomCommand.Text = "Custom command:";
		this.lblCustomCommand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtCustomCommand.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtCustomCommand.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtCustomCommand.Location = new System.Drawing.Point(156, 41);
		this.txtCustomCommand.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtCustomCommand.Name = "txtCustomCommand";
		this.txtCustomCommand.Size = new System.Drawing.Size(392, 25);
		this.txtCustomCommand.TabIndex = 18;
		this.lblRestartGS.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblRestartGS.Location = new System.Drawing.Point(8, 18);
		this.lblRestartGS.Name = "lblRestartGS";
		this.lblRestartGS.Size = new System.Drawing.Size(142, 13);
		this.lblRestartGS.TabIndex = 15;
		this.lblRestartGS.Text = "Restart GS command:";
		this.lblRestartGS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.txtRestartGS.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.txtRestartGS.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.txtRestartGS.Location = new System.Drawing.Point(156, 13);
		this.txtRestartGS.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.txtRestartGS.Name = "txtRestartGS";
		this.txtRestartGS.Size = new System.Drawing.Size(392, 25);
		this.txtRestartGS.TabIndex = 16;
		this.lblSeverAction.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblSeverAction.Image = (System.Drawing.Image)resources.GetObject("lblSeverAction.Image");
		this.lblSeverAction.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblSeverAction.Location = new System.Drawing.Point(8, 73);
		this.lblSeverAction.Name = "lblSeverAction";
		this.lblSeverAction.Size = new System.Drawing.Size(159, 13);
		this.lblSeverAction.TabIndex = 43;
		this.lblSeverAction.Text = "Default action:";
		this.lblSeverAction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.tabMisc.Controls.Add(this.lblTrueFalseHint);
		this.tabMisc.Controls.Add(this.cmdRestoreByDefault);
		this.tabMisc.Controls.Add(this.propSettings);
		this.tabMisc.Location = new System.Drawing.Point(4, 26);
		this.tabMisc.Name = "tabMisc";
		this.tabMisc.Padding = new System.Windows.Forms.Padding(3);
		this.tabMisc.Size = new System.Drawing.Size(582, 557);
		this.tabMisc.TabIndex = 6;
		this.tabMisc.Text = "Additional";
		this.tabMisc.UseVisualStyleBackColor = true;
		this.lblTrueFalseHint.AutoSize = true;
		this.lblTrueFalseHint.BackColor = System.Drawing.Color.FromArgb(255, 255, 192);
		this.lblTrueFalseHint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.lblTrueFalseHint.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.lblTrueFalseHint.Location = new System.Drawing.Point(85, 8);
		this.lblTrueFalseHint.Name = "lblTrueFalseHint";
		this.lblTrueFalseHint.Size = new System.Drawing.Size(131, 21);
		this.lblTrueFalseHint.TabIndex = 56;
		this.lblTrueFalseHint.Text = "True: Yes   False: No";
		this.cmdRestoreByDefault.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdRestoreByDefault.Image = (System.Drawing.Image)resources.GetObject("cmdRestoreByDefault.Image");
		this.cmdRestoreByDefault.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdRestoreByDefault.Location = new System.Drawing.Point(374, 4);
		this.cmdRestoreByDefault.Name = "cmdRestoreByDefault";
		this.cmdRestoreByDefault.Size = new System.Drawing.Size(205, 23);
		this.cmdRestoreByDefault.TabIndex = 55;
		this.cmdRestoreByDefault.Text = "Restore to default";
		this.cmdRestoreByDefault.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdRestoreByDefault.UseVisualStyleBackColor = true;
		this.cmdRestoreByDefault.Click += new System.EventHandler(cmdRestoreByDefault_Click);
		this.propSettings.Dock = System.Windows.Forms.DockStyle.Fill;
		this.propSettings.LineColor = System.Drawing.SystemColors.ControlDark;
		this.propSettings.Location = new System.Drawing.Point(3, 3);
		this.propSettings.Name = "propSettings";
		this.propSettings.Size = new System.Drawing.Size(576, 551);
		this.propSettings.TabIndex = 54;
		this.tmrHintSave.Interval = 7000;
		this.tmrHintSave.Tick += new System.EventHandler(tmrHintSave_Tick);
		base.AcceptButton = this.cmdsave;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 17f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(239, 244, 250);
		base.ClientSize = new System.Drawing.Size(598, 637);
		base.Controls.Add(this.Settings_Tabs);
		base.Controls.Add(this.grpColors);
		base.Controls.Add(this.cmdcancel);
		base.Controls.Add(this.cmdsave);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.MaximizeBox = false;
		this.MaximumSize = new System.Drawing.Size(616, 2000);
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(616, 316);
		base.Name = "SettingsWindow";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Settings";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(SettingsWindow_FormClosing);
		base.Shown += new System.EventHandler(SettingsWindow_Shown);
		this.grpColors.ResumeLayout(false);
		this.grpColors.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtActionsHistoryLimit).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPckKey1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtPckKey2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtToolTipFieldsNumLimit).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtFieldHeight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtThumbSize).EndInit();
		this.grpMobsColor.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.maxmoblevel).EndInit();
		this.lblLanguage.ResumeLayout(false);
		this.Settings_Tabs.ResumeLayout(false);
		this.tabInterface.ResumeLayout(false);
		this.tableLayoutPanel1.ResumeLayout(false);
		this.tableLayoutPanel1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtPreviewRefineLevel).EndInit();
		this.tabGeneral.ResumeLayout(false);
		this.tabGeneral.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtMaxBackupsCount).EndInit();
		this.grpOtherEditors.ResumeLayout(false);
		this.grpOtherEditors.PerformLayout();
		this.grpFilters.ResumeLayout(false);
		this.grpFilters.PerformLayout();
		this.grpFieldDoubleClickAction.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.txtAHistoryDropDownMenuLimit).EndInit();
		this.grpAutoMoveNewItems.ResumeLayout(false);
		this.tabIcons.ResumeLayout(false);
		this.tabIcons.PerformLayout();
		this.grpIconPaths.ResumeLayout(false);
		this.grpIconPaths.PerformLayout();
		this.tabFiles.ResumeLayout(false);
		this.tabFiles.PerformLayout();
		this.grpDescriptionsAndColorsOfItems.ResumeLayout(false);
		this.grpDescriptionsAndColorsOfItems.PerformLayout();
		this.grpMainPaths.ResumeLayout(false);
		this.grpMainPaths.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dgvPCKs).EndInit();
		this.grpKeys.ResumeLayout(false);
		this.grpKeys.PerformLayout();
		this.grpDataFiles.ResumeLayout(false);
		this.grpDataFiles.PerformLayout();
		this.grpShopFW.ResumeLayout(false);
		this.grpShopFW.PerformLayout();
		this.tabNpcgen.ResumeLayout(false);
		this.grpPrecinctList.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvPrecinctList).EndInit();
		this.grpNpcgenList.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgvNpcgenList).EndInit();
		this.tabServer.ResumeLayout(false);
		this.grpPaths.ResumeLayout(false);
		this.grpPaths.PerformLayout();
		this.grpServer.ResumeLayout(false);
		this.grpServer.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtSSHPort).EndInit();
		this.grpCommands.ResumeLayout(false);
		this.grpCommands.PerformLayout();
		this.tabMisc.ResumeLayout(false);
		this.tabMisc.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.bindingSource1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdsave_Click(object sender, EventArgs e)
	{
		SaveButtonPressed = true;
		CommonStorage.AParams = AParams;
		int langIndex = CommonStorage.LangIndex;
		object value = langIndex.ToString();
		string settingName = "Language";
		SettingsClass defaultProfile = CommonStorage.DefaultProfile;
		defaultProfile.SaveSetting(defaultProfile.DefaultSection, settingName, value);
		Params.LoadLastElements = chkloadlastfile.Checked;
		Params.LoadLastList = chkloadlastlist.Checked;
		Params.AutoCheckID = chkautochechid.Checked;
		Params.ShowItemsColor = chkshowitemscolor.Checked;
		chkshowmobscolor.Checked = Params.ShowMobsColor;
		decimal value2 = maxmoblevel.Value;
		Params.MaxMobLevel = (int)value2;
		Params.UseAlternativeRecipesNames = chkusealternativerecipesnames.Checked;
		Params.DontChangeUniqueID = chkDontChangeUniqueID.Checked;
		Params.ShowRealValues = chkShowRealValues.Checked;
		Params.UseAddonsFilter = chkUseAddonsFilter.Checked;
		Params.UseSkillsFilter = chkUseSkillsFilter.Checked;
		Params.ShowUnknownFields = chkShowUnknownFields.Checked;
		Params.DescriptionsPath = txtDescriptionsPath.Text;
		Params.ColorsPath = txtColorsPath.Text;
		Params.TasksPath = txtTasksPath.Text;
		Params.ShowMainPreviewWindow = chkShowMainPreviewWindow.Checked;
		Params.DefaultCreator = txtDefaultCreator.Text;
		Params.ShowIcons = chkShowIcons.Checked;
		Params.ShowThumbs = chkShowThumbs.Checked;
		Params.SortIcons = chkSortIcons.Checked;
		decimal value3 = txtThumbSize.Value;
		Params.ThumbSize = (int)value3;
		Params.IconsPath = txtIconsPath.Text;
		Params.IconsNamesPath = txtIconsNamesPath.Text;
		Params.PathDataPath = txtPathDataPath.Text;
		decimal value4 = txtFieldHeight.Value;
		Params.FieldHeight = (int)value4;
		if (cmbFieldDoubleClickAction.SelectedIndex > -1)
		{
			Params.FieldDoubleClickAction = cmbFieldDoubleClickAction.SelectedIndex;
		}
		Params.UseAltFont = chkUseAltFont.Checked;
		if (cmbNewItemsPlace.SelectedIndex > -1)
		{
			Params.NewItemsPlace = cmbNewItemsPlace.SelectedIndex;
		}
		Params.FirstListIndexIs1 = chkFirstListIndexIs1.Checked;
		Params.DisableFastSearch = chkDisableFastSearch.Checked;
		Params.ShopDescPath = txtShopDesc.Text;
		Params.ShopdirLua = txtShopdirLua.Text;
		Params.SurfacesPckDir = txtSurfacesPckDir.Text;
		Params.GShopPath = txtGShopPath.Text;
		Params.GShop1Path = txtGShop1Path.Text;
		Params.GShop2Path = txtGShop2Path.Text;
		Params.GShop3Path = txtGShop3Path.Text;
		Params.NPCGenPath = txtNPCGenPath.Text;
		decimal value5 = txtMaxBackupsCount.Value;
		Params.MaxBackupsCount = (int)value5;
		Params.AutoUpdate = chkAutoUpdate.Checked;
		OrpheaUpdatePreferences.SaveChannel(cmbOrpheaUpdateChannel != null && cmbOrpheaUpdateChannel.SelectedIndex == 1 ? "beta" : "stable");
		Params.WarnWhenDeletingItemWithEntries = chkWarmWhenDeletingItemWithEntries.Checked;
		Params.OutEditorsPath.TasksEditor = txtTasksEditor.Text;
		Params.OutEditorsPath.NPCGenEditor = txtNPCGenEditor.Text;
		decimal value6 = txtPreviewRefineLevel.Value;
		Params.PreviewRefineLevel = (int)value6;
		Params.ExportIconsWithName = chkExportIconsWithName.Checked;
		Params.PreviewRefine = chkPreviewRefine.Checked;
		Params.CompressBackups = chkCompressBackups.Checked;
		Params.IgnoreApiFileNameDifference = chkIgnoreApiFileNameDifference.Checked;
		Params.SaveActionsHistory = chkSaveActionsHistory.Checked;
		decimal value7 = txtActionsHistoryLimit.Value;
		Params.ActionsHistoryLimit = (int)value7;
		decimal value8 = txtAHistoryDropDownMenuLimit.Value;
		Params.AHistoryDropDownMenuLimit = (int)value8;
		Params.WarnAboutUnsavedElements = chkWarnAboutUnsavedElements.Checked;
		Params.SSH.Address = txtSSHServer.Text;
		Params.SSH.Login = txtSSHLogin.Text;
		Params.SSH.Port = txtSSHPort.Text;
		string text = "      ";
		if (txtSSHPass.Text != text)
		{
			Params.SSH.Pass = txtSSHPass.Text;
		}
		Params.SSH.ConfigPath = txtSSHConfigPath.Text;
		Params.SSH.ElementsPath = txtSSHElementsPath.Text;
		Params.SSH.TasksPath = txtSSHTasksPath.Text;
		Params.SSH.GShopSevPath = txtSSHGshopSevPath.Text;
		Params.SSH.GShopSev1Path = txtSSHGshopSev1Path.Text;
		Params.SSH.GShopSev2Path = txtSSHGshopSev2Path.Text;
		Params.SSH.GShopSev3Path = txtSSHGshopSev3Path.Text;
		Params.SSH.AIPolicyPath = txtSSHAIPolicyPath.Text;
		Params.SSH.NPCGenPath = txtSSHNpcGenPath.Text;
		Params.SSH.DomainSevPath = txtSSHDomainSevPath.Text;
		Params.SSH.Domain2SevPath = txtSSHDomain2SevPath.Text;
		Params.SSH.ExtraDropPath = txtSSHExtraDrop.Text;
		string text2 = "\\ssh";
		if (Directory.Exists(Application.StartupPath + text2))
		{
			File.WriteAllText(Params.SSH._restart_txt, txtRestartGS.Text);
			File.WriteAllText(Params.SSH._custom_txt, txtCustomCommand.Text);
		}
		if (cmbServerButtonAction.SelectedIndex > -1)
		{
			Params.SSH.ServerButtonAction = (SERVER_BUTTON_ACTIONS)cmbServerButtonAction.SelectedIndex;
		}
		Params.Game = (GAMES)cmbGame.SelectedIndex;
		Params.UsePck = chkUsePck.Checked;
		Params.ClientPath = txtClientPath.Text;
		Params.FileIconTitle = txtFileIconTitle.Text;
		Params.ConfigsPckPath = txtConfigsPckPath.Text;
		Params.SurfacesPckPath = txtSurfacesPckPath.Text;
		Params.ModelsPckPath = txtModelsPckPath.Text;
		Params.GShopSevPath = txtGShopSevPath.Text;
		Params.GShopSev1Path = txtGShopSev1Path.Text;
		Params.GShopSev2Path = txtGShopSev2Path.Text;
		Params.GShopSev3Path = txtGShopSev3Path.Text;
		Params.DomainSevPath = txtDomainSevPath.Text;
		Params.Domain2SevPath = txtDomain2SevPath.Text;
		Params.AIPolicyPath = txtAIPolicyPath.Text;
		Params.ExtraDropSevPath = txtExtraDropPath.Text;
		Params.ElementsPath = txtElementsPath.Text;
		Params.SSH.UseCompression = chkSSHUseCompression.Checked;
		Params.SaveDescAndColors = chkSaveDescAndColor.Checked;
		Params.PckKeyMode = (PCK_KEY_MODE)cmbPckKey.SelectedIndex;
		decimal value9 = txtPckKey1.Value;
		Params.PckKey1 = (int)value9;
		decimal value10 = txtPckKey2.Value;
		Params.PckKey2 = (int)value10;
		Params.PckProtectedKey = txtPckProtectedKey.Text;
		decimal value11 = txtToolTipFieldsNumLimit.Value;
		Params.ToolTipFieldsNumLimit = (int)value11;
		Params.ShowModelPreview = chkShowModelViewer.Checked;
		Params.PckFiles = GetDgvList(dgvPCKs);
		AParams.NpcGenPaths = GetDgvList(dgvNpcgenList);
		AParams.PreinctPaths = GetDgvList(dgvPrecinctList);
		Close();
	}

	private string[] GetDgvList(DataGridView dgv)
	{
		List<string> list = new List<string>();
		int num = 0;
		if (0 < dgv.RowCount)
		{
			do
			{
				string text = (string)dgv.Rows[num].Cells[0].Value;
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text.Trim());
				}
				num++;
			}
			while (num < dgv.RowCount);
		}
		string[] result = list.ToArray();
		GC.KeepAlive(this);
		return result;
	}

	private void cmdAboutFilters_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(244, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		int prevLangIndex = PrevLangIndex;
		if (LANG_INFO.CurrentLang.Index != prevLangIndex)
		{
			CStorage.SetLanguage(prevLangIndex);
		}
		Close();
	}

	private void cmdBrowseDesc_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Item Ext Desc|item_ext_desc*.*|All Files (*.*)|*.*";
		openFileDialog.FileName = "item_ext_desc.txt";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtDescriptionsPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseColor_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Item Color|item_color*.txt|All Files (*.*)|*.*";
		openFileDialog.FileName = "item_color.txt";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtColorsPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseTasks_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Tasks|*tasks*.data|All Files (*.*)|*.*";
		openFileDialog.FileName = "tasks.data";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtTasksPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdExtDescInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(241, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdItemColorInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(242, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdTasksInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(243, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmbLanguages_SelectedIndexChanged(object sender, EventArgs e)
	{
		CStorage.SetLanguage(cmbLanguages.SelectedIndex);
		ToolTip toolTip = this.toolTip;
		TextStorage.TEXTS.SetFormLanguage(this, toolTip);
		cmbFieldDoubleClickAction.SelectedIndex = Params.FieldDoubleClickAction;
		cmbNewItemsPlace.SelectedIndex = Params.NewItemsPlace;
		GC.KeepAlive(this);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		txtThumbSize.Text = ((Button)sender).Text;
		GC.KeepAlive(this);
	}

	private void button2_Click(object sender, EventArgs e)
	{
		txtThumbSize.Text = ((Button)sender).Text;
		GC.KeepAlive(this);
	}

	private void button3_Click(object sender, EventArgs e)
	{
		txtThumbSize.Text = ((Button)sender).Text;
		GC.KeepAlive(this);
	}

	private void button4_Click(object sender, EventArgs e)
	{
		txtThumbSize.Text = ((Button)sender).Text;
		GC.KeepAlive(this);
	}

	private void cmdBrowseIconsDDS_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "iconlist_ivtr|iconlist_ivtr*.dds|All Files (*.*)|*.*";
		openFileDialog.FileName = "iconlist_ivtrf.dds";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtIconsPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseIconsTXT_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "iconlist_ivtr|iconlist_ivtr*.txt|All Files (*.*)|*.*";
		openFileDialog.FileName = "iconlist_ivtrf.txt";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtIconsNamesPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void chkShowIcons_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkshowitemscolor_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkShowMainPreviewWindow_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void cmdBrowsePathData_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "path.data|*path*.data|All Files (*.*)|*.*";
		openFileDialog.FileName = "path.data";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtPathDataPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdIconsDDSInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(240, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdIconsTXTInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(239, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void PathDataInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(238, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdBrowseShopDesc_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "shopdesc.txt|shopdesc.txt|All Files (*.*)|*.*";
		openFileDialog.FileName = "shopdesc.txt";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtShopDesc.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseShopdirLua_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "shopdir.lua|shopdir.lua|All Files (*.*)|*.*";
		openFileDialog.FileName = "shopdir.lua";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtShopdirLua.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseSurfacesPckDir_Click(object sender, EventArgs e)
	{
		string text = CommonStorage.OpenDirectory(base.Handle, 169);
		if (text != null)
		{
			txtSurfacesPckDir.Text = text;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShop_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "GShop|*gshop*.data|All Files (*.*)|*.*";
		openFileDialog.FileName = "gshop.data";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtGShopPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void SettingsWindow_Shown(object sender, EventArgs e)
	{
		if (ActionToDo.StartsWith("files"))
		{
			Settings_Tabs.SelectedIndex = 3;
			txtClientPath.Focus();
			if (ActionToDo.EndsWith("gshop"))
			{
				cmdBrowseGShop_Click(null, null);
			}
			else if (ActionToDo.EndsWith("selectclientandserver"))
			{
				cmdBrowseClientPath_Click(null, null);
			}
		}
		else if (ActionToDo.StartsWith("misc"))
		{
			Settings_Tabs.SelectedIndex = 6;
		}
		else if (ActionToDo.StartsWith("server"))
		{
			Settings_Tabs.SelectedIndex = 5;
		}
		else if (ActionToDo == "npcgens")
		{
			Settings_Tabs.SelectedIndex = 4;
		}
		chkUsePck_CheckedChanged(null, null);
	}

	private void cmdNPCGenInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(235, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdSurfacesDirInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(237, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdGShopInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(236, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void Settings_Tabs_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (Settings_Tabs.SelectedIndex)
		{
		case 0:
			base.Height = 316;
			break;
		case 2:
			base.Height = 332;
			break;
		case 3:
		case 6:
			base.Height = 604;
			break;
		default:
			base.Height = 604;
			break;
		}
		TabControl settings_Tabs = Settings_Tabs;
		Settings_Tabs.TabPages[settings_Tabs.SelectedIndex].Focus();
		GC.KeepAlive(this);
	}

	private void cmdBrowseTasksEditor_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Any Tasks Editor|*task*.exe|Other editors (*.exe)|*.exe";
		openFileDialog.FileName = "Perfect Quest Editor.exe";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtTasksEditor.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowseNpcGenEditor_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "NPCGen Editor by alexdnepro|NPCGen.exe|Other editors (*.exe)|*.exe";
		openFileDialog.FileName = "NPCGen.exe";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtNPCGenEditor.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void cmdOtherEditorInfoTasks_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(411, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdOtherEditorInfoNpcGen_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(411, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdSetPathToTheIcons_Click(object sender, EventArgs e)
	{
		Settings_Tabs.SelectedIndex = 2;
		GC.KeepAlive(this);
	}

	private void chkPreviewRefine_CheckedChanged(object sender, EventArgs e)
	{
		GC.KeepAlive(this);
	}

	private void cmdSetConfigPath_Click(object sender, EventArgs e)
	{
		string text = txtSSHConfigPath.Text;
		text = text.Replace("\\", "/");
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		txtSSHElementsPath.Text = text + "elements.data";
		txtSSHTasksPath.Text = text + "tasks.data";
		txtSSHGshopSevPath.Text = text + "gshopsev.data";
		txtSSHGshopSev1Path.Text = text + "gshopsev1.data";
		txtSSHGshopSev2Path.Text = text + "gshopsev2.data";
		txtSSHAIPolicyPath.Text = text + "aipolicy.data";
		txtSSHExtraDrop.Text = text + "extra_drops.sev";
		txtSSHNpcGenPath.Text = text + "world/npcgen.data";
		string value = "/";
		int num = text.Substring(0, text.Length - 1).LastIndexOf(value);
		if (num > 0)
		{
			string value2 = "/";
			num = text.Substring(0, num - 1).LastIndexOf(value2);
		}
		if (num > -1)
		{
			string text2 = text.Substring(0, num);
			txtSSHDomainSevPath.Text = text2 + "/gdeliveryd/domain.sev";
			txtSSHDomain2SevPath.Text = text2 + "/gdeliveryd/domain2.sev";
		}
		GC.KeepAlive(this);
	}

	private void cmdSSHCompressInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(563, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdClientInfo_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(565, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void chkUsePck_CheckedChanged(object sender, EventArgs e)
	{
		byte b = ((!chkUsePck.Checked) ? ((byte)1) : ((byte)0));
		txtSurfacesPckDir.Enabled = b != 0;
		byte b2 = ((!chkUsePck.Checked) ? ((byte)1) : ((byte)0));
		grpIconPaths.Enabled = b2 != 0;
		byte b3 = ((!grpIconPaths.Enabled) ? ((byte)1) : ((byte)0));
		lblIconsLoadingFromPCK.Visible = b3 != 0;
		grpMainPaths.Enabled = chkUsePck.Checked;
		GC.KeepAlive(this);
	}

	private void cmdAboutFileIcon_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(568, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmbGame_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!DontChange)
		{
			Params.Game = (GAMES)cmbGame.SelectedIndex;
			ParamsClass paramsClass = Params;
			if (paramsClass.Game != GAMES.UNKNOWN_GAME)
			{
				paramsClass.AutoDetectFileIconTitle();
			}
			txtFileIconTitle.Text = Params.FileIconTitle;
			GC.KeepAlive(this);
		}
	}

	private void cmdBrowseClientPath_Click(object sender, EventArgs e)
	{
		string text = CommonStorage.OpenDirectory(base.Handle, 569, txtClientPath.Text);
		if (text != null)
		{
			txtClientPath.Text = text;
			if (string.IsNullOrWhiteSpace(txtConfigsPckPath.Text))
			{
				cmdSetDefaultPaths_Click(null, null);
			}
			base.AcceptButton = cmdsave;
			cmdsave.Focus();
			tmrHintSave.Enabled = true;
		}
		GC.KeepAlive(this);
	}

	private void cmdSetDefaultPaths_Click(object sender, EventArgs e)
	{
		ParamsClass paramsClass = null;
		if (string.IsNullOrWhiteSpace(txtClientPath.Text))
		{
			cmdBrowseClientPath_Click(null, null);
		}
		string text = txtClientPath.Text;
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (Directory.Exists(text + "\\element"))
			{
				text += "\\element";
			}
			if (!text.EndsWith("\\"))
			{
				text += "\\";
			}
			_ = text + "data\\";
			paramsClass = new ParamsClass();
			CStorage.SetDefaultPaths(ref paramsClass, ref AParams, text, bSetPcksAndPrecincts: false);
			UpdatePaths(paramsClass);
			chkUsePck.Checked = true;
			GeneratePcks();
			GeneratePrecincts(bPickDir: false);
		}
	}

	private void cmdBrowseConfigsPck_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtConfigsPckPath, "configs.pck", "Angelica File Package|configs.pck|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseSurfacesPck_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtSurfacesPckPath, "surfaces.pck", "Angelica File Package|surfaces.pck|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseModelsPck_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtModelsPckPath, "models.pck", "Angelica File Package|models.pck|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdAboutConfigsPck_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(571, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutSurfacesPck_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(570, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutModelsPck_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(572, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutElements_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(573, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutGShopSev_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(574, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutAIPolicy_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(575, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutDomainSev_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(576, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutDomain2Sev_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(577, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutExtraDrop_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(578, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdBrowseElements_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtElementsPath, "elements.data", "Data File|*elements*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShopSev_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShopSevPath, "gshopsev.data", "Data File|*gshopsev*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseNPCGen_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtNPCGenPath, "npcgen.data", "Data File|*npcgen*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseAIPolicy_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtAIPolicyPath, "aipolicy.data", "Data File|*aipolicy*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseDomainSev_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtDomainSevPath, "domain.sev", "Sev File|*domain*.sev|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseDomain2Sev_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtDomain2SevPath, "domain2.sev", "Sev File|*domain2*.sev|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseExtraDrop_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtExtraDropPath, "extra_drops.sev", "Sev File|*extra_drops*.sev|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmbPckKey_SelectedIndexChanged(object sender, EventArgs e)
	{
		switch (cmbPckKey.SelectedIndex)
		{
		case 2:
			txtPckKey1.Visible = false;
			txtPckKey2.Visible = false;
			txtPckProtectedKey.Visible = true;
			txtPckProtectedKey.Enabled = true;
			break;
		case 1:
			txtPckKey1.Visible = true;
			txtPckKey2.Visible = true;
			txtPckProtectedKey.Visible = false;
			break;
		case 0:
			txtPckKey1.Visible = false;
			txtPckKey2.Visible = false;
			txtPckProtectedKey.Visible = true;
			txtPckProtectedKey.Enabled = false;
			break;
		}
		GC.KeepAlive(this);
	}

	private void lblGeneratePcks_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GeneratePcks();
	}

	private void GeneratePcks()
	{
		if (string.IsNullOrWhiteSpace(txtClientPath.Text))
		{
			cmdBrowseClientPath_Click(null, null);
		}
		string path = txtClientPath.Text;
		dgvPCKs.Rows.Clear();
		List<string> list = CStorage.GeneratePcks(path);
		if (list != null)
		{
			List<string>.Enumerator enumerator = list.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					string current = enumerator.Current;
					object[] values = new object[1] { current };
					dgvPCKs.Rows.Add(values);
				}
				while (enumerator.MoveNext());
			}
		}
		GC.KeepAlive(this);
	}

	private void cmdRestoreByDefault_Click(object sender, EventArgs e)
	{
		AParams.RestoreByDefault();
		propSettings.SelectedObject = AParams;
		GC.KeepAlive(this);
	}

	private void lblGenerateNpcgenList_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GenerateNpcgens();
	}

	private void lblGeneratePreinctList_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		GeneratePrecincts(bPickDir: true);
	}

	private void GenerateNpcgens()
	{
		string text = CommonStorage.OpenDirectory(base.Handle, 731, AParams.ServerPath);
		if (text != null)
		{
			AParams.ServerPath = text;
			dgvNpcgenList.Rows.Clear();
			List<string> list = CStorage.GenerateNpcgens(AParams.ServerPath);
			if (list != null)
			{
				List<string>.Enumerator enumerator = list.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						string current = enumerator.Current;
						object[] values = new object[1] { current };
						dgvNpcgenList.Rows.Add(values);
					}
					while (enumerator.MoveNext());
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void GeneratePrecincts([MarshalAs(UnmanagedType.U1)] bool bPickDir)
	{
		string text = null;
		if (!bPickDir && Directory.Exists(txtClientPath.Text))
		{
			text = txtClientPath.Text;
		}
		else
		{
			string text2 = CommonStorage.OpenDirectory(base.Handle, 732, txtClientPath.Text);
			if (text2 != null)
			{
				text = text2;
			}
		}
		if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
		{
			dgvPrecinctList.Rows.Clear();
			List<string> list = CStorage.GeneratePrecincts(text);
			if (list != null)
			{
				List<string>.Enumerator enumerator = list.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						string current = enumerator.Current;
						object[] values = new object[1] { current };
						dgvPrecinctList.Rows.Add(values);
					}
					while (enumerator.MoveNext());
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void txtClientPath_Enter(object sender, EventArgs e)
	{
		base.AcceptButton = cmdBrowseClientPath;
	}

	private void txtClientPath_Leave(object sender, EventArgs e)
	{
		base.AcceptButton = cmdsave;
	}

	private void cmdBrowseGShop1Sev_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShopSev1Path, "gshopsev1.data", "Data File|*gshopsev*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShopSev2_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShopSev2Path, "gshopsev2.data", "Data File|*gshopsev*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShop1_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShop1Path, "gshop1.data", "Data File|*gshop*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShop2_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShop2Path, "gshop2.data", "Data File|*gshop*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdAboutGShop1_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(775, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutGShop2_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(776, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutGShopSev1_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(777, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdAboutGShopSev2_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(778, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void UpdatePaths(ParamsClass Params)
	{
		txtClientPath.Text = Params.ClientPath;
		txtConfigsPckPath.Text = Params.ConfigsPckPath;
		txtSurfacesPckPath.Text = Params.SurfacesPckPath;
		txtModelsPckPath.Text = Params.ModelsPckPath;
		txtGShopSevPath.Text = Params.GShopSevPath;
		txtGShopSev1Path.Text = Params.GShopSev1Path;
		txtGShopSev2Path.Text = Params.GShopSev2Path;
		txtGShopSev3Path.Text = Params.GShopSev3Path;
		txtDomainSevPath.Text = Params.DomainSevPath;
		txtDomain2SevPath.Text = Params.Domain2SevPath;
		txtAIPolicyPath.Text = Params.AIPolicyPath;
		txtExtraDropPath.Text = Params.ExtraDropSevPath;
		txtElementsPath.Text = Params.ElementsPath;
		txtGShopPath.Text = Params.GShopPath;
		txtGShop1Path.Text = Params.GShop1Path;
		txtGShop2Path.Text = Params.GShop2Path;
		txtGShop3Path.Text = Params.GShop3Path;
		txtNPCGenPath.Text = Params.NPCGenPath;
		txtPathDataPath.Text = Params.PathDataPath;
		txtTasksPath.Text = Params.TasksPath;
		GC.KeepAlive(this);
	}

	private void tmrHintSave_Tick(object sender, EventArgs e)
	{
		tmrHintSave.Enabled = false;
		GC.KeepAlive(this);
	}

	private void SettingsWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (!SaveButtonPressed)
		{
			int langBefore = LangBefore;
			if (CommonStorage.LangIndex != langBefore)
			{
				CStorage.SetLanguage(langBefore);
			}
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
				_007ESettingsWindow();
				return;
			}
			finally
			{
				base.Dispose(true);
			}
		}
		base.Dispose(false);
	}

	private void cmdAboutGShop3_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(776, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShop3_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShop3Path, "gshop3.data", "Data File|*gshop*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}

	private void cmdAboutGShopSev3_Click(object sender, EventArgs e)
	{
		TextStorage.TEXTS.ShowMessage(778, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
		GC.KeepAlive(this);
	}

	private void cmdBrowseGShopSev3_Click(object sender, EventArgs e)
	{
		global::RSGlobal.RSGlobal.ShowOpenFileDialog(ref txtGShopSev3Path, "gshopsev3.data", "Data File|*gshopsev*.data|All Files (*.*)|*.*");
		GC.KeepAlive(this);
	}
}
