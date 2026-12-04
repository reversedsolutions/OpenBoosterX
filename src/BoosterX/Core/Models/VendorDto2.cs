using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VendorDto2
{
	[JsonProperty("vendor")]
	public string Vendor { get; set; }

	[JsonProperty("display_name")]
	public string DisplayName { get; set; }

	[JsonProperty("pci_vendor_id")]
	public int? PciVendorId { get; set; }

	[JsonProperty("pci_device_id")]
	public int? PciDeviceId { get; set; }

	[JsonProperty("pci_subsystem_id")]
	public int? PciSubsystemId { get; set; }

	[JsonProperty("vram_bytes")]
	public long? VramBytes { get; set; }

	[JsonProperty("driver")]
	public string Driver { get; set; }

	[JsonProperty("canonical_key")]
	public ValueDto CanonicalKey { get; set; }
}
