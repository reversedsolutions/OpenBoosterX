namespace BoosterX.Core;

internal sealed class DoubleHandler5
{
	private readonly BoosterXOptionKind25 _boosterXOptionKind25;

	private readonly double? _amount;

	private readonly int _number;

	private readonly int _number2;

	public DoubleHandler5(BoosterXOptionKind25 boosterXOptionKind25, double? amount = null, int count2 = 0, int count3 = 0)
	{
		_boosterXOptionKind25 = boosterXOptionKind25;
		_amount = amount;
		_number = count2;
		_number2 = count3;
	}

	public BoosterXOptionKind25 GetBoosterXOptionKind25()
	{
		return _boosterXOptionKind25;
	}

	public double? GetNullable()
	{
		return _amount;
	}

	public int GetNumber()
	{
		return _number;
	}

	public int GetNumber2()
	{
		return _number2;
	}
}
