namespace BoosterX.RemoteRepairContract;

internal sealed class RepairAction
{
	public string Kind { get; set; }

	public string Path { get; set; }

	public string Name { get; set; }

	public string View { get; set; }

	public string ValueType { get; set; }

	public string Value { get; set; }
}
