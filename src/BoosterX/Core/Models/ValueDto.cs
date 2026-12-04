using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ValueDto
{
	[JsonProperty("value")]
	public string Value { get; set; }

	[JsonProperty("resolved")]
	public bool Resolved { get; set; }

	[JsonProperty("resolution")]
	public string Resolution { get; set; }
}
