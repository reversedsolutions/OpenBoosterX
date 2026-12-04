using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class NameModel15
{
	[JsonProperty("name", NullValueHandling = (NullValueHandling)1)]
	public string Name { get; set; }

	[JsonProperty("vendor", NullValueHandling = (NullValueHandling)1)]
	public string Vendor { get; set; }

	[JsonProperty("family", NullValueHandling = (NullValueHandling)1)]
	public int? Family { get; set; }

	[JsonProperty("model", NullValueHandling = (NullValueHandling)1)]
	public int? Model { get; set; }

	[JsonProperty("stepping", NullValueHandling = (NullValueHandling)1)]
	public int? Stepping { get; set; }

	[JsonProperty("physical_cores", NullValueHandling = (NullValueHandling)1)]
	public int? PhysicalCores { get; set; }

	[JsonProperty("logical_processors", NullValueHandling = (NullValueHandling)1)]
	public int? LogicalProcessors { get; set; }

	[JsonProperty("performance_cores", NullValueHandling = (NullValueHandling)1)]
	public int? PerformanceCores { get; set; }

	[JsonProperty("efficiency_cores", NullValueHandling = (NullValueHandling)1)]
	public int? EfficiencyCores { get; set; }

	[JsonProperty("smt_enabled", NullValueHandling = (NullValueHandling)1)]
	public bool? SmtEnabled { get; set; }

	[JsonProperty("nominal_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public int? NominalClockMhz { get; set; }

	[JsonProperty("max_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public int? MaxClockMhz { get; set; }

	[JsonProperty("effective_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public double? EffectiveClockMhz { get; set; }

	[JsonProperty("microcode", NullValueHandling = (NullValueHandling)1)]
	public string Microcode { get; set; }

	[JsonProperty("hypervisor", NullValueHandling = (NullValueHandling)1)]
	public bool? Hypervisor { get; set; }
}
