using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class WidthModel
{
	[JsonProperty("width", NullValueHandling = (NullValueHandling)1)]
	public int? Width { get; set; }

	[JsonProperty("height", NullValueHandling = (NullValueHandling)1)]
	public int? Height { get; set; }

	[JsonProperty("refresh_rate_hz", NullValueHandling = (NullValueHandling)1)]
	public double? RefreshRateHz { get; set; }

	[JsonProperty("monitor_count", NullValueHandling = (NullValueHandling)1)]
	public int? MonitorCount { get; set; }

	[JsonProperty("primary_display", NullValueHandling = (NullValueHandling)1)]
	public string PrimaryDisplay { get; set; }

	[JsonProperty("hdr", NullValueHandling = (NullValueHandling)1)]
	public bool? Hdr { get; set; }

	[JsonProperty("vrr", NullValueHandling = (NullValueHandling)1)]
	public bool? Vrr { get; set; }
}
