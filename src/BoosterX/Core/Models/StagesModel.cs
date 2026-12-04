using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class StagesModel
{
	public IReadOnlyList<StageModel2> Stages { get; set; }

	public string ConfigurationFingerprint { get; set; }

	public int RepeatedSamples { get; set; }

	public double? TargetClockMhz { get; set; }

	public double? BlocksPerSecond { get; set; }

	public float? MaximumTemperatureCelsius { get; set; }

	public int WheaCount { get; set; }

	public int CalculationMismatches { get; set; }
}
