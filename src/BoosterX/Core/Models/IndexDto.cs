using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class IndexDto
{
	[JsonProperty("index")]
	public int Index { get; set; }

	[JsonProperty("name")]
	public string Name { get; set; }

	[JsonProperty("vendor_id")]
	public int? VendorId { get; set; }

	[JsonProperty("device_id")]
	public int? DeviceId { get; set; }

	[JsonProperty("dedicated_bytes")]
	public long? DedicatedBytes { get; set; }

	[JsonProperty("shared_bytes")]
	public long? SharedBytes { get; set; }

	[JsonProperty("software")]
	public bool Software { get; set; }

	[JsonProperty("driver")]
	public string Driver { get; set; }

	[JsonProperty("outputs")]
	public List<NameDto4> Outputs { get; set; } = new List<NameDto4>();

}
