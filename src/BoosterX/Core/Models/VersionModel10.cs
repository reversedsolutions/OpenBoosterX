using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class VersionModel10
{
	public int Version { get; set; } = 1;


	public string BootIdentity { get; set; }

	public string ConsumedBootIdentity { get; set; }

	public string CpuKey { get; set; }

	public string PlanHash { get; set; }

	public string SnapshotHash { get; set; }

	public InProgressMode Status { get; set; }

	public string ReasonKey { get; set; }

	public DateTime? ClaimedUtc { get; set; }

	public DateTime? FinishedUtc { get; set; }

	public int ConsecutiveFailures { get; set; }

	public bool CircuitOpen { get; set; }

	public bool EmergencyDisabled { get; set; }

	public bool Registered { get; set; }

	public string LastApplyResult { get; set; }

	public bool HardwareCommandAttempted { get; set; }
}
