using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ConfigDto : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.Ready;

	[JsonProperty("config")]
	public ApiEndpointDto Config { get; set; }

	[JsonProperty("user")]
	public UsernameDto User { get; set; }

	[JsonProperty("v")]
	public int Version { get; set; }
}
