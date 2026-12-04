namespace BoosterX.Core;

public static class DoubleHelper
{
	public static int CalculateValue(int value, int count, int count2)
	{
		if (value < count)
		{
			return count;
		}
		if (value > count2)
		{
			return count2;
		}
		return value;
	}

	public static double CalculateValueDouble(double value, double amount, double amount2)
	{
		if (value < amount)
		{
			return amount;
		}
		if (value > amount2)
		{
			return amount2;
		}
		return value;
	}

	public static int CalculateValueInt32(int value, int count)
	{
		if (value <= count)
		{
			return count;
		}
		return value;
	}

	public static long CalculateValueInt64(long value, long count)
	{
		if (value <= count)
		{
			return count;
		}
		return value;
	}

	public static double CalculateValue2(double value, double amount)
	{
		if (!(value > amount))
		{
			return amount;
		}
		return value;
	}

	public static decimal ResolveDecimal(decimal value, decimal amount)
	{
		if (!(value > amount))
		{
			return amount;
		}
		return value;
	}
}
