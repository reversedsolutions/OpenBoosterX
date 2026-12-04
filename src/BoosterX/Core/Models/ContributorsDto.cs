using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ContributorsDto
{
	[JsonProperty("Contributors")]
	public List<object> Contributors { get; set; }

	[JsonProperty("Features")]
	public List<object> Features { get; set; }

	[JsonProperty("MinimumNotes")]
	public string MinimumNotes { get; set; }

	[JsonProperty("RecommendedNotes")]
	public string RecommendedNotes { get; set; }

	[JsonProperty("ReleaseNotes")]
	public string ReleaseNotes { get; set; }

	[JsonProperty("DisplayPlatformProperties")]
	public object DisplayPlatformProperties { get; set; }

	[JsonProperty("SkuDescription")]
	public string SkuDescription { get; set; }

	[JsonProperty("SkuTitle")]
	public string SkuTitle { get; set; }

	[JsonProperty("SkuButtonTitle")]
	public string SkuButtonTitle { get; set; }

	[JsonProperty("DeliveryDateOverlay")]
	public object DeliveryDateOverlay { get; set; }

	[JsonProperty("SkuDisplayRank")]
	public List<object> SkuDisplayRank { get; set; }

	[JsonProperty("TextResources")]
	public object TextResources { get; set; }

	[JsonProperty("Images")]
	public List<object> Images { get; set; }

	[JsonProperty("LegalText")]
	public AdditionalLicenseTermsDto LegalText { get; set; }

	[JsonProperty("Language")]
	public string Language { get; set; }

	[JsonProperty("Markets")]
	public List<string> Markets { get; set; }
}
