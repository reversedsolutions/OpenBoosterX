using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class BiosService9
{
	internal sealed class DisplayNameItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private string _text4 = string.Empty;

		private string _text5 = string.Empty;

		private string _text6 = string.Empty;

		public string DisplayName { get; set; } = string.Empty;


		public IReadOnlyList<string> AllowedValues { get; set; } = Array.Empty<string>();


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

		public string GetText5()
		{
			return _text5;
		}

		public void SetText4(string value)
		{
			_text5 = value;
		}

		public string GetText6()
		{
			return _text6;
		}

		public void SetText5(string value)
		{
			_text6 = value;
		}
	}

	internal sealed class IconItem
	{
		private readonly CategoryPathsModel2 _categoryPathsModel2;

		private readonly int _number;

		private readonly int _number2;

		public string Icon { get; }

		public IconItem(IconModel iconModel, int count)
		{
			_categoryPathsModel2 = iconModel?.When;
			_number = count;
			_number2 = (iconModel?.Priority).GetValueOrDefault();
			string text;
			if (iconModel != null)
			{
				string icon = iconModel.Icon;
				if (icon != null)
				{
					text = icon.Trim();
					if (text != null)
					{
						goto IL_0063;
					}
				}
			}
			text = string.Empty;
			goto IL_0063;
			IL_0063:
			Icon = text;
		}

		public int GetNumber()
		{
			return _number;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public bool IsValidDisplayNameItem(DisplayNameItem displayNameItem)
		{
			if (displayNameItem == null)
			{
				return false;
			}
			if (_categoryPathsModel2 == null)
			{
				return true;
			}
			if (_categoryPathsModel2.CategoryPaths != null && _categoryPathsModel2.CategoryPaths.Count > 0 && !BiosService9.Validate(displayNameItem.GetText2(), (IEnumerable<string>)_categoryPathsModel2.CategoryPaths, flag2: true) && !BiosService9.Validate(displayNameItem.GetText(), (IEnumerable<string>)_categoryPathsModel2.CategoryPaths, flag2: true))
			{
				return false;
			}
			if (_categoryPathsModel2.FormSetPatterns != null && _categoryPathsModel2.FormSetPatterns.Count > 0 && !BiosService9.Validate(displayNameItem.GetText3(), (IEnumerable<string>)_categoryPathsModel2.FormSetPatterns, flag2: false))
			{
				return false;
			}
			if (_categoryPathsModel2.FormPatterns != null && _categoryPathsModel2.FormPatterns.Count > 0 && !BiosService9.Validate(displayNameItem.GetText4(), (IEnumerable<string>)_categoryPathsModel2.FormPatterns, flag2: false))
			{
				return false;
			}
			if (_categoryPathsModel2.NamePatterns != null && _categoryPathsModel2.NamePatterns.Count > 0 && !BiosService9.Validate(displayNameItem.DisplayName, (IEnumerable<string>)_categoryPathsModel2.NamePatterns, flag2: false))
			{
				return false;
			}
			if (_categoryPathsModel2.TokenPatterns != null && _categoryPathsModel2.TokenPatterns.Count > 0 && !BiosService9.Validate(displayNameItem.GetText5(), (IEnumerable<string>)_categoryPathsModel2.TokenPatterns, flag2: false))
			{
				return false;
			}
			if (_categoryPathsModel2.StableIdPatterns != null && _categoryPathsModel2.StableIdPatterns.Count > 0 && !BiosService9.Validate(displayNameItem.GetText6(), (IEnumerable<string>)_categoryPathsModel2.StableIdPatterns, flag2: false))
			{
				return false;
			}
			if (_categoryPathsModel2.AllowedValuesAny != null && _categoryPathsModel2.AllowedValuesAny.Count > 0 && !displayNameItem.AllowedValues.Any(Validate))
			{
				return false;
			}
			return true;
		}

		private bool Validate(string value)
		{
			return BiosService9.Validate(value, (IEnumerable<string>)_categoryPathsModel2.AllowedValuesAny, flag2: false);
		}
	}

	private static readonly string[] _entries = new string[5] { " configuration", " settings", " options", " menu", " setup" };

	private static readonly Regex _regex = new Regex("[-_/\\\\()\\[\\]{}:;,]+", RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("\\s+", RegexOptions.Compiled);

	private static readonly Regex _regex3 = new Regex("/+", RegexOptions.Compiled);

	private readonly string _name;

	private readonly IReadOnlyList<IconItem> _list;

	public BiosService9(VersionModel11 versionModel11 = null)
	{
		VersionModel11 versionModel12 = versionModel11 ?? GetVersionModel11();
		_name = (string.IsNullOrWhiteSpace(versionModel12?.DefaultIcon) ? "Cog" : versionModel12.DefaultIcon.Trim());
		_list = ResolveIconItem(versionModel12?.Rules);
	}

	public void CleanupResources(IEnumerable<KeyModel18> items)
	{
		if (items == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyModel18 item in items)
		{
			if (item != null)
			{
				num++;
				bool flag;
				string icon = TryResolve(item, out flag);
				item.Icon = icon;
				if (flag)
				{
					num2++;
				}
			}
		}
		if (num > 0)
		{
			AppLogger.Info($"[BIOS] Setting icon assignment: total={num}, matched={num2}, defaulted={num - num2}.");
		}
	}

	public string FormatText(KeyModel18 keyModel18)
	{
		bool flag;
		return TryResolve(keyModel18, out flag);
	}

	private string TryResolve(KeyModel18 keyModel18, out bool flag)
	{
		flag = false;
		if (keyModel18 == null)
		{
			return _name;
		}
		DisplayNameItem displayNameItem = ResolveDisplayNameItem(keyModel18);
		foreach (IconItem item in _list)
		{
			if (item.IsValidDisplayNameItem(displayNameItem))
			{
				flag = true;
				return string.IsNullOrWhiteSpace(item.Icon) ? _name : item.Icon;
			}
		}
		return _name;
	}

	private static IReadOnlyList<IconItem> ResolveIconItem(IReadOnlyList<IconModel> items)
	{
		if (items != null && items.Count != 0)
		{
			return items.Select((IconModel iconModel3, int count3P1) => new IconItem(iconModel3, count3P1)).Where((IconItem iconItem4) => !string.IsNullOrWhiteSpace(iconItem4.Icon)).OrderByDescending((IconItem iconItem5) => iconItem5.GetNumber2())
				.ThenBy((IconItem iconItem6) => iconItem6.GetNumber())
				.ToList();
		}
		return Array.Empty<IconItem>();
	}

	private static DisplayNameItem ResolveDisplayNameItem(KeyModel18 keyModel18)
	{
		DisplayNameItem displayNameItem = new DisplayNameItem();
		displayNameItem.SetText(NormalizeText(keyModel18.CategoryPath));
		displayNameItem.SetTextString(NormalizeText(keyModel18.CategoryNodePath));
		displayNameItem.SetText2(NormalizeTextString(keyModel18.FormSetTitle));
		displayNameItem.SetText3(NormalizeTextString(keyModel18.FormTitle));
		displayNameItem.DisplayName = NormalizeTextString(string.IsNullOrWhiteSpace(keyModel18.UiDisplayName) ? keyModel18.DisplayName : keyModel18.UiDisplayName);
		displayNameItem.SetText4(NormalizeTextString(keyModel18.Token));
		displayNameItem.SetText5(NormalizeTextString(keyModel18.StableId));
		displayNameItem.AllowedValues = (keyModel18.AllowedValues ?? new List<string>()).Select(NormalizeTextString).Where((string value7) => !string.IsNullOrWhiteSpace(value7)).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
		return displayNameItem;
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string input = value.Trim().Replace('\\', '/').ToLowerInvariant();
		return _regex3.Replace(input, "/");
	}

	private static string NormalizeTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string input = value.Trim().ToLowerInvariant();
		input = _regex.Replace(input, " ");
		input = _regex2.Replace(input, " ").Trim();
		input = FormatTextString(input);
		if (!string.IsNullOrWhiteSpace(input))
		{
			return input;
		}
		return string.Empty;
	}

	private static string NormalizeText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string text = "zzwildcardzz";
		string input = value.Trim().Replace("*", text).ToLowerInvariant();
		input = _regex.Replace(input, " ");
		input = _regex2.Replace(input, " ").Trim();
		input = input.Replace(text, "*");
		if (!string.IsNullOrWhiteSpace(input))
		{
			return input;
		}
		return string.Empty;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		string text = value;
		bool flag = true;
		while (flag)
		{
			flag = false;
			string[] entries = _entries;
			foreach (string text2 in entries)
			{
				if (text.EndsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					text = text.Substring(0, text.Length - text2.Length).TrimEnd();
					flag = true;
					break;
				}
			}
		}
		return text;
	}

	private static bool Validate(string value, IEnumerable<string> items, bool flag2)
	{
		if (!string.IsNullOrWhiteSpace(value) && items != null)
		{
			foreach (string item in items)
			{
				if (MatchPattern(value, item, flag2))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private static bool MatchPattern(string value, string text, bool flag2)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		string text2 = (flag2 ? NormalizeText(value) : NormalizeTextString(value));
		string text3 = (flag2 ? NormalizeText(text) : NormalizeText2(text));
		if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3))
		{
			if (string.Equals(text3, "*", StringComparison.Ordinal))
			{
				return true;
			}
			if (text3.IndexOf('*') < 0)
			{
				return string.Equals(text2, text3, StringComparison.OrdinalIgnoreCase);
			}
			string pattern = "^" + Regex.Escape(text3).Replace("\\*", ".*") + "$";
			return Regex.IsMatch(text2, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		}
		return false;
	}

	private static VersionModel11 GetVersionModel11()
	{
		try
		{
			string value = CoreItem45.FormatText("BoosterX.Resources.Embedded.Bios.setting-icons.v1.json");
			if (!string.IsNullOrWhiteSpace(value))
			{
				VersionModel11 versionModel = JsonConvert.DeserializeObject<VersionModel11>(value);
				if (versionModel != null)
				{
					AppLogger.Info($"[BIOS] Loaded setting icon config: version={versionModel.Version}, rules={versionModel.Rules?.Count ?? 0}.");
					return versionModel;
				}
			}
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to load BIOS setting-icons.v1.json: " + ex.Message);
		}
		AppLogger.Warn("[BIOS] BIOS setting icon config is missing. Falling back to hard default icon map.");
		return new VersionModel11();
	}
}
