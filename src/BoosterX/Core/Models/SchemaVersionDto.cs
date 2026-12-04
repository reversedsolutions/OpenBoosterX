using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SchemaVersionDto
{
	[JsonProperty("schema_version")]
	public string SchemaVersion { get; set; } = "pcbx-system-profile-v1";


	[JsonProperty("cpu", NullValueHandling = (NullValueHandling)1)]
	public NameModel15 Cpu { get; set; }

	[JsonProperty("gpus", NullValueHandling = (NullValueHandling)1)]
	public List<NameModel18> Gpus { get; set; }

	[JsonProperty("memory", NullValueHandling = (NullValueHandling)1)]
	public ModelsModel Memory { get; set; }

	[JsonProperty("windows", NullValueHandling = (NullValueHandling)1)]
	public ProductModel Windows { get; set; }

	[JsonProperty("motherboard", NullValueHandling = (NullValueHandling)1)]
	public ManufacturerModel3 Motherboard { get; set; }

	[JsonProperty("display", NullValueHandling = (NullValueHandling)1)]
	public WidthModel Display { get; set; }

	[JsonProperty("benchmark_environment", NullValueHandling = (NullValueHandling)1)]
	public PresentationPathModel BenchmarkEnvironment { get; set; }

	[JsonProperty("boosterx_context", NullValueHandling = (NullValueHandling)1)]
	public CoreController16 BoosterXContext { get; set; }

	[JsonProperty("collection_metadata", NullValueHandling = (NullValueHandling)1)]
	public CollectedUtcDto CollectionMetadata { get; set; }
}
