namespace BoosterX.Core;

internal sealed class UInt32Handler3
{
	private int _number;

	private int _number2;

	private int _number3;

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	internal uint CalculateValue(int value)
	{
		return UInt32Helper2.CalculateValue(value, GetNumber2(), GetNumber3());
	}

	internal string GetText()
	{
		return $"{GetNumber2()}:{GetNumber3()}";
	}
}
