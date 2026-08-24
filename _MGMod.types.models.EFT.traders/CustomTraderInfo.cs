using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using _MGMod.types.models.EFT.locales;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraderInfo
{
	public bool enable { get; set; }

	public string _id { get; set; }

	public string name { get; set; }

	public TraderDesc locales { get; set; }

	public CustomTraderInsurance? insurance { get; set; }

	public CustomTraderRepair? repair { get; set; }

	public CustomTraderLoyaltyLevels? loyaltyLevels { get; set; }

	public int? discount { get; set; }

	public bool? medic { get; set; }

	public MinMax<int>? updateTime { get; set; }

	public bool? unlockedDefault { get; set; }

	public ItemBuyData? items_buy { get; set; }
}
