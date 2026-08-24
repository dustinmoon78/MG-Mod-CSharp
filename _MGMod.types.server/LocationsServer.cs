using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using _MGMod.types.models.Custom;
using _MGMod.types.models.EFT.locations;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.utils;
using SPTarkov.Server.Core.Services;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class LocationsServer(DatabaseService databaseService, MGUtils mGUtils)
{
	private Locations Locations => databaseService.GetLocations();

	public Dictionary<string, Location> GetLocations()
	{
		return Locations.GetDictionary();
	}

	public void MGmodLocations(MGModConfig_Locations LocationsSetting)
	{
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Invalid comparison between Unknown and I4
		Dictionary<string, Location> locations = GetLocations();
		Dictionary<string, MapBotDifficulty> jsonDataFromFile = mGUtils.GetJsonDataFromFile<Dictionary<string, MapBotDifficulty>>(BotSystemPathsType.EasyMapPath);
		Dictionary<string, MapBotDifficulty> jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<Dictionary<string, MapBotDifficulty>>(BotSystemPathsType.HardMapPath);
		Dictionary<string, List<string>> jsonDataFromFile3 = mGUtils.GetJsonDataFromFile<Dictionary<string, List<string>>>(Paths.MapZoneFullJson);
		PmcTacticalSquadType jsonDataFromFile4 = mGUtils.GetJsonDataFromFile<PmcTacticalSquadType>(BotSystemPathsType.PmcTacticalSquadPath);
		string[] array = new string[6] { "Develop", "Hideout", "PrivateArea", "Suburbs", "Terminal", "Town" };
		int num = 4;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		span[0] = "Laboratory";
		span[1] = "Labyrinth";
		span[2] = "SandboxHigh";
		span[3] = "TarkovStreets";
		List<string> list2 = list;
		num = 6;
		List<string> list3 = new List<string>(num);
		CollectionsMarshal.SetCount(list3, num);
		Span<string> span2 = CollectionsMarshal.AsSpan(list3);
		span2[0] = "Bigmap";
		span2[1] = "Factory4Day";
		span2[2] = "Factory4Night";
		span2[3] = "Laboratory";
		span2[4] = "Sandbox";
		span2[5] = "SandboxHigh";
		List<string> list4 = list3;
		num = 15;
		List<string> list5 = new List<string>(num);
		CollectionsMarshal.SetCount(list5, num);
		Span<string> span3 = CollectionsMarshal.AsSpan(list5);
		span3[0] = "bossBully";
		span3[1] = "bossKnight";
		span3[2] = "bossPartisan";
		span3[3] = "bossTagilla";
		span3[4] = "bossKilla";
		span3[5] = "bossZryachiy";
		span3[6] = "bossGluhar";
		span3[7] = "bossSanitar";
		span3[8] = "bossBoar";
		span3[9] = "bossBoarSniper";
		span3[10] = "bossKolontay";
		span3[11] = "bossTagillaAgro";
		span3[12] = "tagillaHelperAgro";
		span3[13] = "bossKojaniy";
		span3[14] = "bossKillaAgro";
		List<string> list6 = list5;
		foreach (string key in locations.Keys)
		{
			if (array.Contains(key))
			{
				continue;
			}
			LocationBase val = locations[key].Base;
			if (LocationsSetting.RaidTime.enable)
			{
				val.EscapeTimeLimit = LocationsSetting.RaidTime.value;
			}
			if (LocationsSetting.BOSSSpwanChance.enable && val.BossLocationSpawn.Count > 0)
			{
				foreach (BossLocationSpawn item in val.BossLocationSpawn)
				{
					if (list6.Contains(item.BossName))
					{
						item.BossChance = LocationsSetting.BOSSSpwanChance.value;
					}
				}
			}
			if ((LocationsSetting.Pass100 || LocationsSetting.Escape100) && val.Exits.Any())
			{
				foreach (Exit exit in val.Exits)
				{
					_ = exit.PassageRequirement;
					if ((int)exit.PassageRequirement == 3 && LocationsSetting.Pass100)
					{
						exit.Chance = 100.0;
					}
					else if (LocationsSetting.Escape100)
					{
						exit.Chance = 100.0;
					}
				}
			}
			if (LocationsSetting.MapInsurance.ContainsKey(key))
			{
				val.Insurance = LocationsSetting.MapInsurance[key];
				val.IsSecret = !LocationsSetting.MapInsurance[key];
			}
			if (LocationsSetting.BotSystem.MapBotDifficulty != "default")
			{
				string mapBotDifficulty = LocationsSetting.BotSystem.MapBotDifficulty;
				foreach (BossLocationSpawn item2 in val.BossLocationSpawn)
				{
					item2.BossDifficulty = mapBotDifficulty;
					item2.BossEscortDifficulty = mapBotDifficulty;
				}
				MapBotDifficulty mapBotDifficulty2 = jsonDataFromFile[mapBotDifficulty];
				if (list2.Contains(key))
				{
					mapBotDifficulty2 = jsonDataFromFile2[mapBotDifficulty];
				}
				val.BotEasy = mapBotDifficulty2.BotEasy;
				val.BotNormal = mapBotDifficulty2.BotNormal;
				val.BotHard = mapBotDifficulty2.BotHard;
				val.BotImpossible = mapBotDifficulty2.BotImpossible;
			}
			if (LocationsSetting.BotSystem.PmcTacticalSquad)
			{
				List<string> list7 = new List<string>();
				foreach (string item3 in jsonDataFromFile3[key])
				{
					if (!item3.Contains("Snipe"))
					{
						list7.Add(item3);
					}
				}
				BossLocationSpawn val2 = mGUtils.Deserialize<BossLocationSpawn>(mGUtils.Serialize<BossLocationSpawn>(jsonDataFromFile4.USEC));
				BossLocationSpawn val3 = mGUtils.Deserialize<BossLocationSpawn>(mGUtils.Serialize<BossLocationSpawn>(jsonDataFromFile4.BEAR));
				string bossZone = (val2.BossZone = string.Join(",", list7));
				val3.BossZone = bossZone;
				val.BossLocationSpawn.Add(val2);
				val.BossLocationSpawn.Add(val3);
			}
			if (LocationsSetting.BotSystem.MapRefershConfig)
			{
				bool flag = false;
				if (list4.Contains(key))
				{
					flag = true;
				}
				val.MaxBotPerZone = (flag ? 3 : 7);
				val.MaxDistToFreePoint = (flag ? 400 : 800);
				val.MinDistToFreePoint = (flag ? 30 : 60);
				val.BotSpawnTimeOffMax = (flag ? 30 : 40);
				val.BotSpawnTimeOffMin = (flag ? 20 : 30);
				val.BotSpawnTimeOnMax = (flag ? 10 : 50);
				val.BotSpawnTimeOnMin = 0;
				val.BotStart = 0;
				val.BotStop = 60 * (int)val.EscapeTimeLimit.Value;
			}
		}
	}
}
