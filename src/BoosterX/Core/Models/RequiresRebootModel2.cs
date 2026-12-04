using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class RequiresRebootModel2
{
	private string _text;

	private string _text2;

	private MsiXMode _msiXMode;

	private MsiXMode _msiXMode2;

	private string _text3;

	private string _text4;

	private int _number;

	private int _number2;

	private IReadOnlyList<string> _items;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary;

	public bool RequiresReboot { get; set; }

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

	public MsiXMode GetMsiXMode()
	{
		return _msiXMode;
	}

	public void SetMsiXMode(MsiXMode msiXMode)
	{
		_msiXMode = msiXMode;
	}

	public MsiXMode GetMsiXMode2()
	{
		return _msiXMode2;
	}

	public void SetMsiXMode2(MsiXMode msiXMode)
	{
		_msiXMode2 = msiXMode;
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

	public IReadOnlyList<string> GetReadOnlyList()
	{
		return _items;
	}

	public void SetReadOnlyList(IReadOnlyList<string> items)
	{
		_items = items;
	}

	public IReadOnlyDictionary<string, string> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	public void SetReadOnlyDictionary(IReadOnlyDictionary<string, string> map)
	{
		_readOnlyDictionary = map;
	}
}
