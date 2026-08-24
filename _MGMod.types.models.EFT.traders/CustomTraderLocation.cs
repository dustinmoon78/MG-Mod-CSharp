using System.Collections.Generic;
using _MGMod.types.models.EFT.locations;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraderLocation
{
	public Dictionary<string, CustomLooseLoot>? looseLoot { get; set; }
}
