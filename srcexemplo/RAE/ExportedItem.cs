using System.Collections.Generic;

namespace RAE;

public class ExportedItem : ItemBaseWithType
{
	public class Monster : ExportedItem
	{
		public class DropItem : ItemBase
		{
			public float prob { get; set; }

			public DropItem(int id, string name, string color, float prob)
				: base(id, name, color)
			{
				this.prob = prob;
			}
		}

		public List<DropItem> extraDrops { get; set; }

		public Monster(int id, string name, string color, int typeId, Dictionary<string, object[]> fields, string html, ExportedItemUsages usages, List<DropItem> extraDrops)
			: base(id, name, color, null, typeId, null, fields, new Dictionary<string, object[]>(), html, usages)
		{
			this.extraDrops = extraDrops;
		}
	}

	public Dictionary<string, object[]> fields { get; set; }

	public Dictionary<string, object[]> extraFields { get; set; }

	public string? html { get; set; }

	public string? desc { get; set; }

	public ExportedItemUsages usages { get; set; }

	public ExportedItem(int id, string name, string color, string? desc, int? typeId, int? subtypeId, Dictionary<string, object[]> fields, Dictionary<string, object[]> extraFields, string? html, ExportedItemUsages usages)
		: base(id, name, color, typeId, subtypeId)
	{
		this.fields = fields;
		this.extraFields = extraFields;
		this.desc = desc;
		this.html = html;
		this.usages = usages;
	}
}
