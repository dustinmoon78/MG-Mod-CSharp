using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Templates;
using SPTarkov.Server.Core.Models.Spt.Bots;
using SPTarkov.Server.Core.Models.Spt.Hideout;
using SPTarkov.Server.Core.Models.Spt.Server;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace _MGMod.types.models.EFT.templetes;

public class SuperItem : ICustomItemBuffs
{
	[CompilerGenerated]
	private MongoId _003Ctpl_003Ek__BackingField;

	public MongoId tpl
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003Ctpl_003Ek__BackingField;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003Ctpl_003Ek__BackingField = value;
		}
	}

	public SuperItems items { get; set; }

	public HandbookItem handbook { get; set; }

	public List<Item>? assort { get; set; }

	public Dictionary<string, List<Buff>>? Buffs { get; set; }
}
