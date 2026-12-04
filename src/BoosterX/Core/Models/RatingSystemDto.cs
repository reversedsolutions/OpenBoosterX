using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class RatingSystemDto
{
	[JsonProperty("RatingSystem")]
	public string RatingSystem { get; set; }

	[JsonProperty("RatingId")]
	public string RatingId { get; set; }

	[JsonProperty("RatingDescriptors")]
	public List<string> RatingDescriptors { get; set; }

	[JsonProperty("RatingDisclaimers")]
	public List<object> RatingDisclaimers { get; set; }

	[JsonProperty("InteractiveElements")]
	public List<string> InteractiveElements { get; set; }
}
