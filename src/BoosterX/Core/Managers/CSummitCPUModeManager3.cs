using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class CSummitCPUModeManager3
{
	private IReadOnlyList<CSummitCPUMode> _items = Array.Empty<CSummitCPUMode>();

	private IReadOnlyList<string> _readOnlyList2 = Array.Empty<string>();

	private IReadOnlyList<string> _readOnlyList3 = Array.Empty<string>();

	public IReadOnlyList<CSummitCPUMode> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCSummitCPUMode(IReadOnlyList<CSummitCPUMode> items)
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

	public IReadOnlyList<string> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetString2(IReadOnlyList<string> items)
	{
		_readOnlyList3 = items;
	}

	internal bool ContainsItem(CSummitCPUMode cSummitCPUMode)
	{
		return GetReadOnlyList().Contains(cSummitCPUMode);
	}
}
