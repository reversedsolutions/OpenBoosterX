using System;
using System.Globalization;
using System.Windows.Data;

namespace BoosterX.UI.Converters;

public sealed class AmdPboCoreColumnsConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value is int num && num > 0)
		{
			if (num == 10)
			{
				return 5;
			}
			bool flag = num % 3 == 0;
			bool flag2 = (num & 3) == 0;
			if (flag != flag2)
			{
				return flag ? 3 : 4;
			}
			int num2 = Math.Abs((int)Math.Ceiling((double)num / 3.0) - 3);
			return (Math.Abs((int)Math.Ceiling((double)num / 4.0) - 4) <= num2) ? 4 : 3;
		}
		return 3;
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
