using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class DoubleExtensions
{
	private static readonly Random _random = new Random();

	public static double CalculateValue(List<double> items)
	{
		double amount = 0.0;
		items.ForEach(delegate(double value10)
		{
			if (value10 != 0.0)
			{
				amount += value10;
			}
		});
		return amount / (double)items.Count;
	}

	public static double CalculateValueDouble(List<double> items)
	{
		List<double> list = new List<double>();
		items.ForEach(delegate(double value2)
		{
			if (value2 != 0.0)
			{
				list.Add(value2);
			}
		});
		list.Sort();
		int count = list.Count;
		int num = count / 2;
		if (list.Count == 0)
		{
			return 0.0;
		}
		if (count % 2 == 0)
		{
			return (list[num] + list[num - 1]) / 2.0;
		}
		return list[num];
	}

	public static double CalculateValue2(List<double> items)
	{
		double num = 0.0;
		for (int i = 0; i < items.Count - 1; i++)
		{
			num += Math.Abs(items[i + 1] - items[i]);
		}
		return num / (double)(items.Count - 1);
	}

	public static int CalculateValueInt32(int value, int count)
	{
		lock (_random)
		{
			return _random.Next(value, count);
		}
	}

	public static bool IsValidDouble(this double? value)
	{
		if (value.HasValue && value != 0.0)
		{
			double num = Convert.ToDouble(value);
			if (num != double.NaN && !double.IsInfinity(num) && num != double.NegativeInfinity && num != double.PositiveInfinity)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public static bool IsValidDouble2(this double? value)
	{
		if (value.HasValue && !(value <= 0.0))
		{
			double num = Convert.ToDouble(value);
			if (num != double.NaN && !double.IsInfinity(num) && num != double.NegativeInfinity && num != double.PositiveInfinity)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	internal static int CalculateValueString(string value)
	{
		try
		{
			return Convert.ToInt32(value);
		}
		catch
		{
			return -1;
		}
	}

	public static double CreateDouble(List<double> items)
	{
		if (items == null || items.Count == 0)
		{
			throw new ArgumentException("The list of numbers cannot be null or empty.");
		}
		return items.Sum() / (double)items.Count;
	}

	public static double CalculateValue3(List<double> items)
	{
		if (items != null && items.Count != 0)
		{
			List<double> list = new List<double>(items);
			list.Sort();
			int count = list.Count;
			int num = count / 2;
			if (count % 2 == 0)
			{
				return (list[num] + list[num - 1]) / 2.0;
			}
			return list[num];
		}
		throw new ArgumentException("The list of numbers cannot be null or empty.");
	}

	public static double CalculateValue4(List<double> items)
	{
		if (items == null || items.Count == 0)
		{
			throw new ArgumentException("The list of numbers cannot be null or empty.");
		}
		return items.GroupBy((double value5) => value5).OrderByDescending((IGrouping<double, double> grouping6) => grouping6.Count()).ThenBy((IGrouping<double, double> grouping7) => grouping7.Key)
			.Select((IGrouping<double, double> grouping8) => grouping8.Key)
			.FirstOrDefault();
	}
}
