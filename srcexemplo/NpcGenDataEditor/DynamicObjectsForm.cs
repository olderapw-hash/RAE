using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NpcGenDataEditor;

public class DynamicObjectsForm : Form
{
	private Button Accept;

	private Button Cancel;

	private IContainer components = null;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;

	private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;

	private DataGridView DynamicGrid;

	private PictureBox DynamicPictureBox;

	private List<DefaultInformation> DynamicsList;

	private NPCGenEditorLukaForm Main_form;

	private int Window;

	public int SetWindow
	{
		set
		{
			Window = value;
		}
	}

	public DynamicObjectsForm(List<DefaultInformation> Default, NPCGenEditorLukaForm fm)
	{
		DynamicsList = Default;
		InitializeComponent();
		SortDynamics();
		Main_form = fm;
	}

	public Image Image_resize(Image b, int Width, int Height)
	{
		Image image = new Bitmap(Width, Height);
		using (Graphics graphics = Graphics.FromImage(image))
		{
			graphics.DrawImage(b, 0, 0, Width, Height);
			graphics.Dispose();
		}
		return image;
	}

	public void LanguageChange(int Language)
	{
		switch (Language)
		{
		case 1:
			Accept.Text = "Принять";
			Cancel.Text = "Отменить";
			break;
		case 2:
			Accept.Text = "Accept";
			Cancel.Text = "Cancel";
			break;
		}
	}

	public void SetColor(int Color)
	{
		if (Color == 2)
		{
			BackColor = System.Drawing.Color.FromArgb(58, 58, 58);
			DynamicPictureBox.BackColor = System.Drawing.Color.FromArgb(58, 58, 58);
		}
		else
		{
			BackColor = System.Drawing.Color.WhiteSmoke;
			DynamicPictureBox.BackColor = System.Drawing.Color.WhiteSmoke;
		}
	}

