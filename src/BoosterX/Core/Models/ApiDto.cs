using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ApiDto
{
	[JsonProperty("api")]
	public string Api { get; set; }

	[JsonProperty("swap_effect")]
	public string SwapEffect { get; set; }

	[JsonProperty("mode")]
	public string Mode { get; set; }

	[JsonProperty("width")]
	public int? Width { get; set; }

	[JsonProperty("height")]
	public int? Height { get; set; }

	[JsonProperty("hud_mode")]
	public string HudMode { get; set; }

	[JsonProperty("tearing")]
	public bool? Tearing { get; set; }

	[JsonProperty("waitable_swap_chain")]
	public bool? WaitableSwapChain { get; set; }
}
