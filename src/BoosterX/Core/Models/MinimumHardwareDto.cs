using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class MinimumHardwareDto
{
	[JsonProperty("MinimumHardware")]
	public List<object> MinimumHardware { get; set; }

	[JsonProperty("RecommendedHardware")]
	public List<string> RecommendedHardware { get; set; }

	[JsonProperty("MinimumProcessor")]
	public string MinimumProcessor { get; set; }

	[JsonProperty("RecommendedProcessor")]
	public string RecommendedProcessor { get; set; }

	[JsonProperty("MinimumGraphics")]
	public string MinimumGraphics { get; set; }

	[JsonProperty("RecommendedGraphics")]
	public string RecommendedGraphics { get; set; }
}
