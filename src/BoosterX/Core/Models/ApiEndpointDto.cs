using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ApiEndpointDto
{
	[JsonProperty("api_endpoint")]
	public string ApiEndpoint { get; set; }

	[JsonProperty("cdn_host")]
	public string CdnHost { get; set; }

	[JsonProperty("environment")]
	public string Environment { get; set; }
}
