using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ClientIdDto
{
	[JsonProperty("v")]
	public int Version { get; set; }

	[JsonProperty("client_id")]
	public string ClientId { get; set; }
}
