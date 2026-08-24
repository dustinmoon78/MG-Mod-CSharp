using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraderLoyaltyLevels
{
	public CustomTraderLoyaltyLevelsDesc? description { get; set; }

	public List<TraderLoyaltyLevel>? range { get; set; }
}
