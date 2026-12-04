using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class PcBenchmarkWarningBatterySaverHelper
{
	internal static string MatchPattern(string value)
	{
		string text = NormalizeText(value);
		if (Regex.IsMatch(text, "^(?:Intel\\s+)?(?:Core\\b|Xeon\\b|Pentium\\b|Celeron\\b|Atom\\b|Itanium\\b)", RegexOptions.IgnoreCase))
		{
			text = Regex.Replace(text, "^Intel\\s+", string.Empty, RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "^Core\\s+(?=i[3579]\\b)", string.Empty, RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "^\\d+(?:st|nd|rd|th) Gen\\s+", string.Empty, RegexOptions.IgnoreCase);
		}
		else if (Regex.IsMatch(text, "^\\d+(?:st|nd|rd|th) Gen Intel\\s+Core\\b", RegexOptions.IgnoreCase))
		{
			text = Regex.Replace(text, "^\\d+(?:st|nd|rd|th) Gen Intel\\s+", string.Empty, RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "^Core\\s+(?=i[3579]\\b)", string.Empty, RegexOptions.IgnoreCase);
		}
		else if (Regex.IsMatch(text, "^(?:AMD\\s+)?(?:Ryzen\\b|Threadripper\\b|EPYC\\b|Athlon\\b|Phenom\\b|Sempron\\b|Turion\\b|Opteron\\b|FX[-\\s])", RegexOptions.IgnoreCase))
		{
			text = Regex.Replace(text, "^AMD\\s+", string.Empty, RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "\\s+with Radeon\\b.*$", string.Empty, RegexOptions.IgnoreCase);
		}
		else
		{
			if (!Regex.IsMatch(text, "^(?:Qualcomm\\s+)?Snapdragon\\b", RegexOptions.IgnoreCase))
			{
				return text;
			}
			text = Regex.Replace(text, "^Qualcomm\\s+", string.Empty, RegexOptions.IgnoreCase);
		}
		text = Regex.Replace(text, "\\s+@\\s*\\d+(?:[.,]\\d+)?\\s*[GM]Hz\\s*$", string.Empty, RegexOptions.IgnoreCase);
		text = Regex.Replace(text, "\\s+(?:\\d+[- ]Core\\s+)?(?:Processor|CPU)\\s*$", string.Empty, RegexOptions.IgnoreCase);
		text = Regex.Replace(text, "\\s+CPU\\s+", " ", RegexOptions.IgnoreCase);
		return text.Trim();
	}

	internal static string MatchPatternString(string value)
	{
		string text = NormalizeText(value);
		if (Regex.IsMatch(text, "^(?:NVIDIA\\s+)?(?:GeForce\\b|RTX\\b|GTX\\b|Quadro\\b|Tesla\\b|TITAN\\b|NVS\\b)", RegexOptions.IgnoreCase))
		{
			text = Regex.Replace(text, "^NVIDIA\\s+", string.Empty, RegexOptions.IgnoreCase);
			text = Regex.Replace(text, "^GeForce\\s+(?=(?:RTX|GTX|GT|GTS|MX)(?:\\b|(?=\\d)))", string.Empty, RegexOptions.IgnoreCase);
			return Regex.Replace(text, "\\s+GPU$", string.Empty, RegexOptions.IgnoreCase);
		}
		if (Regex.IsMatch(text, "^(?:(?:AMD|ATI)\\s+)?(?:Radeon|FirePro|FireGL)\\b", RegexOptions.IgnoreCase))
		{
			text = Regex.Replace(text, "^(?:AMD|ATI)\\s+", string.Empty, RegexOptions.IgnoreCase);
			return Regex.Replace(text, "^Radeon\\s+(?=RX\\b)", string.Empty, RegexOptions.IgnoreCase);
		}
		if (Regex.IsMatch(text, "^Intel\\s+Arc\\b", RegexOptions.IgnoreCase))
		{
			text = Regex.Replace(text, "^Intel\\s+", string.Empty, RegexOptions.IgnoreCase);
			return Regex.Replace(text, "\\s+Graphics$", string.Empty, RegexOptions.IgnoreCase);
		}
		return text;
	}

	private static string NormalizeText(string value)
	{
		return Regex.Replace(Regex.Replace(value ?? string.Empty, "\\(R\\)|\\(TM\\)|[®™]", string.Empty, RegexOptions.IgnoreCase), "\\s+", " ").Trim();
	}

	internal static bool Matches(string value)
	{
		return string.Equals(value?.Trim(), "provisional CPU drift diagnostic: throughput negatively correlated with background CPU", StringComparison.Ordinal);
	}

	internal static string GetTimestampFrequency(string value, Func<string, string> selector)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = value.Trim();
		if (text == null)
		{
			goto IL_028c;
		}
		int length = text.Length;
		string text2;
		if (length <= 46)
		{
			if (length <= 31)
			{
				if (length != 24)
				{
					if (length != 28)
					{
						if (length != 31 || !(text == "Windows battery saver is active"))
						{
							goto IL_028c;
						}
						text2 = "PcBenchmarkWarningBatterySaver";
					}
					else
					{
						if (!(text == "GetTimestampFrequency failed"))
						{
							goto IL_028c;
						}
						text2 = "PcBenchmarkWarningGpuTimer";
					}
				}
				else
				{
					if (!(text == "running on battery power"))
					{
						goto IL_028c;
					}
					text2 = "PcBenchmarkWarningBattery";
				}
			}
			else if (length <= 41)
			{
				if (length != 38)
				{
					if (length != 41 || !(text == "debugger attached: official score invalid"))
					{
						goto IL_028c;
					}
					text2 = "PcBenchmarkWarningDebugger";
				}
				else
				{
					if (!(text == "remote session: official score invalid"))
					{
						goto IL_028c;
					}
					text2 = "PcBenchmarkWarningRemote";
				}
			}
			else if (length != 45)
			{
				if (length != 46 || !(text == "application focus was lost during scored block"))
				{
					goto IL_028c;
				}
				text2 = "PcBenchmarkWarningFocus";
			}
			else
			{
				if (!(text == "hypervisor detected; environment is disclosed"))
				{
					goto IL_028c;
				}
				text2 = "PcBenchmarkWarningHypervisor";
			}
		}
		else if (length <= 66)
		{
			if (length <= 52)
			{
				if (length != 51)
				{
					if (length != 52)
					{
						goto IL_028c;
					}
					char c = text[1];
					if (c != 'P')
					{
						if (c != 'e' || !(text == "GetClockCalibration failed; Core Latency unavailable"))
						{
							goto IL_028c;
						}
						text2 = "PcBenchmarkWarningClockCalibration";
					}
					else
					{
						if (!(text == "GPU output validation failed; official score invalid"))
						{
							goto IL_028c;
						}
						text2 = "PcBenchmarkWarningGpuValidation";
					}
				}
				else
				{
					if (!(text == "provisional CPU drift diagnostic: block CV above 3%"))
					{
						goto IL_028c;
					}
					text2 = "PcBenchmarkWarningCpuVariation";
				}
			}
			else if (length != 60)
			{
				if (length != 66 || !(text == "PresentData ETW unavailable; optional display diagnostics disabled"))
				{
					goto IL_028c;
				}
				text2 = "PcBenchmarkWarningDisplayDiagnostics";
			}
			else
			{
				if (!(text == "provisional CPU drift diagnostic: one-block anomaly above 3%"))
				{
					goto IL_028c;
				}
				text2 = "PcBenchmarkWarningCpuOutlier";
			}
		}
		else if (length <= 73)
		{
			if (length != 69)
			{
				if (length != 73)
				{
					goto IL_028c;
				}
				char c = text[0];
				if (c != 'd')
				{
					if (c != 'p' || !(text == "provisional CPU drift diagnostic: monotonic degradation above 2% per step"))
					{
						goto IL_028c;
					}
					text2 = "PcBenchmarkWarningCpuSlowdown";
				}
				else
				{
					if (!(text == "display configuration changed during scored block; official score invalid"))
					{
						goto IL_028c;
					}
					text2 = "PcBenchmarkWarningDisplayChanged";
				}
			}
			else
			{
				if (!(text == "selected adapter has no attached output; using primary desktop bounds"))
				{
					goto IL_028c;
				}
				text2 = "PcBenchmarkWarningGpuDisplay";
			}
		}
		else if (length != 86)
		{
			if (length != 135 || !(text == "latency calibration target was not bracketed with fixed 1 scene + 4 post draws and Complexity knob 1..4096, or missed the 10% tolerance"))
			{
				goto IL_028c;
			}
			text2 = "PcBenchmarkWarningCalibration";
		}
		else
		{
			if (!(text == "provisional CPU drift diagnostic: throughput negatively correlated with background CPU"))
			{
				goto IL_028c;
			}
			text2 = "PcBenchmarkWarningCpuBackground";
		}
		goto IL_028e;
		IL_028e:
		string text3 = text2;
		if (text3 != null)
		{
			return selector(text3);
		}
		if (TryGetValue(text, out var amount))
		{
			return string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkWarningBackgroundCpuFormat"), amount.ToString("0.0", CultureInfo.CurrentCulture));
		}
		return string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkWarningUnknownFormat"), text);
		IL_028c:
		text2 = null;
		goto IL_028e;
	}

	internal static bool TryGetValue(string value, out double amount)
	{
		amount = 0.0;
		string text;
		if (value != null)
		{
			text = value.Trim();
			if (text != null)
			{
				goto IL_0020;
			}
		}
		text = string.Empty;
		goto IL_0020;
		IL_0020:
		string text2 = text;
		if (text2.StartsWith("background CPU busy ", StringComparison.Ordinal) && text2.EndsWith("% during scored block", StringComparison.Ordinal) && double.TryParse(text2.Substring(20, text2.Length - 20 - 21), NumberStyles.Float, CultureInfo.InvariantCulture, out amount) && !double.IsNaN(amount) && !double.IsInfinity(amount) && amount >= 0.0)
		{
			return amount <= 100.0;
		}
		return false;
	}

	internal static IReadOnlyList<string> ResolveString(IEnumerable<string> items, Func<string, string> selector)
	{
		List<string> list = new List<string>();
		List<double> list2 = new List<double>();
		int num = -1;
		foreach (string item in items)
		{
			if (TryGetValue(item, out var amount))
			{
				if (num < 0)
				{
					num = list.Count;
					list.Add(string.Empty);
				}
				list2.Add(amount);
			}
			else
			{
				list.Add(GetTimestampFrequency(item, selector));
			}
		}
		if (num >= 0)
		{
			double num2 = list2.Min();
			double num3 = list2.Max();
			list[num] = ((num2 == num3) ? string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkWarningBackgroundCpuFormat"), num2.ToString("0.0", CultureInfo.CurrentCulture)) : string.Format(CultureInfo.CurrentCulture, selector("PcBenchmarkWarningBackgroundCpuRangeFormat"), num2.ToString("0.0", CultureInfo.CurrentCulture), num3.ToString("0.0", CultureInfo.CurrentCulture)));
		}
		return list.Where((string value3) => !string.IsNullOrWhiteSpace(value3)).Distinct(StringComparer.Ordinal).ToArray();
	}

	internal static MaterialIconKind ResolveMaterialIconKind(string value)
	{
		return value?.Trim().ToLowerInvariant() switch
		{
			"extended" => MaterialIconKind.TimerSandFull, 
			"quick" => MaterialIconKind.LightningBoltOutline, 
			"candidate" => MaterialIconKind.TrophyOutline, 
			_ => MaterialIconKind.TuneVariant, 
		};
	}

	internal static string FormatText(double? value, Func<string, string> selector)
	{
		if (!value.HasValue)
		{
			return selector("PcBenchmarkUnavailable");
		}
		return value.Value.ToString("0", CultureInfo.CurrentCulture);
	}

	internal static string FormatTextDouble(double? value, Func<string, string> selector)
	{
		if (!value.HasValue)
		{
			return selector("PcBenchmarkUnavailable");
		}
		return value.Value.ToString("0.0", CultureInfo.CurrentCulture) + " FPS";
	}

	internal static string FormatText2(double? value, Func<string, string> selector)
	{
		if (!value.HasValue)
		{
			return selector("PcBenchmarkUnavailable");
		}
		return value.Value.ToString("0.000", CultureInfo.CurrentCulture) + " ms";
	}

	internal static string FormatText3(double? value, Func<string, string> selector)
	{
		if (!value.HasValue)
		{
			return selector("PcBenchmarkUnavailable");
		}
		return ((value.Value > 0.0) ? "+" : string.Empty) + value.Value.ToString("0.0", CultureInfo.CurrentCulture) + "%";
	}

	internal static string FormatTextInt64(long value, Func<string, string> selector)
	{
		if (value <= 0L)
		{
			return selector("PcBenchmarkUnavailable");
		}
		if (!((double)value >= 1073741824.0))
		{
			return ((double)value / 1048576.0).ToString("0.0", CultureInfo.CurrentCulture) + " MB";
		}
		return ((double)value / 1073741824.0).ToString("0.00", CultureInfo.CurrentCulture) + " GB";
	}

	internal static string FormatTextString(string value, Func<string, string> selector)
	{
		string text = value?.Trim().ToLowerInvariant();
		switch (text)
		{
		default:
			if (string.IsNullOrWhiteSpace(text))
			{
				return selector("PcBenchmarkProfileCandidateName");
			}
			return char.ToUpperInvariant(text[0]) + text.Substring(1);
		case "custom":
			return selector("PcBenchmarkProfileCustomName");
		case "extended":
			return selector("PcBenchmarkProfileExtendedName");
		case "quick":
			return selector("PcBenchmarkProfileQuickName");
		case "candidate":
			return selector("PcBenchmarkProfileCandidateName");
		}
	}

	internal static string FormatText4(string value, double? amount, Func<string, string> selector)
	{
		if (value != null && value.EndsWith("_fps", StringComparison.Ordinal))
		{
			return FormatTextDouble(amount, selector);
		}
		if (value != null && value.EndsWith("_ms", StringComparison.Ordinal))
		{
			return FormatText2(amount, selector);
		}
		return FormatText(amount, selector);
	}

	internal static string FormatText5(string value, Func<string, string> selector)
	{
		return value switch
		{
			"pc_score" => selector("PcBenchmarkComparisonPcScore"), 
			"gpu_shader_fps" => selector("PcBenchmarkComparisonGpuShader"), 
			"gpu_compute_fps" => selector("PcBenchmarkComparisonGpuCompute"), 
			"gpu_geometry_fps" => selector("PcBenchmarkComparisonGpuGeometry"), 
			"performance_score" => selector("PcBenchmarkComparisonPerformanceScore"), 
			"consistency_score" => selector("PcBenchmarkComparisonConsistencyScore"), 
			"cpu_throughput_fps" => selector("PcBenchmarkComparisonCpuThroughput"), 
			"core_latency_score" => selector("PcBenchmarkComparisonCoreLatencyScore"), 
			"gaming_throughput_fps" => selector("PcBenchmarkComparisonCombined"), 
			"loaded_core_latency_ms" => selector("PcBenchmarkComparisonLoadedLatency"), 
			"baseline_core_latency_ms" => selector("PcBenchmarkComparisonBaselineLatency"), 
			_ => value ?? selector("PcBenchmarkUnavailable"), 
		};
	}

	internal static string FormatText6(string value, Func<string, string> selector)
	{
		switch (value)
		{
		case "pc_score":
		case "consistency_score":
		case "performance_score":
		case "core_latency_score":
			return selector("PcBenchmarkComparisonGroupScores");
		case "gpu_shader_fps":
		case "gpu_compute_fps":
		case "gpu_geometry_fps":
		case "cpu_throughput_fps":
		case "gaming_throughput_fps":
			return selector("PcBenchmarkComparisonGroupPerformance");
		case "loaded_core_latency_ms":
		case "baseline_core_latency_ms":
			return selector("PcBenchmarkComparisonGroupLatency");
		default:
			return selector("PcBenchmarkComparisonGroupPerformance");
		}
	}
}
