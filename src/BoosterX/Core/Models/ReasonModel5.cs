using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ReasonModel5
{
	private bool _flag;

	private IReadOnlyList<string> _items = Array.Empty<string>();

	public State11 State { get; set; }

	public string Reason { get; set; }

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public int CalculateValue()
	{
		return 0;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}
}
