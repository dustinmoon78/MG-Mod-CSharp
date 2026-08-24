using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace _MGMod.types.services;

public record TestRecordJson1
{
	[JsonPropertyName("_id")]
	public virtual required string Id
	{
		get
		{
			return _id;
		}
		set
		{
			_id = ((value == null) ? null : new string(value.AsSpan()));
		}
	}

	private string _id;

	[CompilerGenerated]
	[SetsRequiredMembers]
	protected TestRecordJson1(TestRecordJson1 original)
	{
		_id = original._id;
	}
}
