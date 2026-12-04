using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark.Online.Contracts;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ProtocolVersionDto3
{
	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; } = "pcbx-submission-response-v1";


	[JsonProperty("submission_id")]
	public string SubmissionId { get; set; }

	[JsonProperty("status")]
	public AcceptedMode Status { get; set; }

	[JsonProperty("reason_codes")]
	public List<BoosterXExceptionKind> ReasonCodes { get; set; } = new List<BoosterXExceptionKind>();


	[JsonProperty("suspicion_codes")]
	public List<BoosterXOptionKind16> SuspicionCodes { get; set; } = new List<BoosterXOptionKind16>();


	[JsonProperty("client_reported_score")]
	public double? ClientReportedScore { get; set; }

	[JsonProperty("recomputed_score")]
	public double? RecomputedScore { get; set; }

	[JsonProperty("score_mismatch")]
	public double? ScoreMismatch { get; set; }

	[JsonProperty("leaderboard_eligible")]
	public bool LeaderboardEligible { get; set; }

	[JsonProperty("verification_level")]
	public PcBenchmarkVerificationLevel VerificationLevel { get; set; }

	[JsonProperty("ranks")]
	public List<ScopeDto> Ranks { get; set; } = new List<ScopeDto>();


	[JsonProperty("required_artifacts")]
	public List<NameDto> RequiredArtifacts { get; set; } = new List<NameDto>();


	[JsonProperty("score_model")]
	public string ScoreModel { get; set; }

	[JsonProperty("reference_profile")]
	public string ReferenceProfile { get; set; }

	[JsonProperty("retry_after_seconds")]
	public int? RetryAfterSeconds { get; set; }
}
