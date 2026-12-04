using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CandidateModel
{
	public int Candidate { get; set; }

	public IReadOnlyList<int> CoreIndices { get; set; } = Array.Empty<int>();


	public IReadOnlyList<int> LeftCoreIndices { get; set; } = Array.Empty<int>();


	public IReadOnlyList<int> RightCoreIndices { get; set; } = Array.Empty<int>();


	public string Classification { get; set; } = "GroupInteractionFailure";


	public int Depth { get; set; }

	public IReadOnlyList<int> ParentCoreIndices { get; set; } = Array.Empty<int>();


	public string Relationship { get; set; }

	public IReadOnlyDictionary<int, int> PassValuesByCore { get; set; } = new Dictionary<int, int>();


	public IReadOnlyDictionary<int, int> FailValuesByCore { get; set; } = new Dictionary<int, int>();


	public IReadOnlyDictionary<int, int> PerformancePreferredValuesByCore { get; set; } = new Dictionary<int, int>();


	public IReadOnlyDictionary<int, int> ValidatedValuesByCore { get; set; } = new Dictionary<int, int>();


	public IReadOnlyDictionary<string, int> PassVector { get; set; } = new Dictionary<string, int>();


	public IReadOnlyDictionary<string, int> FailVector { get; set; } = new Dictionary<string, int>();


	public IReadOnlyDictionary<string, int> ValidatedVector { get; set; } = new Dictionary<string, int>();


	public string PassVectorFingerprint { get; set; }

	public string FailVectorFingerprint { get; set; }

	public string ValidatedVectorFingerprint { get; set; }

	public bool PerformanceImproved { get; set; }

	public string Confidence { get; set; }
}
