using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PublishAliasDto
{
	[JsonProperty("publish_alias")]
	public bool PublishAlias { get; set; }

	[JsonProperty("public_alias")]
	public string PublicAlias { get; set; }

	[JsonProperty("publish_pro_badge")]
	public bool PublishProBadge { get; set; }

	[JsonProperty("optimization_index")]
	public VersionDto4 OptimizationIndex { get; set; }

	[JsonProperty("publish_optimization_index")]
	public bool PublishOptimizationIndex { get; set; }
}
