namespace BoosterX.Core;

internal sealed class StageModel
{
	public string Stage { get; set; }

	public string WorkloadSignature { get; set; }

	public string Metric { get; set; }

	public double Baseline { get; set; }

	public double Candidate { get; set; }

	public double ChangePercent { get; set; }

	public double AllowedDropPercent { get; set; }

	public bool Regression => ChangePercent <= 0.0 - AllowedDropPercent;
}
