using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;

namespace BoosterX.Core;

internal sealed class HighBoostService
{
	private int _number = 2;

	private IReadOnlyList<string> _items = new BoosterX.Core.ArrayReadOnlyList<string>(new string[3] { "HighBoost", "CalculationA", "CalculationB" });

	private double _amount = 0.03;

	private double _amount2 = 0.05;

	private DoubleHandler8 _doubleHandler8 = new DoubleHandler8();

	private AmdOptimizationObjective _amdOptimizationObjective;

	private int _number2 = 2;

	private double _amount3 = 3.0;

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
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

	public DoubleHandler8 GetDoubleHandler8()
	{
		return _doubleHandler8;
	}

	public void SetDoubleHandler8(DoubleHandler8 doubleHandler8)
	{
		_doubleHandler8 = doubleHandler8;
	}

	public AmdOptimizationObjective GetAmdOptimizationObjective()
	{
		return _amdOptimizationObjective;
	}

	public void SetAmdOptimizationObjective(AmdOptimizationObjective amdOptimizationObjective)
	{
		_amdOptimizationObjective = amdOptimizationObjective;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public double GetAmount3()
	{
		return _amount3;
	}

	public void SetAmount2(double value)
	{
		_amount3 = value;
	}
}
