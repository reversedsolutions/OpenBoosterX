using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CodeDto4
{
	[JsonProperty("code")]
	public string Code { get; set; }

	[JsonProperty("message")]
	public string Message { get; set; }
}
