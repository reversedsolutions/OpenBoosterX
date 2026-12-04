namespace BoosterX.Core;

internal sealed class MinimumModel3
{
	private int _number;

	public float? Minimum { get; set; }

	public float? Average { get; set; }

	public float? Maximum { get; set; }

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}
}
