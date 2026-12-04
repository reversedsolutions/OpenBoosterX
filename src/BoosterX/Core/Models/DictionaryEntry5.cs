using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class DictionaryEntry5
{
	private string _text = string.Empty;

	private Dictionary<string, string> _dictionary = new Dictionary<string, string>();

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public Dictionary<string, string> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(Dictionary<string, string> map)
	{
		_dictionary = map;
	}
}
