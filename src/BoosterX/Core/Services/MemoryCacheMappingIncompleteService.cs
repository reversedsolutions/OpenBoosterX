using System;
using System.Linq;

namespace BoosterX.Core;

internal sealed class MemoryCacheMappingIncompleteService
{
	private string _text;

	private int _number;

	private int _number2;

	private int _number3;

	private long _number4;

	private long _number5;

	private long _number6;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

	public long GetNumber4()
	{
		return _number4;
	}

	public void SetNumberInt64(long value)
	{
		_number4 = value;
	}

	public long GetNumber5()
	{
		return _number5;
	}

	public void SetNumber3(long value)
	{
		_number5 = value;
	}

	public long GetNumber6()
	{
		return _number6;
	}

	public void SetNumber4(long value)
	{
		_number6 = value;
	}

	internal static MemoryCacheMappingIncompleteService Create(NormalizedCoreIndexModelManager input, long? count)
	{
		int? num = input?.GetReadOnlyList().Count;
		if (num.HasValue && num.GetValueOrDefault() > 0 && input.GetText() == null && input.GetReadOnlyList2().Count != 0)
		{
			if (count.HasValue && count.GetValueOrDefault() > 0L)
			{
				int[] values = input.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore7) => normalizedCore7.LogicalProcessors.FirstOrDefault()?.FlattenedIndex ?? (-1)).ToArray();
				Int64Handler5[][] source = values.Select((int value22) => input.GetReadOnlyList2().Where((Int64Handler5 int64Handler52) => int64Handler52.GetReadOnlyList().Contains(value22)).ToArray()).ToArray();
				if (!values.Any((int value8) => value8 < 0) && values.Distinct().Count() == values.Length && !source.Any((Int64Handler5[] int64Handler5A9) => !int64Handler5A9.Any((Int64Handler5 int64Handler510) => int64Handler510.GetNumber() == 1) || !int64Handler5A9.Any((Int64Handler5 int64Handler511) => int64Handler511.GetNumber() >= 2) || int64Handler5A9.Any((Int64Handler5 int64Handler512) => int64Handler512.GetNumber2() <= 0L)))
				{
					long num2 = Math.Max(4L, Math.Min(256L, source.Min((Int64Handler5[] int64Handler5A13) => int64Handler5A13.Where((Int64Handler5 int64Handler514) => int64Handler514.GetNumber() == 1).Min((Int64Handler5 int64Handler515) => int64Handler515.GetNumber2())) / 2048L));
					long num3 = Math.Max(num2 + 4L, source.Min((Int64Handler5[] int64Handler5A16) => int64Handler5A16.Where((Int64Handler5 int64Handler517) => int64Handler517.GetNumber() >= 2).Min((Int64Handler5 int64Handler518) => int64Handler518.GetNumber2())) / 2048L);
					Int64Handler5[] source2 = source.Select((Int64Handler5[] int64Handler5A19) => int64Handler5A19.OrderByDescending((Int64Handler5 int64Handler520) => int64Handler520.GetNumber()).First()).Distinct().ToArray();
					long num4 = Math.Max(num3 * 2L, source2.Max(delegate(Int64Handler5 int64Handler523)
					{
						long num7 = values.Count((int value4) => int64Handler523.GetReadOnlyList().Contains(value4));
						return checked(2L * unchecked(checked(int64Handler523.GetNumber2() + 1023L) / 1024L) + num7 - 1L) / num7;
					}));
					long num5 = checked(2L * num4 * values.Length);
					long num6 = Math.Min(524288L, Math.Min(count.Value / 8L, Math.Max(0L, count.Value - 1048576L)));
					MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService = new MemoryCacheMappingIncompleteService();
					memoryCacheMappingIncompleteService.SetText((num4 > 65536L || num5 > num6) ? "MemoryBeyondCacheBudgetInsufficient" : null);
					memoryCacheMappingIncompleteService.SetNumber((int)Math.Min(2147483647L, num2));
					memoryCacheMappingIncompleteService.SetNumberInt32((int)Math.Min(2147483647L, num3));
					memoryCacheMappingIncompleteService.SetNumber2((int)Math.Min(2147483647L, num4));
					memoryCacheMappingIncompleteService.SetNumberInt64(num5);
					memoryCacheMappingIncompleteService.SetNumber3(count.Value);
					memoryCacheMappingIncompleteService.SetNumber4(num6);
					return memoryCacheMappingIncompleteService;
				}
				MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService2 = new MemoryCacheMappingIncompleteService();
				memoryCacheMappingIncompleteService2.SetText("MemoryCacheMappingIncomplete");
				return memoryCacheMappingIncompleteService2;
			}
			MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService3 = new MemoryCacheMappingIncompleteService();
			memoryCacheMappingIncompleteService3.SetText("AvailableMemoryUnavailable");
			return memoryCacheMappingIncompleteService3;
		}
		MemoryCacheMappingIncompleteService memoryCacheMappingIncompleteService4 = new MemoryCacheMappingIncompleteService();
		memoryCacheMappingIncompleteService4.SetText("MemoryCacheTopologyUnavailable");
		return memoryCacheMappingIncompleteService4;
	}
}
