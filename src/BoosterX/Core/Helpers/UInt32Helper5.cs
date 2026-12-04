using System;

namespace BoosterX.Core;

internal static class UInt32Helper5
{
	internal static bool TryGetValue(uint value, out uint count)
	{
		count = 0u;
		if (value >= 100 && value <= 1000 && (value - 100) % 100 == 0)
		{
			count = value;
			return true;
		}
		return false;
	}

	internal static bool TryGetValueUInt32(uint value, out float amount)
	{
		amount = BitConverter.ToSingle(BitConverter.GetBytes(value), 0);
		if (!float.IsNaN(amount) && !float.IsInfinity(amount) && amount > 0f)
		{
			return true;
		}
		amount = 0f;
		return false;
	}

	internal static bool IsValidUInt32(uint value, uint count, float amount2)
	{
		if (!TryGetValueUInt32(count, out var amount3))
		{
			return false;
		}
		return Math.Abs(amount3 * 100f - (float)value) <= amount2;
	}

	internal static string FormatText(uint value, uint count)
	{
		if (!TryGetValueUInt32(count, out var amount))
		{
			return $"desired={(float)value / 100f:0.##}x; wire={value}; readback=unavailable";
		}
		return $"desired={(float)value / 100f:0.##}x; wire={value}; readback={amount:0.####}x";
	}
}
