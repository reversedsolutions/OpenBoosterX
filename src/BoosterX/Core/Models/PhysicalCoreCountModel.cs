using System.Linq;

namespace BoosterX.Core;

internal sealed class PhysicalCoreCountModel
{
	public int PhysicalCoreCount { get; set; }

	public int LogicalProcessorCount { get; set; }

	public int CcdCount { get; set; }

	public string SelectorMap { get; set; }

	internal static PhysicalCoreCountModel Create(NormalizedCoreIndexModelManager input)
	{
		return new PhysicalCoreCountModel
		{
			PhysicalCoreCount = (input?.GetReadOnlyList().Count ?? 0),
			LogicalProcessorCount = (input?.CreateGroupModel().Count ?? 0),
			CcdCount = (input?.GetReadOnlyList().Where((NormalizedCoreIndexModel normalizedCore3) => normalizedCore3.CcdIndex.HasValue).Select((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.CcdIndex.Value)
				.Distinct()
				.Count() ?? 0),
			SelectorMap = ((input == null) ? null : string.Join(";", input.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore5) => normalizedCore5.NormalizedCoreIndex).Select((NormalizedCoreIndexModel normalizedCore6) => $"{normalizedCore6.NormalizedCoreIndex}:{normalizedCore6.CcdIndex}:{normalizedCore6.CoreIndexWithinCcd}:{normalizedCore6.SmuCoreSelector}")))
		};
	}
}
