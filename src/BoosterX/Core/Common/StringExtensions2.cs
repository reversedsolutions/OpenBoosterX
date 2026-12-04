namespace BoosterX.Core;

internal static class StringExtensions2
{
	public static bool? ResolveBoolean(this string value)
	{
		if (value.IsNullOrEmptyOrLiteralNull())
		{
			return null;
		}
		if (value == "1")
		{
			return true;
		}
		if (value == "0")
		{
			return false;
		}
		return bool.Parse(value);
	}
}
