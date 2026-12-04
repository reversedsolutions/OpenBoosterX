using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class MaxTestedDto
{
	[JsonProperty("MaxTested")]
	public long MaxTested { get; set; }

	[JsonProperty("MinVersion")]
	public long MinVersion { get; set; }

	[JsonProperty("PlatformName")]
	public string PlatformName { get; set; }
}
