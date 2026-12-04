using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class ClassificationModelHelper
{
	internal static ClassificationModel ResolveClassificationModel(AmdAutoCoOptionManager amdAutoCoOptionManager, IReadOnlyList<WorkloadPerformanceModel> items, CoreModel2 coreModel2, bool flag3, NormalizedCoreIndexModelManager input4)
	{
		IReadOnlyList<WorkloadPerformanceModel> readOnlyList = items ?? Array.Empty<WorkloadPerformanceModel>();
		bool flag4 = flag3;
		WorkloadPerformanceModel workloadPerformanceModel = readOnlyList.FirstOrDefault((WorkloadPerformanceModel workloadPerfor9) => workloadPerfor9.Status != PassedMode2.Passed);
		WorkloadPerformanceModel workloadPerformanceModel2 = ((readOnlyList.Count > 0) ? readOnlyList[readOnlyList.Count - 1] : null);
		PassedMode2 passedMode = (flag4 ? PassedMode2.Cancelled : (workloadPerformanceModel?.Status ?? workloadPerformanceModel2?.Status ?? PassedMode2.EvidenceInsufficient));
		bool flag5;
		if (flag5 = !flag4 && readOnlyList.Count > 0 && readOnlyList.Count == (amdAutoCoOptionManager?.GetReadOnlyList().Count ?? 0) && readOnlyList.All((WorkloadPerformanceModel workloadPerfor10) => workloadPerfor10.Status == PassedMode2.Passed))
		{
			passedMode = PassedMode2.Passed;
		}
		WorkloadPerformanceModel workloadPerformanceModel3 = workloadPerformanceModel ?? workloadPerformanceModel2;
		PassedMode passedMode2 = (flag4 ? PassedMode.Cancelled : ((flag5 || workloadPerformanceModel != null) ? StresserXErrorHelper.ResolvePassedMode(workloadPerformanceModel3 ?? new WorkloadPerformanceModel
		{
			Status = passedMode
		}, (coreModel2 == null || !coreModel2.Validate()) ? (coreModel2?.Core?.NormalizedCoreIndex).GetValueOrDefault(-1) : (-1), coreModel2?.GetReadOnlyList()) : PassedMode.InfrastructureFailure));
		ClassificationModel obj = new ClassificationModel
		{
			Classification = passedMode2,
			Status = passedMode
		};
		object obj2;
		if (!flag4)
		{
			if (workloadPerformanceModel3 != null)
			{
				obj2 = workloadPerformanceModel3.Failure;
				if (obj2 != null)
				{
					goto IL_0198;
				}
			}
			obj2 = (flag5 ? "Passed" : passedMode2.ToString());
		}
		else
		{
			obj2 = "ValidationCancelledAtStepBoundary";
		}
		goto IL_0198;
		IL_0198:
		obj.Reason = (string)obj2;
		obj.WorkloadStage = workloadPerformanceModel3?.WorkloadStage;
		IReadOnlyList<int> failureCoreIndices;
		if (passedMode2 == PassedMode.CandidateInstability && passedMode == PassedMode2.CalculationMismatch)
		{
			failureCoreIndices = ResolveInt32(workloadPerformanceModel3, coreModel2, input4);
		}
		else
		{
			IReadOnlyList<int> readOnlyList2 = Array.Empty<int>();
			failureCoreIndices = readOnlyList2;
		}
		obj.FailureCoreIndices = failureCoreIndices;
		obj.Synthetic = false;
		obj.Performance = ResolveStagesModel(readOnlyList, coreModel2?.GetBootIdentityModel()?.VectorFingerprint, coreModel2?.GetText2());
		return obj;
	}

	private static IReadOnlyList<int> ResolveInt32(WorkloadPerformanceModel workloadPerformanceModel, CoreModel2 coreModel2, NormalizedCoreIndexModelManager input2)
	{
		GroupModel groupModel5 = workloadPerformanceModel?.FirstCalculationMismatch?.VerifiedLogicalProcessor;
		if (groupModel5 != null && input2 != null && workloadPerformanceModel.CalculationErrorCount > 0 && workloadPerformanceModel.TargetedLogicalProcessors.Count((GroupModel groupModel2) => groupModel2.Group == groupModel5.Group && groupModel2.Index == groupModel5.Index) == 1)
		{
			NormalizedCoreIndexModel[] array = input2.GetReadOnlyList().Where((NormalizedCoreIndexModel normalizedCore3) => normalizedCore3.LogicalProcessors.Any((GroupModel groupModel4) => groupModel4.Group == groupModel5.Group && groupModel4.Index == groupModel5.Index)).ToArray();
			if (array.Length != 1)
			{
				return Array.Empty<int>();
			}
			int normalizedCoreIndex = array[0].NormalizedCoreIndex;
			if (coreModel2 != null)
			{
				int? num = coreModel2.GetReadOnlyList()?.Count;
				int num2 = 0;
				if (num > 0)
				{
					if (!coreModel2.GetReadOnlyList().Contains(normalizedCoreIndex))
					{
						return Array.Empty<int>();
					}
					return new BoosterX.Core.SingleItemReadOnlyList<int>(normalizedCoreIndex);
				}
			}
			if (coreModel2 != null && coreModel2.Core?.NormalizedCoreIndex == normalizedCoreIndex)
			{
				return new BoosterX.Core.SingleItemReadOnlyList<int>(normalizedCoreIndex);
			}
			return Array.Empty<int>();
		}
		return Array.Empty<int>();
	}

	internal static StagesModel ResolveStagesModel(IReadOnlyList<WorkloadPerformanceModel> items, string text, string text2)
	{
		if (items != null && items.Count != 0)
		{
			double? amount = null;
			double? amount2 = null;
			double? amount3 = null;
			if (!string.IsNullOrWhiteSpace(text2))
			{
				try
				{
					JObject jObject = JObject.CreateString(text2);
					amount = (double?)jObject["Ppt"];
					amount2 = (double?)jObject["Tdc"];
					amount3 = (double?)jObject["Edc"];
				}
				catch (BoosterXException3)
				{
				}
			}
			int repeatedSamples = items.Sum((WorkloadPerformanceModel workloadPerfor11) => workloadPerfor11.Telemetry?.CapturedSamples ?? 0);
			List<float> list = items.Select((WorkloadPerformanceModel workloadPerfor12) => workloadPerfor12.Telemetry?.MaximumTemperatureCelsius).Where((float? value13) => value13.HasValue).Select((float? value14) => value14.Value)
				.ToList();
			return new StagesModel
			{
				RepeatedSamples = repeatedSamples,
				ConfigurationFingerprint = text,
				Stages = items.Select(delegate(WorkloadPerformanceModel workloadPerfor6)
				{
					StageModel2 obj = new StageModel2
					{
						Stage = workloadPerfor6.WorkloadStage,
						WorkloadSignature = workloadPerfor6.WorkloadPerformance?.WorkloadSignature,
						Continuous = (workloadPerfor6.WorkloadPerformance?.Continuous ?? false),
						VerifiedBlocks = (workloadPerfor6.WorkloadPerformance?.VerifiedBlocks ?? 0L),
						ElapsedMilliseconds = (workloadPerfor6.WorkloadPerformance?.ElapsedMilliseconds ?? 0.0),
						TelemetrySamples = (workloadPerfor6.Telemetry?.TargetClockSamples ?? 0),
						TargetClockMhz = (workloadPerfor6.Telemetry?.StableTargetEffectiveClockMhz ?? workloadPerfor6.Telemetry?.AverageTargetEffectiveClockMhz),
						ReportedCoreClockMhz = workloadPerfor6.Telemetry?.StableReportedCoreClockMhz,
						StableEffectiveClockMhz = workloadPerfor6.Telemetry?.StableTargetEffectiveClockMhz,
						StableActiveClockMhz = workloadPerfor6.Telemetry?.StableTargetActiveClockMhz,
						MinimumActiveResidencyFraction = workloadPerfor6.Telemetry?.MinimumTargetActiveResidencyFraction
					};
					ExpectedSamplesModel telemetry = workloadPerfor6.Telemetry;
					obj.ClocksSynchronized = telemetry != null && telemetry.StableClockStretchSamples > 0;
					obj.ClockStretchPercent = workloadPerfor6.Telemetry?.StableClockStretchPercent;
					obj.ClockStretchVariationPercent = workloadPerfor6.Telemetry?.StableClockStretchVariationPercent;
					obj.ClockStretchSamples = workloadPerfor6.Telemetry?.StableClockStretchSamples ?? 0;
					ExpectedSamplesModel telemetry2 = workloadPerfor6.Telemetry;
					object obj2;
					if (telemetry2 != null)
					{
						obj2 = telemetry2.StableClockStretchWindows;
						if (obj2 != null)
						{
							goto IL_0277;
						}
					}
					obj2 = Array.Empty<double>();
					goto IL_0277;
					IL_0277:
					obj.ClockStretchWindows = (IReadOnlyList<double>)obj2;
					obj.MaximumTemperatureCelsius = workloadPerfor6.Telemetry?.MaximumTemperatureCelsius;
					obj.ActivePhysicalCoreCount = ((workloadPerfor6.TargetCoreEvidence != null) ? new int?(1) : null);
					obj.OperatingConditionsFingerprint = text2;
					obj.PptSaturated = ResolveBoolean(workloadPerfor6.Telemetry?.MaximumObservedPptWatts, amount);
					obj.TdcSaturated = ResolveBoolean(workloadPerfor6.Telemetry?.MaximumObservedTdcAmps, amount2);
					obj.EdcSaturated = ResolveBoolean(workloadPerfor6.Telemetry?.MaximumObservedEdcAmps, amount3);
					obj.PackagePowerWatts = workloadPerfor6.Telemetry?.MaximumPackagePowerWatts;
					return obj;
				}).ToArray(),
				MaximumTemperatureCelsius = ((list.Count > 0) ? new float?(list.Max()) : null),
				WheaCount = items.Sum((WorkloadPerformanceModel workloadPerfor15) => workloadPerfor15.WheaEvents?.Count ?? 0),
				CalculationMismatches = items.Sum((WorkloadPerformanceModel workloadPerfor16) => workloadPerfor16.CalculationErrorCount)
			};
		}
		return null;
	}

	internal static bool? ResolveBoolean(float? value, double? amount)
	{
		if (value.HasValue && value.GetValueOrDefault() > 0f && amount.HasValue && !(amount.GetValueOrDefault() <= 0.0))
		{
			return (double)value.Value >= 0.97 * amount.Value;
		}
		return null;
	}
}
