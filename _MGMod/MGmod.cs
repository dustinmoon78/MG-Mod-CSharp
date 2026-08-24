using System;
using System.Threading.Tasks;
using SPTarkov.Server.Core.Models.Logging;
using SPTarkov.Server.Core.Models.Utils;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers;
using _MGMod.types.services;
using _MGMod.types.utils;

namespace _MGMod;

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1)]
public class MGmod(ISptLogger<MGmod> logger, ModHelper modHelper, ConfigSettingServices configSettingServices, MGUtils mGUtils) : IOnLoad
{
	public async Task OnLoad()
	{
		try
		{
			logger.LogWithColor("[MGMod] OnLoad 触发（移植版诊断）", (LogTextColor?)LogTextColor.Green, (LogBackgroundColor?)null, (Exception)null);
			await configSettingServices.ModSetting();
			logger.LogWithColor("[MGMod] OnLoad 完成（移植版诊断）", (LogTextColor?)LogTextColor.Green, (LogBackgroundColor?)null, (Exception)null);
		}
		catch (Exception ex)
		{
			logger.LogWithColor("[MGMod] OnLoad 异常: " + ex.GetType().Name + ": " + ex.Message + "\n" + ex.StackTrace, (LogTextColor?)LogTextColor.Red, (LogBackgroundColor?)null, (Exception)null);
		}
	}
}

[Injectable(TypePriority = OnLoadOrder.PreSptModLoader + 1)]
public class PreMGmodLoad(ISptLogger<PreMGmodLoad> logger) : IOnLoad
{
	public Task OnLoad()
	{
		return Task.CompletedTask;
	}
}
