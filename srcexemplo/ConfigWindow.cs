using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

public class ConfigWindow : Form
{
	protected int conversationListIndex;

	protected string loadedConfFileName;

	protected string[] listNames;

	protected string[] listOffsets;

	protected string[][] fieldNames;

	protected string[][] fieldTypes;

	private MenuStrip menuStrip_mainMenu;

	private ToolStripMenuItem toolStripMenuItem1;

	private ToolStripMenuItem loadToolStripMenuItem;

	private ToolStripMenuItem saveToolStripMenuItem;

	private ComboBox comboBox_lists;

	private Label label1;

	private TextBox textBox_listName;

	private Label label2;

	private DataGridView dataGridView_item;

	private ContextMenuStrip contextMenuStrip_row;

	private ToolStripMenuItem addRowToolStripMenuItem;

	private ToolStripMenuItem deleteRowToolStripMenuItem;

	private DataGridViewTextBoxColumn Column1;

	private DataGridViewTextBoxColumn Column2;

	private Button button1;

	private Button button2;

	private Label label3;

	private TextBox textBox_offset;

	private Label label4;

	private TextBox textBox_conversationListIndex;

	private ToolStripSeparator toolStripSeparator1;

	private ToolStripMenuItem scanNewGenerationExperimentalToolStripMenuItem;

	private IContainer components;

