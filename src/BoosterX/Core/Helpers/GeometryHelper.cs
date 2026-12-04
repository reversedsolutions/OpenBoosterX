using System;
using System.Globalization;
using System.Windows.Media;

namespace BoosterX.Core;

public static class GeometryHelper
{
	public static Geometry ResolveGeometry(double value, double amount, double amount2, double amount3)
	{
		return ResolveGeometryDouble(value, amount, amount2, amount3);
	}

	private static Geometry ResolveGeometryDouble(double value, double amount, double amount2, double amount3)
	{
		if (amount2 < 0.0)
		{
			amount2 = 0.0;
		}
		double num = Math.Min(value, amount) / 2.0;
		amount2 = Math.Min(amount2, num);
		double num2 = ((amount3 < 0.0) ? 0.0 : ((amount3 > 1.0) ? 1.0 : amount3));
		amount3 = num2;
		double num3 = CalculateValueDouble(amount3, amount2, num);
		double num4 = CalculateValue2(num3);
		return Geometry.Parse(FormatText(value, amount, amount2 * num3, amount2 * num4));
	}

	private static double CalculateValue(double value, double amount)
	{
		if (value <= 0.0)
		{
			return 0.0;
		}
		double num = amount / value;
		if (num > 2.341)
		{
			return 0.0;
		}
		return (2.341 - num) / 3.0;
	}

	private static double CalculateValueDouble(double value, double amount, double amount2)
	{
		double num = CalculateValue(amount, amount2);
		double num2 = 0.447 - num;
		return 0.447 * (1.0 - value * num2);
	}

	private static double CalculateValue2(double value)
	{
		return 2.341 - value * 3.0;
	}

	private static string FormatText(double value, double amount, double amount2, double amount3)
	{
		amount2 = Math.Min(amount2, amount3);
		return string.Format(CultureInfo.InvariantCulture, "M 0,{0}\r\nC 0,{1} {1},0 {0},0\r\nL {2},0\r\nC {3},0 {4},{1} {4},{0}\r\nL {4},{5}\r\nC {4},{6} {3},{7} {2},{7}\r\nL {0},{7}\r\nC {1},{7} 0,{6} 0,{5}\r\nL 0,{0}", amount3, amount2, value - amount3, value - amount2, value, amount - amount3, amount - amount2, amount).Trim().Replace('\n', ' ');
	}
}
