using System;
using System.Windows.Media;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

namespace BoosterX.Core;

internal sealed class LabelModel3
{
	private readonly BeforeModel2 _beforeModel2;

	private readonly string _text;

	private readonly BeforeKind _beforeKind;

	public string Label { get; }

	public string Before { get; }

	public string After { get; }

	public string Delta { get; }

	public Brush DeltaBrush { get; }

	public string Key { get; }

	public string Third { get; internal set; }

	public string ThirdSecondary { get; internal set; }

	public string ThirdTooltip { get; internal set; }

	public string ThirdDelta { get; internal set; }

	public Brush ThirdDeltaBrush { get; internal set; }

	public string BeforeSecondary { get; set; }

	public string AfterSecondary { get; set; }

	public string BeforeTooltip { get; set; }

	public string AfterTooltip { get; set; }

	public string Description { get; set; }

	public bool IsHeading { get; set; }

	internal LabelModel3(BeforeModel2 beforeModel2, Func<string, string> selector)
	{
		_beforeModel2 = beforeModel2;
		_text = PcBenchmarkWarningBatterySaverHelper.FormatText6(beforeModel2.GetText(), selector);
		Label = PcBenchmarkWarningBatterySaverHelper.FormatText5(beforeModel2.GetText(), selector);
		Before = PcBenchmarkWarningBatterySaverHelper.FormatText4(beforeModel2.GetText(), beforeModel2.Before, selector);
		After = PcBenchmarkWarningBatterySaverHelper.FormatText4(beforeModel2.GetText(), beforeModel2.After, selector);
		Delta = PcBenchmarkWarningBatterySaverHelper.FormatText3(beforeModel2.GetNullable2(), selector);
		_beforeKind = beforeModel2.GetBeforeKind();
		DeltaBrush = beforeModel2.GetBeforeKind() switch
		{
			(BeforeKind)2 => Brushes.IndianRed, 
			(BeforeKind)1 => Brushes.LightGreen, 
			_ => Brushes.LightGray, 
		};
	}

	internal LabelModel3(string value, string text, string text2, string text3, Func<string, string> selector, BeforeModel2 beforeModel2 = null, bool flag6 = true)
	{
		Key = value;
		Label = text;
		Before = ((string.IsNullOrWhiteSpace(text2) || text2 == "-") ? selector("PcBenchmarkUnavailable") : text2);
		After = ((string.IsNullOrWhiteSpace(text3) || text3 == "-") ? selector("PcBenchmarkUnavailable") : text3);
		_beforeModel2 = beforeModel2;
		_beforeKind = beforeModel2?.GetBeforeKind() ?? ((BeforeKind)0);
		Delta = ((beforeModel2 == null) ? ((!flag6 || !(Before != selector("PcBenchmarkUnavailable")) || !(After != selector("PcBenchmarkUnavailable")) || string.Equals(Before, After, StringComparison.Ordinal)) ? string.Empty : "≠") : (beforeModel2.GetNullable2().HasValue ? PcBenchmarkWarningBatterySaverHelper.FormatText3(beforeModel2.GetNullable2(), selector) : string.Empty));
		DeltaBrush = GetBeforeKind() switch
		{
			(BeforeKind)2 => Brushes.IndianRed, 
			(BeforeKind)1 => Brushes.LightGreen, 
			_ => Brushes.LightGray, 
		};
	}

	internal BeforeModel2 GetBeforeModel2()
	{
		return _beforeModel2;
	}

	public string GetText()
	{
		return _text;
	}

	public BeforeKind GetBeforeKind()
	{
		return _beforeKind;
	}
}
