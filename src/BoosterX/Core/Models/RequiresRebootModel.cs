using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class RequiresRebootModel
{
	private IReadOnlyList<RequiresRebootModel2> _items;

	public bool RequiresReboot { get; set; }

	public string Summary { get; set; }

	public IReadOnlyList<RequiresRebootModel2> GetReadOnlyList()
	{
		return _items;
	}

	public void SetReadOnlyList(IReadOnlyList<RequiresRebootModel2> items)
	{
		_items = items;
	}
}
