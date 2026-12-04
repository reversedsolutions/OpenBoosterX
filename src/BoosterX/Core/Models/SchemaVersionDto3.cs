using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SchemaVersionDto3
{
	[JsonProperty("schema_version")]
	public int SchemaVersion { get; set; } = 1;


	[JsonProperty("compatibility_layer")]
	public string CompatibilityLayer { get; set; } = "unknown";


	[JsonProperty("compatibility_confidence")]
	public string CompatibilityConfidence { get; set; } = "unknown";


	[JsonProperty("virtualization")]
	public string Virtualization { get; set; } = "unknown";


	[JsonProperty("virtualization_confidence")]
	public string VirtualizationConfidence { get; set; } = "unknown";


	[JsonProperty("host_os", NullValueHandling = (NullValueHandling)1)]
	public string HostOs { get; set; }

	[JsonProperty("runtime_version", NullValueHandling = (NullValueHandling)1)]
	public string RuntimeVersion { get; set; }

	[JsonIgnore]
	public bool IsEnabled
	{
		get
		{
			bool result;
			if (!(result = SchemaVersion != 1 || CompatibilityLayer != "none" || CompatibilityConfidence != "detected" || VirtualizationConfidence != "detected"))
			{
				string virtualization = Virtualization;
				bool flag = ((virtualization == "not_detected" || virtualization == "hypervisor") ? true : false);
				result = !flag;
			}
			return result;
		}
	}
}
