using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class VersionModel8
{
	public int Version { get; set; } = 1;


	public Guid SessionId { get; set; }

	public string BootIdentity { get; set; }

	public WholeCpuMode TargetKind { get; set; }

	public int? PhysicalCoreIndex { get; set; }

	public ThreadMode ThreadMode { get; set; }

	public IntegerMode Workload { get; set; }

	public DateTime StartedUtc { get; set; }

	public string Stage { get; set; }

	public double IntendedDurationMilliseconds { get; set; }

	public Guid? ProfileSessionId { get; set; }

	public string Profile { get; set; }

	public string ValidationScope { get; set; }

	public int? CcdIndex { get; set; }

	public int? CoreIndexWithinCcd { get; set; }

	public int? SmuCoreSelector { get; set; }

	public int? PhysicalCoreOrdinal { get; set; }

	public int? TotalCores { get; set; }

	public int? StageIndex { get; set; }

	public int? TotalStages { get; set; }

	public bool Active { get; set; }
}
