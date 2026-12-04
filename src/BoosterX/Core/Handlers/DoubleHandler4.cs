using System.Diagnostics;

namespace BoosterX.Core;

internal sealed class DoubleHandler4
{
	internal long _length;

	internal long _length2;

	private long _length3;

	private int _number;

	private int _number2;

	private int _number3;

	private double _amount;

	public int GetNumber()
	{
		return _number;
	}

	internal void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	internal void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	private void SetNumber2(int value)
	{
		_number3 = value;
	}

	public double GetAmount()
	{
		return _amount;
	}

	internal void SetAmount(double value)
	{
		_amount = value;
	}

	public double CalculateValue()
	{
		return (double)_length * 1000.0 / (double)Stopwatch.Frequency;
	}

	public double CalculateValue2()
	{
		return (double)_length2 * 1000.0 / (double)Stopwatch.Frequency;
	}

	public double CalculateValue3()
	{
		return (double)_length3 * 1000.0 / (double)Stopwatch.Frequency;
	}

	internal void ApplyInt64(long value)
	{
		_length3 += Stopwatch.GetTimestamp() - value;
		int number = GetNumber3();
		SetNumber2(number + 1);
	}
}
