using System;

namespace BoosterX.Internal.Json;

internal static class ValidationUtils
{
	public static void ArgumentNotNull(object value, string text)
	{
		if (value == null)
		{
			throw new ArgumentNullException(text);
		}
	}
}
