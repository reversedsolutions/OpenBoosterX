using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class CountModelManager2
{
	private string _text;

	private string _text2;

	private string _text3;

	private CountModel _countModel;

	private IReadOnlyList<IdModel6> _items = Array.Empty<IdModel6>();

	private IReadOnlyList<IdModel7> _readOnlyList2 = Array.Empty<IdModel7>();

	private string _text4;

	private string _text5;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public CountModel GetCountModel()
	{
		return _countModel;
	}

	public void SetCountModel(CountModel countModel)
	{
		_countModel = countModel;
	}

	public IReadOnlyList<IdModel6> GetReadOnlyList()
	{
		return _items;
	}

	public void SetIdModel6(IReadOnlyList<IdModel6> items)
	{
		_items = items;
	}

	public IReadOnlyList<IdModel7> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetIdModel7(IReadOnlyList<IdModel7> items)
	{
		_readOnlyList2 = items;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}
}
