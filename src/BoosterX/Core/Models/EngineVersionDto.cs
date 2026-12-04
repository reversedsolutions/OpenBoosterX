using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal class EngineVersionDto
{
	[JsonProperty("engine_version")]
	public string EngineVersion { get; set; }

	[JsonProperty("engine_contract_version")]
	public string EngineContractVersion { get; set; }

	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; }

	[JsonProperty("result_schema_version")]
	public string ResultSchemaVersion { get; set; }

	[JsonProperty("run_manifest_schema_version")]
	public string RunManifestSchemaVersion { get; set; }

	[JsonProperty("error_schema_version")]
	public string ErrorSchemaVersion { get; set; }
}
