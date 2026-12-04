using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NicknameDto
{
	[JsonProperty("nickname")]
	public string Nickname { get; set; }
}
