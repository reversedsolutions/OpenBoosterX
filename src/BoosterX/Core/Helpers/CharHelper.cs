namespace BoosterX.Core;

internal static class CharHelper
{
	public static char[] ResolveChar(BoosterX.Core.IBoosterXService8<char> boosterXService8, int count)
	{
		if (boosterXService8 == null)
		{
			return new char[count];
		}
		return boosterXService8.Evaluate(count);
	}

	public static void ApplyBoosterXService8(BoosterX.Core.IBoosterXService8<char> boosterXService8, char[] chars)
	{
		boosterXService8?.Execute(chars);
	}

	public static char[] ResolveCharBoosterXService8(BoosterX.Core.IBoosterXService8<char> boosterXService8, int count, char[] chars)
	{
		if (boosterXService8 == null)
		{
			return new char[count];
		}
		if (chars != null)
		{
			boosterXService8.Execute(chars);
		}
		return boosterXService8.Evaluate(count);
	}
}
