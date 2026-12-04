using System;

namespace BoosterX.Core;

internal static class DoubleHelper2
{
	internal static double CalculateValue(long value, long count)
	{
		if (value >= 1L && count >= 1L && value <= count)
		{
			if (count != 1L)
			{
				return 100.0 * (double)(count - value) / ((double)count - 1.0);
			}
			return 100.0;
		}
		throw new ArgumentOutOfRangeException("value");
	}
}
