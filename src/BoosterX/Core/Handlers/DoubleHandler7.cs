using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class DoubleHandler7
{
	private IReadOnlyList<int> _items = Array.Empty<int>();

	private IReadOnlyList<int> _readOnlyList2 = Array.Empty<int>();

	private double _amount;

	private double _amount2;

	public IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	public void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}

	public IReadOnlyList<int> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetInt322(IReadOnlyList<int> items)
	{
		_readOnlyList2 = items;
	}

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	public double GetAmount2()
	{
		return _amount2;
	}

	public void SetAmountDouble(double value)
	{
		_amount2 = value;
	}

	internal bool IsValidReadOnlyDictionary(IReadOnlyDictionary<int, int> map)
	{
		if (map != null && GetReadOnlyList().Count != 0 && GetReadOnlyList2().Count != 0 && !GetReadOnlyList().Any((int value2) => !map.ContainsKey(value2)) && !GetReadOnlyList2().Any((int value3) => !map.ContainsKey(value3)))
		{
			if (GetReadOnlyList().Average((int value4) => map[value4]) <= GetAmount())
			{
				return GetReadOnlyList2().Average((int value5) => map[value5]) <= GetAmount2();
			}
			return false;
		}
		return false;
	}
}
