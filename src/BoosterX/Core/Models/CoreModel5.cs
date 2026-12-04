using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CoreModel5
{
	public NormalizedCoreIndexModel Core { get; set; }

	public State5 State { get; set; }

	public PassedMode2? Status { get; set; }

	public IReadOnlyList<WorkloadPerformanceModel> Stages { get; set; } = Array.Empty<WorkloadPerformanceModel>();


	public IReadOnlyList<string> RemainingStages { get; set; } = Array.Empty<string>();


	public ReadyModel Settling { get; set; }

	public int? AppliedCurveOptimizer { get; set; }

	public long CalculationBlocksCompleted => Stages.Sum((WorkloadPerformanceModel workloadPerfor3) => workloadPerfor3.CalculationBlocksCompleted);

	public int CalculationErrorCount => Stages.Sum((WorkloadPerformanceModel workloadPerfor4) => workloadPerfor4.CalculationErrorCount);

	public int WheaEventCount => Stages.Sum((WorkloadPerformanceModel workloadPerfor5) => workloadPerfor5.WheaEvents.Count);

	public float? MaximumTemperatureCelsius => Stages.Where((WorkloadPerformanceModel workloadPerfor6) => workloadPerfor6.Telemetry?.MaximumTemperatureCelsius.HasValue ?? false).Select((Func<WorkloadPerformanceModel, float?>)((WorkloadPerformanceModel workloadPerfor7) => workloadPerfor7.Telemetry.MaximumTemperatureCelsius.Value)).Max();

	public float? AverageEffectiveClockMhz => ResolveSingle(Stages.Select((WorkloadPerformanceModel workloadPerfor8) => workloadPerfor8.Telemetry?.AverageEffectiveClockMhz));

	public float? AverageTargetEffectiveClockMhz => ResolveSingle(Stages.Select((WorkloadPerformanceModel workloadPerfor9) => workloadPerfor9.Telemetry?.AverageTargetEffectiveClockMhz));

	public float? AverageLoadPercent => ResolveSingle(Stages.Select((WorkloadPerformanceModel workloadPerfor10) => workloadPerfor10.Telemetry?.AverageLoadPercent));

	public TimeSpan Duration => TimeSpan.FromTicks(Stages.Sum((WorkloadPerformanceModel workloadPerfor11) => workloadPerfor11.Duration.Ticks));

	public double BlocksPerSecond
	{
		get
		{
			if (!(Duration.TotalSeconds > 0.0))
			{
				return 0.0;
			}
			return (double)CalculationBlocksCompleted / Duration.TotalSeconds;
		}
	}

	private static float? ResolveSingle(IEnumerable<float?> items)
	{
		float[] array = items.Where((float? value12) => value12.HasValue).Select((float? value13) => value13.Value).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		return array.Average();
	}
}
