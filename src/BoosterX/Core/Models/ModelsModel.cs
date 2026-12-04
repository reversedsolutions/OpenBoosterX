using System.Collections.Generic;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.Hardware.MemoryMsrReader;

namespace BoosterX.Core;

internal sealed class ModelsModel
{
	[JsonProperty("active_timings", NullValueHandling = (NullValueHandling)1)]
	public ActiveMemorySnapshot ActiveTimings { get; set; }

	[JsonProperty("total_bytes", NullValueHandling = (NullValueHandling)1)]
	public long? TotalBytes { get; set; }

	[JsonProperty("ddr_generation", NullValueHandling = (NullValueHandling)1)]
	public string DdrGeneration { get; set; }

	[JsonProperty("module_count", NullValueHandling = (NullValueHandling)1)]
	public int? ModuleCount { get; set; }

	[JsonProperty("module_capacities_bytes", NullValueHandling = (NullValueHandling)1)]
	public List<long> ModuleCapacitiesBytes { get; set; }

	[JsonProperty("configured_speed_mtps", NullValueHandling = (NullValueHandling)1)]
	public int? ConfiguredSpeedMtps { get; set; }

	[JsonProperty("memory_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public double? MemoryClockMhz { get; set; }

	[JsonProperty("channel_mode", NullValueHandling = (NullValueHandling)1)]
	public string ChannelMode { get; set; }

	[JsonProperty("cas_latency", NullValueHandling = (NullValueHandling)1)]
	public int? CasLatency { get; set; }

	[JsonProperty("trcd", NullValueHandling = (NullValueHandling)1)]
	public int? Trcd { get; set; }

	[JsonProperty("trp", NullValueHandling = (NullValueHandling)1)]
	public int? Trp { get; set; }

	[JsonProperty("tras", NullValueHandling = (NullValueHandling)1)]
	public int? Tras { get; set; }

	[JsonProperty("trc", NullValueHandling = (NullValueHandling)1)]
	public int? Trc { get; set; }

	[JsonProperty("command_rate", NullValueHandling = (NullValueHandling)1)]
	public int? CommandRate { get; set; }

	[JsonProperty("gear_mode", NullValueHandling = (NullValueHandling)1)]
	public string GearMode { get; set; }

	[JsonProperty("xmp_expo", NullValueHandling = (NullValueHandling)1)]
	public string XmpExpo { get; set; }

	[JsonProperty("manufacturers", NullValueHandling = (NullValueHandling)1)]
	public List<string> Manufacturers { get; set; }

	[JsonProperty("models", NullValueHandling = (NullValueHandling)1)]
	public List<string> Models { get; set; }

	[JsonProperty("ranks", NullValueHandling = (NullValueHandling)1)]
	public List<int> Ranks { get; set; }

	internal long? GetInt64()
	{
		switch (ModuleCount)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
		case 39:
		case 40:
		case 41:
		case 42:
		case 43:
		case 44:
		case 45:
		case 46:
		case 47:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
		case 58:
		case 59:
		case 60:
		case 61:
		case 62:
		case 63:
		case 64:
		{
			if (ModuleCapacitiesBytes == null || ModuleCapacitiesBytes.Count != ModuleCount)
			{
				break;
			}
			long num = 0L;
			foreach (long moduleCapacitiesByte in ModuleCapacitiesBytes)
			{
				if (moduleCapacitiesByte > 0L && moduleCapacitiesByte <= 1099511627776L && num <= 8796093022208L - moduleCapacitiesByte)
				{
					num += moduleCapacitiesByte;
					continue;
				}
				return null;
			}
			if (!(TotalBytes > num))
			{
				return num;
			}
			return null;
		}
		}
		return null;
	}
}
