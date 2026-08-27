using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RAE;
using RSGlobal;

public class DropEditor : Form
{
	private ItemsWindow ItemsWindow1;

	private float[] coefficients;

	private eListCollection eLC;

	private CommonStorage CStorage;

	private bool dontchange;

	private bool IsScroller;

	private TrackBar ScrollingProbability;

	private Button cmdok;

	private Button cmdcancel;

	private Button cmdSort;

	private Label label5;

	private NumericUpDown DropCycles;

	private CheckBox chkAutoSort;

	private ToolTip toolTip;

	private ITEMPOS ItemPos;

	private DataGridViewTextBoxColumn clmID;

	private DataGridViewImageColumn clmIcon;

	private DataGridViewTextBoxColumn clmItemName;

	private DataGridViewTextBoxColumn clmProb;

	private DataGridViewImageColumn clmProbGraphical;

	private DataGridViewCheckBoxColumn clmFixProb;

	private Button cmdSetEqualsProbs;

	private SettingsClass Settings;

	private List<PROB_VALUES> items = new List<PROB_VALUES>(32);

	private DataGridView dgwDropList;

	private NumericUpDown CurrentProbability;

	private TrackBar CurrentProbabilityScroll;

	private NumericUpDown CurrentID;

	private Button cmdAdd;

	private NumericUpDown probability3;

	private TrackBar probability3scroll;

	private Label label4;

	private CheckBox Fix3;

	private NumericUpDown probability2;

	private TrackBar probability2scroll;

	private Label label3;

	private CheckBox Fix2;

	private NumericUpDown probability1;

	private TrackBar probability1scroll;

	private Label label2;

	private CheckBox Fix1;

	private NumericUpDown probability0;

	private TrackBar probability0scroll;

	private Label label1;

	private CheckBox Fix0;

	private Label CommonProbability;

	private Button cmdDel;

	private NumericUpDown newitemid;

	private IContainer components;

	public DropEditor(ITEMPOS _ItemPos, eListCollection ref_eLC, ItemsWindow ItemsWindow1, CommonStorage ref_CStorage)
	{
		try
		{
			InitializeComponent();
			global::RSGlobal.RSGlobal.SetDoubleBuffered(dgwDropList, value: true);
			CStorage = ref_CStorage;
			ToolTip toolTip = this.toolTip;
			TextStorage.TEXTS.SetFormLanguage(this, toolTip);
			if (_ItemPos == null)
			{
				return;
			}
			SettingsClass settingsClass = (Settings = CommonStorage.Profile);
			string settingName = "AutoSort";
			string section = "DropEditor";
			if (settingsClass.GetSetting(section, settingName, "") == "True")
			{
				chkAutoSort.Checked = true;
			}
			IsScroller = false;
			ItemPos = _ItemPos;
			eLC = ref_eLC;
			this.ItemsWindow1 = ItemsWindow1;
			dontchange = true;
			int l = _ItemPos.l;
			eList eList2 = ref_eLC.Lists[l];
			ITEMPOS itemPos = ItemPos;
			int e = itemPos.e;
			int l2 = itemPos.l;
			float num = eLC.GetValueF(l2, e, eList2.get_fields("probability_drop_num0")) * 100f;
			probability0.Text = num.ToString();
			int l3 = ItemPos.l;
			eList eList3 = eLC.Lists[l3];
			ITEMPOS itemPos2 = ItemPos;
			int e2 = itemPos2.e;
			int l4 = itemPos2.l;
			float num2 = eLC.GetValueF(l4, e2, eList3.get_fields("probability_drop_num1")) * 100f;
			probability1.Text = num2.ToString();
			int l5 = ItemPos.l;
			eList eList4 = eLC.Lists[l5];
			ITEMPOS itemPos3 = ItemPos;
			int e3 = itemPos3.e;
			int l6 = itemPos3.l;
			float num3 = eLC.GetValueF(l6, e3, eList4.get_fields("probability_drop_num2")) * 100f;
			probability2.Text = num3.ToString();
			int l7 = ItemPos.l;
			eList eList5 = eLC.Lists[l7];
			ITEMPOS itemPos4 = ItemPos;
			int e4 = itemPos4.e;
			int l8 = itemPos4.l;
			float num4 = eLC.GetValueF(l8, e4, eList5.get_fields("probability_drop_num3")) * 100f;
			probability3.Text = num4.ToString();
			decimal num5 = 100000m;
			decimal value = probability0.Value * num5;
			probability0scroll.Value = Convert.ToInt32(value);
			decimal num6 = 100000m;
			decimal value2 = probability1.Value * num6;
			probability1scroll.Value = Convert.ToInt32(value2);
			decimal num7 = 100000m;
			decimal value3 = probability2.Value * num7;
			probability2scroll.Value = Convert.ToInt32(value3);
			decimal num8 = 100000m;
			decimal value4 = probability3.Value * num8;
			probability3scroll.Value = Convert.ToInt32(value4);
			int l9 = ItemPos.l;
			eList eList6 = eLC.Lists[l9];
			ITEMPOS itemPos5 = ItemPos;
			int e5 = itemPos5.e;
			int l10 = itemPos5.l;
			int valueI = eLC.GetValueI(l10, e5, eList6.get_fields("drop_times"));
			DropCycles.Text = valueI.ToString();
			int num9 = 1;
			do
			{
				ITEMPOS itemPos6 = ItemPos;
				int e6 = itemPos6.e;
				int l11 = itemPos6.l;
				int valueI2 = eLC.GetValueI(l11, e6, $"drop_matters_{num9}_id");
				if (valueI2 != 0)
				{
					ITEMPOS itemPos7 = ItemPos;
					int e7 = itemPos7.e;
					int l12 = itemPos7.l;
					float valueF = eLC.GetValueF(l12, e7, $"drop_matters_{num9}_probability");
					items.Add(new PROB_VALUES(valueI2, valueF));
				}
				num9++;
			}
			while (num9 <= 32);
			SetRows();
			dontchange = false;
		}
		catch
		{
			base.Dispose(true);
			throw;
		}
	}

	private void method_0()
	{
		DisposeButtonImage(cmdAdd);
		DisposeButtonImage(cmdDel);
		DisposeButtonImage(cmdok);
		DisposeButtonImage(cmdcancel);
		DisposeButtonImage(cmdSort);
		components?.Dispose();
		GC.KeepAlive(this);
	}

	private static void DisposeButtonImage(Button button)
	{
		Image image = button?.Image;
		if (image == null)
		{
			return;
		}

		button.Image = null;
		image.Dispose();
	}

	private enum DropButtonGlyph
	{
		Add,
		Delete,
		Confirm,
		Cancel,
		Sort
	}

