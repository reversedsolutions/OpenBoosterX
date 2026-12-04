using System;

namespace BoosterX.Core;

internal sealed class MinimumModel
{
	public uint Minimum { get; }

	public uint Maximum { get; }

	public uint Step { get; }

	public MinimumModel(uint value, uint count, uint count2)
	{
		if (count2 == 0 || value > count)
		{
			throw new ArgumentOutOfRangeException("count2");
		}
		Minimum = value;
		Maximum = count;
		Step = count2;
	}

	public bool IsValidUInt32(uint value)
	{
		if (value >= Minimum && value <= Maximum)
		{
			return (value - Minimum) % Step == 0;
		}
		return false;
	}
}
