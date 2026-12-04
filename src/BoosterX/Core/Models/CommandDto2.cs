using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CommandDto2
{
	[JsonProperty("Command")]
	public string Command { get; set; }

	[JsonProperty("DefaultValue")]
	public string DefaultValue { get; set; }

	[JsonProperty("IsCheat")]
	public bool IsCheat { get; set; }

	[JsonProperty("IsClient")]
	public bool IsClient { get; set; }

	[JsonProperty("IsServer")]
	public bool IsServer { get; set; }

	[JsonProperty("Description")]
	public Dictionary<string, string> Description { get; set; }
}
