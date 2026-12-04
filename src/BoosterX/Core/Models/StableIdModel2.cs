namespace BoosterX.Core;

internal sealed class StableIdModel2
{
	public string StableId { get; set; }

	public uint? AcValue { get; set; }

	public uint? DcValue { get; set; }

	public bool IsRelevant { get; set; } = true;


	public string Source { get; set; }

	public string Availability { get; set; }
}
