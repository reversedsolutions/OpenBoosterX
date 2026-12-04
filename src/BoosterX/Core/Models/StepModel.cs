namespace BoosterX.Core;

internal sealed class StepModel
{
	private StepKind _stepKind;

	public string Step { get; set; }

	public string Detail { get; set; }

	public StepKind GetStepKind()
	{
		return _stepKind;
	}

	public void SetStepKind(StepKind stepKind)
	{
		_stepKind = stepKind;
	}
}
