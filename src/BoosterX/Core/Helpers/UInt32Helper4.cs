namespace BoosterX.Core;

internal static class UInt32Helper4
{
	internal static bool TryGetValue(uint value, out uint count)
	{
		count = value & 0xFFFFu;
		return count != 0;
	}

	internal static bool TryGetValueUInt32(uint value, int count, out uint count2)
	{
		count2 = 0u;
		if (value != 0 && count >= -200 && count <= 200)
		{
			long num = value + count;
			if (num > 0L && num <= 65535L)
			{
				count2 = (uint)num;
				return true;
			}
			return false;
		}
		return false;
	}

	internal static int CalculateValue(uint value, uint count)
	{
		return (int)(count - value);
	}

	internal static string FormatText(uint value, uint count, uint count2)
	{
		return $"delta={CalculateValue(value, count2)}; base={value}; " + $"wire_absolute={count}; readback_absolute={count2}";
	}
}
