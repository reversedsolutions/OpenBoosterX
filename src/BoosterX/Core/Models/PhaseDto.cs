using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class PhaseDto
{
	[JsonProperty("phase")]
	public int Phase { get; set; }

	[JsonProperty("workload")]
	public int Workload { get; set; }

	[JsonProperty("block_index")]
	public int BlockIndex { get; set; }

	[JsonProperty("block_throughput_cv", NullValueHandling = (NullValueHandling)1)]
	public double? BlockThroughputCv { get; set; }

	[JsonProperty("block_throughput_median", NullValueHandling = (NullValueHandling)1)]
	public double? BlockThroughputMedian { get; set; }

	[JsonProperty("block_throughput_geometric_mean", NullValueHandling = (NullValueHandling)1)]
	public double? BlockThroughputGeometricMean { get; set; }

	[JsonProperty("first_last_block_delta", NullValueHandling = (NullValueHandling)1)]
	public double? FirstLastBlockDelta { get; set; }

	[JsonProperty("block_trend_per_step", NullValueHandling = (NullValueHandling)1)]
	public double? BlockTrendPerStep { get; set; }

	[JsonProperty("order_position_range", NullValueHandling = (NullValueHandling)1)]
	public double? OrderPositionRange { get; set; }

	[JsonProperty("throughput_fps")]
	public double? ThroughputFps { get; set; }

	[JsonProperty("one_percent_low_fps")]
	public double? OnePercentLowFps { get; set; }

	[JsonProperty("point_one_percent_low_fps")]
	public double? PointOnePercentLowFps { get; set; }

	[JsonProperty("frame_time_ms")]
	public CountDto FrameTimeMs { get; set; }

	[JsonProperty("cpu_ms")]
	public CountDto CpuMs { get; set; }

	[JsonProperty("gpu_ms")]
	public CountDto GpuMs { get; set; }

	[JsonProperty("core_latency_ms")]
	public CountDto CoreLatencyMs { get; set; }

	[JsonProperty("stimulus_to_present_ms")]
	public CountDto StimulusToPresentMs { get; set; }

	[JsonProperty("present_to_display_ms")]
	public CountDto PresentToDisplayMs { get; set; }

	[JsonProperty("software_stimulus_to_display_ms")]
	public CountDto SoftwareStimulusToDisplayMs { get; set; }

	[JsonProperty("consistency")]
	public StallRateDto Consistency { get; set; }
}
