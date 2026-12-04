using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class RawSchemaVersionDto2
{
	[JsonProperty("raw_schema_version")]
	public int RawSchemaVersion { get; set; }

	[JsonProperty("statistics_model_version")]
	public string StatisticsModelVersion { get; set; }

	[JsonProperty("complete")]
	public bool Complete { get; set; }

	[JsonProperty("samples")]
	public long Samples { get; set; }

	[JsonProperty("dropped")]
	public long Dropped { get; set; }

	[JsonProperty("statistics")]
	public StatisticsModelVersionDto Statistics { get; set; }
}
