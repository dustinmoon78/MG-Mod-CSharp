using System.Collections.Generic;
using System.Numerics;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace _MGMod.types.models.EFT.locations;

public class CustomSpawnpointTemplate
{
	public string? Id { get; set; }

	public bool? IsContainer { get; set; }

	public bool? useGravity { get; set; }

	public bool? randomRotation { get; set; }

	public Vector3? Position { get; set; }

	public Vector3? Rotation { get; set; }

	public bool? IsGroupPosition { get; set; }

	public IEnumerable<GroupPosition>? GroupPositions { get; set; }

	public bool? IsAlwaysSpawn { get; set; }

	public string? Root { get; set; }

	public List<CustomSptLootItem>? Items { get; set; }
}
