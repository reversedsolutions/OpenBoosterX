using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class EligibleDto
{
	[JsonProperty("eligible")]
	public bool Eligible { get; set; }

	[JsonProperty("classification")]
	public string Classification { get; set; }

	[JsonProperty("invalid")]
	public bool Invalid { get; set; }

	[JsonProperty("diagnostic_run")]
	public bool DiagnosticRun { get; set; }

	[JsonProperty("warnings")]
	public List<HighBackgroundCpuMode> Warnings { get; set; } = new List<HighBackgroundCpuMode>();


	[JsonProperty("engine_warning_count")]
	public int EngineWarningCount { get; set; }
}
