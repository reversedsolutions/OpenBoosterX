namespace BoosterX.RemoteRepairContract;

internal sealed class RepairRule
{
	public int SchemaVersion { get; set; }

	public string Id { get; set; }

	public long Revision { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public bool Enabled { get; set; }

	public int MinWindowsBuild { get; set; }

	public int MaxWindowsBuild { get; set; }

	public string MinAppVersion { get; set; }

	public string[] Architectures { get; set; }

	public bool RequiresRestart { get; set; }

	public RepairCondition Check { get; set; }

	public RepairAction[] Actions { get; set; }
}
