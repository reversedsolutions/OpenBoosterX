using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class RuntimeEnvironmentDto
{
	[JsonProperty("runtime_environment")]
	public SchemaVersionDto3 RuntimeEnvironment { get; set; }

	[JsonProperty("os")]
	public string Os { get; set; }

	[JsonProperty("cpu")]
	public string Cpu { get; set; }

	[JsonProperty("logical_processors")]
	public int? LogicalProcessors { get; set; }

	[JsonProperty("physical_cores")]
	public int? PhysicalCores { get; set; }
}
