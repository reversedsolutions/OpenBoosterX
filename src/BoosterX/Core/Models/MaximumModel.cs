using System;

namespace BoosterX.Core;

internal sealed class MaximumModel
{
	private int _current;

	private int _number;

	private Random _random;

	public int Maximum { get; private set; }

	public int Minimum { get; private set; }

	public int Current => _current;

	private MaximumModel()
	{
	}

	public MaximumModel(int value, int count)
		: this(value, count, new Random())
	{
	}

	public MaximumModel(int value, int count, Random random)
	{
		Minimum = value;
		Maximum = count;
		_current = value;
		_number = 0;
		SetRandom(random);
	}

	public int GetNumber()
	{
		return _number;
	}

	public Random GetRandom()
	{
		return _random;
	}

	public void SetRandom(Random random)
	{
		_random = random;
	}

	public void RunAction()
	{
		_number = 0;
		_current = Minimum;
	}

	public int CalculateValue()
	{
		_number++;
		double num = (float)(Maximum - Minimum) / 100f;
		_current = (int)Math.Floor(num * (double)_number) + Minimum;
		return Math.Min(Math.Max(_current, Minimum), Maximum);
	}
}
