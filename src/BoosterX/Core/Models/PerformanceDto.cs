using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PerformanceDto
{
	[JsonProperty("pc")]
	public double Pc { get; set; }

	[JsonProperty("performance")]
	public double Performance { get; set; }

	[JsonProperty("core_latency")]
	public double CoreLatency { get; set; }

	[JsonProperty("consistency")]
	public double Consistency { get; set; }
}
