using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.Custom;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class GlobalsServer(DatabaseService databaseService, ISptLogger<GlobalsServer> logger)
{
	private Globals Globals => databaseService.GetGlobals();

	public Globals GetGlobals()
	{
		return Globals;
	}

	public void AddBuff(string buffName, List<Buff> buff)
	{
		Dictionary<string, IEnumerable<Buff>> buffs = Globals.Configuration.Health.Effects.Stimulator.Buffs;
		if (!buffs.ContainsKey(buffName))
		{
			buffs.Add(buffName, buff);
		}
		else
		{
			logger.LogWithColor("针剂Buff名称：" + buffName + "重复！请更换其他Buff名称。", (LogTextColor?)LogTextColor.Cyan, (LogBackgroundColor?)null, (Exception)null);
		}
	}

	public void AddBuffs(Dictionary<string, List<Buff>> Buffs)
	{
		foreach (KeyValuePair<string, List<Buff>> Buff in Buffs)
		{
			AddBuff(Buff.Key, Buff.Value);
		}
	}

	public void MGmodGlobals(MGModConfig_Globals GlobalsSetting)
	{
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalsSetting.EscapeNoTimeLimit)
		{
			Globals.Configuration.Exp.MatchEnd.SurvivedExperienceRequirement = 0;
			Globals.Configuration.Exp.MatchEnd.SurvivedSecondsRequirement = 0;
		}
		if (GlobalsSetting.FleaMarketOpenLevel)
		{
			Globals.Configuration.RagFair.MinUserLevel = 1;
		}
		if (GlobalsSetting.TakeLimit)
		{
			Globals.Configuration.RestrictionsInRaid = Array.Empty<RestrictionsInRaid>();
		}
		if (GlobalsSetting.ScavOptimize)
		{
			Globals.Configuration.SavagePlayCooldown = 0;
			Globals.Configuration.SavagePlayCooldownNdaFree = 0.0;
			Globals.Configuration.SavagePlayCooldownDevelop = 0.0;
		}
		if (GlobalsSetting.LowTaxRate)
		{
			Globals.Configuration.RagFair.CommunityTax = 0.01f;
			Globals.Configuration.RagFair.CommunityItemTax = 0.01f;
			Globals.Configuration.RagFair.CommunityRequirementTax = 0.009999999776482582;
		}
		if (GlobalsSetting.SellNumber != 1)
		{
			foreach (MaxActiveOfferCount item in Globals.Configuration.RagFair.MaxActiveOfferCount)
			{
				item.Count *= (double)GlobalsSetting.SellNumber;
			}
		}
		if (GlobalsSetting.LoadSpeed.mode != "default")
		{
			Globals.Configuration.BaseLoadTime = GlobalsSetting.LoadSpeed.BaseLoadTime;
			Globals.Configuration.BaseUnloadTime = GlobalsSetting.LoadSpeed.BaseUnloadTime;
		}
		if (GlobalsSetting.SuperHero)
		{
			Stamina stamina = Globals.Configuration.Stamina;
			stamina.BaseRestorationRate = 50.0;
			stamina.Capacity = 2800.0;
			stamina.HandsCapacity = 2000.0;
			stamina.OxygenCapacity = 2000.0;
			stamina.OxygenRestoration = 200.0;
			Globals.Configuration.BaseLoadTime = 0.01;
			Globals.Configuration.BaseUnloadTime = 0.01;
		}
		if (GlobalsSetting.LootMultiplier.Value != 1)
		{
			Globals.Configuration.GlobalItemPriceModifier = GlobalsSetting.LootMultiplier.Value;
		}
		if (GlobalsSetting.LootMultiplier.Global != 1)
		{
			Globals.Configuration.GlobalLootChanceModifier = GlobalsSetting.LootMultiplier.Global;
			Globals.Configuration.GlobalLootChanceModifierPvE = GlobalsSetting.LootMultiplier.Global;
		}
		if (GlobalsSetting.ArmorRepairPerfect)
		{
			foreach (ArmorMaterial key in Globals.Configuration.ArmorMaterials.Keys)
			{
				Globals.Configuration.ArmorMaterials[key].MinRepairDegradation = 0.0;
				Globals.Configuration.ArmorMaterials[key].MaxRepairDegradation = 0.0;
				Globals.Configuration.ArmorMaterials[key].MinRepairKitDegradation = 0.0;
				Globals.Configuration.ArmorMaterials[key].MaxRepairKitDegradation = 0.0;
			}
		}
		if (GlobalsSetting.Buffs.BuffsArmor)
		{
			SkillsSettings skillsSettings = Globals.Configuration.SkillsSettings;
			double num = 100.0;
			skillsSettings.HeavyVests.BuffSettings.CommonBuffChanceLevelBonus = num / 100.0;
			skillsSettings.HeavyVests.BuffSettings.CommonBuffMinChanceValue = num / 100.0;
			skillsSettings.HeavyVests.BuffSettings.RareBuffChanceCoff = num / 100.0;
			skillsSettings.HeavyVests.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1.0;
			skillsSettings.HeavyVests.BuffSettings.MaxDurabilityLossToRemoveBuff = 1.0;
			skillsSettings.HeavyVests.BuffSettings.ReceivedDurabilityMaxPercent = num;
			skillsSettings.LightVests.BuffSettings.CommonBuffChanceLevelBonus = num / 100.0;
			skillsSettings.LightVests.BuffSettings.CommonBuffMinChanceValue = num / 100.0;
			skillsSettings.LightVests.BuffSettings.RareBuffChanceCoff = num / 100.0;
			skillsSettings.LightVests.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1.0;
			skillsSettings.LightVests.BuffSettings.MaxDurabilityLossToRemoveBuff = 1.0;
			skillsSettings.LightVests.BuffSettings.ReceivedDurabilityMaxPercent = num;
			skillsSettings.Melee.BuffSettings.CommonBuffChanceLevelBonus = num / 100.0;
			skillsSettings.Melee.BuffSettings.CommonBuffMinChanceValue = num / 100.0;
			skillsSettings.Melee.BuffSettings.RareBuffChanceCoff = num / 100.0;
			skillsSettings.Melee.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1.0;
			skillsSettings.Melee.BuffSettings.MaxDurabilityLossToRemoveBuff = 1.0;
			skillsSettings.Melee.BuffSettings.ReceivedDurabilityMaxPercent = num;
			Globals.Configuration.RepairSettings.MinimumLevelToApplyBuff = 0.0;
		}
		if (GlobalsSetting.Buffs.BuffsWeapon)
		{
			SkillsSettings skillsSettings2 = Globals.Configuration.SkillsSettings;
			double num2 = 100.0;
			skillsSettings2.WeaponTreatment.BuffSettings.CommonBuffMinChanceValue = num2 / 100.0;
			skillsSettings2.WeaponTreatment.BuffSettings.CommonBuffChanceLevelBonus = num2 / 100.0;
			skillsSettings2.WeaponTreatment.BuffSettings.CurrentDurabilityLossToRemoveBuff = 1.0;
			skillsSettings2.WeaponTreatment.BuffSettings.MaxDurabilityLossToRemoveBuff = 1.0;
			skillsSettings2.WeaponTreatment.BuffSettings.RareBuffChanceCoff = num2 / 100.0;
			skillsSettings2.WeaponTreatment.BuffSettings.ReceivedDurabilityMaxPercent = num2;
			skillsSettings2.WeaponTreatment.SkillPointsPerRepair = 5000.0;
			Globals.Configuration.RepairSettings.MinimumLevelToApplyBuff = 0.0;
		}
		if (GlobalsSetting.ExpOptimize)
		{
			Globals.Configuration.SkillEnduranceWeightThreshold = 0.65;
			Globals.Configuration.SkillFatiguePerPoint = 1.0;
			Globals.Configuration.SkillFatigueReset = 0.0;
			Globals.Configuration.SkillFreshEffectiveness = 1.5;
			Globals.Configuration.SkillMinEffectiveness = 0.1;
			Globals.Configuration.SkillPointsBeforeFatigue = 5.0;
			Globals.Configuration.SkillsSettings.SkillProgressRate = 2.0;
			Globals.Configuration.SkillsSettings.WeaponSkillProgressRate = 5.0;
			Globals.Configuration.SkillsSettings.WeaponSkillRecoilBonusPerLevel = 0.1;
		}
	}
}
