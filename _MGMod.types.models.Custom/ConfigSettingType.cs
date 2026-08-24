namespace _MGMod.types.models.Custom;

public class ConfigSettingType
{
	public MGModConfig_Bot Bot { get; set; }

	public MGModConfig_Config Config { get; set; }

	public MGModConfig_Globals Globals { get; set; }

	public MGModConfig_Hideout Hideout { get; set; }

	public MGModConfig_Locations Locations { get; set; }

	public MGModConfig_Templates Templates { get; set; }

	public MGModConfig_Traders Traders { get; set; }

	public MGModConfig_MGCustom MGCustom { get; set; }

	public string saveTime { get; set; }
}
