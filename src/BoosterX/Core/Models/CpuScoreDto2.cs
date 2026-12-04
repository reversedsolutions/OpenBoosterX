using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CpuScoreDto2
{
	[JsonProperty("cpu_score")]
	public double? Cpu { get; set; }

	[JsonProperty("gpu_score")]
	public double? Gpu { get; set; }

	[JsonProperty("model_version")]
	public string ModelVersion { get; set; }

	[JsonProperty("reference_profile")]
	public string ReferenceProfile { get; set; }

	[JsonProperty("candidate")]
	public bool? Candidate { get; set; }

	[JsonProperty("available")]
	public bool Available { get; set; }

	[JsonProperty("eligible")]
	public bool? Eligible { get; set; }

	[JsonProperty("ineligible_reason")]
	public string IneligibleReason { get; set; }

	[JsonProperty("ineligible_reasons")]
	public List<CodeDto4> IneligibleReasons { get; set; } = new List<CodeDto4>();


	[JsonProperty("performance")]
	public double? Performance { get; set; }

	[JsonProperty("core_latency")]
	public double? CoreLatency { get; set; }

	[JsonProperty("consistency")]
	public double? Consistency { get; set; }

	[JsonProperty("pc")]
	public double? Pc { get; set; }
}
