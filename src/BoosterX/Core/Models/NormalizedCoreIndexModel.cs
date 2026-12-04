using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class NormalizedCoreIndexModel
{
	public int NormalizedCoreIndex { get; set; }

	public ushort WindowsGroup { get; set; }

	public byte WindowsCoreIndex { get; set; }

	public int? CcdIndex { get; set; }

	public int? CcxIndex { get; set; }

	public int? CoreIndexWithinCcd { get; set; }

	public int? SmuCoreSelector { get; set; }

	public FullCcdContiguousMode SelectorEvidence { get; set; }

	public IReadOnlyList<GroupModel> LogicalProcessors { get; set; } = Array.Empty<GroupModel>();

}
