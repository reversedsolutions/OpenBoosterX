using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class NameDto5
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("kind")]
	public ResultMode Kind { get; set; }

	[JsonProperty("size_bytes")]
	public long SizeBytes { get; set; }

	[JsonProperty("sha256")]
	public string Sha256 { get; set; }

	[JsonProperty("required")]
	public bool Required { get; set; }

	[JsonProperty("upload_policy")]
	public string UploadPolicy { get; set; }

	[JsonProperty("content_encoding")]
	public string ContentEncoding { get; set; }
}
