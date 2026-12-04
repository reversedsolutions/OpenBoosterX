using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TransitionDto2
{
	[JsonProperty("transition")]
	public int Transition { get; set; }

	[JsonProperty("warmup")]
	public int Warmup { get; set; }

	[JsonProperty("cpu")]
	public int Cpu { get; set; }

	[JsonProperty("gpu")]
	public int Gpu { get; set; }

	[JsonProperty("combined")]
	public int Combined { get; set; }

	[JsonProperty("calibration")]
	public int Calibration { get; set; }

	[JsonProperty("latency_warmup")]
	public int LatencyWarmup { get; set; }

	[JsonProperty("latency_baseline")]
	public int LatencyBaseline { get; set; }

	[JsonProperty("latency_loaded")]
	public int LatencyLoaded { get; set; }
}
