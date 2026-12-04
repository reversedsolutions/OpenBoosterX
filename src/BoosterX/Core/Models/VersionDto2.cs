using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VersionDto2
{
	[JsonProperty("version")]
	public string Version { get; set; }

	[JsonProperty("latency_baseline")]
	public ZeroPointDto Baseline { get; set; }

	[JsonProperty("latency_loaded")]
	public ZeroPointDto Loaded { get; set; }
}
