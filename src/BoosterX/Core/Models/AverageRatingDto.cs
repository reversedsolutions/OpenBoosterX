using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class AverageRatingDto
{
	[JsonProperty("AverageRating")]
	public double AverageRating { get; set; }

	[JsonProperty("AggregateTimeSpan")]
	public string AggregateTimeSpan { get; set; }

	[JsonProperty("RatingCount")]
	public long RatingCount { get; set; }

	[JsonProperty("PurchaseCount")]
	public long PurchaseCount { get; set; }

	[JsonProperty("TrialCount")]
	public long? TrialCount { get; set; }

	[JsonProperty("RentalCount")]
	public long RentalCount { get; set; }

	[JsonProperty("PlayCount")]
	public long PlayCount { get; set; }
}
