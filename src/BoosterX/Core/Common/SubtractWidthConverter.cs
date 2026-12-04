using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BoosterX.Core;

public sealed class SubtractWidthConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value is double num)
		{
			return Math.Max(0.0, num - 35.0);
		}
		return DependencyProperty.UnsetValue;
	}

	object IValueConverter.Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.Convert(value, type, obj2, formatProvider);
	}

	public object ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		throw new NotSupportedException();
	}

	object IValueConverter.ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.ConvertBack(value, type, obj2, formatProvider);
	}
}
