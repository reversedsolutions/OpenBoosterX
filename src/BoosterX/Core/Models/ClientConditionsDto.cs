using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ClientConditionsDto
{
	[JsonProperty("ClientConditions")]
	public AllowedPlatformsDto ClientConditions { get; set; }

	[JsonProperty("EndDate")]
	public DateTime EndDate { get; set; }

	[JsonProperty("ResourceSetIds")]
	public List<string> ResourceSetIds { get; set; }

	[JsonProperty("StartDate")]
	public DateTime StartDate { get; set; }
}
