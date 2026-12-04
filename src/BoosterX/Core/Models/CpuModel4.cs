namespace BoosterX.Core;

internal sealed class CpuModel4
{
	private bool _flag;

	private string _text;

	private double _amount;

	private double _amount2;

	private double _amount3;

	private double _amount4;

	public double? Cpu { get; set; }

	public double? Gpu { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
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
