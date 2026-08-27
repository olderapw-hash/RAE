using System.Collections.Generic;

namespace RAE;

public class ExportedItemUsages
{
	public int totalCount { get; set; }

	public List<ExportedItemUsage.Elements>? inElements { get; set; }

	public List<ExportedItemUsage.Shop>? inShop { get; set; }

	public List<ExportedItemUsage.Shop>? inShop1 { get; set; }

	public List<ExportedItemUsage.Shop>? inShop2 { get; set; }

	public List<ExportedItemUsage.Npcgen>? inNpcgen { get; set; }

	public List<ExportedItemUsage.Tasks>? inTasks { get; set; }

	public List<ExportedItemUsage.ExtraDrops>? inExtraDrops { get; set; }

	public ExportedItemUsages(int totalCount, List<ExportedItemUsage.Elements> inElements, List<ExportedItemUsage.Shop> inShop, List<ExportedItemUsage.Shop> inShop1, List<ExportedItemUsage.Shop> inShop2, List<ExportedItemUsage.Npcgen> inNpcgen, List<ExportedItemUsage.Tasks> inTasks, List<ExportedItemUsage.ExtraDrops> inExtraDrops)
	{
		this.totalCount = totalCount;
	}
}
