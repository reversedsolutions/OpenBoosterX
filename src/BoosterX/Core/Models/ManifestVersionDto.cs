using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ManifestVersionDto
{
	[JsonProperty("manifest_version")]
	public string ManifestVersion { get; set; }

	[JsonProperty("identity")]
	public PolicyRevisionDto4 Identity { get; set; }

	[JsonProperty("build")]
	public ExeSha256Dto Build { get; set; }
}
