using System;
using System.Globalization;
using System.Windows.Data;
using BoosterX.Core;
using BoosterX.Modules.Tweaking.Modules.Nvidia;

namespace BoosterX.UI.Converters;

public sealed class NvidiaSettingValueDisplayConverter : IMultiValueConverter
{
	public object Convert(object[] args, Type type, object obj2, CultureInfo formatProvider)
	{
		if (args != null && args.Length >= 2 && args[0] is IValueModel2 valueModel)
		{
			if (args[1] is IsEditedModel isEditedModel)
			{
				return isEditedModel.FormatText(valueModel);
			}
			return LocalizationService.GetString(valueModel.GetText() ?? string.Empty);
		}
		return string.Empty;
	}

	object IMultiValueConverter.Convert(object[] args, Type type, object obj2, CultureInfo formatProvider)
	{

		return this.Convert(args, type, obj2, formatProvider);
	}

	public object[] ConvertBack(object value, Type[] typeArray, object obj2, CultureInfo formatProvider)
	{
		throw new NotSupportedException();
	}

	object[] IMultiValueConverter.ConvertBack(object value, Type[] typeArray, object obj2, CultureInfo formatProvider)
	{

		return this.ConvertBack(value, typeArray, obj2, formatProvider);
	}
}
