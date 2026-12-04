namespace BoosterX.Core;

public sealed class CpuModel2
{
	private double _amount;

	private double _amount2;

	private double _amount3;

	private double _amount4;

	public double? Cpu { get; set; }

	public double? Gpu { get; set; }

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

	public double GetAmount3()
	{
		return _amount3;
	}

	public void SetAmount2(double value)
	{
		_amount3 = value;
	}

	public double GetAmount4()
	{
		return _amount4;
	}

	public void SetAmount3(double value)
	{
		_amount4 = value;
	}
}
