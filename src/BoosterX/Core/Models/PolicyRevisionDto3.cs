using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PolicyRevisionDto3
{
	[JsonProperty("policy_revision")]
	public long PolicyRevision { get; set; }

	[JsonProperty("policy_sha256")]
	public string PolicySha256 { get; set; }

	[JsonProperty("run_id")]
	public string RunId { get; set; }

	[JsonProperty("engine_version")]
	public string EngineVersion { get; set; }

	[JsonProperty("engine_contract")]
	public string EngineContract { get; set; }

	[JsonProperty("benchmark_protocol")]
	public string BenchmarkProtocol { get; set; }

	[JsonProperty("workload_version")]
	public string WorkloadVersion { get; set; }

	[JsonProperty("workload_fingerprint")]
	public string WorkloadFingerprint { get; set; }

	[JsonProperty("result_schema")]
	public string ResultSchema { get; set; }

	[JsonProperty("raw_schema")]
	public int RawSchema { get; set; }

	[JsonProperty("statistics_version")]
	public string StatisticsVersion { get; set; }

	[JsonProperty("score_model")]
	public string ScoreModel { get; set; }

	[JsonProperty("quality_model")]
	public string QualityModel { get; set; }

	[JsonProperty("protocol_manifest_version")]
	public string ProtocolManifestVersion { get; set; }

	[JsonProperty("run_manifest_version")]
	public string RunManifestVersion { get; set; }

	[JsonProperty("engine_exe_sha256")]
	public string EngineExeSha256 { get; set; }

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

	[JsonProperty("execution_profile_version")]
	public string ExecutionProfileVersion { get; set; }

	[JsonProperty("execution_profile_kind")]
	public string ExecutionProfileKind { get; set; }

	[JsonProperty("execution_profile_hash")]
	public string ExecutionProfileHash { get; set; }

	[JsonProperty("enabled_tests")]
	public List<string> EnabledTests { get; set; } = new List<string>();


	[JsonProperty("effective_durations_ms")]
	public TransitionDto2 EffectiveDurationsMs { get; set; }

	[JsonIgnore]
	public TransitionDto2 TransitionDto2 => EffectiveDurationsMs;
}
