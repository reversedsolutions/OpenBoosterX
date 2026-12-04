using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ExclusionPropertiesDto
{
	[JsonProperty("ExclusionProperties")]
	public List<object> ExclusionProperties { get; set; }

	[JsonProperty("InclusionProperties")]
	public List<object> InclusionProperties { get; set; }
}
