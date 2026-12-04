using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameDto3
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("sha256")]
	public string Sha256 { get; set; }
}
