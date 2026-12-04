using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ScopeDto
{
	[JsonProperty("scope")]
	public GlobalMode Scope { get; set; }

	[JsonProperty("rank")]
	public long Rank { get; set; }

	[JsonProperty("position")]
	public long Position { get; set; }

	[JsonProperty("total_eligible")]
	public long TotalEligible { get; set; }

	[JsonProperty("percentile")]
	public double Percentile { get; set; }

	[JsonProperty("representative_policy")]
	public string RepresentativePolicy { get; set; }
}
