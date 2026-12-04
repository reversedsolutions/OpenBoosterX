using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class CodeDto2 : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.Error;

	[JsonProperty("code")]
	public SuccessMode2 Code { get; internal set; }

	[JsonProperty("message")]
	public string Message { get; internal set; }
}
