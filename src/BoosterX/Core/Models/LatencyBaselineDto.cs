using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class LatencyBaselineDto
{
	[JsonProperty("latency_baseline")]
	public SubmittedDto Baseline { get; set; }

	[JsonProperty("latency_loaded")]
	public SubmittedDto Loaded { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("matched")]
	public long Matched { get; set; }

	[JsonProperty("correlated_valid")]
	public long CorrelatedValid { get; set; }

	[JsonProperty("incomplete")]
	public long Incomplete { get; set; }
}
