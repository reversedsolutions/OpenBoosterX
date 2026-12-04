using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class AllowedDto
{
	[JsonProperty("allowed")]
	public bool Allowed { get; set; }

	[JsonProperty("categories")]
	public string[] Categories { get; set; } = Array.Empty<string>();

}
