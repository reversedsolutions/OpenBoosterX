using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class EventsDto
{
	[JsonProperty("events")]
	public long? Events { get; set; }

	[JsonProperty("buffers")]
	public long? Buffers { get; set; }

	[JsonProperty("overflowed_presents")]
	public long? OverflowedPresents { get; set; }
}
