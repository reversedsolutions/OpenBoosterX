using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TypeManager : JsonConverterJsonContract
{
	private readonly Type _type;

	private readonly bool _flag;

	private new readonly Type _targetType;

	private Type _targetType2;

	private BoosterX.Core.ParameterizedConstructor<object> _parameterizedConstructor;

	private Func<object> _factory;

	private readonly bool _flag2;

	private readonly bool _flag3;

	private bool _flag4;

	private readonly ConstructorInfo _constructorInfo;

	private BoosterX.Core.ParameterizedConstructor<object> _parameterizedConstructor2;

	private BoosterX.Core.ParameterizedConstructor<object> _parameterizedConstructor3;

	private bool _flag5;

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

	public BoosterX.Core.ParameterizedConstructor<object> ParameterizedConstructor2
	{
		get
		{
			return _parameterizedConstructor3;
		}
		set
		{
			_parameterizedConstructor3 = value;
			SetFlag(enabled: true);
		}
	}

	public TypeManager(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)2;
		_flag2 = base._value.IsArray || (base._targetType.IsValidType3() && base._targetType.GetGenericTypeDefinition().FullName == "System.Linq.EmptyPartition`1");
		bool flag;
		Type type2;
		if (GetFlag2())
		{
			_type = ReflectionUtils.ResolveType4(base.GetType());
			_isEnabled4 = true;
			_targetType = typeof(List<>).MakeGenericType(GetType());
			flag = true;
			_flag = base._value.IsArray && base.GetType().GetArrayRank() > 1;
		}
		else if (typeof(IList).IsAssignableFrom(base._targetType))
		{
			if (ReflectionUtils.TryGetValue(base._targetType, typeof(ICollection<>), out _targetType))
			{
				_type = _targetType.GetGenericArguments()[0];
			}
			else
			{
				_type = ReflectionUtils.ResolveType4(base._targetType);
			}
			if (base._targetType == typeof(IList))
			{
				base._value = typeof(List<object>);
			}
			if (GetType() != null)
			{
				_constructorInfo = CollectionHelper.ResolveConstructorInfo(base._targetType, GetType());
			}
			_isEnabled4 = ReflectionUtils.IsValidType6(base._targetType, typeof(ReadOnlyCollection<>));
			flag = true;
		}
		else if (ReflectionUtils.TryGetValue(base._targetType, typeof(ICollection<>), out _targetType))
		{
			_type = _targetType.GetGenericArguments()[0];
			if (ReflectionUtils.IsValidType4(base._targetType, typeof(ICollection<>)) || ReflectionUtils.IsValidType4(base._targetType, typeof(IList<>)))
			{
				base._value = typeof(List<>).MakeGenericType(GetType());
			}
			if (ReflectionUtils.IsValidType4(base._targetType, typeof(ISet<>)))
			{
				base._value = typeof(HashSet<>).MakeGenericType(GetType());
			}
			_constructorInfo = CollectionHelper.ResolveConstructorInfo(base._targetType, GetType());
			flag = true;
			_flag3 = true;
		}
		else if (ReflectionUtils.TryGetValue(base._targetType, typeof(IReadOnlyCollection<>), out type2))
		{
			_type = type2.GetGenericArguments()[0];
			if (ReflectionUtils.IsValidType4(base._targetType, typeof(IReadOnlyCollection<>)) || ReflectionUtils.IsValidType4(base._targetType, typeof(IReadOnlyList<>)))
			{
				base._value = typeof(ReadOnlyCollection<>).MakeGenericType(GetType());
			}
			_targetType = typeof(List<>).MakeGenericType(GetType());
			_constructorInfo = CollectionHelper.ResolveConstructorInfo(base._value, GetType());
			ApplyType(base._targetType);
			_isEnabled4 = true;
			flag = Validate();
		}
		else if (ReflectionUtils.TryGetValue(base._targetType, typeof(IEnumerable<>), out type2))
		{
			_type = type2.GetGenericArguments()[0];
			if (ReflectionUtils.IsValidType4(base.GetType(), typeof(IEnumerable<>)))
			{
				base._value = typeof(List<>).MakeGenericType(GetType());
			}
			_constructorInfo = CollectionHelper.ResolveConstructorInfo(base._targetType, GetType());
			ApplyType(base._targetType);
			if (base._targetType.IsValidType3() && base._targetType.GetGenericTypeDefinition() == typeof(IEnumerable<>))
			{
				_targetType = type2;
				_isEnabled4 = false;
				_flag3 = false;
				flag = true;
			}
			else
			{
				_targetType = typeof(List<>).MakeGenericType(GetType());
				_isEnabled4 = true;
				_flag3 = true;
				flag = Validate();
			}
		}
		else
		{
			flag = false;
			_flag3 = true;
		}
		SetFlag(flag);
		if (GetType() != null && TypeHelper.TryGetValue(base._targetType, GetType(), out var type3, out var parameterizedConstructor))
		{
			base._value = type3;
			_parameterizedConstructor2 = parameterizedConstructor;
			_isEnabled4 = true;
			SetFlag(enabled: true);
		}
	}

	public new Type GetType()
	{
		return _type;
	}

	public new bool GetFlag()
	{
		return _flag;
	}

	internal bool GetFlag2()
	{
		return _flag2;
	}

	internal bool GetFlag3()
	{
		return _flag3;
	}

	internal bool GetFlag4()
	{
		return _flag4;
	}

	private new void SetFlag(bool enabled)
	{
		_flag4 = enabled;
	}

	public bool GetFlag5()
	{
		return _flag5;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag5 = enabled;
	}

	internal bool Validate()
	{
		if (!GetFlag5() && _parameterizedConstructor2 == null)
		{
			return _constructorInfo != null;
		}
		return true;
	}

	internal IIsReadOnlyModel ResolveIIsReadOnlyModel(object value)
	{
		if (_parameterizedConstructor == null)
		{
			_targetType2 = typeof(BoosterX.Core.IsReadOnlyModel<>).MakeGenericType(GetType());
			Type type = ((ReflectionUtils.IsValidType6(_targetType, typeof(List<>)) || _targetType.GetGenericTypeDefinition() == typeof(IEnumerable<>)) ? typeof(ICollection<>).MakeGenericType(GetType()) : _targetType);
			ConstructorInfo constructor = _targetType2.GetConstructor(new Type[1] { type });
			_parameterizedConstructor = JsonTypeReflector.GetMemberInfoHandler().ResolveParameterizedConstructor(constructor);
		}
		return (IIsReadOnlyModel)_parameterizedConstructor(value);
	}

	internal IList GetList()
	{
		if (_factory == null)
		{
			Type type = ((GetFlag() || GetType() == null) ? typeof(object) : GetType());
			Type type2 = typeof(List<>).MakeGenericType(type);
			_factory = JsonTypeReflector.GetMemberInfoHandler().Compute<object>(type2);
		}
		return (IList)_factory();
	}

	private void ApplyType(Type type)
	{
		if (!Validate() && type.Name == "FSharpList`1")
		{
			IsUnionService.ApplyAssembly(type.ResolveAssembly());
			_parameterizedConstructor2 = IsUnionService.GetInstance().ResolveParameterizedConstructor(GetType());
		}
	}
}
