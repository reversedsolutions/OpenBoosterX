using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class UserDto : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.JoinRequest;

	[JsonProperty("user")]
	public UsernameDto User { get; internal set; }
}
