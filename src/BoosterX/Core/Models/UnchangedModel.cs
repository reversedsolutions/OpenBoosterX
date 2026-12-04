namespace BoosterX.Core;

internal sealed class UnchangedModel
{
	public bool Unchanged { get; set; }

	public long Revision { get; set; }

	public string PayloadJson { get; set; }

	public string Sha256 { get; set; }

	public string Signature { get; set; }
}
