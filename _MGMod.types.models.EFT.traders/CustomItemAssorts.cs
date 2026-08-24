using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.traders;

public class CustomItemAssorts
{
	[CompilerGenerated]
	private MongoId _003CtraderId_003Ek__BackingField;

	[CompilerGenerated]
	private MongoId _003Ccurrency_003Ek__BackingField;

	public List<Item> assort { get; set; }

	public double price { get; set; }

	public int loyal_level_items { get; set; }

	public MongoId traderId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003CtraderId_003Ek__BackingField;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003CtraderId_003Ek__BackingField = value;
		}
	}

	public MongoId currency
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003Ccurrency_003Ek__BackingField;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003Ccurrency_003Ek__BackingField = value;
		}
	}
}
