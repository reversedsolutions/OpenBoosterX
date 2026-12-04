using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class CategoriesDto
{
	[JsonProperty("categories")]
	public List<string> Categories { get; set; }

	[JsonProperty("images")]
	public List<ImageTypeDto> Images { get; set; }

	[JsonProperty("productId")]
	public string ProductId { get; set; }

	[JsonProperty("title")]
	public string Title { get; set; }

	[JsonProperty("shortTitle")]
	public string ShortTitle { get; set; }

	[JsonProperty("titleLayout")]
	public string TitleLayout { get; set; }

	[JsonProperty("description")]
	public string Description { get; set; }

	[JsonProperty("publisherName")]
	public string PublisherName { get; set; }

	[JsonProperty("publisherId")]
	public string PublisherId { get; set; }

	[JsonProperty("isUniversal")]
	public string IsUniversal { get; set; }

	[JsonProperty("language")]
	public string Language { get; set; }

	[JsonProperty("bgColor")]
	public string BgColor { get; set; }

	[JsonProperty("fgColor")]
	public string FgColor { get; set; }

	[JsonProperty("averageRating")]
	public string AverageRating { get; set; }

	[JsonProperty("ratingCount")]
	public string RatingCount { get; set; }

	[JsonProperty("hasFreeTrial")]
	public string HasFreeTrial { get; set; }

	[JsonProperty("productType")]
	public string ProductType { get; set; }

	[JsonProperty("price")]
	public long Price { get; set; }

	[JsonProperty("currencySymbol")]
	public string CurrencySymbol { get; set; }

	[JsonProperty("currencyCode")]
	public string CurrencyCode { get; set; }

	[JsonProperty("displayPrice")]
	public string DisplayPrice { get; set; }

	[JsonProperty("strikethroughPrice")]
	public string StrikethroughPrice { get; set; }

	[JsonProperty("developerName")]
	public string DeveloperName { get; set; }

	[JsonProperty("productFamilyName")]
	public string ProductFamilyName { get; set; }

	[JsonProperty("mediaType")]
	public string MediaType { get; set; }

	[JsonProperty("contentIds")]
	public List<string> ContentIds { get; set; }

	[JsonProperty("packageFamilyNames")]
	public List<string> PackageFamilyNames { get; set; }

	[JsonProperty("subcategoryName")]
	public string SubcategoryName { get; set; }

	[JsonProperty("alternateIds")]
	public List<TypeDto> AlternateIds { get; set; }

	[JsonProperty("collectionItemType")]
	public string CollectionItemType { get; set; }

	[JsonProperty("numberOfSeasons")]
	public string NumberOfSeasons { get; set; }

	[JsonProperty("releaseDateUtc")]
	public string ReleaseDateUtc { get; set; }

	[JsonProperty("durationInSeconds")]
	public string DurationInSeconds { get; set; }

	[JsonProperty("isCompatible")]
	public string IsCompatible { get; set; }

	[JsonProperty("isPurchaseEnabled")]
	public string IsPurchaseEnabled { get; set; }

	[JsonProperty("developerOptOutOfSDCardInstall")]
	public string DeveloperOptOutOfSDCardInstall { get; set; }

	[JsonProperty("hasAddOns")]
	public string HasAddOns { get; set; }

	[JsonProperty("hasThirdPartyIAPs")]
	public string HasThirdPartyIAPs { get; set; }

	[JsonProperty("voiceTitle")]
	public string VoiceTitle { get; set; }

	[JsonProperty("hideFromCollections")]
	public string HideFromCollections { get; set; }

	[JsonProperty("hideFromDownloadsAndUpdates")]
	public string HideFromDownloadsAndUpdates { get; set; }

	[JsonProperty("gamingOptionsXboxLive")]
	public bool GamingOptionsXboxLive { get; set; }

	[JsonProperty("availableDevicesDisplayText")]
	public string AvailableDevicesDisplayText { get; set; }

	[JsonProperty("availableDevicesNarratorText")]
	public string AvailableDevicesNarratorText { get; set; }

	[JsonProperty("isGamingAppOnly")]
	public bool IsGamingAppOnly { get; set; }

	[JsonProperty("isSoftBlocked")]
	public string IsSoftBlocked { get; set; }

	[JsonProperty("tileLayout")]
	public string TileLayout { get; set; }

	[JsonProperty("typeTag")]
	public string TypeTag { get; set; }

	[JsonProperty("longDescription")]
	public string LongDescription { get; set; }

	[JsonProperty("schema")]
	public string Schema { get; set; }

	[JsonProperty("iconUrl")]
	public string IconUrl { get; set; }

	public ImageTypeDto GetImageTypeDto()
	{
		return Images?.Find((ImageTypeDto imageTypeDto3) => imageTypeDto3.ImageType == "logo");
	}
}
