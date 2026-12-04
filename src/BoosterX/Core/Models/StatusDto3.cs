using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class StatusDto3
{
	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("checks")]
	public OutputWritableDto Checks { get; set; }

	[JsonProperty("fingerprint")]
	public string Fingerprint { get; set; }

	[JsonProperty("present_data_status")]
	public string PresentDataStatus { get; set; }
}
