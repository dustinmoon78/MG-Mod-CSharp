using System.Collections.Generic;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.templetes;

public class CustomTraderItems
{
	public TemplateItem item { get; set; }

	public string origin { get; set; }

	public List<string>? Type { get; set; }
}
