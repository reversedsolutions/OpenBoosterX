using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DictionaryEntry
{
	private readonly Dictionary<string, NameModel3> _dictionary = new Dictionary<string, NameModel3>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, DictionaryEntry> _dictionary2 = new Dictionary<string, DictionaryEntry>(StringComparer.OrdinalIgnoreCase);

	internal Dictionary<string, NameModel3> GetDictionary()
	{
		return _dictionary;
	}

	internal Dictionary<string, DictionaryEntry> GetDictionary2()
	{
		return _dictionary2;
	}
}
