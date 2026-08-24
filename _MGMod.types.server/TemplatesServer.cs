using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.Server.Core.Services;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Services.Mod;
using SPTarkov.Server.Core.Utils.Json;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.Custom;
using _MGMod.types.models.EFT.locales;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.utils;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class TemplatesServer(ISptLogger<TemplatesServer> logger, DatabaseService databaseService, LocalesServer localesServer, CustomItemService customItemService, MGUtils mGUtils)
{
	private Templates Templates => databaseService.GetTemplates();

	public Dictionary<MongoId, TemplateItem> GetItems()
	{
		return Templates.Items;
	}

	public bool IsItemExists(string ItemId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetItems().ContainsKey((string)ItemId);
	}

	public string FindItemParentIdById(string ItemId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<MongoId, TemplateItem> items = GetItems();
		if (items.ContainsKey((string)ItemId))
		{
			return items[(string)ItemId].Parent;
		}
		return "null";
	}

	public List<string> FindItemParentsIdById(string ItemId)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<MongoId, TemplateItem> items = GetItems();
		if (!items.ContainsKey((string)ItemId))
		{
			return null;
		}
		List<string> list = new List<string>();
		string text = ItemId;
		TemplateItem value;
		while (items.TryGetValue((string)text, out value))
		{
			string text2 = (string)value.Parent;
			if (string.IsNullOrEmpty(text2))
			{
				break;
			}
			list.Add(text2);
			text = text2;
		}
		return list;
	}

	public bool AddItemToDB(TemplateItem item)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<MongoId, TemplateItem> items = GetItems();
		return items.TryAdd(item.Id, item);
	}

	public void AddFilters(Dictionary<string, string> _filterList)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<MongoId, TemplateItem> items = GetItems();
		List<string> list = new List<string> { "StackSlots", "Slots", "Chambers", "Cartridges", "Grids" };
		foreach (MongoId key in items.Keys)
		{
			TemplateItemProperties val = items[key].Properties ?? null;
			if (val == (TemplateItemProperties)null)
			{
				continue;
			}
			IEnumerable<StackSlot> enumerable = val.StackSlots ?? null;
			IEnumerable<Slot> enumerable2 = val.Slots ?? null;
			IEnumerable<Slot> enumerable3 = val.Chambers ?? null;
			IEnumerable<Slot> enumerable4 = val.Cartridges ?? null;
			IEnumerable<Grid> enumerable5 = val.Grids ?? null;
			if (enumerable != null)
			{
				foreach (StackSlot item in enumerable)
				{
					if (item.Properties == (StackSlotProperties)null || item.Properties.Filters == null || !item.Properties.Filters.Any())
					{
						continue;
					}
					foreach (SlotFilter filter in item.Properties.Filters)
					{
						if (filter.Filter == null || filter.Filter.Count == 0)
						{
							continue;
						}
						foreach (KeyValuePair<string, string> _filter in _filterList)
						{
							if (filter.Filter.Contains((string)_filter.Value) && !filter.Filter.Contains((string)_filter.Key))
							{
								filter.Filter.Add((string)_filter.Key);
							}
						}
					}
				}
			}
			if (enumerable2 != null)
			{
				foreach (Slot item2 in enumerable2)
				{
					if (item2.Properties == (SlotProperties)null || item2.Properties.Filters == null || !item2.Properties.Filters.Any())
					{
						continue;
					}
					foreach (SlotFilter filter2 in item2.Properties.Filters)
					{
						if (filter2.Filter == null || filter2.Filter.Count == 0)
						{
							continue;
						}
						foreach (KeyValuePair<string, string> _filter2 in _filterList)
						{
							if (filter2.Filter.Contains((string)_filter2.Value) && !filter2.Filter.Contains((string)_filter2.Key))
							{
								filter2.Filter.Add((string)_filter2.Key);
							}
						}
					}
				}
			}
			if (enumerable3 != null)
			{
				foreach (Slot item3 in enumerable3)
				{
					if (item3.Properties == (SlotProperties)null || item3.Properties.Filters == null || !item3.Properties.Filters.Any())
					{
						continue;
					}
					foreach (SlotFilter filter3 in item3.Properties.Filters)
					{
						if (filter3.Filter == null || filter3.Filter.Count == 0)
						{
							continue;
						}
						foreach (KeyValuePair<string, string> _filter3 in _filterList)
						{
							if (filter3.Filter.Contains((string)_filter3.Value) && !filter3.Filter.Contains((string)_filter3.Key))
							{
								filter3.Filter.Add((string)_filter3.Key);
							}
						}
					}
				}
			}
			if (enumerable4 != null)
			{
				foreach (Slot item4 in enumerable4)
				{
					if (item4.Properties == (SlotProperties)null || item4.Properties.Filters == null || !item4.Properties.Filters.Any())
					{
						continue;
					}
					foreach (SlotFilter filter4 in item4.Properties.Filters)
					{
						if (filter4.Filter == null || filter4.Filter.Count == 0)
						{
							continue;
						}
						foreach (KeyValuePair<string, string> _filter4 in _filterList)
						{
							if (filter4.Filter.Contains((string)_filter4.Value) && !filter4.Filter.Contains((string)_filter4.Key))
							{
								filter4.Filter.Add((string)_filter4.Key);
							}
						}
					}
				}
			}
			if (enumerable5 == null)
			{
				continue;
			}
			foreach (Grid item5 in enumerable5)
			{
				if (item5.Properties == (GridProperties)null || item5.Properties.Filters == null || !item5.Properties.Filters.Any())
				{
					continue;
				}
				foreach (GridFilter filter5 in item5.Properties.Filters)
				{
					if (filter5.Filter == null || filter5.Filter.Count == 0)
					{
						continue;
					}
					foreach (KeyValuePair<string, string> _filter5 in _filterList)
					{
						if (filter5.Filter.Contains((string)_filter5.Value) && !filter5.Filter.Contains((string)_filter5.Key))
						{
							filter5.Filter.Add((string)_filter5.Key);
						}
					}
				}
			}
		}
	}

	public HandbookBase GetHandbook()
	{
		return Templates.Handbook;
	}

	public string FindHBItemParentId(string ItemId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		foreach (HandbookItem item in Templates.Handbook.Items)
		{
			if (item.Id == (string)ItemId)
			{
				return (string)item.ParentId;
			}
		}
		return "null";
	}

	public void AddHbCategory(HandbookCategory HbCategory)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!MongoId.IsValidMongoId((string)HbCategory.Id))
		{
			return;
		}
		if (!HbCategory.ParentId.HasValue)
		{
			Templates.Handbook.Categories.Add(HbCategory);
			return;
		}
		int num = 0;
		foreach (HandbookCategory category in Templates.Handbook.Categories)
		{
			if (category.Id == HbCategory.ParentId)
			{
				num = 1;
				break;
			}
		}
		if (num != 0)
		{
			Templates.Handbook.Categories.Add(HbCategory);
		}
	}

	public Dictionary<MongoId, double> GetPrices()
	{
		return Templates.Prices;
	}

	public Dictionary<string, ProfileSides> GetProfiles()
	{
		return Templates.Profiles;
	}

	public void AddProfile(MGProfile mGProfile)
	{
		Dictionary<string, ProfileSides> profiles = GetProfiles();
		profiles.TryAdd(mGProfile.profileName, mGProfile.profileSides);
	}

	public void AddTraderInitLoyaltyLevel(MongoId Id, int Level = 1)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, ProfileSides> profiles = GetProfiles();
		foreach (KeyValuePair<string, ProfileSides> item in profiles)
		{
			item.Value.Bear.Trader.InitialLoyaltyLevel.TryAdd(Id, Level);
			item.Value.Usec.Trader.InitialLoyaltyLevel.TryAdd(Id, Level);
		}
	}

	public Dictionary<MongoId, Quest> GetQuests()
	{
		return Templates.Quests;
	}

	public void AddCustomItem(NewItemFromCloneDetails item)
	{
		customItemService.CreateItemFromClone(item);
	}

	public void AddCustomItems(List<NewItemFromCloneDetails> itemList)
	{
		foreach (NewItemFromCloneDetails item in itemList)
		{
			AddCustomItem(item);
		}
	}

	public void AddMGItemsToDB(MGItem item)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (!IsItemExists((string)item.items.cloneId))
		{
			logger.LogWithColor($"MG独立物品id为{item.items.newId}的\"cloneId\"未能在items.json找到，无法添加到游戏中，请检查\"cloneId\"是否正确！", (LogTextColor?)LogTextColor.Cyan, (LogBackgroundColor?)null, (Exception)null);
			return;
		}
		if (!mGUtils.IsMongoId((string)item.items.newId))
		{
			logger.Warning($"MG独立物品id为{item.items.newId}的\"newId\"不符合MongoId格式，建议修改newId，否则游戏内会报错。如果你安装了解除MongoId限制的mod，请忽视此警告消息。", (Exception)null);
		}
		NewItemFromCloneDetails item2 = new NewItemFromCloneDetails
		{
			FleaPriceRoubles = item.price,
			HandbookParentId = (string)(((MongoId?)item.HandbookId) ?? (MongoId)"5b47574386f77428ca22b2f4"),
			HandbookPriceRoubles = item.price,
			ItemTplToClone = item.items.cloneId,
			Locales = new Dictionary<string, LocaleDetails> { { "ch", item.description } },
			NewId = (string)item.items.newId,
			OverrideProperties = item.items._props,
			ParentId = FindItemParentIdById((string)item.items.cloneId)
		};
		AddCustomItem(item2);
		Dictionary<string, string> filterList = new Dictionary<string, string> { 
		{
			(string)item.items.newId,
			(string)item.items.cloneId
		} };
		AddFilters(filterList);
	}

	public bool AddCustomTraderItemsToDB(CustomTraderItems item)
	{
		return AddItemToDB(item.item);
	}

	public void MGmodTemplates(MGModConfig_Templates TemplatesSetting)
	{
		MGmodServers(TemplatesSetting);
		MGmodItems(TemplatesSetting);
		MGmodQuests(TemplatesSetting);
	}

	private void MGmodItems(MGModConfig_Templates TemplatesSetting)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Expected O, but got Unknown
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Expected O, but got Unknown
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0649: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_079b: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c7: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[12]
		{
			"5656eb674bdc2d35148b457c", "5ede474b0c226a66f5402622", "5ede475b549eed7c6d5c18fb", "5ede4739e0350d05467f73e8", "5ede47405b097655935d7d16", "5ede475339ee016e8c534742", "5f0c892565703e5c461894e9", "62389aaba63f32501b1b444f", "62389ba9a63f32501b1b4451", "62389bc9423ed1685422dc57",
			"62389be94d5d474bf712e709", "635267f063651329f75a4ee8"
		};
		Dictionary<string, MGModConfig_Templates_ContainerExpands> containerExpand = TemplatesSetting.ContainerExpand;
		string[] array2 = new string[4] { "5448f39d4bdc2d0a728b4568", "5448f3a14bdc2d27728b4569", "5448f3a64bdc2d60728b456a", "5448f3ac4bdc2dce718b4569" };
		string[] array3 = new string[3] { "FirstPrimaryWeapon", "SecondPrimaryWeapon", "Holster" };
		HashSet<MongoId> hashSet = new HashSet<MongoId>
		{
			(string)"5448e5284bdc2dcb718b4567",
			(string)"5448e54d4bdc2dcc718b4568",
			(string)"57bef4c42459772e8d35a53b"
		};
		Dictionary<MongoId, TemplateItem> items = GetItems();
		foreach (KeyValuePair<MongoId, TemplateItem> item in items)
		{
			string text = (string)item.Value.Id;
			string text2 = (string)item.Value.Parent;
			TemplateItemProperties val = item.Value.Properties;
			if (text2 == "" || val == (TemplateItemProperties)null)
			{
				continue;
			}
			if (TemplatesSetting.Examined)
			{
				val.ExaminedByDefault = true;
			}
			if (text == "55d7217a4bdc2d86028b456d" && TemplatesSetting.WeaponFilter)
			{
				foreach (Slot slot in val.Slots)
				{
					if (array3.Contains(slot.Name))
					{
						slot.Properties.Filters.ElementAtOrDefault(0).Filter = new HashSet<MongoId> { (string)"5422acb9af1c889c16000029" };
					}
					else if (slot.Name == "Scabbard")
					{
						slot.Properties.Filters.ElementAtOrDefault(0).Filter = new HashSet<MongoId>
						{
							(string)"5422acb9af1c889c16000029",
							(string)"5447e1d04bdc2dff2f8b4567"
						};
					}
				}
			}
			if (text2 == "5485a8684bdc2da71d8b4567")
			{
				if (TemplatesSetting.AmmoStack != 1)
				{
					TemplateItemProperties obj = val;
					obj.StackMaxSize *= TemplatesSetting.AmmoStack;
					val.Weight = 0.0;
					int value = val.StackMaxSize ?? 60;
					if (TemplatesSetting.AmmoStack > 5)
					{
						value = 300;
					}
					if (TemplatesSetting.AmmoStack > 10)
					{
						value = 600;
					}
					if (array.Contains(text))
					{
						val.StackMinRandom = 1;
						val.StackMaxRandom = 20;
					}
					else
					{
						val.StackMinRandom = 30;
						val.StackMaxRandom = value;
					}
				}
				if (TemplatesSetting.AmmoInfo)
				{
					string text3 = "<color=#00cccc><b>肉伤：" + val.Damage + "     甲伤：" + val.ArmorDamage + "     穿甲：" + val.PenetrationPower + "     穿透率：" + val.PenetrationChanceObstacle + "     跳弹率：" + val.RicochetChance + "     碎弹率：" + val.FragmentationChance + "</b></color>\r\n";
					string desc = text3 + localesServer.GetInfoByKey(text + " Description");
					localesServer.SetInfo(new GeneralInfo
					{
						Id = text + " Description",
						Desc = desc
					});
				}
			}
			if (containerExpand.ContainsKey(text))
			{
				if (containerExpand[text].enable)
				{
					val.Grids.ElementAtOrDefault(0).Properties.CellsH = containerExpand[text].cellsH;
					val.Grids.ElementAtOrDefault(0).Properties.CellsV = containerExpand[text].cellsV;
				}
				if (containerExpand[text].Filter)
				{
					val.Grids.ElementAtOrDefault(0).Properties.Filters = new global::_003C_003Ez__ReadOnlySingleElementList<GridFilter>(new GridFilter
					{
						Filter = new HashSet<MongoId> { (string)"54009119af1c881c07000029" },
						ExcludedFilter = new HashSet<MongoId>()
					});
				}
				if (containerExpand[text].Weight)
				{
					val.Weight = 0.0;
				}
			}
			if (text2 == "5448bf274bdc2dfc2f8b456a")
			{
				if (TemplatesSetting.Safes.SizeExpand)
				{
					val.Grids.ElementAtOrDefault(0).Properties.CellsH = 6;
					val.Grids.ElementAtOrDefault(0).Properties.CellsV = 8;
				}
				if (TemplatesSetting.Safes.Filter)
				{
					val.Grids.ElementAtOrDefault(0).Properties.Filters = new global::_003C_003Ez__ReadOnlyArray<GridFilter>((GridFilter[])(object)new GridFilter[2]
					{
						new GridFilter
						{
							Filter = new HashSet<MongoId> { (string)"54009119af1c881c07000029" },
							ExcludedFilter = new HashSet<MongoId>()
						},
						new GridFilter
						{
							Filter = new HashSet<MongoId> { (string)"54009119af1c881c07000029" },
							ExcludedFilter = new HashSet<MongoId>()
						}
					});
				}
				if (TemplatesSetting.Safes.NoWeight)
				{
					val.Weight = -20.0;
				}
			}
			if (text2 == "543be5dd4bdc2deb348b4569" && TemplatesSetting.MoneyStack != 1)
			{
				TemplateItemProperties obj2 = val;
				obj2.StackMaxSize *= TemplatesSetting.MoneyStack;
				val.Weight = 0.0;
				if (text == "5449016a4bdc2d6f028b456f")
				{
					val.StackMinRandom = 1000;
					val.StackMaxRandom = 10000;
				}
				if (text == "569668774bdc2da2298b4568")
				{
					val.StackMinRandom = 100;
					val.StackMaxRandom = 500;
				}
				if (text == "5696686a4bdc2da3298b456a")
				{
					val.StackMinRandom = 100;
					val.StackMaxRandom = 500;
				}
			}
			if (text2 == "5448e53e4bdc2d60728b4567")
			{
				if (TemplatesSetting.Backpack.Filter)
				{
					val.Grids.ElementAtOrDefault(0).Properties.Filters = new global::_003C_003Ez__ReadOnlySingleElementList<GridFilter>(new GridFilter
					{
						Filter = new HashSet<MongoId> { (string)"54009119af1c881c07000029" },
						ExcludedFilter = new HashSet<MongoId>()
					});
				}
				if (TemplatesSetting.Backpack.SmallSize)
				{
					val.Width /= 2;
					val.Height /= 2;
				}
				if (TemplatesSetting.Backpack.NoBuff)
				{
					val.SpeedPenaltyPercent = 0.0;
					val.MousePenalty = 0.0;
					val.WeaponErgonomicPenalty = 0.0;
				}
				if (TemplatesSetting.Backpack.NoWeight)
				{
					val.Weight = 0.0;
				}
			}
			if (hashSet.Contains((string)text2))
			{
				if (TemplatesSetting.Armor.Filter)
				{
					val.BlocksArmorVest = false;
				}
				if (TemplatesSetting.Armor.NoBuff)
				{
					val.SpeedPenaltyPercent = 0.0;
					val.MousePenalty = 0.0;
					val.WeaponErgonomicPenalty = 0.0;
				}
				if (TemplatesSetting.Armor.NoWeight)
				{
					val.Weight = 0.0;
				}
			}
			if (text2 == "644120aa86ffbe10ee032b6f" || text2 == "65649eb40bf0ed77b8044453")
			{
				if (TemplatesSetting.EquipmentPlate.Durability != 1)
				{
					val.Durability *= (double)TemplatesSetting.EquipmentPlate.Durability;
					val.MaxDurability *= (double)TemplatesSetting.EquipmentPlate.Durability;
				}
				if (TemplatesSetting.EquipmentPlate.NoBuff)
				{
					val.SpeedPenaltyPercent = 0.0;
					val.MousePenalty = 0.0;
					val.WeaponErgonomicPenalty = 0.0;
				}
				if (TemplatesSetting.EquipmentPlate.NoWeight)
				{
					val.Weight = 0.0;
				}
			}
			if (text2 == "5a341c4086f77401f2541505")
			{
				if (TemplatesSetting.Helmet.Filter)
				{
					val.BlocksEarpiece = false;
					val.BlocksEyewear = false;
					val.BlocksFaceCover = false;
					val.ConflictingItems.Clear();
				}
				if (TemplatesSetting.Helmet.NoBuff)
				{
					val.SpeedPenaltyPercent = 0.0;
					val.MousePenalty = 0.0;
					val.WeaponErgonomicPenalty = 0.0;
				}
				if (TemplatesSetting.Helmet.NoWeight)
				{
					val.Weight = 0.0;
				}
			}
			if ((text2 == "5c164d2286f774194c5e69fa" || text2 == "5c99f98d86f7745c314214b3") && TemplatesSetting.KeysDurability)
			{
				val.MaximumNumberOfUsage = 0;
			}
			if (array2.Contains(text2) && TemplatesSetting.MedcDurability != 1)
			{
				if (val.MaxHpResource == 0)
				{
					val.MaxHpResource = 1;
				}
				TemplateItemProperties obj3 = val;
				obj3.MaxHpResource *= TemplatesSetting.MedcDurability;
				TemplateItemProperties obj4 = val;
				obj4.HpResourceRate *= (double)TemplatesSetting.MedcDurability;
			}
			if (FindItemParentsIdById(text).Contains("5422acb9af1c889c16000029"))
			{
				if (val.BaseMalfunctionChance > 0.0 && TemplatesSetting.WeaponNoLost)
				{
					val.BaseMalfunctionChance = 0.0;
					val.AllowJam = false;
					val.AllowMisfire = true;
					val.AllowOverheat = false;
					val.AllowSlide = false;
				}
				if (TemplatesSetting.WeaponRepairPerfect)
				{
					val.MaxRepairDegradation = 0.0;
					val.MaxRepairKitDegradation = 0.0;
				}
			}
			if (text2 == "5448bc234bdc2d3c308b4569" && val.Cartridges != null && TemplatesSetting.MagazineCapacity != 1)
			{
				foreach (Slot cartridge in val.Cartridges)
				{
					cartridge.MaxCount *= (double)TemplatesSetting.MagazineCapacity;
				}
			}
			if (text2 == "5a2c3a9486f774688b05e574" && TemplatesSetting.T7ThermalImaging)
			{
				TemplateItem jsonDataFromFile = mGUtils.GetJsonDataFromFile<TemplateItem>(Paths.T7Json);
				val = mGUtils.AssignNonNullProps(jsonDataFromFile.Properties, val);
			}
			if (text2 == "5d21f59b6dbe99052b54ef83" && TemplatesSetting.T7ThermalImaging)
			{
				TemplateItem jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<TemplateItem>(Paths.GPNVGJson);
				val = mGUtils.AssignNonNullProps(jsonDataFromFile2.Properties, val);
			}
		}
	}

	private void MGmodQuests(MGModConfig_Templates TemplatesSetting)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		if (TemplatesSetting.ResetFree)
		{
			RepeatableTemplates templates = Templates.RepeatableQuests.Templates;
			templates.Elimination.ChangeCost[0].Count = 0;
			templates.Completion.ChangeCost[0].Count = 0;
			templates.Exploration.ChangeCost[0].Count = 0;
			templates.Pickup.ChangeCost[0].Count = 0;
		}
		Dictionary<MongoId, Quest> quests = Templates.Quests;
		if (TemplatesSetting.QuestSystem.QuestOptimize)
		{
			foreach (MongoId key in quests.Keys)
			{
				Quest val = quests[key];
				List<QuestCondition> availableForFinish = val.Conditions.AvailableForFinish;
				foreach (QuestCondition item in availableForFinish)
				{
					item.Value = 1.0;
				}
				List<QuestCondition> availableForStart = val.Conditions.AvailableForStart;
				foreach (QuestCondition item2 in availableForStart)
				{
					item2.AvailableAfter = 0;
				}
			}
		}
		if (!TemplatesSetting.QuestSystem.Quest3X4Marker)
		{
			return;
		}
		Dictionary<MongoId, string> quest3X4Json = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, string>>(Paths.Quest3X4Json);
		Dictionary<string, LazyLoad<Dictionary<string, string>>> localesGlobal = localesServer.GetLocalesGlobal();
		foreach (string key2 in localesGlobal.Keys)
		{
			if (!localesGlobal.TryGetValue(key2, out var value))
			{
				continue;
			}
			value.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
			{
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				foreach (KeyValuePair<MongoId, string> item3 in quest3X4Json)
				{
					if (((Dictionary<string, string>)(object)localeData).TryGetValue($"{item3.Key} name", out string value2) && !string.IsNullOrEmpty(value2))
					{
						string value3 = value2 + "<color=#ff0000><b>【Road of 3X4】</b></color>";
						((Dictionary<string, string>)(object)localeData)[$"{item3.Key} name"] = value3;
					}
				}
				return localeData;
			});
		}
	}

	private void MGmodServers(MGModConfig_Templates TemplatesSetting)
	{
		if (!TemplatesSetting.PMCRoar)
		{
			return;
		}
		List<string> files = mGUtils.GetFiles(BotSystemPathsType.PmcRoarPath);
		foreach (string item in files)
		{
			string text = mGUtils.StripExtension(item) + ".json";
			string relativeFilePath = System.IO.Path.Combine(Paths.SPTServerLocalsPath, text);
			if (!mGUtils.FileExists(relativeFilePath))
			{
				continue;
			}
			PMCRoarMessageType jsonDataFromFile = mGUtils.GetJsonDataFromFile<PMCRoarMessageType>(new PathType
			{
				FileName = text,
				Path = BotSystemPathsType.PmcRoarPath
			});
			Dictionary<string, string> jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<Dictionary<string, string>>(new PathType
			{
				FileName = text,
				Path = Paths.SPTServerLocalsPath
			});
			int ModKeyStart = 100000;
			if (jsonDataFromFile?.killer != null)
			{
				foreach (string key in jsonDataFromFile.killer.Keys)
				{
					string responseKey = "pmcresponse-killer_" + key + "_";
					foreach (string item2 in jsonDataFromFile2.Keys.Where((string k) => k.StartsWith(responseKey) && int.TryParse(k.Substring(responseKey.Length), out var result) && result >= ModKeyStart).ToList())
					{
						jsonDataFromFile2.Remove(item2);
					}
					List<string> list = jsonDataFromFile.killer[key];
					int count = list.Count;
					for (int num = 0; num < count; num++)
					{
						jsonDataFromFile2.TryAdd(responseKey + (ModKeyStart + num), list[num]);
					}
				}
			}
			if (jsonDataFromFile?.victim != null)
			{
				foreach (string key2 in jsonDataFromFile.victim.Keys)
				{
					string responseKey2 = "pmcresponse-victim_" + key2 + "_";
					foreach (string item3 in jsonDataFromFile2.Keys.Where((string k) => k.StartsWith(responseKey2) && int.TryParse(k.Substring(responseKey2.Length), out var result) && result >= ModKeyStart).ToList())
					{
						jsonDataFromFile2.Remove(item3);
					}
					List<string> list2 = jsonDataFromFile.victim[key2];
					int count2 = list2.Count;
					for (int num2 = 0; num2 < count2; num2++)
					{
						jsonDataFromFile2.TryAdd(responseKey2 + (ModKeyStart + num2), list2[num2]);
					}
				}
			}
			if (jsonDataFromFile?.suffix != null)
			{
				string response_suffix_Key = "pmcresponse-suffix_";
				foreach (string item4 in jsonDataFromFile2.Keys.Where((string k) => k.StartsWith(response_suffix_Key) && int.TryParse(k.Substring(response_suffix_Key.Length), out var result) && result >= ModKeyStart).ToList())
				{
					jsonDataFromFile2.Remove(item4);
				}
				List<string> suffix = jsonDataFromFile.suffix;
				int count3 = suffix.Count;
				for (int num3 = 0; num3 < count3; num3++)
				{
					jsonDataFromFile2.TryAdd(response_suffix_Key + (num3 + ModKeyStart), suffix[num3]);
				}
			}
			mGUtils.DeleteFile(relativeFilePath);
			mGUtils.WriteFile(relativeFilePath, mGUtils.Serialize(jsonDataFromFile2));
		}
	}
}
