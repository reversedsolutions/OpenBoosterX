namespace BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

public class PackageApplicability
{
	public int TargetPlatform { get; set; }

	public long MinVersion { get; set; }

	public long MaxVersion { get; set; }

	public string Category { get; set; }

	public bool IsBeta { get; set; }
}
