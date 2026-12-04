using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DictionaryManager6
{
	private readonly string _text;

	private string _text2;

	private string _text3;

	private readonly Dictionary<LocalMode, LocalModeEntry> _dictionary = new Dictionary<LocalMode, LocalModeEntry>();

	private readonly Dictionary<string, ExistsModel> _dictionary2 = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);

	internal DictionaryManager6(string value)
	{
		_text = value;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal void SetText(string value)
	{
		_text2 = value;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal void SetTextString(string value)
	{
		_text3 = value;
	}

	internal Dictionary<LocalMode, LocalModeEntry> GetDictionary()
	{
		return _dictionary;
	}

	internal Dictionary<string, ExistsModel> GetDictionary2()
	{
		return _dictionary2;
	}
}
