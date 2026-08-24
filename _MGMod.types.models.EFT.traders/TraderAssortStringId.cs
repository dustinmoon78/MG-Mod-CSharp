using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.traders;

public class TraderAssortStringId
{
	public double? NextResupply { get; set; }

	public List<ItemString> items { get; set; }

	public Dictionary<string, List<List<BarterScheme>>> barter_scheme { get; set; }

	public Dictionary<string, int> loyal_level_items { get; set; }
}
