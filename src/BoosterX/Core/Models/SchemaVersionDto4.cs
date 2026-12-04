using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SchemaVersionDto4
{
	[JsonProperty("schema_version")]
	public string SchemaVersion { get; set; } = "pcbx-diagnostics-v1";


	[JsonProperty("presentation", NullValueHandling = (NullValueHandling)1)]
	public ApiDto Presentation { get; set; }

	[JsonProperty("statistics", NullValueHandling = (NullValueHandling)1)]
	public List<PhaseDto> Statistics { get; set; }

	[JsonProperty("latency_path", NullValueHandling = (NullValueHandling)1)]
	public VersionDto2 LatencyPath { get; set; }

	[JsonProperty("present_data", NullValueHandling = (NullValueHandling)1)]
	public LatencyBaselineDto PresentData { get; set; }

	[JsonProperty("quality", NullValueHandling = (NullValueHandling)1)]
	public ClassificationVersionDto Quality { get; set; }

	[JsonProperty("quality_warnings", NullValueHandling = (NullValueHandling)1)]
	public List<string> QualityWarnings { get; set; }

	[JsonProperty("engine_warnings", NullValueHandling = (NullValueHandling)1)]
	public List<string> EngineWarnings { get; set; }
}
