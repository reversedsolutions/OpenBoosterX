using System;
using System.Globalization;
using System.Windows.Data;
using BoosterX.Core;

namespace BoosterX.UI.Converters;

public sealed class ProcessXAffinityPresetToTextConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		if (value == null)
		{
			return string.Empty;
		}
		string text = value.ToString();
		string text2 = "ProcessX_Affinity_" + text;
		try
		{
			string @string = LocalizationService.GetString(text2);
			if (!string.IsNullOrWhiteSpace(@string) && !string.Equals(@string, text2, StringComparison.OrdinalIgnoreCase))
			{
				return @string;
			}
		}
		catch
		{
		}
		return text;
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
