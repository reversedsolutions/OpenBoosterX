using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class AgeRatingDto
{
	[JsonProperty("ageRating")]
	public int AgeRating { get; set; }

	[JsonProperty("optOut.DVR")]
	public bool OptOut_DVR { get; set; }

	[JsonProperty("thirdPartyAppRatings")]
	public List<LevelDto> ThirdPartyAppRatings { get; set; }
}
