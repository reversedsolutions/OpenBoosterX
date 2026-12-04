namespace WinABFeature;

public sealed class SubscriptionRequest
{
	public ushort ReportingKind { get; set; }

	public ushort ReportingOptions { get; set; }

	public ulong ReportingTarget { get; set; }

	public bool UpdateRuntime { get; set; } = true;


	public bool UpdateRegistry { get; set; } = true;

}
