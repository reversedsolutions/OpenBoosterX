using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StageModel2
{
	public string Stage { get; set; }

	public string WorkloadSignature { get; set; }

	public bool Continuous { get; set; }

	public long VerifiedBlocks { get; set; }

	public double ElapsedMilliseconds { get; set; }

	public int TelemetrySamples { get; set; }

	public double? TargetClockMhz { get; set; }

	public double? ReportedCoreClockMhz { get; set; }

	public double? StableEffectiveClockMhz { get; set; }

	public double? StableActiveClockMhz { get; set; }

	public double? MinimumActiveResidencyFraction { get; set; }

	public bool ClocksSynchronized { get; set; }

	public double? ClockStretchPercent { get; set; }

	public double? ClockStretchVariationPercent { get; set; }

	public int ClockStretchSamples { get; set; }

	public IReadOnlyList<double> ClockStretchWindows { get; set; } = Array.Empty<double>();


	public float? MaximumTemperatureCelsius { get; set; }

	public bool? PptSaturated { get; set; }

	public bool? TdcSaturated { get; set; }

	public bool? EdcSaturated { get; set; }

	public float? PackagePowerWatts { get; set; }

	public int? ActivePhysicalCoreCount { get; set; }

	public string OperatingConditionsFingerprint { get; set; }

	public double? MeasuredEnergyJoules { get; set; }

	public string EnergySource { get; set; }

	public bool EnergyMeasurementQualified { get; set; }

	public double BlocksPerSecond
	{
		get
		{
			if (!(ElapsedMilliseconds > 0.0))
			{
				return 0.0;
			}
			return (double)VerifiedBlocks * 1000.0 / ElapsedMilliseconds;
		}
	}
}
