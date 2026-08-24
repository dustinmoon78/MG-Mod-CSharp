using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Common;

namespace _MGMod.types.services;

public record TestRecordJson2
{
	[JsonPropertyName("_id")]
	public virtual required MongoId Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _id;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			_id = (MongoId)((value == (string)(string)null) ? (string)(string)null : new MongoId((string)value));
		}
	}

	private MongoId _id;

	[CompilerGenerated]
	[SetsRequiredMembers]
	protected TestRecordJson2(TestRecordJson2 original)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		_id = original._id;
	}
}
