using System;
using System.Collections.Generic;
using System.Globalization;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class DictionaryEntry3<T, T1>
{
	private readonly IDictionary<T, T1> _cache;

	private readonly IDictionary<T1, T> _cache2;

	private readonly string _name;

	private readonly string _name2;

	public DictionaryEntry3()
		: this((IEqualityComparer<T>)EqualityComparer<T>.Default, (IEqualityComparer<T1>)EqualityComparer<T1>.Default)
	{
	}

	public DictionaryEntry3(IEqualityComparer<T> equalityComparer, IEqualityComparer<T1> equalityComparer2)
		: this(equalityComparer, equalityComparer2, "Duplicate item already exists for '{0}'.", "Duplicate item already exists for '{0}'.")
	{
	}

	public DictionaryEntry3(IEqualityComparer<T> equalityComparer, IEqualityComparer<T1> equalityComparer2, string text2, string text3)
	{
		_cache = new Dictionary<T, T1>(equalityComparer);
		_cache2 = new Dictionary<T1, T>(equalityComparer2);
		_name = text2;
		_name2 = text3;
	}

	public void AddEntry(T item, T1 item2)
	{
		if (_cache.TryGetValue(item, out var value) && !value.Equals(item2))
		{
			throw new ArgumentException(_name.FormatText(CultureInfo.InvariantCulture, item));
		}
		if (_cache2.TryGetValue(item2, out var value2) && !value2.Equals(item))
		{
			throw new ArgumentException(_name2.FormatText(CultureInfo.InvariantCulture, item2));
		}
		_cache.Add(item, item2);
		_cache2.Add(item2, item);
	}

	public bool TryGetValue(T item, out T1 item2)
	{
		return _cache.TryGetValue(item, out item2);
	}

	public bool TryGetValue2(T1 item, out T item2)
	{
		return _cache2.TryGetValue(item, out item2);
	}
}
