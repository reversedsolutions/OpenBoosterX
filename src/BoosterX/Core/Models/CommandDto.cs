using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CommandDto
{
	[JsonProperty("Command")]
	public string Command { get; set; }

	[JsonProperty("Description")]
	public Dictionary<string, string> Description { get; set; }
}
