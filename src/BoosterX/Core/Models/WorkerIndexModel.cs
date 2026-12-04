namespace BoosterX.Core;

internal sealed class WorkerIndexModel
{
	public int WorkerIndex { get; set; }

	public GroupModel VerifiedLogicalProcessor { get; set; }

	public long BlockIndex { get; set; }

	public uint Expected { get; set; }

	public uint Actual { get; set; }

	public string Pattern { get; set; }
}
