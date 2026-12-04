namespace BoosterX.Core;

internal static class CoreUtility15
{
	private static ParentalControlOption _parentalControlOption;

	public static ParentalControlOption GetParentalControlOption()
	{
		return _parentalControlOption;
	}

	public static void SetParentalControlOption(ParentalControlOption parentalControlOption)
	{
		_parentalControlOption = parentalControlOption;
	}
}
