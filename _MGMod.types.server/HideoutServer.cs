using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Enums.Hideout;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using _MGMod.types.models.Custom;
using SPTarkov.Server.Core.Services;
using HideoutDb = SPTarkov.Server.Core.Models.Spt.Hideout.Hideout;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class HideoutServer(DatabaseService databaseService)
{
	private HideoutDb Hideout => databaseService.GetHideout();

	public HideoutDb GetHideout()
	{
		return Hideout;
	}

	private void SetConstructionTime(double value)
	{
		foreach (HideoutArea area in Hideout.Areas)
		{
			foreach (string key in area.Stages.Keys)
			{
				if (area.Stages[key].ConstructionTime != 0.0)
				{
					area.Stages[key].ConstructionTime = value;
				}
			}
		}
	}

	private void SetProductionTime(double value)
	{
		foreach (HideoutProduction recipe in Hideout.Production.Recipes)
		{
			if (recipe.ProductionTime != 0.0)
			{
				recipe.ProductionTime = value;
			}
		}
	}

	private void SetScavecaseTime(double value)
	{
		foreach (ScavRecipe scavRecipe in Hideout.Production.ScavRecipes)
		{
			if (scavRecipe.ProductionTime != 0.0)
			{
				scavRecipe.ProductionTime = value;
			}
		}
	}

	private void SetUpgradeNoLimit()
	{
		foreach (HideoutArea area in Hideout.Areas)
		{
			foreach (string key in area.Stages.Keys)
			{
				area.Stages[key].Requirements = new List<StageRequirement>();
			}
		}
	}

	private void SetBonusesLevel(int value)
	{
		int num = 5;
		List<string> list = new List<string>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<string> span = CollectionsMarshal.AsSpan(list);
		span[0] = "EnergyRegeneration";
		span[1] = "HydrationRegeneration";
		span[2] = "HealthRegeneration";
		span[3] = "MaximumEnergyReserve";
		span[4] = "StashSize";
		List<string> list2 = list;
		num = 6;
		List<string> list3 = new List<string>(num);
		CollectionsMarshal.SetCount(list3, num);
		Span<string> span2 = CollectionsMarshal.AsSpan(list3);
		span2[0] = "DebuffEndDelay";
		span2[1] = "ExperienceRate";
		span2[2] = "SkillGroupLevelingBoost";
		span2[3] = "QuestMoneyReward";
		span2[4] = "RepairWeaponBonus";
		span2[5] = "RepairArmorBonus";
		List<string> list4 = list3;
		num = 4;
		List<string> list5 = new List<string>(num);
		CollectionsMarshal.SetCount(list5, num);
		Span<string> span3 = CollectionsMarshal.AsSpan(list5);
		span3[0] = "FuelConsumption";
		span3[1] = "ScavCooldownTimer";
		span3[2] = "InsuranceReturnTime";
		span3[3] = "RagfairCommission";
		List<string> list6 = list5;
		num = 5;
		List<string> list7 = new List<string>(num);
		CollectionsMarshal.SetCount(list7, num);
		Span<string> span4 = CollectionsMarshal.AsSpan(list7);
		span4[0] = "AdditionalSlots";
		span4[1] = "UnlockWeaponModification";
		span4[2] = "UnlockWeaponRepair";
		span4[3] = "UnlockArmorRepair";
		span4[4] = "TextBonus";
		List<string> list8 = list7;
		num = 4;
		List<double> list9 = new List<double>(num);
		CollectionsMarshal.SetCount(list9, num);
		Span<double> span5 = CollectionsMarshal.AsSpan(list9);
		span5[0] = 1.0;
		span5[1] = 2.0;
		span5[2] = 5.0;
		span5[3] = 10.0;
		List<double> list10 = list9;
		num = 4;
		List<double> list11 = new List<double>(num);
		CollectionsMarshal.SetCount(list11, num);
		Span<double> span6 = CollectionsMarshal.AsSpan(list11);
		span6[0] = 0.0;
		span6[1] = 10.0;
		span6[2] = 20.0;
		span6[3] = 50.0;
		List<double> list12 = list11;
		foreach (HideoutArea area in Hideout.Areas)
		{
			foreach (string key in area.Stages.Keys)
			{
				foreach (Bonus bonuse in area.Stages[key].Bonuses)
				{
					if (list2.Contains(bonuse.Type.ToString()))
					{
						bonuse.Value *= list10[value - 1];
					}
					else if (list4.Contains(bonuse.Type.ToString()))
					{
						bonuse.Value += list12[value - 1];
					}
					else if (list6.Contains(bonuse.Type.ToString()))
					{
						bonuse.Value -= list12[value - 1];
					}
					else
					{
						list8.Contains(bonuse.Type.ToString());
					}
				}
			}
		}
	}

	private void SetNoNeedsFuel()
	{
		foreach (HideoutArea area in Hideout.Areas)
		{
			area.NeedsFuel = false;
		}
	}

	private void SetQteSucess100()
	{
		foreach (QteData item in Hideout.Qte)
		{
			foreach (QuickTimeEvent quickTimeEvent in item.QuickTimeEvents)
			{
				quickTimeEvent.Coordinates.X = 0.5f;
				quickTimeEvent.Coordinates.Y = 0.25f;
				quickTimeEvent.SuccessCoordinates.X = 0.5f;
				quickTimeEvent.SuccessCoordinates.Y = 0.25f;
				quickTimeEvent.MovementSpeed = 1f;
			}
		}
	}

	private void SetQteNoPunish()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		foreach (QteData item in Hideout.Qte)
		{
			foreach (QteEffectType key in item.Results.Keys)
			{
				item.Results[key].Energy = 0;
				item.Results[key].Hydration = 0;
				item.Results[(QteEffectType)0].RewardEffects[0].Time = 1L;
				item.Results[(QteEffectType)2].RewardEffects = new List<QteEffect>();
			}
		}
	}

	private void SetQteRewardMultiple(int value)
	{
		foreach (QteData item in Hideout.Qte)
		{
			foreach (QteEffect rewardEffect in item.Results[(QteEffectType)1].RewardEffects)
			{
				foreach (SkillLevelMultiplier levelMultiplier in rewardEffect.LevelMultipliers)
				{
					levelMultiplier.MultiplierValue *= (float)value;
				}
			}
		}
	}

	public void MGmodHideout(MGModConfig_Hideout HideoutSetting)
	{
		if (HideoutSetting.BuildTime.enable)
		{
			SetConstructionTime(HideoutSetting.BuildTime.value);
		}
		if (HideoutSetting.ProductTime.enable)
		{
			SetProductionTime(HideoutSetting.ProductTime.value);
		}
		if (HideoutSetting.ScavCaseTime.enable)
		{
			SetScavecaseTime(HideoutSetting.ScavCaseTime.value);
		}
		if (HideoutSetting.UpgradeNoLimit)
		{
			SetUpgradeNoLimit();
		}
		if (HideoutSetting.BonusesLevel.enable)
		{
			SetBonusesLevel(HideoutSetting.BonusesLevel.value);
		}
		if (HideoutSetting.NoNeedsFuel)
		{
			SetNoNeedsFuel();
		}
		if (HideoutSetting.Qte.Sucess100)
		{
			SetQteSucess100();
		}
		if (HideoutSetting.Qte.NoPunish)
		{
			SetQteNoPunish();
		}
		if (HideoutSetting.Qte.RewardMultiple.enable)
		{
			SetQteRewardMultiple(HideoutSetting.Qte.RewardMultiple.value);
		}
	}
}
