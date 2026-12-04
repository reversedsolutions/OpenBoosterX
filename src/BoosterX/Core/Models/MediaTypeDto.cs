using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class MediaTypeDto
{
	[JsonProperty("mediaType")]
	public List<string> MediaType { get; set; }

	[JsonProperty("Category")]
	public List<string> Category { get; set; }

	[JsonProperty("UserAge")]
	public List<string> UserAge { get; set; }

	[JsonProperty("PriceType")]
	public List<string> PriceType { get; set; }
}
