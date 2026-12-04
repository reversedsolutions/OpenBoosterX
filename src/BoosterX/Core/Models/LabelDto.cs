using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class LabelDto
{
	[JsonProperty("id")]
	public string Id { get; set; }

	[JsonProperty("label")]
	public string Label { get; set; }

	[JsonProperty("current")]
	public bool Current { get; set; }

	[JsonProperty("policyRevision")]
	public long PolicyRevision { get; set; }

	public string DisplayName => (Current ? "● " : "Old · ") + Label;
}
