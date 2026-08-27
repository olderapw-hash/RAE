using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FastImageSelector;

public class FastImageSelectorWindow : Form
{
	private readonly ImageSelectorConfig _config;

	private readonly int? _currentImageIndex;

	public bool IsInitialized;

	private List<Control> _pictureBoxes = new List<Control>();

	private readonly Debounce debouncedLayoutCreator;

	private readonly PictureBox _highlighter;

	private bool ignoreScrollValueChanging;

	private int _prevLayoutImageCount = -1;

	public IContainer components;

	private Button buttonCancel;

	private VScrollBar scrollBarImages;

	private Panel panelImageList;

	private Panel panelImagesWidget;

	private Panel panelLineIndex;

	public int HImageCount => panelImageList.Width / _config.ImageSize.Width;

	public int VImageCount => panelImageList.Height / _config.ImageSize.Height;

	public int LayoutImageCount => HImageCount * VImageCount;

	public int CurrentLineIndex => scrollBarImages.Value;

	public int FirstImageIndex { get; private set; }

	public bool IsLayoutOutdated => _pictureBoxes.Count != LayoutImageCount;

	public int ResultImageIndex { get; private set; } = -1;

	public FastImageSelectorWindow(ImageSelectorConfig config, int? currentImageIndex)
	{
		_config = config;
		_currentImageIndex = currentImageIndex;
		InitializeComponent();
		InitEvents();
		if (_config.HImageCount.HasValue)
		{
			base.Width = (_config.HImageCount.HasValue ? (_config.HImageCount.Value * _config.ImageSize.Width + base.Width - panelImageList.Width) : base.Width);
		}
		if (_config.VImageCount.HasValue)
		{
			base.Height = (_config.VImageCount.HasValue ? (_config.VImageCount.Value * _config.ImageSize.Height + base.Height - panelImageList.Height) : base.Height);
		}
		_highlighter = CreateHighlighter();
		CreateLayout();
		if (currentImageIndex.HasValue)
		{
			SetCurrentImageIndex(currentImageIndex.Value);
		}
		else
		{
			UpdateImagesLayout();
		}
		debouncedLayoutCreator = new Debounce(delegate
		{
			if (CreateLayout())
			{
				SetCurrentImageIndex(FirstImageIndex);
			}
		}, 500);
		IsInitialized = true;
	}

	private void InitEvents()
	{
		panelImagesWidget.MouseWheel += OnMouseWheel;
	}

	private void OnMouseWheel(object sender, MouseEventArgs e)
	{
		int value = scrollBarImages.Value;
		int num = ((e.Delta > 0) ? (-VImageCount / 2) : (VImageCount / 2));
		int num2 = value + num;
		if (num2 > scrollBarImages.Maximum)
		{
			num2 = scrollBarImages.Maximum;
		}
		if (num2 < scrollBarImages.Minimum)
		{
			num2 = scrollBarImages.Minimum;
		}
		scrollBarImages.Value = num2;
	}

	private void SetCurrentImageIndex(int currentImageIndex)
	{
		int num = currentImageIndex / HImageCount;
		if (num != CurrentLineIndex)
		{
			SetCurrentLine(num);
		}
		else
		{
			UpdateImagesLayout();
		}
	}

	private void SetCurrentLine(int lineIndex)
	{
		scrollBarImages.Value = lineIndex;
	}

	private void scrollBarImages_ValueChanged(object sender, EventArgs e)
	{
		if (!ignoreScrollValueChanging)
		{
			UpdateImagesLayout();
			Application.DoEvents();
		}
	}

	private void panelImageList_Resize(object sender, EventArgs e)
	{
		if (IsInitialized)
		{
			debouncedLayoutCreator.Launch();
		}
	}

