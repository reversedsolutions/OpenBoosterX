namespace WinABFeature;

public sealed class ImportResult
{
	public int RuntimeCount { get; internal set; }

	public int BootCount { get; internal set; }

	public FeatureOperationResult ApplyResult { get; internal set; } = new FeatureOperationResult();

}
