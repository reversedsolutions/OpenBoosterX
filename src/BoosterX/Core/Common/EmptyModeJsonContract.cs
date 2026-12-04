using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal class EmptyModeJsonContract : JsonContract
{
	private EmptyMode _emptyMode;

	private static readonly Dictionary<Type, JsonContractKind> _cache = new Dictionary<Type, JsonContractKind>
	{
		[typeof(byte[])] = (JsonContractKind)3,
		[typeof(byte)] = (JsonContractKind)1,
		[typeof(short)] = (JsonContractKind)1,
		[typeof(int)] = (JsonContractKind)1,
		[typeof(decimal)] = (JsonContractKind)5,
		[typeof(bool)] = (JsonContractKind)9,
		[typeof(string)] = (JsonContractKind)4,
		[typeof(DateTime)] = (JsonContractKind)6,
		[typeof(DateTimeOffset)] = (JsonContractKind)7,
		[typeof(float)] = (JsonContractKind)8,
		[typeof(double)] = (JsonContractKind)8,
		[typeof(long)] = (JsonContractKind)2
	};

	public EmptyModeJsonContract(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)3;
		SetEmptyMode(JToken.ResolveEmptyMode(type));
		_isEnabled4 = true;
		if (_cache.TryGetValue(_targetType, out var value))
		{
			_jsonContractKind = value;
		}
	}

	internal EmptyMode GetEmptyMode()
	{
		return _emptyMode;
	}

	internal void SetEmptyMode(EmptyMode emptyMode)
	{
		_emptyMode = emptyMode;
	}
}
