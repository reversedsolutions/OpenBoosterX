using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class LevelDto
{
	[JsonProperty("level")]
	public int Level { get; set; }

	[JsonProperty("systemId")]
	public int SystemId { get; set; }
}
