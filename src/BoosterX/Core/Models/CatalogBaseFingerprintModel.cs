namespace BoosterX.Core;

internal sealed class CatalogBaseFingerprintModel
{
	public string CatalogBaseFingerprint { get; set; }

	public int SchemaVersion { get; set; }

	public long PolicyRevision { get; set; }

	public string MinAppVersion { get; set; }

	public string MaxAppVersion { get; set; }

	public TargetTypeModel[] Items { get; set; }

	public BaseSha256Model[] Catalogs { get; set; }

	public string LocalizationLocale { get; set; }

	public CatalogIdModel[] Localizations { get; set; }
}
