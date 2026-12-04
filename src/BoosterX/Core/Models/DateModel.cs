using System;
using System.Globalization;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class DateModel
{
	private readonly Func<string, string> _factory;

	private readonly CapturePolicyRevisionModel _capturePolicyRevisionModel;

	public string Date => GetCapturePolicyRevisionModel().TimestampUtc.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);

	public string Score => PcBenchmarkWarningBatterySaverHelper.FormatText(Validate() ? GetCapturePolicyRevisionModel().RankingPcScore : GetCapturePolicyRevisionModel().PcScore, _factory);

	internal DateModel(CapturePolicyRevisionModel capturePolicyRevisionModel, Func<string, string> selector)
	{
		_capturePolicyRevisionModel = capturePolicyRevisionModel ?? throw new ArgumentNullException("record");
		_factory = selector ?? throw new ArgumentNullException("text");
	}

	internal CapturePolicyRevisionModel GetCapturePolicyRevisionModel()
	{
		return _capturePolicyRevisionModel;
	}

	public string GetText()
	{
		return PcBenchmarkWarningBatterySaverHelper.FormatText(GetCapturePolicyRevisionModel().PerformanceScore, _factory);
	}

	public string GetText2()
	{
		return PcBenchmarkWarningBatterySaverHelper.FormatText(GetCapturePolicyRevisionModel().CoreLatencyScore, _factory);
	}

	public string GetText3()
	{
		return PcBenchmarkWarningBatterySaverHelper.FormatText(Validate() ? GetCapturePolicyRevisionModel().RankingConsistencyScore : GetCapturePolicyRevisionModel().ConsistencyScore, _factory);
	}

	public string GetText4()
	{
		if (!string.Equals(GetCapturePolicyRevisionModel().RunQuality, "normal", StringComparison.OrdinalIgnoreCase))
		{
			if (!string.IsNullOrWhiteSpace(GetCapturePolicyRevisionModel().RunQuality))
			{
				return GetCapturePolicyRevisionModel().RunQuality;
			}
			return _factory("PcBenchmarkUnavailable");
		}
		return _factory("PcBenchmarkQualityGood");
	}

	public string GetText5()
	{
		return string.Join(" • ", new string[2]
		{
			GetCapturePolicyRevisionModel().Hardware?.CpuModel,
			GetCapturePolicyRevisionModel().Hardware?.GpuAdapterName
		}.Where((string value3) => !string.IsNullOrWhiteSpace(value3)));
	}

	public string GetText6()
	{
		return PcBenchmarkWarningBatterySaverHelper.FormatTextInt64(GetCapturePolicyRevisionModel().BundleSizeBytes, _factory);
	}

	public bool Validate()
	{
		return GetCapturePolicyRevisionModel().ScoreModelId == "score-model-1.2-candidate-1";
	}

	public string GetText7()
	{
		if (!Validate())
		{
			if (GetCapturePolicyRevisionModel().ScoreKind != BoosterX.UI.CandidateMode.Official)
			{
				if (GetCapturePolicyRevisionModel().ScoreAvailable && GetCapturePolicyRevisionModel().Eligible == false)
				{
					return _factory("PcBenchmarkDiagnosticScore");
				}
				return _factory("PcBenchmarkCandidateBadge");
			}
			return _factory("PcBenchmarkOfficialBadge");
		}
		return "Old";
	}

	public string GetText8()
	{
		if (string.IsNullOrWhiteSpace(GetCapturePolicyRevisionModel().UserProfileName))
		{
			return PcBenchmarkWarningBatterySaverHelper.FormatTextString(GetCapturePolicyRevisionModel().ExecutionProfileKind, _factory);
		}
		return GetCapturePolicyRevisionModel().UserProfileName;
	}

	public string GetText9()
	{
		return Date + "  •  " + GetText8() + "  •  " + GetText7() + "  •  " + Score;
	}
}
