using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TotalInstalledBytesDto
{
	[JsonProperty("total_installed_bytes")]
	public long? TotalInstalledBytes { get; set; }

	[JsonProperty("ddr_generation")]
	public string DdrGeneration { get; set; }

	[JsonProperty("configured_speed_bucket")]
	public string ConfiguredSpeedBucket { get; set; }

	[JsonProperty("module_count")]
	public int? ModuleCount { get; set; }
}
