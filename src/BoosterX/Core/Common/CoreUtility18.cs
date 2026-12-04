using System.Collections.Generic;
using System.Globalization;
using System.Windows;

namespace BoosterX.Core;

internal static class CoreUtility18
{
	public static string UpdateUi(string value)
	{
		Application current = Application.Current;
		if (current == null)
		{
			return value;
		}
		if (current.Dispatcher.CheckAccess())
		{
			return LocalizationService.GetString(value);
		}
		return current.Dispatcher.Invoke(() => LocalizationService.GetString(value));
	}

	public static string FormatText(CoreItem37 coreItem37)
	{
		string text = UpdateUi(coreItem37.GetText());
		if (coreItem37.GetReadOnlyList().Count != 0)
		{
			return string.Format(CultureInfo.CurrentCulture, text, Compute(coreItem37.GetReadOnlyList()));
		}
		return text;
	}

	private static object[] Compute(IReadOnlyList<object> items)
	{
		object[] array = new object[items.Count];
		for (int i = 0; i < items.Count; i++)
		{
			array[i] = items[i];
		}
		return array;
	}
}
