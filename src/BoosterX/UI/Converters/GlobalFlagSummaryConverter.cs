using System;
using System.Globalization;
using System.Windows.Data;

namespace BoosterX.UI.Converters;

public sealed class GlobalFlagSummaryConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value == null)
		{
			return "GF: X";
		}
		if (value is ulong num)
		{
			return $"GF: 0x{num:X}";
		}
		return "GF: нет";
	}

	object IValueConverter.Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.Convert(value, type, obj2, formatProvider);
	}

	public object ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		return Binding.DoNothing;
	}

	object IValueConverter.ConvertBack(object value, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.ConvertBack(value, type, obj2, formatProvider);
	}
}
