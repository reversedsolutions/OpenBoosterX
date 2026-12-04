using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class OutputWritableDto
{
	[JsonProperty("output_writable")]
	public bool OutputWritable { get; set; }

	[JsonProperty("exe_integrity")]
	public bool ExeIntegrity { get; set; }

	[JsonProperty("engine_contract_integrity")]
	public bool EngineContractIntegrity { get; set; }

	[JsonProperty("protocol_manifest_integrity")]
	public bool ProtocolManifestIntegrity { get; set; }

	[JsonProperty("shader_integrity")]
	public bool ShaderIntegrity { get; set; }

	[JsonProperty("d3d12")]
	public bool D3d12 { get; set; }

	[JsonProperty("timestamp_queries")]
	public bool TimestampQueries { get; set; }

	[JsonProperty("gpu_validation_infrastructure")]
	public bool GpuValidationInfrastructure { get; set; }

	[JsonProperty("workload_fingerprint")]
	public bool WorkloadFingerprint { get; set; }
}
