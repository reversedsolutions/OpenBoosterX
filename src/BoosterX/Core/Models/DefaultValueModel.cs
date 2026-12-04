using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class DefaultValueModel
{
	internal DefaultValueResult? _defaultValueResult;

	internal bool _defaultValue;

	private object _defaultValue2;

	private bool _targetType;

	private string _text;

	internal bool _isEnabled;

	private Type _targetType2;

	private JsonContract _jsonContract;

	private Type _type;

	private int? _nullable;

	private string _text2;

	private IBoosterXService5 _boosterXService5;

	private IAttributeProvider _attributeProvider;

	private JsonConverter3 _jsonConverter3;

	private bool _flag;

	private bool _flag2;

	private bool _flag3;

	private bool _flag4;

	private bool? _nullable2;

	private NullValueHandling? _nullValueHandling;

	private JsonSerializerKind7? _nullable4;

	private JsonSerializerKind2? _nullable5;

	private JsonSerializerKind? _jsonSerializerKind;

	private JsonSerializerKind8? _nullable7;

	private JsonConverter3 _jsonConverter33;

	private bool? _nullable8;

	private JsonSerializerKind8? _nullable9;

	private JsonSerializerKind2? _nullable10;

	public Type TargetType
	{
		get
		{
			return _targetType2;
		}
		set
		{
			if (_targetType2 != value)
			{
				_targetType2 = value;
				_targetType = false;
			}
		}
	}

	public object DefaultValue
	{
		get
		{
			if (!_defaultValue)
			{
				return null;
			}
			return _defaultValue2;
		}
		set
		{
			_defaultValue = true;
			_defaultValue2 = value;
		}
	}

	public Predicate<object> Predicate { get; set; }

	public Predicate<object> Predicate2 { get; set; }

	public Predicate<object> Predicate3 { get; set; }

	public Action<object, object> Value { get; set; }

	internal JsonContract GetJsonContract()
	{
		return _jsonContract;
	}

	internal void SetJsonContract(JsonContract jsonContract)
	{
		_jsonContract = jsonContract;
	}

	public string GetText()
	{
		return _text;
	}

	public void RunAction(string value)
	{
		_text = value;
		_isEnabled = !JsonSerializerResultHelper.Validate(_text, JsonSerializerResultHelper._booleanArray3);
	}

	public new Type GetType()
	{
		return _type;
	}

	public void SetType(Type type)
	{
		_type = type;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetText(string value)
	{
		_text2 = value;
	}

	public IBoosterXService5 GetBoosterXService5()
	{
		return _boosterXService5;
	}

	public void SetBoosterXService5(IBoosterXService5 boosterXService5)
	{
		_boosterXService5 = boosterXService5;
	}

	public IAttributeProvider GetAttributeProvider()
	{
		return _attributeProvider;
	}

	public void SetAttributeProvider(IAttributeProvider attributeProvider)
	{
		_attributeProvider = attributeProvider;
	}

	public JsonConverter3 GetJsonConverter3()
	{
		return _jsonConverter3;
	}

	public void SetJsonConverter3(JsonConverter3 jsonConverter3)
	{
		_jsonConverter3 = jsonConverter3;
	}

	public JsonConverter3 GetJsonConverter32()
	{
		return GetJsonConverter3();
	}

	public void ApplyJsonConverter3(JsonConverter3 jsonConverter3)
	{
		SetJsonConverter3(jsonConverter3);
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	public bool GetFlag4()
	{
		return _flag4;
	}

	public void SetFlag3(bool enabled)
	{
		_flag4 = enabled;
	}

	internal object Compute()
	{
		if (_targetType2 == null)
		{
			return null;
		}
		if (!_defaultValue && !_targetType)
		{
			_defaultValue2 = ReflectionUtils.ComputeType(_targetType2);
			_targetType = true;
		}
		return _defaultValue2;
	}

	public DefaultValueResult GetDefaultValueResult()
	{
		return _defaultValueResult.GetValueOrDefault();
	}

	public void ApplyDefaultValueResult(DefaultValueResult defaultValueResult)
	{
		_defaultValueResult = defaultValueResult;
	}

	public bool Validate()
	{
		return _defaultValueResult.HasValue;
	}

	public bool? GetNullable2()
	{
		return _nullable2;
	}

	public void SetNullableBoolean(bool? enabled)
	{
		_nullable2 = enabled;
	}

	public NullValueHandling? GetNullable3()
	{
		return _nullValueHandling;
	}

	public void SetNullableNullValueHandling(NullValueHandling? nullValueHandling)
	{
		_nullValueHandling = nullValueHandling;
	}

	public JsonSerializerKind7? GetNullable4()
	{
		return _nullable4;
	}

	public void SetNullableJsonSerializerKind7(JsonSerializerKind7? jsonSerializerKind7)
	{
		_nullable4 = jsonSerializerKind7;
	}

	public JsonSerializerKind2? GetNullable5()
	{
		return _nullable5;
	}

	public void SetNullableJsonSerializerKind2(JsonSerializerKind2? jsonSerializerKind2)
	{
		_nullable5 = jsonSerializerKind2;
	}

	public JsonSerializerKind? GetNullable6()
	{
		return _jsonSerializerKind;
	}

	public void SetNullableJsonSerializerKind(JsonSerializerKind? jsonSerializerKind)
	{
		_jsonSerializerKind = jsonSerializerKind;
	}

	public JsonSerializerKind8? GetNullable7()
	{
		return _nullable7;
	}

	public void SetNullableJsonSerializerKind8(JsonSerializerKind8? jsonSerializerKind8)
	{
		_nullable7 = jsonSerializerKind8;
	}

	public override string ToString()
	{
		return GetText() ?? string.Empty;
	}

	public JsonConverter3 GetJsonConverter33()
	{
		return _jsonConverter33;
	}

	public void SetJsonConverter32(JsonConverter3 jsonConverter3)
	{
		_jsonConverter33 = jsonConverter3;
	}

	public bool? GetNullable8()
	{
		return _nullable8;
	}

	public void SetNullable2(bool? enabled)
	{
		_nullable8 = enabled;
	}

	public JsonSerializerKind8? GetNullable9()
	{
		return _nullable9;
	}

	public void SetNullable3(JsonSerializerKind8? jsonSerializerKind8)
	{
		_nullable9 = jsonSerializerKind8;
	}

	public JsonSerializerKind2? GetNullable10()
	{
		return _nullable10;
	}

	public void SetNullable4(JsonSerializerKind2? jsonSerializerKind2)
	{
		_nullable10 = jsonSerializerKind2;
	}

	internal void ApplyTopModel(TopModel topModel)
	{
		string text = GetText();
		if (_isEnabled)
		{
			topModel.RunAction9(text, flag: false);
		}
		else
		{
			topModel.RemoveEntry(text);
		}
	}
}
