using System;
using System.Globalization;
using System.Windows.Data;
using BoosterX.Core;
using Material.Icons;

namespace BoosterX.UI.Converters;

public sealed class ProcessXOptionToIconConverter : IValueConverter
{
	public object Convert(object value, Type type, object obj2, CultureInfo formatProvider)
	{
		string obj3 = obj2 as string;
		string text;
		if (obj3 != null)
		{
			text = obj3.ToLowerInvariant();
			if (text != null)
			{
				goto IL_001b;
			}
		}
		text = string.Empty;
		goto IL_001b;
		IL_001b:
		string text2 = text;
		bool flag;
		switch (text2)
		{
		default:
			flag = false;
			break;
		case "cpu":
		case "io":
		case "page":
			flag = true;
			break;
		}
		if (flag)
		{
			string value2 = FormatText(value);
			return text2 switch
			{
				"page" => ResolveMaterialIconKind2(value2),
				"io" => ResolveMaterialIconKindString(value2),
				"cpu" => ResolveMaterialIconKind(value2),
				_ => MaterialIconKind.HelpCircleOutline,
			};
		}
		if (text2 == "affinity")
		{
			if (value is DisableHyperThreadingMode disableHyperThreadingMode)
			{
				return ResolveMaterialIconKindDisableHyperThreadingMode(disableHyperThreadingMode);
			}
			if (value is string value3 && Enum.TryParse<DisableHyperThreadingMode>(value3, out var result))
			{
				return ResolveMaterialIconKindDisableHyperThreadingMode(result);
			}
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

	private static string FormatText(object value)
	{
		if (value is DisplayNameModel16 displayNameModel)
		{
			return displayNameModel.RegistryValue ?? string.Empty;
		}
		string text;
		if (value != null)
		{
			text = value.ToString();
			if (text != null)
			{
				goto IL_002f;
			}
		}
		text = string.Empty;
		goto IL_002f;
		IL_002f:
		return text;
	}

	private static MaterialIconKind ResolveMaterialIconKind(string value)
	{
		return value switch
		{
			"6" => MaterialIconKind.ArrowUpCircleOutline,
			"5" => MaterialIconKind.ArrowDownCircleOutline,
			"4" => MaterialIconKind.Flash,
			"3" => MaterialIconKind.Speedometer,
			"2" => MaterialIconKind.SpeedometerMedium,
			"1" => MaterialIconKind.SpeedometerSlow,
			_ => MaterialIconKind.Tune,
		};
	}

	private static MaterialIconKind ResolveMaterialIconKindString(string value)
	{
		return value switch
		{
			"4" => MaterialIconKind.Flash,
			"3" => MaterialIconKind.Speedometer,
			"2" => MaterialIconKind.SpeedometerMedium,
			"1" => MaterialIconKind.SpeedometerSlow,
			"0" => MaterialIconKind.SpeedometerSlow,
			_ => MaterialIconKind.Tune,
		};
	}

	private static MaterialIconKind ResolveMaterialIconKind2(string value)
	{
		return value switch
		{
			"5" => MaterialIconKind.GaugeFull,
			"4" => MaterialIconKind.FanSpeed2,
			"3" => MaterialIconKind.FanSpeed1,
			"2" => MaterialIconKind.GaugeLow,
			"1" => MaterialIconKind.GaugeEmpty,
			"0" => MaterialIconKind.PriorityLow,
			_ => MaterialIconKind.Tune,
		};
	}

	private static MaterialIconKind ResolveMaterialIconKindDisableHyperThreadingMode(DisableHyperThreadingMode disableHyperThreadingMode)
	{
		return disableHyperThreadingMode switch
		{
			DisableHyperThreadingMode.Default => MaterialIconKind.Tune,
			DisableHyperThreadingMode.DisableHyperThreading => MaterialIconKind.LinkVariantOff,
			DisableHyperThreadingMode.SkipFirstThread => MaterialIconKind.SkipForward,
			DisableHyperThreadingMode.PerformanceCoresOnly => MaterialIconKind.Flash,
			DisableHyperThreadingMode.EfficiencyCoresOnly => MaterialIconKind.Leaf,
			DisableHyperThreadingMode.Custom => MaterialIconKind.Cog,
			_ => MaterialIconKind.Tune,
		};
	}
}
