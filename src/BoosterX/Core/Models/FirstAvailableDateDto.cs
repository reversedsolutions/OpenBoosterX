using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class FirstAvailableDateDto
{
	[JsonProperty("FirstAvailableDate")]
	public string FirstAvailableDate { get; set; }

	[JsonProperty("SupportedLanguages")]
	public List<string> SupportedLanguages { get; set; }

	[JsonProperty("PackageIds")]
	public object PackageIds { get; set; }

	[JsonProperty("Markets")]
	public List<string> Markets { get; set; }
}
