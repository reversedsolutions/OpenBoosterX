using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class DeveloperNameDto
{
	[JsonProperty("DeveloperName")]
	public string DeveloperName { get; set; }

	[JsonProperty("DisplayPlatformProperties")]
	public object DisplayPlatformProperties { get; set; }

	[JsonProperty("PublisherName")]
	public string PublisherName { get; set; }

	[JsonProperty("PublisherWebsiteUri")]
	public string PublisherWebsiteUri { get; set; }

	[JsonProperty("SupportUri")]
	public string SupportUri { get; set; }

	[JsonProperty("EligibilityProperties")]
	public object EligibilityProperties { get; set; }

	[JsonProperty("Franchises")]
	public List<object> Franchises { get; set; }

	[JsonProperty("Images")]
	public List<BackgroundColorDto> Images { get; set; }

	[JsonProperty("Videos")]
	public List<object> Videos { get; set; }

	[JsonProperty("ProductDescription")]
	public string ProductDescription { get; set; }

	[JsonProperty("ProductTitle")]
	public string ProductTitle { get; set; }

	[JsonProperty("ShortTitle")]
	public string ShortTitle { get; set; }

	[JsonProperty("SortTitle")]
	public string SortTitle { get; set; }

	[JsonProperty("ShortDescription")]
	public string ShortDescription { get; set; }

	[JsonProperty("SearchTitles")]
	public List<SearchTitleStringDto> SearchTitles { get; set; }

	[JsonProperty("VoiceTitle")]
	public string VoiceTitle { get; set; }

	[JsonProperty("RenderGroupDetails")]
	public object RenderGroupDetails { get; set; }

	[JsonProperty("ProductDisplayRanks")]
	public List<object> ProductDisplayRanks { get; set; }

	[JsonProperty("Language")]
	public string Language { get; set; }

	[JsonProperty("Markets")]
	public List<string> Markets { get; set; }
}
