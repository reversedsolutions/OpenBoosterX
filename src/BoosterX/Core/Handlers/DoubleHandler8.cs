using System;
using System.Linq;

namespace BoosterX.Core;

internal sealed class DoubleHandler8
{
	private double _amount = 3.0;

	private double _amount2 = 2.0;

	private int _number = 4;

	private int _number2 = 2;

	private bool _flag;

	private double _amount3 = 0.95;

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

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public double GetAmount3()
	{
		return _amount3;
	}

	public void SetAmount2(double value)
	{
		_amount3 = value;
	}

	internal bool IsValidStageModel2(StageModel2 stageModel2)
	{
		if (stageModel2.Continuous)
		{
			return !new string[5] { "Idle", "Wake", "Burst", "Transition", "Scheduler" }.Any(delegate(string value2)
			{
				string stage = stageModel2.Stage;
				return stage != null && stage.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0;
			});
		}
		return false;
	}
}
