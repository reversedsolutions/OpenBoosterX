using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class CpuThroughputFpsDtoHelper
{
	internal static CpuThroughputFpsDto ResolveCpuThroughputFpsDto(PolicyRevisionDto2 policyRevisionDto2)
	{
		List<PhaseDto> list;
		if (policyRevisionDto2 != null)
		{
			RawSchemaVersionDto2 measurement = policyRevisionDto2.Measurement;
			if (measurement != null)
			{
				StatisticsModelVersionDto statistics = measurement.Statistics;
				if (statistics != null)
				{
					list = statistics.Phases;
					if (list != null)
					{
						goto IL_002d;
					}
				}
			}
		}
		list = new List<PhaseDto>();
		goto IL_002d;
		IL_002d:
		Dictionary<int, PhaseDto> map = list.Where((PhaseDto phaseDto3) => phaseDto3 != null && phaseDto3.BlockIndex == 0).GroupBy((PhaseDto phaseDto4) => phaseDto4.Workload).ToDictionary((IGrouping<int, PhaseDto> grouping5) => grouping5.Key, (IGrouping<int, PhaseDto> grouping6) => grouping6.First());
		PhaseDto phaseDto5 = ResolvePhaseDto(map, 1);
		PhaseDto phaseDto6 = ResolvePhaseDto(map, 2);
		PhaseDto phaseDto7 = ResolvePhaseDto(map, 3);
		PhaseDto phaseDto8 = ResolvePhaseDto(map, 4);
		PhaseDto phaseDto9 = ResolvePhaseDto(map, 5);
		PhaseDto phaseDto10 = ResolvePhaseDto(map, 6);
		PhaseDto phaseDto11 = ResolvePhaseDto(map, 7);
		return new CpuThroughputFpsDto
		{
			CpuThroughputFps = phaseDto5?.ThroughputFps,
			GpuGeometryThroughputFps = phaseDto6?.ThroughputFps,
			GpuShaderThroughputFps = phaseDto7?.ThroughputFps,
			GpuComputeThroughputFps = phaseDto8?.ThroughputFps,
			CombinedThroughputFps = phaseDto9?.ThroughputFps,
			CoreBaselineP50Ms = phaseDto10?.CoreLatencyMs?.Median,
			CoreBaselineP95Ms = phaseDto10?.CoreLatencyMs?.P95,
			CoreBaselineP99Ms = phaseDto10?.CoreLatencyMs?.P99,
			CoreLoadedP50Ms = phaseDto11?.CoreLatencyMs?.Median,
			CoreLoadedP95Ms = phaseDto11?.CoreLatencyMs?.P95,
			CoreLoadedP99Ms = phaseDto11?.CoreLatencyMs?.P99,
			CpuFrameP50Ms = phaseDto5?.FrameTimeMs?.Median,
			CpuFrameP99Ms = phaseDto5?.FrameTimeMs?.P99,
			GpuShaderFrameP50Ms = phaseDto7?.FrameTimeMs?.Median,
			GpuShaderFrameP99Ms = phaseDto7?.FrameTimeMs?.P99,
			CombinedFrameP50Ms = phaseDto9?.FrameTimeMs?.Median,
			CombinedFrameP99Ms = phaseDto9?.FrameTimeMs?.P99
		};
	}

	private static PhaseDto ResolvePhaseDto(IReadOnlyDictionary<int, PhaseDto> map, int count)
	{
		if (!map.TryGetValue(count, out var value))
		{
			return null;
		}
		return value;
	}
}
