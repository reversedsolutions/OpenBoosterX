namespace BoosterX.Core;

internal static class CoreUtility
{
	public static bool TryGetValue(this IRegistry3 registry3, string text, out object obj2)
	{
		obj2 = registry3.Compute(text);
		return obj2 != null;
	}

	public static string FormatText(this IRegistry3 registry3, string text)
	{
		return (string)registry3.Compute(text);
	}

	public static bool TryGetValueIRegistry3(this IRegistry3 registry3, string text, out string text2)
	{
		text2 = null;
		if (!(registry3.Compute(text) is string text3))
		{
			return false;
		}
		text2 = text3;
		return true;
	}
}
