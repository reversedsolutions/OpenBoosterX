using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameDto
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("sha256")]
	public string Sha256 { get; set; }

	[JsonProperty("content_encoding")]
	public string ContentEncoding { get; set; }
}
