using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VersionDto4
{
	[JsonProperty("version")]
	public string Version { get; set; }

	[JsonProperty("value")]
	public int Value { get; set; }
}
