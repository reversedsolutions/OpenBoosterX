using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ByteManager3Manager
{
	private IReadOnlyList<ByteManager3> _items = Array.Empty<ByteManager3>();

	private IReadOnlyList<string> _readOnlyList2 = Array.Empty<string>();

	private int _number;

	public IReadOnlyList<ByteManager3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetByteManager3(IReadOnlyList<ByteManager3> items)
	{
		_items = items;
	}

	public IReadOnlyList<string> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_readOnlyList2 = items;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}
}
