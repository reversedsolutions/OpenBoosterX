using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class JsonContractHandler : ShouldSerializeService
{
	private static readonly object _syncRoot = new object();

	private static readonly CustomCharHandler _customCharHandler = new CustomCharHandler();

	private static Dictionary<BoosterX.Core.CoreRecord<Type, Type>, JsonContract> _cache;

	public JsonContractHandler()
	{
		CustomCoreController18 customCoreController = new CustomCoreController18();
		customCoreController.SetFlag(enabled: true);
		customCoreController.SetFlag2(enabled: true);
		base.CoreController18 = customCoreController;
	}

	public override JsonContract ResolveJsonContract(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		BoosterX.Core.CoreRecord<Type, Type> key = new BoosterX.Core.CoreRecord<Type, Type>(GetType(), type);
		Dictionary<BoosterX.Core.CoreRecord<Type, Type>, JsonContract> cache = _cache;
		if (cache == null || !cache.TryGetValue(key, out var value))
		{
			value = ResolveJsonContract2(type);
			lock (_syncRoot)
			{
				cache = _cache;
				Dictionary<BoosterX.Core.CoreRecord<Type, Type>, JsonContract> obj = ((cache != null) ? new Dictionary<BoosterX.Core.CoreRecord<Type, Type>, JsonContract>(cache) : new Dictionary<BoosterX.Core.CoreRecord<Type, Type>, JsonContract>());
				obj[key] = value;
				_cache = obj;
			}
		}
		return value;
	}

	internal override CustomCharHandler GetCustomCharHandler()
	{
		return _customCharHandler;
	}
}
