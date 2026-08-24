using System.Runtime.CompilerServices;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace _MGMod.types.models.EFT.templetes;

public class MGItems
{
	[CompilerGenerated]
	private MongoId _003CnewId_003Ek__BackingField;

	[CompilerGenerated]
	private MongoId _003CcloneId_003Ek__BackingField;

	public MongoId newId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003CnewId_003Ek__BackingField;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003CnewId_003Ek__BackingField = value;
		}
	}

	public MongoId cloneId
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003CcloneId_003Ek__BackingField;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003CcloneId_003Ek__BackingField = value;
		}
	}

	public TemplateItemProperties _props { get; set; }
}
