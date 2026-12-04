using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DisplayNameModel
{
	private StableIdModelManager _stableIdModelManager;

	private List<DisplayNameModel7> _items = new List<DisplayNameModel7>();

	private List<KeyModel4> _list2 = new List<KeyModel4>();

	private List<string> _list3 = new List<string>();

	private List<string> _list4 = new List<string>();

	private bool _flag;

	public string DisplayName { get; set; } = string.Empty;


	public StableIdModelManager GetStableIdModelManager()
	{
		return _stableIdModelManager;
	}

	public void SetStableIdModelManager(StableIdModelManager stableIdModelManager)
	{
		_stableIdModelManager = stableIdModelManager;
	}

	public List<DisplayNameModel7> GetList()
	{
		return _items;
	}

	public void SetList(List<DisplayNameModel7> items)
	{
		_items = items;
	}

	public List<KeyModel4> GetList2()
	{
		return _list2;
	}

	public void SetListKeyModel4(List<KeyModel4> items)
	{
		_list2 = items;
	}

	public List<string> GetList3()
	{
		return _list3;
	}

	public void SetListString(List<string> items)
	{
		_list3 = items;
	}

	public List<string> GetList4()
	{
		return _list4;
	}

	public void SetList2(List<string> items)
	{
		_list4 = items;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}
}
