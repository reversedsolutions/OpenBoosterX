using System;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper10
{
	internal static DateTimeOffset GetDateTimeOffset()
	{
		double value = Math.Min(BoosterXWin32.GetTickCount64(), TimeSpan.MaxValue.TotalMilliseconds);
		return DateTimeOffset.Now.Subtract(TimeSpan.FromMilliseconds(value));
	}
}
