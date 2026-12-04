using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class BackgroundCpuWarningPercDto
{
	[JsonProperty("background_cpu_warning_percent")]
	public double? BackgroundCpuWarningPercent { get; set; }
}
