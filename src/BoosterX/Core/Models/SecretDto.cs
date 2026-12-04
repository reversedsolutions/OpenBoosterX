using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

public class SecretDto : TimeCreatedModel
{
	public override BoosterX.UI.ReadyMode Type => BoosterX.UI.ReadyMode.Join;

	[JsonProperty("secret")]
	public string Secret { get; internal set; }
}
