using System;

namespace BoosterX.Core;

internal static class UInt32Helper6
{
	internal static uint CalculateValue()
	{
		uint num = 618627810u;
		for (uint num2 = 0u; num2 < 4096; num2++)
		{
			num ^= num2 * 37 + 11;
			num *= 16777619;
			num = (num << 5) | (num >> 27);
		}
		return num;
	}

	internal static uint CalculateValue2()
	{
		uint num = 608135816u;
		uint num2 = 2242054355u;
		for (uint num3 = 0u; num3 < 3072; num3++)
		{
			num += num2 ^ (uint)((int)num3 * -1640531527);
			num = (num << 7) | (num >> 25);
			num2 = (uint)((int)(num2 ^ num) * -2048144789 + -1028477387);
			num2 = (num2 >> 11) | (num2 << 21);
		}
		return num ^ num2;
	}

	internal static bool Validate(bool enabled, uint count)
	{
		return count == (uint)(enabled ? (-892017977) : 2035062881);
	}

	internal static int[] ResolveInt32(int value, int count)
	{
		if (count <= 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		uint num = (uint)value;
		int[] array = new int[count];
		for (int i = 0; i < array.Length; i++)
		{
			num = num * 1664525 + 1013904223;
			array[i] = (int)(25 + num % 66);
		}
		return array;
	}
}
