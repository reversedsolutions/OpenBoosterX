namespace WinABFeature;

public sealed class SubscriptionOperationResult
{
	public bool RuntimeAttempted { get; internal set; }

	public int RuntimeStatus { get; internal set; }

	public bool RegistryAttempted { get; internal set; }

	public int RegistryStatus { get; internal set; }

	public bool Success
	{
		get
		{
			if (!RuntimeAttempted || RuntimeStatus == 0)
			{
				if (RegistryAttempted)
				{
					return RegistryStatus == 0;
				}
				return true;
			}
			return false;
		}
	}
}
