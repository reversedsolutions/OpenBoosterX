namespace BoosterX.Core;

internal sealed class ChangeModel
{
	public EnableModel Change { get; set; }

	public FailedMode Outcome { get; set; }

	public string State { get; set; }

	public int? ExitCode { get; set; }

	public string Error { get; set; }

	public bool RetryOffered { get; set; }

	public bool Accepted
	{
		get
		{
			FailedMode outcome = Outcome;
			if ((uint)(outcome - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}
}
