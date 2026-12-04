using System;
using System.Collections.Concurrent;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ConcurrentDictionaryEntry<T, T1>
{
	private readonly ConcurrentDictionary<T, T1> _cache;

	private readonly Func<T, T1> _selector;

	public ConcurrentDictionaryEntry(Func<T, T1> selector)
	{
		ValidationUtils.ArgumentNotNull(selector, "creator");
		_selector = selector;
		_cache = new ConcurrentDictionary<T, T1>();
	}

	public T1 Compute(T item)
	{
		return _cache.GetOrAdd(item, _selector);
	}
}
