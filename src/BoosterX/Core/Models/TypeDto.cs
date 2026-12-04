using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class TypeDto
{
	[JsonProperty("type")]
	public string Type { get; set; }

	[JsonProperty("alternateIdType")]
	public string AlternateIdType { get; set; }

	[JsonProperty("alternateIdValue")]
	public string AlternateIdValue { get; set; }

	[JsonProperty("alternatedIdTypeString")]
	public string AlternatedIdTypeString { get; set; }
}
