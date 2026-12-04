using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DoubleHandler
{
	private readonly IReadOnlyList<DateTimeManager6> _items;

	private readonly IReadOnlyList<double> _readOnlyList2;

	private readonly double _amount;

	private readonly int _number;

	internal DoubleHandler(IReadOnlyList<DateTimeManager6> items, IReadOnlyList<double> items2, double amount2, int count3)
	{
		_items = items;
		_readOnlyList2 = items2;
		_amount = amount2;
		_number = count3;
	}

	internal IReadOnlyList<DateTimeManager6> GetReadOnlyList()
	{
		return _items;
	}

	internal IReadOnlyList<double> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	internal double GetAmount()
	{
		return _amount;
	}

	internal int GetNumber()
	{
		return _number;
	}
}
