using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class IsEnabledModel2
{
	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private List<KeyModel3> _items;

	public string Name { get; set; }

	public bool IsEnabled { get; set; }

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

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public List<KeyModel3> GetList()
	{
		return _items;
	}

	public void SetList(List<KeyModel3> items)
	{
		_items = items;
	}
}
