namespace BoosterX.Core;

internal sealed class RevisionModel
{
	public long Revision { get; set; }

	public string PayloadJson { get; set; }

	public string Sha256 { get; set; }

	public string Signature { get; set; }
}
