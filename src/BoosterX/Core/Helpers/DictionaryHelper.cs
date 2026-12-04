using System;
using System.Collections.Generic;

namespace BoosterX.Core;

public static class DictionaryHelper<T> where T : struct
{
	private static readonly Dictionary<string, T> _cache = ResolveDictionary(StringComparer.OrdinalIgnoreCase);

	private static Dictionary<string, T> ResolveDictionary(IEqualityComparer<string> equalityComparer)
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsEnum)
		{
			throw new InvalidOperationException(typeFromHandle.FullName + " is not an enum");
		}
		string[] names = Enum.GetNames(typeFromHandle);
		Array values = Enum.GetValues(typeFromHandle);
		Dictionary<string, T> dictionary = new Dictionary<string, T>(names.Length, equalityComparer);
		for (int i = 0; i < names.Length; i++)
		{
			dictionary[names[i]] = (T)values.GetValue(i);
		}
		return dictionary;
	}

	public static bool TryGetValue(string value, out T item2)
	{
		if (value == null)
		{
			item2 = default(T);
			return false;
		}
		return _cache.TryGetValue(value, out item2);
	}
}
