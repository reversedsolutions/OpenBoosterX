using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class GrantedEntitlementKeysDto
{
	[JsonProperty("GrantedEntitlementKeys")]
	public List<object> GrantedEntitlementKeys { get; set; }

	[JsonProperty("PIFilter")]
	public ExclusionPropertiesDto PIFilter { get; set; }

	[JsonProperty("Price")]
	public CurrencyCodeDto Price { get; set; }
}
