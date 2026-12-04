using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class BackgroundBusyPercentDto
{
	[JsonProperty("background_busy_percent")]
	public double? BackgroundBusyPercent { get; set; }

	[JsonProperty("focus_lost")]
	public bool FocusLost { get; set; }

	[JsonProperty("display_changed")]
	public bool DisplayChanged { get; set; }

	[JsonProperty("invalid")]
	public bool Invalid { get; set; }
}
