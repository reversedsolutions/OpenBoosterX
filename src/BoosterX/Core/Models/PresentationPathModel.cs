using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PresentationPathModel
{
	[JsonProperty("background_cpu_percent", NullValueHandling = (NullValueHandling)1)]
	public double? BackgroundCpuPercent { get; set; }

	[JsonProperty("background_ram_bytes", NullValueHandling = (NullValueHandling)1)]
	public long? BackgroundRamBytes { get; set; }

	[JsonProperty("process_count", NullValueHandling = (NullValueHandling)1)]
	public int? ProcessCount { get; set; }

	[JsonProperty("cpu_temperature_c", NullValueHandling = (NullValueHandling)1)]
	public double? CpuTemperatureC { get; set; }

	[JsonProperty("gpu_temperature_c", NullValueHandling = (NullValueHandling)1)]
	public double? GpuTemperatureC { get; set; }

	[JsonProperty("cpu_effective_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public double? CpuEffectiveClockMhz { get; set; }

	[JsonProperty("gpu_clock_mhz", NullValueHandling = (NullValueHandling)1)]
	public double? GpuClockMhz { get; set; }

	[JsonProperty("cpu_package_power_watts", NullValueHandling = (NullValueHandling)1)]
	public double? CpuPackagePowerWatts { get; set; }

	[JsonProperty("gpu_board_power_watts", NullValueHandling = (NullValueHandling)1)]
	public double? GpuBoardPowerWatts { get; set; }

	[JsonProperty("present_mode", NullValueHandling = (NullValueHandling)1)]
	public string PresentMode { get; set; }

	[JsonProperty("presentation_path", NullValueHandling = (NullValueHandling)1)]
	public string PresentationPath { get; set; }
}
