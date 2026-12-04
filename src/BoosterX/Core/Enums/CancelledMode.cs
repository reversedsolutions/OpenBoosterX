namespace BoosterX.Core;

public enum CancelledMode
{
	None,
	Cancelled,
	NoPackagesSelected,
	MissingDownloadUrl,
	DownloadFailed,
	NoPackagesDownloaded,
	PackagePathInvalid,
	PackageNotFound,
	DeploymentFailed,
	PrerequisitesFailed,
	Unknown
}
