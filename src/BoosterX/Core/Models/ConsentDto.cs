using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ConsentDto
{
	[JsonProperty("consent")]
	public bool Consent { get; set; }
}
