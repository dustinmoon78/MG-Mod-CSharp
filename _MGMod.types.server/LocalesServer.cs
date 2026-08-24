using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.Reflection;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils.Json;
using _MGMod.types.models.EFT.locales;
using SPTarkov.Server.Core.Services;

namespace _MGMod.types.server;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class LocalesServer(DatabaseService databaseService)
{
	private LocaleBase Locale => databaseService.GetLocales();

	private List<string> _itemDescList = new List<string> { "Name", "ShortName", "Description" };

	private List<string> _questDescList = new List<string> { "name", "description", "failMessageText", "successMessageText", "acceptPlayerMessage", "declinePlayerMessage", "completePlayerMessage" };

	private List<string> _traderDescList = new List<string> { "FullName", "FirstName", "Nickname", "Location", "Description" };

	public LocaleBase GetLocales()
	{
		return Locale;
	}

	public Dictionary<string, LazyLoad<Dictionary<string, string>>> GetLocalesGlobal()
	{
		return GetLocales().Global;
	}

	public string GetLocale(string lang)
	{
		Dictionary<string, string> value = GetLocalesGlobal()[lang].Value;
		if (value != null)
		{
			return ((Dictionary<string, string>)(object)value)[lang];
		}
		return "null";
	}

	public string GetInfoByKey(string key, string lang = "ch")
	{
		Dictionary<string, string> value = Locale.Global[lang].Value;
		if (((Dictionary<string, string>)(object)value).ContainsKey(key))
		{
			return ((Dictionary<string, string>)(object)value)[key];
		}
		return "";
	}

	public ItemsDesc GetItemInfoByLang(string id, string lang = "ch")
	{
		Dictionary<string, string> value = Locale.Global[lang].Value;
		ItemsDesc itemsDesc = new ItemsDesc
		{
			Name = "",
			ShortName = "",
			Description = ""
		};
		foreach (string itemDesc in _itemDescList)
		{
			string key = id + " " + itemDesc;
			if (((Dictionary<string, string>)(object)value).ContainsKey(key))
			{
				PropertyInfo property = typeof(ItemsDesc).GetProperty(itemDesc);
				if (property != null && property.CanWrite)
				{
					property.SetValue(itemsDesc, ((Dictionary<string, string>)(object)value)[key]);
				}
			}
		}
		return itemsDesc;
	}

	public string GetTraderNicknameByLang(string id, string lang = "ch")
	{
		Dictionary<string, string> value = Locale.Global[lang].Value;
		if (((Dictionary<string, string>)(object)value).ContainsKey(id + " Nickname"))
		{
			return ((Dictionary<string, string>)(object)value)[id + " Nickname"];
		}
		return "";
	}

	public void SetInfo(GeneralInfo info)
	{
		Dictionary<string, LazyLoad<Dictionary<string, string>>> global = Locale.Global;
		foreach (string key in global.Keys)
		{
			if (!global.TryGetValue(key, out var value))
			{
				continue;
			}
			value.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
			{
				if (!((Dictionary<string, string>)(object)localeData).ContainsKey(info.Id))
				{
					return localeData;
				}
				((Dictionary<string, string>)(object)localeData)[info.Id] = info.Desc;
				return localeData;
			});
		}
	}

	public void AddInfo(GeneralInfo info)
	{
		Dictionary<string, LazyLoad<Dictionary<string, string>>> global = Locale.Global;
		foreach (string key in global.Keys)
		{
			if (!global.TryGetValue(key, out var value))
			{
				continue;
			}
			value.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
			{
				if (((Dictionary<string, string>)(object)localeData).ContainsKey(info.Id))
				{
					return localeData;
				}
				((Dictionary<string, string>)(object)localeData)[info.Id] = info.Desc;
				return localeData;
			});
		}
	}

	public void AddItemInfo(ItemsInfo info)
	{
		Dictionary<string, LazyLoad<Dictionary<string, string>>> global = Locale.Global;
		foreach (string key2 in global.Keys)
		{
			foreach (string desc in _itemDescList)
			{
				if (!global.TryGetValue(key2, out var value))
				{
					continue;
				}
				value.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
				{
					string key = info.Id + " " + desc;
					if (((Dictionary<string, string>)(object)localeData).ContainsKey(info.Id + " " + desc))
					{
						return localeData;
					}
					PropertyInfo property = info.Desc.GetType().GetProperty(desc);
					if (property != null)
					{
						string value2 = property.GetValue(info.Desc)?.ToString() ?? "";
						((Dictionary<string, string>)(object)localeData)[key] = value2;
					}
					return localeData;
				});
			}
		}
	}

	public void AddQuestInfo(QuestInfo info)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, LazyLoad<Dictionary<string, string>>> global = Locale.Global;
		foreach (string key3 in global.Keys)
		{
			foreach (string desc in _questDescList)
			{
				if (!global.TryGetValue(key3, out var value))
				{
					continue;
				}
				value.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
				{
					string key2 = info.Id + " " + desc;
					if (((Dictionary<string, string>)(object)localeData).ContainsKey(info.Id + " " + desc))
					{
						return localeData;
					}
					PropertyInfo property = info.Desc.GetType().GetProperty(desc);
					if (property != null)
					{
						string value3 = property.GetValue(info.Desc)?.ToString() ?? "";
						((Dictionary<string, string>)(object)localeData)[key2] = value3;
					}
					return localeData;
				});
			}
			if (info.Desc.other == null || info.Desc.other.Keys.Count == 0)
			{
				continue;
			}
			foreach (MongoId key in info.Desc.other.Keys)
			{
				if (!global.TryGetValue(key3, out var value2))
				{
					continue;
				}
				value2.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0017: Unknown result type (might be due to invalid IL or missing references)
					//IL_0037: Unknown result type (might be due to invalid IL or missing references)
					if (((Dictionary<string, string>)(object)localeData).ContainsKey((string)key))
					{
						return localeData;
					}
					((Dictionary<string, string>)(object)localeData)[(string)key] = info.Desc.other[key];
					return localeData;
				});
			}
		}
	}

	public void AddTraderInfo(TraderInfo info)
	{
		Dictionary<string, LazyLoad<Dictionary<string, string>>> global = Locale.Global;
		foreach (string key2 in global.Keys)
		{
			foreach (string desc in _traderDescList)
			{
				if (!global.TryGetValue(key2, out var value))
				{
					continue;
				}
				value.AddTransformer((Func<Dictionary<string, string>, Dictionary<string, string>>)delegate(Dictionary<string, string>? localeData)
				{
					string key = info.Id + " " + desc;
					if (((Dictionary<string, string>)(object)localeData).ContainsKey(info.Id + " " + desc))
					{
						return localeData;
					}
					PropertyInfo property = info.Desc.GetType().GetProperty(desc);
					if (property != null)
					{
						string value2 = property.GetValue(info.Desc)?.ToString() ?? "";
						((Dictionary<string, string>)(object)localeData)[key] = value2;
					}
					return localeData;
				});
			}
		}
	}
}
