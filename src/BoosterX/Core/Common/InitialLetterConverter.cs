using System;
using System.Globalization;
using System.Windows.Data;

namespace BoosterX.Core;

public sealed class InitialLetterConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		string text = value as string;
		if (string.IsNullOrWhiteSpace(text))
		{
			return "?";
		}
		text = text.Trim();
		if (text.Length != 0)
		{
			return text.Substring(0, 1).ToUpper(formatProvider);
		}
		return "?";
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
