using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class OriginalReleaseDateDto
{
	[JsonProperty("OriginalReleaseDate")]
	public DateTime? OriginalReleaseDate { get; set; }
}
