namespace BoosterX.Core;

internal sealed class UInt32Entry2
{
	private readonly uint[] _values = new uint[262144];

	private readonly uint _count;

	internal UInt32Entry2(int value)
	{
		_count = (uint)value;
		uint value2 = _count;
		for (int i = 0; i < _values.Length; i++)
		{
			_values[i] = CalculateValue(ref value2);
		}
	}

	private static uint CalculateValue(ref uint value)
	{
		return value = value * 1664525 + 1013904223;
	}

	internal bool Validate()
	{
		uint value = _count;
		int num = 0;
		while (true)
		{
			if (num < _values.Length)
			{
				if (_values[num] != CalculateValue(ref value))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	internal void RunAction(int value)
	{
		_values[value] ^= 1u;
	}
}
