using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CoreController36
{
	private static readonly CoreController36 _coreController36 = new CoreController36();

	private IReadOnlyList<string> _items = Array.Empty<string>();

	internal static CoreController36 GetInstance()
	{
		return _coreController36;
	}

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public bool Validate()
	{
		return GetReadOnlyList().Count > 0;
	}

	public string GetText()
	{
		if (GetReadOnlyList().Count <= 0)
		{
			return null;
		}
		return GetReadOnlyList()[0];
	}
}
