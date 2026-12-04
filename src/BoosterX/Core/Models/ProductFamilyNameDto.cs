using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ProductFamilyNameDto
{
	[JsonProperty("ProductFamilyName")]
	public string ProductFamilyName { get; set; }

	[JsonProperty("Products")]
	public List<LastModifiedDateDto2> Products { get; set; }
}
