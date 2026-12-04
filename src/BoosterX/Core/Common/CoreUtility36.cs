using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

internal static class CoreUtility36
{
	private static readonly Dictionary<string, string[]> _cache = new Dictionary<string, string[]>(StringComparer.Ordinal) { ["grand theft auto v enhanced"] = new string[1] { "grand theft auto v" } };

	public static string IsAlphanumeric(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		bool flag = false;
		string text = value.Trim();
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
				flag = false;
			}
			else if (!flag)
			{
				stringBuilder.Append(' ');
				flag = true;
			}
		}
		return stringBuilder.ToString().Trim();
	}

	public static IReadOnlyList<string> ResolveString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return Array.Empty<string>();
		}
		if (!_cache.TryGetValue(value, out var value2))
		{
			return Array.Empty<string>();
		}
		return value2;
	}

	public static string[] ResolveString2(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Where((string value3) => value3.Length >= 3).ToArray();
		}
		return Array.Empty<string>();
	}
}
