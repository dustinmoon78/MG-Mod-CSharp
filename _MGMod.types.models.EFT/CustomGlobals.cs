using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace _MGMod.types.models.EFT;

public class CustomGlobals : ICustomItemBuffs
{
	public Dictionary<string, Preset>? ItemPresets { get; set; }

	public Dictionary<string, List<Buff>>? Buffs { get; set; }
}
