using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraderTemplates
{
	public List<HandbookItem>? handbook { get; set; }

	public Dictionary<string, Quest>? quests { get; set; }
}
