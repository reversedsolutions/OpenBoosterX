using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class MaxVersionDto
{
	[JsonProperty("MaxVersion")]
	public long MaxVersion { get; set; }

	[JsonProperty("MinVersion")]
	public long MinVersion { get; set; }

	[JsonProperty("PlatformName")]
	public string PlatformName { get; set; }
}
