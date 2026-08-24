using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.IO;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.EFT.traders;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class CustomItemServices(ISptLogger<CustomItemServices> logger, LocalesServer localesServer, MGUtils mGUtils, FileUtil fileUtil, JsonUtil jsonUtil, TemplatesServer templatesServer, TradersServer tradersServer, GlobalsServer globalsServer, CustomAssortServices customAssortServices)
{
	public void Start()
	{
		SuperItemsToMG();
		BroItemsToMG();
		Dictionary<string, MGItem> allItems = GetAllItems();
		Dictionary<string, MGItem> itemList = TransferMGItemsStruct(allItems);
		AddMGItemsToDB(itemList);
	}

	public Dictionary<string, MGItem> GetAllItems()
	{
		List<string> files = mGUtils.GetFiles(Paths.MGItemDB);
		Dictionary<string, MGItem> dictionary = new Dictionary<string, MGItem>();
		int num = 1;
		foreach (string item in files)
		{
			if (fileUtil.FileExists(item))
			{
				string key = fileUtil.StripExtension(item, false);
				MGItem mGItem = jsonUtil.DeserializeFromFile<MGItem>(item);
				dictionary[key] = mGItem ?? new MGItem();
			}
		}
		return dictionary;
	}

	public void SuperItemsToMG()
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[3] { "tpl", "items", "handbook" };
		List<string> files = mGUtils.GetFiles(Paths.SuperItemPath);
		foreach (string item in files)
		{
			if (!fileUtil.FileExists(item))
			{
				continue;
			}
			string text = fileUtil.StripExtension(item, false);
			SuperItem superItem = jsonUtil.DeserializeFromFile<SuperItem>(item);
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (!mGUtils.HasProp(superItem, text2) == true)
				{
					list.Add(text2);
				}
			}
			if (list.Count > 0)
			{
				logger.LogWithColor($"超模独立物品：{text}.json缺少关键属性：{string.Join(", ", list)}，请重新检查格式。", (LogTextColor?)LogTextColor.Cyan, (LogBackgroundColor?)null, (Exception)null);
				continue;
			}
			MGItem mGItem = new MGItem
			{
				items = new MGItems
				{
					newId = superItem.items._id,
					cloneId = superItem.tpl,
					_props = superItem.items._props
				},
				price = (superItem.handbook.Price ?? 1.0),
				description = new LocaleDetails
				{
					Name = (superItem.items._props.Name ?? "unKnown"),
					Description = (superItem.items._props.Description ?? "unKnown"),
					ShortName = (superItem.items._props.ShortName ?? "unKnown")
				},
				toTraderId = (string)"8ef5b2eff000000000000000",
				isSold = true,
				loyal_level = 1,
				assort = (superItem.assort ?? new List<Item>()),
				currency = Money.ROUBLES,
				Buffs = (superItem.Buffs ?? new Dictionary<string, List<Buff>>())
			};
			MongoId parentId = superItem.handbook.ParentId;
			if (parentId != (string)string.Empty || parentId != (string)(string)null)
			{
				mGItem.HandbookId = parentId;
			}
			else
			{
				mGItem.HandbookId = (string)"5b47574386f77428ca22b2f4";
			}
			string data = mGUtils.Serialize(mGItem);
			mGUtils.WriteFile(System.IO.Path.Combine(Paths.MGItemDB, text + "-Super.json"), data);
			fileUtil.DeleteFile(item);
		}
	}

	public void BroItemsToMG()
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string> { "newId", "itemTplToClone", "overrideProperties", "locales" };
		List<string> files = mGUtils.GetFiles(Paths.BrothersItemDB);
		foreach (string item in files)
		{
			if (!fileUtil.FileExists(item))
			{
				continue;
			}
			string text = fileUtil.StripExtension(item, false);
			BrothersItem brothersItem = jsonUtil.DeserializeFromFile<BrothersItem>(item);
			List<string> list2 = new List<string>();
			foreach (string item2 in list)
			{
				if (!mGUtils.HasProp(brothersItem, item2) == true)
				{
					list2.Add(item2);
				}
			}
			if (list2.Count > 0)
			{
				logger.LogWithColor($"三兄贵独立物品：{text}.json缺少关键属性：{string.Join(", ", list2)}，请重新检查格式。", (LogTextColor?)LogTextColor.Cyan, (LogBackgroundColor?)null, (Exception)null);
				continue;
			}
			MGItem mGItem = new MGItem
			{
				items = new MGItems
				{
					newId = brothersItem.newId,
					cloneId = brothersItem.itemTplToClone,
					_props = brothersItem.overrideProperties
				},
				price = (brothersItem.fleaPriceRoubles ?? 1.0),
				description = brothersItem.locales.ch,
				toTraderId = (string)"8ef5b2eff000000000000000",
				isSold = true,
				loyal_level = 1,
				assort = new List<Item>(),
				currency = Money.ROUBLES,
				Buffs = (brothersItem.Buffs ?? new Dictionary<string, List<Buff>>())
			};
			string text2 = templatesServer.FindHBItemParentId((string)brothersItem.itemTplToClone);
			if (text2 != "null")
			{
				mGItem.HandbookId = (string)text2;
			}
			else
			{
				mGItem.HandbookId = (string)"5b47574386f77428ca22b2f4";
			}
			string data = mGUtils.Serialize(mGItem);
			mGUtils.WriteFile(System.IO.Path.Combine(Paths.MGItemDB, text + "-Bro.json"), data);
			fileUtil.DeleteFile(item);
		}
	}

	public void AddMGItemsToDB(Dictionary<string, MGItem> ItemList)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (string key in ItemList.Keys)
		{
			MGItem mGItem = ItemList[key];
			(bool, List<string>) tuple = DectectMGItemKey(mGItem);
			if (tuple.Item1)
			{
				logger.LogWithColor("MG独立物品：" + key + ".json缺少关键属性：" + string.Join(", ", tuple.Item2), (LogTextColor?)LogTextColor.Yellow, (LogBackgroundColor?)null, (Exception)null);
				continue;
			}
			if (templatesServer.GetItems().Keys.Contains(mGItem.items.newId))
			{
				logger.LogWithColor("MG独立物品：" + key + ".json的newId已存在于items.json中，请修改newId。", (LogTextColor?)LogTextColor.Yellow, (LogBackgroundColor?)null, (Exception)null);
				continue;
			}
			templatesServer.AddMGItemsToDB(mGItem);
			if (mGItem.isSold == true)
			{
				CustomItemAssorts assorts = customAssortServices.CreateCustomItemAssorts(mGItem);
				tradersServer.AddAssortsToTrader(assorts);
			}
			Dictionary<string, List<Buff>>? buffs = mGItem.Buffs;
			if (buffs != null && buffs.Keys.Count > 0)
			{
				globalsServer.AddBuffs(mGItem.Buffs);
			}
			num++;
		}
		Log($"已添加{num}个独立物品。", LogTextColor.Yellow);
	}

	public Dictionary<string, MGItem> TransferMGItemsStruct(Dictionary<string, MGItem> ItemList)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string> { "Buffs", "toTraderId", "isSold", "loyal_level", "assort", "currency", "HandbookId" };
		List<object> list2 = new List<object>
		{
			new Dictionary<string, Buff>(),
			"8ef5b2eff000000000000000",
			true,
			1,
			new List<Item>(),
			Money.ROUBLES,
			"5b47574386f77428ca22b2f4"
		};
		foreach (string key in ItemList.Keys)
		{
			MGItem mGItem = ItemList[key];
			(bool, List<string>) tuple = DectectMGItemKey(mGItem);
			if (tuple.Item1)
			{
				logger.LogWithColor("MG独立物品：" + key + ".json缺少关键属性：" + string.Join(", ", tuple.Item2), (LogTextColor?)LogTextColor.Yellow, (LogBackgroundColor?)null, (Exception)null);
				continue;
			}
			if (mGItem.Buffs == null)
			{
				mGItem.Buffs = new Dictionary<string, List<Buff>>();
			}
			if (!mGItem.toTraderId.HasValue)
			{
				mGItem.toTraderId = (string)"8ef5b2eff000000000000000";
			}
			if (!mGItem.isSold.HasValue)
			{
				mGItem.isSold = true;
			}
			if (!mGItem.loyal_level.HasValue)
			{
				mGItem.loyal_level = 1;
			}
			if (mGItem.assort == null)
			{
				mGItem.assort = new List<Item>();
			}
			if (!mGItem.currency.HasValue)
			{
				mGItem.currency = Money.ROUBLES;
			}
			if (!mGItem.HandbookId.HasValue)
			{
				string text = templatesServer.FindHBItemParentId((string)mGItem.items.cloneId);
				if (text != "null")
				{
					mGItem.HandbookId = (string)text;
				}
				else
				{
					mGItem.HandbookId = (string)"5b47574386f77428ca22b2f4";
				}
			}
			string data = mGUtils.Serialize(mGItem);
			mGUtils.DeleteFile(System.IO.Path.Combine(Paths.MGItemDB, key + ".json"));
			mGUtils.WriteFile(System.IO.Path.Combine(Paths.MGItemDB, key + ".json"), data);
		}
		return ItemList;
	}

	public (MGItem A, bool B)? CreatNewKey(MGItem item, string key, object value)
	{
		if (mGUtils.HasProp(item, key) == true)
		{
			return (item, false);
		}
		bool item2 = mGUtils.SetPropValue(item, key, value);
		return (item, item2);
	}

	public (bool A, List<string> B) DectectMGItemKey(MGItem item)
	{
		string[] array = new string[3] { "items", "price", "description" };
		List<string> list = new List<string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if ((!mGUtils.HasProp(item, text)) ?? true)
			{
				list.Add(text);
			}
		}
		return (A: list.Count > 0, B: list);
	}

	private void Log(string data, LogTextColor textColor)
	{
		mGUtils.Log("独立物品", data, textColor);
	}
}
