using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class NameModelEntry2
{
	private IReadOnlyList<NameModel9> _items = Array.Empty<NameModel9>();

	public IReadOnlyList<NameModel9> GetReadOnlyList()
	{
		return _items;
	}

	public void SetNameModel9(IReadOnlyList<NameModel9> items)
	{
		_items = items;
	}
}
