using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class StatusDto2
{
	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("run_id")]
	public string RunId { get; set; }

	[JsonProperty("bundle")]
	public string Bundle { get; set; }
}
