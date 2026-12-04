using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ManufacturerModel3
{
	[JsonProperty("manufacturer", NullValueHandling = (NullValueHandling)1)]
	public string Manufacturer { get; set; }

	[JsonProperty("model", NullValueHandling = (NullValueHandling)1)]
	public string Model { get; set; }

	[JsonProperty("chipset", NullValueHandling = (NullValueHandling)1)]
	public string Chipset { get; set; }

	[JsonProperty("bios_version", NullValueHandling = (NullValueHandling)1)]
	public string BiosVersion { get; set; }

	[JsonProperty("bios_date", NullValueHandling = (NullValueHandling)1)]
	public string BiosDate { get; set; }
}
