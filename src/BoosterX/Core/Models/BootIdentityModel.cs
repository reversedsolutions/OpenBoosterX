using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BootIdentityModel
{
	public string BootIdentity { get; set; }

	public string CpuKey { get; set; }

	public string VectorFingerprint { get; set; }

	public BoosterX.UI.UnavailableMode VectorSource { get; set; }

	public bool PendingTransaction { get; set; }

	public int? TargetCoreMargin { get; set; }

	public bool TargetCoreApplied { get; set; }

	public string WorkloadSignature { get; set; }
}
