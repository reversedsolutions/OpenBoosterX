using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ActionsDto
{
	[JsonProperty("Actions")]
	public List<string> Actions { get; set; }

	[JsonProperty("AvailabilityASchema")]
	public string AvailabilityASchema { get; set; }

	[JsonProperty("AvailabilityBSchema")]
	public string AvailabilityBSchema { get; set; }

	[JsonProperty("AvailabilityId")]
	public string AvailabilityId { get; set; }

	[JsonProperty("Conditions")]
	public ClientConditionsDto Conditions { get; set; }

	[JsonProperty("LastModifiedDate")]
	public DateTime LastModifiedDate { get; set; }

	[JsonProperty("Markets")]
	public List<string> Markets { get; set; }

	[JsonProperty("OrderManagementData")]
	public GrantedEntitlementKeysDto OrderManagementData { get; set; }

	[JsonProperty("Properties")]
	public OriginalReleaseDateDto Properties { get; set; }

	[JsonProperty("SkuId")]
	public string SkuId { get; set; }

	[JsonProperty("DisplayRank")]
	public long DisplayRank { get; set; }

	[JsonProperty("RemediationRequired")]
	public bool RemediationRequired { get; set; }
}
