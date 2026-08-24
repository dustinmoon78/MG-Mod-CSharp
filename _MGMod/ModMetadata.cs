using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SemanticVersioning;

namespace _MGMod;

public record ModMetadata : AbstractModMetadata
{
	public override string ModGuid { get; init; } = "com.marecgents.tarkovmod.mgmod";

	public override string Name { get; init; } = "MGMod";

	public override string Author { get; init; } = "MarecGents";

	public override List<string>? Contributors { get; init; }

	public override Version Version { get; init; }

	public override Range SptVersion { get; init; }

	public override List<string>? Incompatibilities { get; init; }

	public override Dictionary<string, Range>? ModDependencies { get; init; }

	public override string? Url { get; init; }

	public override bool? IsBundleMod { get; init; } = true;

	public override string License { get; init; }

	public ModMetadata()
	{
		Contributors = new List<string> { "MarecGents" };
		Version = new Version("1.1.1");
		SptVersion = new Range("4.0.13");
		Url = "https://github.com/MarecGents/MG-Mod/releases/latest";
		License = "CC BY-NC-ND 4.0";
	}
}
