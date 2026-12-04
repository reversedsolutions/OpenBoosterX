using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class UriDto
{
	[JsonProperty("Uri")]
	public string Uri { get; set; }

	[JsonProperty("Rank")]
	public long Rank { get; set; }
}
