using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class BiosService3
{
	internal sealed class SubEntry
	{
		private readonly string _name;

		private readonly Regex _regex;

		public SubEntry(string value)
		{
			_name = value ?? string.Empty;
			if (_name.IndexOf('*') >= 0)
			{
				_regex = new Regex("^" + Regex.Escape(_name).Replace("\\*", ".*") + "$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
			}
		}

		public bool MatchPattern(string value)
		{
			if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(_name))
			{
				if (_regex == null)
				{
					return string.Equals(value, _name, StringComparison.OrdinalIgnoreCase);
				}
				return _regex.IsMatch(value);
			}
			return false;
		}
	}

	internal sealed class IsEnabledItem
	{
		public static readonly IsEnabledItem IsEnabledItem2 = new IsEnabledItem(enabled: false, new HashSet<string>(StringComparer.OrdinalIgnoreCase), new List<SubEntry>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase), new List<SubEntry>());

		private readonly HashSet<string> _hashSet;

		private readonly List<SubEntry> _list;

		private readonly HashSet<string> _hashSet2;

		private readonly List<SubEntry> _list2;

		public bool IsEnabled { get; }

		public IsEnabledItem(bool enabled, HashSet<string> set, List<SubEntry> items, HashSet<string> set2, List<SubEntry> items2)
		{
			IsEnabled = enabled;
			_hashSet = set ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			_list = items ?? new List<SubEntry>();
			_hashSet2 = set2 ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			_list2 = items2 ?? new List<SubEntry>();
		}

		public HashSet<string> GetHashSet()
		{
			return _hashSet;
		}

		public List<SubEntry> GetList()
		{
			return _list;
		}

		public HashSet<string> GetHashSet2()
		{
			return _hashSet2;
		}

		public List<SubEntry> GetList2()
		{
			return _list2;
		}
	}

	private static readonly Regex _regex = new Regex("[-_/\\\\()\\[\\]{}:;,]+", RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("\\s+", RegexOptions.Compiled);

	private readonly Dictionary<string, bool> _cache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private readonly object _syncRoot = new object();

	private readonly IsEnabledItem _isEnabledItem;

	public BiosService3()
	{
		_isEnabledItem = GetIsEnabledItem();
	}

	public bool IsValidKeyModel18(KeyModel18 keyModel18)
	{
		if (keyModel18 == null)
		{
			return false;
		}
		if (!_isEnabledItem.IsEnabled)
		{
			return true;
		}
		string key = FormatText(keyModel18);
		lock (_syncRoot)
		{
			if (_cache.TryGetValue(key, out var value))
			{
				return value;
			}
		}
		bool flag = ContainsItem(keyModel18);
		lock (_syncRoot)
		{
			if (_cache.Count >= 20000)
			{
				_cache.Clear();
			}
			_cache[key] = flag;
			return flag;
		}
	}

	private bool ContainsItem(KeyModel18 keyModel18)
	{
		if (!_isEnabledItem.GetHashSet2().Contains(FormatTextString(keyModel18.CategoryNodePath)) && !_isEnabledItem.GetHashSet2().Contains(FormatTextString(keyModel18.MatchedCategoryNodePath)))
		{
			List<string> source = ResolveString(keyModel18);
			if (source.Any(ValidateString))
			{
				return false;
			}
			return source.Any(ContainsItemString);
		}
		return false;
	}

	private static string FormatText(KeyModel18 keyModel18)
	{
		return string.Join("|", FormatTextString(keyModel18.CategoryNodePath), FormatTextString(keyModel18.MatchedCategoryNodePath), NormalizeText(keyModel18.UiDisplayName), NormalizeText(keyModel18.DisplayName));
	}

	private static List<string> ResolveString(KeyModel18 keyModel18)
	{
		return new string[2] { keyModel18.UiDisplayName, keyModel18.DisplayName }.Select(NormalizeText).Where((string value5) => !string.IsNullOrWhiteSpace(value5)).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	private static IsEnabledItem GetIsEnabledItem()
	{
		try
		{
			string value = CoreItem45.FormatText("BoosterX.Resources.Embedded.Bios.bios-mode-whitelist.v1.json");
			if (string.IsNullOrWhiteSpace(value))
			{
				AppLogger.Warn("[BIOS] BIOS display mode policy is missing. Basic mode will show all settings.");
				return IsEnabledItem.IsEnabledItem2;
			}
			VersionModel7 versionModel = JsonConvert.DeserializeObject<VersionModel7>(value);
			if (versionModel == null)
			{
				AppLogger.Warn("[BIOS] BIOS display mode policy is empty. Basic mode will show all settings.");
				return IsEnabledItem.IsEnabledItem2;
			}
			IsEnabledItem isEnabledItem = ResolveIsEnabledItem(versionModel);
			AppLogger.Info($"[BIOS] Loaded display mode policy: version={versionModel.Version}, allowedNames={isEnabledItem.GetHashSet().Count}, allowedPatterns={isEnabledItem.GetList().Count}, hiddenCategories={isEnabledItem.GetHashSet2().Count}, hiddenPatterns={isEnabledItem.GetList2().Count}.");
			return isEnabledItem;
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to load BIOS display mode policy: " + ex.Message);
			return IsEnabledItem.IsEnabledItem2;
		}
	}

	private static IsEnabledItem ResolveIsEnabledItem(VersionModel7 versionModel7)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<SubEntry> list = new List<SubEntry>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<SubEntry> list2 = new List<SubEntry>();
		AddEntry(hashSet, versionModel7.GlobalAllow?.ExactNormalizedNames);
		AddEntryCollection(list, versionModel7.GlobalAllow?.NamePatterns);
		IEnumerable<TitleModel4> groups = versionModel7.Groups;
		foreach (TitleModel4 item in groups ?? Enumerable.Empty<TitleModel4>())
		{
			IEnumerable<AliasesModel2> canonicalSettings = item.CanonicalSettings;
			foreach (AliasesModel2 item2 in canonicalSettings ?? Enumerable.Empty<AliasesModel2>())
			{
				AddEntry(hashSet, new string[1] { item2.Name });
				AddEntry(hashSet, item2.Aliases);
				AddEntryCollection(list, item2.Patterns);
			}
		}
		IEnumerable<string> enumerable = versionModel7.AlwaysHide?.CategoryPaths;
		foreach (string item3 in enumerable ?? Enumerable.Empty<string>())
		{
			string text = FormatTextString(item3);
			if (!string.IsNullOrWhiteSpace(text))
			{
				hashSet2.Add(text);
			}
		}
		AddEntryCollection(list2, versionModel7.AlwaysHide?.NamePatterns);
		if (hashSet.Count == 0 && list.Count == 0)
		{
			AppLogger.Warn("[BIOS] BIOS display mode policy contains no allow rules. Basic mode will show all settings.");
			return IsEnabledItem.IsEnabledItem2;
		}
		return new IsEnabledItem(enabled: true, hashSet, list, hashSet2, list2);
	}

	private static void AddEntry(ISet<string> set, IEnumerable<string> items)
	{
		if (items == null)
		{
			return;
		}
		foreach (string item in items)
		{
			string text = NormalizeText(item);
			if (!string.IsNullOrWhiteSpace(text))
			{
				set.Add(text);
			}
		}
	}

	private static void AddEntryCollection(ICollection<SubEntry> items, IEnumerable<string> items2)
	{
		if (items2 == null)
		{
			return;
		}
		foreach (string item in items2)
		{
			string value = NormalizeText(item);
			if (!string.IsNullOrWhiteSpace(value))
			{
				items.Add(new SubEntry(value));
			}
		}
	}

	private static bool Validate(string value, IEnumerable<SubEntry> items)
	{
		if (!string.IsNullOrWhiteSpace(value) && items != null)
		{
			return items.Any((SubEntry subEntry2) => subEntry2.MatchPattern(value));
		}
		return false;
	}

	private static string FormatTextString(string value)
	{
		return (value ?? string.Empty).Trim().Replace('\\', '/');
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string input = value.Trim().ToLowerInvariant();
		input = _regex.Replace(input, " ");
		return _regex2.Replace(input, " ").Trim();
	}

	private bool ValidateString(string value)
	{
		return Validate(value, _isEnabledItem.GetList2());
	}

	private bool ContainsItemString(string value)
	{
		if (!_isEnabledItem.GetHashSet().Contains(value))
		{
			return Validate(value, _isEnabledItem.GetList());
		}
		return true;
	}
}
