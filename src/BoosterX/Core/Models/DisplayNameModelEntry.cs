using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DisplayNameModelEntry
{
	private List<DisplayNameModel3> _items = new List<DisplayNameModel3>();

	private List<DisplayNameModel3> _list2 = new List<DisplayNameModel3>();

	public List<DisplayNameModel3> GetList()
	{
		return _items;
	}

	public void SetDisplayNameModel3(List<DisplayNameModel3> items)
	{
		_items = items;
	}

	public List<DisplayNameModel3> GetList2()
	{
		return _list2;
	}

	public void SetDisplayNameModel32(List<DisplayNameModel3> items)
	{
		_list2 = items;
	}
}
