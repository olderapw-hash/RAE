using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class PCKProtectionWindow : Form
{
	private struct PCK_PROJECT(string Name, int MaxLevel)
	{
		public string Name = Name;

		public int MaxLevel = MaxLevel;
	}

	public static PCK_LIST PCKs;

	public CommonStorage CStorage;

	public LICENSE_INFO License;

	public PCK_PROTECTION_SETTINGS PCKSettings;

	public PCK_PROTECTION_OPTIONS PCKOptions;

	public Hashtable ExtraFiles;

	public string EncryptedKey;

	public string CleanKey;

	private bool offlinePckService;

	private ToolTip toolTip;

	private CheckBox chkSkipErrors;

	private CheckBox chkProtectElements;

	private CheckBox chkProtectServerlist;

	private GroupBox grpElementClient;

	private Button cmdSelectElementclientExe;

	private Label label2;

	private TextBox txtElementclientExeFN;

	private Button button2;

	private Button button3;

	private ComboBox cmbProtectionLevel;

	private Label lblProtectionLevel;

	private Button cmdBrowsePckFile;

	private Button cmdSaveKey;

	private GroupBox grpExtraFiles;

	private ComboBox cmbServerlistPCK;

	private ComboBox cmbPathDataPCK;

	private CheckBox chkProtectPathData;

	private ComboBox cmbElementsPCK;

	private TextBox txtCustomFile;

	private ComboBox cmbCustomFilePCK;

	private CheckBox chkProtectCustomFile;

	private ComboBox cmbTasksPCK;

	private CheckBox chkProtectTasks;

	private ComboBox cmbProjects;

	private Label lblProject;

	private GroupBox grpKey;

	private ComboBox cmbGame;

	private Label lblGame;

	private ComboBox cmbGameVersion;

	private GroupBox grpProjectSettings;

	private CheckBox chkCreateBackups;

	private GroupBox grpOptions;

	private GroupBox grpResult;

	private Button cmdRestoreFiles;

	private ProgressBar pbProgress;

	private ProgressBar pbContinuous;

	private Button cmdUnprotectElementClient;

	private Button cmdProtectElementClient;

	private ComboBox cmbGShopPCK;

	private CheckBox chkProtectGShop;

	private TextBox txtCustomFile2;

	private ComboBox cmbCustomFile2PCK;

	private CheckBox chkProtectCustomFile2;

	private Button cmdNextKey;

	private CheckBox chkPatchElementsReading;

	private Panel panelDeveloper;

	private NumericUpDown numAddingKey;

	private CheckBox chkPatchTasks;

	private TextBox txtElSign;

	private NumericUpDown numLicenseID;

	public Form ElementsWindow;

	private TextBox txtKey;

	private Button cmdBrowseClientDir;

	private Label lblPath;

	private TextBox txtClientPath;

	private GroupBox grpPCKProtection;

	private Button cmdUnprotectPCK;

	private Button cmdProtectPCK;

	private IContainer components;

	private string[] PCKFiles;

	private List<PCK_PROJECT> Projects;

	public PCKProtectionWindow(CommonStorage CStorage, Form ElementsWindow)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			License = CommonStorage.License;
			this.ElementsWindow = ElementsWindow;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (CommonStorage.License.Licenses.PCKProtection)
			{
				grpPCKProtection.Enabled = true;
				grpResult.Enabled = true;
			}
			string settingName = "ClientPath";
			txtClientPath.Text = CommonStorage.Profile.GetSetting(settingName);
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

	private static Image GetImage(System.ComponentModel.ComponentResourceManager resources, string name)
	{
		object obj = null;
		try
		{
			obj = resources.GetObject(name);
		}
		catch (NotSupportedException)
		{
			try
			{
				using Stream stream = resources.GetStream(name);
				if (stream == null)
				{
					return null;
				}
				try
				{
					using Image imageFromStream = Image.FromStream(stream);
					return (Image)imageFromStream.Clone();
				}
				catch (ArgumentException)
				{
					stream.Position = 0L;
					using Icon iconFromStream = new Icon(stream);
					using Bitmap bitmap = iconFromStream.ToBitmap();
					return (Image)bitmap.Clone();
				}
			}
			catch
			{
				return null;
			}
		}
		if (obj is Image image)
		{
			return image;
		}
		if (obj is Icon icon)
		{
			using Bitmap bitmap2 = icon.ToBitmap();
			return (Image)bitmap2.Clone();
		}
		if (obj is byte[] buffer)
		{
			using MemoryStream memoryStream = new MemoryStream(buffer);
			try
			{
				using Image image2 = Image.FromStream(memoryStream);
				return (Image)image2.Clone();
			}
			catch (ArgumentException)
			{
				memoryStream.Position = 0L;
				using Icon icon2 = new Icon(memoryStream);
				using Bitmap bitmap3 = icon2.ToBitmap();
				return (Image)bitmap3.Clone();
			}
		}
		return null;
	}

	private static Icon GetIcon(System.ComponentModel.ComponentResourceManager resources, string name)
	{
		object obj = null;
		try
		{
			obj = resources.GetObject(name);
		}
		catch (NotSupportedException)
		{
			try
			{
				using Stream stream = resources.GetStream(name);
				if (stream == null)
				{
					return null;
				}
				using Icon iconFromStream = new Icon(stream);
				return (Icon)iconFromStream.Clone();
			}
			catch
			{
				return null;
			}
		}
		if (obj is Icon icon)
		{
			return icon;
		}
		if (obj is byte[] buffer)
		{
			using MemoryStream memoryStream = new MemoryStream(buffer);
			using Icon icon2 = new Icon(memoryStream);
			return (Icon)icon2.Clone();
		}
		return null;
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PCKProtectionWindow));
		this.cmdUnprotectPCK = new System.Windows.Forms.Button();
		this.cmdProtectPCK = new System.Windows.Forms.Button();
		this.grpPCKProtection = new System.Windows.Forms.GroupBox();
		this.grpOptions = new System.Windows.Forms.GroupBox();
		this.chkCreateBackups = new System.Windows.Forms.CheckBox();
		this.chkSkipErrors = new System.Windows.Forms.CheckBox();
		this.grpExtraFiles = new System.Windows.Forms.GroupBox();
		this.txtCustomFile2 = new System.Windows.Forms.TextBox();
		this.cmbCustomFile2PCK = new System.Windows.Forms.ComboBox();
		this.chkProtectCustomFile2 = new System.Windows.Forms.CheckBox();
		this.cmbGShopPCK = new System.Windows.Forms.ComboBox();
		this.chkProtectGShop = new System.Windows.Forms.CheckBox();
		this.txtCustomFile = new System.Windows.Forms.TextBox();
		this.cmbCustomFilePCK = new System.Windows.Forms.ComboBox();
		this.chkProtectCustomFile = new System.Windows.Forms.CheckBox();
		this.cmbPathDataPCK = new System.Windows.Forms.ComboBox();
		this.chkProtectPathData = new System.Windows.Forms.CheckBox();
		this.cmdBrowsePckFile = new System.Windows.Forms.Button();
		this.cmbTasksPCK = new System.Windows.Forms.ComboBox();
		this.cmdBrowseClientDir = new System.Windows.Forms.Button();
		this.chkProtectTasks = new System.Windows.Forms.CheckBox();
		this.lblPath = new System.Windows.Forms.Label();
		this.txtClientPath = new System.Windows.Forms.TextBox();
		this.cmbElementsPCK = new System.Windows.Forms.ComboBox();
		this.chkProtectServerlist = new System.Windows.Forms.CheckBox();
		this.cmbServerlistPCK = new System.Windows.Forms.ComboBox();
		this.chkProtectElements = new System.Windows.Forms.CheckBox();
		this.cmbProtectionLevel = new System.Windows.Forms.ComboBox();
		this.lblProtectionLevel = new System.Windows.Forms.Label();
		this.cmdSaveKey = new System.Windows.Forms.Button();
		this.txtKey = new System.Windows.Forms.TextBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.txtElSign = new System.Windows.Forms.TextBox();
		this.numLicenseID = new System.Windows.Forms.NumericUpDown();
		this.txtElementclientExeFN = new System.Windows.Forms.TextBox();
		this.grpElementClient = new System.Windows.Forms.GroupBox();
		this.cmdUnprotectElementClient = new System.Windows.Forms.Button();
		this.cmdProtectElementClient = new System.Windows.Forms.Button();
		this.cmdSelectElementclientExe = new System.Windows.Forms.Button();
		this.label2 = new System.Windows.Forms.Label();
		this.button2 = new System.Windows.Forms.Button();
		this.button3 = new System.Windows.Forms.Button();
		this.chkPatchElementsReading = new System.Windows.Forms.CheckBox();
		this.cmbProjects = new System.Windows.Forms.ComboBox();
		this.lblProject = new System.Windows.Forms.Label();
		this.grpKey = new System.Windows.Forms.GroupBox();
		this.cmdNextKey = new System.Windows.Forms.Button();
		this.cmbGame = new System.Windows.Forms.ComboBox();
		this.lblGame = new System.Windows.Forms.Label();
		this.cmbGameVersion = new System.Windows.Forms.ComboBox();
		this.grpProjectSettings = new System.Windows.Forms.GroupBox();
		this.grpResult = new System.Windows.Forms.GroupBox();
		this.cmdRestoreFiles = new System.Windows.Forms.Button();
		this.pbProgress = new System.Windows.Forms.ProgressBar();
		this.pbContinuous = new System.Windows.Forms.ProgressBar();
		this.panelDeveloper = new System.Windows.Forms.Panel();
		this.chkPatchTasks = new System.Windows.Forms.CheckBox();
		this.numAddingKey = new System.Windows.Forms.NumericUpDown();
		this.grpPCKProtection.SuspendLayout();
		this.grpOptions.SuspendLayout();
		this.grpExtraFiles.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numLicenseID).BeginInit();
		this.grpElementClient.SuspendLayout();
		this.grpKey.SuspendLayout();
		this.grpProjectSettings.SuspendLayout();
		this.grpResult.SuspendLayout();
		this.panelDeveloper.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numAddingKey).BeginInit();
		base.SuspendLayout();
		this.cmdUnprotectPCK.AutoSize = true;
		this.cmdUnprotectPCK.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdUnprotectPCK.Enabled = false;
		this.cmdUnprotectPCK.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdUnprotectPCK.Image = GetImage(resources, "cmdUnprotectPCK.Image");
		this.cmdUnprotectPCK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(228, 214);
		this.cmdUnprotectPCK.Location = location;
		this.cmdUnprotectPCK.Name = "cmdUnprotectPCK";
		System.Drawing.Size size = new System.Drawing.Size(218, 38);
		this.cmdUnprotectPCK.Size = size;
		this.cmdUnprotectPCK.TabIndex = 35;
		this.cmdUnprotectPCK.TabStop = false;
		this.cmdUnprotectPCK.Text = "Remove protection";
		this.cmdUnprotectPCK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdUnprotectPCK.UseVisualStyleBackColor = true;
		this.cmdUnprotectPCK.Click += new System.EventHandler(cmdUnprotectPCK_Click);
		this.cmdProtectPCK.AutoSize = true;
		this.cmdProtectPCK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdProtectPCK.Enabled = false;
		this.cmdProtectPCK.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdProtectPCK.Image = GetImage(resources, "cmdProtectPCK.Image");
		this.cmdProtectPCK.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(6, 214);
		this.cmdProtectPCK.Location = location2;
		this.cmdProtectPCK.Name = "cmdProtectPCK";
		System.Drawing.Size size2 = new System.Drawing.Size(218, 38);
		this.cmdProtectPCK.Size = size2;
		this.cmdProtectPCK.TabIndex = 34;
		this.cmdProtectPCK.TabStop = false;
		this.cmdProtectPCK.Text = "Set protection";
		this.cmdProtectPCK.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdProtectPCK.UseVisualStyleBackColor = true;
		this.cmdProtectPCK.Click += new System.EventHandler(cmdProtectPCK_Click);
		System.Windows.Forms.GroupBox value = this.grpOptions;
		this.grpPCKProtection.Controls.Add(value);
		System.Windows.Forms.GroupBox value2 = this.grpExtraFiles;
		this.grpPCKProtection.Controls.Add(value2);
		System.Windows.Forms.Button value3 = this.cmdBrowsePckFile;
		this.grpPCKProtection.Controls.Add(value3);
		System.Windows.Forms.ComboBox value4 = this.cmbTasksPCK;
		this.grpPCKProtection.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdBrowseClientDir;
		this.grpPCKProtection.Controls.Add(value5);
		System.Windows.Forms.CheckBox value6 = this.chkProtectTasks;
		this.grpPCKProtection.Controls.Add(value6);
		System.Windows.Forms.Label value7 = this.lblPath;
		this.grpPCKProtection.Controls.Add(value7);
		System.Windows.Forms.TextBox value8 = this.txtClientPath;
		this.grpPCKProtection.Controls.Add(value8);
		System.Windows.Forms.Button value9 = this.cmdProtectPCK;
		this.grpPCKProtection.Controls.Add(value9);
		System.Windows.Forms.ComboBox value10 = this.cmbElementsPCK;
		this.grpPCKProtection.Controls.Add(value10);
		System.Windows.Forms.Button value11 = this.cmdUnprotectPCK;
		this.grpPCKProtection.Controls.Add(value11);
		System.Windows.Forms.CheckBox value12 = this.chkProtectServerlist;
		this.grpPCKProtection.Controls.Add(value12);
		System.Windows.Forms.ComboBox value13 = this.cmbServerlistPCK;
		this.grpPCKProtection.Controls.Add(value13);
		System.Windows.Forms.CheckBox value14 = this.chkProtectElements;
		this.grpPCKProtection.Controls.Add(value14);
		this.grpPCKProtection.Enabled = false;
		System.Drawing.Point location3 = new System.Drawing.Point(467, 3);
		this.grpPCKProtection.Location = location3;
		this.grpPCKProtection.Name = "grpPCKProtection";
		System.Drawing.Size size3 = new System.Drawing.Size(453, 258);
		this.grpPCKProtection.Size = size3;
		this.grpPCKProtection.TabIndex = 40;
		this.grpPCKProtection.TabStop = false;
		this.grpPCKProtection.Text = "2. Protection of PCK archives";
		System.Windows.Forms.CheckBox value15 = this.chkCreateBackups;
		this.grpOptions.Controls.Add(value15);
		System.Windows.Forms.CheckBox value16 = this.chkSkipErrors;
		this.grpOptions.Controls.Add(value16);
		System.Drawing.Point location4 = new System.Drawing.Point(9, 168);
		this.grpOptions.Location = location4;
		this.grpOptions.Name = "grpOptions";
		System.Drawing.Size size4 = new System.Drawing.Size(436, 40);
		this.grpOptions.Size = size4;
		this.grpOptions.TabIndex = 56;
		this.grpOptions.TabStop = false;
		this.grpOptions.Text = "Options";
		this.chkCreateBackups.AutoSize = true;
		this.chkCreateBackups.Checked = true;
		this.chkCreateBackups.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Drawing.Point location5 = new System.Drawing.Point(10, 18);
		this.chkCreateBackups.Location = location5;
		this.chkCreateBackups.Name = "chkCreateBackups";
		System.Drawing.Size size5 = new System.Drawing.Size(166, 17);
		this.chkCreateBackups.Size = size5;
		this.chkCreateBackups.TabIndex = 55;
		this.chkCreateBackups.Text = "Create backups";
		this.chkCreateBackups.UseVisualStyleBackColor = true;
		this.chkSkipErrors.AutoSize = true;
		System.Drawing.Point location6 = new System.Drawing.Point(296, 18);
		this.chkSkipErrors.Location = location6;
		this.chkSkipErrors.Name = "chkSkipErrors";
		System.Drawing.Size size6 = new System.Drawing.Size(134, 17);
		this.chkSkipErrors.Size = size6;
		this.chkSkipErrors.TabIndex = 47;
		this.chkSkipErrors.Text = "Skip errors";
		this.chkSkipErrors.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox value17 = this.txtCustomFile2;
		this.grpExtraFiles.Controls.Add(value17);
		System.Windows.Forms.ComboBox value18 = this.cmbCustomFile2PCK;
		this.grpExtraFiles.Controls.Add(value18);
		System.Windows.Forms.CheckBox value19 = this.chkProtectCustomFile2;
		this.grpExtraFiles.Controls.Add(value19);
		System.Windows.Forms.ComboBox value20 = this.cmbGShopPCK;
		this.grpExtraFiles.Controls.Add(value20);
		System.Windows.Forms.CheckBox value21 = this.chkProtectGShop;
		this.grpExtraFiles.Controls.Add(value21);
		System.Windows.Forms.TextBox value22 = this.txtCustomFile;
		this.grpExtraFiles.Controls.Add(value22);
		System.Windows.Forms.ComboBox value23 = this.cmbCustomFilePCK;
		this.grpExtraFiles.Controls.Add(value23);
		System.Windows.Forms.CheckBox value24 = this.chkProtectCustomFile;
		this.grpExtraFiles.Controls.Add(value24);
		System.Windows.Forms.ComboBox value25 = this.cmbPathDataPCK;
		this.grpExtraFiles.Controls.Add(value25);
		System.Windows.Forms.CheckBox value26 = this.chkProtectPathData;
		this.grpExtraFiles.Controls.Add(value26);
		System.Drawing.Point location7 = new System.Drawing.Point(9, 43);
		this.grpExtraFiles.Location = location7;
		this.grpExtraFiles.Name = "grpExtraFiles";
		System.Drawing.Size size7 = new System.Drawing.Size(435, 121);
		this.grpExtraFiles.Size = size7;
		this.grpExtraFiles.TabIndex = 54;
		this.grpExtraFiles.TabStop = false;
		this.grpExtraFiles.Text = "Protection of other files";
		this.txtCustomFile2.Enabled = false;
		this.txtCustomFile2.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location8 = new System.Drawing.Point(66, 92);
		this.txtCustomFile2.Location = location8;
		this.txtCustomFile2.Name = "txtCustomFile2";
		System.Drawing.Size size8 = new System.Drawing.Size(117, 23);
		this.txtCustomFile2.Size = size8;
		this.txtCustomFile2.TabIndex = 66;
		this.txtCustomFile2.Text = "data\\gshop2.data";
		this.txtCustomFile2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCustomFile2.TextChanged += new System.EventHandler(txtCustomFile2_TextChanged);
		this.cmbCustomFile2PCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCustomFile2PCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbCustomFile2PCK.FormattingEnabled = true;
		System.Drawing.Point location9 = new System.Drawing.Point(189, 93);
		this.cmbCustomFile2PCK.Location = location9;
		this.cmbCustomFile2PCK.Name = "cmbCustomFile2PCK";
		System.Drawing.Size size9 = new System.Drawing.Size(238, 21);
		this.cmbCustomFile2PCK.Size = size9;
		this.cmbCustomFile2PCK.TabIndex = 65;
		this.chkProtectCustomFile2.AutoSize = true;
		this.chkProtectCustomFile2.Enabled = false;
		System.Drawing.Point location10 = new System.Drawing.Point(6, 95);
		this.chkProtectCustomFile2.Location = location10;
		this.chkProtectCustomFile2.Name = "chkProtectCustomFile2";
		System.Drawing.Size size10 = new System.Drawing.Size(62, 17);
		this.chkProtectCustomFile2.Size = size10;
		this.chkProtectCustomFile2.TabIndex = 64;
		this.chkProtectCustomFile2.Text = "Insert:";
		this.chkProtectCustomFile2.UseVisualStyleBackColor = true;
		this.cmbGShopPCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGShopPCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbGShopPCK.FormattingEnabled = true;
		System.Drawing.Point location11 = new System.Drawing.Point(189, 18);
		this.cmbGShopPCK.Location = location11;
		this.cmbGShopPCK.Name = "cmbGShopPCK";
		System.Drawing.Size size11 = new System.Drawing.Size(238, 21);
		this.cmbGShopPCK.Size = size11;
		this.cmbGShopPCK.TabIndex = 63;
		this.chkProtectGShop.AutoSize = true;
		this.chkProtectGShop.Enabled = false;
		System.Drawing.Point location12 = new System.Drawing.Point(6, 20);
		this.chkProtectGShop.Location = location12;
		this.chkProtectGShop.Name = "chkProtectGShop";
		System.Drawing.Size size12 = new System.Drawing.Size(167, 17);
		this.chkProtectGShop.Size = size12;
		this.chkProtectGShop.TabIndex = 62;
		this.chkProtectGShop.Text = "Insert gshop.data in archive:";
		this.chkProtectGShop.UseVisualStyleBackColor = true;
		this.txtCustomFile.Enabled = false;
		this.txtCustomFile.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location13 = new System.Drawing.Point(66, 67);
		this.txtCustomFile.Location = location13;
		this.txtCustomFile.Name = "txtCustomFile";
		System.Drawing.Size size13 = new System.Drawing.Size(117, 23);
		this.txtCustomFile.Size = size13;
		this.txtCustomFile.TabIndex = 61;
		this.txtCustomFile.Text = "data\\gshop1.data";
		this.txtCustomFile.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtCustomFile.TextChanged += new System.EventHandler(txtCustomFile_TextChanged);
		this.cmbCustomFilePCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCustomFilePCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbCustomFilePCK.FormattingEnabled = true;
		System.Drawing.Point location14 = new System.Drawing.Point(189, 68);
		this.cmbCustomFilePCK.Location = location14;
		this.cmbCustomFilePCK.Name = "cmbCustomFilePCK";
		System.Drawing.Size size14 = new System.Drawing.Size(238, 21);
		this.cmbCustomFilePCK.Size = size14;
		this.cmbCustomFilePCK.TabIndex = 60;
		this.chkProtectCustomFile.AutoSize = true;
		this.chkProtectCustomFile.Enabled = false;
		System.Drawing.Point location15 = new System.Drawing.Point(6, 70);
		this.chkProtectCustomFile.Location = location15;
		this.chkProtectCustomFile.Name = "chkProtectCustomFile";
		System.Drawing.Size size15 = new System.Drawing.Size(62, 17);
		this.chkProtectCustomFile.Size = size15;
		this.chkProtectCustomFile.TabIndex = 59;
		this.chkProtectCustomFile.Text = "Insert:";
		this.chkProtectCustomFile.UseVisualStyleBackColor = true;
		this.cmbPathDataPCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbPathDataPCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbPathDataPCK.FormattingEnabled = true;
		System.Drawing.Point location16 = new System.Drawing.Point(189, 43);
		this.cmbPathDataPCK.Location = location16;
		this.cmbPathDataPCK.Name = "cmbPathDataPCK";
		System.Drawing.Size size16 = new System.Drawing.Size(238, 21);
		this.cmbPathDataPCK.Size = size16;
		this.cmbPathDataPCK.TabIndex = 56;
		this.chkProtectPathData.AutoSize = true;
		this.chkProtectPathData.Enabled = false;
		System.Drawing.Point location17 = new System.Drawing.Point(6, 45);
		this.chkProtectPathData.Location = location17;
		this.chkProtectPathData.Name = "chkProtectPathData";
		System.Drawing.Size size17 = new System.Drawing.Size(158, 17);
		this.chkProtectPathData.Size = size17;
		this.chkProtectPathData.TabIndex = 55;
		this.chkProtectPathData.Text = "Insert path.data in archive:";
		this.chkProtectPathData.UseVisualStyleBackColor = true;
		this.cmdBrowsePckFile.Image = GetImage(resources, "cmdBrowsePckFile.Image");
		System.Drawing.Point location18 = new System.Drawing.Point(419, 15);
		this.cmdBrowsePckFile.Location = location18;
		this.cmdBrowsePckFile.Name = "cmdBrowsePckFile";
		System.Drawing.Size size18 = new System.Drawing.Size(26, 24);
		this.cmdBrowsePckFile.Size = size18;
		this.cmdBrowsePckFile.TabIndex = 51;
		this.cmdBrowsePckFile.UseVisualStyleBackColor = true;
		this.cmdBrowsePckFile.Click += new System.EventHandler(cmdBrowsePckFile_Click);
		this.cmbTasksPCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTasksPCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbTasksPCK.FormattingEnabled = true;
		System.Drawing.Point location19 = new System.Drawing.Point(615, 107);
		this.cmbTasksPCK.Location = location19;
		this.cmbTasksPCK.Name = "cmbTasksPCK";
		System.Drawing.Size size19 = new System.Drawing.Size(238, 21);
		this.cmbTasksPCK.Size = size19;
		this.cmbTasksPCK.TabIndex = 58;
		this.cmbTasksPCK.Visible = false;
		this.cmdBrowseClientDir.Image = GetImage(resources, "cmdBrowseClientDir.Image");
		System.Drawing.Point location20 = new System.Drawing.Point(393, 15);
		this.cmdBrowseClientDir.Location = location20;
		this.cmdBrowseClientDir.Name = "cmdBrowseClientDir";
		System.Drawing.Size size20 = new System.Drawing.Size(26, 24);
		this.cmdBrowseClientDir.Size = size20;
		this.cmdBrowseClientDir.TabIndex = 44;
		this.cmdBrowseClientDir.UseVisualStyleBackColor = true;
		this.cmdBrowseClientDir.Click += new System.EventHandler(cmdBrowse_Click);
		this.chkProtectTasks.AutoSize = true;
		this.chkProtectTasks.Enabled = false;
		System.Drawing.Point location21 = new System.Drawing.Point(432, 109);
		this.chkProtectTasks.Location = location21;
		this.chkProtectTasks.Name = "chkProtectTasks";
		System.Drawing.Size size21 = new System.Drawing.Size(88, 17);
		this.chkProtectTasks.Size = size21;
		this.chkProtectTasks.TabIndex = 57;
		this.chkProtectTasks.Text = "unavailable";
		this.chkProtectTasks.UseVisualStyleBackColor = true;
		this.chkProtectTasks.Visible = false;
		this.lblPath.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location22 = new System.Drawing.Point(7, 20);
		this.lblPath.Location = location22;
		this.lblPath.Name = "lblPath";
		System.Drawing.Size size22 = new System.Drawing.Size(36, 15);
		this.lblPath.Size = size22;
		this.lblPath.TabIndex = 43;
		this.lblPath.Text = "Path:";
		this.lblPath.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.txtClientPath.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location23 = new System.Drawing.Point(49, 16);
		this.txtClientPath.Location = location23;
		this.txtClientPath.Name = "txtClientPath";
		System.Drawing.Size size23 = new System.Drawing.Size(339, 23);
		this.txtClientPath.Size = size23;
		this.txtClientPath.TabIndex = 42;
		this.txtClientPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtClientPath, "You can specify the path to the folder (for example, C:\\)");
		this.txtClientPath.TextChanged += new System.EventHandler(txtClientPath_TextChanged);
		this.txtClientPath.DoubleClick += new System.EventHandler(txtPckFN_DoubleClick);
		this.cmbElementsPCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbElementsPCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbElementsPCK.FormattingEnabled = true;
		System.Drawing.Point location24 = new System.Drawing.Point(615, 85);
		this.cmbElementsPCK.Location = location24;
		this.cmbElementsPCK.Name = "cmbElementsPCK";
		System.Drawing.Size size24 = new System.Drawing.Size(238, 21);
		this.cmbElementsPCK.Size = size24;
		this.cmbElementsPCK.TabIndex = 54;
		this.cmbElementsPCK.Visible = false;
		this.chkProtectServerlist.AutoSize = true;
		this.chkProtectServerlist.Enabled = false;
		System.Drawing.Point location25 = new System.Drawing.Point(432, 64);
		this.chkProtectServerlist.Location = location25;
		this.chkProtectServerlist.Name = "chkProtectServerlist";
		System.Drawing.Size size25 = new System.Drawing.Size(88, 17);
		this.chkProtectServerlist.Size = size25;
		this.chkProtectServerlist.TabIndex = 48;
		this.chkProtectServerlist.Text = "unavailable";
		this.chkProtectServerlist.UseVisualStyleBackColor = true;
		this.chkProtectServerlist.Visible = false;
		this.cmbServerlistPCK.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbServerlistPCK.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbServerlistPCK.FormattingEnabled = true;
		System.Drawing.Point location26 = new System.Drawing.Point(615, 62);
		this.cmbServerlistPCK.Location = location26;
		this.cmbServerlistPCK.Name = "cmbServerlistPCK";
		System.Drawing.Size size26 = new System.Drawing.Size(238, 21);
		this.cmbServerlistPCK.Size = size26;
		this.cmbServerlistPCK.TabIndex = 53;
		this.cmbServerlistPCK.Visible = false;
		this.chkProtectElements.AutoSize = true;
		this.chkProtectElements.Enabled = false;
		System.Drawing.Point location27 = new System.Drawing.Point(432, 87);
		this.chkProtectElements.Location = location27;
		this.chkProtectElements.Name = "chkProtectElements";
		System.Drawing.Size size27 = new System.Drawing.Size(88, 17);
		this.chkProtectElements.Size = size27;
		this.chkProtectElements.TabIndex = 49;
		this.chkProtectElements.Text = "unavailable";
		this.chkProtectElements.UseVisualStyleBackColor = true;
		this.chkProtectElements.Visible = false;
		this.cmbProtectionLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbProtectionLevel.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbProtectionLevel.FormattingEnabled = true;
		object[] items = new object[6] { "[1] Initial", "[2] Standard", "[3] Medium", "[4] High", "[5] Maximum", "[6] Maximum + Enigma" };
		this.cmbProtectionLevel.Items.AddRange(items);
		System.Drawing.Point location28 = new System.Drawing.Point(119, 68);
		this.cmbProtectionLevel.Location = location28;
		this.cmbProtectionLevel.Name = "cmbProtectionLevel";
		System.Drawing.Size size28 = new System.Drawing.Size(326, 21);
		this.cmbProtectionLevel.Size = size28;
		this.cmbProtectionLevel.TabIndex = 44;
		this.cmbProtectionLevel.SelectedIndexChanged += new System.EventHandler(cmbProtectionLevel_SelectedIndexChanged);
		this.lblProtectionLevel.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblProtectionLevel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location29 = new System.Drawing.Point(1, 71);
		this.lblProtectionLevel.Location = location29;
		this.lblProtectionLevel.Name = "lblProtectionLevel";
		System.Drawing.Size size29 = new System.Drawing.Size(112, 13);
		this.lblProtectionLevel.Size = size29;
		this.lblProtectionLevel.TabIndex = 45;
		this.lblProtectionLevel.Text = "Protection level:";
		this.lblProtectionLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdSaveKey.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.cmdSaveKey.Image = GetImage(resources, "cmdSaveKey.Image");
		this.cmdSaveKey.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location30 = new System.Drawing.Point(3, 73);
		this.cmdSaveKey.Location = location30;
		this.cmdSaveKey.Name = "cmdSaveKey";
		System.Drawing.Size size30 = new System.Drawing.Size(447, 24);
		this.cmdSaveKey.Size = size30;
		this.cmdSaveKey.TabIndex = 50;
		this.cmdSaveKey.Text = "Save key for launcher from alexdnepro";
		this.cmdSaveKey.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSaveKey.UseVisualStyleBackColor = true;
		this.cmdSaveKey.Visible = false;
		this.cmdSaveKey.Click += new System.EventHandler(cmdSaveKey_Click);
		this.txtKey.Dock = System.Windows.Forms.DockStyle.Top;
		this.txtKey.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location31 = new System.Drawing.Point(3, 18);
		this.txtKey.Location = location31;
		this.txtKey.Multiline = true;
		this.txtKey.Name = "txtKey";
		this.txtKey.ReadOnly = true;
		System.Drawing.Size size31 = new System.Drawing.Size(447, 53);
		this.txtKey.Size = size31;
		this.txtKey.TabIndex = 45;
		this.txtKey.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtKey, "Unique encryption archive key (password)");
		this.txtElSign.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location32 = new System.Drawing.Point(11, 31);
		this.txtElSign.Location = location32;
		this.txtElSign.Multiline = true;
		this.txtElSign.Name = "txtElSign";
		this.txtElSign.ReadOnly = true;
		System.Drawing.Size size32 = new System.Drawing.Size(251, 72);
		this.txtElSign.Size = size32;
		this.txtElSign.TabIndex = 43;
		this.txtElSign.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip.SetToolTip(this.txtElSign, "Elements full signature (version)");
		System.Drawing.Point location33 = new System.Drawing.Point(268, 31);
		this.numLicenseID.Location = location33;
		decimal maximum = new decimal(new int[4] { 100000000, 0, 0, 0 });
		this.numLicenseID.Maximum = maximum;
		this.numLicenseID.Name = "numLicenseID";
		System.Drawing.Size size33 = new System.Drawing.Size(47, 22);
		this.numLicenseID.Size = size33;
		this.numLicenseID.TabIndex = 44;
		this.toolTip.SetToolTip(this.numLicenseID, "License ID");
		this.numLicenseID.ValueChanged += new System.EventHandler(numLicenseID_ValueChanged);
		this.txtElementclientExeFN.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location34 = new System.Drawing.Point(49, 20);
		this.txtElementclientExeFN.Location = location34;
		this.txtElementclientExeFN.Name = "txtElementclientExeFN";
		System.Drawing.Size size34 = new System.Drawing.Size(308, 23);
		this.txtElementclientExeFN.Size = size34;
		this.txtElementclientExeFN.TabIndex = 42;
		this.txtElementclientExeFN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.txtElementclientExeFN.TextChanged += new System.EventHandler(txtElementclientExeFN_TextChanged);
		this.txtElementclientExeFN.DoubleClick += new System.EventHandler(txtElementclientExeFN_DoubleClick);
		System.Windows.Forms.Button value27 = this.cmdUnprotectElementClient;
		this.grpElementClient.Controls.Add(value27);
		System.Windows.Forms.Button value28 = this.cmdProtectElementClient;
		this.grpElementClient.Controls.Add(value28);
		System.Windows.Forms.Button value29 = this.cmdSelectElementclientExe;
		this.grpElementClient.Controls.Add(value29);
		System.Windows.Forms.Label value30 = this.label2;
		this.grpElementClient.Controls.Add(value30);
		System.Windows.Forms.TextBox value31 = this.txtElementclientExeFN;
		this.grpElementClient.Controls.Add(value31);
		System.Windows.Forms.Button value32 = this.button2;
		this.grpElementClient.Controls.Add(value32);
		System.Windows.Forms.Button value33 = this.button3;
		this.grpElementClient.Controls.Add(value33);
		this.grpElementClient.Enabled = false;
		System.Drawing.Point location35 = new System.Drawing.Point(7, 106);
		this.grpElementClient.Location = location35;
		this.grpElementClient.Name = "grpElementClient";
		System.Drawing.Size size35 = new System.Drawing.Size(453, 49);
		this.grpElementClient.Size = size35;
		this.grpElementClient.TabIndex = 41;
		this.grpElementClient.TabStop = false;
		this.grpElementClient.Text = "3. Patching elementclient.exe";
		this.cmdUnprotectElementClient.Enabled = false;
		this.cmdUnprotectElementClient.Image = GetImage(resources, "cmdUnprotectElementClient.Image");
		System.Drawing.Point location36 = new System.Drawing.Point(389, 19);
		this.cmdUnprotectElementClient.Location = location36;
		this.cmdUnprotectElementClient.Name = "cmdUnprotectElementClient";
		System.Drawing.Size size36 = new System.Drawing.Size(26, 24);
		this.cmdUnprotectElementClient.Size = size36;
		this.cmdUnprotectElementClient.TabIndex = 53;
		this.cmdUnprotectElementClient.UseVisualStyleBackColor = true;
		this.cmdUnprotectElementClient.Click += new System.EventHandler(cmdUnprotectElementClient_Click);
		this.cmdProtectElementClient.Enabled = false;
		this.cmdProtectElementClient.Image = GetImage(resources, "cmdProtectElementClient.Image");
		System.Drawing.Point location37 = new System.Drawing.Point(363, 19);
		this.cmdProtectElementClient.Location = location37;
		this.cmdProtectElementClient.Name = "cmdProtectElementClient";
		System.Drawing.Size size37 = new System.Drawing.Size(26, 24);
		this.cmdProtectElementClient.Size = size37;
		this.cmdProtectElementClient.TabIndex = 52;
		this.cmdProtectElementClient.UseVisualStyleBackColor = true;
		this.cmdProtectElementClient.Click += new System.EventHandler(cmdProtectElementClient_Click);
		this.cmdSelectElementclientExe.Image = GetImage(resources, "cmdSelectElementclientExe.Image");
		System.Drawing.Point location38 = new System.Drawing.Point(419, 19);
		this.cmdSelectElementclientExe.Location = location38;
		this.cmdSelectElementclientExe.Name = "cmdSelectElementclientExe";
		System.Drawing.Size size38 = new System.Drawing.Size(26, 24);
		this.cmdSelectElementclientExe.Size = size38;
		this.cmdSelectElementclientExe.TabIndex = 44;
		this.cmdSelectElementclientExe.UseVisualStyleBackColor = true;
		this.cmdSelectElementclientExe.Click += new System.EventHandler(cmdSelectElementclientExe_Click);
		this.label2.Font = new System.Drawing.Font("Segoe UI", 9f);
		System.Drawing.Point location39 = new System.Drawing.Point(7, 24);
		this.label2.Location = location39;
		this.label2.Name = "label2";
		System.Drawing.Size size39 = new System.Drawing.Size(36, 15);
		this.label2.Size = size39;
		this.label2.TabIndex = 43;
		this.label2.Text = "Path:";
		this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.button2.AutoSize = true;
		this.button2.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.button2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.button2.Image = GetImage(resources, "button2.Image");
		this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location40 = new System.Drawing.Point(4, 49);
		this.button2.Location = location40;
		this.button2.Name = "button2";
		System.Drawing.Size size40 = new System.Drawing.Size(218, 38);
		this.button2.Size = size40;
		this.button2.TabIndex = 34;
		this.button2.TabStop = false;
		this.button2.Text = "Set protection";
		this.button2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.button2.UseVisualStyleBackColor = true;
		this.button3.AutoSize = true;
		this.button3.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.button3.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.button3.Image = GetImage(resources, "button3.Image");
		this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location41 = new System.Drawing.Point(227, 51);
		this.button3.Location = location41;
		this.button3.Name = "button3";
		System.Drawing.Size size41 = new System.Drawing.Size(218, 38);
		this.button3.Size = size41;
		this.button3.TabIndex = 35;
		this.button3.TabStop = false;
		this.button3.Text = "Remove protection";
		this.button3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.button3.UseVisualStyleBackColor = true;
		this.chkPatchElementsReading.AutoSize = true;
		System.Drawing.Point location42 = new System.Drawing.Point(126, 8);
		this.chkPatchElementsReading.Location = location42;
		this.chkPatchElementsReading.Name = "chkPatchElementsReading";
		System.Drawing.Size size42 = new System.Drawing.Size(136, 17);
		this.chkPatchElementsReading.Size = size42;
		this.chkPatchElementsReading.TabIndex = 36;
		this.chkPatchElementsReading.Text = "Patch elements count";
		this.chkPatchElementsReading.UseVisualStyleBackColor = true;
		this.cmbProjects.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbProjects.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbProjects.FormattingEnabled = true;
		System.Drawing.Point location43 = new System.Drawing.Point(119, 18);
		this.cmbProjects.Location = location43;
		this.cmbProjects.Name = "cmbProjects";
		System.Drawing.Size size43 = new System.Drawing.Size(326, 21);
		this.cmbProjects.Size = size43;
		this.cmbProjects.TabIndex = 53;
		this.cmbProjects.SelectedIndexChanged += new System.EventHandler(cmbProjects_SelectedIndexChanged);
		this.lblProject.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location44 = new System.Drawing.Point(1, 18);
		this.lblProject.Location = location44;
		this.lblProject.Name = "lblProject";
		System.Drawing.Size size44 = new System.Drawing.Size(112, 13);
		this.lblProject.Size = size44;
		this.lblProject.TabIndex = 54;
		this.lblProject.Text = "Project name:";
		this.lblProject.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.Button value34 = this.cmdNextKey;
		this.grpKey.Controls.Add(value34);
		System.Windows.Forms.Button value35 = this.cmdSaveKey;
		this.grpKey.Controls.Add(value35);
		System.Windows.Forms.TextBox value36 = this.txtKey;
		this.grpKey.Controls.Add(value36);
		this.grpKey.Enabled = false;
		System.Drawing.Point location45 = new System.Drawing.Point(7, 161);
		this.grpKey.Location = location45;
		this.grpKey.Name = "grpKey";
		System.Drawing.Size size45 = new System.Drawing.Size(453, 100);
		this.grpKey.Size = size45;
		this.grpKey.TabIndex = 55;
		this.grpKey.TabStop = false;
		this.grpKey.Text = "4. Encryption key";
		this.cmdNextKey.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.cmdNextKey.Image = GetImage(resources, "cmdNextKey.Image");
		this.cmdNextKey.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location46 = new System.Drawing.Point(3, 49);
		this.cmdNextKey.Location = location46;
		this.cmdNextKey.Name = "cmdNextKey";
		System.Drawing.Size size46 = new System.Drawing.Size(447, 24);
		this.cmdNextKey.Size = size46;
		this.cmdNextKey.TabIndex = 51;
		this.cmdNextKey.Text = "Show key for launcher from alexdnepro";
		this.cmdNextKey.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdNextKey.UseVisualStyleBackColor = true;
		this.cmdNextKey.Click += new System.EventHandler(cmdNextKey_Click);
		this.cmbGame.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGame.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbGame.FormattingEnabled = true;
		object[] items2 = new object[9] { "§¡§Ó§ä§à§Þ§Ñ§ä§Ú§é§Ö§ã§Ü§Ú", "Perfect World", "Forsaken World", "Jade Dynasty", "Ether Saga Online", "HoTK (Chibi)", "Swordsman", "RWPD", "LOMA" };
		this.cmbGame.Items.AddRange(items2);
		System.Drawing.Point location47 = new System.Drawing.Point(119, 43);
		this.cmbGame.Location = location47;
		this.cmbGame.Name = "cmbGame";
		System.Drawing.Size size47 = new System.Drawing.Size(238, 21);
		this.cmbGame.Size = size47;
		this.cmbGame.TabIndex = 56;
		this.cmbGame.SelectedIndexChanged += new System.EventHandler(cmbGame_SelectedIndexChanged);
		this.lblGame.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.lblGame.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location48 = new System.Drawing.Point(23, 46);
		this.lblGame.Location = location48;
		this.lblGame.Name = "lblGame";
		System.Drawing.Size size48 = new System.Drawing.Size(90, 13);
		this.lblGame.Size = size48;
		this.lblGame.TabIndex = 57;
		this.lblGame.Text = "Game:";
		this.lblGame.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmbGameVersion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbGameVersion.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmbGameVersion.FormattingEnabled = true;
		object[] items3 = new object[1] { "§¡§Ó§ä§à" };
		this.cmbGameVersion.Items.AddRange(items3);
		System.Drawing.Point location49 = new System.Drawing.Point(363, 43);
		this.cmbGameVersion.Location = location49;
		this.cmbGameVersion.Name = "cmbGameVersion";
		System.Drawing.Size size49 = new System.Drawing.Size(82, 21);
		this.cmbGameVersion.Size = size49;
		this.cmbGameVersion.TabIndex = 58;
		this.cmbGameVersion.SelectedIndexChanged += new System.EventHandler(cmbGameVersion_SelectedIndexChanged);
		System.Windows.Forms.Label value37 = this.lblProject;
		this.grpProjectSettings.Controls.Add(value37);
		System.Windows.Forms.ComboBox value38 = this.cmbGameVersion;
		this.grpProjectSettings.Controls.Add(value38);
		System.Windows.Forms.Label value39 = this.lblProtectionLevel;
		this.grpProjectSettings.Controls.Add(value39);
		System.Windows.Forms.ComboBox value40 = this.cmbGame;
		this.grpProjectSettings.Controls.Add(value40);
		System.Windows.Forms.ComboBox value41 = this.cmbProtectionLevel;
		this.grpProjectSettings.Controls.Add(value41);
		System.Windows.Forms.Label value42 = this.lblGame;
		this.grpProjectSettings.Controls.Add(value42);
		System.Windows.Forms.ComboBox value43 = this.cmbProjects;
		this.grpProjectSettings.Controls.Add(value43);
		System.Drawing.Point location50 = new System.Drawing.Point(7, 3);
		this.grpProjectSettings.Location = location50;
		this.grpProjectSettings.Name = "grpProjectSettings";
		System.Drawing.Size size50 = new System.Drawing.Size(453, 97);
		this.grpProjectSettings.Size = size50;
		this.grpProjectSettings.TabIndex = 51;
		this.grpProjectSettings.TabStop = false;
		this.grpProjectSettings.Text = "1. Parameters";
		System.Windows.Forms.Button value44 = this.cmdRestoreFiles;
		this.grpResult.Controls.Add(value44);
		System.Windows.Forms.ProgressBar value45 = this.pbProgress;
		this.grpResult.Controls.Add(value45);
		System.Windows.Forms.ProgressBar value46 = this.pbContinuous;
		this.grpResult.Controls.Add(value46);
		System.Drawing.Point location51 = new System.Drawing.Point(7, 264);
		this.grpResult.Location = location51;
		this.grpResult.Name = "grpResult";
		System.Drawing.Size size51 = new System.Drawing.Size(913, 109);
		this.grpResult.Size = size51;
		this.grpResult.TabIndex = 56;
		this.grpResult.TabStop = false;
		this.grpResult.Text = "Result";
		this.cmdRestoreFiles.AutoSize = true;
		this.cmdRestoreFiles.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdRestoreFiles.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.cmdRestoreFiles.Enabled = false;
		this.cmdRestoreFiles.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdRestoreFiles.Image = GetImage(resources, "cmdRestoreFiles.Image");
		this.cmdRestoreFiles.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location52 = new System.Drawing.Point(3, 68);
		this.cmdRestoreFiles.Location = location52;
		this.cmdRestoreFiles.Name = "cmdRestoreFiles";
		System.Drawing.Size size52 = new System.Drawing.Size(907, 38);
		this.cmdRestoreFiles.Size = size52;
		this.cmdRestoreFiles.TabIndex = 35;
		this.cmdRestoreFiles.TabStop = false;
		this.cmdRestoreFiles.Text = "Open folder with backups";
		this.cmdRestoreFiles.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdRestoreFiles.UseVisualStyleBackColor = true;
		this.cmdRestoreFiles.Click += new System.EventHandler(cmdRestoreFiles_Click);
		System.Drawing.Point location53 = new System.Drawing.Point(3, 43);
		this.pbProgress.Location = location53;
		this.pbProgress.Name = "pbProgress";
		System.Drawing.Size size53 = new System.Drawing.Size(907, 23);
		this.pbProgress.Size = size53;
		this.pbProgress.TabIndex = 1;
		this.pbContinuous.Dock = System.Windows.Forms.DockStyle.Top;
		System.Drawing.Point location54 = new System.Drawing.Point(3, 18);
		this.pbContinuous.Location = location54;
		this.pbContinuous.Name = "pbContinuous";
		System.Drawing.Size size54 = new System.Drawing.Size(907, 23);
		this.pbContinuous.Size = size54;
		this.pbContinuous.TabIndex = 0;
		System.Windows.Forms.NumericUpDown value47 = this.numLicenseID;
		this.panelDeveloper.Controls.Add(value47);
		System.Windows.Forms.TextBox value48 = this.txtElSign;
		this.panelDeveloper.Controls.Add(value48);
		System.Windows.Forms.CheckBox value49 = this.chkPatchTasks;
		this.panelDeveloper.Controls.Add(value49);
		System.Windows.Forms.NumericUpDown value50 = this.numAddingKey;
		this.panelDeveloper.Controls.Add(value50);
		System.Windows.Forms.CheckBox value51 = this.chkPatchElementsReading;
		this.panelDeveloper.Controls.Add(value51);
		this.panelDeveloper.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Drawing.Point location55 = new System.Drawing.Point(0, 267);
		this.panelDeveloper.Location = location55;
		this.panelDeveloper.Name = "panelDeveloper";
		System.Drawing.Size size55 = new System.Drawing.Size(924, 111);
		this.panelDeveloper.Size = size55;
		this.panelDeveloper.TabIndex = 36;
		this.panelDeveloper.Visible = false;
		this.chkPatchTasks.AutoSize = true;
		System.Drawing.Point location56 = new System.Drawing.Point(268, 8);
		this.chkPatchTasks.Location = location56;
		this.chkPatchTasks.Name = "chkPatchTasks";
		System.Drawing.Size size56 = new System.Drawing.Size(168, 17);
		this.chkPatchTasks.Size = size56;
		this.chkPatchTasks.TabIndex = 38;
		this.chkPatchTasks.Text = "Patch tasks and task count";
		this.chkPatchTasks.UseVisualStyleBackColor = true;
		System.Drawing.Point location57 = new System.Drawing.Point(11, 3);
		this.numAddingKey.Location = location57;
		decimal maximum2 = new decimal(new int[4] { 100000000, 0, 0, 0 });
		this.numAddingKey.Maximum = maximum2;
		this.numAddingKey.Name = "numAddingKey";
		System.Drawing.Size size57 = new System.Drawing.Size(109, 22);
		this.numAddingKey.Size = size57;
		this.numAddingKey.TabIndex = 37;
		this.numAddingKey.ValueChanged += new System.EventHandler(numAddingKey_ValueChanged);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		System.Drawing.Size clientSize = new System.Drawing.Size(924, 378);
		base.ClientSize = clientSize;
		System.Windows.Forms.Panel value52 = this.panelDeveloper;
		base.Controls.Add(value52);
		System.Windows.Forms.GroupBox value53 = this.grpResult;
		base.Controls.Add(value53);
		System.Windows.Forms.GroupBox value54 = this.grpProjectSettings;
		base.Controls.Add(value54);
		System.Windows.Forms.GroupBox value55 = this.grpKey;
		base.Controls.Add(value55);
		System.Windows.Forms.GroupBox value56 = this.grpElementClient;
		base.Controls.Add(value56);
		System.Windows.Forms.GroupBox value57 = this.grpPCKProtection;
		base.Controls.Add(value57);
		this.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = GetIcon(resources, "$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "PCKProtectionWindow";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "RodySoft PCK Protector";
		base.HelpButtonClicked += new System.ComponentModel.CancelEventHandler(PCKProtectionWindow_HelpButtonClicked);
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(PCKProtectionWindow_FormClosing);
		base.Shown += new System.EventHandler(PCKProtectionWindow_Shown);
		this.grpPCKProtection.ResumeLayout(false);
		this.grpPCKProtection.PerformLayout();
		this.grpOptions.ResumeLayout(false);
		this.grpOptions.PerformLayout();
		this.grpExtraFiles.ResumeLayout(false);
		this.grpExtraFiles.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numLicenseID).EndInit();
		this.grpElementClient.ResumeLayout(false);
		this.grpElementClient.PerformLayout();
		this.grpKey.ResumeLayout(false);
		this.grpKey.PerformLayout();
		this.grpProjectSettings.ResumeLayout(false);
		this.grpResult.ResumeLayout(false);
		this.grpResult.PerformLayout();
		this.panelDeveloper.ResumeLayout(false);
		this.panelDeveloper.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numAddingKey).EndInit();
		base.ResumeLayout(false);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsProjectAllowed(GAMES Game)
	{
		if (Game != GAMES.PW)
		{
			return true;
		}
		if (CommonStorage.License.Special.PCK.AllowAnyProject)
		{
			return true;
		}
		string text = txtClientPath.Text;
		if (text.StartsWith("\""))
		{
			text = text.Replace("\"", "");
		}
		bool flag = File.Exists(text);
		bool flag2 = false;
		bool flag3 = false;
		PCK pCK = null;
		if (Directory.Exists(text))
		{
			string text2 = text + "userdata\\server\\serverlist.txt";
			if (File.Exists(text2))
			{
				flag3 = RAE.RSGlobal.ContainsIgnoreCase(File.ReadAllText(text2), cmbProjects.Text);
			}
			else
			{
				object[] vars = new object[1] { text2 };
				TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
			int num = 0;
			string[] pCKFiles = PCKFiles;
			if (0 < (nint)pCKFiles.LongLength)
			{
				do
				{
					if (pCKFiles[num].EndsWith("configs.pck"))
					{
						pCK = new PCK(PCKFiles[num], GAMES.PW, null);
					}
					num++;
					pCKFiles = PCKFiles;
				}
				while (num < (nint)pCKFiles.LongLength);
			}
			if (pCK == null)
			{
				object[] vars2 = new object[1] { "configs.pck" };
				TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars2);
				GC.KeepAlive(this);
				return false;
			}
		}
		else
		{
			if (flag)
			{
				if (text.EndsWith("configs.pck"))
				{
					pCK = new PCK(text, GAMES.PW, null);
				}
				flag3 = true;
			}
			if (pCK == null)
			{
				goto IL_027a;
			}
		}
		if (pCK.FileLoaded)
		{
			string value = "1.3.4";
			if (!cmbGameVersion.Text.StartsWith(value))
			{
				string fileU = pCK.GetFileU("configs\\element_client.cfg");
				pCK.Close();
				if (fileU != null)
				{
					flag2 = RAE.RSGlobal.ContainsIgnoreCase(fileU, cmbProjects.Text);
				}
				else
				{
					object[] vars3 = new object[1] { "configs\\element_client.cfg" };
					TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars3);
				}
				goto IL_025d;
			}
		}
		goto IL_027a;
		IL_025d:
		GC.KeepAlive(this);
		int num2 = ((flag2 && flag3) ? 1 : 0);
		return (byte)num2 != 0;
		IL_027a:
		flag2 = true;
		goto IL_025d;
	}

	private void cmdBrowse_Click(object sender, EventArgs e)
	{
		SelectClientDir();
	}

	private void txtPckFN_DoubleClick(object sender, EventArgs e)
	{
		SelectClientDir();
	}

	private void PCKProtectionWindow_Shown(object sender, EventArgs e)
	{
		offlinePckService = true;
		InitOfflineProjects();
		cmbGame.SelectedIndex = (int)CommonStorage.Params.Game;
		chkProtectServerlist.Enabled = License.Special.PCK.Serverlist;
		cmbServerlistPCK.Enabled = License.Special.PCK.Serverlist;
		chkProtectElements.Enabled = License.Special.PCK.Elements;
		cmbElementsPCK.Enabled = License.Special.PCK.Elements;
		chkProtectGShop.Enabled = License.Special.PCK.GShop;
		chkProtectTasks.Enabled = License.Special.PCK.Tasks;
		cmbTasksPCK.Enabled = License.Special.PCK.Tasks;
		chkProtectCustomFile.Enabled = License.Special.PCK.CustomFile;
		txtCustomFile.Enabled = License.Special.PCK.CustomFile;
		chkProtectPathData.Enabled = License.Special.PCK.PathData;
		cmbCustomFilePCK.Enabled = true;
		cmbGShopPCK.Enabled = true;
		cmbPathDataPCK.Enabled = true;
		cmbCustomFile2PCK.Enabled = true;
		chkProtectCustomFile2.Enabled = License.Special.PCK.CustomFile;
		txtCustomFile2.Enabled = License.Special.PCK.CustomFile2;
		GC.KeepAlive(this);
	}

	private void InitOfflineProjects()
	{
		if (Projects != null && Projects.Count > 0 && cmbProjects.Items.Count > 0)
		{
			return;
		}
		Projects = new List<PCK_PROJECT>(1);
		cmbProjects.Items.Clear();
		PCK_PROJECT item = new PCK_PROJECT("Local", 6);
		Projects.Add(item);
		cmbProjects.Items.Add(item.Name);
		cmbProjects.SelectedIndex = 0;
	}

	private void SetOfflinePckService(string message)
	{
		if (!offlinePckService && !string.IsNullOrWhiteSpace(message))
		{
			MessageBox.Show(message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		offlinePckService = true;
		InitOfflineProjects();
	}

	private void cmdUnprotectPCK_Click(object sender, EventArgs e)
	{
		if (!CommonStorage.License.Licenses.PCKProtection)
		{
			return;
		}
		string text = txtClientPath.Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			GC.KeepAlive(this);
			return;
		}
		bool flag = false;
		Cursor = Cursors.WaitCursor;
		cmdProtectPCK.Enabled = false;
		cmdUnprotectPCK.Enabled = false;
		if (text.StartsWith("\""))
		{
			text = text.Replace("\"", "");
		}
		bool flag2 = File.Exists(text);
		bool flag3 = Directory.Exists(text);
		_ = cmbProtectionLevel.SelectedIndex;
		if (PCKs != null)
		{
			PCKs.CloseAllFiles();
		}
		long num = 0L;
		long num2 = 0L;
		string[] pCKFiles = PCKFiles;
		int num3 = pCKFiles.Length;
		long[] array = new long[num3];
		int num4 = 0;
		if (0 < num3)
		{
			do
			{
				long length = new FileInfo(pCKFiles[num4]).Length;
				array[num4] = length / 10000;
				num += array[num4];
				num4++;
				pCKFiles = PCKFiles;
			}
			while (num4 < (nint)pCKFiles.LongLength);
		}
		GAMES selectedIndex = (GAMES)cmbGame.SelectedIndex;
		string text2 = PCKFiles[global::RSGlobal.RSGlobal.GetMinValueIndex(array)];
		if (UpdatePckSettings(text2))
		{
			if ((nint)PCKFiles.LongLength > 1 && !PCK.IsArchiveProtected(text2, selectedIndex))
			{
				object[] vars = new object[1] { text2 };
				if (TextStorage.TEXTS.ShowMessage(649, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars) == DialogResult.No)
				{
					goto IL_04c4;
				}
			}
			if (PCKSettings.ProtectionLevel > 1)
			{
				PCKOptions.IsProtected = true;
			}
			cmbGame.SelectedIndex = (int)selectedIndex;
			object[] vars2 = new object[1] { "[preparing]" };
			string text3 = TextStorage.TEXTS._GetText(623, 3, vars2);
			grpResult.Text = text3;
			UpdateProgress(0L, num);
			Application.DoEvents();
			bool allowAnyProject = License.Special.PCK.AllowAnyProject;
			if (flag2)
			{
				string fileName = Path.GetFileName(text);
				object[] vars3 = new object[1] { fileName };
				string text4 = TextStorage.TEXTS._GetText(623, 3, vars3);
				grpResult.Text = text4;
				if (PCK.UnProtect(text, selectedIndex, PCKSettings, PCKOptions, allowAnyProject))
				{
					long num5 = num;
					UpdateProgress(num5, num5);
					TextStorage.TEXTS.ShowMessage(544, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
					cmdUnprotectPCK.Enabled = false;
					byte b = ((!cmdUnprotectPCK.Enabled) ? ((byte)1) : ((byte)0));
					cmdProtectPCK.Enabled = b != 0;
					flag = true;
				}
			}
			else if (flag3)
			{
				int num6 = 0;
				_ = chkSkipErrors.Checked;
				TextStorage.TEXTS.DontShowExceptions = true;
				int num7 = 0;
				string[] pCKFiles2 = PCKFiles;
				if (0 < (nint)pCKFiles2.LongLength)
				{
					do
					{
						string fileName2 = Path.GetFileName(pCKFiles2[num7]);
						object[] vars4 = new object[1] { fileName2 };
						string text5 = TextStorage.TEXTS._GetText(623, 3, vars4);
						grpResult.Text = text5;
						UpdateProgress(num2, num);
						Application.DoEvents();
						num2 += array[num7];
						if (PCK.UnProtect(PCKFiles[num7], selectedIndex, PCKSettings, PCKOptions, allowAnyProject))
						{
							num6++;
						}
						num7++;
						pCKFiles2 = PCKFiles;
					}
					while (num7 < (nint)pCKFiles2.LongLength);
				}
				CommonStorage.Texts.DontShowExceptions = false;
				long num8 = num;
				UpdateProgress(num8, num8);
				if ((nint)num6 == (nint)PCKFiles.LongLength)
				{
					TextStorage.TEXTS.ShowMessage(544, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
				}
				else
				{
					object[] vars5 = new object[2] { num6, PCKFiles.Length };
					TextStorage.TEXTS.ShowMessage(544, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars5);
				}
				if (PCKSettings.ProtectionLevel > 1 && cmdUnprotectElementClient.Enabled)
				{
					cmdUnprotectElementClient_Click(sender, e);
				}
			}
			else
			{
				object[] vars6 = new object[1] { text };
				TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars6);
			}
		}
		goto IL_04c4;
		IL_04c4:
		string text6 = TextStorage.TEXTS._GetText(625, 0, null);
		Text = text6;
		grpKey.Enabled = true;
		pbContinuous.Style = ProgressBarStyle.Blocks;
		pbProgress.Value = 0;
		if (flag2 && !flag)
		{
			cmdUnprotectPCK.Enabled = PCK.IsArchiveProtected(text, (GAMES)cmbGame.SelectedIndex);
			byte b2 = ((!cmdUnprotectPCK.Enabled) ? ((byte)1) : ((byte)0));
			cmdProtectPCK.Enabled = b2 != 0;
		}
		else if (flag3)
		{
			cmdUnprotectPCK.Enabled = true;
			cmdProtectPCK.Enabled = true;
		}
		string text7 = TextStorage.TEXTS._GetText(623, 0, null);
		grpResult.Text = text7;
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void UpdateProgress(long current_progress, long max_progress)
	{
		int num;
		if (current_progress <= 0)
		{
			num = 0;
		}
		else if (max_progress <= 0)
		{
			num = 100;
		}
		else
		{
			int num2 = 1 - (int)((double)current_progress / (double)max_progress * -99.0);
			num2 = ((num2 > 100) ? 100 : num2);
			num = num2;
		}
		pbProgress.Value = num;
		object[] vars = new object[1] { num };
		string text = TextStorage.TEXTS._GetText(625, 1, vars);
		Text = text;
		GC.KeepAlive(this);
	}

	private void cmdProtectPCK_Click(object sender, EventArgs e)
	{
		if (!CommonStorage.License.Licenses.PCKProtection)
		{
			return;
		}
		string text = txtClientPath.Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			GC.KeepAlive(this);
			return;
		}
		string[] pCKFiles = PCKFiles;
		bool flag;
		bool flag2;
		bool flag3;
		string path;
		if (pCKFiles != null && pCKFiles.Length != 0)
		{
			flag = false;
			Cursor = Cursors.WaitCursor;
			pbContinuous.Style = ProgressBarStyle.Marquee;
			cmdProtectPCK.Enabled = false;
			cmdUnprotectPCK.Enabled = false;
			if (text.StartsWith("\""))
			{
				text = text.Replace("\"", "");
			}
			flag2 = File.Exists(text);
			flag3 = Directory.Exists(text);
			int num = cmbProtectionLevel.SelectedIndex + 1;
			long num2 = 0L;
			long num3 = 0L;
			pCKFiles = PCKFiles;
			int num4 = pCKFiles.Length;
			long[] array = new long[num4];
			ulong num5 = 0uL;
			int num6 = 0;
			if (0 < num4)
			{
				do
				{
					long num7 = new FileInfo(pCKFiles[num6]).Length;
					if (File.Exists(PCK.PCK_STRUCT.GetPkxName(PCKFiles[num6])))
					{
						num7 += new FileInfo(PCK.PCK_STRUCT.GetPkxName(PCKFiles[num6])).Length;
					}
					num5 += (ulong)num7;
					array[num6] = num7 / 10000 + 1;
					int num8 = ((num < 3) ? 1 : 4);
					num2 += array[num6] * num8;
					if (chkCreateBackups.Checked)
					{
						num2 += array[num6] * 6;
					}
					num6++;
					pCKFiles = PCKFiles;
				}
				while (num6 < (nint)pCKFiles.LongLength);
			}
			GAMES selectedIndex = (GAMES)cmbGame.SelectedIndex;
			string text2 = PCKFiles[global::RSGlobal.RSGlobal.GetMinValueIndex(array)];
			if (UpdatePckSettings(text2))
			{
				cmbGame.SelectedIndex = (int)selectedIndex;
				if (!IsProjectAllowed(selectedIndex))
				{
					TextStorage.TEXTS.ShowErrorMessage(640);
				}
				else
				{
					if ((nint)PCKFiles.LongLength > 1)
					{
						bool flag4 = !TextStorage.TEXTS.DontShowExceptions;
						TextStorage.TEXTS.DontShowExceptions = true;
						bool flag5 = PCK.IsArchiveProtected(text2, selectedIndex);
						if (flag4)
						{
							TextStorage.TEXTS.DontShowExceptions = false;
						}
						if (flag5)
						{
							object[] vars = new object[1] { text2 };
							if (TextStorage.TEXTS.ShowMessage(648, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars) == DialogResult.No)
							{
								goto IL_0959;
							}
						}
					}
					UpdateProgress(0L, num2);
					Application.DoEvents();
					if (PCKs != null)
					{
						PCKs.CloseAllFiles();
					}
					if (chkCreateBackups.Checked)
					{
						if (num5 > 104857600)
						{
							object[] vars2 = new object[1] { global::RSGlobal.RSGlobal.FileSize2Text(num5) };
							if (TextStorage.TEXTS.ShowMessage(627, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars2) == DialogResult.No)
							{
								goto IL_0959;
							}
						}
						if (flag3)
						{
							string text3 = text + "BackupPCK";
							if (Directory.Exists(text3))
							{
								if (TextStorage.TEXTS.ShowQuestionMessage(622) == DialogResult.No)
								{
									goto IL_0959;
								}
								Directory.Delete(text3, recursive: true);
							}
							Directory.CreateDirectory(text3);
							int num9 = 0;
							string[] pCKFiles2 = PCKFiles;
							if (0 < (nint)pCKFiles2.LongLength)
							{
								do
								{
									string fileName = Path.GetFileName(pCKFiles2[num9]);
									object[] vars3 = new object[1] { fileName };
									string text4 = TextStorage.TEXTS._GetText(623, 1, vars3);
									grpResult.Text = text4;
									UpdateProgress(num3, num2);
									Application.DoEvents();
									if (!File.Exists(string.Concat(text3 + "\\", fileName)))
									{
										File.Copy(PCKFiles[num9], string.Concat(text3 + "\\", fileName));
										if (File.Exists(PCK.PCK_STRUCT.GetPkxName(PCKFiles[num9])))
										{
											text4 = Path.GetFileName(PCK.PCK_STRUCT.GetPkxName(PCKFiles[num9]));
											vars3 = new object[1] { text4 };
											string text5 = TextStorage.TEXTS._GetText(623, 1, vars3);
											grpResult.Text = text5;
											Application.DoEvents();
											text5 = "\\";
											File.Copy(PCK.PCK_STRUCT.GetPkxName(PCKFiles[num9]), string.Concat(text3 + text5, text4));
										}
										num3 += array[num9] * 6;
									}
									num9++;
									pCKFiles2 = PCKFiles;
								}
								while (num9 < (nint)pCKFiles2.LongLength);
							}
						}
						else
						{
							CStorage.CreateBackup(text);
							if (File.Exists(PCK.PCK_STRUCT.GetPkxName(text)))
							{
								CStorage.CreateBackup(PCK.PCK_STRUCT.GetPkxName(text));
							}
						}
					}
					object[] vars4 = new object[1] { "[...]" };
					string text6 = TextStorage.TEXTS._GetText(623, 2, vars4);
					grpResult.Text = text6;
					UpdateProgress(num3, num2);
					Application.DoEvents();
					if (flag2)
					{
						text6 = Path.GetDirectoryName(text);
						if (text6.EndsWith("\\help"))
						{
							text6 = text6.Substring(0, text6.Length - 5);
						}
						if (text6.EndsWith("\\resources"))
						{
							text6 = text6.Substring(0, text6.Length - 10);
						}
						string fileName2 = Path.GetFileName(text);
						object[] vars5 = new object[1] { fileName2 };
						fileName2 = TextStorage.TEXTS._GetText(623, 3, vars5);
						grpResult.Text = fileName2;
						TextBox textBox = txtCustomFile2;
						TextBox textBox2 = txtCustomFile;
						fileName2 = "\\";
						Hashtable extraFiles = ExtraFiles;
						PCK_PROTECTION_OPTIONS pCKOptions = PCKOptions;
						if (PCK.Protect(text, selectedIndex, PCKSettings, pCKOptions, extraFiles, text6 + fileName2, textBox2.Text, textBox.Text))
						{
							long num10 = num2;
							UpdateProgress(num10, num10);
							TextStorage.TEXTS.ShowMessage(532, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
							flag = true;
							cmdUnprotectPCK.Enabled = true;
							byte b = ((!cmdUnprotectPCK.Enabled) ? ((byte)1) : ((byte)0));
							cmdProtectPCK.Enabled = b != 0;
						}
					}
					else if (flag3)
					{
						int num11 = 0;
						_ = chkSkipErrors.Checked;
						TextStorage.TEXTS.DontShowExceptions = true;
						List<string> list = new List<string>();
						int num12 = 0;
						string[] pCKFiles3 = PCKFiles;
						if (0 < (nint)pCKFiles3.LongLength)
						{
							do
							{
								string fileName3 = Path.GetFileName(pCKFiles3[num12]);
								object[] vars6 = new object[1] { fileName3 };
								fileName3 = TextStorage.TEXTS._GetText(623, 2, vars6);
								grpResult.Text = fileName3;
								UpdateProgress(num3, num2);
								Application.DoEvents();
								int num13 = ((PCKSettings.ProtectionLevel < 3) ? 1 : 4);
								num3 += array[num12] * num13;
								TextBox textBox3 = txtCustomFile2;
								TextBox textBox4 = txtCustomFile;
								Hashtable extraFiles2 = ExtraFiles;
								PCK_PROTECTION_OPTIONS pCKOptions2 = PCKOptions;
								if (PCK.Protect(PCKFiles[num12], selectedIndex, PCKSettings, pCKOptions2, extraFiles2, text, textBox4.Text, textBox3.Text))
								{
									list.Add(PCKFiles[num12] + " :: SUCCESS");
									num11++;
								}
								else
								{
									list.Add(PCKFiles[num12] + " :: FAIL");
								}
								num12++;
								pCKFiles3 = PCKFiles;
							}
							while (num12 < (nint)pCKFiles3.LongLength);
						}
						CommonStorage.Texts.DontShowExceptions = false;
						long num14 = num2;
						UpdateProgress(num14, num14);
						if ((nint)num11 == (nint)PCKFiles.LongLength)
						{
							TextStorage.TEXTS.ShowMessage(532, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
						}
						else
						{
							object[] vars7 = new object[2] { num11, PCKFiles.Length };
							TextStorage.TEXTS.ShowMessage(647, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars7);
							global::RSGlobal.RSGlobal.OpenInNotepad(list);
						}
						if (PCKSettings.ProtectionLevel > 1 || PCKSettings.ExtraFilesMask != 0)
						{
							cmdProtectElementClient_Click(sender, e);
						}
						path = text + "BackupPCK";
						cmdRestoreFiles.Enabled = Directory.Exists(path);
					}
					else
					{
						object[] vars8 = new object[1] { text };
						TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars8);
					}
				}
			}
			goto IL_0959;
		}
		TextStorage.TEXTS.ShowErrorMessage(953);
		GC.KeepAlive(this);
		return;
		IL_0959:
		grpKey.Enabled = true;
		path = TextStorage.TEXTS._GetText(625, 0, null);
		Text = path;
		pbContinuous.Style = ProgressBarStyle.Blocks;
		pbProgress.Value = 0;
		if (flag2 && !flag)
		{
			cmdUnprotectPCK.Enabled = PCK.IsArchiveProtected(text, (GAMES)cmbGame.SelectedIndex);
			byte b2 = ((!cmdUnprotectPCK.Enabled) ? ((byte)1) : ((byte)0));
			cmdProtectPCK.Enabled = b2 != 0;
		}
		else if (flag3)
		{
			cmdUnprotectPCK.Enabled = true;
			cmdProtectPCK.Enabled = true;
		}
		path = TextStorage.TEXTS._GetText(623, 0, null);
		grpResult.Text = path;
		Cursor = Cursors.Default;
		GC.KeepAlive(this);
	}

	private void SelectPckFile()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Angelica File Package (*.pck)|*.pck|All Files (*.*)|*.*";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			txtClientPath.Text = openFileDialog.FileName;
		}
		GC.KeepAlive(this);
	}

	private void SelectClientDir()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		string description = TextStorage.TEXTS._GetText(569, 0, null);
		folderBrowserDialog.Description = description;
		folderBrowserDialog.SelectedPath = txtClientPath.Text;
		folderBrowserDialog.ShowNewFolderButton = false;
		if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK && Directory.Exists(folderBrowserDialog.SelectedPath))
		{
			txtClientPath.Text = folderBrowserDialog.SelectedPath;
		}
		GC.KeepAlive(this);
	}

	private void UpdateClientDir(string path)
	{
		cmdRestoreFiles.Enabled = false;
		PCKFiles = null;
		if (!string.IsNullOrWhiteSpace(path))
		{
			if (Directory.Exists(path))
			{
				if (!path.EndsWith("\\"))
				{
					path += "\\";
				}
				if (Directory.Exists(path + "element"))
				{
					path += "element\\";
				}
				txtClientPath.Text = path;
				if (File.Exists(path + "elementclient.exe"))
				{
					txtElementclientExeFN.Text = path + "elementclient.exe";
				}
				else if (File.Exists(path + "update\\game.exe"))
				{
					txtElementclientExeFN.Text = path + "update\\game.exe";
				}
				cmdRestoreFiles.Enabled = Directory.Exists(path + "BackupPCK");
				if (Directory.Exists(path + "resources"))
				{
					path += "resources\\";
				}
				if (!Directory.Exists(path))
				{
					GC.KeepAlive(this);
					return;
				}
				if ((PCKFiles = Directory.GetFiles(path, "*.pck")).Length == 0)
				{
					PCKFiles = Directory.GetFiles(path, "*.void");
				}
				if (File.Exists(path + "help\\script.pck"))
				{
					global::RSGlobal.RSGlobal.AddElementToArray(ref PCKFiles, path + "help\\script.pck");
				}
				if (File.Exists(path + "help\\book.pck"))
				{
					global::RSGlobal.RSGlobal.AddElementToArray(ref PCKFiles, path + "help\\book.pck");
				}
				cmdUnprotectPCK.Enabled = true;
				cmdProtectPCK.Enabled = true;
			}
			else if (File.Exists(path))
			{
				PCKFiles = new string[1] { path };
				cmdUnprotectPCK.Enabled = PCK.IsArchiveProtected(path, (GAMES)cmbGame.SelectedIndex);
				byte b = ((!cmdUnprotectPCK.Enabled) ? ((byte)1) : ((byte)0));
				cmdProtectPCK.Enabled = b != 0;
			}
		}
		RefreshComboboxPCKs();
	}

	private void RefreshComboboxPCKs()
	{
		cmbServerlistPCK.Items.Clear();
		cmbElementsPCK.Items.Clear();
		cmbGShopPCK.Items.Clear();
		cmbTasksPCK.Items.Clear();
		cmbCustomFilePCK.Items.Clear();
		cmbPathDataPCK.Items.Clear();
		cmbCustomFile2PCK.Items.Clear();
		string[] pCKFiles = PCKFiles;
		if (pCKFiles != null)
		{
			int num = pCKFiles.Length;
			if (num > 0)
			{
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						string item = (pCKFiles[num2].EndsWith("help\\script.pck") ? "help\\script.pck" : ((!PCKFiles[num2].EndsWith("help\\book.pck")) ? Path.GetFileName(PCKFiles[num2]) : "help\\book.pck"));
						if (License.Special.PCK.Serverlist)
						{
							cmbServerlistPCK.Items.Add(item);
						}
						if (License.Special.PCK.Elements)
						{
							cmbElementsPCK.Items.Add(item);
						}
						if (License.Special.PCK.GShop)
						{
							cmbGShopPCK.Items.Add(item);
						}
						if (License.Special.PCK.Tasks)
						{
							cmbTasksPCK.Items.Add(item);
						}
						if (License.Special.PCK.CustomFile)
						{
							cmbCustomFilePCK.Items.Add(item);
						}
						if (License.Special.PCK.CustomFile2)
						{
							cmbCustomFile2PCK.Items.Add(item);
						}
						if (License.Special.PCK.PathData)
						{
							cmbPathDataPCK.Items.Add(item);
						}
						num2++;
						pCKFiles = PCKFiles;
					}
					while (num2 < (nint)pCKFiles.LongLength);
				}
				if (License.Special.PCK.Serverlist)
				{
					cmbServerlistPCK.SelectedIndex = 0;
				}
				if (License.Special.PCK.Elements)
				{
					cmbElementsPCK.SelectedIndex = 0;
				}
				if (License.Special.PCK.GShop)
				{
					cmbGShopPCK.SelectedIndex = 0;
				}
				if (License.Special.PCK.Tasks)
				{
					cmbTasksPCK.SelectedIndex = 0;
				}
				if (License.Special.PCK.CustomFile)
				{
					cmbCustomFilePCK.SelectedIndex = 0;
				}
				if (License.Special.PCK.CustomFile2)
				{
					cmbCustomFile2PCK.SelectedIndex = 0;
				}
				if (License.Special.PCK.PathData)
				{
					cmbPathDataPCK.SelectedIndex = 0;
				}
			}
		}
		GC.KeepAlive(this);
	}

	private void PCKProtectionWindow_FormClosing(object sender, FormClosingEventArgs e)
	{
		Form elementsWindow = ElementsWindow;
		if (elementsWindow != null && !elementsWindow.Visible)
		{
			RAE.RSGlobal.End(null, null);
		}
		GC.KeepAlive(this);
	}

	private void cmdBrowsePckFile_Click(object sender, EventArgs e)
	{
		SelectPckFile();
	}

	private void PCKProtectionWindow_HelpButtonClicked(object sender, CancelEventArgs e)
	{
		ShowGuide();
	}

	private void ShowGuide()
	{
	}

	private void GetProjectsList()
	{
		InitOfflineProjects();
	}

	private void cmbProjects_SelectedIndexChanged(object sender, EventArgs e)
	{
		int selectedIndex = cmbProjects.SelectedIndex;
		grpKey.Enabled = false;
		PCK_PROJECT pCK_PROJECT = Projects[selectedIndex];
		cmbProtectionLevel.SelectedIndex = pCK_PROJECT.MaxLevel - 1;
		cmbProtectionLevel_SelectedIndexChanged(null, null);
	}

	private void cmbProtectionLevel_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (cmbProjects.SelectedIndex < 0 || Projects == null || Projects.Count == 0)
		{
			MessageBox.Show("Nenhum projeto vÃ¡lido foi selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		int selectedIndex = cmbProjects.SelectedIndex;
		PCK_PROJECT pCK_PROJECT = Projects[selectedIndex];
		if (cmbProtectionLevel.SelectedIndex > pCK_PROJECT.MaxLevel - 1)
		{
			object[] vars = new object[1] { Projects[selectedIndex].MaxLevel };
			TextStorage.TEXTS.ShowMessage(619, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			cmbProtectionLevel.SelectedIndex = pCK_PROJECT.MaxLevel - 1;
		}
		byte b = ((cmbProtectionLevel.SelectedIndex > -1) ? ((byte)1) : ((byte)0));
		grpElementClient.Enabled = b != 0;
		string[] pCKFiles = PCKFiles;
		if (pCKFiles != null && pCKFiles.Length != 0 && UpdatePckSettings(pCKFiles[0]))
		{
			grpKey.Enabled = true;
		}
		else
		{
			grpKey.Enabled = false;
		}
		GC.KeepAlive(this);
	}

	private void cmbGame_SelectedIndexChanged(object sender, EventArgs e)
	{
		int selectedIndex = cmbGame.SelectedIndex;
		cmbGameVersion.Items.Clear();
		if (selectedIndex == 1)
		{
			string[] array = new string[8];
			string text = TextStorage.TEXTS._GetText(620, 0, null);
			array[0] = text;
			array[1] = "1.3.4";
			array[2] = "1.3.4-2";
			array[3] = "1.4.5 v69";
			array[4] = "1.4.8 v85";
			array[5] = "1.5.1";
			array[6] = "1.5.3";
			array[7] = "1.5.5";
			ComboBox.ObjectCollection items = cmbGameVersion.Items;
			object[] items2 = array;
			items.AddRange(items2);
		}
		else
		{
			string item = TextStorage.TEXTS._GetText(620, 0, null);
			cmbGameVersion.Items.Add(item);
		}
		cmbGameVersion.SelectedIndex = 0;
		cmbProtectionLevel_SelectedIndexChanged(null, null);
	}

	private void txtClientPath_TextChanged(object sender, EventArgs e)
	{
		UpdateClientDir(txtClientPath.Text);
		GC.KeepAlive(this);
	}

	private void cmdSelectElementclientExe_Click(object sender, EventArgs e)
	{
		string value = global::RSGlobal.RSGlobal.ShowOpenFileDialog("Select elementclient.exe", "EXE Files|*.exe|All Files|*.*");
		if (!string.IsNullOrEmpty(value))
		{
			txtElementclientExeFN.Text = value;
		}
		GC.KeepAlive(this);
	}

	private void cmdProtectElementClient_Click(object sender, EventArgs e)
	{
		if (cmbGame.SelectedIndex > 0)
		{
			if (!chkPatchElementsReading.Checked && !chkPatchTasks.Checked && !UpdatePckSettings(null))
			{
				return;
			}
			string text = txtElementclientExeFN.Text;
			if (text.Length > 2 && text.StartsWith("\"") && text.EndsWith("\""))
			{
				text = text.Substring(1, text.Length - 2);
			}
			if (chkCreateBackups.Checked)
			{
				CStorage.CreateBackup(text);
			}
			if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
			{
				string destFileName = text + ".bak";
				File.Copy(text, destFileName, overwrite: true);
				if (panelDeveloper.Visible)
				{
					if (chkPatchElementsReading.Checked)
					{
						decimal value = numAddingKey.Value;
						ComboBox comboBox = cmbGameVersion;
						ComboBox comboBox2 = cmbGame;
						if (ClientModifier.PatchElementsLoading(text, (GAMES)comboBox2.SelectedIndex, comboBox.Text, (int)value))
						{
							global::RSGlobal.RSGlobal.msgbox("Elements OK!");
						}
					}
					if (chkPatchTasks.Checked)
					{
						decimal value2 = numAddingKey.Value;
						ComboBox comboBox3 = cmbGameVersion;
						ComboBox comboBox4 = cmbGame;
						if (ClientModifier.PatchTasksLoading(text, (GAMES)comboBox4.SelectedIndex, comboBox3.Text, (int)value2))
						{
							global::RSGlobal.RSGlobal.msgbox("Tasks OK!");
						}
					}
				}
				else
				{
					TextBox textBox = txtCustomFile2;
					TextBox textBox2 = txtCustomFile;
					Hashtable extraFiles = ExtraFiles;
					PCK_PROTECTION_OPTIONS pCKOptions = PCKOptions;
					ComboBox comboBox5 = cmbGameVersion;
					ComboBox comboBox6 = cmbGame;
					if (ClientModifier.ApplyClientPckPatch(text, (GAMES)comboBox6.SelectedIndex, comboBox5.Text, pCKOptions, extraFiles, textBox2.Text, textBox.Text, bUnprotect: false))
					{
						object[] vars = new object[1] { Path.GetFileName(text) };
						TextStorage.TEXTS.ShowMessage(629, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
						txtElementclientExeFN_TextChanged(null, null);
					}
				}
			}
			else
			{
				object[] vars2 = new object[1] { text };
				TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars2);
			}
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(628);
		}
		grpKey.Enabled = true;
		GC.KeepAlive(this);
	}

	private void cmdUnprotectElementClient_Click(object sender, EventArgs e)
	{
		string text = txtElementclientExeFN.Text;
		string text2 = ".restore";
		string text3 = "\\";
		string text4 = string.Concat(string.Concat(Path.GetDirectoryName(text) + text3, Path.GetFileNameWithoutExtension(text)), text2);
		if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
		{
			if (cmbGame.SelectedIndex > 0)
			{
				if (!UpdatePckSettings(null))
				{
					return;
				}
				if (!File.Exists(text4) || new FileInfo(text4).Length <= 70)
				{
					object[] vars = new object[1] { text4 };
					if (TextStorage.TEXTS.ShowMessage(897, MessageBoxButtons.YesNo, MessageBoxIcon.Question, vars) != DialogResult.Yes)
					{
						goto IL_01bf;
					}
				}
				TextBox textBox = txtCustomFile2;
				TextBox textBox2 = txtCustomFile;
				Hashtable extraFiles = ExtraFiles;
				PCK_PROTECTION_OPTIONS pCKOptions = PCKOptions;
				ComboBox comboBox = cmbGameVersion;
				ComboBox comboBox2 = cmbGame;
				if (ClientModifier.ApplyClientPckPatch(text, (GAMES)comboBox2.SelectedIndex, comboBox.Text, pCKOptions, extraFiles, textBox2.Text, textBox.Text, bUnprotect: true))
				{
					grpKey.Enabled = true;
					object[] vars2 = new object[1] { Path.GetFileName(text) };
					TextStorage.TEXTS.ShowMessage(650, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars2);
					txtElementclientExeFN_TextChanged(null, null);
					goto IL_01b1;
				}
			}
			else
			{
				TextStorage.TEXTS.ShowErrorMessage(628);
			}
		}
		else
		{
			object[] vars3 = new object[1] { text };
			TextStorage.TEXTS.ShowMessage(251, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars3);
		}
		goto IL_01bf;
		IL_01bf:
		try
		{
			string text5 = "\\backup_";
			string text6 = string.Concat(Path.GetDirectoryName(text) + text5, Path.GetFileNameWithoutExtension(text));
			if (Directory.Exists(text6))
			{
				string arguments = "/select, " + text6;
				global::RSGlobal.RSGlobal.ShellP("explorer.exe", arguments, waitForExit: false);
			}
			else
			{
				TextStorage.TEXTS.ShowErrorMessage(635);
			}
		}
		catch (Exception ex)
		{
			object[] vars4 = new object[1] { ex.Message };
			TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars4);
		}
		goto IL_01b1;
		IL_01b1:
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool UpdatePckSettings(string pck_fn)
	{
		HttpWebRequest httpWebRequest = null;
		if (cmbGame.SelectedIndex < 0)
		{
			GC.KeepAlive(this);
			return false;
		}
		if (pck_fn == null)
		{
			string[] pCKFiles = PCKFiles;
			if (pCKFiles != null && (nint)pCKFiles.LongLength > 0)
			{
				pck_fn = pCKFiles[0];
			}
			if (pck_fn == null || !File.Exists(pck_fn))
			{
				TextStorage.TEXTS.ShowErrorMessage(654);
				GC.KeepAlive(this);
				return false;
			}
		}
		if (RAE.RSGlobal.antirecurse_UpdatePckSettings)
		{
			return false;
		}
		RAE.RSGlobal.antirecurse_UpdatePckSettings = true;
		bool flag = false;
		try
		{
			int selectedIndex = cmbProjects.SelectedIndex;
			int num = cmbProtectionLevel.SelectedIndex + 1;
			int num2 = 0;
			ExtraFiles = new Hashtable();
			if (chkProtectServerlist.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 0);
				string key = "serverlist";
				ExtraFiles.Add(key, cmbServerlistPCK.Text);
			}
			if (chkProtectElements.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 1) + num2;
				string key2 = "elements";
				ExtraFiles.Add(key2, cmbElementsPCK.Text);
			}
			if (chkProtectGShop.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 2) + num2;
				string key3 = "gshop";
				ExtraFiles.Add(key3, cmbGShopPCK.Text);
			}
			if (chkProtectTasks.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 3) + num2;
				string key4 = "tasks";
				ExtraFiles.Add(key4, cmbTasksPCK.Text);
			}
			if (chkProtectCustomFile.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 4) + num2;
				string key5 = "custom_file";
				ExtraFiles.Add(key5, cmbCustomFilePCK.Text);
			}
			if (chkProtectCustomFile2.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 5) + num2;
				string key6 = "custom_file2";
				ExtraFiles.Add(key6, cmbCustomFile2PCK.Text);
			}
			if (chkProtectPathData.Checked)
			{
				num2 = RAE.RSGlobal.pow(2, 6) + num2;
				string key7 = "path";
				ExtraFiles.Add(key7, cmbPathDataPCK.Text);
			}
			GAMES selectedIndex2 = (GAMES)cmbGame.SelectedIndex;
			bool flag2 = !TextStorage.TEXTS.DontShowExceptions;
			TextStorage.TEXTS.DontShowExceptions = true;
			PCK_PROTECTION_SETTINGS defaultSettings = PCK.GetDefaultSettings(pck_fn, &selectedIndex2);
			if (flag2)
			{
				TextStorage.TEXTS.DontShowExceptions = false;
			}
			if (offlinePckService)
			{
				InitOfflineProjects();
				defaultSettings.ProtectionLevel = (sbyte)num;
				defaultSettings.ExtraFilesMask = (byte)num2;
				PCKSettings = defaultSettings;
				byte[] structBytes = global::RSGlobal.RSGlobal.GetStructBytes(defaultSettings);
				CleanKey = Convert.ToBase64String(structBytes);
				EncryptedKey = EncryptKeyBytes(structBytes, cmbProjects.Text);
				txtKey.Text = CleanKey;
				grpKey.Text = TextStorage.TEXTS._GetText(653, 0, null);
				(PCKOptions = new PCK_PROTECTION_OPTIONS(PCKSettings, cmbProjects.Text)).Game = selectedIndex2;
				flag = true;
				RAE.RSGlobal.antirecurse_UpdatePckSettings = false;
				GC.KeepAlive(this);
				return true;
			}
			string text = ((cmbGameVersion.SelectedIndex > 0) ? ("_" + cmbGameVersion.Text) : "");
			string sGame = string.Concat("PCK_" + RAE.RSGlobal.GetGamePrefix(selectedIndex2), text);
			string[] array = new string[5];
			int num3 = selectedIndex;
			array[0] = num3.ToString();
			int num4 = num;
			array[1] = num4.ToString();
			int kEY_ = defaultSettings.KEY_1;
			array[2] = kEY_.ToString();
			int kEY_2 = defaultSettings.KEY_2;
			array[3] = kEY_2.ToString();
			int num5 = num2;
			array[4] = num5.ToString();
			string sExtraData = string.Join("\n", array);
			string sLang = ((LANG_INFO.CurrentLang == null) ? "en" : LANG_INFO.CurrentLang.Prefix);
			httpWebRequest = License.GenerateRequest(RAE.RSGlobal.GetPSByKeyE("mI0bOyyg"), sGame, sLang, sExtraData, UseBetaUpdateChannel: false);
			if (httpWebRequest == null)
			{
				SetOfflinePckService(TextStorage.TEXTS._GetText(506, 0, null));
				RAE.RSGlobal.antirecurse_UpdatePckSettings = false;
				GC.KeepAlive(this);
				return false;
			}
			string andDecodeResponse = License.GetAndDecodeResponse(ref httpWebRequest);
			if (string.IsNullOrWhiteSpace(andDecodeResponse))
			{
				SetOfflinePckService(TextStorage.TEXTS._GetText(506, 0, null));
				RAE.RSGlobal.antirecurse_UpdatePckSettings = false;
				GC.KeepAlive(this);
				return false;
			}
			string[] lines = global::RSGlobal.RSGlobal.GetLines(andDecodeResponse);
			if (lines[0].StartsWith("#KEY"))
			{
				char[] separator = new char[1] { ';' };
				EncryptedKey = lines[0].Split(separator)[1];
			}
			else if (lines[0].StartsWith("#INCORRECT_DATA"))
			{
				TextStorage.TEXTS.ShowErrorMessage(626);
			}
			else
			{
				TextStorage.TEXTS.ThrowEcxeptionT(483, null);
			}
			string text2 = (CleanKey = PCK_PROTECTION_SETTINGS.DecryptKey(EncryptedKey, cmbProjects.Text));
			txtKey.Text = text2;
			string text3 = TextStorage.TEXTS._GetText(653, 0, null);
			grpKey.Text = text3;
			PCK_PROTECTION_SETTINGS pCKSettings = PCK_PROTECTION_SETTINGS.Deserialize(EncryptedKey, cmbProjects.Text);
			PCKSettings = pCKSettings;
			(PCKOptions = new PCK_PROTECTION_OPTIONS(PCKSettings, cmbProjects.Text)).Game = selectedIndex2;
			flag = true;
			if (CommonStorage.License.UserName.StartsWith("Rody66"))
			{
				PCK_PROTECTION_OPTIONS pCKOptions = PCKOptions;
				TextBox textBox = txtKey;
				txtKey.Text = string.Concat(textBox.Text, string.Concat(Environment.NewLine + Environment.NewLine, pCKOptions.ToString()));
			}
		}
		catch (Exception ex)
		{
			if (ex is WebException)
			{
				SetOfflinePckService(ex.Message);
				flag = false;
				RAE.RSGlobal.antirecurse_UpdatePckSettings = false;
				GC.KeepAlive(this);
				return false;
			}
			if (ex.GetType() == typeof(ApplicationException))
			{
				object[] vars = new object[1] { ex.Message };
				TextStorage.TEXTS.ShowMessage(5, MessageBoxButtons.OK, MessageBoxIcon.Exclamation, vars);
			}
			else
			{
				MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			flag = false;
		}
		RAE.RSGlobal.antirecurse_UpdatePckSettings = false;
		GC.KeepAlive(this);
		return flag;
	}

	private static string EncryptKeyBytes(byte[] bytes, string projectName)
	{
		if (bytes == null)
		{
			return "";
		}
		byte[] array = (byte[])bytes.Clone();
		byte[] bytes2 = Encoding.GetEncoding(1251).GetBytes(projectName ?? "");
		if (bytes2.Length > 0)
		{
			for (int i = 0; i < 16 && i < array.Length; i++)
			{
				array[i] = (byte)(bytes2[i % bytes2.Length] ^ array[i]);
			}
		}
		return Convert.ToBase64String(array);
	}

	private void cmdSaveKey_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(txtKey.Text))
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.FileName = "key";
			saveFileDialog.Filter = "RodySoft Protector Key (*.rspck)|*.rspck|All Files (*.*)|*.*";
			if (saveFileDialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(saveFileDialog.FileName))
			{
				string encryptedKey = EncryptedKey;
				File.WriteAllText(saveFileDialog.FileName, encryptedKey, Encoding.ASCII);
				TextStorage.TEXTS.ShowMessage(630, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			}
		}
		GC.KeepAlive(this);
	}

	private void cmdRestoreFiles_Click(object sender, EventArgs e)
	{
		string text = txtClientPath.Text;
		if (string.IsNullOrWhiteSpace(text))
		{
			GC.KeepAlive(this);
			return;
		}
		if (text.StartsWith("\""))
		{
			text = text.Replace("\"", "");
		}
		bool flag = File.Exists(text);
		bool flag2 = Directory.Exists(text);
		string text2 = null;
		if (flag)
		{
			string text3 = "\\backup_";
			text2 = string.Concat(Path.GetDirectoryName(text) + text3, Path.GetFileNameWithoutExtension(text));
		}
		else if (flag2)
		{
			text2 = text + "BackupPCK";
		}
		if (Directory.Exists(text2))
		{
			string arguments = "/select, " + text2;
			global::RSGlobal.RSGlobal.ShellP("explorer.exe", arguments, waitForExit: false);
		}
		else
		{
			TextStorage.TEXTS.ShowErrorMessage(635);
		}
		GC.KeepAlive(this);
	}

	private void txtElementclientExeFN_TextChanged(object sender, EventArgs e)
	{
		if (panelDeveloper.Visible)
		{
			cmdUnprotectElementClient.Enabled = true;
			GC.KeepAlive(this);
			return;
		}
		string text = txtElementclientExeFN.Text;
		if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
		{
			ComboBox comboBox = cmbGameVersion;
			ComboBox comboBox2 = cmbGame;
			switch (ClientModifier.GetClientProtectionStatus(text, (GAMES)comboBox2.SelectedIndex, comboBox.Text))
			{
			case PROTECTION_STATUS.AVAILABLE:
				cmdProtectElementClient.Enabled = true;
				cmdUnprotectElementClient.Enabled = true;
				break;
			case PROTECTION_STATUS.PROTECTED:
			{
				cmdUnprotectElementClient.Enabled = true;
				byte b2 = ((!cmdUnprotectElementClient.Enabled) ? ((byte)1) : ((byte)0));
				cmdProtectElementClient.Enabled = b2 != 0;
				break;
			}
			case PROTECTION_STATUS.UNPROTECTED:
			{
				cmdUnprotectElementClient.Enabled = false;
				byte b = ((!cmdUnprotectElementClient.Enabled) ? ((byte)1) : ((byte)0));
				cmdProtectElementClient.Enabled = b != 0;
				break;
			}
			}
		}
		else
		{
			cmdProtectElementClient.Enabled = false;
			cmdUnprotectElementClient.Enabled = false;
		}
		GC.KeepAlive(this);
	}

	private void cmbGameVersion_SelectedIndexChanged(object sender, EventArgs e)
	{
		txtElementclientExeFN_TextChanged(null, null);
	}

	private void txtCustomFile_TextChanged(object sender, EventArgs e)
	{
		if (!IsCustomFileAllowed(txtCustomFile.Text))
		{
			TextStorage.TEXTS.ShowMessage(652, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			txtCustomFile.Text = "";
		}
		GC.KeepAlive(this);
	}

	private void txtCustomFile2_TextChanged(object sender, EventArgs e)
	{
		if (!IsCustomFileAllowed(txtCustomFile2.Text))
		{
			TextStorage.TEXTS.ShowMessage(652, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			txtCustomFile2.Text = "";
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private bool IsCustomFileAllowed(string text)
	{
		int num = ((!RAE.RSGlobal.ContainsIgnoreCase(text, "elements.data") && !RAE.RSGlobal.ContainsIgnoreCase(text, "tasks.data")) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	private void cmdNextKey_Click(object sender, EventArgs e)
	{
		string cleanKey = CleanKey;
		if (txtKey.Text == cleanKey)
		{
			txtKey.Text = "EK_" + EncryptedKey;
			string text = TextStorage.TEXTS._GetText(653, 1, null);
			grpKey.Text = text;
			string text2 = TextStorage.TEXTS._GetText(655, 1, null);
			cmdNextKey.Text = text2;
		}
		else
		{
			txtKey.Text = CleanKey;
			string text3 = TextStorage.TEXTS._GetText(653, 0, null);
			grpKey.Text = text3;
			string text4 = TextStorage.TEXTS._GetText(655, 0, null);
			cmdNextKey.Text = text4;
		}
		GC.KeepAlive(this);
	}

	private void txtElementclientExeFN_DoubleClick(object sender, EventArgs e)
	{
		byte b = (byte)((License.UserName == "Rody66" || License.UserName == "Rody66N" || License.UserName == "Wang Enqiang") ? 1u : 0u);
		panelDeveloper.Visible = true;
		cmdProtectElementClient.Enabled = true;
		GC.KeepAlive(this);
	}

	private void numAddingKey_ValueChanged(object sender, EventArgs e)
	{
	}

	private void numLicenseID_ValueChanged(object sender, EventArgs e)
	{
		numAddingKey_ValueChanged(null, null);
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
