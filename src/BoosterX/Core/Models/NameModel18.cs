using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameModel18
{
	[JsonProperty("name", NullValueHandling = (NullValueHandling)1)]
	public string Name { get; set; }

	[JsonProperty("vendor_id", NullValueHandling = (NullValueHandling)1)]
	public int? VendorId { get; set; }

	[JsonProperty("device_id", NullValueHandling = (NullValueHandling)1)]
	public int? DeviceId { get; set; }

	[JsonProperty("subsystem_id", NullValueHandling = (NullValueHandling)1)]
	public long? SubsystemId { get; set; }

	[JsonProperty("vram_bytes", NullValueHandling = (NullValueHandling)1)]
	public long? VramBytes { get; set; }

	[JsonProperty("is_discrete", NullValueHandling = (NullValueHandling)1)]
	public bool? IsDiscrete { get; set; }

	[JsonProperty("is_primary", NullValueHandling = (NullValueHandling)1)]
	public bool? IsPrimary { get; set; }

	[JsonProperty("hybrid_graphics", NullValueHandling = (NullValueHandling)1)]
	public bool? HybridGraphics { get; set; }

	[JsonProperty("driver_version", NullValueHandling = (NullValueHandling)1)]
	public string DriverVersion { get; set; }

	[JsonProperty("driver_version_raw", NullValueHandling = (NullValueHandling)1)]
	public string DriverVersionRaw { get; set; }

	[JsonProperty("driver_provider", NullValueHandling = (NullValueHandling)1)]
	public string DriverProvider { get; set; }

	[JsonProperty("driver_branch", NullValueHandling = (NullValueHandling)1)]
	public string DriverBranch { get; set; }

	[JsonProperty("pcie_link_width", NullValueHandling = (NullValueHandling)1)]
	public int? PcieLinkWidth { get; set; }

	[JsonProperty("pcie_link_speed_gtps", NullValueHandling = (NullValueHandling)1)]
	public double? PcieLinkSpeedGtps { get; set; }

	[JsonProperty("resizable_bar", NullValueHandling = (NullValueHandling)1)]
	public bool? ResizableBar { get; set; }

	[JsonProperty("hags", NullValueHandling = (NullValueHandling)1)]
	public bool? Hags { get; set; }

	[JsonProperty("vbios", NullValueHandling = (NullValueHandling)1)]
	public string Vbios { get; set; }
}
