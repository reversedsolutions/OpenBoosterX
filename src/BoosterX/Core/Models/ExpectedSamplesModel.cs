using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ExpectedSamplesModel
{
	public int ExpectedSamples { get; set; }

	public int CapturedSamples { get; set; }

	public int TemperatureSamples { get; set; }

	public int LoadSamples { get; set; }

	public int ClockSamples { get; set; }

	public float? MaximumTemperatureCelsius { get; set; }

	public float? AverageLoadPercent { get; set; }

	public float? AverageEffectiveClockMhz { get; set; }

	public float? MaximumObservedPptWatts { get; set; }

	public float? MaximumObservedTdcAmps { get; set; }

	public float? MaximumObservedEdcAmps { get; set; }

	public float? MaximumPackagePowerWatts { get; set; }

	public double? AverageSampleIntervalMilliseconds { get; set; }

	public double? MaximumSampleGapMilliseconds { get; set; }

	public bool SoftTemperatureThresholdReached { get; set; }

	public int TargetClockSamples { get; set; }

	public int TargetUtilizationSamples { get; set; }

	public int TargetActivityMeasurementSamples { get; set; }

	public int TargetActivitySamples { get; set; }

	public float? AverageTargetEffectiveClockMhz { get; set; }

	public float? StableReportedCoreClockMhz { get; set; }

	public float? StableTargetEffectiveClockMhz { get; set; }

	public float? StableTargetActiveClockMhz { get; set; }

	public double? MinimumTargetActiveResidencyFraction { get; set; }

	public double? StableClockStretchPercent { get; set; }

	public double? StableClockStretchVariationPercent { get; set; }

	public int StableClockStretchSamples { get; set; }

	public IReadOnlyList<double> StableClockStretchWindows { get; set; } = Array.Empty<double>();


	public float? AverageTargetUtilizationPercent { get; set; }

	public string AggregateTemperatureSource { get; set; }

	public string AggregateLoadSource { get; set; }

	public string AggregateEffectiveClockSource { get; set; }

	public string TargetEffectiveClockSource { get; set; }

	public string TargetUtilizationSource { get; set; }

	public string TargetActivitySource { get; set; }

	public int AggregateSnapshotSamples { get; set; }

	public int UniqueAggregateSnapshotGenerations { get; set; }

	public double? MaximumAggregateSnapshotAgeMilliseconds { get; set; }

	public int StaleAggregateSnapshotSamples { get; set; }

	public int UnavailableAggregateSnapshotSamples { get; set; }

	public bool TemperatureTelemetryAvailable => TemperatureSamples > 0;

	public double SamplingCoverage
	{
		get
		{
			if (ExpectedSamples != 0)
			{
				return Math.Min(1.0, (double)CapturedSamples / (double)ExpectedSamples);
			}
			return 0.0;
		}
	}
}
