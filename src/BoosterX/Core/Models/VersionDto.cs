using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VersionDto
{
	[JsonProperty("version")]
	public int Version { get; set; } = 2;


	[JsonProperty("publish_alias")]
	public bool PublishAlias { get; set; }

	[JsonProperty("public_alias")]
	public string PublicAlias { get; set; }

	[JsonProperty("publish_pro_badge")]
	public bool PublishProBadge { get; set; }

	[JsonProperty("publish_optimization_index")]
	public bool PublishOptimizationIndex { get; set; }

	[JsonProperty("share_memory")]
	public bool ShareMemory { get; set; }

	[JsonProperty("share_windows_and_drivers")]
	public bool ShareWindowsAndDrivers { get; set; }

	[JsonProperty("share_motherboard_and_bios")]
	public bool ShareMotherboardAndBios { get; set; }

	[JsonProperty("share_display")]
	public bool ShareDisplay { get; set; }

	[JsonProperty("share_benchmark_environment")]
	public bool ShareBenchmarkEnvironment { get; set; }

	[JsonProperty("share_advanced_diagnostics")]
	public bool ShareAdvancedDiagnostics { get; set; }
}
