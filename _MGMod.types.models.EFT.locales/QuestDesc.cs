using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Common;

namespace _MGMod.types.models.EFT.locales;

public class QuestDesc
{
	public required string name { get; set; }

	public required string description { get; set; }

	public string? startedMessageText { get; set; }

	public string? successMessageText { get; set; }

	public string? failMessageText { get; set; }

	public string? changeQuestMessageText { get; set; }

	public string? acceptPlayerMessage { get; set; }

	public string? completePlayerMessage { get; set; }

	public string? declinePlayerMessage { get; set; }

	public Dictionary<MongoId, string>? other { get; set; }
}
