using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class ElementsPermissionsEditor : Form
{
	private eListCollection eLC;

	private GroupBox grpOwner;

	private RadioButton radProtect;

	private RadioButton radUnprotect;

	private TextBox txtAuthor;

	private GroupBox groupBox1;

	private GroupBox grpAllowedUsersList;

	private Button cmdDelete;

	private Button cmdAdd;

	private DataGridView dgwLogins;

	private DataGridViewTextBoxColumn clmUsername;

	private GroupBox grpOptions;

	private CheckBox chkEncryptElements;

	private CheckBox chkAllUsersCanEditPermissions;

	private CommonStorage CStorage;

	private Button cmdcancel;

	private Button cmdApply;

	public Container components;

	public ElementsPermissionsEditor(eListCollection eLC, CommonStorage CStorage)
	{
		try
		{
			InitializeComponent();
			this.CStorage = CStorage;
			this.eLC = eLC;
			TextStorage.TEXTS.SetFormLanguage(this, null);
			if (!CommonStorage.License.Special.ElProtectionByLogin)
			{
				eLC.ProtectionStatus = ELEMENTS_PROTECTION_STATUS.UNPROTECTED;
			}
			byte b = ((eLC.ProtectionStatus == ELEMENTS_PROTECTION_STATUS.PROTECTED_BY_LOGIN) ? ((byte)1) : ((byte)0));
			radProtect.Checked = b != 0;
			if (eLC.AllowedLogins != null)
			{
				string staticUserName = CommonStorage.License.GetStaticUserName();
				string[] allowedLogins = eLC.AllowedLogins;
				if (allowedLogins != null && allowedLogins.Length != 0 && Array.IndexOf(allowedLogins, staticUserName) > -1)
				{
					goto IL_010a;
				}
			}
			if (CommonStorage.License.Licenses.IgnoreElProtectionByLogin)
			{
				goto IL_010a;
			}
			txtAuthor.Text = CommonStorage.License.GetStaticUserName();
			goto IL_00dc;
			IL_010a:
			txtAuthor.Text = eLC.AllowedLogins[0];
			int num = 1;
			if (1 < (nint)eLC.AllowedLogins.LongLength)
			{
				do
				{
					object[] values = new object[1] { eLC.AllowedLogins[num] };
					dgwLogins.Rows.Add(values);
					num++;
				}
				while (num < (nint)eLC.AllowedLogins.LongLength);
			}
			goto IL_00dc;
			IL_00dc:
			if (CommonStorage.License.Licenses.IgnoreElProtectionByLogin)
			{
				txtAuthor.ReadOnly = false;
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
		((IDisposable)components)?.Dispose();
		GC.KeepAlive(this);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ElementsPermissionsEditor));
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdApply = new System.Windows.Forms.Button();
		this.grpOwner = new System.Windows.Forms.GroupBox();
		this.txtAuthor = new System.Windows.Forms.TextBox();
		this.radProtect = new System.Windows.Forms.RadioButton();
		this.radUnprotect = new System.Windows.Forms.RadioButton();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.grpOptions = new System.Windows.Forms.GroupBox();
		this.chkEncryptElements = new System.Windows.Forms.CheckBox();
		this.chkAllUsersCanEditPermissions = new System.Windows.Forms.CheckBox();
		this.grpAllowedUsersList = new System.Windows.Forms.GroupBox();
		this.cmdDelete = new System.Windows.Forms.Button();
		this.cmdAdd = new System.Windows.Forms.Button();
		this.dgwLogins = new System.Windows.Forms.DataGridView();
		this.clmUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.grpOwner.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.grpOptions.SuspendLayout();
		this.grpAllowedUsersList.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dgwLogins).BeginInit();
		base.SuspendLayout();
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = (System.Drawing.Image)resources.GetObject("cmdcancel.Image");
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location = new System.Drawing.Point(149, 482);
		this.cmdcancel.Location = location;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size = new System.Drawing.Size(134, 25);
		this.cmdcancel.Size = size;
		this.cmdcancel.TabIndex = 35;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdcancel.Click += new System.EventHandler(cmdcancel_Click);
		this.cmdApply.AutoSize = true;
		this.cmdApply.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdApply.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdApply.Image = (System.Drawing.Image)resources.GetObject("cmdApply.Image");
		this.cmdApply.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location2 = new System.Drawing.Point(9, 482);
		this.cmdApply.Location = location2;
		this.cmdApply.Name = "cmdApply";
		System.Drawing.Size size2 = new System.Drawing.Size(134, 25);
		this.cmdApply.Size = size2;
		this.cmdApply.TabIndex = 34;
		this.cmdApply.TabStop = false;
		this.cmdApply.Text = "Apply";
		this.cmdApply.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdApply.UseVisualStyleBackColor = true;
		this.cmdApply.Click += new System.EventHandler(cmdApply_Click);
		System.Windows.Forms.TextBox value = this.txtAuthor;
		this.grpOwner.Controls.Add(value);
		this.grpOwner.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location3 = new System.Drawing.Point(6, 7);
		this.grpOwner.Location = location3;
		this.grpOwner.Name = "grpOwner";
		System.Drawing.Size size3 = new System.Drawing.Size(268, 44);
		this.grpOwner.Size = size3;
		this.grpOwner.TabIndex = 37;
		this.grpOwner.TabStop = false;
		this.grpOwner.Text = "Owner";
		this.txtAuthor.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location4 = new System.Drawing.Point(5, 15);
		this.txtAuthor.Location = location4;
		this.txtAuthor.Name = "txtAuthor";
		this.txtAuthor.ReadOnly = true;
		System.Drawing.Size size4 = new System.Drawing.Size(258, 23);
		this.txtAuthor.Size = size4;
		this.txtAuthor.TabIndex = 41;
		this.txtAuthor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.radProtect.Appearance = System.Windows.Forms.Appearance.Button;
		this.radProtect.AutoSize = true;
		this.radProtect.Image = (System.Drawing.Image)resources.GetObject("radProtect.Image");
		System.Drawing.Point location5 = new System.Drawing.Point(3, 335);
		this.radProtect.Location = location5;
		this.radProtect.Name = "radProtect";
		System.Drawing.Size size5 = new System.Drawing.Size(134, 134);
		this.radProtect.Size = size5;
		this.radProtect.TabIndex = 38;
		this.radProtect.UseVisualStyleBackColor = true;
		this.radProtect.CheckedChanged += new System.EventHandler(radProtect_CheckedChanged);
		this.radProtect.Click += new System.EventHandler(radProtect_Click);
		this.radUnprotect.Appearance = System.Windows.Forms.Appearance.Button;
		this.radUnprotect.AutoSize = true;
		this.radUnprotect.Checked = true;
		this.radUnprotect.Image = (System.Drawing.Image)resources.GetObject("radUnprotect.Image");
		System.Drawing.Point location6 = new System.Drawing.Point(143, 335);
		this.radUnprotect.Location = location6;
		this.radUnprotect.Name = "radUnprotect";
		System.Drawing.Size size6 = new System.Drawing.Size(134, 134);
		this.radUnprotect.Size = size6;
		this.radUnprotect.TabIndex = 39;
		this.radUnprotect.TabStop = true;
		this.radUnprotect.UseVisualStyleBackColor = true;
		this.radUnprotect.CheckedChanged += new System.EventHandler(radUnprotect_CheckedChanged);
		System.Windows.Forms.GroupBox value2 = this.grpOptions;
		this.groupBox1.Controls.Add(value2);
		System.Windows.Forms.GroupBox value3 = this.grpAllowedUsersList;
		this.groupBox1.Controls.Add(value3);
		System.Windows.Forms.RadioButton value4 = this.radUnprotect;
		this.groupBox1.Controls.Add(value4);
		System.Windows.Forms.GroupBox value5 = this.grpOwner;
		this.groupBox1.Controls.Add(value5);
		System.Windows.Forms.RadioButton value6 = this.radProtect;
		this.groupBox1.Controls.Add(value6);
		System.Drawing.Point location7 = new System.Drawing.Point(6, 0);
		this.groupBox1.Location = location7;
		this.groupBox1.Name = "groupBox1";
		System.Drawing.Size size7 = new System.Drawing.Size(280, 476);
		this.groupBox1.Size = size7;
		this.groupBox1.TabIndex = 40;
		this.groupBox1.TabStop = false;
		System.Windows.Forms.CheckBox value7 = this.chkEncryptElements;
		this.grpOptions.Controls.Add(value7);
		System.Windows.Forms.CheckBox value8 = this.chkAllUsersCanEditPermissions;
		this.grpOptions.Controls.Add(value8);
		this.grpOptions.Enabled = false;
		System.Drawing.Point location8 = new System.Drawing.Point(6, 277);
		this.grpOptions.Location = location8;
		this.grpOptions.Name = "grpOptions";
		System.Drawing.Size size8 = new System.Drawing.Size(268, 53);
		this.grpOptions.Size = size8;
		this.grpOptions.TabIndex = 41;
		this.grpOptions.TabStop = false;
		this.grpOptions.Text = "Options";
		this.chkEncryptElements.AutoSize = true;
		this.chkEncryptElements.Enabled = false;
		System.Drawing.Point location9 = new System.Drawing.Point(3, 34);
		this.chkEncryptElements.Location = location9;
		this.chkEncryptElements.Name = "chkEncryptElements";
		System.Drawing.Size size9 = new System.Drawing.Size(180, 17);
		this.chkEncryptElements.Size = size9;
		this.chkEncryptElements.TabIndex = 1;
		this.chkEncryptElements.Text = "Encrypt elements.data (PW)";
		this.chkEncryptElements.UseVisualStyleBackColor = true;
		this.chkAllUsersCanEditPermissions.AutoSize = true;
		System.Drawing.Point location10 = new System.Drawing.Point(3, 16);
		this.chkAllUsersCanEditPermissions.Location = location10;
		this.chkAllUsersCanEditPermissions.Name = "chkAllUsersCanEditPermissions";
		System.Drawing.Size size10 = new System.Drawing.Size(243, 17);
		this.chkAllUsersCanEditPermissions.Size = size10;
		this.chkAllUsersCanEditPermissions.TabIndex = 0;
		this.chkAllUsersCanEditPermissions.Text = "All users can edit permissions";
		this.chkAllUsersCanEditPermissions.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button value9 = this.cmdDelete;
		this.grpAllowedUsersList.Controls.Add(value9);
		System.Windows.Forms.Button value10 = this.cmdAdd;
		this.grpAllowedUsersList.Controls.Add(value10);
		System.Windows.Forms.DataGridView value11 = this.dgwLogins;
		this.grpAllowedUsersList.Controls.Add(value11);
		this.grpAllowedUsersList.Enabled = false;
		this.grpAllowedUsersList.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location11 = new System.Drawing.Point(6, 53);
		this.grpAllowedUsersList.Location = location11;
		this.grpAllowedUsersList.Name = "grpAllowedUsersList";
		System.Drawing.Size size11 = new System.Drawing.Size(268, 222);
		this.grpAllowedUsersList.Size = size11;
		this.grpAllowedUsersList.TabIndex = 40;
		this.grpAllowedUsersList.TabStop = false;
		this.grpAllowedUsersList.Text = "Allowed users (logins)";
		this.cmdDelete.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdDelete.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.cmdDelete.Image = (System.Drawing.Image)resources.GetObject("cmdDelete.Image");
		System.Drawing.Point location12 = new System.Drawing.Point(137, 194);
		this.cmdDelete.Location = location12;
		this.cmdDelete.Name = "cmdDelete";
		System.Drawing.Size size12 = new System.Drawing.Size(125, 24);
		this.cmdDelete.Size = size12;
		this.cmdDelete.TabIndex = 143;
		this.cmdDelete.Text = "Delete";
		this.cmdDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDelete.UseVisualStyleBackColor = true;
		this.cmdDelete.Click += new System.EventHandler(cmdDelete_Click);
		this.cmdAdd.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.cmdAdd.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.cmdAdd.Image = (System.Drawing.Image)resources.GetObject("cmdAdd.Image");
		System.Drawing.Point location13 = new System.Drawing.Point(6, 194);
		this.cmdAdd.Location = location13;
		this.cmdAdd.Name = "cmdAdd";
		System.Drawing.Size size13 = new System.Drawing.Size(125, 24);
		this.cmdAdd.Size = size13;
		this.cmdAdd.TabIndex = 142;
		this.cmdAdd.Text = "Add";
		this.cmdAdd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.cmdAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAdd.UseVisualStyleBackColor = true;
		this.cmdAdd.Click += new System.EventHandler(cmdAdd_Click);
		this.dgwLogins.AllowUserToResizeColumns = false;
		this.dgwLogins.AllowUserToResizeRows = false;
		this.dgwLogins.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color white = System.Drawing.Color.White;
		this.dgwLogins.BackgroundColor = white;
		this.dgwLogins.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.dgwLogins.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
		this.dgwLogins.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwLogins.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this.dgwLogins.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[1] { this.clmUsername };
		this.dgwLogins.Columns.AddRange(dataGridViewColumns);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color white2 = System.Drawing.Color.White;
		dataGridViewCellStyle.BackColor = white2;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color black = System.Drawing.Color.Black;
		dataGridViewCellStyle.ForeColor = black;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color white3 = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionForeColor = white3;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwLogins.DefaultCellStyle = dataGridViewCellStyle;
		System.Drawing.Color silver = System.Drawing.Color.Silver;
		this.dgwLogins.GridColor = silver;
		System.Drawing.Point location14 = new System.Drawing.Point(6, 17);
		this.dgwLogins.Location = location14;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.dgwLogins.Margin = margin;
		this.dgwLogins.MultiSelect = false;
		this.dgwLogins.Name = "dgwLogins";
		this.dgwLogins.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.BackColor = control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.ForeColor = windowText;
		System.Drawing.Color highlight2 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionBackColor = highlight2;
		System.Drawing.Color highlightText = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.SelectionForeColor = highlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwLogins.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwLogins.RowHeadersVisible = false;
		this.dgwLogins.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwLogins.RowsDefaultCellStyle = dataGridViewCellStyle3;
		string familyName = "Segoe UI";
		this.dgwLogins.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dgwLogins.RowTemplate.Height = 18;
		this.dgwLogins.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwLogins.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwLogins.ShowCellToolTips = false;
		System.Drawing.Size size14 = new System.Drawing.Size(256, 172);
		this.dgwLogins.Size = size14;
		this.dgwLogins.TabIndex = 141;
		this.clmUsername.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmUsername.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmUsername.HeaderText = "User";
		this.clmUsername.Name = "clmUsername";
		this.clmUsername.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(292, 512);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value12 = this.cmdcancel;
		base.Controls.Add(value12);
		System.Windows.Forms.Button value13 = this.cmdApply;
		base.Controls.Add(value13);
		System.Windows.Forms.GroupBox value14 = this.groupBox1;
		base.Controls.Add(value14);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ElementsPermissionsEditor";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Permissions of elements.data";
		base.TopMost = true;
		base.Shown += new System.EventHandler(ElementsPermissionsEditor_Shown);
		this.grpOwner.ResumeLayout(false);
		this.grpOwner.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.grpOptions.ResumeLayout(false);
		this.grpOptions.PerformLayout();
		this.grpAllowedUsersList.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.dgwLogins).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void cmdcancel_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void ElementsPermissionsEditor_Shown(object sender, EventArgs e)
	{
	}

	private void radProtect_CheckedChanged(object sender, EventArgs e)
	{
		byte b;
		if (radProtect.Checked)
		{
			if (CommonStorage.License.Special.ElProtectionByLogin)
			{
				grpOptions.Enabled = true;
				chkAllUsersCanEditPermissions.Checked = eLC.IsUsersCanEditPermissions;
				eListCollection eListCollection2 = eLC;
				if (!eListCollection2.IsUsersCanEditPermissions)
				{
					string[] allowedLogins = eListCollection2.AllowedLogins;
					if (allowedLogins != null && (nint)allowedLogins.LongLength >= 2 && !(eLC.AllowedLogins[0] == CommonStorage.License.GetStaticUserName()))
					{
						b = 0;
						goto IL_00cd;
					}
				}
				b = 1;
				goto IL_00cd;
			}
			radUnprotect.Checked = true;
		}
		goto IL_00c0;
		IL_00cd:
		grpAllowedUsersList.Enabled = b != 0;
		chkAllUsersCanEditPermissions.Enabled = grpAllowedUsersList.Enabled;
		byte b2 = (byte)((CommonStorage.License.Special.PW.ElCorruption && eLC.IsElementsEncrypted) ? 1u : 0u);
		chkEncryptElements.Checked = b2 != 0;
		if (chkEncryptElements.Checked)
		{
			chkEncryptElements.Enabled = true;
		}
		goto IL_00c0;
		IL_00c0:
		GC.KeepAlive(this);
	}

	private void cmdApply_Click(object sender, EventArgs e)
	{
		if (CommonStorage.License.Special.ElProtectionByLogin)
		{
			if (radUnprotect.Checked)
			{
				eLC.ProtectionStatus = ELEMENTS_PROTECTION_STATUS.UNPROTECTED;
			}
			else if (radProtect.Checked)
			{
				eLC.ProtectionStatus = ELEMENTS_PROTECTION_STATUS.PROTECTED_BY_LOGIN;
			}
			List<string> list = new List<string>();
			int num = 0;
			if (0 < dgwLogins.RowCount)
			{
				do
				{
					string text = (string)dgwLogins.Rows[num].Cells[0].Value;
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(LICENSE_INFO.GetStaticUserName(text));
					}
					num++;
				}
				while (num < dgwLogins.RowCount);
			}
			int num2 = list.Count + 1;
			eLC.AllowedLogins = new string[num2];
			eLC.AllowedLogins[0] = txtAuthor.Text;
			string[] allowedLogins = eLC.AllowedLogins;
			Array.Copy(list.ToArray(), 0, allowedLogins, 1, list.Count);
			eLC.IsElementsEncrypted = chkEncryptElements.Checked;
			eLC.IsUsersCanEditPermissions = chkAllUsersCanEditPermissions.Checked;
			base.DialogResult = DialogResult.OK;
		}
		Close();
	}

	private void cmdAdd_Click(object sender, EventArgs e)
	{
		dgwLogins.Rows.Add();
		GC.KeepAlive(this);
	}

	private void cmdDelete_Click(object sender, EventArgs e)
	{
		try
		{
			if (dgwLogins.SelectedRows.Count > 0 && dgwLogins.RowCount > 1)
			{
				DataGridView dataGridView = dgwLogins;
				dgwLogins.Rows.RemoveAt(dataGridView.SelectedRows[0].Index);
			}
		}
		catch (Exception)
		{
		}
		GC.KeepAlive(this);
	}

	private void radUnprotect_CheckedChanged(object sender, EventArgs e)
	{
		if (radUnprotect.Checked)
		{
			grpAllowedUsersList.Enabled = false;
			grpOptions.Enabled = false;
		}
		GC.KeepAlive(this);
	}

	private void radProtect_Click(object sender, EventArgs e)
	{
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
