using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ProtocolVersionDto4
{
	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; } = "pcbx-submission-response-v1";


	[JsonProperty("submission_id")]
	public string SubmissionId { get; set; }

	[JsonProperty("validity")]
	public ValidityKind Validity { get; set; }

	[JsonProperty("visibility")]
	public VisibleMode Visibility { get; set; }

	[JsonProperty("verification")]
	public VerificationKind Verification { get; set; }

	[JsonProperty("ranking_class")]
	public CandidateMode RankingClass { get; set; }

	[JsonProperty("representative_state")]
	public RepresentativeStateKind RepresentativeState { get; set; }

	[JsonProperty("leaderboard_eligible")]
	public bool LeaderboardEligible { get; set; }

	[JsonProperty("recomputed_score")]
	public double? RecomputedScore { get; set; }

	[JsonProperty("raw_required")]
	public bool RawRequired { get; set; }

	[JsonProperty("received_utc")]
	public string ReceivedUtc { get; set; }
}
