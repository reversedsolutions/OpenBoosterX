using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ProductDto
{
	[JsonProperty("Product")]
	public LastModifiedDateDto2 Product { get; set; }

	[JsonProperty("BigIds")]
	public List<string> BigIds { get; set; }

	[JsonProperty("HasMorePages")]
	public bool HasMorePages { get; set; }

	[JsonProperty("Products")]
	public List<LastModifiedDateDto2> Products { get; set; }

	[JsonProperty("TotalResultCount")]
	public int TotalResultCount { get; set; }

	public static ProductDto Create(string value)
	{
		return JsonConvert.Compute6<ProductDto>(value, CoreItem30.ErrorModel3);
	}
}
