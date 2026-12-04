using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class OriginalReleaseDateDto2
{
	[JsonProperty("OriginalReleaseDate")]
	public DateTime OriginalReleaseDate { get; set; }

	[JsonProperty("OriginalReleaseDateFriendlyName")]
	public string OriginalReleaseDateFriendlyName { get; set; }

	[JsonProperty("MinimumUserAge")]
	public long MinimumUserAge { get; set; }

	[JsonProperty("ContentRatings")]
	public List<RatingSystemDto> ContentRatings { get; set; }

	[JsonProperty("RelatedProducts")]
	public List<object> RelatedProducts { get; set; }

	[JsonProperty("UsageData")]
	public List<AverageRatingDto> UsageData { get; set; }

	[JsonProperty("BundleConfig")]
	public object BundleConfig { get; set; }

	[JsonProperty("Markets")]
	public List<string> Markets { get; set; }
}
