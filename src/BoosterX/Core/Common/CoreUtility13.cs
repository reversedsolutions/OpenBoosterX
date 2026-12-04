using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

public static class CoreUtility13
{
	public static void RunAction<T>(this IEnumerable<T> items, Action<T> callback)
	{
		items.CleanupResources(callback, (T item3) => true);
	}

	public static void CleanupResources<T>(this IEnumerable<T> items, Action<T> callback, Func<T, bool> selector)
	{
		foreach (T item in items.Where(selector))
		{
			callback(item);
		}
	}
}
