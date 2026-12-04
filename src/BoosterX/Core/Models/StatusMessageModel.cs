namespace BoosterX.Core;

public sealed class StatusMessageModel
{
	private int _number;

	private int _number2;

	private string _text;

	private double _amount;

	private long _number3;

	private long _number4;

	private PreparingMode _preparingMode;

	private CoreController37 _coreController37;

	public string StatusMessage { get; set; }

	public string ProgressText => $"{GetNumber()}/{GetNumber2()}";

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

	public long GetNumber3()
	{
		return _number3;
	}

	public void SetNumberInt64(long value)
	{
		_number3 = value;
	}

	public long GetNumber4()
	{
		return _number4;
	}

	public void SetNumber2(long value)
	{
		_number4 = value;
	}

	public PreparingMode GetPreparingMode()
	{
		return _preparingMode;
	}

	public void SetPreparingMode(PreparingMode preparingMode)
	{
		_preparingMode = preparingMode;
	}

	public CoreController37 GetCoreController37()
	{
		return _coreController37;
	}

	public void SetCoreController37(CoreController37 coreController37)
	{
		_coreController37 = coreController37;
	}

	public bool Validate()
	{
		if (GetPreparingMode() != PreparingMode.Downloading)
		{
			return GetPreparingMode() == PreparingMode.Installing;
		}
		return true;
	}

	public double CalculateValue()
	{
		if (GetNumber2() <= 0)
		{
			return 0.0;
		}
		return ((double)(GetNumber() - 1) * 100.0 + GetAmount()) / (double)GetNumber2();
	}
}
