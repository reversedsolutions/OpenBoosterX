using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TypeManager3 : JsonConverterJsonContract
{
	private readonly Type _type;

	private readonly Type _type2;

	private JsonContract _jsonContract;

	private new readonly Type _targetType;

	private Type _targetType2;

	private BoosterX.Core.ParameterizedConstructor<object> _parameterizedConstructor;

	private Func<object> _factory;

	private readonly bool _flag;

	private readonly ConstructorInfo _constructorInfo;

	private BoosterX.Core.ParameterizedConstructor<object> _parameterizedConstructor2;

	private bool _flag2;

	public Func<string, string> String { get; set; }

	internal BoosterX.Core.ParameterizedConstructor<object> ParameterizedConstructor
	{
		get
		{
			if (_parameterizedConstructor2 == null && _constructorInfo != null)
			{
				_parameterizedConstructor2 = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(_constructorInfo);
			}
			return _parameterizedConstructor2;
		}
	}

	public BoosterX.Core.ParameterizedConstructor<object> ParameterizedConstructor2 { get; set; }

	public TypeManager3(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)5;
		Type type2;
		Type type3;
		if (ReflectionUtils.TryGetValue(base._targetType, typeof(IDictionary<, >), out _targetType))
		{
			type2 = _targetType.GetGenericArguments()[0];
			type3 = _targetType.GetGenericArguments()[1];
			if (ReflectionUtils.IsValidType4(base._targetType, typeof(IDictionary<, >)))
			{
				base._value = typeof(Dictionary<, >).MakeGenericType(type2, type3);
			}
			else if (base._targetType.IsValidType3() && base._targetType.GetGenericTypeDefinition().FullName == "System.Collections.Concurrent.ConcurrentDictionary`2")
			{
				_flag = true;
			}
			_isEnabled4 = ReflectionUtils.IsValidType6(base._targetType, typeof(ReadOnlyDictionary<, >));
		}
		else if (ReflectionUtils.TryGetValue(base._targetType, typeof(IReadOnlyDictionary<, >), out _targetType))
		{
			type2 = _targetType.GetGenericArguments()[0];
			type3 = _targetType.GetGenericArguments()[1];
			if (ReflectionUtils.IsValidType4(base._targetType, typeof(IReadOnlyDictionary<, >)))
			{
				base._value = typeof(ReadOnlyDictionary<, >).MakeGenericType(type2, type3);
			}
			_isEnabled4 = true;
		}
		else
		{
			ReflectionUtils.TryResolve(base._targetType, out type2, out type3);
			if (base._targetType == typeof(IDictionary))
			{
				base._value = typeof(Dictionary<object, object>);
			}
		}
		if (type2 != null && type3 != null)
		{
			_constructorInfo = CollectionHelper.ResolveConstructorInfoType(base._value, typeof(KeyValuePair<, >).MakeGenericType(type2, type3), typeof(IDictionary<, >).MakeGenericType(type2, type3));
			if (!Validate() && base._targetType.Name == "FSharpMap`2")
			{
				IsUnionService.ApplyAssembly(base._targetType.ResolveAssembly());
				_parameterizedConstructor2 = IsUnionService.GetInstance().ResolveParameterizedConstructorType(type2, type3);
			}
		}
		if (!typeof(IDictionary).IsAssignableFrom(base._value))
		{
			_flag = true;
		}
		_type = type2;
		_type2 = type3;
		if (GetType() != null && GetType2() != null && TypeHelper.TryGetValueType(base._targetType, GetType(), GetType2(), out var type4, out var parameterizedConstructor))
		{
			base._value = type4;
			_parameterizedConstructor2 = parameterizedConstructor;
			_isEnabled4 = true;
		}
	}

	public new Type GetType()
	{
		return _type;
	}

	public Type GetType2()
	{
		return _type2;
	}

	internal new JsonContract GetJsonContract()
	{
		return _jsonContract;
	}

	internal void SetJsonContract(JsonContract jsonContract)
	{
		_jsonContract = jsonContract;
	}

	internal new bool GetFlag()
	{
		return _flag;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public new void SetFlag(bool enabled)
	{
		_flag2 = enabled;
	}

	internal bool Validate()
	{
		if (!GetFlag2() && _parameterizedConstructor2 == null)
		{
			return _constructorInfo != null;
		}
		return true;
	}

	internal IKeysModel ResolveIKeysModel(object value)
	{
		if (_parameterizedConstructor == null)
		{
			_targetType2 = typeof(BoosterX.Core.KeysModel2<, >).MakeGenericType(GetType(), GetType2());
			ConstructorInfo constructor = _targetType2.GetConstructor(new Type[1] { _targetType });
			_parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructor);
		}
		return (IKeysModel)_parameterizedConstructor(value);
	}

	internal IDictionary GetDictionary()
	{
		if (_factory == null)
		{
			Type type = typeof(Dictionary<, >).MakeGenericType(GetType() ?? typeof(object), GetType2() ?? typeof(object));
			_factory = JsonTypeReflector.GetMemberInfoHandler().Compute<object>(type);
		}
		return (IDictionary)_factory();
	}
}
