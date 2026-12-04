using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class TPrefixHelper
{
	public static bool IsValidOneOf<TPrefix>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<TPrefix, ErrorMessage> oneOf) where TPrefix : AbsolutePathManager2
	{
		return oneOf.GetFlag();
	}

	public static TPrefix ResolveTPrefix<TPrefix>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<TPrefix, ErrorMessage> oneOf) where TPrefix : AbsolutePathManager2
	{
		return oneOf.Compute();
	}

	public static bool TryGetValue<TPrefix>(this BoosterX.Modules.Common.Utils.GameFinder.OneOf<TPrefix, ErrorMessage> oneOf, out TPrefix item2) where TPrefix : AbsolutePathManager2
	{
		item2 = null;
		if (!IsValidOneOf(oneOf))
		{
			return false;
		}
		item2 = oneOf.ResolveTPrefix();
		return true;
	}
}
