using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CumulativeMsDto
{
	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonProperty("cumulative_ms")]
	public CountDto CumulativeMs { get; set; }
}
