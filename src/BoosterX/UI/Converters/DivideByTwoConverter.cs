using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace BoosterX.UI.Converters;

public sealed class DivideByTwoConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value is double num)
		{
			return num / 2.0;
		}
		return DependencyProperty.UnsetValue;
	}

	object IValueConverter.Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.Convert(value, type, obj2, formatProvider);
	}

	public object ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		return null;
	}

	object IValueConverter.ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.ConvertBack(value, type, obj2, formatProvider);
	}
}
