using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameDto6
{
	[JsonProperty("id")]
	public string Id { get; set; } = string.Empty;


	[JsonProperty("name")]
	public string Name { get; set; } = string.Empty;


	[JsonProperty("value")]
	public string Value { get; set; } = string.Empty;


	[JsonProperty("format", NullValueHandling = (NullValueHandling)1)]
	public string Format { get; set; }

	[JsonProperty("semantic")]
	public DisplayValueKind Semantic { get; set; }

	[JsonProperty("fields", NullValueHandling = (NullValueHandling)1)]
	public Dictionary<string, string> Fields { get; set; }
}
