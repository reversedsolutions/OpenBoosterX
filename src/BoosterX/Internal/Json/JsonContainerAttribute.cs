using System;
using BoosterX.Core;

namespace BoosterX.Internal.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
internal abstract class JsonContainerAttribute : Attribute
{
	private CoreController18 _coreController18;

	internal bool? _isEnabled;

	internal bool? _isEnabled2;

	internal JsonSerializerKind2? _jsonSerializerKind2;

	internal JsonSerializerKind8? _jsonSerializerKind8;

	private Type _targetType;

	private object[] __value;

	public string Id { get; set; }

	public string Title { get; set; }

	public string Description { get; set; }

	public Type TargetType { get; set; }

	public object[] Value { get; set; }

	public Type TargetType2
	{
		get
		{
			return _targetType;
		}
		set
		{
			_targetType = value;
			SetCoreController18(null);
		}
	}

	public object[] Value2
	{
		get
		{
			return __value;
		}
		set
		{
			__value = value;
			SetCoreController18(null);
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

	protected internal JsonContainerAttribute()
	{
	}

	protected internal JsonContainerAttribute(string value)
	{
		Id = value;
	}

	internal CoreController18 GetCoreController18()
	{
		return _coreController18;
	}

	internal void SetCoreController18(CoreController18 coreController18)
	{
		_coreController18 = coreController18;
	}
}
