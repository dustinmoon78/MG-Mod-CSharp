using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.traders;

public class ItemString
{
	public string _id { get; set; }

	public string _tpl { get; set; }

	public string parentId { get; set; }

	public string slotId { get; set; }

	public object? location { get; set; }

	public string? desc { get; set; }

	public Upd? upd { get; set; }
}
