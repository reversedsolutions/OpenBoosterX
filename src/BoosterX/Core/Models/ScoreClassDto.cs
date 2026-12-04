using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ScoreClassDto
{
	[JsonProperty("score_class")]
	public CandidateMode ScoreClass { get; set; }

	[JsonProperty("reference_profile")]
	public string ReferenceProfile { get; set; }

	[JsonProperty("score_available")]
	public bool ScoreAvailable { get; set; }

	[JsonProperty("score_eligible")]
	public bool ScoreEligible { get; set; }

	[JsonProperty("client_reported_score")]
	public PerformanceDto ClientReportedScore { get; set; }
}
