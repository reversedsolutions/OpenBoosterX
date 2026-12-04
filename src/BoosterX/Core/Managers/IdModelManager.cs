using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class IdModelManager
{
	private IReadOnlyList<IdModel3> _items = Array.Empty<IdModel3>();

	private IReadOnlyList<NumberModel2> _readOnlyList2 = Array.Empty<NumberModel2>();

	private int _number;

	private int _number2;

	private int _number3;

	private string _text;

	private string _text2;

	private string _text3;

	public IReadOnlyList<IdModel3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetIdModel3(IReadOnlyList<IdModel3> items)
	{
		_items = items;
	}

	public IReadOnlyList<NumberModel2> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetNumberModel2(IReadOnlyList<NumberModel2> items)
	{
		_readOnlyList2 = items;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}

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
}