	public void SortDynamics()
	{
		DynamicGrid.Rows.Clear();
		for (int i = 0; i < DynamicsList.Count; i++)
		{
			DynamicGrid.Rows.Add(i + 1, DynamicsList[i].Id, DynamicsList[i].Name);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void Accept_Click(object sender, EventArgs e)
	{
		if (DynamicGrid.CurrentRow != null && DynamicGrid.CurrentRow.Index != -1)
		{
			Main_form.SetId(Convert.ToInt32(DynamicGrid.CurrentRow.Cells[1].Value), 3, Window);
			Hide();
		}
	}

	private void Cancel_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void DynamicGrid_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		Main_form.SetId(Convert.ToInt32(DynamicGrid.CurrentRow.Cells[1].Value), 3, Window);
		Hide();
	}

	private void DynamicGrid_CurrentCellChanged(object sender, EventArgs e)
	{
		if (DynamicGrid.CurrentRow != null && DynamicGrid.CurrentRow.Index != -1)
		{
			string text = $"{Application.StartupPath}\\DynamicObjects\\d{DynamicGrid.Rows[DynamicGrid.CurrentRow.Index].Cells[1].Value}.jpg";
			if (File.Exists(text))
			{
				DynamicPictureBox.Image = Image_resize(Image.FromFile(text), 456, 257);
			}
		}
	}

	private void InitializeComponent()
	{
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NpcGenDataEditor.DynamicObjectsForm));
		this.DynamicGrid = new System.Windows.Forms.DataGridView();
		this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Cancel = new System.Windows.Forms.Button();
		this.Accept = new System.Windows.Forms.Button();
		this.DynamicPictureBox = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this.DynamicGrid).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DynamicPictureBox).BeginInit();
		base.SuspendLayout();
		this.DynamicGrid.AllowUserToAddRows = false;
		this.DynamicGrid.AllowUserToDeleteRows = false;
		this.DynamicGrid.AllowUserToResizeColumns = false;
		this.DynamicGrid.AllowUserToResizeRows = false;
		this.DynamicGrid.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.DynamicGrid.BackgroundColor = System.Drawing.Color.FromArgb(15, 15, 15);
		this.DynamicGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.DynamicGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.DynamicGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this.DynamicGrid.Columns.AddRange(this.dataGridViewTextBoxColumn12, this.dataGridViewTextBoxColumn13, this.dataGridViewTextBoxColumn14);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.Color.FromArgb(15, 15, 15);
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.DynamicGrid.DefaultCellStyle = dataGridViewCellStyle;
		this.DynamicGrid.EnableHeadersVisualStyles = false;
		this.DynamicGrid.Location = new System.Drawing.Point(1, 0);
		this.DynamicGrid.MultiSelect = false;
		this.DynamicGrid.Name = "DynamicGrid";
		this.DynamicGrid.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.DynamicGrid.RowHeadersVisible = false;
		this.DynamicGrid.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DynamicGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.DynamicGrid.ShowCellErrors = false;
		this.DynamicGrid.ShowCellToolTips = false;
		this.DynamicGrid.ShowEditingIcon = false;
		this.DynamicGrid.ShowRowErrors = false;
		this.DynamicGrid.Size = new System.Drawing.Size(303, 335);
		this.DynamicGrid.TabIndex = 18;
		this.DynamicGrid.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(DynamicGrid_CellMouseDoubleClick);
		this.DynamicGrid.CurrentCellChanged += new System.EventHandler(DynamicGrid_CurrentCellChanged);
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.dataGridViewTextBoxColumn12.DefaultCellStyle = dataGridViewCellStyle2;
		this.dataGridViewTextBoxColumn12.FillWeight = 6.912442f;
		this.dataGridViewTextBoxColumn12.HeaderText = "#";
		this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
		this.dataGridViewTextBoxColumn12.ReadOnly = true;
		this.dataGridViewTextBoxColumn12.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn12.Width = 45;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(77, 255, 143);
		this.dataGridViewTextBoxColumn13.DefaultCellStyle = dataGridViewCellStyle3;
		this.dataGridViewTextBoxColumn13.FillWeight = 44.7233f;
		this.dataGridViewTextBoxColumn13.HeaderText = "  ID";
		this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
		this.dataGridViewTextBoxColumn13.ReadOnly = true;
		this.dataGridViewTextBoxColumn13.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn13.Width = 60;
		dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
		this.dataGridViewTextBoxColumn14.DefaultCellStyle = dataGridViewCellStyle4;
		this.dataGridViewTextBoxColumn14.HeaderText = "Name";
		this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
		this.dataGridViewTextBoxColumn14.ReadOnly = true;
		this.dataGridViewTextBoxColumn14.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.dataGridViewTextBoxColumn14.Width = 195;
		this.Cancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.Cancel.Image = (System.Drawing.Image)resources.GetObject("Cancel.Image");
		this.Cancel.Location = new System.Drawing.Point(535, 263);
		this.Cancel.Name = "Cancel";
		this.Cancel.Size = new System.Drawing.Size(228, 72);
		this.Cancel.TabIndex = 21;
		this.Cancel.Text = "Cancel";
		this.Cancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Cancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.Cancel.UseVisualStyleBackColor = true;
		this.Cancel.Click += new System.EventHandler(Cancel_Click);
		this.Accept.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.Accept.Image = (System.Drawing.Image)resources.GetObject("Accept.Image");
		this.Accept.Location = new System.Drawing.Point(307, 263);
		this.Accept.Name = "Accept";
		this.Accept.Size = new System.Drawing.Size(228, 72);
		this.Accept.TabIndex = 20;
		this.Accept.Text = "Accept";
		this.Accept.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.Accept.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.Accept.UseVisualStyleBackColor = true;
		this.Accept.Click += new System.EventHandler(Accept_Click);
		this.DynamicPictureBox.BackColor = System.Drawing.Color.WhiteSmoke;
		this.DynamicPictureBox.Location = new System.Drawing.Point(307, 0);
		this.DynamicPictureBox.Name = "DynamicPictureBox";
		this.DynamicPictureBox.Size = new System.Drawing.Size(456, 257);
		this.DynamicPictureBox.TabIndex = 19;
		this.DynamicPictureBox.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(765, 336);
		base.Controls.Add(this.Cancel);
		base.Controls.Add(this.Accept);
		base.Controls.Add(this.DynamicPictureBox);
		base.Controls.Add(this.DynamicGrid);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DynamicObjectsForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Choose Dynamic object";
		((System.ComponentModel.ISupportInitialize)this.DynamicGrid).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DynamicPictureBox).EndInit();
		base.ResumeLayout(false);
	}
}
