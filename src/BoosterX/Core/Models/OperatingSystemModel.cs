using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class OperatingSystemModel
{
	[JsonProperty("runtime_environment", NullValueHandling = (NullValueHandling)1)]
	public SchemaVersionDto3 RuntimeEnvironment { get; set; }

	public string OperatingSystem { get; set; }

	public string CpuModel { get; set; }

	public int? LogicalProcessors { get; set; }

	public int? PhysicalCores { get; set; }

	public string GpuAdapterName { get; set; }

	public int? GpuVendorId { get; set; }

	public int? GpuDeviceId { get; set; }

	public long? VramBytes { get; set; }

	public string DriverVersion { get; set; }

	public long? RamBytes { get; set; }

	public string OutputName { get; set; }
}
