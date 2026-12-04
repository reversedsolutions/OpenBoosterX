using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class RawSchemaVersionDto : EngineVersionDto
{
	[JsonProperty("raw_schema_version")]
	public int RawSchemaVersion { get; set; }

	[JsonProperty("statistics_model_version")]
	public string StatisticsModelVersion { get; set; }

	[JsonProperty("score_model_version")]
	public string ScoreModelVersion { get; set; }

	[JsonProperty("workload_version")]
	public string WorkloadVersion { get; set; }

	[JsonProperty("workload_fingerprint")]
	public string WorkloadFingerprint { get; set; }

	[JsonProperty("protocol_identity_version")]
	public string ProtocolIdentityVersion { get; set; }

	[JsonProperty("protocol_identity_hash")]
	public string ProtocolIdentityHash { get; set; }

	[JsonProperty("reference_profile_id")]
	public string ReferenceProfileId { get; set; }

	[JsonProperty("reference_profile_hash")]
	public string ReferenceProfileHash { get; set; }

	[JsonProperty("duration_profile_id")]
	public string DurationProfileId { get; set; }
}
