using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ManifestVersionDto2
{
	[JsonProperty("manifest_version")]
	public string ManifestVersion { get; set; }

	[JsonProperty("engine_contract_version")]
	public string EngineContractVersion { get; set; }

	[JsonProperty("run_id")]
	public string RunId { get; set; }

	[JsonProperty("mode")]
	public string Mode { get; set; }

	[JsonProperty("started_utc")]
	public DateTimeOffset StartedUtc { get; set; }

	[JsonProperty("finalized_utc")]
	public DateTimeOffset? FinalizedUtc { get; set; }

	[JsonProperty("finalized")]
	public bool Finalized { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("identity")]
	public PolicyRevisionDto Identity { get; set; }

	[JsonProperty("hardware")]
	public CpuDto2 Hardware { get; set; }

	[JsonProperty("diagnostic_run")]
	public bool DiagnosticRun { get; set; }

	[JsonProperty("run_quality")]
	public ClassificationVersionDto RunQuality { get; set; }

	[JsonProperty("artifacts")]
	public List<PathDto> Artifacts { get; set; } = new List<PathDto>();

}
