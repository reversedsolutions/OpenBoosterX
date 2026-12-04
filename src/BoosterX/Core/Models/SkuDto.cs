using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class SkuDto
{
	[JsonProperty("Sku")]
	public LastModifiedDateDto Sku { get; set; }

	[JsonProperty("Availabilities")]
	public List<ActionsDto> Availabilities { get; set; }
}
