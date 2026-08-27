using System.Collections.Generic;

namespace RAE;

public abstract class ExportedItemUsage
{
	public class Elements : ExportedItemUsage
	{
		public class UsageEntry
		{
			public object[] item { get; set; }

			public string[] field { get; set; }

			public string[] extraField { get; set; }

			public object[] extraVal { get; set; }

			public UsageEntry(int itemId, string itemName, string itemColor, string[] field, string[] extraField, object[] extraVal)
			{
				item = ((itemColor != null) ? new object[3] { itemId, itemName, itemColor } : new object[2] { itemId, itemName });
				this.field = field;
				this.extraField = extraField;
				this.extraVal = extraVal;
			}
		}

		public ReferenceType type { get; set; }

		public string listName { get; set; }

		public List<UsageEntry> entries { get; set; }

		public Elements(ReferenceType type, string caption, string listName, List<UsageEntry> entries)
			: base(caption)
		{
			this.type = type;
			this.listName = listName;
			this.entries = entries;
		}
	}

	public class Shop : ExportedItemUsage
	{
		public class UsageEntry
		{
			public int id { get; set; }

			public string name { get; set; }

			public int count { get; set; }

			public double? price { get; set; }

			public UsageEntry(int id, string name, int count, double? price)
			{
				this.id = id;
				this.name = name;
				this.count = count;
				this.price = price;
			}

			public UsageEntry(int id, string name, int count)
			{
				this.id = id;
				this.name = name;
				this.count = count;
			}
		}

		public ReferenceType type { get; set; }

		public ReferenceSubType subtype { get; set; }

		public List<UsageEntry> entries { get; set; }

		public Shop(string caption, ReferenceType type, ReferenceSubType subtype, List<UsageEntry> entries)
			: base(caption)
		{
			this.type = type;
			this.subtype = subtype;
			this.entries = entries;
		}
	}

	public class Npcgen : ExportedItemUsage
	{
		public class Area : ExportedItemUsage
		{
			public class UsageEntry
			{
				public bool isNpc { get; set; }

				public int count { get; set; }

				public int respawnSec { get; set; }

				public float x { get; set; }

				public float y { get; set; }

				public float z { get; set; }

				public UsageEntry(bool isNpc, int count, int respawnSec, float x, float y, float z)
				{
					this.isNpc = isNpc;
					this.count = count;
					this.respawnSec = respawnSec;
					this.x = x;
					this.y = y;
					this.z = z;
				}
			}

			public List<UsageEntry> entries { get; set; }

			public Area(string caption, List<UsageEntry> entries)
				: base(caption)
			{
				this.entries = entries;
			}
		}

		public string tag { get; set; }

		public int instanceId { get; set; }

		public List<Area> areas { get; set; }

		public Npcgen(string caption, string tag, int instanceId, List<Area> areas)
			: base(caption)
		{
			this.tag = tag;
			this.instanceId = instanceId;
			this.areas = areas;
		}
	}

	public class Tasks : ExportedItemUsage
	{
		public class UsageEntry
		{
			public object[] task { get; set; }

			public int image { get; set; }

			public int count { get; set; }

			public float? prob { get; set; }

			public UsageEntry(int id, string name, string color, int image, int count, float? prob)
			{
				task = ((color != null) ? new object[3] { id, name, color } : new object[2] { id, name });
				this.image = image;
				this.count = count;
				this.prob = prob;
			}

			public UsageEntry(int id, string name, string color, int image, int count)
			{
				task = ((color != null) ? new object[3] { id, name, color } : new object[2] { id, name });
				this.image = image;
				this.count = count;
			}

			public UsageEntry(int id, string name, string color, int image)
			{
				task = ((color != null) ? new object[3] { id, name, color } : new object[2] { id, name });
				this.image = image;
			}
		}

		public ReferenceType type { get; set; }

		public ReferenceSubType subtype { get; set; }

		public List<UsageEntry> entries { get; set; }

		public Tasks(string caption, ReferenceType type, ReferenceSubType subtype, List<UsageEntry> entries)
			: base(caption)
		{
			this.type = type;
			this.subtype = subtype;
			this.entries = entries;
		}
	}

	public class ExtraDrops : ExportedItemUsage
	{
		public class UsageEntry
		{
			public int monsterId { get; set; }

			public float prob { get; set; }

			public UsageEntry(int monsterId, float prob)
			{
				this.monsterId = monsterId;
				this.prob = prob;
			}
		}

		public List<UsageEntry> entries { get; set; }

		public ExtraDrops(string caption, List<UsageEntry> entries)
			: base(caption)
		{
			this.entries = entries;
		}
	}

	public string caption { get; set; }

	protected ExportedItemUsage(string caption)
	{
		this.caption = caption;
	}
}