	private bool CreateLayout()
	{
		if (base.WindowState == FormWindowState.Minimized)
		{
			return false;
		}
		if (LayoutImageCount == _prevLayoutImageCount)
		{
			return false;
		}
		_highlighter.Visible = false;
		int num = panelImageList.Width - HImageCount * _config.ImageSize.Width;
		int num2 = panelImageList.Height - VImageCount * _config.ImageSize.Height;
		int num3 = (int)Math.Round((double)num / (double)HImageCount);
		int vImageOffset = (int)Math.Round((double)num2 / (double)VImageCount);
		List<Control> list = new List<Control>();
		for (int i = 0; i < VImageCount; i++)
		{
			Label item = new Label
			{
				Left = 0,
				Top = CalculateTop(i),
				Size = _config.ImageSize,
				TextAlign = ContentAlignment.MiddleCenter,
				BorderStyle = BorderStyle.FixedSingle,
				Visible = false
			};
			list.Add(item);
		}
		List<Control> list2 = new List<Control>(LayoutImageCount);
		for (int j = 0; j < VImageCount; j++)
		{
			int top = CalculateTop(j);
			for (int k = 0; k < HImageCount; k++)
			{
				int left = k * _config.ImageSize.Width + num3 * k;
				PictureBox pictureBox = new PictureBox
				{
					Size = _config.ImageSize,
					Left = left,
					Top = top,
					Visible = false,
					Cursor = Cursors.Hand
				};
				pictureBox.Click += delegate(object sender, EventArgs _)
				{
					PickImage((int)((PictureBox)sender).Tag);
				};
				pictureBox.MouseEnter += delegate(object sender, EventArgs _)
				{
					HighlightImage((PictureBox)sender);
				};
				list2.Add(pictureBox);
			}
		}
		panelLineIndex.Controls.Clear();
		panelLineIndex.Controls.AddRange(list.ToArray());
		_pictureBoxes = list2;
		panelImageList.Controls.Clear();
		panelImageList.Controls.AddRange(list2.Append(_highlighter).ToArray());
		_prevLayoutImageCount = LayoutImageCount;
		ignoreScrollValueChanging = true;
		scrollBarImages.LargeChange = VImageCount;
		scrollBarImages.Maximum = _config.TotalImageCount / HImageCount;
		ignoreScrollValueChanging = false;
		return true;
		int CalculateTop(int layoutLineIndex)
		{
			return layoutLineIndex * _config.ImageSize.Height + vImageOffset * layoutLineIndex;
		}
	}

	private PictureBox CreateHighlighter()
	{
		Size size = new Size(_config.ImageSize.Width, 2);
		return new PictureBox
		{
			Image = CustomDrawer.CreateRectangle(size, Color.White),
			Size = size,
			Cursor = Cursors.Hand,
			Visible = false
		};
	}

	private void HighlightImage(PictureBox pictureBox)
	{
		_highlighter.Left = pictureBox.Left;
		_highlighter.Top = pictureBox.Top + pictureBox.Height - _highlighter.Height;
		_highlighter.Visible = true;
		_highlighter.BringToFront();
	}

