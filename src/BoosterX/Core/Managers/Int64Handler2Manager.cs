using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class Int64Handler2Manager
{
	private readonly Int64Handler2 _int64Handler2;

	private readonly List<DictionaryManager6> _list = new List<DictionaryManager6>();

	private readonly Dictionary<LocalMode, LocalModeEntry> _dictionary = new Dictionary<LocalMode, LocalModeEntry>();

	private readonly Dictionary<string, ExistsModel> _dictionary2 = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);

	private string _text;

	internal Int64Handler2Manager(Int64Handler2 int64Handler2)
	{
		_int64Handler2 = int64Handler2;
	}

	internal Int64Handler2 GetInt64Handler2()
	{
		return _int64Handler2;
	}

	internal List<DictionaryManager6> GetList()
	{
		return _list;
	}

	internal Dictionary<LocalMode, LocalModeEntry> GetDictionary()
	{
		return _dictionary;
	}

	internal Dictionary<string, ExistsModel> GetDictionary2()
	{
		return _dictionary2;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}
}
