using System.Collections.Generic;

namespace _MGMod.types.models.Custom;

public class MGModConfig_Bot_BotSystem_BotBrain
{
	public bool enable { get; set; }

	public string type { get; set; }

	public Dictionary<string, string> customBotBrain { get; set; }
}
