using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using System.Runtime.InteropServices;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using _MGMod.types.models.Custom;
using _MGMod.types.models.EFT.traders;
using SPTarkov.Server.Core.Services;
using TradersEnum = SPTarkov.Server.Core.Models.Enums.Traders;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class TradersServer(DatabaseService databaseService)
{
	private Dictionary<MongoId, Trader> Traders => databaseService.GetTraders();

	public Dictionary<MongoId, Trader> GetTraders()
	{
		return (Dictionary<MongoId, Trader>)(object)Traders;
	}

	public Trader? GetTrader(MongoId traderId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Traders.GetValueOrDefault(traderId);
	}

	public void AddAssortsToTrader(CustomItemAssorts assorts)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		if (!((Dictionary<MongoId, Trader>)(object)Traders).ContainsKey(assorts.traderId))
		{
			assorts.traderId = TradersEnum.THERAPIST;
		}
		TraderAssort assort = ((Dictionary<MongoId, Trader>)(object)Traders)[assorts.traderId].Assort;
		assort.Items.AddRange(assorts.assort);
		Item val = assorts.assort.Find((Item x) => x.ParentId == "hideout" && x.SlotId == "hideout");
		MongoId id = val.Id;
		Dictionary<MongoId, List<List<BarterScheme>>> barterScheme = assort.BarterScheme;
		int num = 1;
		List<List<BarterScheme>> list = new List<List<BarterScheme>>(num);
		CollectionsMarshal.SetCount(list, num);
		ref List<BarterScheme> reference = ref CollectionsMarshal.AsSpan(list)[0];
		int num2 = 1;
		List<BarterScheme> list2 = new List<BarterScheme>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		CollectionsMarshal.AsSpan(list2)[0] = new BarterScheme
		{
			Count = assorts.price,
			Template = assorts.currency
		};
		reference = list2;
		barterScheme[id] = list;
		assort.LoyalLevelItems[id] = assorts.loyal_level_items;
	}

	public void MGmodTraders(MGModConfig_Traders TradersSetting)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		foreach (MongoId key in ((Dictionary<MongoId, Trader>)(object)Traders).Keys)
		{
			TraderBase val = ((Dictionary<MongoId, Trader>)(object)Traders)[key].Base;
			if (!val.Insurance.Availability.HasValue || val.Insurance.Availability != true)
			{
				continue;
			}
			if (TradersSetting.InsuranceTime.enable)
			{
				val.Insurance.MinReturnHour = TradersSetting.InsuranceTime.value;
				val.Insurance.MaxReturnHour = TradersSetting.InsuranceTime.value * 2;
			}
			if (!TradersSetting.InsuranceCost.enable)
			{
				continue;
			}
			foreach (TraderLoyaltyLevel loyaltyLevel in val.LoyaltyLevels)
			{
				loyaltyLevel.InsurancePriceCoefficient = TradersSetting.InsuranceCost.value * 100.0;
			}
		}
	}
}
