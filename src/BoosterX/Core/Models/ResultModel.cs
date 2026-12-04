using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ResultModel
{
	public NoRegressionDetectedMode Result { get; set; }

	public string Reason { get; set; }

	public bool Comparable => Result != NoRegressionDetectedMode.EvidenceInsufficient;

	public IReadOnlyList<StageModel> Metrics { get; set; } = Array.Empty<StageModel>();


	public IReadOnlyList<StageModel3> ClockStretch { get; set; } = Array.Empty<StageModel3>();


	public AutoCoClockStretchResult EfficiencyBenefit { get; set; }
}
