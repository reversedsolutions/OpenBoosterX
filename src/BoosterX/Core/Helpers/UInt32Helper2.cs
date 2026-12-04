using System;

namespace BoosterX.Core;

internal static class UInt32Helper2
{
	internal static uint CalculateValue(int value, int count, int count2)
	{
		if ((count < 0 || count > 15) ? true : false)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if ((count2 < 0 || count2 > 7) ? true : false)
		{
			throw new ArgumentOutOfRangeException("count2");
		}
		return (uint)((count << 28) | (count2 << 20) | (ushort)value);
	}

	internal static uint CalculateValueInt32(int value)
	{
		return (uint)value;
	}

	internal static bool TryGetValue(uint value, out int count, out int count2, out int count3)
	{
		count = (int)((value >> 28) & 0xF);
		count2 = (int)((value >> 20) & 0xFF);
		count3 = (short)value;
		return count2 <= 7;
	}

	internal static int CalculateValueUInt32(uint value)
	{
		return (short)value;
	}

	internal static string FormatText(uint value)
	{
		if (!TryGetValue(value, out var count, out var count2, out var count3))
		{
			return $"selector=0x{value:X8}; coreOutOfRange";
		}
		return $"ccd={count}; core={count2}; margin={count3}";
	}
}
