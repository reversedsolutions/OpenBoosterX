using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class BenchmarkRequiredDto
{
	[JsonProperty("benchmark_required")]
	public List<string> BenchmarkRequired { get; set; } = new List<string>();


	[JsonProperty("reanalysis_required")]
	public List<string> ReanalysisRequired { get; set; } = new List<string>();


	[JsonProperty("self_check_required")]
	public List<string> SelfCheckRequired { get; set; } = new List<string>();


	[JsonProperty("optional")]
	public List<string> Optional { get; set; } = new List<string>();


	[JsonProperty("extra_file_policy")]
	public string ExtraFilePolicy { get; set; }

	[JsonProperty("complete_marker")]
	public string CompleteMarker { get; set; }

	[JsonProperty("incomplete_marker")]
	public string IncompleteMarker { get; set; }
}
