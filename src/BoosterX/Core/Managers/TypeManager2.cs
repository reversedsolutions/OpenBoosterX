using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TypeManager2 : JsonConverterJsonContract
{
	private MemberSerialization _memberSerialization;

	private JsonSerializerKind3? _nullable;

	private DefaultValueResult? _defaultValueResult;

	private NullValueHandling? _nullValueHandling;

	private BoosterXCallback _boosterXCallback;

	private KeyValueEnumeratorDelegate _keyValueEnumeratorDelegate;

	internal new bool _isEnabled;

	private new bool? _isEnabled2;

	private TypeKeyedCollection _typeKeyedCollection;

	private Type _type;

	public TypeKeyedCollection TypeKeyedCollection { get; }

	public TypeKeyedCollection TypeKeyedCollection2
	{
		get
		{
			if (_typeKeyedCollection == null)
			{
				_typeKeyedCollection = new TypeKeyedCollection(base.GetType());
			}
			return _typeKeyedCollection;
		}
	}

	public BoosterX.Core.ParameterizedConstructor<object> ParameterizedConstructor { get; set; }

	internal BoosterX.Core.ParameterizedConstructor<object> ParameterizedConstructor2 { get; set; }

	public Func<string, string> String { get; set; }

	public TypeManager2(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)1;
		TypeKeyedCollection = new TypeKeyedCollection(base.GetType());
	}

	public MemberSerialization GetMemberSerialization()
	{
		return _memberSerialization;
	}

	public void SetMemberSerialization(MemberSerialization memberSerialization)
	{
		_memberSerialization = memberSerialization;
	}

	public new JsonSerializerKind3? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(JsonSerializerKind3? jsonSerializerKind3)
	{
		_nullable = jsonSerializerKind3;
	}

	public new DefaultValueResult? GetNullable2()
	{
		return _defaultValueResult;
	}

	public void SetNullableDefaultValueResult(DefaultValueResult? defaultValueResult)
	{
		_defaultValueResult = defaultValueResult;
	}

	public new NullValueHandling? GetNullable3()
	{
		return _nullValueHandling;
	}

	public void SetNullableNullValueHandling(NullValueHandling? nullValueHandling)
	{
		_nullValueHandling = nullValueHandling;
	}

	public BoosterXCallback GetBoosterXCallback()
	{
		return _boosterXCallback;
	}

	public void SetBoosterXCallback(BoosterXCallback boosterXCallback)
	{
		_boosterXCallback = boosterXCallback;
	}

	public KeyValueEnumeratorDelegate GetKeyValueEnumeratorDelegate()
	{
		return _keyValueEnumeratorDelegate;
	}

	public void SetKeyValueEnumeratorDelegate(KeyValueEnumeratorDelegate keyValueEnumeratorDelegate)
	{
		_keyValueEnumeratorDelegate = keyValueEnumeratorDelegate;
	}

	public new Type GetType()
	{
		return _type;
	}

	public void ApplyType(Type type)
	{
		_type = type;
		_isEnabled = type != null && typeof(ParentModel).IsAssignableFrom(type);
	}

	internal bool Validate()
	{
		if (!_isEnabled2.HasValue)
		{
			_isEnabled2 = false;
			if (GetNullable2().GetValueOrDefault((DefaultValueResult)0) != 0)
			{
				_isEnabled2 = true;
			}
			else
			{
				foreach (DefaultValueModel item in TypeKeyedCollection)
				{
					if (item.GetDefaultValueResult() != 0 || (item.GetNullable4() & (JsonSerializerKind7)2).GetValueOrDefault() == (JsonSerializerKind7)2)
					{
						_isEnabled2 = true;
						break;
					}
				}
			}
		}
		return _isEnabled2.GetValueOrDefault();
	}

	[SecuritySafeCritical]
	internal object Compute()
	{
		if (!JsonTypeReflector.Validate4())
		{
			throw new BoosterXException3("Insufficient permissions. Creating an uninitialized '{0}' type requires full trust.".FormatText(CultureInfo.InvariantCulture, _targetType));
		}
		return FormatterServices.GetUninitializedObject(_targetType);
	}
}
