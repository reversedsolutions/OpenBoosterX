using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CpuThroughputFpsDto
{
	[JsonProperty("cpu_throughput_fps")]
	public double? CpuThroughputFps { get; set; }

	[JsonProperty("gpu_geometry_throughput_fps")]
	public double? GpuGeometryThroughputFps { get; set; }

	[JsonProperty("gpu_shader_throughput_fps")]
	public double? GpuShaderThroughputFps { get; set; }

	[JsonProperty("gpu_compute_throughput_fps")]
	public double? GpuComputeThroughputFps { get; set; }

	[JsonProperty("combined_throughput_fps")]
	public double? CombinedThroughputFps { get; set; }

	[JsonProperty("core_baseline_p50_ms")]
	public double? CoreBaselineP50Ms { get; set; }

	[JsonProperty("core_baseline_p95_ms")]
	public double? CoreBaselineP95Ms { get; set; }

	[JsonProperty("core_baseline_p99_ms")]
	public double? CoreBaselineP99Ms { get; set; }

	[JsonProperty("core_loaded_p50_ms")]
	public double? CoreLoadedP50Ms { get; set; }

	[JsonProperty("core_loaded_p95_ms")]
	public double? CoreLoadedP95Ms { get; set; }

	[JsonProperty("core_loaded_p99_ms")]
	public double? CoreLoadedP99Ms { get; set; }

	[JsonProperty("cpu_frame_p50_ms")]
	public double? CpuFrameP50Ms { get; set; }

	[JsonProperty("cpu_frame_p99_ms")]
	public double? CpuFrameP99Ms { get; set; }

	[JsonProperty("gpu_shader_frame_p50_ms")]
	public double? GpuShaderFrameP50Ms { get; set; }

	[JsonProperty("gpu_shader_frame_p99_ms")]
	public double? GpuShaderFrameP99Ms { get; set; }

	[JsonProperty("combined_frame_p50_ms")]
	public double? CombinedFrameP50Ms { get; set; }

	[JsonProperty("combined_frame_p99_ms")]
	public double? CombinedFrameP99Ms { get; set; }
}