	private static Image CreateButtonGlyph(DropButtonGlyph glyph)
	{
		Bitmap bitmap = new Bitmap(18, 18, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
			Color color = glyph switch
			{
				DropButtonGlyph.Add => Color.FromArgb(39, 174, 96),
				DropButtonGlyph.Delete => Color.FromArgb(220, 53, 69),
				DropButtonGlyph.Confirm => Color.FromArgb(39, 174, 96),
				DropButtonGlyph.Cancel => Color.FromArgb(220, 53, 69),
				_ => Color.FromArgb(52, 133, 255)
			};

			using (Pen pen = new Pen(color, 2.2f))
			{
				pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
				pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
				switch (glyph)
				{
					case DropButtonGlyph.Add:
						graphics.DrawEllipse(pen, 1.5f, 1.5f, 14f, 14f);
						graphics.DrawLine(pen, 5f, 8.5f, 13f, 8.5f);
						graphics.DrawLine(pen, 9f, 4.5f, 9f, 12.5f);
						break;
					case DropButtonGlyph.Delete:
						graphics.DrawEllipse(pen, 1.5f, 1.5f, 14f, 14f);
						graphics.DrawLine(pen, 5f, 8.5f, 13f, 8.5f);
						break;
					case DropButtonGlyph.Confirm:
						graphics.DrawLines(pen, new[] { new PointF(2.5f, 9f), new PointF(7f, 13f), new PointF(15f, 4f) });
						break;
					case DropButtonGlyph.Cancel:
						graphics.DrawLine(pen, 3f, 3f, 15f, 15f);
						graphics.DrawLine(pen, 15f, 3f, 3f, 15f);
						break;
					case DropButtonGlyph.Sort:
						graphics.DrawLine(pen, 5f, 3f, 5f, 14f);
						graphics.DrawLines(pen, new[] { new PointF(2f, 6f), new PointF(5f, 3f), new PointF(8f, 6f) });
						graphics.DrawLine(pen, 13f, 3f, 13f, 14f);
						graphics.DrawLines(pen, new[] { new PointF(10f, 11f), new PointF(13f, 14f), new PointF(16f, 11f) });
						break;
				}
			}
		}

		return bitmap;
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		this.dgwDropList = new System.Windows.Forms.DataGridView();
		this.clmID = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmIcon = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmProb = new System.Windows.Forms.DataGridViewTextBoxColumn();
		this.clmProbGraphical = new System.Windows.Forms.DataGridViewImageColumn();
		this.clmFixProb = new System.Windows.Forms.DataGridViewCheckBoxColumn();
		this.CurrentProbability = new System.Windows.Forms.NumericUpDown();
		this.CurrentProbabilityScroll = new System.Windows.Forms.TrackBar();
		this.CurrentID = new System.Windows.Forms.NumericUpDown();
		this.cmdAdd = new System.Windows.Forms.Button();
		this.probability3 = new System.Windows.Forms.NumericUpDown();
		this.probability3scroll = new System.Windows.Forms.TrackBar();
		this.label4 = new System.Windows.Forms.Label();
		this.Fix3 = new System.Windows.Forms.CheckBox();
		this.probability2 = new System.Windows.Forms.NumericUpDown();
		this.probability2scroll = new System.Windows.Forms.TrackBar();
		this.label3 = new System.Windows.Forms.Label();
		this.Fix2 = new System.Windows.Forms.CheckBox();
		this.probability1 = new System.Windows.Forms.NumericUpDown();
		this.probability1scroll = new System.Windows.Forms.TrackBar();
		this.label2 = new System.Windows.Forms.Label();
		this.Fix1 = new System.Windows.Forms.CheckBox();
		this.probability0 = new System.Windows.Forms.NumericUpDown();
		this.probability0scroll = new System.Windows.Forms.TrackBar();
		this.label1 = new System.Windows.Forms.Label();
		this.Fix0 = new System.Windows.Forms.CheckBox();
		this.CommonProbability = new System.Windows.Forms.Label();
		this.cmdDel = new System.Windows.Forms.Button();
		this.newitemid = new System.Windows.Forms.NumericUpDown();
		this.cmdok = new System.Windows.Forms.Button();
		this.cmdcancel = new System.Windows.Forms.Button();
		this.cmdSort = new System.Windows.Forms.Button();
		this.label5 = new System.Windows.Forms.Label();
		this.DropCycles = new System.Windows.Forms.NumericUpDown();
		this.chkAutoSort = new System.Windows.Forms.CheckBox();
		this.toolTip = new System.Windows.Forms.ToolTip(this.components);
		this.cmdSetEqualsProbs = new System.Windows.Forms.Button();
		((System.ComponentModel.ISupportInitialize)this.dgwDropList).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbability).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbabilityScroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentID).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability3scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability2scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability1scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability0).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.probability0scroll).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.newitemid).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.DropCycles).BeginInit();
		base.SuspendLayout();
		this.dgwDropList.AllowUserToAddRows = false;
		this.dgwDropList.AllowUserToDeleteRows = false;
		this.dgwDropList.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backgroundColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.dgwDropList.BackgroundColor = backgroundColor;
		this.dgwDropList.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.dgwDropList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
		this.dgwDropList.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
		this.dgwDropList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		this.dgwDropList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridViewColumn[] dataGridViewColumns = new System.Windows.Forms.DataGridViewColumn[6] { this.clmID, this.clmIcon, this.clmItemName, this.clmProb, this.clmProbGraphical, this.clmFixProb };
		this.dgwDropList.Columns.AddRange(dataGridViewColumns);
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color backColor = System.Drawing.Color.FromArgb(32, 32, 32);
		dataGridViewCellStyle.BackColor = backColor;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white = System.Drawing.Color.White;
		dataGridViewCellStyle.ForeColor = white;
		System.Drawing.Color highlight = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionBackColor = highlight;
		System.Drawing.Color white2 = System.Drawing.Color.White;
		dataGridViewCellStyle.SelectionForeColor = white2;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDropList.DefaultCellStyle = dataGridViewCellStyle;
		System.Drawing.Color silver = System.Drawing.Color.Silver;
		this.dgwDropList.GridColor = silver;
		System.Drawing.Point location = new System.Drawing.Point(5, 144);
		this.dgwDropList.Location = location;
		this.dgwDropList.MultiSelect = false;
		this.dgwDropList.Name = "dgwDropList";
		this.dgwDropList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		System.Drawing.Color control = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle2.BackColor = control;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color windowText = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle2.ForeColor = windowText;
		System.Drawing.Color highlight2 = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionBackColor = highlight2;
		System.Drawing.Color highlightText = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.SelectionForeColor = highlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDropList.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
		this.dgwDropList.RowHeadersVisible = false;
		this.dgwDropList.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Arial Unicode MS", 9f);
		this.dgwDropList.RowsDefaultCellStyle = dataGridViewCellStyle3;
		string familyName = "Arial Unicode MS";
		this.dgwDropList.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font(familyName, 12f);
		this.dgwDropList.RowTemplate.Height = 32;
		this.dgwDropList.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.dgwDropList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dgwDropList.ShowCellToolTips = false;
		System.Drawing.Size size = new System.Drawing.Size(767, 465);
		this.dgwDropList.Size = size;
		this.dgwDropList.TabIndex = 25;
		this.dgwDropList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDropList_CellClick);
		this.dgwDropList.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDropList_CellDoubleClick);
		this.dgwDropList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(dgwDropList_CellValueChanged);
		this.dgwDropList.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(dgwDropList_ColumnHeaderMouseClick);
		this.dgwDropList.ColumnWidthChanged += new System.Windows.Forms.DataGridViewColumnEventHandler(dgwDropList_ColumnWidthChanged);
		this.dgwDropList.SelectionChanged += new System.EventHandler(dgwDropList_SelectionChanged);
		this.dgwDropList.SortCompare += new System.Windows.Forms.DataGridViewSortCompareEventHandler(dgwDropList_SortCompare);
		this.dgwDropList.Sorted += new System.EventHandler(dgwDropList_Sorted);
		this.clmID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		System.Drawing.Color foreColor = System.Drawing.Color.FromArgb(210, 210, 210);
		dataGridViewCellStyle4.ForeColor = foreColor;
		this.clmID.DefaultCellStyle = dataGridViewCellStyle4;
		this.clmID.HeaderText = "ID";
		this.clmID.Name = "clmID";
		this.clmID.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clmID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmID.Width = 60;
		this.clmIcon.HeaderText = "";
		this.clmIcon.MinimumWidth = 32;
		this.clmIcon.Name = "clmIcon";
		this.clmIcon.ReadOnly = true;
		this.clmIcon.Resizable = System.Windows.Forms.DataGridViewTriState.False;
		this.clmIcon.Width = 32;
		this.clmItemName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		this.clmItemName.HeaderText = "Item name";
		this.clmItemName.Name = "clmItemName";
		this.clmItemName.ReadOnly = true;
		this.clmItemName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
		this.clmItemName.Width = 300;
		this.clmProb.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
		this.clmProb.DefaultCellStyle = dataGridViewCellStyle5;
		this.clmProb.FillWeight = 90f;
		this.clmProb.HeaderText = "Probability";
		this.clmProb.Name = "clmProb";
		this.clmProb.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmProb.Width = 90;
		this.clmProbGraphical.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
		this.clmProbGraphical.HeaderText = "";
		this.clmProbGraphical.Name = "clmProbGraphical";
		this.clmProbGraphical.ReadOnly = true;
		this.clmProbGraphical.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
		this.clmFixProb.HeaderText = "Fix";
		this.clmFixProb.Name = "clmFixProb";
		this.clmFixProb.ReadOnly = true;
		this.CurrentProbability.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.CurrentProbability.DecimalPlaces = 4;
		System.Drawing.Point location2 = new System.Drawing.Point(80, 616);
		this.CurrentProbability.Location = location2;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentProbability.Margin = margin;
		this.CurrentProbability.Name = "CurrentProbability";
		System.Drawing.Size size2 = new System.Drawing.Size(89, 22);
		this.CurrentProbability.Size = size2;
		this.CurrentProbability.TabIndex = 42;
		this.CurrentProbability.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CurrentProbability.ValueChanged += new System.EventHandler(CurrentProbability_ValueChanged);
		this.CurrentProbabilityScroll.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.CurrentProbabilityScroll.LargeChange = 50;
		System.Drawing.Point location3 = new System.Drawing.Point(175, 616);
		this.CurrentProbabilityScroll.Location = location3;
		System.Windows.Forms.Padding margin2 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentProbabilityScroll.Margin = margin2;
		this.CurrentProbabilityScroll.Maximum = 1000;
		this.CurrentProbabilityScroll.Name = "CurrentProbabilityScroll";
		System.Drawing.Size size3 = new System.Drawing.Size(530, 45);
		this.CurrentProbabilityScroll.Size = size3;
		this.CurrentProbabilityScroll.SmallChange = 10;
		this.CurrentProbabilityScroll.TabIndex = 41;
		this.CurrentProbabilityScroll.TickFrequency = 10;
		this.CurrentProbabilityScroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.CurrentProbabilityScroll.Scroll += new System.EventHandler(CurrentProbabilityScroll_Scroll);
		this.CurrentProbabilityScroll.MouseDown += new System.Windows.Forms.MouseEventHandler(CurrentProbabilityScroll_MouseDown);
		this.CurrentProbabilityScroll.MouseUp += new System.Windows.Forms.MouseEventHandler(CurrentProbabilityScroll_MouseUp);
		this.CurrentID.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Drawing.Color backColor2 = System.Drawing.Color.FromArgb(225, 255, 225);
		this.CurrentID.BackColor = backColor2;
		decimal increment = new decimal(new int[4]);
		this.CurrentID.Increment = increment;
		System.Drawing.Point location4 = new System.Drawing.Point(5, 616);
		this.CurrentID.Location = location4;
		System.Windows.Forms.Padding margin3 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.CurrentID.Margin = margin3;
		decimal maximum = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.CurrentID.Maximum = maximum;
		this.CurrentID.Name = "CurrentID";
		System.Drawing.Size size4 = new System.Drawing.Size(69, 22);
		this.CurrentID.Size = size4;
		this.CurrentID.TabIndex = 44;
		this.CurrentID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CurrentID.ValueChanged += new System.EventHandler(CurrentID_ValueChanged);
		this.CurrentID.DoubleClick += new System.EventHandler(CurrentID_DoubleClick);
		this.cmdAdd.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdAdd.Image = CreateButtonGlyph(DropButtonGlyph.Add);
		this.cmdAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location5 = new System.Drawing.Point(358, 111);
		this.cmdAdd.Location = location5;
		this.cmdAdd.Name = "cmdAdd";
		System.Drawing.Size size5 = new System.Drawing.Size(131, 27);
		this.cmdAdd.Size = size5;
		this.cmdAdd.TabIndex = 64;
		this.cmdAdd.Text = "Add";
		this.cmdAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdAdd.UseVisualStyleBackColor = true;
		this.cmdAdd.Click += new System.EventHandler(cmdAdd_Click);
		this.probability3.DecimalPlaces = 4;
		System.Drawing.Point location6 = new System.Drawing.Point(185, 85);
		this.probability3.Location = location6;
		System.Windows.Forms.Padding margin4 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability3.Margin = margin4;
		this.probability3.Name = "probability3";
		System.Drawing.Size size6 = new System.Drawing.Size(77, 22);
		this.probability3.Size = size6;
		this.probability3.TabIndex = 61;
		this.probability3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability3.ValueChanged += new System.EventHandler(probability_ValueChanged);
		this.probability3.Leave += new System.EventHandler(probability_Leave);
		this.probability3scroll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.probability3scroll.LargeChange = 1000000;
		System.Drawing.Point location7 = new System.Drawing.Point(259, 86);
		this.probability3scroll.Location = location7;
		System.Windows.Forms.Padding margin5 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability3scroll.Margin = margin5;
		this.probability3scroll.Maximum = 10000000;
		this.probability3scroll.Name = "probability3scroll";
		System.Drawing.Size size7 = new System.Drawing.Size(384, 45);
		this.probability3scroll.Size = size7;
		this.probability3scroll.TabIndex = 60;
		this.probability3scroll.TickFrequency = 1000000;
		this.probability3scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability3scroll.Scroll += new System.EventHandler(probabilityscroll_Scroll);
		this.label4.AutoSize = true;
		System.Drawing.Point location8 = new System.Drawing.Point(13, 86);
		this.label4.Location = location8;
		this.label4.Name = "label4";
		System.Drawing.Size size8 = new System.Drawing.Size(157, 13);
		this.label4.Size = size8;
		this.label4.TabIndex = 59;
		this.label4.Text = "Probability of 3 items:";
		this.Fix3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Fix3.AutoSize = true;
		System.Drawing.Point location9 = new System.Drawing.Point(653, 88);
		this.Fix3.Location = location9;
		System.Windows.Forms.Padding margin6 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix3.Margin = margin6;
		this.Fix3.Name = "Fix3";
		System.Drawing.Size size9 = new System.Drawing.Size(109, 17);
		this.Fix3.Size = size9;
		this.Fix3.TabIndex = 58;
		this.Fix3.Text = "Fix";
		this.Fix3.UseVisualStyleBackColor = true;
		this.probability2.DecimalPlaces = 4;
		System.Drawing.Point location10 = new System.Drawing.Point(185, 61);
		this.probability2.Location = location10;
		System.Windows.Forms.Padding margin7 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability2.Margin = margin7;
		this.probability2.Name = "probability2";
		System.Drawing.Size size10 = new System.Drawing.Size(77, 22);
		this.probability2.Size = size10;
		this.probability2.TabIndex = 57;
		this.probability2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability2.ValueChanged += new System.EventHandler(probability_ValueChanged);
		this.probability2.Leave += new System.EventHandler(probability_Leave);
		this.probability2scroll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.probability2scroll.LargeChange = 1000000;
		System.Drawing.Point location11 = new System.Drawing.Point(259, 62);
		this.probability2scroll.Location = location11;
		System.Windows.Forms.Padding margin8 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability2scroll.Margin = margin8;
		this.probability2scroll.Maximum = 10000000;
		this.probability2scroll.Name = "probability2scroll";
		System.Drawing.Size size11 = new System.Drawing.Size(384, 45);
		this.probability2scroll.Size = size11;
		this.probability2scroll.TabIndex = 56;
		this.probability2scroll.TickFrequency = 1000000;
		this.probability2scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability2scroll.Scroll += new System.EventHandler(probabilityscroll_Scroll);
		this.label3.AutoSize = true;
		System.Drawing.Point location12 = new System.Drawing.Point(13, 62);
		this.label3.Location = location12;
		this.label3.Name = "label3";
		System.Drawing.Size size12 = new System.Drawing.Size(157, 13);
		this.label3.Size = size12;
		this.label3.TabIndex = 55;
		this.label3.Text = "Probability of 2 items:";
		this.Fix2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Fix2.AutoSize = true;
		System.Drawing.Point location13 = new System.Drawing.Point(653, 64);
		this.Fix2.Location = location13;
		System.Windows.Forms.Padding margin9 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix2.Margin = margin9;
		this.Fix2.Name = "Fix2";
		System.Drawing.Size size13 = new System.Drawing.Size(109, 17);
		this.Fix2.Size = size13;
		this.Fix2.TabIndex = 54;
		this.Fix2.Text = "Fix";
		this.Fix2.UseVisualStyleBackColor = true;
		this.probability1.DecimalPlaces = 4;
		System.Drawing.Point location14 = new System.Drawing.Point(185, 37);
		this.probability1.Location = location14;
		System.Windows.Forms.Padding margin10 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability1.Margin = margin10;
		this.probability1.Name = "probability1";
		System.Drawing.Size size14 = new System.Drawing.Size(77, 22);
		this.probability1.Size = size14;
		this.probability1.TabIndex = 53;
		this.probability1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability1.ValueChanged += new System.EventHandler(probability_ValueChanged);
		this.probability1.Leave += new System.EventHandler(probability_Leave);
		this.probability1scroll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.probability1scroll.LargeChange = 1000000;
		System.Drawing.Point location15 = new System.Drawing.Point(259, 38);
		this.probability1scroll.Location = location15;
		System.Windows.Forms.Padding margin11 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability1scroll.Margin = margin11;
		this.probability1scroll.Maximum = 10000000;
		this.probability1scroll.Name = "probability1scroll";
		System.Drawing.Size size15 = new System.Drawing.Size(384, 45);
		this.probability1scroll.Size = size15;
		this.probability1scroll.TabIndex = 52;
		this.probability1scroll.TickFrequency = 1000000;
		this.probability1scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability1scroll.Scroll += new System.EventHandler(probabilityscroll_Scroll);
		this.label2.AutoSize = true;
		System.Drawing.Point location16 = new System.Drawing.Point(13, 38);
		this.label2.Location = location16;
		this.label2.Name = "label2";
		System.Drawing.Size size16 = new System.Drawing.Size(150, 13);
		this.label2.Size = size16;
		this.label2.TabIndex = 51;
		this.label2.Text = "Probability of 1 item:";
		this.Fix1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Fix1.AutoSize = true;
		System.Drawing.Point location17 = new System.Drawing.Point(653, 40);
		this.Fix1.Location = location17;
		System.Windows.Forms.Padding margin12 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix1.Margin = margin12;
		this.Fix1.Name = "Fix1";
		System.Drawing.Size size17 = new System.Drawing.Size(109, 17);
		this.Fix1.Size = size17;
		this.Fix1.TabIndex = 50;
		this.Fix1.Text = "Fix";
		this.Fix1.UseVisualStyleBackColor = true;
		this.probability0.DecimalPlaces = 4;
		System.Drawing.Point location18 = new System.Drawing.Point(185, 13);
		this.probability0.Location = location18;
		System.Windows.Forms.Padding margin13 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability0.Margin = margin13;
		this.probability0.Name = "probability0";
		System.Drawing.Size size18 = new System.Drawing.Size(77, 22);
		this.probability0.Size = size18;
		this.probability0.TabIndex = 49;
		this.probability0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.probability0.ValueChanged += new System.EventHandler(probability_ValueChanged);
		this.probability0.Leave += new System.EventHandler(probability_Leave);
		this.probability0scroll.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.probability0scroll.LargeChange = 1000000;
		System.Drawing.Point location19 = new System.Drawing.Point(259, 14);
		this.probability0scroll.Location = location19;
		System.Windows.Forms.Padding margin14 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.probability0scroll.Margin = margin14;
		this.probability0scroll.Maximum = 10000000;
		this.probability0scroll.Name = "probability0scroll";
		System.Drawing.Size size19 = new System.Drawing.Size(384, 45);
		this.probability0scroll.Size = size19;
		this.probability0scroll.TabIndex = 48;
		this.probability0scroll.TickFrequency = 1000000;
		this.probability0scroll.TickStyle = System.Windows.Forms.TickStyle.None;
		this.probability0scroll.Scroll += new System.EventHandler(probabilityscroll_Scroll);
		this.label1.AutoSize = true;
		System.Drawing.Point location20 = new System.Drawing.Point(13, 14);
		this.label1.Location = location20;
		this.label1.Name = "label1";
		System.Drawing.Size size20 = new System.Drawing.Size(157, 13);
		this.label1.Size = size20;
		this.label1.TabIndex = 47;
		this.label1.Text = "Probability of 0 items:";
		this.Fix0.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.Fix0.AutoSize = true;
		System.Drawing.Point location21 = new System.Drawing.Point(653, 16);
		this.Fix0.Location = location21;
		System.Windows.Forms.Padding margin15 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.Fix0.Margin = margin15;
		this.Fix0.Name = "Fix0";
		System.Drawing.Size size21 = new System.Drawing.Size(109, 17);
		this.Fix0.Size = size21;
		this.Fix0.TabIndex = 46;
		this.Fix0.Text = "Fix";
		this.Fix0.UseVisualStyleBackColor = true;
		this.CommonProbability.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor3 = System.Drawing.Color.FromArgb(32, 32, 32);
		this.CommonProbability.BackColor = backColor3;
		this.CommonProbability.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Color white3 = System.Drawing.Color.White;
		this.CommonProbability.ForeColor = white3;
		System.Drawing.Point location22 = new System.Drawing.Point(660, 579);
		this.CommonProbability.Location = location22;
		this.CommonProbability.Name = "CommonProbability";
		System.Drawing.Size size22 = new System.Drawing.Size(90, 30);
		this.CommonProbability.Size = size22;
		this.CommonProbability.TabIndex = 63;
		this.CommonProbability.Text = "100%; 100%";
		this.CommonProbability.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.CommonProbability.Visible = false;
		this.cmdDel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdDel.Image = CreateButtonGlyph(DropButtonGlyph.Delete);
		this.cmdDel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location23 = new System.Drawing.Point(490, 111);
		this.cmdDel.Location = location23;
		this.cmdDel.Name = "cmdDel";
		System.Drawing.Size size23 = new System.Drawing.Size(131, 27);
		this.cmdDel.Size = size23;
		this.cmdDel.TabIndex = 65;
		this.cmdDel.Text = "Delete";
		this.cmdDel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdDel.UseVisualStyleBackColor = true;
		this.cmdDel.Click += new System.EventHandler(cmdDel_Click);
		this.newitemid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Drawing.Color backColor4 = System.Drawing.Color.FromArgb(225, 255, 225);
		this.newitemid.BackColor = backColor4;
		this.newitemid.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location24 = new System.Drawing.Point(268, 113);
		this.newitemid.Location = location24;
		System.Windows.Forms.Padding margin16 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.newitemid.Margin = margin16;
		decimal maximum2 = new decimal(new int[4] { 2147483647, 0, 0, 0 });
		this.newitemid.Maximum = maximum2;
		this.newitemid.Name = "newitemid";
		System.Drawing.Size size24 = new System.Drawing.Size(87, 25);
		this.newitemid.Size = size24;
		this.newitemid.TabIndex = 66;
		this.newitemid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.newitemid.ValueChanged += new System.EventHandler(newitemid_ValueChanged);
		this.newitemid.DoubleClick += new System.EventHandler(newitemid_DoubleClick);
		this.newitemid.MouseCaptureChanged += new System.EventHandler(newitemid_MouseCaptureChanged);
		this.cmdok.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.cmdok.DialogResult = System.Windows.Forms.DialogResult.OK;
		this.cmdok.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdok.Image = CreateButtonGlyph(DropButtonGlyph.Confirm);
		this.cmdok.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location25 = new System.Drawing.Point(5, 643);
		this.cmdok.Location = location25;
		this.cmdok.Name = "cmdok";
		System.Drawing.Size size25 = new System.Drawing.Size(390, 26);
		this.cmdok.Size = size25;
		this.cmdok.TabIndex = 67;
		this.cmdok.TabStop = false;
		this.cmdok.Text = "Save";
		this.cmdok.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdok.UseVisualStyleBackColor = true;
		this.cmdok.Click += new System.EventHandler(cmdok_Click);
		this.cmdcancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdcancel.AutoSize = true;
		this.cmdcancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.cmdcancel.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdcancel.Image = CreateButtonGlyph(DropButtonGlyph.Cancel);
		this.cmdcancel.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location26 = new System.Drawing.Point(401, 643);
		this.cmdcancel.Location = location26;
		this.cmdcancel.Name = "cmdcancel";
		System.Drawing.Size size26 = new System.Drawing.Size(371, 26);
		this.cmdcancel.Size = size26;
		this.cmdcancel.TabIndex = 68;
		this.cmdcancel.TabStop = false;
		this.cmdcancel.Text = "Cancel";
		this.cmdcancel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdcancel.UseVisualStyleBackColor = true;
		this.cmdSort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSort.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSort.Image = CreateButtonGlyph(DropButtonGlyph.Sort);
		this.cmdSort.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location27 = new System.Drawing.Point(634, 111);
		this.cmdSort.Location = location27;
		this.cmdSort.Name = "cmdSort";
		System.Drawing.Size size27 = new System.Drawing.Size(116, 27);
		this.cmdSort.Size = size27;
		this.cmdSort.TabIndex = 69;
		this.cmdSort.Text = "Sort";
		this.cmdSort.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSort.UseVisualStyleBackColor = true;
		this.cmdSort.Click += new System.EventHandler(cmdSort_Click);
		this.label5.AutoSize = true;
		this.label5.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location28 = new System.Drawing.Point(13, 113);
		this.label5.Location = location28;
		this.label5.Name = "label5";
		System.Drawing.Size size28 = new System.Drawing.Size(147, 19);
		this.label5.Size = size28;
		this.label5.TabIndex = 70;
		this.label5.Text = "Drop cycles:";
		System.Drawing.Color white4 = System.Drawing.Color.White;
		this.DropCycles.BackColor = white4;
		this.DropCycles.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		System.Drawing.Point location29 = new System.Drawing.Point(185, 112);
		this.DropCycles.Location = location29;
		System.Windows.Forms.Padding margin17 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.DropCycles.Margin = margin17;
		decimal maximum3 = new decimal(new int[4] { 2000000000, 0, 0, 0 });
		this.DropCycles.Maximum = maximum3;
		this.DropCycles.Name = "DropCycles";
		System.Drawing.Size size29 = new System.Drawing.Size(77, 25);
		this.DropCycles.Size = size29;
		this.DropCycles.TabIndex = 71;
		this.DropCycles.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.chkAutoSort.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.chkAutoSort.AutoSize = true;
		System.Drawing.Point location30 = new System.Drawing.Point(755, 119);
		this.chkAutoSort.Location = location30;
		System.Windows.Forms.Padding margin18 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		this.chkAutoSort.Margin = margin18;
		this.chkAutoSort.Name = "chkAutoSort";
		System.Drawing.Size size30 = new System.Drawing.Size(15, 14);
		this.chkAutoSort.Size = size30;
		this.chkAutoSort.TabIndex = 72;
		this.toolTip.SetToolTip(this.chkAutoSort, "Automatic sorting");
		this.chkAutoSort.UseVisualStyleBackColor = true;
		this.chkAutoSort.CheckedChanged += new System.EventHandler(chkAutoSort_CheckedChanged);
		this.chkAutoSort.Click += new System.EventHandler(chkAutoSort_Click);
		this.cmdSetEqualsProbs.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.cmdSetEqualsProbs.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 204);
		this.cmdSetEqualsProbs.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Drawing.Point location31 = new System.Drawing.Point(711, 612);
		this.cmdSetEqualsProbs.Location = location31;
		this.cmdSetEqualsProbs.Name = "cmdSetEqualsProbs";
		System.Drawing.Size size31 = new System.Drawing.Size(61, 27);
		this.cmdSetEqualsProbs.Size = size31;
		this.cmdSetEqualsProbs.TabIndex = 73;
		this.cmdSetEqualsProbs.Text = "Ʃ 100%";
		this.cmdSetEqualsProbs.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
		this.cmdSetEqualsProbs.UseVisualStyleBackColor = true;
		this.cmdSetEqualsProbs.Click += new System.EventHandler(cmdSetEqualsProbs_Click);
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleDimensions = sizeF;
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		System.Drawing.Color backColor5 = System.Drawing.Color.FromArgb(239, 244, 250);
		this.BackColor = backColor5;
		base.CancelButton = this.cmdcancel;
		System.Drawing.Size clientSize = new System.Drawing.Size(777, 673);
		base.ClientSize = clientSize;
		System.Windows.Forms.Button value = this.cmdSetEqualsProbs;
		base.Controls.Add(value);
		System.Windows.Forms.Label commonProbability = this.CommonProbability;
		base.Controls.Add(commonProbability);
		System.Windows.Forms.CheckBox value2 = this.chkAutoSort;
		base.Controls.Add(value2);
		System.Windows.Forms.NumericUpDown dropCycles = this.DropCycles;
		base.Controls.Add(dropCycles);
		System.Windows.Forms.Label value3 = this.label5;
		base.Controls.Add(value3);
		System.Windows.Forms.Button value4 = this.cmdSort;
		base.Controls.Add(value4);
		System.Windows.Forms.Button value5 = this.cmdok;
		base.Controls.Add(value5);
		System.Windows.Forms.Button value6 = this.cmdcancel;
		base.Controls.Add(value6);
		System.Windows.Forms.NumericUpDown value7 = this.newitemid;
		base.Controls.Add(value7);
		System.Windows.Forms.Button value8 = this.cmdDel;
		base.Controls.Add(value8);
		System.Windows.Forms.Button value9 = this.cmdAdd;
		base.Controls.Add(value9);
		System.Windows.Forms.NumericUpDown value10 = this.probability3;
		base.Controls.Add(value10);
		System.Windows.Forms.TrackBar value11 = this.probability3scroll;
		base.Controls.Add(value11);
		System.Windows.Forms.Label value12 = this.label4;
		base.Controls.Add(value12);
		System.Windows.Forms.CheckBox fix = this.Fix3;
		base.Controls.Add(fix);
		System.Windows.Forms.NumericUpDown value13 = this.probability2;
		base.Controls.Add(value13);
		System.Windows.Forms.TrackBar value14 = this.probability2scroll;
		base.Controls.Add(value14);
		System.Windows.Forms.Label value15 = this.label3;
		base.Controls.Add(value15);
		System.Windows.Forms.CheckBox fix2 = this.Fix2;
		base.Controls.Add(fix2);
		System.Windows.Forms.NumericUpDown value16 = this.probability1;
		base.Controls.Add(value16);
		System.Windows.Forms.TrackBar value17 = this.probability1scroll;
		base.Controls.Add(value17);
		System.Windows.Forms.Label value18 = this.label2;
		base.Controls.Add(value18);
		System.Windows.Forms.CheckBox fix3 = this.Fix1;
		base.Controls.Add(fix3);
		System.Windows.Forms.NumericUpDown value19 = this.probability0;
		base.Controls.Add(value19);
		System.Windows.Forms.TrackBar value20 = this.probability0scroll;
		base.Controls.Add(value20);
		System.Windows.Forms.Label value21 = this.label1;
		base.Controls.Add(value21);
		System.Windows.Forms.CheckBox fix4 = this.Fix0;
		base.Controls.Add(fix4);
		System.Windows.Forms.NumericUpDown currentID = this.CurrentID;
		base.Controls.Add(currentID);
		System.Windows.Forms.NumericUpDown currentProbability = this.CurrentProbability;
		base.Controls.Add(currentProbability);
		System.Windows.Forms.TrackBar currentProbabilityScroll = this.CurrentProbabilityScroll;
		base.Controls.Add(currentProbabilityScroll);
		System.Windows.Forms.DataGridView value22 = this.dgwDropList;
		base.Controls.Add(value22);
		this.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 204);
		try
		{
			base.Icon = System.Drawing.Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath);
		}
		catch
		{
			// O ícone da janela é apenas decorativo; nunca deve impedir o editor de abrir.
		}
		System.Windows.Forms.Padding margin19 = new System.Windows.Forms.Padding(3, 4, 3, 4);
		base.Margin = margin19;
		base.MinimizeBox = false;
		System.Drawing.Size minimumSize = new System.Drawing.Size(750, 500);
		this.MinimumSize = minimumSize;
		base.Name = "DropEditor";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Drop editor";
		this.toolTip.SetToolTip(this, "Always sort automatically");
		base.FormClosed += new System.Windows.Forms.FormClosedEventHandler(DropEditor_FormClosed);
		base.Load += new System.EventHandler(DropEditor_Load);
		base.Shown += new System.EventHandler(DropEditor_Shown);
		base.Resize += new System.EventHandler(DropEditor_Resize);
		((System.ComponentModel.ISupportInitialize)this.dgwDropList).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbability).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentProbabilityScroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.CurrentID).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability3scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability2scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability1scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability0).EndInit();
		((System.ComponentModel.ISupportInitialize)this.probability0scroll).EndInit();
		((System.ComponentModel.ISupportInitialize)this.newitemid).EndInit();
		((System.ComponentModel.ISupportInitialize)this.DropCycles).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void probability_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			NumericUpDown numericUpDown = (NumericUpDown)sender;
			string text = "scroll";
			TrackBar trackBar = (TrackBar)base.Controls[numericUpDown.Name + text];
			if (!IsScroller || trackBar != ScrollingProbability)
			{
				decimal num = 100000m;
				decimal value = numericUpDown.Value * num;
				trackBar.Value = Convert.ToInt32(value);
				RefreshProbabilitiesStatus();
			}
		}
	}

	private void probabilityscroll_Scroll(object sender, EventArgs e)
	{
		ScrollingProbability = (TrackBar)sender;
		IsScroller = true;
		UpdateDropCountProbabilities();
		IsScroller = false;
	}

	private void UpdateDropCountProbabilities()
	{
		TrackBar scrollingProbability = ScrollingProbability;
		NumericUpDown numericUpDown = (NumericUpDown)base.Controls[scrollingProbability.Name.Substring(0, 12)];
		decimal num = 10000000m;
		decimal num2 = (decimal)ScrollingProbability.Value / num;
		decimal num3 = 1m - num2;
		decimal num4 = default(decimal);
		int num5 = 0;
		int num6 = 0;
		do
		{
			int num7 = num6;
			string text = "probability";
			NumericUpDown numericUpDown2 = (NumericUpDown)base.Controls[text + num7];
			if (numericUpDown2 != numericUpDown)
			{
				int num8 = num6;
				string text2 = "Fix";
				if (((CheckBox)base.Controls[text2 + num8]).Checked)
				{
					decimal num9 = 100m;
					decimal num10 = numericUpDown2.Value / num9;
					num3 -= num10;
					num5++;
				}
				else
				{
					decimal num11 = 100m;
					decimal num12 = numericUpDown2.Value / num11;
					num4 += num12;
				}
			}
			num6++;
		}
		while (num6 <= 3);
		if (!(num3 < default(decimal)) && (!(num4 == default(decimal)) || num5 < 3))
		{
			decimal num13 = 100m;
			decimal value = num2 * num13;
			numericUpDown.Value = value;
		}
		else
		{
			decimal num14 = 100000m;
			decimal value2 = numericUpDown.Value * num14;
			ScrollingProbability.Value = Convert.ToInt32(value2);
		}
		int num15 = 0;
		do
		{
			int num16 = num15;
			string text3 = "probability";
			NumericUpDown numericUpDown3 = (NumericUpDown)base.Controls[text3 + num16];
			int num17 = num15;
			string text4 = "Fix";
			if (!((CheckBox)base.Controls[text4 + num17]).Checked && numericUpDown3 != numericUpDown)
			{
				decimal num18 = default(decimal);
				if (num4 > default(decimal))
				{
					decimal num19 = 100m;
					num18 = numericUpDown3.Value / num19 / num4;
				}
				else
				{
					decimal num20 = 4m;
					num18 = 1m / num20;
				}
				if (num3 <= default(decimal))
				{
					num18 = default(decimal);
				}
				decimal num21 = 100m;
				decimal value3 = num3 * num18 * num21;
				numericUpDown3.Value = value3;
			}
			num15++;
		}
		while (num15 <= 3);
		decimal num22 = 100m;
		decimal num23 = probability3.Value / num22;
		decimal num24 = 100m;
		decimal num25 = probability2.Value / num24;
		decimal num26 = 100m;
		decimal num27 = probability1.Value / num26;
		decimal num28 = 100m;
		decimal num29 = probability0.Value / num28 + num27 + num25 + num23;
		decimal num30 = 1m;
		if (num29 < num30)
		{
			decimal num31 = 100m;
			decimal num32 = (1m - num29) * num31;
			decimal value4 = numericUpDown.Value + num32;
			numericUpDown.Value = value4;
		}
		RefreshProbabilitiesStatus();
	}

	private void DropEditor_Shown(object sender, EventArgs e)
	{
		UpdateGraphicalProbs(bResize: true);
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars);
			GC.KeepAlive(this);
			return;
		}
		if (chkAutoSort.Checked)
		{
			Sort();
		}
		if (LICENSE_INFO.Info.LicenseType < LICENSE_TYPE.STANDART)
		{
			object[] vars2 = new object[1] { Enum.GetName(typeof(LICENSE_TYPE), LICENSE_TYPE.STANDART) };
			TextStorage.TEXTS.ShowMessage(913, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, vars2);
			Close();
		}
	}

	private void RefreshProbabilitiesStatus()
	{
		decimal num = 100m;
		decimal num2 = probability3.Value / num;
		decimal num3 = 100m;
		decimal num4 = probability2.Value / num3;
		decimal num5 = 100m;
		decimal num6 = probability1.Value / num5;
		decimal num7 = 100m;
		decimal num8 = probability0.Value / num7 + num6 + num4 + num2;
		float num9 = 0f;
		int num10 = 0;
		if (0 < items.Count)
		{
			do
			{
				num9 = (float)((double)items[num10].prob + (double)num9);
				num10++;
			}
			while (num10 < items.Count);
		}
		if (Math.Round((double)num8, 6) == 1.0 && Math.Round(num9, 6) == 1.0)
		{
			CommonProbability.Visible = false;
		}
		else
		{
			int numAfterDecimal = 2;
			if ((double)num9 < 0.0001)
			{
				numAfterDecimal = 4;
			}
			string text = global::RSGlobal.RSGlobal.ToPercent(num9, numAfterDecimal);
			float num11 = (float)num8;
			int numAfterDecimal2 = 2;
			if ((double)num11 < 0.0001)
			{
				numAfterDecimal2 = 4;
			}
			string text2 = global::RSGlobal.RSGlobal.ToPercent(num11, numAfterDecimal2);
			CommonProbability.Text = string.Concat(text2 + "; ", text);
			Color red = Color.Red;
			CommonProbability.ForeColor = red;
			CommonProbability.Visible = true;
		}
		GC.KeepAlive(this);
	}

	private void probability_Leave(object sender, EventArgs e)
	{
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
	}

	private void cmdDel_Click(object sender, EventArgs e)
	{
		if (dgwDropList.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		int index = dgwDropList.SelectedRows[0].Index;
		if (items.Count > 1 && items[index].prob > 0f)
		{
			bool flag = chkAutoSort.Checked;
			chkAutoSort.Checked = false;
			CurrentProbability.Value = default(decimal);
			RecalculateDropProbabilities();
			chkAutoSort.Checked = flag;
		}
		items.RemoveAt(index);
		DataGridView dataGridView = dgwDropList;
		dgwDropList.Rows.RemoveAt(dataGridView.SelectedRows[0].Index);
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: true);
		UpdateCoefficients();
	}

	private void cmdAdd_Click(object sender, EventArgs e)
	{
		if (items.Count >= 32)
		{
			TextStorage.TEXTS.ShowMessage(425, MessageBoxButtons.OK, MessageBoxIcon.Asterisk, null);
			GC.KeepAlive(this);
			return;
		}
		string text = newitemid.Value.ToString();
		if (text == "0")
		{
			newitemid_DoubleClick(null, null);
			text = newitemid.Value.ToString();
			if (CommonStorage.sData == null)
			{
				GC.KeepAlive(this);
				return;
			}
		}
		string iconName = null;
		eListCollection eListCollection2 = eLC;
		ITEMPOS itemPos = eListCollection2.FindMatter(text);
		ITEMINFO itemInfo = eListCollection2.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
		string text2;
		if (itemInfo != null)
		{
			text2 = itemInfo.name;
			iconName = itemInfo.IconName;
		}
		else
		{
			text2 = TextStorage.TEXTS._GetText(101, 0, null);
		}
		decimal value = newitemid.Value;
		items.Add(new PROB_VALUES((int)value, 0f));
		if (items.Count == 1)
		{
			items[0].prob = 1f;
		}
		int index = items.Count - 1;
		float prob = items[index].prob;
		int numAfterDecimal = 2;
		if ((double)prob < 0.0001)
		{
			numAfterDecimal = 4;
		}
		string text3 = global::RSGlobal.RSGlobal.ToPercent(prob, numAfterDecimal);
		object[] values = new object[6]
		{
			text,
			eLC.Icons.GetIcon(iconName, IsTga: false),
			text2,
			text3,
			null,
			false
		};
		dgwDropList.Rows.Add(values);
		if (itemInfo != null)
		{
			int rowIndex = dgwDropList.RowCount - 1;
			dgwDropList[2, rowIndex].Style.ForeColor = itemInfo.color;
		}
		else
		{
			Color red = Color.Red;
			int rowIndex2 = dgwDropList.RowCount - 1;
			dgwDropList[2, rowIndex2].Style.ForeColor = red;
		}
		int rowIndex3 = dgwDropList.RowCount - 1;
		dgwDropList[4, rowIndex3].Tag = 0f;
		int index2 = dgwDropList.RowCount - 1;
		dgwDropList.Rows[index2].Selected = true;
		int rowIndex4 = dgwDropList.RowCount - 1;
		dgwDropList.CurrentCell = dgwDropList[2, rowIndex4];
		UpdateGraphicalProbs(bResize: true);
		UpdateCoefficients();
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
		int[] selectedElItems = CommonStorage.SelectedElItems;
		int num = 0;
		if (0 < (nint)selectedElItems.LongLength)
		{
			do
			{
				ItemPos.e = selectedElItems[num];
				decimal num2 = 100m;
				decimal num3 = probability0.Value / num2;
				eList eList2 = eLC.Lists[ItemPos.l];
				ITEMPOS itemPos = ItemPos;
				ref object reference = ref eLC.Lists[itemPos.l].elementValues[itemPos.e][eList2.get_fields("probability_drop_num0")];
				reference = (float)num3;
				decimal num4 = 100m;
				decimal num5 = probability1.Value / num4;
				eList eList3 = eLC.Lists[ItemPos.l];
				ITEMPOS itemPos2 = ItemPos;
				ref object reference2 = ref eLC.Lists[itemPos2.l].elementValues[itemPos2.e][eList3.get_fields("probability_drop_num1")];
				reference2 = (float)num5;
				decimal num6 = 100m;
				decimal num7 = probability2.Value / num6;
				eList eList4 = eLC.Lists[ItemPos.l];
				ITEMPOS itemPos3 = ItemPos;
				ref object reference3 = ref eLC.Lists[itemPos3.l].elementValues[itemPos3.e][eList4.get_fields("probability_drop_num2")];
				reference3 = (float)num7;
				decimal num8 = 100m;
				decimal num9 = probability3.Value / num8;
				eList eList5 = eLC.Lists[ItemPos.l];
				ITEMPOS itemPos4 = ItemPos;
				ref object reference4 = ref eLC.Lists[itemPos4.l].elementValues[itemPos4.e][eList5.get_fields("probability_drop_num3")];
				reference4 = (float)num9;
				decimal value = DropCycles.Value;
				eList eList6 = eLC.Lists[ItemPos.l];
				ITEMPOS itemPos5 = ItemPos;
				ref object reference5 = ref eLC.Lists[itemPos5.l].elementValues[itemPos5.e][eList6.get_fields("drop_times")];
				reference5 = (int)value;
				int num10 = 0;
				do
				{
					string text;
					float num11;
					if (num10 >= dgwDropList.RowCount)
					{
						text = "0";
						num11 = 0f;
					}
					else
					{
						text = dgwDropList[0, num10].Value.ToString();
						if (!global::RSGlobal.RSGlobal.IsUIntFast(text))
						{
							text = "0";
						}
						num11 = items[num10].prob;
					}
					int num12 = num10 + 1;
					eList eList7 = eLC.Lists[ItemPos.l];
					string text2 = "_id";
					string text3 = "drop_matters_";
					ITEMPOS itemPos6 = ItemPos;
					ref object reference6 = ref eLC.Lists[itemPos6.l].elementValues[itemPos6.e][eList7.get_fields(string.Concat(text3 + num12, text2))];
					reference6 = global::RSGlobal.RSGlobal.UIntParseFast(text);
					int num13 = num10 + 1;
					eList eList8 = eLC.Lists[ItemPos.l];
					string text4 = "_probability";
					string text5 = "drop_matters_";
					ITEMPOS itemPos7 = ItemPos;
					eLC.Lists[itemPos7.l].elementValues[itemPos7.e][eList8.get_fields(string.Concat(text5 + num13, text4))] = num11;
					num10++;
				}
				while (num10 < 32);
				if (dgwDropList.RowCount == 0)
				{
					eList eList9 = eLC.Lists[ItemPos.l];
					ITEMPOS itemPos8 = ItemPos;
					eLC.Lists[itemPos8.l].elementValues[itemPos8.e][eList9.get_fields("drop_matters_1_probability")] = 1f;
				}
				ITEMPOS itemPos9 = ItemPos;
				eLC.ItemChanged(itemPos9.l, itemPos9.e);
				num++;
			}
			while (num < (nint)selectedElItems.LongLength);
		}
		Close();
	}

	private void dgwDropList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		if (!dontchange && e.RowIndex >= 0)
		{
			dontchange = true;
			if (e.ColumnIndex == 0)
			{
				string text = dgwDropList[0, e.RowIndex].Value.ToString();
				if (global::RSGlobal.RSGlobal.IsUIntFast(text))
				{
					eListCollection eListCollection2 = eLC;
					ITEMPOS itemPos = eListCollection2.FindMatter(text);
					ITEMINFO itemInfo = eListCollection2.GetItemInfo(itemPos, bUseCache: true, bCheckIsFreeID: true, bCheckHasReferences: true);
					if (itemInfo != null)
					{
						string name = itemInfo.name;
						dgwDropList[2, e.RowIndex].Value = name;
						dgwDropList[2, e.RowIndex].Style.ForeColor = itemInfo.color;
						string iconName = itemInfo.IconName;
						ICONS icons = eLC.Icons;
						dgwDropList[1, e.RowIndex].Value = icons.GetIcon(iconName, IsTga: false);
					}
					else
					{
						string value = TextStorage.TEXTS._GetText(101, 0, null);
						dgwDropList[2, e.RowIndex].Value = value;
						Color red = Color.Red;
						dgwDropList[2, e.RowIndex].Style.ForeColor = red;
						dgwDropList[1, e.RowIndex].Value = ICONS.NopeIcon;
					}
					CurrentID.Text = text;
					ref int id = ref items[e.RowIndex].id;
					id = global::RSGlobal.RSGlobal.UIntParseFast(text);
				}
				else
				{
					string value2 = "0";
					dgwDropList[0, e.RowIndex].Value = value2;
					CurrentID.Text = "0";
					string value3 = "";
					dgwDropList[2, e.RowIndex].Value = value3;
					items[e.RowIndex].id = 0;
				}
			}
			else if (e.ColumnIndex == 3)
			{
				string text2 = dgwDropList[3, e.RowIndex].Value.ToString();
				if (text2.Contains("%"))
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				else
				{
					DataGridViewCell dataGridViewCell = dgwDropList[3, e.RowIndex];
					string text3 = "%";
					dataGridViewCell.Value = string.Concat(dataGridViewCell.Value, text3);
				}
				if (!global::RSGlobal.RSGlobal.IsNumber(text2))
				{
					text2 = "0";
					string value4 = "0%";
					dgwDropList[3, e.RowIndex].Value = value4;
				}
				if (Convert.ToDouble(text2) > 100.0)
				{
					text2 = "100";
					string value5 = "100%";
					dgwDropList[3, e.RowIndex].Value = value5;
				}
				else if (Convert.ToDouble(text2) < 0.0)
				{
					text2 = "0";
					string value6 = "0%";
					dgwDropList[3, e.RowIndex].Value = value6;
				}
				decimal num = 100m;
				decimal value7 = Convert.ToDecimal(text2) / num;
				ref float prob = ref items[e.RowIndex].prob;
				prob = Convert.ToSingle(value7);
				decimal value8 = Convert.ToDecimal(text2);
				CurrentProbability.Value = value8;
				RefreshProbabilitiesStatus();
				UpdateGraphicalProbs(bResize: false);
			}
			dontchange = false;
		}
		else
		{
			GC.KeepAlive(this);
		}
	}

	private void newitemid_DoubleClick(object sender, EventArgs e)
	{
		CStorage.ResetBuffer();
		decimal value = newitemid.Value;
		eListCollection eListCollection2 = eLC;
		int[] mattersLists = eListCollection2.MattersLists;
		ITEMPOS iTEMPOS = eListCollection2.FindItemPos(mattersLists, (int)value);
		if (iTEMPOS != null)
		{
			ItemsWindow1.newitemlist = iTEMPOS.l;
			ItemsWindow1.newitemindex = iTEMPOS.e;
		}
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.ShowDialog();
		if (CommonStorage.sData != null)
		{
			string text = "";
			if (CommonStorage.sData != text)
			{
				newitemid.Text = CommonStorage.sData;
			}
		}
		GC.KeepAlive(this);
	}

	private void CurrentID_DoubleClick(object sender, EventArgs e)
	{
		ChangeCurrentItem();
	}

	private void ChangeCurrentItem()
	{
		CStorage.ResetBuffer();
		decimal value = CurrentID.Value;
		eListCollection eListCollection2 = eLC;
		int[] mattersLists = eListCollection2.MattersLists;
		ITEMPOS iTEMPOS = eListCollection2.FindItemPos(mattersLists, (int)value);
		if (iTEMPOS != null)
		{
			ItemsWindow1.newitemlist = iTEMPOS.l;
			ItemsWindow1.newitemindex = iTEMPOS.e;
		}
		ItemsWindow1.newlistsindices = eLC.MattersLists;
		ItemsWindow1.ShowDialog();
		if (CommonStorage.sData != null)
		{
			string text = "";
			if (CommonStorage.sData != text)
			{
				CurrentID.Text = CommonStorage.sData;
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwDropList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 4)
		{
			ChangeCurrentItem();
		}
	}

	private void dgwDropList_SelectionChanged(object sender, EventArgs e)
	{
		if (dontchange)
		{
			return;
		}
		dontchange = true;
		if (dgwDropList.SelectedRows.Count > 0)
		{
			DataGridView dataGridView = dgwDropList;
			int count = items.Count;
			if (dataGridView.SelectedRows[0].Index < count)
			{
				int index = dgwDropList.SelectedRows[0].Index;
				CurrentID.Text = dgwDropList[0, index].Value.ToString();
				decimal value = Convert.ToDecimal(items[index].prob * 100f);
				CurrentProbability.Value = value;
				decimal num = 10m;
				decimal num2 = CurrentProbability.Value * num;
				CurrentProbabilityScroll.Value = (int)num2;
				goto IL_0131;
			}
		}
		CurrentID.Text = "0";
		CurrentProbabilityScroll.Value = 0;
		CurrentProbability.Text = "0";
		goto IL_0131;
		IL_0131:
		UpdateCoefficients();
		dontchange = false;
	}

	private void CurrentID_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			if (dgwDropList.SelectedRows.Count < 1)
			{
				GC.KeepAlive(this);
				return;
			}
			decimal value = CurrentID.Value;
			DataGridView dataGridView = dgwDropList;
			dgwDropList[0, dataGridView.SelectedRows[0].Index].Value = value.ToString();
			GC.KeepAlive(this);
		}
	}

	private void CurrentProbability_ValueChanged(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			if (dgwDropList.SelectedRows.Count < 1)
			{
				GC.KeepAlive(this);
				return;
			}
			decimal num = 10m;
			decimal num2 = CurrentProbability.Value * num;
			CurrentProbabilityScroll.Value = (int)num2;
			RecalculateDropProbabilities();
		}
	}

	private void CurrentProbabilityScroll_Scroll(object sender, EventArgs e)
	{
		if (!dontchange)
		{
			decimal value = CurrentProbabilityScroll.Value / 10;
			CurrentProbability.Value = value;
			GC.KeepAlive(this);
		}
	}

	private void dgwDropList_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 5 && e.RowIndex > -1)
		{
			int num = ((!(bool)dgwDropList[5, e.RowIndex].Value) ? 1 : 0);
			dgwDropList[5, e.RowIndex].Value = (byte)num != 0;
			dgwDropList.RefreshEdit();
		}
		GC.KeepAlive(this);
	}

	private void cmdSort_Click(object sender, EventArgs e)
	{
		cmdSort.Enabled = false;
		Sort();
		dgwDropList.Focus();
		cmdSort.Enabled = true;
		GC.KeepAlive(this);
	}

	private void DropEditor_Load(object sender, EventArgs e)
	{
	}

	private void DropEditor_FormClosed(object sender, FormClosedEventArgs e)
	{
		bool flag = chkAutoSort.Checked;
		string settingName = "AutoSort";
		string section = "DropEditor";
		Settings.SaveSetting(section, settingName, flag.ToString());
		GC.KeepAlive(this);
	}

	private void Sort()
	{
		if (dgwDropList.Rows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		items = PROB_VALUES.SortDesceding(items);
		SetRows();
	}

	private void RecalculateDropProbabilities()
	{
		float num6;
		if (dgwDropList.RowCount != 0 && dgwDropList.SelectedRows.Count != 0)
		{
			decimal num = 100m;
			float num2 = (float)(CurrentProbability.Value / num);
			if (num2 < 1E-06f)
			{
				num2 = 0f;
			}
			float num3 = (float)(1.0 - (double)num2);
			float num4 = 0f;
			int num5 = 0;
			int index = dgwDropList.SelectedRows[0].Index;
			num6 = 0f;
			int num7 = 0;
			if (0 < items.Count)
			{
				do
				{
					if (num7 != index)
					{
						num6 = (float)((double)items[num7].prob + (double)num6);
						if ((bool)dgwDropList[5, num7].Value)
						{
							num3 = (float)((double)num3 - (double)items[num7].prob);
							num5++;
						}
						else
						{
							num4 = (float)((double)items[num7].prob + (double)num4);
						}
					}
					num7++;
				}
				while (num7 < items.Count);
			}
			if (!((double)Math.Abs((float)(1.0 - (double)num6)) < 5E-07) || !((double)items[index].prob > 5E-07))
			{
				dontchange = true;
				if (!(num3 < 0f) && (num4 != 0f || num5 < items.Count - 1))
				{
					items[index].prob = num2;
					decimal value = (decimal)(num2 * 100f);
					CurrentProbability.Value = value;
					float prob = items[index].prob;
					int numAfterDecimal = 2;
					if ((double)prob < 0.0001)
					{
						numAfterDecimal = 4;
					}
					string value2 = global::RSGlobal.RSGlobal.ToPercent(prob, numAfterDecimal);
					dgwDropList[3, index].Value = value2;
				}
				else
				{
					decimal num8 = 10m;
					decimal num9 = CurrentProbability.Value * num8;
					CurrentProbabilityScroll.Value = (int)num9;
				}
				if (!chkAutoSort.Checked && (coefficients == null || (nint)coefficients.LongLength < items.Count))
				{
					UpdateCoefficients();
				}
				int num10 = 0;
				if (0 < items.Count)
				{
					do
					{
						if (!(bool)dgwDropList[5, num10].Value && num10 != index)
						{
							if (!chkAutoSort.Checked)
							{
								float prob2 = (float)((double)coefficients[num10] * (double)num3);
								items[num10].prob = prob2;
							}
							else
							{
								float num11 = ((!(num4 > 0f)) ? ((float)(1.0 / (double)(float)items.Count)) : ((float)((double)items[num10].prob / (double)num4)));
								if (num3 <= 0f)
								{
									num11 = 0f;
								}
								items[num10].prob = (float)((double)num11 * (double)num3);
							}
							float prob3 = items[num10].prob;
							int numAfterDecimal2 = 2;
							if ((double)prob3 < 0.0001)
							{
								numAfterDecimal2 = 4;
							}
							string value3 = global::RSGlobal.RSGlobal.ToPercent(prob3, numAfterDecimal2);
							dgwDropList[3, num10].Value = value3;
						}
						num10++;
					}
					while (num10 < items.Count);
				}
				num6 = 0f;
				int num12 = 0;
				if (0 >= items.Count)
				{
					goto IL_04cf;
				}
				do
				{
					num6 = (float)((double)items[num12].prob + (double)num6);
					num12++;
				}
				while (num12 < items.Count);
			}
			if (num6 != 1f)
			{
				goto IL_04cf;
			}
			goto IL_0585;
		}
		GC.KeepAlive(this);
		return;
		IL_04cf:
		int maxProbIndex = PROB_VALUES.GetMaxProbIndex(items);
		ref float prob4 = ref items[maxProbIndex].prob;
		prob4 = (float)(1.0 - (double)num6 + (double)prob4);
		if (items[maxProbIndex].prob < 0f)
		{
			items[maxProbIndex].prob = 0f;
		}
		float prob5 = items[maxProbIndex].prob;
		int numAfterDecimal3 = 2;
		if ((double)prob5 < 0.0001)
		{
			numAfterDecimal3 = 4;
		}
		string value4 = global::RSGlobal.RSGlobal.ToPercent(prob5, numAfterDecimal3);
		dgwDropList[3, maxProbIndex].Value = value4;
		goto IL_0585;
		IL_0585:
		dontchange = false;
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
	}

	private void UpdateCoefficients()
	{
		coefficients = new float[items.Count];
		if (dgwDropList.SelectedRows.Count == 0)
		{
			GC.KeepAlive(this);
			return;
		}
		float num = (float)CurrentProbabilityScroll.Value / 1000f;
		if (num < 1E-06f)
		{
			num = 0f;
		}
		float num2 = (float)(1.0 - (double)num);
		float num3 = 0f;
		int index = dgwDropList.SelectedRows[0].Index;
		int num4 = 0;
		if (0 < items.Count)
		{
			do
			{
				if (num4 != index)
				{
					if ((bool)dgwDropList[5, num4].Value)
					{
						num2 = (float)((double)num2 - (double)items[num4].prob);
					}
					else
					{
						num3 = (float)((double)items[num4].prob + (double)num3);
					}
				}
				num4++;
			}
			while (num4 < items.Count);
			if (num3 > 0f)
			{
				int num5 = 0;
				if (0 < items.Count)
				{
					do
					{
						if (!(bool)dgwDropList[5, num5].Value && num5 != index)
						{
							float num6 = (float)((double)items[num5].prob / (double)num3);
							if (num2 <= 0f)
							{
								num6 = 0f;
							}
							coefficients[num5] = num6;
						}
						num5++;
					}
					while (num5 < items.Count);
				}
				goto IL_0247;
			}
		}
		int num7 = 0;
		if (0 < (nint)coefficients.LongLength)
		{
			do
			{
				float num8 = (float)(1.0 / (double)(float)items.Count);
				coefficients[num7] = num8;
				num7++;
			}
			while (num7 < (nint)coefficients.LongLength);
		}
		goto IL_0247;
		IL_0247:
		GC.KeepAlive(this);
	}

	private void chkAutoSort_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void newitemid_ValueChanged(object sender, EventArgs e)
	{
	}

	private void newitemid_MouseCaptureChanged(object sender, EventArgs e)
	{
	}

	private void UpdateGraphicalProbs([MarshalAs(UnmanagedType.U1)] bool bResize)
	{
		RAE.RSGlobal.recurse_level_UpdateGraphicalProbs++;
		int num = clmProbGraphical.HeaderCell.Size.Width;
		int num2 = 0;
		if (0 < items.Count)
		{
			while (RAE.RSGlobal.recurse_level_UpdateGraphicalProbs == RAE.RSGlobal.valid_recurse_level_UpdateGraphicalProbs && num2 < dgwDropList.RowCount)
			{
				if (!bResize)
				{
					float prob = items[num2].prob;
					int num3 = 0;
					if (prob > 1E-06f)
					{
						num3 = (int)((double)(float)num * (double)prob - 2.0);
						num3 = ((num3 < 1) ? 1 : num3);
					}
					if ((int)dgwDropList[4, num2].Tag == num3)
					{
						goto IL_0151;
					}
				}
				float prob2 = items[num2].prob;
				dgwDropList[4, num2].Value = global::RSGlobal.RSGlobal.DrawProgress(prob2, num, 32);
				float prob3 = items[num2].prob;
				int num4 = 0;
				if (prob3 > 1E-06f)
				{
					num4 = (int)((double)(float)num * (double)prob3 - 2.0);
					num4 = ((num4 < 1) ? 1 : num4);
				}
				dgwDropList[4, num2].Tag = num4;
				goto IL_0151;
				IL_0151:
				num2++;
				if (num2 >= items.Count)
				{
					break;
				}
			}
		}
		RAE.RSGlobal.recurse_level_UpdateGraphicalProbs--;
		GC.KeepAlive(this);
	}

	private void DropEditor_Resize(object sender, EventArgs e)
	{
	}

	private void CurrentProbabilityScroll_MouseUp(object sender, MouseEventArgs e)
	{
	}

	private void dgwDropList_SortCompare(object sender, DataGridViewSortCompareEventArgs e)
	{
		if (e.Column.Index == 3 || e.Column.Index == 4)
		{
			float num = (float)dgwDropList[3, e.RowIndex1].Tag;
			float num2 = (float)dgwDropList[3, e.RowIndex2].Tag;
			if ((double)num > (double)num2)
			{
				PROB_VALUES value = items[e.RowIndex1];
				List<PROB_VALUES> list = items;
				items[e.RowIndex1] = list[e.RowIndex2];
				items[e.RowIndex2] = value;
				e.SortResult = 1;
				e.Handled = true;
			}
			else if ((double)num < (double)num2)
			{
				PROB_VALUES value2 = items[e.RowIndex1];
				List<PROB_VALUES> list2 = items;
				items[e.RowIndex1] = list2[e.RowIndex2];
				items[e.RowIndex2] = value2;
				e.SortResult = -1;
				e.Handled = true;
			}
			else
			{
				e.SortResult = 0;
			}
		}
		GC.KeepAlive(this);
	}

	private void dgwDropList_Sorted(object sender, EventArgs e)
	{
	}

	private void dgwDropList_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
	{
		if (e.Column.Index == 4)
		{
			UpdateGraphicalProbs(bResize: true);
		}
	}

	private void dgwDropList_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.ColumnIndex == 3 || e.ColumnIndex == 4)
		{
			Sort();
		}
	}

	private void chkAutoSort_Click(object sender, EventArgs e)
	{
		if (chkAutoSort.Checked)
		{
			Sort();
		}
	}

	private void cmdSetEqualsProbs_Click(object sender, EventArgs e)
	{
		if (dgwDropList.RowCount < 1)
		{
			GC.KeepAlive(this);
			return;
		}
		decimal num = items.Count;
		float num2 = (float)(1m / num);
		float num3 = 0f;
		dontchange = true;
		int num4 = items.Count - 1;
		if (num4 >= 0)
		{
			do
			{
				num3 = (float)((double)num3 + (double)num2);
				if (num4 == 0 && num3 != 1f)
				{
					num2 = (float)(1.0 - (double)num3 + (double)num2);
				}
				int numAfterDecimal = 2;
				if ((double)num2 < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string value = global::RSGlobal.RSGlobal.ToPercent(num2, numAfterDecimal);
				dgwDropList[3, num4].Value = value;
				items[num4].prob = num2;
				num4--;
			}
			while (num4 >= 0);
		}
		dontchange = false;
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: false);
		UpdateCoefficients();
	}

	private void CurrentProbabilityScroll_MouseDown(object sender, MouseEventArgs e)
	{
		decimal num = 99m;
		if (CurrentProbability.Value < num)
		{
			UpdateCoefficients();
		}
	}

	private void SetRows()
	{
		dontchange = true;
		dgwDropList.Rows.Clear();
		List<PROB_VALUES>.Enumerator enumerator = items.GetEnumerator();
		if (enumerator.MoveNext())
		{
			do
			{
				PROB_VALUES current = enumerator.Current;
				string iconName = null;
				ITEMINFO itemInfo = eLC.GetItemInfo(current.id);
				string text;
				if (itemInfo == null)
				{
					text = TextStorage.TEXTS._GetText(101, 0, null);
				}
				else
				{
					text = itemInfo.name;
					iconName = itemInfo.IconName;
				}
				float prob = current.prob;
				int numAfterDecimal = 2;
				if ((double)prob < 0.0001)
				{
					numAfterDecimal = 4;
				}
				string text2 = global::RSGlobal.RSGlobal.ToPercent(prob, numAfterDecimal);
				object[] array = new object[6];
				int id = current.id;
				array[0] = id.ToString();
				array[1] = eLC.Icons.GetIcon(iconName, IsTga: false);
				array[2] = text;
				array[3] = text2;
				array[4] = null;
				array[5] = false;
				dgwDropList.Rows.Add(array);
				if (itemInfo != null)
				{
					int rowIndex = dgwDropList.RowCount - 1;
					dgwDropList[2, rowIndex].Style.ForeColor = itemInfo.color;
				}
				else
				{
					Color red = Color.Red;
					int rowIndex2 = dgwDropList.RowCount - 1;
					dgwDropList[2, rowIndex2].Style.ForeColor = red;
				}
			}
			while (enumerator.MoveNext());
		}
		RefreshProbabilitiesStatus();
		UpdateGraphicalProbs(bResize: true);
		dontchange = false;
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
