using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal static class ControllerDtoHelper
{
	internal static bool IsValidControllerDto(ControllerDto controllerDto, uint? count, uint? count2, uint? count3, IEnumerable<uint?> items, bool flag5)
	{
		if (IsValidUInt32(count) && IsValidUInt32(count2))
		{
			int value7 = CalculateValue(count.Value, 0, 6);
			int num = CalculateValue(count.Value, 16, 6);
			int num2 = CalculateValue(count2.Value, 16, 6);
			int num3 = CalculateValue(count.Value, 8, 7);
			if (!Validate(value7, num, num2, num3))
			{
				return false;
			}
			controllerDto.Cl = value7;
			controllerDto.TrcdRd = num;
			controllerDto.TrcdWr = CreateInt32(CalculateValue(count.Value, 24, 6));
			controllerDto.Trp = num2;
			controllerDto.Tras = num3;
			controllerDto.Trc = CreateInt32(CalculateValue(count2.Value, 0, 8));
			if (count3.HasValue && count3.Value != uint.MaxValue)
			{
				controllerDto.CommandRate = 1 + CalculateValue(count3.Value, flag5 ? 17 : 10, 1);
				controllerDto.GearDown = CalculateValue(count3.Value, flag5 ? 18 : 11, 1) != 0;
				double num4 = (flag5 ? ((double)CalculateValue(count3.Value, 0, 16) / 100.0) : ((double)CalculateValue(count3.Value, 0, 7) / 3.0));
				controllerDto.MemoryClockRatio = ((!(num4 >= 4.0) || num4 > 80.0) ? null : new double?(num4));
			}
			uint count4 = (flag5 ? 12583224u : 554041656u);
			int[] array = items.Where((uint? value5) => IsValidUInt32(value5) && value5 != count4).Select((uint? value6) => CalculateValue(value6.Value, 0, flag5 ? 16 : 11)).Where((int value3) => value3 >= 16 && value3 <= 8191)
				.Distinct()
				.ToArray();
			controllerDto.Trfc = ((array.Length == 1) ? new int?(array[0]) : null);
			return true;
		}
		return false;
	}

	internal static bool IsValidControllerDto2(ControllerDto controllerDto, ulong? count, ulong? count2, uint? count3, ulong? count4)
	{
		if (IsValidUInt64(count) && IsValidUInt64(count2))
		{
			int value = CalculateValue(count2.Value, 16, 7);
			int num = CalculateValue(count.Value, 51, 8);
			int num2 = CalculateValue(count.Value, 0, 8);
			int num3 = CalculateValue(count.Value, 42, 9);
			if (!Validate(value, num, num2, num3))
			{
				return false;
			}
			controllerDto.Cl = value;
			controllerDto.TrcdRd = num;
			controllerDto.Trp = num2;
			controllerDto.Tras = num3;
			controllerDto.Trfc = (IsValidUInt32(count3) ? CreateInt32(CalculateValue(count3.Value, 18, 13)) : null);
			if (count4.HasValue && count4.Value != ulong.MaxValue)
			{
				int num4 = CalculateValue(count4.Value, 3, 2);
				controllerDto.CommandRate = ((num4 <= 2) ? new int?(num4 + 1) : null);
			}
			return true;
		}
		return false;
	}

	private static bool Validate(int value, int count, int count2, int count3)
	{
		if (value >= 4 && value <= 128 && count >= 4 && count <= 128 && count2 >= 4 && count2 <= 128 && count3 >= 8)
		{
			return count3 <= 512;
		}
		return false;
	}

	private static bool IsValidUInt32(uint? value)
	{
		if (value.HasValue)
		{
			uint? num = value;
			if (!((num.GetValueOrDefault() == 0) & num.HasValue))
			{
				return value.GetValueOrDefault() != uint.MaxValue;
			}
		}
		return false;
	}

	private static bool IsValidUInt64(ulong? value)
	{
		if (value.HasValue && value != 0L)
		{
			return value.GetValueOrDefault() != ulong.MaxValue;
		}
		return false;
	}

	private static int? CreateInt32(int value)
	{
		if (value <= 0)
		{
			return null;
		}
		return value;
	}

	private static int CalculateValue(ulong value, int count, int count2)
	{
		return (int)((long)(value >> count) & ((1L << count2) - 1L));
	}
}
