using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ZeroPointDto
{
	[JsonProperty("zero_point")]
	public string ZeroPoint { get; set; }

	[JsonProperty("core_endpoint")]
	public string CoreEndpoint { get; set; }

	[JsonProperty("display_endpoint")]
	public string DisplayEndpoint { get; set; }

	[JsonProperty("pre_signal")]
	public TimerLatenessMsDto PreSignal { get; set; }

	[JsonProperty("stages")]
	public List<CumulativeMsDto> Stages { get; set; } = new List<CumulativeMsDto>();


	[JsonProperty("segments")]
	public List<DurationMsDto> Segments { get; set; } = new List<DurationMsDto>();


	[JsonProperty("display_availability")]
	public string DisplayAvailability { get; set; }

	[JsonProperty("display_reason")]
	public string DisplayReason { get; set; }
}
