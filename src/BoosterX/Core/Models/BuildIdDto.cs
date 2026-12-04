using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class BuildIdDto
{
	[JsonProperty("build_id")]
	public string BuildId { get; set; }

	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; } = "pcbx-submission-v1";


	[JsonProperty("submission_id")]
	public string SubmissionId { get; set; }

	[JsonProperty("identity")]
	public PolicyRevisionDto3 Identity { get; set; }

	[JsonProperty("run")]
	public TimestampUtcDto Run { get; set; }

	[JsonProperty("benchmark")]
	public ScoreClassDto Benchmark { get; set; }

	[JsonProperty("hardware")]
	public CpuDto Hardware { get; set; }

	[JsonProperty("metrics")]
	public CanonicalScoreInputsDto Metrics { get; set; }

	[JsonProperty("quality")]
	public EligibleDto Quality { get; set; }

	[JsonProperty("artifacts")]
	public ItemsDto Artifacts { get; set; }

	[JsonProperty("client")]
	public ClientProtocolDto Client { get; set; }

	[JsonProperty("integrity")]
	public CanonicalizationDto Integrity { get; set; }

	[JsonProperty("publication")]
	public PublishAliasDto Publication { get; set; }

	[JsonProperty("system_profile", NullValueHandling = (NullValueHandling)1)]
	public SchemaVersionDto SystemProfile { get; set; }
}
