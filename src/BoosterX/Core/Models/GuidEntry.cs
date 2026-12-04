using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class GuidEntry
{
	private Guid _guid = Guid.NewGuid();

	private IReadOnlyList<ValueModel5> _items = Array.Empty<ValueModel5>();

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public IReadOnlyList<ValueModel5> GetReadOnlyList()
	{
		return _items;
	}

	public void SetValueModel5(IReadOnlyList<ValueModel5> items)
	{
		_items = items;
	}

	public bool Validate()
	{
		if (GetReadOnlyList().Count > 0)
		{
			return GetReadOnlyList().All((ValueModel5 valueModel53) => valueModel53.GetFlag2());
		}
		return false;
	}
}
