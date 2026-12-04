namespace PIManagerX;

public sealed class DeviceStateResult
{
	public string InstanceId { get; internal set; }

	public DeviceStateOutcome Outcome { get; internal set; }

	public uint OperationCode { get; internal set; }

	public uint StatusCode { get; internal set; }

	public uint Status { get; internal set; }

	public uint ProblemCode { get; internal set; }

	public bool Applied => Outcome == DeviceStateOutcome.Applied;
}
