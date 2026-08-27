namespace Forms;

public class PopupItemSelectionChangedEventArgs
{
	public int ItemIndex { get; private set; }

	public bool IsSelected { get; private set; }

	public PopupItemSelectionChangedEventArgs(int ItemIndex, bool IsSelected)
	{
		this.ItemIndex = ItemIndex;
		this.IsSelected = IsSelected;
	}
}
