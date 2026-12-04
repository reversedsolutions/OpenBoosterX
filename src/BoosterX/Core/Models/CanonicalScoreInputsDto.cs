using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CanonicalScoreInputsDto
{
	[JsonProperty("canonical_score_inputs")]
	public CpuThroughputFpsDto CanonicalScoreInputs { get; set; }

	[JsonProperty("optional_display_latency")]
	public AvailableDto OptionalDisplayLatency { get; set; }

	[JsonProperty("diagnostics", NullValueHandling = (NullValueHandling)1)]
	public SchemaVersionDto4 Diagnostics { get; set; }
}
