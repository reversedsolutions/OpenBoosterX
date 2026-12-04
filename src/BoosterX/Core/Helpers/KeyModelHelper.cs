using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace BoosterX.Core;

public static class KeyModelHelper
{
	private static readonly Regex _regex = new Regex("\\[(?=[0-9;]*[0-9;])[0-9;]*m", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("\\btarget\\b.*\\bmhz\\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex3 = new Regex("\\b\\d+\\s*mhz\\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static int CalculateValue(IEnumerable<KeyModel18> items)
	{
		if (items == null)
		{
			return 0;
		}
		List<KeyModel18> list = items.Where((KeyModel18 keyModel183) => keyModel183 != null).ToList();
		if (list.Count == 0)
		{
			return 0;
		}
		foreach (KeyModel18 item in list)
		{
			item.ContextSuffix = string.Empty;
			item.DuplicateGroupKey = FormatText3(item.DisplayName);
			item.UiDisplayName = FormatText2(item);
		}
		foreach (IGrouping<string, KeyModel18> item2 in list.GroupBy((KeyModel18 keyModel184) => keyModel184.DuplicateGroupKey, StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, KeyModel18> grouping5) => grouping5.Count() > 1))
		{
			List<KeyModel18> list2 = item2.OrderBy((KeyModel18 keyModel186) => keyModel186.OrderIndex).ToList();
			foreach (KeyModel18 item3 in list2)
			{
				item3.ContextSuffix = FormatText(item3);
				item3.UiDisplayName = FormatTextString(FormatText2(item3), item3.ContextSuffix);
			}
			foreach (IGrouping<string, KeyModel18> item4 in list2.GroupBy((KeyModel18 keyModel187) => keyModel187.UiDisplayName ?? string.Empty, StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, KeyModel18> grouping8) => grouping8.Count() > 1).ToList())
			{
				foreach (KeyModel18 item5 in item4)
				{
					string text = FormatTextKeyModel18(item5);
					if (!string.IsNullOrWhiteSpace(text))
					{
						item5.UiDisplayName = item5.UiDisplayName + " [" + text + "]";
					}
				}
			}
			CleanupResources(list2);
		}
		return list.Count((KeyModel18 keyModel189) => !string.Equals(keyModel189.UiDisplayName?.Trim(), keyModel189.DisplayName?.Trim(), StringComparison.Ordinal));
	}

	private static void CleanupResources(List<KeyModel18> items)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyModel18 item in items)
		{
			string text = FormatText4(item.UiDisplayName, item);
			if (!dictionary.TryGetValue(text, out var value))
			{
				dictionary[text] = 1;
				item.UiDisplayName = text;
			}
			else
			{
				value = (dictionary[text] = value + 1);
				item.UiDisplayName = $"{text} #{value}";
			}
		}
	}

	private static string FormatText(KeyModel18 keyModel18)
	{
		string text = FormatText2(keyModel18);
		string text2 = FormatText5(keyModel18.Subtitle);
		if (Matches(text2, text))
		{
			return text2;
		}
		string text3 = FormatText5(keyModel18.FormTitle);
		if (Matches(text3, text))
		{
			return text3;
		}
		string text4 = FormatText5(keyModel18.FormSetTitle);
		if (Matches(text4, text))
		{
			return text4;
		}
		return string.Empty;
	}

	private static string FormatTextString(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return value;
		}
		return value + " (" + text + ")";
	}

	private static string FormatTextKeyModel18(KeyModel18 keyModel18)
	{
		string text = FormatText5(keyModel18.Token);
		string text2 = FormatText5(keyModel18.OffsetRaw);
		string text3 = FormatText5(keyModel18.WidthRaw);
		if (string.IsNullOrWhiteSpace(text) && string.IsNullOrWhiteSpace(text2) && string.IsNullOrWhiteSpace(text3))
		{
			return string.Empty;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "?";
		}
		if (string.IsNullOrWhiteSpace(text2))
		{
			text2 = "?";
		}
		if (string.IsNullOrWhiteSpace(text3))
		{
			text3 = "?";
		}
		return text + "@" + text2 + "/" + text3;
	}

	private static string FormatText2(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return "Unnamed setting";
		}
		string text = FormatText5(keyModel18.DisplayName);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		string text2 = FormatText5(keyModel18.StableId);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		string text3 = FormatText5(keyModel18.Token);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			return text3;
		}
		return "Unnamed setting";
	}

	private static string FormatText3(string value)
	{
		string text = FormatText5(value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text.ToUpperInvariant();
		}
		return "__EMPTY_DISPLAY_NAME__";
	}

	private static string FormatText4(string value, KeyModel18 keyModel18)
	{
		string text = FormatText5(value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		return FormatText2(keyModel18);
	}

	private static string FormatText5(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim();
		}
		return string.Empty;
	}

	private static bool Matches(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return !MatchPattern(value);
	}

	private static bool MatchPattern(string value)
	{
		string text = FormatText5(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return true;
		}
		if (text.Length > 80)
		{
			return true;
		}
		if (_regex.IsMatch(text))
		{
			return true;
		}
		if (!_regex2.IsMatch(text) && !_regex3.IsMatch(text))
		{
			return text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length > 10;
		}
		return true;
	}
}
