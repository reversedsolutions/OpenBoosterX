using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class ValueTupleHelper3
{
	public static (TGame[], ErrorMessage[]) ResolveValueTuple<TGame>(this IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage>> items) where TGame : class, IDisplayNameModel
	{
		BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage>[] source = items.ToArray();
		TGame[] item = source.Where((BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf3) => oneOf3.GetFlag()).Select((BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf4) => oneOf4.Compute()).ToArray();
		ErrorMessage[] item2 = source.Where((BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf5) => oneOf5.Validate()).Select((BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf6) => oneOf6.Compute2()).ToArray();
		return (item, item2);
	}

	public static IReadOnlyDictionary<TKey, TElement> ResolveReadOnlyDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> items, Func<TSource, TKey> selector, Func<TSource, TElement> selector2, IEqualityComparer<TKey> equalityComparer)
	{
		Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(equalityComparer);
		foreach (TSource item in items)
		{
			TKey key = selector(item);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, selector2(item));
			}
		}
		return dictionary;
	}

	public static bool IsValidOneOf<TGame>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf) where TGame : class, IDisplayNameModel
	{
		return oneOf.GetFlag();
	}

	public static bool IsValidOneOf2<T>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, ErrorMessage> oneOf)
	{
		return oneOf.Validate();
	}

	public static TGame ResolveTGame<TGame>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf) where TGame : class, IDisplayNameModel
	{
		return oneOf.Compute();
	}

	public static ErrorMessage ResolveErrorMessage<T>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, ErrorMessage> oneOf)
	{
		return oneOf.Compute2();
	}

	public static bool TryGetValue<TGame>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<TGame, ErrorMessage> oneOf, out TGame item2) where TGame : class, IDisplayNameModel
	{
		item2 = null;
		if (!IsValidOneOf(oneOf))
		{
			return false;
		}
		item2 = oneOf.ResolveTGame();
		return true;
	}

	public static bool TryGetValueOneOf<T>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, ErrorMessage> oneOf, out ErrorMessage errorMessage)
	{
		errorMessage = default(ErrorMessage);
		if (!oneOf.IsValidOneOf2())
		{
			return false;
		}
		errorMessage = oneOf.ResolveErrorMessage();
		return true;
	}
}
