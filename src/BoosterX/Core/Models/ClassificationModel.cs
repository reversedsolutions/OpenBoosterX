using System;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ClassificationModel
{
	public PassedMode Classification { get; set; }

	public PassedMode2? Status { get; set; }

	public string Reason { get; set; }

	public StagesModel Performance { get; set; }

	public bool Synthetic { get; set; }

	public string WorkloadStage { get; set; }

	public IReadOnlyList<int> FailureCoreIndices { get; set; } = Array.Empty<int>();

}
