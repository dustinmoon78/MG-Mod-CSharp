using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class MGModConfig_MGCustom_SeasonalActivity
{
	public bool enable { get; set; }

	public Dictionary<string, bool> AcitvitiesSwitch { get; set; }

	public Dictionary<string, bool> NewActivitiesSwitch { get; set; }
}
