using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.UI.Converters;

public sealed class OptimizationLevelBrushConverter : IValueConverter
{
	private static readonly SolidColorBrush _solidColorBrush = CreateSolidColorBrush(VisualUtils.viloeColorAsColor);

	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value is double num)
		{
			if (num <= 35.0)
			{
				return VisualUtils.redColor;
			}
			if (num <= 50.0)
			{
				return VisualUtils.yellowColor;
			}
			if (num <= 75.0)
			{
				return VisualUtils.greenColor;
			}
			if (!(num <= 90.0))
			{
				return _solidColorBrush;
			}
			return VisualUtils.mainColor;
		}
		return VisualUtils.mainColor;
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

	private static SolidColorBrush CreateSolidColorBrush(Color color)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}
}
