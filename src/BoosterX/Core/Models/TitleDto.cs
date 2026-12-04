using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class TitleDto
{
	[JsonProperty("title")]
	public string Title { get; set; }

	[JsonProperty("description")]
	public string Description { get; set; }

	[JsonProperty("productsList")]
	public List<CategoriesDto> ProductsList { get; set; }

	public static TitleDto Create(string value)
	{
		return JsonConvert.Compute6<TitleDto>(value, CoreUtility25.ErrorModel3);
	}
}
