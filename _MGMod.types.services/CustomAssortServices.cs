using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.EFT.traders;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class CustomAssortServices(MGUtils mGUtils, TradersServer tradersServer)
{
	public void Start()
	{
		int value = AddAssortsToTraders(GetAssorts());
		Log($"已添加{value}个独立预设。", LogTextColor.Yellow);
	}

	private Dictionary<string, CustomItemAssorts> GetAssorts()
	{
		Dictionary<string, CustomItemAssorts> dictionary = new Dictionary<string, CustomItemAssorts>();
		List<string> files = mGUtils.GetFiles(Paths.AssortItemPath);
		if (files.Count == 0)
		{
			return dictionary;
		}
		foreach (string item in files)
		{
			if (mGUtils.FileExists(item, useModePath: false))
			{
				string text = mGUtils.StripExtension(item);
				CustomItemAssorts jsonDataFromFile = mGUtils.GetJsonDataFromFile<CustomItemAssorts>(new PathType
				{
					Path = Paths.AssortItemPath,
					FileName = text + ".json"
				});
				if (jsonDataFromFile != null)
				{
					dictionary.TryAdd(text, jsonDataFromFile);
				}
			}
		}
		return dictionary;
	}

	private int AddAssortsToTraders(Dictionary<string, CustomItemAssorts> customAssorts)
	{
		int num = 0;
		foreach (KeyValuePair<string, CustomItemAssorts> customAssort in customAssorts)
		{
			tradersServer.AddAssortsToTrader(customAssort.Value);
			num++;
		}
		return num;
	}

	public CustomItemAssorts CreateCustomItemAssorts(MGItem item)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0116: Expected O, but got Unknown
		CustomItemAssorts customItemAssorts = new CustomItemAssorts
		{
			assort = new List<Item>(),
			currency = (MongoId)(((MongoId?)item.currency) ?? new MongoId((string)Money.ROUBLES)),
			loyal_level_items = (item.loyal_level ?? 1),
			price = item.price,
			traderId = (MongoId)(((MongoId?)item.toTraderId) ?? new MongoId("8ef5b2eff000000000000000"))
		};
		if (item.assort.Count > 0)
		{
			customItemAssorts.assort = FixAssort(item.assort);
		}
		else
		{
			customItemAssorts.assort = new List<Item>
			{
				new Item
				{
					Id = new MongoId(),
					Template = item.items.newId,
					ParentId = "hideout",
					SlotId = "hideout",
					Upd = new Upd
					{
						StackObjectsCount = 999999.0,
						UnlimitedCount = true
					}
				}
			};
		}
		return customItemAssorts;
	}

	public List<Item> FixAssort(List<Item> assorts)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		List<Item> list = new List<Item>(assorts);
		foreach (Item item in list)
		{
			MongoId id = item.Id;
			item.Id = mGUtils.Generate();
			list = mGUtils.ReplaceKey(list, (string)id, item.Id);
		}
		return list;
	}

	private void Log(string data, LogTextColor textColor)
	{
		mGUtils.Log("独立预设", data, textColor);
	}
}
