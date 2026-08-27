namespace RAE;

public class ItemBase
{
	public int id { get; set; }

	public string name { get; set; }

	public string color { get; set; }

	public ItemBase(int id, string name, string color)
	{
		this.id = id;
		this.name = name;
		this.color = color;
	}
}
