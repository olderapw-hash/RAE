namespace sTASKedit.Classes.DataGridView;

internal class DGW_Prop_Row
{
	public string Prop { get; set; }

	public string Val { get; set; }

	public DGW_Prop_Row(string prop, string val)
	{
		Prop = prop;
		Val = val;
	}
}
