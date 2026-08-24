using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace _MGMod.types.models.EFT.locations;

public class CustomTraderLooseLoot
{
	public SpawnpointCount? spawnpointCount { get; set; }

	public List<CustomSpawnpoint>? spawnpointsForced { get; set; }

	public List<CustomSpawnpoint>? spawnpoints { get; set; }
}
