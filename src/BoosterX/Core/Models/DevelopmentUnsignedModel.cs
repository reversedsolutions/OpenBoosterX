namespace BoosterX.Core;

internal sealed class DevelopmentUnsignedModel
{
	public bool DevelopmentUnsigned { get; set; }

	public string Product { get; set; }

	public string WorkerVersion { get; set; }

	public string ProtocolMajor { get; set; }

	public string KernelSet { get; set; }

	public string FileName { get; set; }

	public string Sha256 { get; set; }

	public string SignerSubject { get; set; }

	public string SignerThumbprint { get; set; }

	public string ImportedUtc { get; set; }

	public string ImportToolVersion { get; set; }
}
