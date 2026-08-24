using System.Collections.Generic;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraderInsurance
{
	public bool enable { get; set; }

	public int minreturntime { get; set; }

	public int maxreturntime { get; set; }

	public int pay { get; set; }

	public int chance { get; set; }

	public int storageTime { get; set; }

	public Dictionary<string, List<string>?>? Message { get; set; }
}