	public ConfigWindow()
	{
		try
		{
			InitializeComponent();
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		this.menuStrip_mainMenu = new System.Windows.Forms.MenuStrip();
		this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this.loadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.comboBox_lists = new System.Windows.Forms.ComboBox();
		this.label1 = new System.Windows.Forms.Label();
		this.textBox_listName = new System.Windows.Forms.TextBox();
		this.label2 = new System.Windows.Forms.Label();
		this.dataGridView_item = new System.Windows.Forms.DataGridView();
		this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.contextMenuStrip_row = new System.Windows.Forms.ContextMenuStrip(this.components);
		this.addRowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.deleteRowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.button1 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.label3 = new System.Windows.Forms.Label();
		this.textBox_offset = new System.Windows.Forms.TextBox();
		this.label4 = new System.Windows.Forms.Label();
		this.textBox_conversationListIndex = new System.Windows.Forms.TextBox();
		this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this.scanNewGenerationExperimentalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this.menuStrip_mainMenu.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_item).BeginInit();
		this.contextMenuStrip_row.SuspendLayout();
		base.SuspendLayout();
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		this.menuStrip_mainMenu.BackColor = control;
		System.Windows.Forms.ToolStripItem[] toolStripItems = new System.Windows.Forms.ToolStripItem[1] { this.toolStripMenuItem1 };
		this.menuStrip_mainMenu.Items.AddRange(toolStripItems);
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		this.menuStrip_mainMenu.Location = location;
		this.menuStrip_mainMenu.Name = "menuStrip_mainMenu";
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(0, 2, 2, 2);
		this.menuStrip_mainMenu.Padding = padding;
		this.menuStrip_mainMenu.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
		System.Drawing.Size size = new System.Drawing.Size(312, 24);
		this.menuStrip_mainMenu.Size = size;
		this.menuStrip_mainMenu.TabIndex = 1;
		this.menuStrip_mainMenu.Text = "menuStrip1";
		this.toolStripMenuItem1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		System.Windows.Forms.ToolStripItem[] toolStripItems2 = new System.Windows.Forms.ToolStripItem[4] { this.loadToolStripMenuItem, this.saveToolStripMenuItem, this.toolStripSeparator1, this.scanNewGenerationExperimentalToolStripMenuItem };
		this.toolStripMenuItem1.DropDownItems.AddRange(toolStripItems2);
		this.toolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		System.Windows.Forms.Padding padding2 = new System.Windows.Forms.Padding(0);
		this.toolStripMenuItem1.Padding = padding2;
		System.Drawing.Size size2 = new System.Drawing.Size(29, 20);
		this.toolStripMenuItem1.Size = size2;
		this.toolStripMenuItem1.Text = "File";
		this.toolStripMenuItem1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.loadToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.loadToolStripMenuItem.Name = "loadToolStripMenuItem";
		System.Drawing.Size size3 = new System.Drawing.Size(240, 22);
		this.loadToolStripMenuItem.Size = size3;
		this.loadToolStripMenuItem.Text = "Load...";
		this.loadToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.loadToolStripMenuItem.Click += new System.EventHandler(click_load);
		this.saveToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
		this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
		System.Drawing.Size size4 = new System.Drawing.Size(240, 22);
		this.saveToolStripMenuItem.Size = size4;
		this.saveToolStripMenuItem.Text = "Save As...";
		this.saveToolStripMenuItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.saveToolStripMenuItem.Click += new System.EventHandler(click_save);
		this.comboBox_lists.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.comboBox_lists.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox_lists.FormattingEnabled = true;
		System.Drawing.Point location2 = new System.Drawing.Point(125, 53);
		this.comboBox_lists.Location = location2;
		this.comboBox_lists.Name = "comboBox_lists";
		System.Drawing.Size size5 = new System.Drawing.Size(185, 21);
		this.comboBox_lists.Size = size5;
		this.comboBox_lists.TabIndex = 2;
		this.comboBox_lists.SelectedIndexChanged += new System.EventHandler(change_list);
		this.label1.AutoSize = true;
		System.Drawing.Point location3 = new System.Drawing.Point(-1, 112);
		this.label1.Location = location3;
		this.label1.Name = "label1";
		System.Drawing.Size size6 = new System.Drawing.Size(57, 13);
		this.label1.Size = size6;
		this.label1.TabIndex = 3;
		this.label1.Text = "List Name:";
		this.textBox_listName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location4 = new System.Drawing.Point(125, 109);
		this.textBox_listName.Location = location4;
		this.textBox_listName.Name = "textBox_listName";
		System.Drawing.Size size7 = new System.Drawing.Size(185, 20);
		this.textBox_listName.Size = size7;
		this.textBox_listName.TabIndex = 4;
		this.textBox_listName.TextChanged += new System.EventHandler(change_listName);
		this.label2.AutoSize = true;
		System.Drawing.Point location5 = new System.Drawing.Point(-1, 138);
		this.label2.Location = location5;
		this.label2.Name = "label2";
		System.Drawing.Size size8 = new System.Drawing.Size(67, 13);
		this.label2.Size = size8;
		this.label2.TabIndex = 5;
		this.label2.Text = "Offset Bytes:";
		this.dataGridView_item.AllowUserToAddRows = false;
		this.dataGridView_item.AllowUserToDeleteRows = false;
		this.dataGridView_item.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backgroundColor = System.Drawing.SystemColors.Window;
		this.dataGridView_item.BackgroundColor = backgroundColor;
		this.dataGridView_item.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dataGridView_item.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[2] { this.Column1, this.Column2 };
		this.dataGridView_item.Columns.AddRange(dataGridViewColumns);
		this.dataGridView_item.ContextMenuStrip = this.contextMenuStrip_row;
		System.Drawing.Point location6 = new System.Drawing.Point(2, 161);
		this.dataGridView_item.Location = location6;
		this.dataGridView_item.MultiSelect = false;
		this.dataGridView_item.Name = "dataGridView_item";
		this.dataGridView_item.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control2 = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.BackColor = control2;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Drawing.Color windowText = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.ForeColor = windowText;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color highlightText = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.SelectionForeColor = highlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dataGridView_item.RowHeadersDefaultCellStyle = dataGridViewCellStyle;
		this.dataGridView_item.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToFirstHeader;
		this.dataGridView_item.RowTemplate.Height = 18;
		this.dataGridView_item.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		System.Drawing.Size size9 = new System.Drawing.Size(308, 290);
		this.dataGridView_item.Size = size9;
		this.dataGridView_item.TabIndex = 7;
		this.dataGridView_item.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(change_row);
		this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
		this.Column1.HeaderText = "Name";
		this.Column1.Name = "Column1";
		this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.Column1.Width = 41;
		this.Column2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.Column2.HeaderText = "Type";
		this.Column2.Name = "Column2";
		this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.contextMenuStrip_row.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		System.Windows.Forms.ToolStripItem[] toolStripItems3 = new System.Windows.Forms.ToolStripItem[2] { this.addRowToolStripMenuItem, this.deleteRowToolStripMenuItem };
		this.contextMenuStrip_row.Items.AddRange(toolStripItems3);
		this.contextMenuStrip_row.Name = "contextMenuStrip1";
		this.contextMenuStrip_row.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
		this.contextMenuStrip_row.ShowImageMargin = false;
		System.Drawing.Size size10 = new System.Drawing.Size(109, 48);
		this.contextMenuStrip_row.Size = size10;
		this.addRowToolStripMenuItem.Name = "addRowToolStripMenuItem";
		System.Drawing.Size size11 = new System.Drawing.Size(108, 22);
		this.addRowToolStripMenuItem.Size = size11;
		this.addRowToolStripMenuItem.Text = "Add Row";
		this.addRowToolStripMenuItem.Click += new System.EventHandler(add_row);
		this.deleteRowToolStripMenuItem.Name = "deleteRowToolStripMenuItem";
		System.Drawing.Size size12 = new System.Drawing.Size(108, 22);
		this.deleteRowToolStripMenuItem.Size = size12;
		this.deleteRowToolStripMenuItem.Text = "Delete Row";
		this.deleteRowToolStripMenuItem.Click += new System.EventHandler(delete_row);
		this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location7 = new System.Drawing.Point(220, 80);
		this.button1.Location = location7;
		this.button1.Name = "button1";
		System.Drawing.Size size13 = new System.Drawing.Size(90, 23);
		this.button1.Size = size13;
		this.button1.TabIndex = 8;
		this.button1.Text = "Delete";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(click_deleteList);
		this.button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location8 = new System.Drawing.Point(125, 80);
		this.button2.Location = location8;
		this.button2.Name = "button2";
		System.Drawing.Size size14 = new System.Drawing.Size(89, 23);
		this.button2.Size = size14;
		this.button2.TabIndex = 9;
		this.button2.Text = "Add New";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(click_addList);
		this.label3.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(-1, 56);
		this.label3.Location = location9;
		this.label3.Name = "label3";
		System.Drawing.Size size15 = new System.Drawing.Size(26, 13);
		this.label3.Size = size15;
		this.label3.TabIndex = 10;
		this.label3.Text = "List:";
		this.textBox_offset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location10 = new System.Drawing.Point(125, 135);
		this.textBox_offset.Location = location10;
		this.textBox_offset.Name = "textBox_offset";
		System.Drawing.Size size16 = new System.Drawing.Size(185, 20);
		this.textBox_offset.Size = size16;
		this.textBox_offset.TabIndex = 11;
		this.textBox_offset.TextChanged += new System.EventHandler(change_listOffset);
		this.label4.AutoSize = true;
		System.Drawing.Point location11 = new System.Drawing.Point(-1, 30);
		this.label4.Location = location11;
		this.label4.Name = "label4";
		System.Drawing.Size size17 = new System.Drawing.Size(120, 13);
		this.label4.Size = size17;
		this.label4.TabIndex = 12;
		this.label4.Text = "Conversation List Index:";
		this.textBox_conversationListIndex.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Point location12 = new System.Drawing.Point(125, 27);
		this.textBox_conversationListIndex.Location = location12;
		this.textBox_conversationListIndex.Name = "textBox_conversationListIndex";
		System.Drawing.Size size18 = new System.Drawing.Size(185, 20);
		this.textBox_conversationListIndex.Size = size18;
		this.textBox_conversationListIndex.TabIndex = 13;
		this.textBox_conversationListIndex.TextChanged += new System.EventHandler(change_conversationListIndex);
		this.toolStripSeparator1.Name = "toolStripSeparator1";
		System.Drawing.Size size19 = new System.Drawing.Size(237, 6);
		this.toolStripSeparator1.Size = size19;
		this.scanNewGenerationExperimentalToolStripMenuItem.Name = "scanNewGenerationExperimentalToolStripMenuItem";
		System.Drawing.Size size20 = new System.Drawing.Size(240, 22);
		this.scanNewGenerationExperimentalToolStripMenuItem.Size = size20;
		this.scanNewGenerationExperimentalToolStripMenuItem.Text = "Scan Sequel EL... (Experimental)";
		this.scanNewGenerationExperimentalToolStripMenuItem.Click += new System.EventHandler(click_scanSequel);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Size clientSize = new System.Drawing.Size(312, 453);
		base.ClientSize = clientSize;
		System.Windows.Forms.TextBox value = this.textBox_conversationListIndex;
		base.Controls.Add(value);
		System.Windows.Forms.Label value2 = this.label4;
		base.Controls.Add(value2);
		System.Windows.Forms.DataGridView value3 = this.dataGridView_item;
		base.Controls.Add(value3);
		System.Windows.Forms.TextBox value4 = this.textBox_offset;
		base.Controls.Add(value4);
		System.Windows.Forms.MenuStrip value5 = this.menuStrip_mainMenu;
		base.Controls.Add(value5);
		System.Windows.Forms.Button value6 = this.button2;
		base.Controls.Add(value6);
		System.Windows.Forms.ComboBox value7 = this.comboBox_lists;
		base.Controls.Add(value7);
		System.Windows.Forms.Label value8 = this.label3;
		base.Controls.Add(value8);
		System.Windows.Forms.Button value9 = this.button1;
		base.Controls.Add(value9);
		System.Windows.Forms.Label value10 = this.label2;
		base.Controls.Add(value10);
		System.Windows.Forms.TextBox value11 = this.textBox_listName;
		base.Controls.Add(value11);
		System.Windows.Forms.Label value12 = this.label1;
		base.Controls.Add(value12);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		System.Drawing.Size minimumSize = new System.Drawing.Size(320, 480);
		this.MinimumSize = minimumSize;
		base.Name = "ConfigWindow";
		base.ShowIcon = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
		this.Text = " Configuration Editor";
		this.menuStrip_mainMenu.ResumeLayout(false);
		this.menuStrip_mainMenu.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.dataGridView_item).EndInit();
		this.contextMenuStrip_row.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void click_load(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		string text = "\\configs";
		openFileDialog.InitialDirectory = Application.StartupPath + text;
		openFileDialog.Filter = "EL Configuration File (*.cfg)|*.cfg|All Files (*.*)|*.*";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			loadedConfFileName = openFileDialog.SafeFileName;
			StreamReader streamReader = new StreamReader(openFileDialog.FileName);
			comboBox_lists.Items.Clear();
			int num = Convert.ToInt32(streamReader.ReadLine());
			listNames = new string[num];
			listOffsets = new string[num];
			fieldNames = new string[num][];
			fieldTypes = new string[num][];
			try
			{
				conversationListIndex = Convert.ToInt32(streamReader.ReadLine());
			}
			catch (Exception)
			{
			}
			int num2 = conversationListIndex;
			textBox_conversationListIndex.Text = num2.ToString();
			int num3 = 0;
			if (0 < num)
			{
				while (true)
				{
					string text2 = streamReader.ReadLine();
					if (text2 == "")
					{
						continue;
					}
					string text3 = "]: ";
					string text4 = "[";
					comboBox_lists.Items.Add(string.Concat(string.Concat(text4 + num3, text3), text2));
					listNames[num3] = text2;
					listOffsets[num3] = streamReader.ReadLine();
					char[] separator = new char[1] { ';' };
					fieldNames[num3] = streamReader.ReadLine().Split(separator);
					char[] separator2 = new char[1] { ';' };
					fieldTypes[num3] = streamReader.ReadLine().Split(separator2);
					for (int i = 0; i < fieldTypes[num3].Length; i++)
					{
						if (fieldTypes[num3][i] == "int32")
						{
							fieldTypes[num3][i] = "int";
						}
						else if (fieldTypes[num3][i] == "uint32")
						{
							fieldTypes[num3][i] = "uint";
						}
					}
					num3++;
					if (num3 >= num)
					{
						break;
					}
				}
			}
			streamReader.Close();
		}
		GC.KeepAlive(this);
	}

	private void click_save(object sender, EventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		string text = "\\configs";
		saveFileDialog.InitialDirectory = Application.StartupPath + text;
		saveFileDialog.Filter = "EL Configuration File (*.cfg)|*.cfg|All Files (*.*)|*.*";
		if (saveFileDialog.ShowDialog() == DialogResult.OK)
		{
			string text2 = "";
			if (saveFileDialog.FileName != text2)
			{
				StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
				int num = listNames.Length;
				streamWriter.WriteLine(num);
				streamWriter.WriteLine(conversationListIndex);
				int num2 = 0;
				if (0 < num)
				{
					do
					{
						streamWriter.WriteLine();
						streamWriter.WriteLine(listNames[num2]);
						streamWriter.WriteLine(listOffsets[num2]);
						streamWriter.WriteLine(string.Join(";", fieldNames[num2]));
						streamWriter.WriteLine(string.Join(";", fieldTypes[num2]));
						num2++;
					}
					while (num2 < num);
				}
				streamWriter.Close();
			}
		}
		GC.KeepAlive(this);
	}

	private void change_list(object sender, EventArgs e)
	{
		if (comboBox_lists.SelectedIndex > -1)
		{
			string text = listNames[comboBox_lists.SelectedIndex];
			textBox_listName.Text = text;
			string text2 = listOffsets[comboBox_lists.SelectedIndex];
			textBox_offset.Text = text2;
			dataGridView_item.Rows.Clear();
			int num = 0;
			string[][] array = fieldNames;
			if (0 < (nint)array[comboBox_lists.SelectedIndex].LongLength)
			{
				string[][] array5;
				do
				{
					string[] array2 = new string[2];
					string[] array3 = fieldNames[comboBox_lists.SelectedIndex];
					array2[0] = array3[num];
					string[] array4 = fieldTypes[comboBox_lists.SelectedIndex];
					array2[1] = array4[num];
					DataGridViewRowCollection rows = dataGridView_item.Rows;
					object[] values = array2;
					rows.Add(values);
					int num2 = num;
					dataGridView_item.Rows[num].HeaderCell.Value = num2.ToString();
					num++;
					array5 = fieldNames;
				}
				while (num < (nint)array5[comboBox_lists.SelectedIndex].LongLength);
			}
		}
		GC.KeepAlive(this);
	}

	private void change_row(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			if (fieldNames != null && e.ColumnIndex == 0)
			{
				DataGridView dataGridView = dataGridView_item;
				ref string reference = ref fieldNames[comboBox_lists.SelectedIndex][e.RowIndex];
				reference = dataGridView[e.ColumnIndex, e.RowIndex].Value.ToString();
			}
			if (fieldTypes != null && e.ColumnIndex == 1)
			{
				DataGridView dataGridView2 = dataGridView_item;
				ref string reference2 = ref fieldTypes[comboBox_lists.SelectedIndex][e.RowIndex];
				reference2 = dataGridView2[e.ColumnIndex, e.RowIndex].Value.ToString();
			}
		}
		catch (Exception)
		{
		}
		uint num = 0u;
		try
		{
			try
			{
				MessageBox.Show("CHANGING ERROR!\nFailed changing value, this value seems to be invalid.");
			}
			catch (Exception)
			{
			}
			if (num == 0)
			{
			}
		}
		finally
		{
		}
		GC.KeepAlive(this);
	}

	private void add_row(object sender, EventArgs e)
	{
		if (comboBox_lists.SelectedIndex > -1)
		{
			string[] array = new string[(nint)fieldNames[comboBox_lists.SelectedIndex].LongLength + 1];
			DataGridView dataGridView = dataGridView_item;
			Array.Copy(fieldNames[comboBox_lists.SelectedIndex], 0, array, 0, dataGridView.CurrentCell.RowIndex);
			string text = "< NAME >";
			array[dataGridView_item.CurrentCell.RowIndex] = text;
			int length = (int)((nint)fieldNames[comboBox_lists.SelectedIndex].LongLength - dataGridView_item.CurrentCell.RowIndex);
			int destinationIndex = dataGridView_item.CurrentCell.RowIndex + 1;
			DataGridView dataGridView2 = dataGridView_item;
			Array.Copy(fieldNames[comboBox_lists.SelectedIndex], dataGridView2.CurrentCell.RowIndex, array, destinationIndex, length);
			fieldNames[comboBox_lists.SelectedIndex] = array;
			string[] array2 = new string[(nint)fieldTypes[comboBox_lists.SelectedIndex].LongLength + 1];
			DataGridView dataGridView3 = dataGridView_item;
			Array.Copy(fieldTypes[comboBox_lists.SelectedIndex], 0, array2, 0, dataGridView3.CurrentCell.RowIndex);
			string text2 = "< TYPE >";
			array2[dataGridView_item.CurrentCell.RowIndex] = text2;
			int length2 = (int)((nint)fieldTypes[comboBox_lists.SelectedIndex].LongLength - dataGridView_item.CurrentCell.RowIndex);
			int destinationIndex2 = dataGridView_item.CurrentCell.RowIndex + 1;
			DataGridView dataGridView4 = dataGridView_item;
			Array.Copy(fieldTypes[comboBox_lists.SelectedIndex], dataGridView4.CurrentCell.RowIndex, array2, destinationIndex2, length2);
			fieldTypes[comboBox_lists.SelectedIndex] = array2;
			change_list(null, null);
		}
	}

	private void delete_row(object sender, EventArgs e)
	{
		if (comboBox_lists.SelectedIndex > -1)
		{
			string[] array = new string[(nint)fieldNames[comboBox_lists.SelectedIndex].LongLength - 1];
			DataGridView dataGridView = dataGridView_item;
			Array.Copy(fieldNames[comboBox_lists.SelectedIndex], 0, array, 0, dataGridView.CurrentCell.RowIndex);
			int length = (int)((nint)fieldNames[comboBox_lists.SelectedIndex].LongLength - dataGridView_item.CurrentCell.RowIndex - 1);
			DataGridView dataGridView2 = dataGridView_item;
			int sourceIndex = dataGridView_item.CurrentCell.RowIndex + 1;
			Array.Copy(fieldNames[comboBox_lists.SelectedIndex], sourceIndex, array, dataGridView2.CurrentCell.RowIndex, length);
			fieldNames[comboBox_lists.SelectedIndex] = array;
			string[] array2 = new string[(nint)fieldTypes[comboBox_lists.SelectedIndex].LongLength - 1];
			DataGridView dataGridView3 = dataGridView_item;
			Array.Copy(fieldTypes[comboBox_lists.SelectedIndex], 0, array2, 0, dataGridView3.CurrentCell.RowIndex);
			int length2 = (int)((nint)fieldTypes[comboBox_lists.SelectedIndex].LongLength - dataGridView_item.CurrentCell.RowIndex - 1);
			DataGridView dataGridView4 = dataGridView_item;
			int sourceIndex2 = dataGridView_item.CurrentCell.RowIndex + 1;
			Array.Copy(fieldTypes[comboBox_lists.SelectedIndex], sourceIndex2, array2, dataGridView4.CurrentCell.RowIndex, length2);
			fieldTypes[comboBox_lists.SelectedIndex] = array2;
			change_list(null, null);
		}
	}

	private void click_addList(object sender, EventArgs e)
	{
		Array.Resize(ref listNames, (int)((nint)listNames.LongLength + 1));
		string[] array = listNames;
		array[(nint)array.LongLength - 1] = "< LIST >";
		Array.Resize(ref listOffsets, (int)((nint)listOffsets.LongLength + 1));
		string[] array2 = listOffsets;
		array2[(nint)array2.LongLength - 1] = "0";
		Array.Resize(ref fieldNames, (int)((nint)fieldNames.LongLength + 1));
		string[] array3 = new string[1] { "< NAME >" };
		string[][] array4 = fieldNames;
		array4[(nint)array4.LongLength - 1] = array3;
		Array.Resize(ref fieldTypes, (int)((nint)fieldTypes.LongLength + 1));
		string[] array5 = new string[1] { "< TYPE >" };
		string[][] array6 = fieldTypes;
		array6[(nint)array6.LongLength - 1] = array5;
		string[] array7 = listNames;
		int num = (int)((nint)array7.LongLength - 1);
		string text = array7[num];
		string text2 = "]: ";
		string text3 = "[";
		comboBox_lists.Items.Add(string.Concat(string.Concat(text3 + num, text2), text));
		int selectedIndex = comboBox_lists.Items.Count - 1;
		comboBox_lists.SelectedIndex = selectedIndex;
		GC.KeepAlive(this);
	}

	private void click_deleteList(object sender, EventArgs e)
	{
		if (comboBox_lists.SelectedIndex > -1)
		{
			int selectedIndex = comboBox_lists.SelectedIndex;
			string[] array = listOffsets;
			string[] destinationArray = new string[(nint)array.LongLength - 1];
			Array.Copy(array, 0, destinationArray, 0, selectedIndex);
			string[] array2 = listOffsets;
			int sourceIndex = selectedIndex + 1;
			Array.Copy(array2, sourceIndex, destinationArray, selectedIndex, (int)((nint)array2.LongLength - selectedIndex - 1));
			listOffsets = destinationArray;
			string[] array3 = listNames;
			string[] destinationArray2 = new string[(nint)array3.LongLength - 1];
			Array.Copy(array3, 0, destinationArray2, 0, selectedIndex);
			string[] array4 = listNames;
			Array.Copy(array4, sourceIndex, destinationArray2, selectedIndex, (int)((nint)array4.LongLength - selectedIndex - 1));
			listNames = destinationArray2;
			string[][] array5 = fieldNames;
			string[][] destinationArray3 = new string[(nint)array5.LongLength - 1][];
			Array.Copy(array5, 0, destinationArray3, 0, selectedIndex);
			string[][] array6 = fieldNames;
			Array.Copy(array6, sourceIndex, destinationArray3, selectedIndex, (int)((nint)array6.LongLength - selectedIndex - 1));
			fieldNames = destinationArray3;
			string[][] array7 = fieldTypes;
			string[][] destinationArray4 = new string[(nint)array7.LongLength - 1][];
			Array.Copy(array7, 0, destinationArray4, 0, selectedIndex);
			string[][] array8 = fieldTypes;
			Array.Copy(array8, sourceIndex, destinationArray4, selectedIndex, (int)((nint)array8.LongLength - selectedIndex - 1));
			fieldTypes = destinationArray4;
			dataGridView_item.Rows.Clear();
			comboBox_lists.Items.Clear();
			int num = 0;
			if (0 < (nint)listNames.LongLength)
			{
				do
				{
					string text = listNames[num];
					string text2 = "]: ";
					string text3 = "[";
					comboBox_lists.Items.Add(string.Concat(string.Concat(text3 + num, text2), text));
					num++;
				}
				while (num < (nint)listNames.LongLength);
			}
			selectedIndex--;
			if (selectedIndex < 0 && comboBox_lists.Items.Count > 0)
			{
				selectedIndex++;
			}
			comboBox_lists.SelectedIndex = selectedIndex;
		}
		GC.KeepAlive(this);
	}

	private void change_conversationListIndex(object sender, EventArgs e)
	{
		conversationListIndex = Convert.ToInt32(textBox_conversationListIndex.Text);
		GC.KeepAlive(this);
	}

	private void change_listName(object sender, EventArgs e)
	{
		if (comboBox_lists.SelectedIndex > -1)
		{
			string text = textBox_listName.Text;
			listNames[comboBox_lists.SelectedIndex] = text;
			TextBox textBox = textBox_listName;
			string text2 = "]: ";
			ComboBox comboBox = comboBox_lists;
			string text3 = "[";
			ComboBox comboBox2 = comboBox_lists;
			comboBox_lists.Items[comboBox2.SelectedIndex] = string.Concat(string.Concat(text3 + comboBox.SelectedIndex, text2), textBox.Text);
		}
		GC.KeepAlive(this);
	}

	private void change_listOffset(object sender, EventArgs e)
	{
		if (comboBox_lists.SelectedIndex > -1)
		{
			string text = textBox_offset.Text;
			listOffsets[comboBox_lists.SelectedIndex] = text;
		}
		GC.KeepAlive(this);
	}

	private int GetTypeSize(string type)
	{
		switch (type)
		{
		case "int":
			GC.KeepAlive(this);
			return 4;
		case "int64":
			GC.KeepAlive(this);
			return 8;
		case "float":
			GC.KeepAlive(this);
			return 4;
		case "double":
			GC.KeepAlive(this);
			return 8;
		default:
			if (type.Contains("byte:"))
			{
				int result = Convert.ToInt32(type.Split(':')[1]);
				GC.KeepAlive(this);
				return result;
			}
			if (type.Contains("wstring:"))
			{
				int result2 = Convert.ToInt32(type.Split(':')[1]);
				GC.KeepAlive(this);
				return result2;
			}
			if (type.Contains("string:"))
			{
				int result3 = Convert.ToInt32(type.Split(':')[1]);
				GC.KeepAlive(this);
				return result3;
			}
			GC.KeepAlive(this);
			return 0;
		case "int16":
		case "uint16":
			GC.KeepAlive(this);
			return 2;
		}
	}

	private int GetElTypeSize(int listIndex)
	{
		int num = 0;
		int num2 = 0;
		string[] array = fieldTypes[listIndex];
		if (0 < (nint)array.LongLength)
		{
			do
			{
				num = GetTypeSize(array[num2]) + num;
				num2++;
				array = fieldTypes[listIndex];
			}
			while (num2 < (nint)array.LongLength);
		}
		return num;
	}

	private ScanInfo[] LoadSequelScannerConfiguration(string file)
	{
		if (listNames != null && File.Exists(file))
		{
			StreamReader streamReader = new StreamReader(file);
			ScanInfo[] array = new ScanInfo[(nint)listNames.LongLength];
			int num = 0;
			if (0 < (nint)array.LongLength)
			{
				do
				{
					string text = streamReader.ReadLine();
					if (text == null)
					{
						break;
					}
					if (!text.StartsWith("#"))
					{
						ScanInfo scanInfo = new ScanInfo();
						scanInfo.EntrySizePrior = -1;
						scanInfo.EntrySizeEstimated = -1;
						if (num != conversationListIndex)
						{
							scanInfo.EntrySizePrior = GetElTypeSize(num);
						}
						if (text == "NULL")
						{
							scanInfo.FirstElementID = -1;
						}
						else
						{
							scanInfo.FirstElementID = Convert.ToInt32(text);
						}
						string text2 = streamReader.ReadLine();
						if (text2 == "NULL")
						{
							scanInfo.SecondElementID = -1;
						}
						else
						{
							scanInfo.SecondElementID = Convert.ToInt32(text2);
						}
						array[num] = scanInfo;
						num++;
					}
				}
				while (num < (nint)array.LongLength);
			}
			streamReader.Close();
			if (num < (nint)array.LongLength)
			{
				do
				{
					ScanInfo scanInfo2 = new ScanInfo();
					scanInfo2.EntrySizePrior = GetElTypeSize(num);
					scanInfo2.FirstElementID = -1;
					scanInfo2.SecondElementID = -1;
					array[num] = scanInfo2;
					num++;
				}
				while (num < (nint)array.LongLength);
			}
			return array;
		}
		return null;
	}

	private void SkipOffset(int version, int listIndex, BinaryReader br)
	{
		string text = listOffsets[listIndex];
		if (loadedConfFileName.EndsWith("_v7.cfg") && version > 8)
		{
			switch (listIndex)
			{
			case 0:
				text = "4";
				break;
			case 20:
			case 100:
				text = "AUTO";
				break;
			}
		}
		if (text != "" && text != "0")
		{
			if (text == "AUTO")
			{
				switch (listIndex)
				{
				case 20:
				{
					br.ReadBytes(4);
					int count2 = br.ReadInt32();
					br.ReadBytes(count2);
					br.ReadBytes(4);
					break;
				}
				case 100:
				{
					br.ReadBytes(4);
					int count = br.ReadInt32();
					br.ReadBytes(count);
					break;
				}
				}
			}
			else
			{
				br.ReadBytes(Convert.ToInt32(text));
			}
		}
		GC.KeepAlive(this);
	}

	private void SkipConversationList(int listIndex, BinaryReader br)
	{
		if (fieldTypes[listIndex][0].Contains("AUTO"))
		{
			string s = "facedata\\";
			byte[] bytes = Encoding.GetEncoding("GBK").GetBytes(s);
			_ = br.BaseStream.Position;
			while (true)
			{
				int num = 0;
				if (0 >= (nint)bytes.LongLength)
				{
					break;
				}
				while (true)
				{
					byte b = bytes[num];
					if (br.ReadByte() != b)
					{
						break;
					}
					num++;
					if (num >= (nint)bytes.LongLength)
					{
						goto end_IL_009f;
					}
				}
				continue;
				end_IL_009f:
				break;
			}
			Stream baseStream = br.BaseStream;
			long num2 = (nint)bytes.LongLength + 72;
			baseStream.Position -= num2;
		}
		else
		{
			char[] separator = new char[1] { ':' };
			Stream baseStream2 = br.BaseStream;
			int num3 = Convert.ToInt32(fieldTypes[listIndex][0].Split(separator)[0]);
			long num4 = Convert.ToInt32(listOffsets[listIndex]) + num3;
			baseStream2.Position += num4;
		}
		GC.KeepAlive(this);
	}

	private void click_scanSequel(object sender, EventArgs e)
	{
		string text = "\\configs\\sequel_scanner.txt";
		ScanInfo[] array = LoadSequelScannerConfiguration(Application.StartupPath + text);
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "EL (*.data)|*.data|All Files (*.*)|*.*";
		if (openFileDialog.ShowDialog() == DialogResult.OK && File.Exists(openFileDialog.FileName))
		{
			StreamReader streamReader = new StreamReader(openFileDialog.FileName);
			BinaryReader binaryReader = new BinaryReader(streamReader.BaseStream);
			short num = binaryReader.ReadInt16();
			binaryReader.ReadInt16();
			string text2 = "";
			string text3 = "\r\n";
			text2 = string.Concat(text2, string.Concat("Configuration File: " + loadedConfFileName, text3));
			short num2 = num;
			text3 = "\r\n\r\n";
			string text4 = "Element File Version: ";
			text2 = string.Concat(text2, string.Concat(text4 + num2, text3));
			int num3 = 0;
			if (0 < (nint)listNames.LongLength)
			{
				int num4 = 1;
				do
				{
					SkipOffset(num, num3, binaryReader);
					string text5;
					if (num3 == conversationListIndex)
					{
						SkipConversationList(num3, binaryReader);
						int num5 = num3;
						text5 = ": SKIPPED (Conversation List)\r\n";
						text2 = string.Concat(text2, num5.ToString("D3") + text5);
						num3++;
						num4++;
					}
					int num6 = num3;
					text5 = ":";
					text2 = string.Concat(text2, num6.ToString("D3") + text5);
					array[num3].ElementCount = binaryReader.ReadInt32();
					long position = binaryReader.BaseStream.Position;
					ScanInfo scanInfo = array[num3];
					if (scanInfo.ElementCount > 0)
					{
						if (scanInfo.FirstElementID > -1)
						{
							if (scanInfo.SecondElementID > -1)
							{
								binaryReader.ReadBytes(scanInfo.EntrySizePrior);
								ScanInfo scanInfo2 = array[num3];
								scanInfo2.EntrySizeEstimated = scanInfo2.EntrySizePrior;
								ScanInfo scanInfo3 = array[num3];
								int secondElementID = scanInfo3.SecondElementID;
								if (binaryReader.ReadInt32() != secondElementID)
								{
									do
									{
										scanInfo3.EntrySizeEstimated++;
										binaryReader.BaseStream.Position -= 3L;
										scanInfo3 = array[num3];
										secondElementID = scanInfo3.SecondElementID;
									}
									while (binaryReader.ReadInt32() != secondElementID);
								}
								ScanInfo scanInfo4 = array[num3];
								long position2 = scanInfo4.EntrySizeEstimated * scanInfo4.ElementCount + position;
								binaryReader.BaseStream.Position = position2;
								scanInfo4 = array[num3];
								secondElementID = scanInfo4.EntrySizePrior;
								int entrySizeEstimated = scanInfo4.EntrySizeEstimated;
								if (secondElementID != entrySizeEstimated)
								{
									int num7 = entrySizeEstimated - secondElementID;
									int num8 = entrySizeEstimated;
									int num9 = secondElementID;
									string text6 = ")";
									string text7 = ", +";
									string text8 = " -> ";
									string text9 = " CHANGED: Entry Size Increased (";
									text2 = string.Concat(text2, string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text9 + num9, text8), num8.ToString()), text7), num7.ToString()), text6));
								}
								else
								{
									text2 += " -";
								}
							}
							else if (num3 < (nint)array.LongLength - 1)
							{
								if (array[num4].FirstElementID <= -1)
								{
									text2 += " ABORT (Can't deep scan through multiple unknown lists)\r\n";
									break;
								}
								if (!(listOffsets[num4] == "AUTO") && ((num4 != 20 && num4 != 100) || num <= 8 || !loadedConfFileName.EndsWith("_v7.cfg")))
								{
									Stream baseStream = binaryReader.BaseStream;
									ScanInfo scanInfo5 = array[num3];
									long num10 = scanInfo5.EntrySizePrior * scanInfo5.ElementCount;
									baseStream.Position += num10;
									int firstElementID = array[num4].FirstElementID;
									if (binaryReader.ReadInt32() != firstElementID)
									{
										do
										{
											binaryReader.BaseStream.Position -= 3L;
											firstElementID = array[num4].FirstElementID;
										}
										while (binaryReader.ReadInt32() != firstElementID);
									}
									Stream baseStream2 = binaryReader.BaseStream;
									long num11 = Convert.ToInt32(listOffsets[num4]) + 8;
									baseStream2.Position -= num11;
									long num12 = binaryReader.BaseStream.Position - position;
									ScanInfo scanInfo6 = array[num3];
									scanInfo6.EntrySizeEstimated = (int)(num12 / scanInfo6.ElementCount);
									scanInfo6 = array[num3];
									int entrySizePrior = scanInfo6.EntrySizePrior;
									int entrySizeEstimated2 = scanInfo6.EntrySizeEstimated;
									if (entrySizePrior != entrySizeEstimated2)
									{
										int num13 = entrySizeEstimated2 - entrySizePrior;
										int num14 = entrySizeEstimated2;
										int num15 = entrySizePrior;
										string text10 = ")";
										string text11 = ", +";
										string text12 = " -> ";
										string text13 = " CHANGED: Entry Size Increased (";
										text2 = string.Concat(text2, string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(text13 + num15, text12), num14.ToString()), text11), num13.ToString()), text10));
									}
									else
									{
										text2 += " -";
									}
								}
								else
								{
									int num16 = num3;
									string caption = listNames[num3];
									string text14 = "\r\n\r\nDeep scan through Offset:AUTO in next list not possible.\r\nTry to use EntrySize from configuration file?\r\n*Application may crash when EntrySize has been increased!";
									if (MessageBox.Show(string.Concat("List Index: " + num16, text14), caption, MessageBoxButtons.YesNo) != DialogResult.Yes)
									{
										text2 += " ABORT (Can't deep scan through OFFSET:AUTO)\r\n";
										break;
									}
									ScanInfo scanInfo7 = array[num3];
									scanInfo7.EntrySizeEstimated = scanInfo7.EntrySizePrior;
									ScanInfo scanInfo8 = array[num3];
									long position3 = scanInfo8.EntrySizeEstimated * scanInfo8.ElementCount + position;
									binaryReader.BaseStream.Position = position3;
									string text15 = ")";
									text2 = string.Concat(text2, string.Concat(" INHERITED: Using Entry Size from Configuration File (" + array[num3].EntrySizeEstimated, text15));
								}
							}
							else
							{
								Stream baseStream3 = binaryReader.BaseStream;
								ScanInfo scanInfo9 = array[num3];
								long num17 = scanInfo9.EntrySizePrior * scanInfo9.ElementCount;
								baseStream3.Position += num17;
								if (binaryReader.BaseStream.Length != binaryReader.BaseStream.Position)
								{
									text2 += " ABORT (Can't deep scan through next [non-existing] list)\r\n";
									break;
								}
								ScanInfo scanInfo10 = array[num3];
								scanInfo10.EntrySizeEstimated = scanInfo10.EntrySizePrior;
								string text16 = ")";
								text2 = string.Concat(text2, string.Concat(" INHERITED: Using Entry Size from Configuration File (" + array[num3].EntrySizeEstimated, text16));
							}
						}
						else
						{
							if (num3 < (nint)array.LongLength - 1)
							{
								text2 = ((array[num3 + 1].FirstElementID <= -1) ? (text2 + " ABORT (Can't deep scan through multiple unknown lists)\r\n") : (text2 + " ABORT (mot implemented yet)\r\n"));
								break;
							}
							Stream baseStream4 = binaryReader.BaseStream;
							ScanInfo scanInfo11 = array[num3];
							long num18 = scanInfo11.EntrySizePrior * scanInfo11.ElementCount;
							baseStream4.Position += num18;
							if (binaryReader.BaseStream.Length != binaryReader.BaseStream.Position)
							{
								text2 += " ABORT (Can't deep scan through next [non-existing] list)\r\n";
								break;
							}
							ScanInfo scanInfo12 = array[num3];
							scanInfo12.EntrySizeEstimated = scanInfo12.EntrySizePrior;
							string text17 = ")";
							text2 = string.Concat(text2, string.Concat(" INHERITED: Using Entry Size from Configuration File (" + array[num3].EntrySizeEstimated, text17));
						}
					}
					else
					{
						text2 += " SKIPPED (Empty List)";
					}
					text2 += "\r\n";
					num3++;
					num4++;
				}
				while (num3 < (nint)listNames.LongLength);
			}
			long num19 = binaryReader.BaseStream.Length - binaryReader.BaseStream.Position;
			string text18 = "\r\nBYTES LEFT: ";
			text2 = string.Concat(text2, text18 + num19);
			binaryReader.Close();
			streamReader.Close();
			new DebugWindow("Scan Results", text2);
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
