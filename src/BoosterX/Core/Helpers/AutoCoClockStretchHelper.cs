using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BoosterX.Core;

internal static class AutoCoClockStretchHelper
{
	internal static ResultModel ResolveResultModel(StagesModel stagesModel, StagesModel stagesModel2, HighBoostService highBoostService)
	{
		if (highBoostService == null)
		{
			highBoostService = new HighBoostService();
		}
		if (stagesModel?.Stages == null && stagesModel2?.Stages == null)
		{
			return new ResultModel
			{
				Result = ResolveNoRegressionDetectedModeStagesModel(stagesModel, stagesModel2, highBoostService),
				Reason = "LegacySummary"
			};
		}
		if (stagesModel?.Stages != null && stagesModel2?.Stages != null)
		{
			IReadOnlyList<StageModel2> stages = stagesModel.Stages;
			IReadOnlyList<StageModel2> list = stagesModel2.Stages;
			if (!stages.Any((StageModel2 stageModel210) => stageModel210 == null || string.IsNullOrWhiteSpace(stageModel210.Stage)) && !list.Any((StageModel2 stageModel211) => stageModel211 == null || string.IsNullOrWhiteSpace(stageModel211.Stage)) && stages.Select((StageModel2 stageModel212) => stageModel212.Stage).Distinct().Count() == stages.Count && list.Select((StageModel2 stageModel213) => stageModel213.Stage).Distinct().Count() == list.Count && stages.Count == list.Count && !stages.Any((StageModel2 stageModel222) => !list.Any((StageModel2 stageModel27) => stageModel27.Stage == stageModel222.Stage)))
			{
				foreach (string text in highBoostService.GetReadOnlyList())
				{
					if (!stages.Any((StageModel2 stageModel22) => stageModel22.Stage == text && stageModel22.Continuous) || !list.Any((StageModel2 stageModel23) => stageModel23.Stage == text && stageModel23.Continuous))
					{
						return CreateResultModel("RequiredContinuousStageMissing:" + text);
					}
				}
				foreach (StageModel2 stageModel318 in stages)
				{
					StageModel2 stageModel319 = list.Single((StageModel2 stageModel224) => stageModel224.Stage == stageModel318.Stage);
					if (stageModel318.Continuous == stageModel319.Continuous)
					{
						if (!stageModel318.Continuous || (!string.IsNullOrWhiteSpace(stageModel318.WorkloadSignature) && !(stageModel318.WorkloadSignature != stageModel319.WorkloadSignature)))
						{
							if (stageModel318.Continuous || !(stageModel318.WorkloadSignature != stageModel319.WorkloadSignature))
							{
								if (!stageModel318.Continuous || (IsValidStageModel2(stageModel318, highBoostService) && IsValidStageModel2(stageModel319, highBoostService)))
								{
									if (!stageModel318.Continuous || !stageModel318.ActivePhysicalCoreCount.HasValue || !stageModel319.ActivePhysicalCoreCount.HasValue || stageModel318.ActivePhysicalCoreCount == stageModel319.ActivePhysicalCoreCount)
									{
										if (stageModel318.Continuous && !string.IsNullOrWhiteSpace(stageModel318.OperatingConditionsFingerprint) && !string.IsNullOrWhiteSpace(stageModel319.OperatingConditionsFingerprint) && stageModel318.OperatingConditionsFingerprint != stageModel319.OperatingConditionsFingerprint)
										{
											return CreateResultModel("OperatingConditionMismatch:Fingerprint:" + stageModel318.Stage);
										}
										continue;
									}
									return CreateResultModel("OperatingConditionMismatch:ActiveCoreCount:" + stageModel318.Stage);
								}
								return CreateResultModel("ContinuousMeasurementIncomplete:" + stageModel318.Stage);
							}
							return CreateResultModel("WorkloadSignatureMismatch:" + stageModel318.Stage);
						}
						return CreateResultModel("WorkloadSignatureMismatch:" + stageModel318.Stage);
					}
					return CreateResultModel("WorkloadContinuityMismatch:" + stageModel318.Stage);
				}
				List<StageModel> list2 = new List<StageModel>();
				List<StageModel3> list3 = new List<StageModel3>();
				foreach (StageModel2 stageModel317 in stages.Where((StageModel2 stageModel214) => stageModel214.Continuous))
				{
					StageModel2 stageModel320 = list.Single((StageModel2 stageModel220) => stageModel220.Stage == stageModel317.Stage);
					list2.Add(ResolveStageModel(stageModel317.Stage, "VerifiedBlocksPerNativeWallSecond", stageModel317.BlocksPerSecond, stageModel320.BlocksPerSecond, highBoostService.GetAmount2(), stageModel317.WorkloadSignature));
					list2.Add(ResolveStageModel(stageModel317.Stage, "TargetClockMhz", stageModel317.StableActiveClockMhz ?? stageModel317.TargetClockMhz.Value, stageModel320.StableActiveClockMhz ?? stageModel320.TargetClockMhz.Value, highBoostService.GetAmount(), null));
					StageModel3 stageModel321 = StageModelHelper.ResolveStageModel3(stageModel317, stageModel320, highBoostService);
					list3.Add(stageModel321);
					if (stageModel321.Classification != 0)
					{
						AppLogger.Info("[AutoCoClockStretch] stage=" + stageModel320.Stage + "; core_clock_mhz=" + FormatText(stageModel321.CoreClockMhz) + "; effective_clock_mhz=" + FormatText(stageModel321.EffectiveClockMhz) + "; stretch_percent=" + FormatText(stageModel321.StretchPercent) + "; baseline_effective_mhz=" + FormatText(stageModel321.BaselineEffectiveMhz) + "; candidate_effective_mhz=" + FormatText(stageModel321.CandidateEffectiveMhz) + "; " + $"classification={stageModel321.Classification}; allowed_additional_percent={FormatText(stageModel321.AllowedAdditionalStretchPercent)}");
					}
				}
				bool flag = list3.Any((StageModel3 stageModel315) => stageModel315.Classification == NotApplicableMode.ClockStretchSuspected);
				bool flag2 = list3.Any((StageModel3 stageModel316) => stageModel316.Classification == NotApplicableMode.EvidenceInsufficient);
				bool flag3;
				bool flag4 = (flag3 = flag || list2.Any((StageModel stageModel17) => stageModel17.Regression)) && !string.IsNullOrWhiteSpace(stagesModel.ConfigurationFingerprint) && stagesModel.ConfigurationFingerprint == stagesModel2.ConfigurationFingerprint;
				return new ResultModel
				{
					Result = ((flag4 || (flag2 && !flag3)) ? NoRegressionDetectedMode.EvidenceInsufficient : ((flag3 || stagesModel2.WheaCount > 0 || stagesModel2.CalculationMismatches > 0) ? NoRegressionDetectedMode.RegressionSuspected : NoRegressionDetectedMode.NoRegressionDetected)),
					Reason = (flag4 ? "RepeatedConfigurationDisagrees" : (flag ? "ClockStretchSuspected" : (flag2 ? "ClockStretchEvidenceInsufficient" : "ContinuousStagesOnly"))),
					Metrics = list2,
					ClockStretch = list3,
					EfficiencyBenefit = ResolveAutoCoClockStretchResult(stages, list, highBoostService)
				};
			}
			return CreateResultModel("StageSetMismatch");
		}
		return CreateResultModel("StageEvidenceMissing");
	}

