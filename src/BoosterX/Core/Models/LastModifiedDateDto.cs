using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class LastModifiedDateDto
{
	[JsonProperty("LastModifiedDate")]
	public DateTime LastModifiedDate { get; set; }

	[JsonProperty("LocalizedProperties")]
	public List<ContributorsDto> LocalizedProperties { get; set; }

	[JsonProperty("MarketProperties")]
	public List<FirstAvailableDateDto> MarketProperties { get; set; }

	[JsonProperty("Properties")]
	public EarlyAdopterEnrollmentUrDto Properties { get; set; }

	[JsonProperty("SkuASchema")]
	public string SkuASchema { get; set; }

	[JsonProperty("SkuBSchema")]
	public string SkuBSchema { get; set; }

	[JsonProperty("SkuId")]
	public string SkuId { get; set; }

	[JsonProperty("SkuType")]
	public string SkuType { get; set; }

	[JsonProperty("RecurrencePolicy")]
	public object RecurrencePolicy { get; set; }

	[JsonProperty("SubscriptionPolicyId")]
	public object SubscriptionPolicyId { get; set; }
}
