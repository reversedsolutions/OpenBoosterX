using System;

namespace BoosterX.Core;

internal static class UInt64Helper2
{
	public static int CalculateValue(ulong value)
	{
		if (value < 10000000000L)
		{
			if (value < 10L)
			{
				return 1;
			}
			if (value < 100L)
			{
				return 2;
			}
			if (value < 1000L)
			{
				return 3;
			}
			if (value < 10000L)
			{
				return 4;
			}
			if (value < 100000L)
			{
				return 5;
			}
			if (value < 1000000L)
			{
				return 6;
			}
			if (value < 10000000L)
			{
				return 7;
			}
			if (value < 100000000L)
			{
				return 8;
			}
			if (value < 1000000000L)
			{
				return 9;
			}
			return 10;
		}
		if (value < 100000000000L)
		{
			return 11;
		}
		if (value < 1000000000000L)
		{
			return 12;
		}
		if (value < 10000000000000L)
		{
			return 13;
		}
		if (value < 100000000000000L)
		{
			return 14;
		}
		if (value < 1000000000000000L)
		{
			return 15;
		}
		if (value < 10000000000000000L)
		{
			return 16;
		}
		if (value < 100000000000000000L)
		{
			return 17;
		}
		if (value < 1000000000000000000L)
		{
			return 18;
		}
		if (value < 10000000000000000000uL)
		{
			return 19;
		}
		return 20;
	}

	public static char ResolveChar(int value)
	{
		if (value <= 9)
		{
			return (char)(value + 48);
		}
		return (char)(value - 10 + 97);
	}

	public static int? ResolveInt32(int? value, int? count)
	{
		if (!value.HasValue)
		{
			return count;
		}
		if (!count.HasValue)
		{
			return value;
		}
		return Math.Min(value.GetValueOrDefault(), count.GetValueOrDefault());
	}

	public static int? ResolveInt322(int? value, int? count)
	{
		if (!value.HasValue)
		{
			return count;
		}
		if (!count.HasValue)
		{
			return value;
		}
		return Math.Max(value.GetValueOrDefault(), count.GetValueOrDefault());
	}

	public static double? ResolveDouble(double? value, double? amount)
	{
		if (!value.HasValue)
		{
			return amount;
		}
		if (!amount.HasValue)
		{
			return value;
		}
		return Math.Max(value.GetValueOrDefault(), amount.GetValueOrDefault());
	}

	public static bool IsValidDouble(double value, double amount)
	{
		if (value == amount)
		{
			return true;
		}
		double num = (Math.Abs(value) + Math.Abs(amount) + 10.0) * 2.220446049250313E-16;
		double num2 = value - amount;
		if (0.0 - num < num2)
		{
			return num > num2;
		}
		return false;
	}
}
