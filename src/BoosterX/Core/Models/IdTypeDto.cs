using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class IdTypeDto
{
	[JsonProperty("IdType")]
	public string IdType { get; set; }

	[JsonProperty("Value")]
	public string Value { get; set; }
}
