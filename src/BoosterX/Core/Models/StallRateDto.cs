using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class StallRateDto
{
	[JsonProperty("stall_rate")]
	public double? StallRate { get; set; }

	[JsonProperty("worst_five_mean_ms")]
	public double? WorstFiveMeanMs { get; set; }

	[JsonProperty("first_last_quartile_drift")]
	public double? FirstLastQuartileDrift { get; set; }

	[JsonProperty("local_deviation_p95")]
	public double? LocalDeviationP95 { get; set; }

	[JsonProperty("oscillation_rate")]
	public double? OscillationRate { get; set; }

	[JsonProperty("bimodal")]
	public bool? Bimodal { get; set; }
}
