using System;
using System.Linq;

namespace BoosterX.Core;

internal static class StageModelHelper
{
	internal static StageModel3 ResolveStageModel3(StageModel2 stageModel2, StageModel2 stageModel22, HighBoostService highBoostService)
	{
		DoubleHandler8 doubleHandler = highBoostService.GetDoubleHandler8();
		if (doubleHandler.IsValidStageModel2(stageModel2) && doubleHandler.IsValidStageModel2(stageModel22))
		{
			if (stageModel2.ClockStretchSamples < doubleHandler.GetNumber() || stageModel22.ClockStretchSamples < doubleHandler.GetNumber() || !stageModel2.ClocksSynchronized || !stageModel22.ClocksSynchronized || !(stageModel2.MinimumActiveResidencyFraction >= doubleHandler.GetAmount3()) || !(stageModel22.MinimumActiveResidencyFraction >= doubleHandler.GetAmount3()) || !IsValidDouble2(stageModel2.StableActiveClockMhz) || !IsValidDouble2(stageModel22.StableActiveClockMhz) || !IsValidDouble2(stageModel2.ReportedCoreClockMhz) || !IsValidDouble2(stageModel22.ReportedCoreClockMhz) || !IsValidDouble2(stageModel2.StableEffectiveClockMhz) || !IsValidDouble2(stageModel22.StableEffectiveClockMhz) || !IsValidDouble(stageModel2.ClockStretchPercent) || !IsValidDouble(stageModel22.ClockStretchPercent) || !IsValidDouble(stageModel2.ClockStretchVariationPercent) || !(stageModel22.ClockStretchWindows?.Count >= doubleHandler.GetNumber2()))
			{
				return new StageModel3
				{
					Stage = stageModel22.Stage,
					Classification = (doubleHandler.GetFlag() ? NotApplicableMode.EvidenceInsufficient : NotApplicableMode.NotApplicable)
				};
			}
			double amount = Math.Max(doubleHandler.GetAmount(), stageModel2.ClockStretchVariationPercent.Value * doubleHandler.GetAmount2());
			bool flag = stageModel22.ClockStretchPercent.Value - stageModel2.ClockStretchPercent.Value > amount && stageModel22.ClockStretchWindows.Count((double value2) => !double.IsNaN(value2) && !double.IsInfinity(value2) && value2 - stageModel2.ClockStretchPercent.Value > amount) >= doubleHandler.GetNumber2();
			return new StageModel3
			{
				Stage = stageModel22.Stage,
				Classification = ((!flag) ? NotApplicableMode.NoStretch : NotApplicableMode.ClockStretchSuspected),
				CoreClockMhz = stageModel22.ReportedCoreClockMhz,
				EffectiveClockMhz = stageModel22.StableEffectiveClockMhz,
				StretchPercent = stageModel22.ClockStretchPercent,
				BaselineEffectiveMhz = stageModel2.StableEffectiveClockMhz,
				CandidateEffectiveMhz = stageModel22.StableEffectiveClockMhz,
				AllowedAdditionalStretchPercent = amount
			};
		}
		return new StageModel3
		{
			Stage = stageModel22.Stage,
			Classification = NotApplicableMode.NotApplicable
		};
	}

	private static bool IsValidDouble(double? value)
	{
		if (value.HasValue && !double.IsNaN(value.Value))
		{
			return !double.IsInfinity(value.Value);
		}
		return false;
	}

	private static bool IsValidDouble2(double? value)
	{
		if (IsValidDouble(value))
		{
			return value > 0.0;
		}
		return false;
	}
}
