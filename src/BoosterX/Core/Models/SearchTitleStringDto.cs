using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class SearchTitleStringDto
{
	[JsonProperty("SearchTitleString")]
	public string SearchTitleString { get; set; }

	[JsonProperty("SearchTitleType")]
	public string SearchTitleType { get; set; }
}
