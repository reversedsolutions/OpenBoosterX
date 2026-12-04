using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CpuDto2
{
	[JsonProperty("os")]
	public string Os { get; set; }

	[JsonProperty("cpu")]
	public string Cpu { get; set; }

	[JsonProperty("adapter_index")]
	public int AdapterIndex { get; set; }

	[JsonProperty("adapter")]
	public string Adapter { get; set; }

	[JsonProperty("selection_reason")]
	public string SelectionReason { get; set; }

	[JsonProperty("output")]
	public string Output { get; set; }
}
