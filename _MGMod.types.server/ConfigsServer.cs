using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Servers;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Config;
using _MGMod.types.models.Custom;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class ConfigsServer(ConfigServer configServer, ISptLogger<ConfigsServer> logger)
{
	private AirdropConfig Airdrop => configServer.GetConfig<AirdropConfig>();
	private BackupConfig Backup => configServer.GetConfig<BackupConfig>();
	private BotConfig Bot => configServer.GetConfig<BotConfig>();
	private BtrDeliveryConfig BtrDelivery => configServer.GetConfig<BtrDeliveryConfig>();
	private CoreConfig Core => configServer.GetConfig<CoreConfig>();
	private GiftsConfig Gifts => configServer.GetConfig<GiftsConfig>();
	private HealthConfig Health => configServer.GetConfig<HealthConfig>();
	private HideoutConfig Hideout => configServer.GetConfig<HideoutConfig>();
	private HttpConfig Http => configServer.GetConfig<HttpConfig>();
	private InRaidConfig InRaid => configServer.GetConfig<InRaidConfig>();
	private InsuranceConfig Insurance => configServer.GetConfig<InsuranceConfig>();
	private InventoryConfig Inventory => configServer.GetConfig<InventoryConfig>();
	private ItemConfig Item => configServer.GetConfig<ItemConfig>();
	private LocaleConfig Locale => configServer.GetConfig<LocaleConfig>();
	private LocationConfig Location => configServer.GetConfig<LocationConfig>();
	private LootConfig Loot => configServer.GetConfig<LootConfig>();
	private LostOnDeathConfig LostOnDeath => configServer.GetConfig<LostOnDeathConfig>();
	private MatchConfig Match => configServer.GetConfig<MatchConfig>();
	private PlayerScavConfig PlayerScav => configServer.GetConfig<PlayerScavConfig>();
	private PmcConfig Pmc => configServer.GetConfig<PmcConfig>();
	private QuestConfig Quest => configServer.GetConfig<QuestConfig>();
	private RagfairConfig Ragfair => configServer.GetConfig<RagfairConfig>();
	private RepairConfig Repair => configServer.GetConfig<RepairConfig>();
	private ScavCaseConfig ScavCase => configServer.GetConfig<ScavCaseConfig>();
	private SeasonalEventConfig SeasonalEvent => configServer.GetConfig<SeasonalEventConfig>();
	private TraderConfig Trader => configServer.GetConfig<TraderConfig>();
	private WeatherConfig Weather => configServer.GetConfig<WeatherConfig>();

	public void AddTraderReturnChance(MongoId Id, double Chance)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Insurance.ReturnChancePercent.TryAdd(Id, Chance);
	}

	public void AddRepeatableQuestTraderWhitelist(MongoId Id, string NickName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		var val = new TraderWhitelist
		{
			TraderId = Id,
			Name = NickName,
			QuestTypes = new HashSet<string> { "Completion", "Exploration", "Elimination" },
			RewardBaseWhitelist = new global::_003C_003Ez__ReadOnlyArray<MongoId>((MongoId[])(object)new MongoId[40]
		{
			(string)"543be6564bdc2df4348b4568",
			(string)"5485a8684bdc2da71d8b4567",
			(string)"590c745b86f7743cc433c5f2",
			(string)"57864c322459775490116fbf",
			(string)"57864a66245977548f04a81f",
			(string)"5448f39d4bdc2d0a728b4568",
			(string)"5448f3ac4bdc2dce718b4569",
			(string)"5448f3a64bdc2d60728b456a",
			(string)"57864c8c245977548867e7f1",
			(string)"5448e8d04bdc2ddf718b4569",
			(string)"57864e4c24597754843f8723",
			(string)"57864ee62459775490116fc1",
			(string)"543be5664bdc2dd4348b4569",
			(string)"5a341c4086f77401f2541505",
			(string)"5448e8d64bdc2dce718b4568",
			(string)"55818ad54bdc2ddc698b4569",
			(string)"57864a3d24597754843f8721",
			(string)"5a341c4686f77469e155819e",
			(string)"55818b224bdc2dde698b456f",
			(string)"5c99f98d86f7745c314214b3",
			(string)"55818aeb4bdc2ddc698b456a",
			(string)"55818acf4bdc2dde698b456b",
			(string)"57864bb7245977548b3b66c2",
			(string)"5c164d2286f774194c5e69fa",
			(string)"5448e5284bdc2dcb718b4567",
			(string)"55818af64bdc2d5b648b4570",
			(string)"5448bc234bdc2d3c308b4569",
			(string)"55818b164bdc2ddc698b456c",
			(string)"55818a684bdc2ddd698b456d",
			(string)"550aa4cd4bdc2dd8348b456c",
			(string)"550aa4dd4bdc2dc9348b4569",
			(string)"55818a594bdc2db9688b456a",
			(string)"55818a104bdc2db9688b4569",
			(string)"5448e5724bdc2ddf718b4568",
			(string)"5448e54d4bdc2dcc718b4568",
			(string)"57bef4c42459772e8d35a53b",
			(string)"5448e53e4bdc2d60728b4567",
			(string)"5795f317245977243854e041",
			(string)"5d650c3e815116009f6201d2",
			(string)"57864ada245977548638de91"
		}),
			RewardCanBeWeapon = true,
			WeaponRewardChancePercent = 30.0
		};
		TraderWhitelist item = val;
		Quest.RepeatableQuests[0].TraderWhitelist.Add(item);
		Quest.RepeatableQuests[1].TraderWhitelist.Add(item);
	}

	public void ApplyBaseFleaPrices()
	{
		Ragfair.Dynamic.GenerateBaseFleaPrices.UseHandbookPrice = false;
		Ragfair.Dynamic.GenerateBaseFleaPrices.PriceMultiplier = 1.0;
		Ragfair.Dynamic.GenerateBaseFleaPrices.PreventPriceBeingBelowTraderBuyPrice = false;
	}

	public void AddTraderRagfair(MongoId Id, bool flag = true)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Ragfair.Traders.TryAdd(Id, flag);
	}

	public void SetTradersUpdateTime(int min, int? max = null, string? traderId = null, string? traderName = null)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		MinMax<int> seconds = new MinMax<int>
		{
			Max = (max ?? min),
			Min = min
		};
		int num = 0;
		foreach (UpdateTime item in Trader.UpdateTime)
		{
			if (string.IsNullOrEmpty(traderId) || item.TraderId == (string)traderId)
			{
				item.Seconds = seconds;
				num = 1;
			}
		}
		if (num != 1 && MongoId.IsValidMongoId(traderId) && traderId != null)
		{
			Trader.UpdateTime.Add(new UpdateTime
			{
				Name = traderName,
				TraderId = (string)traderId,
				Seconds = seconds
			});
		}
	}

	public void SetWeatherConfig(MGModConfig_Config_WeatherSettings value, string type = "default")
	{
		if (Weather.Weather.PresetWeights.Keys.Contains(type))
		{
			PresetWeights val = Weather.Weather.PresetWeights[type];
			SetWeatherPresetWeightsType1(val.Clouds, value.clouds);
			if (val.WindSpeed != null)
			{
				SetWeatherPresetWeightsType1(val.WindSpeed, value.windSpeed);
			}
			if (val.Rain != null)
			{
				SetWeatherPresetWeightsType1(val.Rain, value.rain);
			}
			if (val.Fog != null)
			{
				SetWeatherPresetWeightsType1(val.Fog, value.fog);
			}
		}
	}

	public void SetWeatherPresetWeightsType1(Dictionary<string, double> presetWeights, MGModConfig_Config_Weather weatherType)
	{
		presetWeights.Clear();
		for (int i = 0; i < weatherType.values.Count; i++)
		{
			presetWeights[weatherType.values[i].ToString()] = weatherType.weights[i];
		}
	}

	public void MGmodConfigs(MGModConfig_Config ConfigSetting)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0769: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigSetting.AirdropType != "default")
		{
			string airdropType = ConfigSetting.AirdropType;
			Dictionary<SptAirdropTypeEnum, double> airdropTypeWeightings = Airdrop.AirdropTypeWeightings;
			foreach (SptAirdropTypeEnum key in airdropTypeWeightings.Keys)
			{
				airdropTypeWeightings[key] = 0.0;
			}
			switch (airdropType)
			{
			case "moreWeapon":
				airdropTypeWeightings[(SptAirdropTypeEnum)3] = 1000.0;
				break;
			case "moreFoodMedical":
				airdropTypeWeightings[(SptAirdropTypeEnum)2] = 1000.0;
				break;
			case "moreBarter":
				airdropTypeWeightings[(SptAirdropTypeEnum)1] = 1000.0;
				break;
			case "moreMixed":
				airdropTypeWeightings[(SptAirdropTypeEnum)0] = 1000.0;
				break;
			}
		}
		if (ConfigSetting.AISpawnNumber != 0)
		{
			foreach (string key2 in Bot.MaxBotCap.Keys)
			{
				Bot.MaxBotCap[key2] += ConfigSetting.AISpawnNumber;
			}
		}
		if (ConfigSetting.RaidDefault.enable)
		{
			InRaid.RaidMenuSettings.AiAmount = ConfigSetting.RaidDefault.aiAmount;
			InRaid.RaidMenuSettings.AiDifficulty = ConfigSetting.RaidDefault.aiDifficulty;
			InRaid.RaidMenuSettings.BossEnabled = ConfigSetting.RaidDefault.bossEnabled;
			InRaid.RaidMenuSettings.ScavWars = ConfigSetting.RaidDefault.scavWars;
			InRaid.RaidMenuSettings.TaggedAndCursed = ConfigSetting.RaidDefault.taggedAndCursed;
		}
		if (ConfigSetting.ReturnChance.enable)
		{
			int value = ConfigSetting.ReturnChance.value;
			foreach (MongoId key3 in Insurance.ReturnChancePercent.Keys)
			{
				Insurance.ReturnChancePercent[key3] = value;
			}
			Insurance.RunIntervalSeconds = 0.0;
		}
		if (ConfigSetting.LootMultiple.Container != 1)
		{
			int container = ConfigSetting.LootMultiple.Container;
			Dictionary<string, double> staticLootMultiplier = Location.StaticLootMultiplier;
			foreach (string key4 in staticLootMultiplier.Keys)
			{
				staticLootMultiplier[key4] *= container;
			}
		}
		if (ConfigSetting.LootMultiple.Ground != 1)
		{
			int ground = ConfigSetting.LootMultiple.Ground;
			Dictionary<string, double> looseLootMultiplier = Location.LooseLootMultiplier;
			foreach (string key5 in looseLootMultiplier.Keys)
			{
				looseLootMultiplier[key5] *= ground;
			}
		}
		if (ConfigSetting.RandomContainer)
		{
			Location.ContainerRandomisationSettings.Enabled = false;
			foreach (string key6 in Location.ContainerRandomisationSettings.Maps.Keys)
			{
				Location.ContainerRandomisationSettings.Maps[key6] = false;
			}
		}
		if (ConfigSetting.NoLostonDeath)
		{
			LostOnDeath.Equipment.Headwear = false;
			LostOnDeath.Equipment.Earpiece = false;
			LostOnDeath.Equipment.FaceCover = false;
			LostOnDeath.Equipment.ArmorVest = false;
			LostOnDeath.Equipment.Eyewear = false;
			LostOnDeath.Equipment.TacticalVest = false;
			LostOnDeath.Equipment.PocketItems = false;
			LostOnDeath.Equipment.Backpack = false;
			LostOnDeath.Equipment.Holster = false;
			LostOnDeath.Equipment.FirstPrimaryWeapon = false;
			LostOnDeath.Equipment.SecondPrimaryWeapon = false;
			LostOnDeath.QuestItems = false;
		}
		if (ConfigSetting.ScavEquipmentOptimize)
		{
			foreach (string key7 in PlayerScav.KarmaLevel.Keys)
			{
				int num = 0;
				if (int.TryParse(key7, out var result))
				{
					num = result;
				}
				foreach (string key8 in PlayerScav.KarmaLevel[key7].Modifiers.Equipment.Keys)
				{
					PlayerScav.KarmaLevel[key7].Modifiers.Equipment[key8] += (num + 8) * 3;
				}
				foreach (string key9 in PlayerScav.KarmaLevel[key7].Modifiers.Mod.Keys)
				{
					PlayerScav.KarmaLevel[key7].Modifiers.Mod[key9] += (num + 8) * 3;
				}
			}
		}
		if (ConfigSetting.USECRate.enable)
		{
			Pmc.IsUsec = ConfigSetting.USECRate.value;
		}
		if (ConfigSetting.Sell100)
		{
			Chance chance = Ragfair.Sell.Chance;
			chance.Base = 100;
			chance.SellMultiplier = 2.0;
			chance.MaxSellChancePercent = 100;
			chance.MinSellChancePercent = 100;
		}
		if (ConfigSetting.SellFast)
		{
			Ragfair.Sell.Time = new MinMax<double>
			{
				Max = 0.01,
				Min = 0.0
			};
		}
		if (ConfigSetting.BuyFoundInRaid)
		{
			Ragfair.Dynamic.PurchasesAreFoundInRaid = ConfigSetting.BuyFoundInRaid;
		}
		if (ConfigSetting.SellOptimize)
		{
			Dynamic dynamic = Ragfair.Dynamic;
			dynamic.NonStackableCount = new MinMax<int>
			{
				Max = 5000,
				Min = 100
			};
			dynamic.StackablePercent = new MinMax<double>
			{
				Max = 50000.0,
				Min = 500.0
			};
			dynamic.ShowAsSingleStack = new HashSet<MongoId>();
			dynamic.Armor.RemoveRemovablePlateChance = 0;
		}
		if (ConfigSetting.SellNew)
		{
			Dictionary<MongoId, Condition> condition = Ragfair.Dynamic.Condition;
			foreach (MongoId key10 in condition.Keys)
			{
				condition[key10].ConditionChance = 0.0;
			}
		}
		if (ConfigSetting.NoBlackList)
		{
			Ragfair.Dynamic.Blacklist.EnableBsgList = !ConfigSetting.NoBlackList;
		}
		if (ConfigSetting.Buffs.BuffsArmor)
		{
			RepairKit repairKit = Repair.RepairKit;
			Dictionary<string, double> rarityWeight = new Dictionary<string, double>
			{
				{ "Common", 0.0 },
				{ "Rare", 100.0 }
			};
			repairKit.Armor.RarityWeight = rarityWeight;
			repairKit.Vest.RarityWeight = rarityWeight;
			repairKit.Headwear.RarityWeight = rarityWeight;
			RepairConfig obj = Repair;
			obj.ArmorKitSkillPointGainPerRepairPointMultiplier *= 100.0;
		}
		if (ConfigSetting.Buffs.BuffsWeapon)
		{
			RepairKit repairKit2 = Repair.RepairKit;
			Dictionary<string, double> rarityWeight2 = new Dictionary<string, double>
			{
				{ "Common", 0.0 },
				{ "Rare", 100.0 }
			};
			repairKit2.Weapon.RarityWeight = rarityWeight2;
		}
		if (ConfigSetting.Buffs.BuffsWeapon || ConfigSetting.Buffs.BuffsArmor)
		{
			Repair.RepairKitIntellectGainMultiplier.Weapon = 100.0;
			Repair.RepairKitIntellectGainMultiplier.Armor = 100.0;
			Repair.WeaponTreatment.CritSuccessChance = 1.0;
			Repair.WeaponTreatment.CritFailureChance = 0.0;
			Repair.WeaponTreatment.PointGainMultiplier = 100.0;
		}
		if (ConfigSetting.UpdateTime.enable)
		{
			int value2 = ConfigSetting.UpdateTime.value;
			Trader.UpdateTimeDefault = value2;
			SetTradersUpdateTime(value2);
		}
		if (ConfigSetting.BuyFoundInRaid)
		{
			Trader.PurchasesAreFoundInRaid = ConfigSetting.BuyFoundInRaid;
		}
		if (!(ConfigSetting.WeatherSettings.mode != "default"))
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string> { "SUNNY", "RAINY", "CLOUDY", "WINTER" };
		foreach (string item in hashSet)
		{
			SetWeatherConfig(ConfigSetting.WeatherSettings, item);
		}
	}
}
