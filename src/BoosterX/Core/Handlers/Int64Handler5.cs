using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class Int64Handler5
{
	private int _number;

	private long _number2;

	private IReadOnlyList<int> _items = Array.Empty<int>();

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public long GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt64(long value)
	{
		_number2 = value;
	}

	public IReadOnlyList<int> GetReadOnlyList()
	{
		return _items;
	}

	public void SetInt32(IReadOnlyList<int> items)
	{
		_items = items;
	}
}
