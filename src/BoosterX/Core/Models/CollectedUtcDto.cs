using System;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CollectedUtcDto
{
	[JsonProperty("collected_utc")]
	public DateTimeOffset CollectedUtc { get; set; }

	[JsonProperty("collector_version")]
	public string CollectorVersion { get; set; } = "boosterx-system-profile-1";

}
