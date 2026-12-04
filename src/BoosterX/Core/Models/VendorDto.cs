using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VendorDto
{
	[JsonProperty("vendor")]
	public string Vendor { get; set; }

	[JsonProperty("display_name")]
	public string DisplayName { get; set; }

	[JsonProperty("normalized_model")]
	public string NormalizedModel { get; set; }

	[JsonProperty("family")]
	public int? Family { get; set; }

	[JsonProperty("model")]
	public int? Model { get; set; }

	[JsonProperty("stepping")]
	public int? Stepping { get; set; }

	[JsonProperty("physical_cores")]
	public int? PhysicalCores { get; set; }

	[JsonProperty("logical_processors")]
	public int? LogicalProcessors { get; set; }

	[JsonProperty("architecture")]
	public string Architecture { get; set; }

	[JsonProperty("canonical_key")]
	public ValueDto CanonicalKey { get; set; }
}
