using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class CoreUtility6<T> where T : Attribute
{
	private static readonly BoosterX.Core.ConcurrentDictionaryEntry<object, T> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<object, T>(JsonTypeReflector.Compute3<T>);

	public static T Compute(object value)
	{
		return _concurrentDictionaryEntry.Compute(value);
	}
}
