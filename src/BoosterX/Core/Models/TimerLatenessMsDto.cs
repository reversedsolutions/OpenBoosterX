using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TimerLatenessMsDto
{
	[JsonProperty("timer_lateness_ms")]
	public CountDto TimerLatenessMs { get; set; }
}
