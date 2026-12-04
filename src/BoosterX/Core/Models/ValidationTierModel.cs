using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ValidationTierModel
{
	public AmdAutoCoOption ValidationTier { get; set; }

	public StagesModel SearchPerformanceEvidence { get; set; }

	public ClassificationModel EscalatedStabilityEvidence { get; set; }

	public LegacyMode Phase { get; set; }

	public string ConfigurationHash { get; set; }

	public int ScreeningSeconds { get; set; }

	public int Candidate { get; set; }

	public PassedMode Classification { get; set; }

	public PassedMode2? StabilityStatus { get; set; }

	public string Reason { get; set; }

	public DateTime CapturedUtc { get; set; } = DateTime.UtcNow;


	public AmdAutoCoOption Tier { get; set; }

	public bool Synthetic { get; set; }

	public NoRegressionDetectedMode PerformanceComparison { get; set; } = NoRegressionDetectedMode.EvidenceInsufficient;


	public BootIdentityModel Applied { get; set; }
}
