namespace BoosterX.Core;

internal sealed class ReasonModel8
{
	private int _number;

	private int _number2;

	private double _amount;

	private double _amount2;

	private double? _nullable;

	private int _number3;

	private int _number4;

	private int _number5;

	private LowMode _lowMode;

	public string Reason { get; set; }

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

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	public double GetAmount2()
	{
		return _amount2;
	}

	public void SetAmountDouble(double value)
	{
		_amount2 = value;
	}

	public double? GetNullable()
	{
		return _nullable;
	}

	public void SetDouble(double? value)
	{
		_nullable = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public int GetNumber4()
	{
		return _number4;
	}

	public void SetNumber3(int value)
	{
		_number4 = value;
	}

	public int GetNumber5()
	{
		return _number5;
	}

	public void SetNumber4(int value)
	{
		_number5 = value;
	}

	public LowMode GetLowMode()
	{
		return _lowMode;
	}

	public void SetLowMode(LowMode lowMode)
	{
		_lowMode = lowMode;
	}
}
