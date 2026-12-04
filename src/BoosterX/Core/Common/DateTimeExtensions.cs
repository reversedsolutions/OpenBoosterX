using System;

namespace BoosterX.Core;

internal static class DateTimeExtensions
{
	public static long CalculateValue(this DateTime timestamp)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local);
		return (long)(timestamp.ToLocalTime() - dateTime).TotalSeconds;
	}

	public static DateTime ResolveDateTime(this long value)
	{
		return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Local).AddSeconds(value);
	}
}
