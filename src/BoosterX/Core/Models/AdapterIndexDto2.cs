using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class AdapterIndexDto2 : EngineVersionDto
{
	[JsonProperty("os")]
	public string Os { get; set; }

	[JsonProperty("adapter_index")]
	public int AdapterIndex { get; set; }

	[JsonProperty("adapter_name")]
	public string AdapterName { get; set; }

	[JsonProperty("d3d12")]
	public bool D3d12 { get; set; }

	[JsonProperty("hardware_adapter")]
	public bool HardwareAdapter { get; set; }

	[JsonProperty("attached_output")]
	public bool AttachedOutput { get; set; }

	[JsonProperty("display_available")]
	public bool? DisplayAvailable { get; set; }

	[JsonProperty("debugger_attached")]
	public bool? DebuggerAttached { get; set; }

	[JsonProperty("remote_session")]
	public bool? RemoteSession { get; set; }

	[JsonProperty("failure_codes")]
	public string[] FailureCodes { get; set; }

	[JsonProperty("timestamp_queries")]
	public bool TimestampQueries { get; set; }

	[JsonProperty("gpu_validation_infrastructure")]
	public bool GpuValidationInfrastructure { get; set; }

	[JsonProperty("present_data_embedded")]
	public bool PresentDataEmbedded { get; set; }

	[JsonProperty("can_start_official")]
	public bool CanStartOfficial { get; set; }

	[JsonProperty("reason")]
	public string Reason { get; set; }
}
