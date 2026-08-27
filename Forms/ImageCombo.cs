using System;
using System.Drawing;
using System.Windows.Forms;

namespace Forms;

public class ImageCombo : ComboBox
{
	public delegate void PopupItemSelectionChangedHandler(object sender, PopupItemSelectionChangedEventArgs e);

	private ImageList lstImages = new ImageList();

	private const int WM_CTLCOLORLISTBOX = 308;

	public int SelectedIndexPopup { get; set; } = -1;

	public IntPtr ListBoxHandle { get; private set; }

	public ImageList ImageList
	{
		get
		{
			return lstImages;
		}
		set
		{
			lstImages = value;
		}
	}

	public event PopupItemSelectionChangedHandler PopupItemSelectionChanged;

	protected virtual void OnPopupItemSelectionChanged(int ItemIndex, bool IsSelected)
	{
		this.PopupItemSelectionChanged?.Invoke(this, new PopupItemSelectionChangedEventArgs(ItemIndex, IsSelected));
	}

	public ImageCombo()
	{
		base.DrawMode = DrawMode.OwnerDrawFixed;
	}

	protected override void OnDrawItem(DrawItemEventArgs e)
	{
		e.DrawBackground();
		e.DrawFocusRectangle();
		using SolidBrush brush = new SolidBrush(e.ForeColor);
		if (e.Index < 0)
		{
			e.Graphics.DrawString(Text, e.Font, brush, e.Bounds.Left + lstImages.ImageSize.Width, e.Bounds.Top);
		}
		else if (base.Items[e.Index].GetType() == typeof(ImageComboItem))
		{
			ImageComboItem imageComboItem = (ImageComboItem)base.Items[e.Index];
			Color color = ((imageComboItem.ForeColor != Color.FromKnownColor(KnownColor.Transparent)) ? imageComboItem.ForeColor : e.ForeColor);
			Font font = (imageComboItem.Indicate ? new Font(e.Font, FontStyle.Bold) : e.Font);
			using SolidBrush brush2 = new SolidBrush(color);
			if (imageComboItem.ImageIndex != -1)
			{
				ImageList.Draw(e.Graphics, e.Bounds.Left, e.Bounds.Top, imageComboItem.ImageIndex);
				e.Graphics.DrawString(imageComboItem.ItemText, font, brush2, e.Bounds.Left + lstImages.ImageSize.Width, e.Bounds.Top);
			}
			else
			{
				e.Graphics.DrawString(imageComboItem.ItemText, font, brush2, e.Bounds.Left + lstImages.ImageSize.Width, e.Bounds.Top);
			}
		}
		else
		{
			e.Graphics.DrawString(base.Items[e.Index].ToString(), e.Font, brush, e.Bounds.Left + lstImages.ImageSize.Width, e.Bounds.Top);
		}
		if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
		{
			OnPopupItemSelectionChanged(e.Index, IsSelected: true);
			SelectedIndexPopup = e.Index;
		}
		else
		{
			OnPopupItemSelectionChanged(e.Index, IsSelected: false);
		}
		base.OnDrawItem(e);
	}

	protected override void OnDropDownClosed(EventArgs e)
	{
		SelectedIndexPopup = -1;
		OnPopupItemSelectionChanged(-1, IsSelected: false);
		base.OnDropDownClosed(e);
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 308)
		{
			ListBoxHandle = m.LParam;
		}
		base.WndProc(ref m);
	}
}
