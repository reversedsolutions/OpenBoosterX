using System;
using System.Globalization;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class NumberModel3
{
	private readonly double? _nullable;

	private readonly double? _nullable2;

	private readonly string _text;

	private readonly string _text2;

	public string Number { get; }

	public string Key { get; set; }

	public string Label { get; }

	public string Description { get; }

	public string Delta { get; }

	internal NumberModel3(string value, string text, string text2, CountModel countModel, CountModel countModel2, bool flag5, Func<string, string> selector)
	{
		Number = value;
		Label = text;
		Description = text2;
		double? value2 = (_nullable = ResolveDouble(countModel));
		_nullable2 = ResolveDouble(countModel2);
		Delta = ((!flag5 || !value2.HasValue) ? string.Empty : "+ ") + PcBenchmarkWarningBatterySaverHelper.FormatText2(value2, selector);
		_text = PcBenchmarkWarningBatterySaverHelper.FormatText2(GetNullable2(), selector);
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		string format = selector("PcBenchmarkLatencyStatistics");
		string text3;
		if (countModel != null)
		{
			long? count = countModel.Count;
			if (count.HasValue)
			{
				text3 = count.GetValueOrDefault().ToString("N0", CultureInfo.CurrentCulture);
				if (text3 != null)
				{
					goto IL_00d0;
				}
			}
		}
		text3 = selector("PcBenchmarkUnavailable");
		goto IL_00d0;
		IL_00d0:
		_text2 = string.Format(currentCulture, format, text3, PcBenchmarkWarningBatterySaverHelper.FormatText2(countModel?.GetNullable6(), selector), PcBenchmarkWarningBatterySaverHelper.FormatText2(countModel?.GetNullable7(), selector));
	}

	internal static double? ResolveDouble(CountModel countModel)
	{
		if (countModel == null || countModel.Count != 0L)
		{
			double? num = countModel?.GetNullable4();
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				if (!double.IsNaN(valueOrDefault) && !double.IsInfinity(valueOrDefault) && !(valueOrDefault < 0.0))
				{
					return valueOrDefault;
				}
			}
		}
		return null;
	}

	internal double? GetNullable()
	{
		return _nullable;
	}

	internal double? GetNullable2()
	{
		return _nullable2;
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}
}
