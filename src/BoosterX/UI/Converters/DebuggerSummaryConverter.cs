using System;
using System.Globalization;
using System.Windows.Data;

namespace BoosterX.UI.Converters;

public sealed class DebuggerSummaryConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (!string.IsNullOrWhiteSpace(value as string))
		{
			return "Dbgr: O";
		}
		return "Dbgr: X";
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