	private void PickImage(int imageIndex)
	{
		ResultImageIndex = imageIndex;
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void UpdateImagesLayout()
	{
		if (IsLayoutOutdated)
		{
			debouncedLayoutCreator.CancelSchedule();
			CreateLayout();
			SetCurrentImageIndex(FirstImageIndex);
			return;
		}
		for (int i = 0; i < VImageCount; i++)
		{
			int lineIndex = CurrentLineIndex + i;
			SetLineIndexText(i, lineIndex);
		}
		FirstImageIndex = CurrentLineIndex * HImageCount;
		for (int j = 0; j < LayoutImageCount; j++)
		{
			int num = FirstImageIndex + j;
			SetImage(j, num, num < _config.TotalImageCount);
		}
	}

	private void SetLineIndexText(int layoutLabelIndex, int lineIndex)
	{
		Label label = (Label)panelLineIndex.Controls[layoutLabelIndex];
		float emSize = (float)_config.ImageSize.Height / 3f / ((float)(lineIndex.ToString().Length + 1) / 3.5f);
		label.Font = new Font("Segoe UI", emSize);
		label.Text = lineIndex.ToString();
		label.Visible = true;
	}

	private void SetImage(int layoutImageIndex, int imageIndex, bool visible)
	{
		PictureBox pictureBox = (PictureBox)_pictureBoxes[layoutImageIndex];
		if (visible)
		{
			pictureBox.Tag = imageIndex;
			pictureBox.Image = GetImage(imageIndex);
			pictureBox.Visible = true;
		}
		else
		{
			pictureBox.Tag = null;
			pictureBox.Visible = false;
		}
	}

	private Image GetImage(int index)
	{
		Image image = _config.ImageGetter(index);
		if (index == _currentImageIndex)
		{
			image = CustomDrawer.DrawCheck(_config.ImageSize, image);
		}
		return image;
	}

	private void buttonCancel_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		Close();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.panelImagesWidget = new System.Windows.Forms.Panel();
		this.panelLineIndex = new System.Windows.Forms.Panel();
		this.buttonCancel = new System.Windows.Forms.Button();
		this.panelImageList = new System.Windows.Forms.Panel();
		this.scrollBarImages = new System.Windows.Forms.VScrollBar();
		this.panelImagesWidget.SuspendLayout();
		base.SuspendLayout();
		this.panelImagesWidget.Controls.Add(this.panelLineIndex);
		this.panelImagesWidget.Controls.Add(this.buttonCancel);
		this.panelImagesWidget.Controls.Add(this.panelImageList);
		this.panelImagesWidget.Controls.Add(this.scrollBarImages);
		this.panelImagesWidget.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelImagesWidget.Location = new System.Drawing.Point(0, 0);
		this.panelImagesWidget.Name = "panelImagesWidget";
		this.panelImagesWidget.Size = new System.Drawing.Size(845, 494);
		this.panelImagesWidget.TabIndex = 0;
		this.panelLineIndex.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
		this.panelLineIndex.Dock = System.Windows.Forms.DockStyle.Left;
		this.panelLineIndex.ForeColor = System.Drawing.Color.White;
		this.panelLineIndex.Location = new System.Drawing.Point(0, 0);
		this.panelLineIndex.Name = "panelLineIndex";
		this.panelLineIndex.Size = new System.Drawing.Size(34, 494);
		this.panelLineIndex.TabIndex = 3;
		this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this.buttonCancel.Location = new System.Drawing.Point(-100, -100);
		this.buttonCancel.Name = "buttonCancel";
		this.buttonCancel.Size = new System.Drawing.Size(76, 23);
		this.buttonCancel.TabIndex = 0;
		this.buttonCancel.Text = "Cancel";
		this.buttonCancel.UseVisualStyleBackColor = true;
		this.buttonCancel.Click += new System.EventHandler(buttonCancel_Click);
		this.panelImageList.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
		this.panelImageList.Dock = System.Windows.Forms.DockStyle.Fill;
		this.panelImageList.Location = new System.Drawing.Point(0, 0);
		this.panelImageList.Name = "panelImageList";
		this.panelImageList.Size = new System.Drawing.Size(828, 494);
		this.panelImageList.TabIndex = 2;
		this.panelImageList.Resize += new System.EventHandler(panelImageList_Resize);
		this.scrollBarImages.Dock = System.Windows.Forms.DockStyle.Right;
		this.scrollBarImages.LargeChange = 5;
		this.scrollBarImages.Location = new System.Drawing.Point(828, 0);
		this.scrollBarImages.Maximum = 60000;
		this.scrollBarImages.Name = "scrollBarImages";
		this.scrollBarImages.Size = new System.Drawing.Size(17, 494);
		this.scrollBarImages.TabIndex = 1;
		this.scrollBarImages.ValueChanged += new System.EventHandler(scrollBarImages_ValueChanged);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.CancelButton = this.buttonCancel;
		base.ClientSize = new System.Drawing.Size(845, 494);
		base.Controls.Add(this.panelImagesWidget);
		base.MinimizeBox = false;
		base.Name = "FastImageSelectorWindow";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Icon Picker 3.0. [ESC — Cancel]";
		this.panelImagesWidget.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
