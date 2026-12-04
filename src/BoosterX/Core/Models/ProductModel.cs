using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ProductModel
{
	[JsonProperty("product", NullValueHandling = (NullValueHandling)1)]
	public string Product { get; set; }

	[JsonProperty("edition", NullValueHandling = (NullValueHandling)1)]
	public string Edition { get; set; }

	[JsonProperty("version", NullValueHandling = (NullValueHandling)1)]
	public string Version { get; set; }

	[JsonProperty("build", NullValueHandling = (NullValueHandling)1)]
	public int? Build { get; set; }

	[JsonProperty("ubr", NullValueHandling = (NullValueHandling)1)]
	public int? Ubr { get; set; }

	[JsonProperty("vbs", NullValueHandling = (NullValueHandling)1)]
	public bool? Vbs { get; set; }

	[JsonProperty("hvci", NullValueHandling = (NullValueHandling)1)]
	public bool? Hvci { get; set; }

	[JsonProperty("vbs_running", NullValueHandling = (NullValueHandling)1)]
	public bool? VbsRunning { get; set; }

	[JsonProperty("hvci_running", NullValueHandling = (NullValueHandling)1)]
	public bool? HvciRunning { get; set; }

	[JsonProperty("hypervisor", NullValueHandling = (NullValueHandling)1)]
	public bool? Hypervisor { get; set; }

	[JsonProperty("game_mode", NullValueHandling = (NullValueHandling)1)]
	public bool? GameMode { get; set; }

	[JsonProperty("hags", NullValueHandling = (NullValueHandling)1)]
	public bool? Hags { get; set; }

	[JsonProperty("power_plan", NullValueHandling = (NullValueHandling)1)]
	public string PowerPlan { get; set; }
}