	private static AutoCoClockStretchResult ResolveAutoCoClockStretchResult(IReadOnlyList<StageModel2> items, IReadOnlyList<StageModel2> items2, HighBoostService highBoostService)
	{
		StageModel2[] array = items.Where((StageModel2 stageModel218) => stageModel218.Continuous).ToArray();
		if (array.Length == 0)
		{
			return (AutoCoClockStretchResult)0;
		}
		bool flag = false;
		StageModel2[] array2 = array;
		int num = 0;
		while (true)
		{
			if (num < array2.Length)
			{
				StageModel2 stageModel219 = array2[num];
				StageModel2 stageModel220 = items2.Single((StageModel2 stageModel25) => stageModel25.Stage == stageModel219.Stage);
				if (!stageModel219.EnergyMeasurementQualified || !stageModel220.EnergyMeasurementQualified || !stageModel219.MeasuredEnergyJoules.HasValue || !stageModel220.MeasuredEnergyJoules.HasValue || !IsValidDouble(stageModel219.MeasuredEnergyJoules.Value) || !IsValidDouble(stageModel220.MeasuredEnergyJoules.Value) || string.IsNullOrWhiteSpace(stageModel219.EnergySource) || stageModel219.EnergySource != stageModel220.EnergySource)
				{
					break;
				}
				double num2 = stageModel220.MeasuredEnergyJoules.Value / (double)stageModel220.VerifiedBlocks / (stageModel219.MeasuredEnergyJoules.Value / (double)stageModel219.VerifiedBlocks);
				if (num2 <= 1.0 + highBoostService.GetAmount3() / 100.0)
				{
					flag |= num2 < 1.0 - highBoostService.GetAmount3() / 100.0;
					num++;
					continue;
				}
				return (AutoCoClockStretchResult)3;
			}
			if (!flag)
			{
				return (AutoCoClockStretchResult)1;
			}
			return (AutoCoClockStretchResult)2;
		}
		return (AutoCoClockStretchResult)0;
	}

