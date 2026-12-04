namespace BoosterX.Core;

internal sealed class StageModel3
{
	public string Stage { get; set; }

	public NotApplicableMode Classification { get; set; }

	public double? CoreClockMhz { get; set; }

	public double? EffectiveClockMhz { get; set; }

	public double? StretchPercent { get; set; }

	public double? BaselineEffectiveMhz { get; set; }

	public double? CandidateEffectiveMhz { get; set; }

	public double? AllowedAdditionalStretchPercent { get; set; }
}
