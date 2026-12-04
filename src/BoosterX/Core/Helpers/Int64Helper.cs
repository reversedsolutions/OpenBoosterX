namespace BoosterX.Core;

internal static class Int64Helper
{
	internal static readonly object _syncRoot = true;

	internal static readonly object _syncRoot2 = false;

	internal static readonly object _syncRoot3 = -1;

	internal static readonly object _syncRoot4 = 0;

	internal static readonly object _syncRoot5 = 1;

	internal static readonly object _syncRoot6 = 2;

	internal static readonly object _syncRoot7 = 3;

	internal static readonly object _syncRoot8 = 4;

	internal static readonly object _syncRoot9 = 5;

	internal static readonly object _syncRoot10 = 6;

	internal static readonly object _syncRoot11 = 7;

	internal static readonly object _syncRoot12 = 8;

	internal static readonly object _syncRoot13 = -1L;

	internal static readonly object _syncRoot14 = 0L;

	internal static readonly object _syncRoot15 = 1L;

	internal static readonly object _syncRoot16 = 2L;

	internal static readonly object _syncRoot17 = 3L;

	internal static readonly object _syncRoot18 = 4L;

	internal static readonly object _syncRoot19 = 5L;

	internal static readonly object _syncRoot20 = 6L;

	internal static readonly object _syncRoot21 = 7L;

	internal static readonly object _syncRoot22 = 8L;

	internal static readonly object _syncRoot23 = double.NaN;

	internal static readonly object _syncRoot24 = double.PositiveInfinity;

	internal static readonly object _syncRoot25 = double.NegativeInfinity;

	internal static readonly object _syncRoot26 = 0.0;

	internal static readonly object _syncRoot27 = -0.0;

	internal static object Compute(bool enabled)
	{
		if (!enabled)
		{
			return _syncRoot2;
		}
		return _syncRoot;
	}

	internal static object ComputeInt32(int value)
	{
		return value switch
		{
			-1 => _syncRoot3, 
			0 => _syncRoot4, 
			1 => _syncRoot5, 
			2 => _syncRoot6, 
			3 => _syncRoot7, 
			4 => _syncRoot8, 
			5 => _syncRoot9, 
			6 => _syncRoot10, 
			7 => _syncRoot11, 
			8 => _syncRoot12, 
			_ => value, 
		};
	}

	internal static object ComputeInt64(long value)
	{
		long num = value - -1L;
		if ((ulong)num <= 9uL)
		{
			switch (num)
			{
			case 0L:
				return _syncRoot13;
			case 1L:
				return _syncRoot14;
			case 2L:
				return _syncRoot15;
			case 3L:
				return _syncRoot16;
			case 4L:
				return _syncRoot17;
			case 5L:
				return _syncRoot18;
			case 6L:
				return _syncRoot19;
			case 7L:
				return _syncRoot20;
			case 8L:
				return _syncRoot21;
			case 9L:
				return _syncRoot22;
			}
		}
		return value;
	}

	internal static object ComputeDecimal(decimal value)
	{
		return value;
	}

	internal static object ComputeDouble(double value)
	{
		if (value == 0.0)
		{
			if (!double.IsNegativeInfinity(1.0 / value))
			{
				return _syncRoot26;
			}
			return _syncRoot27;
		}
		if (double.IsInfinity(value))
		{
			if (!double.IsPositiveInfinity(value))
			{
				return _syncRoot25;
			}
			return _syncRoot24;
		}
		if (double.IsNaN(value))
		{
			return _syncRoot23;
		}
		return value;
	}
}
