using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class TypeDto2
{
	[JsonProperty("T")]
	public AutorunsMode Type { get; set; }

	[JsonProperty("N")]
	public string Name { get; set; }

	[JsonProperty("S")]
	public string State { get; set; }

	[JsonIgnore]
	public byte[] Byte { get; set; }

	[JsonIgnore]
	public byte[] Byte2 { get; set; }

	[JsonIgnore]
	public string Name2 { get; set; }
}
