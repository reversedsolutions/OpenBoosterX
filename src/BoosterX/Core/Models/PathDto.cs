using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PathDto
{
	[JsonProperty("path")]
	public string Path { get; set; }

	[JsonProperty("size")]
	public long Size { get; set; }

	[JsonProperty("sha256")]
	public string Sha256 { get; set; }
}
