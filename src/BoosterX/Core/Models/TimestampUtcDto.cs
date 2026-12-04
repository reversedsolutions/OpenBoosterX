using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TimestampUtcDto
{
	[JsonProperty("timestamp_utc")]
	public string TimestampUtc { get; set; }

	[JsonProperty("duration_ms")]
	public long DurationMs { get; set; }

	[JsonProperty("status")]
	public string Status { get; set; }

	[JsonProperty("diagnostic_run")]
	public bool DiagnosticRun { get; set; }
}
