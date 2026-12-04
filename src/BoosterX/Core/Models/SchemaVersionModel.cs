namespace BoosterX.Core;

internal sealed class SchemaVersionModel
{
	public int SchemaVersion { get; set; }

	public ResourcePathModel[] Catalogs { get; set; }
}
