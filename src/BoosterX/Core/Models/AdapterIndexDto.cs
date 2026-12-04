using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class AdapterIndexDto
{
	[JsonProperty("adapter_index")]
	public int AdapterIndex { get; set; }

	[JsonProperty("output")]
	public string Output { get; set; }
}
