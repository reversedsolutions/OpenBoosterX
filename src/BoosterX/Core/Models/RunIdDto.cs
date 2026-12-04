using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark.Online.Contracts;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class RunIdDto
{
	[JsonProperty("run_id")]
	public string RunId { get; set; }

	[JsonProperty("submission_id")]
	public string SubmissionId { get; set; }

	[JsonProperty("status")]
	public NotSubmittedMode Status { get; set; }

	[JsonProperty("verification_level")]
	public PcBenchmarkVerificationLevel VerificationLevel { get; set; }

	[JsonProperty("server_recomputed_score")]
	public double? ServerRecomputedScore { get; set; }

	[JsonProperty("protocol_identity_hash")]
	public string ProtocolIdentityHash { get; set; }

	[JsonProperty("ranks")]
	public List<ScopeDto> Ranks { get; set; } = new List<ScopeDto>();


	[JsonProperty("last_reason_code")]
	public BoosterXExceptionKind? LastReasonCode { get; set; }

	[JsonProperty("last_attempt_utc")]
	public DateTimeOffset LastAttemptUtc { get; set; }

	[JsonProperty("raw_upload_consent")]
	public bool RawUploadConsent { get; set; }

	[JsonProperty("raw_ticket_submission_id")]
	public string RawTicketSubmissionId { get; set; }

	[JsonProperty("required_artifacts")]
	public List<NameDto> RequiredArtifacts { get; set; } = new List<NameDto>();

}
