using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ClientProtocolDto
{
	[JsonProperty("client_protocol")]
	public string ClientProtocol { get; set; } = "pcbx-client-submission-v1";


	[JsonProperty("application")]
	public string Application { get; set; } = "BoosterX";


	[JsonProperty("application_version")]
	public string ApplicationVersion { get; set; }
}
