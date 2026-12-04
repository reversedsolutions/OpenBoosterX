using System;

namespace BoosterX.Core;

internal sealed class ControlModel
{
	public MarginKind Control { get; set; }

	public Zen3Mode Family { get; set; }

	public int? NormalizedCoreIndex { get; set; }

	public int? CcdIndex { get; set; }

	public int? CoreWithinCcd { get; set; }

	public int? SmuCoreSelector { get; set; }

	public int Margin { get; set; }

	public string Source { get; set; }

	public Guid SessionId { get; set; }
}