	private static string FormatText(double? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F3", CultureInfo.InvariantCulture);
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		obj = "unavailable";
		goto IL_0030;
		IL_0030:
		return (string)obj;
	}

	private static bool IsValidStageModel2(StageModel2 stageModel2, HighBoostService highBoostService)
	{
		if (stageModel2.TelemetrySamples >= highBoostService.GetNumber() && stageModel2.VerifiedBlocks > 0L && IsValidDouble(stageModel2.ElapsedMilliseconds) && IsValidDouble(stageModel2.BlocksPerSecond) && stageModel2.TargetClockMhz.HasValue)
		{
			return IsValidDouble(stageModel2.TargetClockMhz.Value);
		}
		return false;
	}

	private static bool IsValidDouble(double value)
	{
		if (value > 0.0 && !double.IsNaN(value))
		{
			return !double.IsInfinity(value);
		}
		return false;
	}

	private static StageModel ResolveStageModel(string value, string text, double amount2, double amount3, double amount4, string text5)
	{
		return new StageModel
		{
			Stage = value,
			WorkloadSignature = text5,
			Metric = text,
			Baseline = amount2,
			Candidate = amount3,
			ChangePercent = 100.0 * (amount3 / amount2 - 1.0),
			AllowedDropPercent = 100.0 * amount4
		};
	}

	internal static NoRegressionDetectedMode ResolveNoRegressionDetectedMode(StagesModel stagesModel, StagesModel stagesModel2, HighBoostService highBoostService)
	{
		return ResolveResultModel(stagesModel, stagesModel2, highBoostService).Result;
	}

	private static NoRegressionDetectedMode ResolveNoRegressionDetectedModeStagesModel(StagesModel stagesModel, StagesModel stagesModel2, HighBoostService highBoostService)
	{
		if (highBoostService == null)
		{
			highBoostService = new HighBoostService();
		}
		if (stagesModel != null && stagesModel2 != null && stagesModel.RepeatedSamples >= highBoostService.GetNumber() && stagesModel2.RepeatedSamples >= highBoostService.GetNumber() && stagesModel.TargetClockMhz.HasValue && stagesModel2.TargetClockMhz.HasValue && stagesModel.BlocksPerSecond.HasValue && stagesModel2.BlocksPerSecond.HasValue && !(stagesModel.TargetClockMhz <= 0.0) && !(stagesModel.BlocksPerSecond <= 0.0))
		{
			if (stagesModel2.WheaCount <= 0 && stagesModel2.CalculationMismatches <= 0 && !(stagesModel2.TargetClockMhz < stagesModel.TargetClockMhz * (1.0 - highBoostService.GetAmount())) && !(stagesModel2.BlocksPerSecond < stagesModel.BlocksPerSecond * (1.0 - highBoostService.GetAmount2())))
			{
				return NoRegressionDetectedMode.NoRegressionDetected;
			}
			return NoRegressionDetectedMode.RegressionSuspected;
		}
		return NoRegressionDetectedMode.EvidenceInsufficient;
	}

	internal static ResultModel CreateResultModel(string value)
	{
		return new ResultModel
		{
			Result = NoRegressionDetectedMode.EvidenceInsufficient,
			Reason = value
		};
	}
}
