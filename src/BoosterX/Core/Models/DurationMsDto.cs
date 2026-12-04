using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class DurationMsDto
{
	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonProperty("duration_ms")]
	public CountDto DurationMs { get; set; }
}
