using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DictionaryEntry7
{
	private string _text;

	private readonly HashSet<string> _hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, string> _dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	internal string GetText()
	{
		return _text;
	}

	internal void SetText(string value)
	{
		_text = value;
	}

	internal HashSet<string> GetHashSet()
	{
		return _hashSet;
	}

	internal Dictionary<string, string> GetDictionary()
	{
		return _dictionary;
	}

	internal bool Validate()
	{
		if (string.IsNullOrEmpty(GetText()))
		{
			return GetDictionary().Count == 0;
		}
		return false;
	}
}
