namespace BoosterX.Core;

internal sealed class ExecutionSpeedControlledModel
{
	public bool? ExecutionSpeedControlled { get; set; }

	public bool? ExecutionSpeedThrottled { get; set; }

	public string Source { get; set; }

	public string Failure { get; set; }
}
