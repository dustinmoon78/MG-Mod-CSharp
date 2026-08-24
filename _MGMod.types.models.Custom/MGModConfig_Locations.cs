using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class MGModConfig_Locations
{
	public EnableValueDouble RaidTime { get; set; }

	public EnableValueDouble BOSSSpwanChance { get; set; }

	public bool Pass100 { get; set; }

	public bool Escape100 { get; set; }

	public Dictionary<string, bool> MapInsurance { get; set; }

	public MGModConfig_Locations_BotSystem BotSystem { get; set; }
}
