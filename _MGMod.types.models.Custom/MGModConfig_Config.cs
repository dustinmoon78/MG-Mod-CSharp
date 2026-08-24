using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class MGModConfig_Config
{
	public string AirdropType { get; set; }

	public int AISpawnNumber { get; set; }

	public MGModConfig_Config_RaidDefault RaidDefault { get; set; }

	public EnableValueInt ReturnChance { get; set; }

	public bool BuyFoundInRaid { get; set; }

	public MGModConfig_Config_LootMultiple LootMultiple { get; set; }

	public bool RandomContainer { get; set; }

	public EnableValueInt USECRate { get; set; }

	public bool Sell100 { get; set; }

	public bool SellFast { get; set; }

	public bool SellOptimize { get; set; }

	public bool SellNew { get; set; }

	public bool NoBlackList { get; set; }

	public MGModConfig_Config_Buffs Buffs { get; set; }

	public EnableValueInt UpdateTime { get; set; }

	public MGModConfig_Config_WeatherSettings WeatherSettings { get; set; }

	public bool NoLostonDeath { get; set; }

	public bool ScavEquipmentOptimize { get; set; }

	public MGModConfig_Config_BotSystem BotSystem { get; set; }

	public Dictionary<string, bool> GiftsAdd { get; set; }
}
