using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CpuDto
{
	[JsonProperty("cpu")]
	public VendorDto Cpu { get; set; }

	[JsonProperty("gpu")]
	public VendorDto2 Gpu { get; set; }

	[JsonProperty("memory")]
	public TotalInstalledBytesDto Memory { get; set; }

	[JsonProperty("os")]
	public DisplayNameDto OperatingSystem { get; set; }

	[JsonProperty("same_hardware_key")]
	public ValueDto SameHardwareKey { get; set; }
}
