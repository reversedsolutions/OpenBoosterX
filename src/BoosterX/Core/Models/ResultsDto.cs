using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class ResultsDto
{
	[JsonProperty("Results")]
	public List<ProductFamilyNameDto> Results { get; set; }

	[JsonProperty("TotalResultCount")]
	public long TotalResultCount { get; set; }

	public static ResultsDto Create(string value)
	{
		return JsonConvert.Compute6<ResultsDto>(value, CoreUtility25.ErrorModel3);
	}
}
