namespace BoosterX.Core;

internal interface IMarker
{
	string GetText();

	VersionModel12 GetVersionModel12();

	void EnsureDirectory(VersionModel12 versionModel12);

	void EnsureDirectory2(object value);

	void DeletePath();
}
