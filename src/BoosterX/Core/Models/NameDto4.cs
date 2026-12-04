using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameDto4
{
	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("width")]
	public int? Width { get; set; }

	[JsonProperty("height")]
	public int? Height { get; set; }

	[JsonProperty("refresh_hz")]
	public double? RefreshHz { get; set; }

	[JsonProperty("attached")]
	public bool Attached { get; set; }
}
