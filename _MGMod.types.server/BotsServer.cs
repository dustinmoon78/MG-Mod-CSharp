using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using System.Linq;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using _MGMod.types.models.Custom;
using _MGMod.types.models.Paths;
using _MGMod.types.utils;
using SPTarkov.Server.Core.Services;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class BotsServer(DatabaseService databaseService, MGUtils mGUtils)
{
	private Bots Bots => databaseService.GetBots();

	public Bots GetBots()
	{
		return Bots;
	}

	public BotType GetBot(string key)
	{
		if (Bots.Types.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetBotsHealth(int rate, string? botType = null)
	{
		foreach (string key in Bots.Types.Keys)
		{
			if (string.IsNullOrEmpty(botType) || key == botType)
			{
				BodyPart val = Bots.Types[key].BotHealth.BodyParts.ElementAtOrDefault(0);
				MinMax<double> chest = val.Chest;
				chest.Max *= (double)rate;
				MinMax<double> chest2 = val.Chest;
				chest2.Min *= (double)rate;
				MinMax<double> head = val.Head;
				head.Max *= (double)rate;
				MinMax<double> head2 = val.Head;
				head2.Min *= (double)rate;
				MinMax<double> leftLeg = val.LeftLeg;
				leftLeg.Max *= (double)rate;
				MinMax<double> leftLeg2 = val.LeftLeg;
				leftLeg2.Min *= (double)rate;
				MinMax<double> leftArm = val.LeftArm;
				leftArm.Max *= (double)rate;
				MinMax<double> leftArm2 = val.LeftArm;
				leftArm2.Min *= (double)rate;
				MinMax<double> rightLeg = val.RightLeg;
				rightLeg.Max *= (double)rate;
				MinMax<double> rightLeg2 = val.RightLeg;
				rightLeg2.Min *= (double)rate;
				MinMax<double> rightArm = val.RightArm;
				rightArm.Max *= (double)rate;
				MinMax<double> rightArm2 = val.RightArm;
				rightArm2.Min *= (double)rate;
				MinMax<double> stomach = val.Stomach;
				stomach.Max *= (double)rate;
				MinMax<double> stomach2 = val.Stomach;
				stomach2.Min *= (double)rate;
			}
		}
	}

	public void MGmodBots(MGModConfig_Bot? BotSetting)
	{
		if (BotSetting == null || BotSetting.AIHealth != 1)
		{
			SetBotsHealth(BotSetting.AIHealth);
		}
		if (!BotSetting.BotSystem.BotNameAdd)
		{
			return;
		}
		List<string> jsonDataFromFile = mGUtils.GetJsonDataFromFile<List<string>>(BotSystemPathsType.PmcNamePath);
		foreach (string item in new List<string>(new global::_003C_003Ez__ReadOnlyArray<string>(new string[2] { "pmcusec", "pmcbear" })))
		{
			BotType bot = GetBot(item);
			if (!(bot == (BotType)null))
			{
				bot.FirstNames.AddRange(jsonDataFromFile);
			}
		}
	}
}
