using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class BuildIdDto2
{
	[JsonProperty("build_id")]
	public string BuildId { get; set; }

	[JsonProperty("engine_contract_version")]
	public string EngineContractVersion { get; set; }

	[JsonProperty("identity")]
	public EngineDto Identity { get; set; }

	[JsonProperty("modes")]
	public List<string> Modes { get; set; } = new List<string>();


	[JsonProperty("artifacts")]
	public BenchmarkRequiredDto Artifacts { get; set; }

	[JsonProperty("capability_flags")]
	public List<string> CapabilityFlags { get; set; } = new List<string>();

}
