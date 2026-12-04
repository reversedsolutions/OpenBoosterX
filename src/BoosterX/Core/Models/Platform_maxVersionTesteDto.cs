using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class Platform_maxVersionTesteDto
{
	[JsonProperty("platform.maxVersionTested")]
	public long Platform_maxVersionTested { get; set; }

	[JsonProperty("platform.minVersion")]
	public long Platform_minVersion { get; set; }

	[JsonProperty("platform.target")]
	public int Platform_target { get; set; }
}
