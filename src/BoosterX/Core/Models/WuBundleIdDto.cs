using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class WuBundleIdDto
{
	[JsonProperty("WuBundleId")]
	public string WuBundleId { get; set; }

	[JsonProperty("WuCategoryId")]
	public string WuCategoryId { get; set; }

	[JsonProperty("PackageFamilyName")]
	public string PackageFamilyName { get; set; }

	[JsonProperty("SkuId")]
	public string SkuId { get; set; }

	[JsonProperty("Content")]
	public object Content { get; set; }
}
