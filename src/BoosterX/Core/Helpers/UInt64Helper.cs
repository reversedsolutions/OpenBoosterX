using System;
using System.Globalization;

namespace BoosterX.Core;

internal static class UInt64Helper
{
	public static ulong CalculateValue(ulong value, ulong count, bool flag2)
	{
		if (!flag2)
		{
			return value & ~count;
		}
		return value | count;
	}

	public static bool IsValidUInt64(ulong value, ulong count)
	{
		return (value & count) == count;
	}

	public static string FormatText(ulong value)
	{
		return $"0x{value:X}";
	}

	public static bool TryGetValue(string value, out ulong count)
	{
		count = 0uL;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		value = value.Trim();
		if (value.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			return ulong.TryParse(value.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count);
		}
		if (ulong.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out count))
		{
			return true;
		}
		return ulong.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count);
	}

	public static ulong CalculateValue2(object value)
	{
		if (value == null)
		{
			return 0uL;
		}
		if (value is int num)
		{
			return (ulong)num;
		}
		if (value is uint num2)
		{
			return num2;
		}
		if (value is long result)
		{
			return (ulong)result;
		}
		if (value is ulong result2)
		{
			return result2;
		}
		if (!(value is byte[] bytes))
		{
			if (value is string value2 && TryGetValue(value2, out var count))
			{
				return count;
			}
			return 0uL;
		}
		return CalculateValueByte(bytes);
	}

	private static ulong CalculateValueByte(byte[] bytes)
	{
		if (bytes.Length >= 8)
		{
			return BitConverter.ToUInt64(bytes, 0);
		}
		ulong num = 0uL;
		int num2 = 0;
		foreach (byte b in bytes)
		{
			num |= (ulong)b << num2;
			num2 += 8;
		}
		return num;
	}

	public static byte[] ResolveByte(ulong value)
	{
		return BitConverter.GetBytes(value);
	}
}
