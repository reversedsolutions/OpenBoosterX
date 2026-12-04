using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PolicyRevisionDto
{
	[JsonProperty("policy_revision")]
	public long PolicyRevision { get; set; }

	[JsonProperty("policy_sha256")]
	public string PolicySha256 { get; set; }

	[JsonProperty("engine")]
	public string Engine { get; set; }

	[JsonProperty("exe_sha256")]
	public string ExeSha256 { get; set; }

	[JsonProperty("protocol")]
	public string Protocol { get; set; }

	[JsonProperty("result_schema")]
	public string ResultSchema { get; set; }

	[JsonProperty("raw_schema")]
	public int RawSchema { get; set; }

	[JsonProperty("statistics")]
	public string Statistics { get; set; }

	[JsonProperty("score")]
	public string Score { get; set; }

	[JsonProperty("workload")]
	public string Workload { get; set; }

	[JsonProperty("fingerprint")]
	public string Fingerprint { get; set; }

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

	[JsonProperty("execution_profile_durations_ms")]
	public string ExecutionProfileDurationsMs { get; set; }

	[JsonProperty("enabled_tests")]
	[JsonConverter(typeof(CustomJsonConverter3))]
	public List<string> EnabledTests { get; set; } = new List<string>();

}
