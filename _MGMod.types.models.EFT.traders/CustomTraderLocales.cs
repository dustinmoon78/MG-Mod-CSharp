using System.Collections.Generic;
using _MGMod.types.models.EFT.locales;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraderLocales
{
	public Dictionary<string, ItemsDesc>? itemsdescription { get; set; }

	public Dictionary<string, QuestDesc>? mail { get; set; }
}
