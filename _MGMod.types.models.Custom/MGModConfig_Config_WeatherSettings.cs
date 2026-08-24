using SPTarkov.Server.Core.Models.Common;

namespace _MGMod.types.models.Custom;

public class MGModConfig_Config_WeatherSettings
{
	public string mode { get; set; }

	public MGModConfig_Config_Weather clouds { get; set; }

	public MGModConfig_Config_Weather windSpeed { get; set; }

	public MinMax<double> rainIntensity { get; set; }

	public MGModConfig_Config_Weather rain { get; set; }

	public MGModConfig_Config_Weather fog { get; set; }
}
