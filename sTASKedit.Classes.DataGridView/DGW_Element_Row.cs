using System.Drawing;

namespace sTASKedit.Classes.DataGridView;

public class DGW_Element_Row
{
	public string Id { get; set; }

	public Image Icon { get; set; }

	public string Name { get; set; }

	public DGW_Element_Row(string id, Image icon, string name)
	{
		Id = id;
		Icon = icon;
		Name = name;
	}
}
