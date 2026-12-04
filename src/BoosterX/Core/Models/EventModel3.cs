namespace BoosterX.Core;

internal sealed class EventModel3
{
	public EventIdModel Event { get; set; }

	public int? TargetPhysicalCoreIndex { get; set; }

	public int? TargetCcdIndex { get; set; }

	public int? TargetCoreIndexWithinCcd { get; set; }

	public string Stage { get; set; }

	public bool? CorrelatedToTargetCore { get; set; }
}
