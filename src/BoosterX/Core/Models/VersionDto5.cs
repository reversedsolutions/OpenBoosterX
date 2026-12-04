using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class VersionDto5
{
	[JsonProperty("version")]
	public string Version { get; set; }

	[JsonProperty("kind")]
	public string Kind { get; set; }

	[JsonProperty("hash")]
	public string Hash { get; set; }

	[JsonProperty("enabled_tests")]
	public List<string> EnabledTests { get; set; } = new List<string>();


	[JsonProperty("effective_durations_ms")]
	public TransitionDto EffectiveDurationsMs { get; set; }
}
