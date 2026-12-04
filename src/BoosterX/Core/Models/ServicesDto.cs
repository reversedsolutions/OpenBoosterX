using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class ServicesDto
{
	[JsonProperty("Services")]
	internal List<string> Services { get; set; } = new List<string>();


	[JsonProperty("Processes")]
	internal List<string> Processes { get; set; } = new List<string>();


	[JsonProperty("ChildProcesses")]
	internal List<ParentProcessesDto> ChildProcesses { get; set; } = new List<ParentProcessesDto>();


	internal bool Validate()
	{
		List<string> services = Services;
		if (services == null || !services.Any((string value3) => !string.IsNullOrWhiteSpace(value3)))
		{
			List<string> processes = Processes;
			if (processes == null || !processes.Any((string value4) => !string.IsNullOrWhiteSpace(value4)))
			{
				return ChildProcesses?.Any((ParentProcessesDto parentProcesse5) => parentProcesse5?.Validate() ?? false) ?? false;
			}
		}
		return true;
	}
}
