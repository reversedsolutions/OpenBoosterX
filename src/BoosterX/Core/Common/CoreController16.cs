using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CoreController16
{
	[JsonProperty("optimization_profile", NullValueHandling = (NullValueHandling)1)]
	public string OptimizationProfile { get; set; }

	[JsonProperty("applied_optimization_count", NullValueHandling = (NullValueHandling)1)]
	public int? AppliedOptimizationCount { get; set; }
}
