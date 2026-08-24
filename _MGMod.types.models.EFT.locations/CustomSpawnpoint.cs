using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace _MGMod.types.models.EFT.locations;

public class CustomSpawnpoint
{
	public string? locationId { get; set; }

	public double? probability { get; set; }

	public CustomSpawnpointTemplate? template { get; set; }

	public IEnumerable<LooseLootItemDistribution>? itemDistribution { get; set; }
}
