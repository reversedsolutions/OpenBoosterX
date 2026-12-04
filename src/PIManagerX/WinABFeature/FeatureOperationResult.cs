namespace WinABFeature;

public sealed class FeatureOperationResult
{
	public bool RuntimeAttempted { get; internal set; }

	public int RuntimeStatus { get; internal set; }

	public bool BootAttempted { get; internal set; }

	public int BootStatus { get; internal set; }

	public bool Success
	{
		get
		{
			if (!RuntimeAttempted || RuntimeStatus == 0)
			{
				if (BootAttempted)
				{
					return BootStatus == 0;
				}
				return true;
			}
			return false;
		}
	}
}
