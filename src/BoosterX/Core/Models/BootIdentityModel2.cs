using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BootIdentityModel2
{
	public string BootIdentity { get; set; }

	public string CpuKey { get; set; }

	public bool PendingTransaction { get; set; }

	public Dictionary<string, int> Values { get; set; } = new Dictionary<string, int>();


	public BoosterX.UI.UnavailableMode Source { get; set; }

	public string Reason { get; set; }

	internal bool Validate()
	{
		return Source != BoosterX.UI.UnavailableMode.Unavailable;
	}

	internal string GetText()
	{
		return FormatText(Values);
	}

	internal static string FormatText(IReadOnlyDictionary<string, int> map)
	{
		return string.Join(";", (map ?? new Dictionary<string, int>()).OrderBy((KeyValuePair<string, int> keyValuePair3) => keyValuePair3.Key, StringComparer.Ordinal).Select((KeyValuePair<string, int> keyValuePair4) => $"{keyValuePair4.Key}={keyValuePair4.Value}"));
	}

	internal static string FormatTextInt32(int? value, int? count)
	{
		if (value.HasValue && count.HasValue)
		{
			return $"{value.Value}:{count.Value}";
		}
		return null;
	}

	internal IEnumerable<string> ResolveString(IReadOnlyDictionary<string, int> map)
	{
		Dictionary<string, int> cache = ((map == null) ? new Dictionary<string, int>() : map.ToDictionary((KeyValuePair<string, int> keyValuePair5) => keyValuePair5.Key, (KeyValuePair<string, int> keyValuePair6) => keyValuePair6.Value));
		return Values.Keys.Where((string value8) => !cache.ContainsKey(value8));
	}

	internal bool ValidateString(string value, int count)
	{
		if (value != null && Values.TryGetValue(value, out var value2))
		{
			return value2 == count;
		}
		return false;
	}
}
