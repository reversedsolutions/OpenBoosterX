using System;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
internal sealed class JsonPropertyAttribute : Attribute
{
	internal NullValueHandling? _nullValueHandling;

	internal JsonSerializerKind7? _jsonSerializerKind7;

	internal JsonSerializerKind2? _jsonSerializerKind2;

	internal JsonSerializerKind? _jsonSerializerKind;

	internal JsonSerializerKind8? _jsonSerializerKind8;

	internal bool? _isEnabled;

	internal int? _count;

	internal DefaultValueResult? _defaultValueResult;

	internal bool? _isEnabled2;

	internal JsonSerializerKind2? _jsonSerializerKind22;

	internal JsonSerializerKind8? _jsonSerializerKind82;

	public Type TargetType { get; set; }

	public object[] Value { get; set; }

	public Type TargetType2 { get; set; }

	public object[] Value2 { get; set; }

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

	public JsonSerializerKind7 DefaultValueHandling
	{
		get
		{
			return _jsonSerializerKind7.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind7 = value;
		}
	}

	public JsonSerializerKind2 JsonSerializerKind2
	{
		get
		{
			return _jsonSerializerKind2.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind2 = value;
		}
	}

	public JsonSerializerKind JsonSerializerKind
	{
		get
		{
			return _jsonSerializerKind.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind = value;
		}
	}

	public JsonSerializerKind8 JsonSerializerKind8
	{
		get
		{
			return _jsonSerializerKind8.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind8 = value;
		}
	}

	public bool IsEnabled
	{
		get
		{
			return _isEnabled.GetValueOrDefault();
		}
		set
		{
			_isEnabled = value;
		}
	}

	public int Order
	{
		get
		{
			return _count.GetValueOrDefault();
		}
		set
		{
			_count = value;
		}
	}

	public DefaultValueResult Required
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

	public string PropertyName { get; set; }

	public JsonSerializerKind2 JsonSerializerKind22
	{
		get
		{
			return _jsonSerializerKind22.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind22 = value;
		}
	}

	public JsonSerializerKind8 JsonSerializerKind82
	{
		get
		{
			return _jsonSerializerKind82.GetValueOrDefault();
		}
		set
		{
			_jsonSerializerKind82 = value;
		}
	}

	public bool IsEnabled2
	{
		get
		{
			return _isEnabled2.GetValueOrDefault();
		}
		set
		{
			_isEnabled2 = value;
		}
	}

	public JsonPropertyAttribute()
	{
	}

	public JsonPropertyAttribute(string value)
	{
		PropertyName = value;
	}
}
