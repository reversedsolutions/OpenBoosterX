using System;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false)]
internal sealed class JsonObjectAttribute : JsonContainerAttribute
{
	internal JsonSerializerKind3? _jsonSerializerKind3;

	internal DefaultValueResult? _defaultValueResult;

	internal NullValueHandling? _nullValueHandling;

	public MemberSerialization MemberSerialization { get; set; }

	public JsonSerializerKind3 JsonSerializerKind3
	{
		get
		{
			return _jsonSerializerKind3.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind3 = value;
		}
	}

	public NullValueHandling NullValueHandling
	{
		get
		{
			return _nullValueHandling.GetValueOrDefault();
		}
		set
		{
			_nullValueHandling = value;
		}
	}

	public DefaultValueResult DefaultValueResult
	{
		get
		{
			return _defaultValueResult.GetValueOrDefault();
		}
		set
		{
			_defaultValueResult = value;
		}
	}

	public JsonObjectAttribute()
	{
	}

	public JsonObjectAttribute(MemberSerialization memberSerialization)
	{
		MemberSerialization = memberSerialization;
	}

	public JsonObjectAttribute(string value)
		: base(value)
	{
	}
}
