using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class StatisticsModelVersionDto
{
	[JsonProperty("statistics_model_version")]
	public string StatisticsModelVersion { get; set; }

	[JsonProperty("phases")]
	public List<PhaseDto> Phases { get; set; } = new List<PhaseDto>();

}
