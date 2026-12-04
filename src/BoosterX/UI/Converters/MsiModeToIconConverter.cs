using System;
using System.Globalization;
using System.Windows.Data;
using Material.Icons;

namespace BoosterX.UI.Converters;

public sealed class MsiModeToIconConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value is MsiXMode msiXMode)
		{
			return msiXMode switch
			{
				MsiXMode.Msi => MaterialIconKind.Flash,
				MsiXMode.MsiX => MaterialIconKind.Memory,
				_ => MaterialIconKind.AlertDecagramOutline,
			};
		}
		return MaterialIconKind.HelpCircleOutline;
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
