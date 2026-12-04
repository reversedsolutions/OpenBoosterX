using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DictionaryManager2
{
	private Dictionary<string, string> _dictionary;

	private string _text;

	private string _text2;

	private int _number;

	private long _number2;

	private Dictionary<string, long> _dictionary2;

	private string _text3;

	private string _text4;

	public Dictionary<string, string> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(Dictionary<string, string> map)
	{
		_dictionary = map;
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

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public long GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt64(long value)
	{
		_number2 = value;
	}

	public Dictionary<string, long> GetDictionary2()
	{
		return _dictionary2;
	}

	public void SetDictionary2(Dictionary<string, long> map)
	{
		_dictionary2 = map;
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
}
