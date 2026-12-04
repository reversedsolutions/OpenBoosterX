using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class AvailableDto
{
	[JsonProperty("available")]
	public bool Available { get; set; }

	[JsonProperty("baseline_p50_ms")]
	public double? BaselineP50Ms { get; set; }

	[JsonProperty("baseline_p95_ms")]
	public double? BaselineP95Ms { get; set; }

	[JsonProperty("baseline_p99_ms")]
	public double? BaselineP99Ms { get; set; }

	[JsonProperty("loaded_p50_ms")]
	public double? LoadedP50Ms { get; set; }

	[JsonProperty("loaded_p95_ms")]
	public double? LoadedP95Ms { get; set; }

	[JsonProperty("loaded_p99_ms")]
	public double? LoadedP99Ms { get; set; }
}
