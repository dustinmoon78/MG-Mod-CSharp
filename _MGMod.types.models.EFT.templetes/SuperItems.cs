using System.Runtime.CompilerServices;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.templetes;

public class SuperItems
{
	[CompilerGenerated]
	private MongoId _003C_id_003Ek__BackingField;

	public MongoId _id
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003C_id_003Ek__BackingField;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003C_id_003Ek__BackingField = value;
		}
	}

	public string _name { get; set; }

	public TemplateItemProperties _props { get; set; }

	public string? _parent { get; set; }

	public string? _type { get; set; }

	public string? _proto { get; set; }
}
