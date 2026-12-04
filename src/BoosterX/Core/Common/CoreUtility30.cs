using System;

namespace BoosterX.Core;

internal static class CoreUtility30
{
	private static readonly string _name = Guid.NewGuid().ToString("N");

	internal static string GetString()
	{
		return _name;
	}
}
