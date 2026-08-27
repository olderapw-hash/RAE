namespace RAE;

public class ItemBaseWithType : ItemBase
{
	public int? typeId { get; set; }

	public int? subtypeId { get; set; }

	public ItemBaseWithType(int id, string name, string color, int? typeId, int? subtypeId)
		: base(id, name, color)
	{
		this.typeId = typeId;
		this.subtypeId = subtypeId;
	}
}
