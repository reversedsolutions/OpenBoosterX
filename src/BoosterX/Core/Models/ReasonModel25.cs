namespace BoosterX.Core;

internal sealed class ReasonModel25
{
	public State7 State { get; set; }

	public string Reason { get; set; }

	public bool Validate()
	{
		return State == (State7)4;
	}
}
