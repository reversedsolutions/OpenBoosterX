using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ProtocolVersionDto2
{
	[JsonProperty("protocol_version")]
	public string ProtocolVersion { get; set; } = "pcbx-leaderboard-response-v1";


	[JsonProperty("report_reference")]
	public string ReportReference { get; set; }

	[JsonProperty("system_profile")]
	public SchemaVersionDto SystemProfile { get; set; }

	[JsonProperty("metrics")]
	public CanonicalScoreInputsDto Metrics { get; set; }

	[JsonProperty("os")]
	public DisplayNameDto OperatingSystem { get; set; }
}
