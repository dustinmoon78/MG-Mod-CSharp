using System.Collections.Generic;
using SPTarkov.Server.Core.DI;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.EFT.locales;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class KeyClassfyServices
{
	private LocalesServer localesServer;

	private TemplatesServer templatesServer;

	private MGUtils mGUtils;

	public KeyClassfyServices(LocalesServer _localesServer, TemplatesServer _templatesServer, MGUtils _mGUtils)
	{
		localesServer = _localesServer;
		templatesServer = _templatesServer;
		mGUtils = _mGUtils;
	}

	public void Start()
	{
		Dictionary<string, string> mapHdIds = AddMapZhNameIdToHb();
		AddorChangeKeyHbParendId(mapHdIds);
		Log("已开启。", LogTextColor.Yellow);
	}

	private Dictionary<string, string> AddMapZhNameIdToHb()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		Dictionary<string, string> jsonDataFromFile = mGUtils.GetJsonDataFromFile<Dictionary<string, string>>(Paths.MapChNameJson);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		MongoId val = new MongoId();
		foreach (KeyValuePair<string, string> item in jsonDataFromFile)
		{
			val = new MongoId();
			dictionary.Add(item.Key, (string)val);
			localesServer.AddInfo(new GeneralInfo
			{
				Id = (string)val,
				Desc = item.Value
			});
			templatesServer.AddHbCategory(new HandbookCategory
			{
				Id = val,
				ParentId = (string)"5b47574386f77428ca22b342",
				Icon = "/files/handbook/icon_keys_mechanic.png",
				Color = "",
				Order = "100"
			});
		}
		return dictionary;
	}

	private void AddorChangeKeyHbParendId(Dictionary<string, string> mapHdIds)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		HashSet<MongoId> hashSet = new HashSet<MongoId>
		{
			(string)"5c518ec986f7743b68682ce2",
			(string)"5c518ed586f774119a772aee"
		};
		Dictionary<string, string> jsonDataFromFile = mGUtils.GetJsonDataFromFile<Dictionary<string, string>>(Paths.MapChNameJson);
		Dictionary<string, HashSet<MongoId>> jsonDataFromFile2 = mGUtils.GetJsonDataFromFile<Dictionary<string, HashSet<MongoId>>>(Paths.MapKeyJson);
		HashSet<MongoId> jsonDataFromFile3 = mGUtils.GetJsonDataFromFile<HashSet<MongoId>>(Paths.QuestKeyJson);
		foreach (HandbookItem item in templatesServer.GetHandbook().Items)
		{
			if (!hashSet.Contains(item.ParentId))
			{
				continue;
			}
			MongoId id = item.Id;
			foreach (var (text2, hashSet3) in jsonDataFromFile2)
			{
				if (hashSet3.Contains(id) && mapHdIds.Keys.Contains(text2))
				{
					item.ParentId = (string)mapHdIds[text2];
					ItemsDesc itemInfoByLang = localesServer.GetItemInfoByLang((string)id);
					string text3 = itemInfoByLang.Name + " " + jsonDataFromFile[text2];
					string text4 = "<color=#00cccc><b>" + jsonDataFromFile[text2] + "</b></color>\r\n" + itemInfoByLang.Description;
					if (jsonDataFromFile3.Contains(id))
					{
						text3 = "[任务]" + text3;
						text4 = "<color=#00cccc><b>[任务]</b></color>\r\n" + text4;
					}
					localesServer.SetInfo(new GeneralInfo
					{
						Id = $"{id} Name",
						Desc = text3
					});
					localesServer.SetInfo(new GeneralInfo
					{
						Id = $"{id} Description",
						Desc = text4
					});
				}
			}
		}
	}

	private void Log(string data, LogTextColor textColor)
	{
		mGUtils.Log("钥匙分类", data, textColor);
	}
}
