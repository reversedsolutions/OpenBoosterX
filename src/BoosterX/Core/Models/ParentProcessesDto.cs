using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ParentProcessesDto
{
	[JsonProperty("ParentProcesses")]
	internal List<string> ParentProcesses { get; set; } = new List<string>();


	[JsonProperty("Processes")]
	internal List<string> Processes { get; set; } = new List<string>();


	internal bool Validate()
	{
		List<string> parentProcesses = ParentProcesses;
		if (parentProcesses != null && parentProcesses.Any((string value3) => !string.IsNullOrWhiteSpace(value3)))
		{
			return Processes?.Any((string value4) => !string.IsNullOrWhiteSpace(value4)) ?? false;
		}
		return false;
	}
}
