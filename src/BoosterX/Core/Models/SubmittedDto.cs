using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SubmittedDto
{
	[JsonProperty("submitted")]
	public long? Submitted { get; set; }

	[JsonProperty("captured")]
	public long? Captured { get; set; }

	[JsonProperty("matched")]
	public long? Matched { get; set; }

	[JsonProperty("displayed")]
	public long? Displayed { get; set; }

	[JsonProperty("dropped")]
	public long? Dropped { get; set; }

	[JsonProperty("unmatched")]
	public long? Unmatched { get; set; }

	[JsonProperty("incomplete")]
	public long? Incomplete { get; set; }

	[JsonProperty("correlation_coverage")]
	public double? CorrelationCoverage { get; set; }

	[JsonProperty("display_coverage")]
	public double? DisplayCoverage { get; set; }

	[JsonProperty("capture_status")]
	public string CaptureStatus { get; set; }

	[JsonProperty("reason")]
	public string Reason { get; set; }

	[JsonProperty("etw_losses")]
	public EventsDto EtwLosses { get; set; }

	[JsonProperty("present_mode_counts")]
	public Dictionary<string, long> PresentModeCounts { get; set; }
}
