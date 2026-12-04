using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

[JsonObject((MemberSerialization)1)]
internal sealed class ControllerDto
{
	[JsonProperty("controller")]
	public int Controller { get; set; }

	[JsonProperty("channel")]
	public int Channel { get; set; }

	[JsonProperty("error", NullValueHandling = (NullValueHandling)1)]
	public string Error { get; set; }

	[JsonProperty("cl", NullValueHandling = (NullValueHandling)1)]
	public int? Cl { get; set; }

	[JsonProperty("trcd_rd", NullValueHandling = (NullValueHandling)1)]
	public int? TrcdRd { get; set; }

	[JsonProperty("trcd_wr", NullValueHandling = (NullValueHandling)1)]
	public int? TrcdWr { get; set; }

	[JsonProperty("trp", NullValueHandling = (NullValueHandling)1)]
	public int? Trp { get; set; }

	[JsonProperty("tras", NullValueHandling = (NullValueHandling)1)]
	public int? Tras { get; set; }

	[JsonProperty("trc", NullValueHandling = (NullValueHandling)1)]
	public int? Trc { get; set; }

	[JsonProperty("trfc", NullValueHandling = (NullValueHandling)1)]
	public int? Trfc { get; set; }

	[JsonProperty("command_rate", NullValueHandling = (NullValueHandling)1)]
	public int? CommandRate { get; set; }

	[JsonProperty("gear_down", NullValueHandling = (NullValueHandling)1)]
	public bool? GearDown { get; set; }

	[JsonProperty("memory_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public double? MemoryClockMhz { get; set; }

	[JsonProperty("memory_clock_ratio", NullValueHandling = (NullValueHandling)1)]
	public double? MemoryClockRatio { get; set; }

	internal bool Validate()
	{
		if (Cl.HasValue && TrcdRd.HasValue && Trp.HasValue)
		{
			return Tras.HasValue;
		}
		return false;
	}

	internal string GetText()
	{
		if (!Validate())
		{
			return string.Empty;
		}
		List<string> source = new List<string>
		{
			"CL " + Cl,
			"tRCDRD " + TrcdRd,
			TrcdWr.HasValue ? ("tRCDWR " + TrcdWr) : null,
			"tRP " + Trp,
			"tRAS " + Tras,
			Trc.HasValue ? ("tRC " + Trc) : null,
			Trfc.HasValue ? ("tRFC " + Trfc) : null,
			CommandRate.HasValue ? ("CR " + CommandRate + "T") : null,
			GearDown.HasValue ? ("GDM " + (GearDown.Value ? "1" : "0")) : null,
			MemoryClockRatio.HasValue ? ("MCLK/BCLK " + MemoryClockRatio.Value.ToString("0.###", CultureInfo.InvariantCulture)) : null,
			MemoryClockMhz.HasValue ? ("MCLK " + MemoryClockMhz.Value.ToString("0.##", CultureInfo.InvariantCulture) + " MHz") : null
		};
		return string.Join(" · ", source.Where((string value3) => value3 != null));
	}
}
