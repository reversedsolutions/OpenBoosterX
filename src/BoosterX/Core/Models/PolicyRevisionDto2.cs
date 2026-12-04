using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PolicyRevisionDto2
{
	[JsonProperty("policy_revision")]
	public long PolicyRevision { get; set; }

	[JsonProperty("policy_sha256")]
	public string PolicySha256 { get; set; }

	[JsonProperty("schema_version")]
	public string SchemaVersion { get; set; }

	[JsonProperty("engine_version")]
	public string EngineVersion { get; set; }

	[JsonProperty("benchmark_protocol_version")]
	public string BenchmarkProtocolVersion { get; set; }

	[JsonProperty("workload_version")]
	public string WorkloadVersion { get; set; }

	[JsonProperty("workload_fingerprint")]
	public string WorkloadFingerprint { get; set; }

	[JsonProperty("score_model_version")]
	public string ScoreModelVersion { get; set; }

	[JsonProperty("protocol_identity")]
	public VersionDto3 ProtocolIdentity { get; set; }

	[JsonProperty("execution_profile")]
	public VersionDto5 ExecutionProfile { get; set; }

	[JsonProperty("run_id")]
	public string RunId { get; set; }

	[JsonProperty("timestamp_utc")]
	public DateTimeOffset TimestampUtc { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("duration_ms")]
	public long DurationMs { get; set; }

	[JsonProperty("diagnostic_run")]
	public bool DiagnosticRun { get; set; }

	[JsonProperty("error_model")]
	public CodeDto Error { get; set; }

	[JsonProperty("system")]
	public RuntimeEnvironmentDto System { get; set; }

	[JsonProperty("adapters")]
	public List<IndexDto> Adapters { get; set; } = new List<IndexDto>();


	[JsonProperty("selection")]
	public AdapterIndexDto Selection { get; set; }

	[JsonProperty("presentation")]
	public ApiDto Presentation { get; set; }

	[JsonProperty("measurement")]
	public RawSchemaVersionDto2 Measurement { get; set; }

	[JsonProperty("latency_path")]
	public VersionDto2 LatencyPath { get; set; }

	[JsonProperty("score")]
	public CpuScoreDto2 Score { get; set; }

	[JsonProperty("quality")]
	public ClassificationVersionDto Quality { get; set; }

	[JsonProperty("present_data")]
	public LatencyBaselineDto PresentData { get; set; }

	[JsonProperty("phases")]
	public List<WarningsDto> Phases { get; set; } = new List<WarningsDto>();


	[JsonProperty("warnings")]
	public List<string> Warnings { get; set; } = new List<string>();

}
