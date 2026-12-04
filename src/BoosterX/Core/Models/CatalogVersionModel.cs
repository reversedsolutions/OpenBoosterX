namespace BoosterX.Core;

internal sealed class CatalogVersionModel
{
	public int CatalogVersion { get; set; }

	public long Revision { get; set; }

	public DisplayNameModel11[] Models { get; set; }
}
