using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class DisplayNameDto
{
	[JsonProperty("runtime_environment", NullValueHandling = (NullValueHandling)1)]
	public SchemaVersionDto3 RuntimeEnvironment { get; set; }

	[JsonProperty("display_name")]
	public string DisplayName { get; set; }

	[JsonProperty("build")]
	public string Build { get; set; }

	[JsonProperty("architecture")]
	public string Architecture { get; set; }

	[JsonProperty("product")]
	public string Product { get; set; }

	[JsonProperty("edition")]
	public string Edition { get; set; }

	[JsonProperty("display_version")]
	public string DisplayVersion { get; set; }

	[JsonProperty("form_factor")]
	public string FormFactor { get; set; }
}
