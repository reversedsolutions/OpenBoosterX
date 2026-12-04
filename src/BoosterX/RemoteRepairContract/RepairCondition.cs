namespace BoosterX.RemoteRepairContract;

internal sealed class RepairCondition
{
	public RepairCondition[] All { get; set; }

	public RepairCondition[] Any { get; set; }

	public string Kind { get; set; }

	public string Path { get; set; }

	public string Name { get; set; }

	public string View { get; set; }

	public string Operator { get; set; }

	public string Value { get; set; }
}
