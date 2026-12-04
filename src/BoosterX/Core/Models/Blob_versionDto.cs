using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class Blob_versionDto
{
	[JsonProperty("blob.version")]
	public long Blob_version { get; set; }

	[JsonProperty("content.isMain")]
	public bool Content_isMain { get; set; }

	[JsonProperty("content.isFramework")]
	public bool Content_isFramework { get; set; }

	[JsonProperty("content.packageId")]
	public string Content_packageId { get; set; }

	[JsonProperty("content.productId")]
	public string Content_productId { get; set; }

	[JsonProperty("content.targetPlatforms")]
	public List<Platform_maxVersionTesteDto> Content_targetPlatforms { get; set; }

	[JsonProperty("content.type")]
	public int Content_type { get; set; }

	[JsonProperty("policy")]
	public Category_firstDto Policy { get; set; }

	[JsonProperty("policy2")]
	public AgeRatingDto Policy2 { get; set; }
}
