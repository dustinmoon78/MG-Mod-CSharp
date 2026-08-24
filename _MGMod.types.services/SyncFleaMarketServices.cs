using System;
using SPTarkov.Server.Core.DI;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Logging;
using _MGMod.types.models.EFT.templetes;
using _MGMod.types.models.Paths;
using _MGMod.types.server;
using _MGMod.types.utils;

namespace _MGMod.types.services;

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class SyncFleaMarketServices(MGUtils mGUtils, TemplatesServer templatesServer, ConfigsServer configsServer)
{
	private PriceType? priceJson;

	public async Task Start()
	{
		configsServer.ApplyBaseFleaPrices();
		await Init();
	}

	public async Task Init()
	{
		if (!mGUtils.FileExists(Path.Combine(Paths.PriceJson.Path, Paths.PriceJson.FileName)))
		{
			DateTime dateTime = DateTime.Now.AddDays(-4.0);
			priceJson = new PriceType
			{
				date = new List<int>(3) { dateTime.Year, dateTime.Month, dateTime.Day },
				prices = templatesServer.GetPrices()
			};
		}
		else
		{
			priceJson = mGUtils.GetJsonDataFromFile<PriceType>(Paths.PriceJson);
		}
		if (priceJson == null)
		{
			return;
		}
		DateTime dateTime2 = new DateTime(priceJson.date[0], priceJson.date[1], priceJson.date[2]);
		if ((DateTime.Now - dateTime2).TotalDays < 3.0)
		{
			LoadPrice();
			return;
		}
		Log("同步数据与当前日期差距过大，正在重新同步。", LogTextColor.Cyan);
		await GetPrices();
		if (priceJson != null)
		{
			LoadPrice();
		}
	}

	private async Task GetPrices()
	{
		string[] priceUrls = GetPriceUrls();
		string[] array = priceUrls;
		foreach (string url in array)
		{
			if (await TryFetchPriceFromUrl(url))
			{
				return;
			}
		}
		Log("所有外部源均不可用，已保留本地缓存数据。", LogTextColor.Cyan);
	}

	private string[] GetPriceUrls()
	{
		return new string[2] { "https://cdn.jsdelivr.net/gh/MarecGents/MG-FleaMarket@main/res/price.json", "https://raw.githubusercontent.com/MarecGents/MG-FleaMarket/main/res/price.json" };
	}

	private async Task<bool> TryFetchPriceFromUrl(string url)
	{
		_ = 1;
		try
		{
			using HttpClientHandler handler = new HttpClientHandler
			{
				AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate),
				AllowAutoRedirect = true
			};
			using HttpClient client = new HttpClient(handler);
			client.DefaultRequestHeaders.UserAgent.TryParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
			client.Timeout = TimeSpan.FromSeconds(30L);
			using HttpResponseMessage response = await client.GetAsync(url);
			if (!response.IsSuccessStatusCode)
			{
				Log($"从 [{url}] 返回 HTTP {(int)response.StatusCode}", LogTextColor.Yellow);
				return false;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
			JsonElement rootElement = jsonDocument.RootElement;
			List<int> list = new List<int>();
			foreach (JsonElement item in rootElement.GetProperty("date").EnumerateArray())
			{
				list.Add(item.GetInt32());
			}
			Dictionary<MongoId, double> dictionary = new Dictionary<MongoId, double>();
			foreach (JsonProperty item2 in rootElement.GetProperty("prices").EnumerateObject())
			{
				if (MongoId.IsValidMongoId(item2.Name))
				{
					dictionary[(string)item2.Name] = item2.Value.GetDouble();
				}
			}
			PriceType priceType = new PriceType
			{
				date = list,
				prices = dictionary
			};
			if (priceType == null)
			{
				Log("从 [" + url + "] 获取数据格式异常。", LogTextColor.Yellow);
				return false;
			}
			priceJson = priceType;
			SavePrice();
			Log("已从 CDN 同步最新价格数据。", LogTextColor.Green);
			return true;
		}
		catch (Exception ex)
		{
			string text = ((ex.InnerException != null) ? (ex.Message + " → " + ex.InnerException.Message) : ex.Message);
			Log("从 [" + url + "] 获取失败: " + text, LogTextColor.Yellow);
			return false;
		}
	}

	private void SavePrice()
	{
		if (priceJson != null)
		{
			mGUtils.WriteFile(Path.Combine(Paths.PriceJson.Path, Paths.PriceJson.FileName), mGUtils.Serialize(priceJson));
		}
	}

	private void LoadPrice()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (priceJson == null)
		{
			return;
		}
		Dictionary<MongoId, double> prices = templatesServer.GetPrices();
		foreach (MongoId key in prices.Keys)
		{
			if (priceJson.prices.TryGetValue(key, out var value))
			{
				prices[key] = value;
			}
		}
		Log($"已同步至日期 {priceJson.date[0]}年{priceJson.date[1]}月{priceJson.date[2]}日。", LogTextColor.Yellow);
	}

	private void Log(string data, LogTextColor textColor)
	{
		mGUtils.Log("实时跳蚤", data, textColor);
	}
}
