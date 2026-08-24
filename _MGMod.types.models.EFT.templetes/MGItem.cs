using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace _MGMod.types.models.EFT.templetes;

public class MGItem : ICustomItemBuffs
{
	public MGItems items { get; set; }

	public double price { get; set; }

	public LocaleDetails description { get; set; }

	public MongoId? toTraderId { get; set; }

	public bool? isSold { get; set; }

	public int? loyal_level { get; set; }

	public List<Item>? assort { get; set; }

	public MongoId? currency { get; set; }

	public Dictionary<string, List<Buff>>? Buffs { get; set; }

	public MongoId? HandbookId { get; set; }
}
