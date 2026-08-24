using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using System.IO;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Loaders;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.EFT;
using _MGMod.types.models.EFT.locales;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.EFT.traders;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class CustomTraderServices(MGUtils mGUtils, ImageRouter imageRouter, LocalesServer localesServer, ConfigsServer configsServer, TemplatesServer templatesServer, GlobalsServer globalsServer, LocationsServer locationsServer, TradersServer tradersServer)
{
	public void Start()
	{
		BundleManifest bundles = AddTraders();
		AddBundles(bundles);
	}

	public BundleManifest AddTraders()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		string[] directories = mGUtils.GetDirectories(Paths.Traders);
		BundleManifest val = new BundleManifest
		{
			Manifest = new List<BundleManifestEntry>()
		};
		string[] array = directories;
		foreach (string text in array)
		{
			if (AddTraderBaseToDB(text))
			{
				AddImageToDB(text);
				AddTraderItemsToDB(text);
				AddTraderLocalesToDB(text);
				AddTraderLocationToDB(text);
				AddTraderTemplatesToDB(text);
				AddTraderGlobalsToDB(text);
				Log("商人【" + System.IO.Path.GetFileName(text) + "】已添加。", LogTextColor.Yellow);
				BundleManifest jsonDataFromFile = mGUtils.GetJsonDataFromFile<BundleManifest>(new PathType
				{
					FileName = TraderPathsType.TraderBundles,
					Path = text
				}, useModPath: false);
				if (jsonDataFromFile.Manifest.Count > 0)
				{
					val.Manifest.AddRange(jsonDataFromFile.Manifest);
				}
			}
		}
		return val;
	}

	public void AddBundles(BundleManifest Bundles)
	{
		BundleManifest jsonDataFromFile = mGUtils.GetJsonDataFromFile<BundleManifest>(Paths.BundlesJson);
		jsonDataFromFile.Manifest.Clear();
		if (Bundles.Manifest.Count > 0)
		{
			jsonDataFromFile.Manifest.AddRange(Bundles.Manifest);
			mGUtils.DeleteFile(Paths.BundlesJson.FileName);
			mGUtils.WriteFile(Paths.BundlesJson.FileName, mGUtils.Serialize<BundleManifest>(jsonDataFromFile));
		}
	}

	public bool AddTraderBaseToDB(string traderPath)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected O, but got Unknown
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		CustomTraderInfo jsonDataFromFile = mGUtils.GetJsonDataFromFile<CustomTraderInfo>(new PathType
		{
			FileName = TraderPathsType.TraderInfo,
			Path = traderPath
		}, useModPath: false);
		int num = 0;
		if (jsonDataFromFile == null)
		{
			Log("商人" + System.IO.Path.GetFileName(traderPath) + "不存在配置文件\"traderInfo.json\"，请检查商人文件完整性。", LogTextColor.Cyan);
			num++;
		}
		Dictionary<MongoId, Trader> traders = tradersServer.GetTraders();
		if (traders.ContainsKey((string)jsonDataFromFile._id))
		{
			Log($"商人{System.IO.Path.GetFileName(traderPath)}的Id:{jsonDataFromFile._id}已存在于游戏中,请修改。", LogTextColor.Cyan);
			num++;
		}
		if (num != 0)
		{
			return false;
		}
		if (!MongoId.IsValidMongoId(jsonDataFromFile._id))
		{
			Log($"商人{jsonDataFromFile.name}的Id:{jsonDataFromFile._id}不符合MongoId格式，请酌情修改。【如果你安装了无视MongoId限制的Mod，可忽视本条消息】", LogTextColor.Cyan);
		}
		if (!jsonDataFromFile.enable)
		{
			return false;
		}
		TraderBase jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<TraderBase>(new PathType
		{
			FileName = "base.json",
			Path = Paths.TraderDB
		});
		jsonDataFromFile2.Id = (string)jsonDataFromFile._id;
		jsonDataFromFile2.Name = jsonDataFromFile.locales.FullName;
		jsonDataFromFile2.Surname = jsonDataFromFile.locales.FirstName;
		jsonDataFromFile2.Nickname = jsonDataFromFile.locales.Nickname;
		jsonDataFromFile2.Location = jsonDataFromFile.locales.Location;
		jsonDataFromFile2.Insurance.Availability = jsonDataFromFile.insurance?.enable;
		jsonDataFromFile2.Insurance.MinPayment = jsonDataFromFile.insurance?.pay;
		jsonDataFromFile2.Insurance.MinReturnHour = jsonDataFromFile.insurance?.minreturntime;
		jsonDataFromFile2.Insurance.MaxReturnHour = jsonDataFromFile.insurance?.maxreturntime;
		jsonDataFromFile2.Insurance.MaxStorageTime = jsonDataFromFile.insurance?.storageTime;
		jsonDataFromFile2.Repair.Availability = jsonDataFromFile.repair?.enable;
		jsonDataFromFile2.Repair.CurrencyCoefficient = jsonDataFromFile.repair?.coefficient;
		jsonDataFromFile2.Repair.Quality = jsonDataFromFile.repair?.quality;
		jsonDataFromFile2.Medic = jsonDataFromFile.medic;
		jsonDataFromFile2.LoyaltyLevels = jsonDataFromFile.loyaltyLevels?.range;
		jsonDataFromFile2.Discount = jsonDataFromFile.discount;
		jsonDataFromFile2.UnlockedByDefault = jsonDataFromFile.unlockedDefault;
		jsonDataFromFile2.ItemsBuy = (ItemBuyData)(((object)jsonDataFromFile.items_buy) ?? ((object)new ItemBuyData
		{
			Category = new HashSet<MongoId>
			{
				new MongoId("5448e5284bdc2dcb718b4567"),
				new MongoId("5448e54d4bdc2dcc718b4568"),
				new MongoId("5448f3a64bdc2d60728b456a"),
				new MongoId("65649eb40bf0ed77b8044453")
			},
			IdList = new HashSet<MongoId>()
		}));
		Trader val = new Trader
		{
			Assort = new TraderAssort
			{
				Items = new List<Item>(),
				BarterScheme = new Dictionary<MongoId, List<List<BarterScheme>>>(),
				LoyalLevelItems = new Dictionary<MongoId, int>()
			},
			Base = jsonDataFromFile2,
			Dialogue = new Dictionary<string, List<string>>
			{
				["insuranceStart"] = new List<string>(),
				["insuranceFound"] = new List<string>(),
				["insuranceFailed"] = new List<string>(),
				["insuranceExpired"] = new List<string>(),
				["insuranceComplete"] = new List<string>(),
				["insuranceFailedLabs"] = new List<string>()
			},
			QuestAssort = new Dictionary<string, Dictionary<MongoId, MongoId>>
			{
				["started"] = new Dictionary<MongoId, MongoId>(),
				["success"] = new Dictionary<MongoId, MongoId>(),
				["fail"] = new Dictionary<MongoId, MongoId>()
			}
		};
		Trader val2 = val;
		foreach (KeyValuePair<string, List<string>> item in val2.Dialogue)
		{
			if (jsonDataFromFile.insurance.Message.TryGetValue(item.Key, out List<string> value))
			{
				item.Value?.AddRange(value);
			}
		}
		Dictionary<string, Dictionary<string, string>> dictionary = mGUtils.GetJsonDataFromFile<Dictionary<string, Dictionary<string, string>>>(new PathType
		{
			FileName = "questassort.json",
			Path = System.IO.Path.Combine(traderPath, TraderPathsType.TraderDataPath)
		}, useModPath: false);
		TraderAssortStringId traderAssortStringId = mGUtils.GetJsonDataFromFile<TraderAssortStringId>(new PathType
		{
			FileName = "assort.json",
			Path = System.IO.Path.Combine(traderPath, TraderPathsType.TraderDataPath)
		}, useModPath: false);
		if (traderAssortStringId.items.Count > 0)
		{
			MongoId newKey = new MongoId();
			foreach (ItemString item2 in traderAssortStringId.items)
			{
				if (!mGUtils.IsMongoId(item2._id))
				{
					newKey = new MongoId();
					traderAssortStringId = mGUtils.ReplaceKey(traderAssortStringId, item2._id, newKey);
					dictionary = mGUtils.ReplaceKey(dictionary, item2._id, newKey);
				}
			}
			TraderAssort val3 = mGUtils.Deserialize<TraderAssort>(mGUtils.Serialize(traderAssortStringId));
			val2.Assort.Items.AddRange(val3.Items);
			foreach (KeyValuePair<MongoId, List<List<BarterScheme>>> item3 in val3.BarterScheme)
			{
				val2.Assort.BarterScheme.TryAdd(item3.Key, item3.Value);
			}
			foreach (KeyValuePair<MongoId, int> loyalLevelItem in val3.LoyalLevelItems)
			{
				val2.Assort.LoyalLevelItems.TryAdd(loyalLevelItem.Key, loyalLevelItem.Value);
			}
			foreach (KeyValuePair<string, Dictionary<string, string>> item4 in dictionary)
			{
				foreach (KeyValuePair<string, string> item5 in item4.Value)
				{
					val2.QuestAssort[item4.Key].TryAdd((string)item5.Key, (string)item5.Value);
				}
			}
		}
		string text = jsonDataFromFile._id + ".jpg";
		string text2 = System.IO.Path.Combine(traderPath, text);
		if (mGUtils.FileExists(text2, useModePath: false))
		{
			val2.Base.Avatar = val2.Base.Avatar.Replace("000000000000000000000000.jpg", text);
			imageRouter.AddRoute(val2.Base.Avatar.Replace(".jpg", ""), text2);
		}
		else
		{
			Log(jsonDataFromFile.name + "：混蛋，你把我的头像放哪了！快还给我！", LogTextColor.Cyan);
		}
		if (!traders.TryAdd((string)jsonDataFromFile._id, val2))
		{
			Log(jsonDataFromFile.name + "：添加失败，发生了未知错误。", LogTextColor.Cyan);
			return false;
		}
		localesServer.AddTraderInfo(new _MGMod.types.models.EFT.locales.TraderInfo
		{
			Id = jsonDataFromFile._id,
			Desc = jsonDataFromFile.locales
		});
		if (jsonDataFromFile.insurance.enable)
		{
			configsServer.AddTraderReturnChance((string)jsonDataFromFile._id, jsonDataFromFile.insurance.chance);
		}
		configsServer.AddRepeatableQuestTraderWhitelist((string)jsonDataFromFile._id, jsonDataFromFile.locales.Nickname);
		configsServer.AddTraderRagfair((string)jsonDataFromFile._id);
		configsServer.SetTradersUpdateTime(jsonDataFromFile.updateTime.Min, jsonDataFromFile.updateTime.Max, jsonDataFromFile._id, jsonDataFromFile.locales.Nickname);
		templatesServer.AddTraderInitLoyaltyLevel((string)jsonDataFromFile._id);
		return true;
	}

	public void AddImageToDB(string traderPath)
	{
		string text = System.IO.Path.Combine(traderPath, TraderPathsType.TraderQuestImagesPath);
		if (!mGUtils.DirectoryExists(text, useModePath: false))
		{
			return;
		}
		List<string> files = mGUtils.GetFiles(text);
		foreach (string item in files)
		{
			imageRouter.AddRoute("/files/quest/icon/" + mGUtils.StripExtension(item), System.IO.Path.Combine(text, item) ?? "");
		}
	}

	public void AddTraderItemsToDB(string traderPath)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string text = System.IO.Path.Combine(traderPath, TraderPathsType.TraderItemsPath);
		List<string> files = mGUtils.GetFiles(text);
		foreach (string item in files)
		{
			CustomTraderItems jsonDataFromFile = mGUtils.GetJsonDataFromFile<CustomTraderItems>(new PathType
			{
				FileName = System.IO.Path.GetFileName(item),
				Path = text
			}, useModPath: false);
			if (templatesServer.IsItemExists((string)jsonDataFromFile.item.Id))
			{
				Log($"【警告】独立商人物品【id:{jsonDataFromFile.item.Id}】已存在，请酌情修改id，本次不执行添加操作。", LogTextColor.Cyan);
			}
			if (!string.IsNullOrEmpty(jsonDataFromFile.origin) && mGUtils.IsMongoId(jsonDataFromFile.origin))
			{
				dictionary.TryAdd((string)jsonDataFromFile.item.Id, jsonDataFromFile.origin);
			}
			if (!templatesServer.AddCustomTraderItemsToDB(jsonDataFromFile))
			{
				Log($"【警告】独立商人物品【id:{jsonDataFromFile.item.Id}】添加失败，请检查物品文件是否正确。", LogTextColor.Cyan);
			}
		}
		templatesServer.AddFilters(dictionary);
	}

	public void AddTraderLocalesToDB(string traderPath)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<MongoId, ItemsDesc> jsonDataFromFile = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, ItemsDesc>>(new PathType
		{
			FileName = TraderPathsType.TraderItemDesc.FileName,
			Path = System.IO.Path.Combine(traderPath, TraderPathsType.TraderItemDesc.Path)
		}, useModPath: false);
		foreach (KeyValuePair<MongoId, ItemsDesc> item in jsonDataFromFile)
		{
			localesServer.AddItemInfo(new ItemsInfo
			{
				Id = (string)item.Key,
				Desc = item.Value
			});
		}
		Dictionary<MongoId, QuestDesc> jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, QuestDesc>>(new PathType
		{
			FileName = TraderPathsType.TraderMail.FileName,
			Path = System.IO.Path.Combine(traderPath, TraderPathsType.TraderMail.Path)
		}, useModPath: false);
		foreach (KeyValuePair<MongoId, QuestDesc> item2 in jsonDataFromFile2)
		{
			localesServer.AddQuestInfo(new QuestInfo
			{
				Id = (string)item2.Key,
				Desc = item2.Value
			});
		}
	}

	public void AddTraderLocationToDB(string traderPath)
	{
	}

	public void AddTraderTemplatesToDB(string traderPath)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		HandbookBase handbook = templatesServer.GetHandbook();
		List<HandbookItem> jsonDataFromFile = mGUtils.GetJsonDataFromFile<List<HandbookItem>>(new PathType
		{
			FileName = TraderPathsType.TraderHandbook.FileName,
			Path = System.IO.Path.Combine(traderPath, TraderPathsType.TraderHandbook.Path)
		}, useModPath: false);
		handbook.Items.AddRange(jsonDataFromFile);
		Dictionary<MongoId, Quest> quests = templatesServer.GetQuests();
		Dictionary<MongoId, Quest> jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<Dictionary<MongoId, Quest>>(new PathType
		{
			FileName = TraderPathsType.TraderQuests.FileName,
			Path = System.IO.Path.Combine(traderPath, TraderPathsType.TraderQuests.Path)
		}, useModPath: false);
		foreach (KeyValuePair<MongoId, Quest> item in jsonDataFromFile2)
		{
			quests.TryAdd(item.Key, item.Value);
		}
	}

	public void AddTraderGlobalsToDB(string traderPath)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		CustomGlobals jsonDataFromFile = mGUtils.GetJsonDataFromFile<CustomGlobals>(new PathType
		{
			FileName = TraderPathsType.TraderGlobals,
			Path = traderPath
		}, useModPath: false);
		Globals globals = globalsServer.GetGlobals();
		if (jsonDataFromFile.ItemPresets != null)
		{
			foreach (KeyValuePair<string, Preset> itemPreset in jsonDataFromFile.ItemPresets)
			{
				globals.ItemPresets.Add((string)itemPreset.Key, itemPreset.Value);
			}
		}
		if (jsonDataFromFile.Buffs != null)
		{
			Dictionary<string, List<Buff>>? buffs = jsonDataFromFile.Buffs;
			if (buffs != null && buffs.Count > 0)
			{
				globalsServer.AddBuffs(jsonDataFromFile.Buffs);
			}
		}
	}

	public void Log(string data, LogTextColor textColor)
	{
		mGUtils.Log("独立商人", data, textColor);
	}
}
