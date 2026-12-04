using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CountDto
{
	[JsonProperty("count")]
	public long? Count { get; set; }

	[JsonProperty("min")]
	public double? Min { get; set; }

	[JsonProperty("max")]
	public double? Max { get; set; }

	[JsonProperty("mean")]
	public double? Mean { get; set; }

	[JsonProperty("median")]
	public double? Median { get; set; }

	[JsonProperty("p90")]
	public double? P90 { get; set; }

	[JsonProperty("p95")]
	public double? P95 { get; set; }

	[JsonProperty("p99")]
	public double? P99 { get; set; }

	[JsonProperty("p999")]
	public double? P999 { get; set; }

	[JsonProperty("stddev")]
	public double? Stddev { get; set; }

	[JsonProperty("mad")]
	public double? Mad { get; set; }

	[JsonProperty("cv")]
	public double? Cv { get; set; }
}
