using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class MGModConfig_Config_Weather
{
	public string type { get; set; }

	public List<double> values { get; set; }

	public List<double> weights { get; set; }
}
