using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class AllowedPlatformsDto
{
	[JsonProperty("AllowedPlatforms")]
	public List<MaxVersionDto> AllowedPlatforms { get; set; }
}
