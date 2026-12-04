namespace BoosterX.Core;

internal sealed class ResourcePathModel
{
	public string Id { get; set; }

	public string ResourcePath { get; set; }

	public long Revision { get; set; }

	public string Sha256 { get; set; }

	public bool OverrideAllowed { get; set; }
}
