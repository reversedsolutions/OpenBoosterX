using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class WarningsDto
{
	[JsonProperty("warnings")]
	public List<string> Warnings { get; set; } = new List<string>();


	[JsonProperty("measurement")]
	public bool Measurement { get; set; }

	[JsonProperty("run_quality")]
	public BackgroundBusyPercentDto RunQuality { get; set; }
}
