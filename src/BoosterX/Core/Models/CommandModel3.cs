using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CommandModel3
{
	private IReadOnlyList<string> _items = Array.Empty<string>();

	private bool _flag;

	public ControlModelManager Command { get; set; }

	public NormalizedCoreIndexModel Core { get; set; }

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool Validate()
	{
		return true;
	}
}
