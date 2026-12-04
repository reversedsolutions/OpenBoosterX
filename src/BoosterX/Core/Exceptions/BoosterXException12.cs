using System;

namespace BoosterX.Core;

public sealed class BoosterXException12 : Exception
{
	private int _number;

	private int _number2;

	internal BoosterXException12(string value, int count, int count2)
		: base(value)
	{
		SetNumberInt32(count);
		SetNumber(count2);
	}

	internal BoosterXException12(int value, int count)
		: this($"Length of string is out of range. Expected a value between {value} and {count}", value, count)
	{
	}

	internal BoosterXException12(int value)
		: this($"Length of string is out of range. Expected a value with a maximum length of {value}", 0, value)
	{
	}

	public int GetNumber()
	{
		return _number;
	}

	private void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	private void SetNumberInt32(int value)
	{
		_number2 = value;
	}
}
