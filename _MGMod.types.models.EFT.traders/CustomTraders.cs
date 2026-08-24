using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Loaders;
using _MGMod.types.models.EFT.templetes;

namespace _MGMod.types.models.EFT.traders;

public class CustomTraders
{
	public Dictionary<string, CustomTraderItems>? items { get; set; }

	public CustomTraderLocales? locales { get; set; }

	public CustomTraderLocation? location { get; set; }

	public CustomTraderTemplates? templates { get; set; }

	public Trader? traderData { get; set; }

	public BundleManifest? bundles { get; set; }

	public CustomGlobals? globals { get; set; }

	public CustomTraderInfo traderInfo { get; set; }
}
