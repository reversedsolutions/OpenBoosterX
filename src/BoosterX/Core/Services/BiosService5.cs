using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public sealed class BiosService5 : IBios3
{
	internal sealed class LabelItem
	{
		public string Label { get; set; } = string.Empty;

		public string RawValue { get; set; } = string.Empty;

	}

	internal sealed class StartLineIndexItem
	{
		public int StartLineIndex { get; set; }

		public int StartLine { get; set; }

		public int EndLineIndex { get; set; }

		public int EndLine { get; set; }

		public string SetupQuestionLineRaw { get; set; } = string.Empty;

		public string DisplayNameRaw { get; set; } = string.Empty;

		public string DisplayNameParsed { get; set; } = string.Empty;

		public string BiosShownValue { get; set; } = string.Empty;

		public string HelpString { get; set; } = string.Empty;

		public string FormSetTitle { get; set; } = string.Empty;

		public string FormTitle { get; set; } = string.Empty;

		public string Subtitle { get; set; } = string.Empty;

		public string StableId { get; set; } = string.Empty;

		public string TokenRaw { get; set; } = string.Empty;

		public string TokenParsed { get; set; } = string.Empty;

		public string OffsetRaw { get; set; } = string.Empty;

		public string WidthRaw { get; set; } = string.Empty;

		public string BiosDefaultRaw { get; set; } = string.Empty;

		public string BiosDefaultParsed { get; set; } = string.Empty;

		public bool HasKnownBiosDefault { get; set; }

		public string CurrentValueRaw { get; set; } = string.Empty;

		public string CurrentValueParsed { get; set; } = string.Empty;

		public bool HasKnownCurrentValue { get; set; }

		public string CurrentValueSource { get; set; } = string.Empty;

		public int ValueLine { get; set; }

		public List<LabelItem> ValueMapEntries { get; set; } = new List<LabelItem>();

		public List<CodeItem> Options { get; set; } = new List<CodeItem>();

	}

	internal sealed class LabelItem2
	{
		private string _text = string.Empty;

		public string Label { get; set; } = string.Empty;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}
	}

	private sealed class GeneratedAtUtcItem
	{
		public DateTime GeneratedAtUtc { get; set; }

		public string SourcePath { get; set; } = string.Empty;

		public long SourceLength { get; set; }

		public DateTime SourceLastWriteUtc { get; set; }

		public TotalLinesItem Summary { get; set; } = new TotalLinesItem();

		public List<string> Warnings { get; set; } = new List<string>();

		public List<KeyItem> ParsedSettings { get; set; } = new List<KeyItem>();

		public List<StartLineIndexItem> RawBlocks { get; set; } = new List<StartLineIndexItem>();

	}

	internal sealed class DisplayNameItem
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private string _text4 = string.Empty;

		private string _text5 = string.Empty;

		private string _text6 = string.Empty;

		private string _text7 = string.Empty;

		private string _text8 = string.Empty;

		private string _text9 = string.Empty;

		private string _text10 = string.Empty;

		private string _text11 = string.Empty;

		private string _text12 = string.Empty;

		private string _text13 = string.Empty;

		private bool _flag;

		private string _text14 = string.Empty;

		private string _text15 = string.Empty;

		private int _number = -1;

		private int _number2;

		private int _number3;

		private readonly List<LabelItem2> _list = new List<LabelItem2>();

		public string DisplayName { get; set; } = string.Empty;

		public string BiosShownValue { get; set; } = string.Empty;

		public string CurrentValue { get; set; } = string.Empty;

		public bool HasKnownCurrentValue { get; set; }

		public List<ValueItem> Options { get; } = new List<ValueItem>();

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

		public string GetText7()
		{
			return _text7;
		}

		public void SetText6(string value)
		{
			_text7 = value;
		}

		public string GetText8()
		{
			return _text8;
		}

		public void SetText7(string value)
		{
			_text8 = value;
		}

		public string GetText9()
		{
			return _text9;
		}

		public void SetText8(string value)
		{
			_text9 = value;
		}

		public string GetText10()
		{
			return _text10;
		}

		public void SetText9(string value)
		{
			_text10 = value;
		}

		public string GetText11()
		{
			return _text11;
		}

		public void SetText10(string value)
		{
			_text11 = value;
		}

		public string GetText12()
		{
			return _text12;
		}

		public void SetText11(string value)
		{
			_text12 = value;
		}

		public string GetText13()
		{
			return _text13;
		}

		public void SetText12(string value)
		{
			_text13 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public string GetText14()
		{
			return _text14;
		}

		public void SetText13(string value)
		{
			_text14 = value;
		}

		public string GetText15()
		{
			return _text15;
		}

		public void SetText14(string value)
		{
			_text15 = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt32(int value)
		{
			_number2 = value;
		}

		public int GetNumber3()
		{
			return _number3;
		}

		public void SetNumber2(int value)
		{
			_number3 = value;
		}

		public List<LabelItem2> GetList()
		{
			return _list;
		}
	}

	internal sealed class TotalLinesItem
	{
		public int TotalLines { get; set; }

		public int BlocksFound { get; set; }

		public int SettingsProduced { get; set; }

		public int WarningsCount { get; set; }

		public int SettingsWithOptions { get; set; }

		public int SettingsWithKnownBiosDefault { get; set; }

		public int UnresolvedCurrentWithOptions { get; set; }
	}

	internal sealed class CodeItem
	{
		public string Code { get; set; } = string.Empty;

		public string Value { get; set; } = string.Empty;

		public int LineIndex { get; set; }

		public int Line { get; set; }

		public string RawLine { get; set; } = string.Empty;

		public bool IsSelectedByStar { get; set; }
	}

	private sealed class LengthItem
	{
		private int _number;

		private long _number2;

		public long Length { get; set; }

		public List<KeyModel18> Settings { get; set; } = new List<KeyModel18>();

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public long GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt64(long value)
		{
			_number2 = value;
		}
	}

	internal sealed class KeyItem
	{
		public string Key { get; set; } = string.Empty;

		public string Token { get; set; } = string.Empty;

		public string DisplayName { get; set; } = string.Empty;

		public string BiosShownValue { get; set; } = string.Empty;

		public string Description { get; set; } = string.Empty;

		public string StableId { get; set; } = string.Empty;

		public string CurrentValue { get; set; } = string.Empty;

		public bool HasKnownCurrentValue { get; set; }

		public string CurrentValueSource { get; set; } = string.Empty;

		public string BiosDefaultValue { get; set; } = string.Empty;

		public bool HasKnownBiosDefault { get; set; }

		public string OffsetRaw { get; set; } = string.Empty;

		public string WidthRaw { get; set; } = string.Empty;

		public string FormSetTitle { get; set; } = string.Empty;

		public string FormTitle { get; set; } = string.Empty;

		public string Subtitle { get; set; } = string.Empty;

		public string CategoryPath { get; set; } = string.Empty;

		public string CategoryNodePath { get; set; } = string.Empty;

		public int OrderIndex { get; set; }

		public List<string> AllowedValues { get; set; } = new List<string>();

		public Dictionary<string, string> ValueDisplayToRawMap { get; set; } = new Dictionary<string, string>();

		public Dictionary<string, string> ValueRawToDisplayMap { get; set; } = new Dictionary<string, string>();

	}

	internal sealed class ValueItem
	{
		private string _text = string.Empty;

		private int _number;

		private string _text2 = string.Empty;

		private bool _flag;

		public string Value { get; set; } = string.Empty;

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}
	}

	private sealed class SubEntry
	{
		private string _text = string.Empty;

		private string _text2 = string.Empty;

		private string _text3 = string.Empty;

		private int _number = -1;

		private int _number2;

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

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public int GetNumber2()
		{
			return _number2;
		}

		public void SetNumberInt32(int value)
		{
			_number2 = value;
		}
	}

	private static readonly Regex _regex = new Regex("^\\s*(?:(?:Options?|Option)\\s*=\\s*)?(?<selected>\\*)?\\[(?<code>[^\\]]+)\\]\\s*(?<value>.*?)(?:\\s*//.*)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("^\\[(?<code>[^\\]]+)\\]", RegexOptions.Compiled);

	private static readonly Regex _regex3 = new Regex("\\x1B\\[[0-9;?]*[ -/]*[@-~]", RegexOptions.Compiled);

	private static readonly Regex _regex4 = new Regex("\\[(?=[0-9;]*[0-9;])[0-9;]*m", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex5 = new Regex("\\{[A-Za-z]+\\d*#?", RegexOptions.Compiled);

	private static readonly Regex _regex6 = new Regex("\\{p\\d*#", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex7 = new Regex("\\s+", RegexOptions.Compiled);

	private static readonly Regex _regex8 = new Regex("\\btarget\\b.*\\bmhz\\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex9 = new Regex("\\b\\d+\\s*mhz\\b", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex _regex10 = new Regex("(?<label>[^=,;]+?)\\s*=\\s*(?<value>[^,;\\s]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private readonly object _syncRoot = new object();

	private readonly Dictionary<string, LengthItem> _cache = new Dictionary<string, LengthItem>(StringComparer.OrdinalIgnoreCase);

	public BiosService5()
	{
		ParsedProfileDebugHelper.EnsureDirectory();
	}

	public Task<SettingsModel4> ResolveSettingsModel4Async(string value, CancellationToken cancellationToken)
	{
		return ResolveSettingsModel4Async2(value, flag: true, cancellationToken);
	}

	Task<SettingsModel4> IBios3.ResolveSettingsModel4Async(string value, CancellationToken cancellationToken)
	{

		return this.ResolveSettingsModel4Async(value, cancellationToken);
	}

	public Task<SettingsModel4> ResolveSettingsModel4AsyncString(string value, CancellationToken cancellationToken)
	{
		return ResolveSettingsModel4Async2(value, flag: false, cancellationToken);
	}

	private async Task<SettingsModel4> ResolveSettingsModel4Async2(string value, bool flag, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("BIOS export path is required.", "exportedBiosPath");
		}
		if (!File.Exists(value))
		{
			throw new FileNotFoundException("BIOS export file not found.", value);
		}
		return await Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			FileInfo fileInfo = new FileInfo(value);
			string[] items = File.ReadAllLines(value, Encoding.UTF8);
			List<DisplayNameItem> list = ResolveDisplayNameItemString(items);
			if (TryGetValueFileInfo(fileInfo, out var settingsModel))
			{
				AppLogger.Info("[BIOS] Loaded BIOS profile from cache for " + value);
				ApplyKeyModel18(settingsModel.Settings, "cache");
				if (flag)
				{
					WriteFile(fileInfo, items, list, settingsModel.Settings);
				}
				return settingsModel;
			}
			List<KeyModel18> items2 = ResolveKeyModel18(list);
			ApplyFileInfo(fileInfo, items2);
			SettingsModel4 settingsModel2 = new SettingsModel4();
			settingsModel2.SetText(value);
			settingsModel2.Settings = ResolveKeyModel182(items2);
			SettingsModel4 settingsModel3 = settingsModel2;
			ApplyKeyModel18(settingsModel3.Settings, "fresh");
			if (flag)
			{
				WriteFile(fileInfo, items, list, settingsModel3.Settings);
			}
			AppLogger.Info($"[BIOS] Built BIOS profile: {settingsModel3.Settings.Count} settings from {value}");
			return settingsModel3;
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<string> FormatTextAsync(DictionaryEntry5 dictionaryEntry5, string text, CancellationToken cancellationToken)
	{
		if (dictionaryEntry5 == null)
		{
			throw new ArgumentNullException("delta");
		}
		if (!string.IsNullOrWhiteSpace(dictionaryEntry5.GetText()) && File.Exists(dictionaryEntry5.GetText()))
		{
			Directory.CreateDirectory(text);
			return await Task.Run(delegate
			{
				cancellationToken.ThrowIfCancellationRequested();
				List<string> list = File.ReadAllLines(dictionaryEntry5.GetText(), Encoding.UTF8).ToList();
				List<DisplayNameItem> items = ResolveDisplayNameItemString(list.ToArray());
				int num = 0;
				foreach (KeyValuePair<string, string> item in dictionaryEntry5.GetDictionary())
				{
					cancellationToken.ThrowIfCancellationRequested();
					if (!string.IsNullOrWhiteSpace(item.Key) && !string.IsNullOrWhiteSpace(item.Value))
					{
						DisplayNameItem displayNameItem = ResolveDisplayNameItem(items, item.Key);
						if (displayNameItem != null && Validate(list, displayNameItem, item.Value))
						{
							num++;
						}
					}
				}
				string text2 = Path.Combine(text, "import-nvram.txt");
				File.WriteAllLines(text2, list, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				AppLogger.Info($"[BIOS] Built BIOS import file {text2} ({num} changes)");
				return text2;
			}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		throw new FileNotFoundException("BIOS source file for delta was not found.", dictionaryEntry5.GetText());
	}

	Task<string> IBios3.FormatTextAsync(DictionaryEntry5 dictionaryEntry5, string text, CancellationToken cancellationToken)
	{

		return this.FormatTextAsync(dictionaryEntry5, text, cancellationToken);
	}

	private static DisplayNameItem ResolveDisplayNameItem(IEnumerable<DisplayNameItem> items, string text)
	{
		if (items != null && !string.IsNullOrWhiteSpace(text))
		{
			DisplayNameItem displayNameItem = items.FirstOrDefault((DisplayNameItem displayNameIte62) => string.Equals(displayNameIte62.GetText3(), text, StringComparison.OrdinalIgnoreCase));
			if (displayNameItem != null)
			{
				return displayNameItem;
			}
			string text2 = FormatTextString(text);
			List<DisplayNameItem> list = items.Where((DisplayNameItem displayNameIte63) => string.Equals(displayNameIte63.GetText4(), text, StringComparison.OrdinalIgnoreCase)).ToList();
			if (list.Count == 1)
			{
				return list[0];
			}
			if (list.Count > 1)
			{
				AppLogger.Warn($"[BIOS] Ambiguous BIOS key '{text}' matched {list.Count} settings by token. Use StableId key.");
			}
			List<DisplayNameItem> list2 = items.Where((DisplayNameItem displayNameIte64) => string.Equals(displayNameIte64.DisplayName, text, StringComparison.OrdinalIgnoreCase) || string.Equals(FormatTextString(displayNameIte64.DisplayName), text2, StringComparison.OrdinalIgnoreCase)).ToList();
			if (list2.Count == 1)
			{
				return list2[0];
			}
			if (list2.Count > 1)
			{
				AppLogger.Warn($"[BIOS] Ambiguous BIOS key '{text}' matched {list2.Count} settings. Use StableId key.");
			}
			return null;
		}
		return null;
	}

	private static bool Validate(List<string> items, DisplayNameItem displayNameItem, string text2)
	{
		if (displayNameItem.Options.Count == 0)
		{
			if (displayNameItem.GetList().Count != 0 && displayNameItem.GetNumber() >= 0 && displayNameItem.GetNumber() < items.Count)
			{
				if (!TryGetValue2(displayNameItem, text2, out var text4))
				{
					return false;
				}
				items[displayNameItem.GetNumber()] = IsWhitespace(items[displayNameItem.GetNumber()], text4);
				return true;
			}
			return false;
		}
		string text3 = MatchPattern4(text2);
		if (string.IsNullOrWhiteSpace(text3))
		{
			return false;
		}
		ValueItem valueItem9 = displayNameItem.Options.FirstOrDefault((ValueItem valueItem8) => Matches(valueItem8, text3));
		if (valueItem9 == null)
		{
			return false;
		}
		foreach (ValueItem option in displayNameItem.Options)
		{
			string value = items[option.GetNumber()];
			items[option.GetNumber()] = FormatText(value, option.GetNumber() == valueItem9.GetNumber());
		}
		return true;
	}

	private static string IsWhitespace(string value, string text)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		int num = value.IndexOf('=');
		if (num < 0)
		{
			return value;
		}
		int i;
		for (i = num + 1; i < value.Length && char.IsWhiteSpace(value[i]); i++)
		{
		}
		int j;
		for (j = i; j < value.Length && !char.IsWhiteSpace(value[j]) && value[j] != '/'; j++)
		{
		}
		return value.Substring(0, i) + text + value.Substring(j);
	}

	private static string FormatText(string value, bool flag)
	{
		int num = value.IndexOf('[');
		if (num < 0)
		{
			return value;
		}
		string text = value.Substring(0, num).Replace("*", string.Empty);
		string text2 = value.Substring(num);
		if (!flag)
		{
			return text + text2;
		}
		return text + "*" + text2;
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		return new string(value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
	}

	private static string FormatTextDisplayNameItem(DisplayNameItem displayNameItem)
	{
		if (displayNameItem == null)
		{
			return string.Empty;
		}
		string text = FormatText2(displayNameItem.GetText4());
		string text2 = FormatText2(displayNameItem.GetText6());
		string text3 = FormatText2(displayNameItem.GetText7());
		if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3))
		{
			return "T:" + text + "|O:" + text2 + "|W:" + text3;
		}
		string text4 = ((!string.IsNullOrWhiteSpace(text)) ? text : FormatTextString(displayNameItem.DisplayName));
		string text5 = FormatTextString(displayNameItem.GetText9());
		string text6 = FormatTextString(displayNameItem.GetText10());
		string text7 = displayNameItem.GetNumber2().ToString();
		return "T:" + text4 + "|O:" + text2 + "|W:" + text3 + "|FS:" + text5 + "|F:" + text6 + "|L:" + text7;
	}

	private static string FormatText2(string value)
	{
		string text = NormalizeText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		return text.ToUpperInvariant();
	}

	private static bool Matches(ValueItem valueItem, string text)
	{
		if (valueItem != null && !string.IsNullOrWhiteSpace(text))
		{
			if (string.Equals(MatchPattern4(valueItem.Value), text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (string.Equals(MatchPattern4(valueItem.GetText()), text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return string.Equals(MatchPattern4("[" + valueItem.GetText() + "]"), text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static List<DisplayNameItem> ResolveDisplayNameItemString(IReadOnlyList<string> items)
	{
		List<DisplayNameItem> list = new List<DisplayNameItem>();
		List<SubEntry> list2 = ResolveSubEntry(items);
		int i = -1;
		for (int j = 0; j < items.Count; j++)
		{
			if (Validate3(items[j]))
			{
				int num = j;
				int k;
				for (k = j; k + 1 < items.Count && !Validate3(items[k + 1]); k++)
				{
				}
				for (; i + 1 < list2.Count && list2[i + 1].GetNumber2() <= num; i++)
				{
				}
				SubEntry subEntry = ((i >= 0) ? list2[i] : null);
				DisplayNameItem displayNameItem = MatchPattern(items, num, k, subEntry);
				if (displayNameItem != null)
				{
					list.Add(displayNameItem);
				}
				j = k;
			}
		}
		CleanupResources(list);
		return list;
	}

	private static DisplayNameItem MatchPattern(IReadOnlyList<string> items, int count, int count2, SubEntry subEntry)
	{
		string text = items[count];
		string text2 = FormatText3(text, flag: false);
		string biosShownValue = string.Empty;
		if (MatchPattern2(text, out var text3))
		{
			biosShownValue = text3;
		}
		string text4 = FormatTextSubEntry(subEntry, count);
		DisplayNameItem displayNameItem = new DisplayNameItem();
		displayNameItem.SetText(text);
		displayNameItem.SetTextString(text2);
		displayNameItem.DisplayName = text2;
		displayNameItem.BiosShownValue = biosShownValue;
		string text5;
		if (subEntry != null)
		{
			text5 = subEntry.GetText();
			if (text5 != null)
			{
				goto IL_006d;
			}
		}
		text5 = string.Empty;
		goto IL_006d;
		IL_006d:
		displayNameItem.SetText8(text5);
		string text6;
		if (subEntry != null)
		{
			text6 = subEntry.GetText2();
			if (text6 != null)
			{
				goto IL_0088;
			}
		}
		text6 = string.Empty;
		goto IL_0088;
		IL_0088:
		displayNameItem.SetText9(text6);
		displayNameItem.SetText10(text4);
		displayNameItem.SetNumberInt32(count);
		displayNameItem.SetNumber2(count2);
		DisplayNameItem displayNameItem2 = displayNameItem;
		for (int i = count; i <= count2; i++)
		{
			string text7 = items[i];
			string text8 = text7.Trim();
			if (text8.StartsWith("Token", StringComparison.OrdinalIgnoreCase))
			{
				string text9 = FormatText3(text8, flag: true);
				displayNameItem2.SetText4(text9);
				displayNameItem2.SetText3(text9);
			}
			if (text8.StartsWith("Help String", StringComparison.OrdinalIgnoreCase))
			{
				displayNameItem2.SetText7(FormatText3(text8, flag: false));
			}
			if (text8.StartsWith("Offset", StringComparison.OrdinalIgnoreCase))
			{
				displayNameItem2.SetText5(FormatText3(text8, flag: true));
			}
			if (text8.StartsWith("Width", StringComparison.OrdinalIgnoreCase))
			{
				displayNameItem2.SetText6(FormatText3(text8, flag: true));
			}
			if (text8.StartsWith("Value", StringComparison.OrdinalIgnoreCase))
			{
				string text10 = FormatText3(text8, flag: true);
				displayNameItem2.SetText13(text10);
				displayNameItem2.CurrentValue = text10;
				displayNameItem2.SetNumber(i);
				displayNameItem2.GetList().Clear();
				displayNameItem2.GetList().AddRange(MatchPattern3(text7));
			}
			if (text8.StartsWith("BIOS Default", StringComparison.OrdinalIgnoreCase))
			{
				displayNameItem2.SetText11(FormatText3(text8, flag: true));
			}
			Match match = _regex.Match(text7);
			if (match.Success)
			{
				string value = FormatText5(match.Groups["value"].Value);
				ValueItem valueItem = new ValueItem();
				valueItem.SetText(NormalizeText(match.Groups["code"].Value));
				valueItem.Value = value;
				valueItem.SetNumber(i);
				valueItem.SetTextString(text7);
				valueItem.SetFlag(match.Groups["selected"].Success);
				ValueItem valueItem2 = valueItem;
				displayNameItem2.Options.Add(valueItem2);
				if (valueItem2.GetFlag())
				{
					displayNameItem2.CurrentValue = valueItem2.Value;
				}
			}
		}
		ApplyDisplayNameItem(displayNameItem2);
		ApplyDisplayNameItem2(displayNameItem2);
		displayNameItem2.SetText2(FormatTextDisplayNameItem(displayNameItem2));
		return displayNameItem2;
	}

	private static List<SubEntry> ResolveSubEntry(IReadOnlyList<string> items)
	{
		List<SubEntry> list = new List<SubEntry>();
		if (items != null && items.Count != 0)
		{
			string text = string.Empty;
			string textString = string.Empty;
			string empty = string.Empty;
			int num = -1;
			bool flag = false;
			bool flag2 = false;
			for (int num2 = 0; num2 < items.Count; num2++)
			{
				string text2 = items[num2];
				string text3;
				if (text2 != null)
				{
					text3 = text2.Trim();
					if (text3 != null)
					{
						goto IL_0057;
					}
				}
				text3 = string.Empty;
				goto IL_0057;
				IL_0057:
				string value = text3;
				if (MatchesString(value))
				{
					flag = true;
					flag2 = false;
				}
				else if (Matches2(value))
				{
					flag2 = true;
				}
				else if (ValidateString(value))
				{
					string text4 = FormatText3(value, flag: true);
					if (!string.IsNullOrWhiteSpace(text4))
					{
						if (flag)
						{
							text = text4;
							empty = string.Empty;
							num = -1;
							flag = false;
						}
						else if (Validate2(value))
						{
							empty = text4;
							num = num2;
							SubEntry subEntry = new SubEntry();
							subEntry.SetText(text);
							subEntry.SetTextString(textString);
							subEntry.SetText2(empty);
							subEntry.SetNumber(num);
							subEntry.SetNumberInt32(num2);
							list.Add(subEntry);
						}
						else if (flag2)
						{
							textString = text4;
							empty = string.Empty;
							num = -1;
							SubEntry subEntry2 = new SubEntry();
							subEntry2.SetText(text);
							subEntry2.SetTextString(textString);
							subEntry2.SetText2(empty);
							subEntry2.SetNumber(-1);
							subEntry2.SetNumberInt32(num2);
							list.Add(subEntry2);
							flag2 = false;
						}
					}
				}
			}
			return list;
		}
		return list;
	}

	private static string FormatTextSubEntry(SubEntry subEntry, int count)
	{
		if (subEntry != null && !string.IsNullOrWhiteSpace(subEntry.GetText3()))
		{
			if (!MatchPatternString(subEntry.GetText3()))
			{
				return string.Empty;
			}
			if (subEntry.GetNumber() >= 0 && count >= subEntry.GetNumber())
			{
				if (count - subEntry.GetNumber() > 20)
				{
					return string.Empty;
				}
				return subEntry.GetText3();
			}
			return string.Empty;
		}
		return string.Empty;
	}

	private static bool MatchPatternString(string value)
	{
		string text = NormalizeText(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (text.Length > 80)
		{
			return false;
		}
		if (text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length > 10)
		{
			return false;
		}
		if (!_regex8.IsMatch(text) && !_regex9.IsMatch(text))
		{
			return true;
		}
		return false;
	}

	private static bool MatchesString(string value)
	{
		return string.Equals(value, "// FORM SET", StringComparison.OrdinalIgnoreCase);
	}

	private static bool Matches2(string value)
	{
		return string.Equals(value, "// FORM", StringComparison.OrdinalIgnoreCase);
	}

	private static bool ValidateString(string value)
	{
		if (!value.StartsWith("// Title", StringComparison.OrdinalIgnoreCase))
		{
			return Validate2(value);
		}
		return true;
	}

	private static bool Validate2(string value)
	{
		return value.StartsWith("// SUBTITLE", StringComparison.OrdinalIgnoreCase);
	}

	private static bool Validate3(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		return value.TrimStart().StartsWith("Setup Question", StringComparison.OrdinalIgnoreCase);
	}

	private static string FormatText3(string value, bool flag)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		int num = value.IndexOf('=');
		if (num >= 0 && num != value.Length - 1)
		{
			string value2 = value.Substring(num + 1);
			if (!flag)
			{
				return NormalizeText(value2);
			}
			return FormatText5(value2);
		}
		return string.Empty;
	}

	private static bool MatchPattern2(string value, out string text)
	{
		text = string.Empty;
		string text2 = FormatText4(value);
		if (string.IsNullOrWhiteSpace(text2))
		{
			return false;
		}
		Match match = _regex6.Match(text2);
		if (!match.Success)
		{
			return false;
		}
		text = NormalizeText(text2.Substring(match.Index + match.Length));
		return !string.IsNullOrWhiteSpace(text);
	}

	private static string FormatText4(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		int num = value.IndexOf('=');
		if (num >= 0 && num != value.Length - 1)
		{
			return value.Substring(num + 1);
		}
		return string.Empty;
	}

	private static string FormatText5(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		int num = value.IndexOf("//", StringComparison.Ordinal);
		return NormalizeText((num >= 0) ? value.Substring(0, num) : value);
	}

	private static List<LabelItem2> MatchPattern3(string value)
	{
		List<LabelItem2> list = new List<LabelItem2>();
		if (string.IsNullOrWhiteSpace(value))
		{
			return list;
		}
		int num = value.IndexOf("//", StringComparison.Ordinal);
		if (num >= 0 && num + 2 < value.Length)
		{
			string input = value.Substring(num + 2);
			foreach (Match item in _regex10.Matches(input))
			{
				string text = NormalizeText(item.Groups["label"].Value);
				string text2 = MatchPattern4(item.Groups["value"].Value);
				if (Validate4(text) && !Validate4(text2))
				{
					string value2 = text;
					text = NormalizeText(text2);
					text2 = MatchPattern4(value2);
				}
				if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && !list.Any((LabelItem2 labelItem24) => string.Equals(labelItem24.Label, text, StringComparison.OrdinalIgnoreCase) || string.Equals(labelItem24.GetText(), text2, StringComparison.OrdinalIgnoreCase)))
				{
					LabelItem2 labelItem25 = new LabelItem2();
					labelItem25.Label = text;
					labelItem25.SetText(text2);
					list.Add(labelItem25);
				}
			}
			if (list.Count < 2)
			{
				return new List<LabelItem2>();
			}
			return list;
		}
		return list;
	}

	private static bool Validate4(string value)
	{
		string text = MatchPattern4(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		return text.All((char ch11) => char.IsDigit(ch11) || (ch11 >= 'A' && ch11 <= 'F') || (ch11 >= 'a' && ch11 <= 'f') || ch11 == 'x' || ch11 == 'X');
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string input = value.Replace('\u001b', ' ').Replace('\t', ' ').Replace('\ufffd', ' ');
		input = _regex3.Replace(input, " ");
		input = _regex5.Replace(input, " ");
		input = _regex4.Replace(input, " ");
		input = input.Replace('{', ' ');
		input = input.Replace('}', ' ');
		input = IsWhitespaceString(input);
		input = _regex7.Replace(input, " ");
		return input.Trim();
	}

	private static string IsWhitespaceString(string value)
	{
		if (!string.IsNullOrEmpty(value) && value.IndexOf('#') >= 0)
		{
			char[] array = value.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == '#')
				{
					char c = ((i > 0) ? array[i - 1] : '\0');
					char c2 = ((i + 1 < array.Length) ? array[i + 1] : '\0');
					bool flag = char.IsLetter(c);
					bool flag2 = char.IsLetter(c2);
					bool flag3 = char.IsWhiteSpace(c);
					bool flag4 = char.IsWhiteSpace(c2);
					if ((flag && (flag2 || flag4)) || ((flag || flag3) && flag2))
					{
						array[i] = ' ';
					}
				}
			}
			return new string(array);
		}
		return value;
	}

	private static void CleanupResources(IReadOnlyList<DisplayNameItem> items)
	{
		if (items == null || items.Count == 0)
		{
			return;
		}
		foreach (IGrouping<string, DisplayNameItem> item in items.Where((DisplayNameItem displayNameIte12) => !string.IsNullOrWhiteSpace(displayNameIte12.GetText3())).GroupBy((DisplayNameItem displayNameIte13) => displayNameIte13.GetText3(), StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, DisplayNameItem> grouping14) => grouping14.Count() > 1)
			.ToList())
		{
			foreach (DisplayNameItem item2 in item)
			{
				item2.SetText2(item.Key + "|C:" + FormatText6(item2));
			}
			foreach (IGrouping<string, DisplayNameItem> item3 in item.GroupBy((DisplayNameItem displayNameIte15) => displayNameIte15.GetText3(), StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, DisplayNameItem> grouping16) => grouping16.Count() > 1).ToList())
			{
				foreach (DisplayNameItem item4 in item3.OrderBy((DisplayNameItem displayNameIte17) => displayNameIte17.GetNumber2()))
				{
					item4.SetText2($"{item4.GetText3()}|L:{item4.GetNumber2() + 1}");
				}
			}
		}
	}

	private static string FormatText6(DisplayNameItem displayNameItem)
	{
		if (displayNameItem == null)
		{
			return "NA";
		}
		string text = FormatTextString(displayNameItem.GetText9());
		string text2 = FormatTextString(displayNameItem.GetText10());
		string text3 = FormatTextString(displayNameItem.GetText11());
		string text4 = FormatTextString(displayNameItem.DisplayName);
		return text + "." + text2 + "." + text3 + "." + text4;
	}

	private static void ApplyDisplayNameItem(DisplayNameItem displayNameItem)
	{
		if (displayNameItem == null)
		{
			return;
		}
		displayNameItem.SetFlag(enabled: false);
		displayNameItem.SetText12(string.Empty);
		if (string.IsNullOrWhiteSpace(displayNameItem.GetText12()))
		{
			return;
		}
		if (displayNameItem.Options.Count > 0 && TryGetValue(displayNameItem, displayNameItem.GetText12(), out var text))
		{
			displayNameItem.SetText12(text);
			displayNameItem.SetFlag(enabled: true);
			return;
		}
		if (displayNameItem.GetList().Count > 0 && TryGetValueDisplayNameItem(displayNameItem, displayNameItem.GetText12(), out var text2))
		{
			displayNameItem.SetText12(text2);
			displayNameItem.SetFlag(enabled: true);
			return;
		}
		string text3 = FormatText7(displayNameItem.GetText12());
		if (!string.IsNullOrWhiteSpace(text3))
		{
			displayNameItem.SetText12(text3);
			displayNameItem.SetFlag(enabled: true);
		}
	}

	private static void ApplyDisplayNameItem2(DisplayNameItem displayNameItem)
	{
		if (displayNameItem == null)
		{
			return;
		}
		displayNameItem.HasKnownCurrentValue = false;
		displayNameItem.SetText14("Unavailable");
		if (displayNameItem.Options.Count == 0)
		{
			if (displayNameItem.GetList().Count > 0 && TryGetValueDisplayNameItem(displayNameItem, displayNameItem.CurrentValue, out var text))
			{
				displayNameItem.CurrentValue = text;
				displayNameItem.HasKnownCurrentValue = true;
				displayNameItem.SetText14("ValueFieldMappedToInlineMap");
				return;
			}
			string text2 = FormatText7(displayNameItem.CurrentValue);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				displayNameItem.CurrentValue = text2;
				displayNameItem.HasKnownCurrentValue = true;
				displayNameItem.SetText14("ValueField");
			}
			else if (displayNameItem.GetFlag())
			{
				displayNameItem.CurrentValue = displayNameItem.GetText13();
				displayNameItem.HasKnownCurrentValue = true;
				displayNameItem.SetText14("BiosDefaultField");
			}
			else
			{
				displayNameItem.CurrentValue = string.Empty;
			}
			return;
		}
		ValueItem valueItem19 = displayNameItem.Options.FirstOrDefault((ValueItem valueItem18) => valueItem18.GetFlag());
		string text3;
		if (valueItem19 != null)
		{
			displayNameItem.CurrentValue = valueItem19.Value;
			displayNameItem.HasKnownCurrentValue = true;
			displayNameItem.SetText14("SelectedOptionMarker");
		}
		else if (TryGetValue(displayNameItem, displayNameItem.GetText14(), out text3))
		{
			displayNameItem.CurrentValue = text3;
			displayNameItem.HasKnownCurrentValue = true;
			displayNameItem.SetText14("ValueFieldMappedToOption");
		}
		else if (displayNameItem.GetFlag())
		{
			displayNameItem.CurrentValue = displayNameItem.GetText13();
			displayNameItem.HasKnownCurrentValue = true;
			displayNameItem.SetText14("BiosDefaultMappedToOption");
		}
		else
		{
			displayNameItem.CurrentValue = string.Empty;
		}
	}

	private static bool TryGetValue(DisplayNameItem displayNameItem, string text, out string text2)
	{
		text2 = string.Empty;
		if (displayNameItem != null && displayNameItem.Options.Count != 0)
		{
			string text3 = MatchPattern4(text);
			if (string.IsNullOrWhiteSpace(text3))
			{
				return false;
			}
			ValueItem valueItem7 = displayNameItem.Options.FirstOrDefault((ValueItem valueItem6) => Matches(valueItem6, text3));
			if (valueItem7 != null)
			{
				text2 = valueItem7.Value;
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool TryGetValueDisplayNameItem(DisplayNameItem displayNameItem, string text, out string text2)
	{
		text2 = string.Empty;
		if (displayNameItem != null && displayNameItem.GetList().Count != 0)
		{
			string text3 = MatchPattern4(text);
			if (string.IsNullOrWhiteSpace(text3))
			{
				return false;
			}
			LabelItem2 labelItem23 = displayNameItem.GetList().FirstOrDefault((LabelItem2 labelItem22) => string.Equals(MatchPattern4(labelItem22.Label), text3, StringComparison.OrdinalIgnoreCase) || string.Equals(MatchPattern4(labelItem22.GetText()), text3, StringComparison.OrdinalIgnoreCase));
			if (labelItem23 == null)
			{
				return false;
			}
			text2 = labelItem23.Label;
			return true;
		}
		return false;
	}

	private static bool TryGetValue2(DisplayNameItem displayNameItem, string text, out string text2)
	{
		text2 = string.Empty;
		if (displayNameItem != null && displayNameItem.GetList().Count != 0)
		{
			string text3 = MatchPattern4(text);
			if (string.IsNullOrWhiteSpace(text3))
			{
				return false;
			}
			LabelItem2 labelItem261 = displayNameItem.GetList().FirstOrDefault((LabelItem2 labelItem260) => string.Equals(MatchPattern4(labelItem260.Label), text3, StringComparison.OrdinalIgnoreCase) || string.Equals(MatchPattern4(labelItem260.GetText()), text3, StringComparison.OrdinalIgnoreCase));
			if (labelItem261 == null)
			{
				return false;
			}
			text2 = labelItem261.GetText();
			return true;
		}
		return false;
	}

	private static string MatchPattern4(string value)
	{
		string text = FormatText5(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		text = text.Trim();
		Match match = _regex2.Match(text);
		if (match.Success)
		{
			text = match.Groups["code"].Value.Trim();
		}
		if (TryGetValueString(text, out var text2))
		{
			text = text2;
		}
		return text.Trim();
	}

	private static string FormatText7(string value)
	{
		string text = FormatText5(value);
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}
		text = text.Trim();
		if (!TryGetValueString(text, out var text2))
		{
			return text;
		}
		return text2;
	}

	private static bool TryGetValueString(string value, out string text)
	{
		text = string.Empty;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text2 = value.Trim();
		if (text2.Length >= 3 && text2[0] == '<' && text2[text2.Length - 1] == '>')
		{
			string text3 = text2.Substring(1, text2.Length - 2).Trim();
			if (string.IsNullOrWhiteSpace(text3))
			{
				return false;
			}
			text = text3;
			return true;
		}
		return false;
	}

	private static List<KeyModel18> ResolveKeyModel18(IReadOnlyList<DisplayNameItem> items)
	{
		if (items != null && items.Count != 0)
		{
			return items.Select((DisplayNameItem displayNameIte19, int count19P1) => new KeyModel18
			{
				Key = ((!string.IsNullOrWhiteSpace(displayNameIte19.GetText3())) ? displayNameIte19.GetText3() : (string.IsNullOrWhiteSpace(displayNameIte19.GetText4()) ? displayNameIte19.DisplayName : displayNameIte19.GetText4())),
				Token = displayNameIte19.GetText4(),
				DisplayName = displayNameIte19.DisplayName,
				UiDisplayName = displayNameIte19.DisplayName,
				Description = displayNameIte19.GetText8(),
				ContextSuffix = string.Empty,
				DuplicateGroupKey = (string.IsNullOrWhiteSpace(displayNameIte19.DisplayName) ? "__EMPTY_DISPLAY_NAME__" : displayNameIte19.DisplayName.Trim().ToUpperInvariant()),
				StableId = displayNameIte19.GetText3(),
				BiosShownValue = displayNameIte19.BiosShownValue,
				CurrentValue = displayNameIte19.CurrentValue,
				HasKnownCurrentValue = displayNameIte19.HasKnownCurrentValue,
				CurrentValueSource = displayNameIte19.GetText15(),
				BiosDefaultValue = displayNameIte19.GetText13(),
				HasKnownBiosDefault = displayNameIte19.GetFlag(),
				OffsetRaw = displayNameIte19.GetText6(),
				WidthRaw = displayNameIte19.GetText7(),
				FormSetTitle = displayNameIte19.GetText9(),
				FormTitle = displayNameIte19.GetText10(),
				Subtitle = displayNameIte19.GetText11(),
				CategoryPath = string.Empty,
				CategoryNodePath = string.Empty,
				OrderIndex = count19P1,
				AllowedValues = ResolveString(displayNameIte19),
				ValueDisplayToRawMap = displayNameIte19.GetList().GroupBy((LabelItem2 labelItem220) => labelItem220.Label, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, LabelItem2> grouping21) => grouping21.Key, (IGrouping<string, LabelItem2> grouping22) => grouping22.First().GetText(), StringComparer.OrdinalIgnoreCase),
				ValueRawToDisplayMap = displayNameIte19.GetList().GroupBy((LabelItem2 labelItem223) => labelItem223.GetText(), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, LabelItem2> grouping24) => grouping24.Key, (IGrouping<string, LabelItem2> grouping25) => grouping25.First().Label, StringComparer.OrdinalIgnoreCase)
			}).ToList();
		}
		return new List<KeyModel18>();
	}

	private static List<string> ResolveString(DisplayNameItem displayNameItem)
	{
		if (displayNameItem == null)
		{
			return new List<string>();
		}
		if (displayNameItem.Options.Count > 0)
		{
			return displayNameItem.Options.Select((ValueItem valueItem26) => valueItem26.Value).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		}
		return displayNameItem.GetList().Select((LabelItem2 labelItem227) => labelItem227.Label).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	private static void ApplyKeyModel18(IReadOnlyList<KeyModel18> items, string text)
	{
		if (items != null && items.Count != 0)
		{
			int num = items.Count((KeyModel18 keyModel1828) => keyModel1828.AllowedValues != null && keyModel1828.AllowedValues.Count > 0);
			int num2 = items.Count((KeyModel18 keyModel1829) => keyModel1829.AllowedValues != null && keyModel1829.AllowedValues.Count > 0 && !keyModel1829.HasKnownCurrentValue);
			if (num2 > 0)
			{
				AppLogger.Warn($"[BIOS] Parse quality ({text}): {num2}/{num} option-based setting(s) have unresolved current value.");
			}
			else
			{
				AppLogger.Info($"[BIOS] Parse quality ({text}): all {num} option-based setting(s) have resolved current value.");
			}
		}
		else
		{
			AppLogger.Warn("[BIOS] Parse quality check skipped: settings list is empty.");
		}
	}

	private static void WriteFile(FileInfo fileInfo, IReadOnlyList<string> items, IReadOnlyList<DisplayNameItem> items2, IReadOnlyList<KeyModel18> items3)
	{
		try
		{
			IReadOnlyList<KeyModel18> readOnlyList = items3 ?? Array.Empty<KeyModel18>();
			IReadOnlyList<DisplayNameItem> readOnlyList2 = items2 ?? Array.Empty<DisplayNameItem>();
			List<string> list = ResolveStringDisplayNameItem(readOnlyList2, readOnlyList);
			GeneratedAtUtcItem value = new GeneratedAtUtcItem
			{
				GeneratedAtUtc = DateTime.UtcNow,
				SourcePath = fileInfo.FullName,
				SourceLength = fileInfo.Length,
				SourceLastWriteUtc = fileInfo.LastWriteTimeUtc,
				Summary = new TotalLinesItem
				{
					TotalLines = (items?.Count ?? 0),
					BlocksFound = readOnlyList2.Count,
					SettingsProduced = readOnlyList.Count,
					WarningsCount = list.Count,
					SettingsWithOptions = readOnlyList.Count((KeyModel18 keyModel1830) => keyModel1830.AllowedValues != null && keyModel1830.AllowedValues.Count > 0),
					SettingsWithKnownBiosDefault = readOnlyList.Count((KeyModel18 keyModel1831) => keyModel1831.HasKnownBiosDefault),
					UnresolvedCurrentWithOptions = readOnlyList.Count((KeyModel18 keyModel1832) => keyModel1832.AllowedValues != null && keyModel1832.AllowedValues.Count > 0 && !keyModel1832.HasKnownCurrentValue)
				},
				Warnings = list,
				ParsedSettings = readOnlyList.Select(delegate(KeyModel18 keyModel1833)
				{
					KeyItem obj = new KeyItem
					{
						Key = keyModel1833.Key,
						Token = keyModel1833.Token,
						DisplayName = keyModel1833.DisplayName,
						BiosShownValue = keyModel1833.BiosShownValue,
						Description = keyModel1833.Description,
						StableId = keyModel1833.StableId,
						CurrentValue = keyModel1833.CurrentValue,
						HasKnownCurrentValue = keyModel1833.HasKnownCurrentValue,
						CurrentValueSource = keyModel1833.CurrentValueSource,
						BiosDefaultValue = keyModel1833.BiosDefaultValue,
						HasKnownBiosDefault = keyModel1833.HasKnownBiosDefault,
						OffsetRaw = keyModel1833.OffsetRaw,
						WidthRaw = keyModel1833.WidthRaw,
						FormSetTitle = keyModel1833.FormSetTitle,
						FormTitle = keyModel1833.FormTitle,
						Subtitle = keyModel1833.Subtitle,
						CategoryPath = keyModel1833.CategoryPath,
						CategoryNodePath = keyModel1833.CategoryNodePath,
						OrderIndex = keyModel1833.OrderIndex
					};
					List<string> allowedValues = keyModel1833.AllowedValues;
					List<string> list2;
					if (allowedValues != null)
					{
						list2 = allowedValues.ToList();
						if (list2 != null)
						{
							goto IL_0105;
						}
					}
					list2 = new List<string>();
					goto IL_0105;
					IL_016e:
					Dictionary<string, string> dictionary;
					obj.ValueDisplayToRawMap = (Dictionary<string, string>)dictionary;
					Dictionary<string, string> valueRawToDisplayMap = keyModel1833.ValueRawToDisplayMap;
					Dictionary<string, string> dictionary2;
					if (valueRawToDisplayMap != null)
					{
						dictionary2 = valueRawToDisplayMap.ToDictionary((KeyValuePair<string, string> keyValuePair36) => keyValuePair36.Key, (KeyValuePair<string, string> keyValuePair37) => keyValuePair37.Value, StringComparer.OrdinalIgnoreCase);
						if (dictionary2 != null)
						{
							goto IL_01d7;
						}
					}
					dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					goto IL_01d7;
					IL_01d7:
					obj.ValueRawToDisplayMap = dictionary2;
					return obj;
					IL_0105:
					obj.AllowedValues = list2;
					Dictionary<string, string> valueDisplayToRawMap = keyModel1833.ValueDisplayToRawMap;
					if (valueDisplayToRawMap != null)
					{
						dictionary = valueDisplayToRawMap.ToDictionary((KeyValuePair<string, string> keyValuePair34) => keyValuePair34.Key, (KeyValuePair<string, string> keyValuePair35) => keyValuePair35.Value, StringComparer.OrdinalIgnoreCase);
						if (dictionary != null)
						{
							goto IL_016e;
						}
					}
					dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					goto IL_016e;
				}).ToList(),
				RawBlocks = readOnlyList2.Select((DisplayNameItem displayNameIte38) => new StartLineIndexItem
				{
					StartLineIndex = displayNameIte38.GetNumber2(),
					StartLine = displayNameIte38.GetNumber2() + 1,
					EndLineIndex = displayNameIte38.GetNumber3(),
					EndLine = displayNameIte38.GetNumber3() + 1,
					SetupQuestionLineRaw = displayNameIte38.GetText(),
					DisplayNameRaw = displayNameIte38.GetText2(),
					DisplayNameParsed = displayNameIte38.DisplayName,
					BiosShownValue = displayNameIte38.BiosShownValue,
					HelpString = displayNameIte38.GetText8(),
					FormSetTitle = displayNameIte38.GetText9(),
					FormTitle = displayNameIte38.GetText10(),
					Subtitle = displayNameIte38.GetText11(),
					TokenRaw = displayNameIte38.GetText5(),
					TokenParsed = displayNameIte38.GetText4(),
					StableId = displayNameIte38.GetText3(),
					OffsetRaw = displayNameIte38.GetText6(),
					WidthRaw = displayNameIte38.GetText7(),
					BiosDefaultRaw = displayNameIte38.GetText12(),
					BiosDefaultParsed = displayNameIte38.GetText13(),
					HasKnownBiosDefault = displayNameIte38.GetFlag(),
					CurrentValueRaw = displayNameIte38.GetText14(),
					CurrentValueParsed = displayNameIte38.CurrentValue,
					HasKnownCurrentValue = displayNameIte38.HasKnownCurrentValue,
					CurrentValueSource = displayNameIte38.GetText15(),
					ValueLine = ((displayNameIte38.GetNumber() >= 0) ? (displayNameIte38.GetNumber() + 1) : 0),
					ValueMapEntries = displayNameIte38.GetList().Select((LabelItem2 labelItem239) => new LabelItem
					{
						Label = labelItem239.Label,
						RawValue = labelItem239.GetText()
					}).ToList(),
					Options = displayNameIte38.Options.Select((ValueItem valueItem40) => new CodeItem
					{
						Code = valueItem40.GetText(),
						Value = valueItem40.Value,
						LineIndex = valueItem40.GetNumber(),
						Line = valueItem40.GetNumber() + 1,
						RawLine = valueItem40.GetText2(),
						IsSelectedByStar = valueItem40.GetFlag()
					}).ToList()
				}).ToList()
			};
			ParsedProfileDebugHelper.EnsureDirectory();
			string contents = JsonConvert.FormatText13(value, (JsonSerializerResult3)1);
			File.WriteAllText(ParsedProfileDebugHelper.GetText5(), contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			AppLogger.Info("[BIOS] Wrote BIOS parse debug dump to " + ParsedProfileDebugHelper.GetText5());
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BIOS] Failed to write BIOS parse debug dump.", exception);
		}
	}

	private static List<string> ResolveStringDisplayNameItem(IReadOnlyList<DisplayNameItem> items, IReadOnlyList<KeyModel18> items2)
	{
		List<string> list = new List<string>();
		if (items != null)
		{
			foreach (DisplayNameItem item in items)
			{
				if (string.IsNullOrWhiteSpace(item.DisplayName))
				{
					list.Add($"Block at line {item.GetNumber2() + 1}: empty display name.");
				}
				if (string.IsNullOrWhiteSpace(item.GetText4()))
				{
					list.Add($"Block at line {item.GetNumber2() + 1}: missing token.");
				}
				if (item.Options.Count == 0)
				{
					if (!item.HasKnownCurrentValue && string.IsNullOrWhiteSpace(item.GetText14()) && string.IsNullOrWhiteSpace(item.GetText12()))
					{
						list.Add($"Block at line {item.GetNumber2() + 1}: no options parsed.");
					}
					continue;
				}
				int num = item.Options.Count((ValueItem valueItem41) => valueItem41.GetFlag());
				if (!item.HasKnownCurrentValue)
				{
					list.Add($"Block at line {item.GetNumber2() + 1}: unresolved current value for option-based setting.");
				}
				if (num > 1)
				{
					list.Add($"Block at line {item.GetNumber2() + 1}: multiple selected options found ({num}).");
				}
			}
		}
		AddEntry(list, items2?.Select((KeyModel18 keyModel1842) => keyModel1842.Key), "setting key");
		AddEntry(list, items2?.Select((KeyModel18 keyModel1843) => keyModel1843.StableId), "stable id");
		AddEntry(list, items?.Select((DisplayNameItem displayNameIte44) => displayNameIte44.GetText4()), "token");
		return list;
	}

	private static void AddEntry(List<string> items, IEnumerable<string> items2, string text2)
	{
		if (items == null || items2 == null)
		{
			return;
		}
		foreach (string item in items2.Where((string value45) => !string.IsNullOrWhiteSpace(value45)).GroupBy((string value46) => value46, StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, string> grouping47) => grouping47.Count() > 1)
			.Select((IGrouping<string, string> grouping48) => grouping48.Key)
			.OrderBy((string value49) => value49, StringComparer.OrdinalIgnoreCase)
			.ToList())
		{
			items.Add("Duplicate " + text2 + ": " + item);
		}
	}

	private bool TryGetValueFileInfo(FileInfo fileInfo, out SettingsModel4 settingsModel4)
	{
		string fullName = fileInfo.FullName;
		long ticks = fileInfo.LastWriteTimeUtc.Ticks;
		long length = fileInfo.Length;
		lock (_syncRoot)
		{
			if (_cache.TryGetValue(fullName, out var value) && value.GetNumber() == 7 && value.GetNumber2() == ticks && value.Length == length)
			{
				SettingsModel4 settingsModel5 = new SettingsModel4();
				settingsModel5.SetText(fullName);
				settingsModel5.Settings = ResolveKeyModel182(value.Settings);
				settingsModel4 = settingsModel5;
				return true;
			}
		}
		settingsModel4 = null;
		return false;
	}

	private void ApplyFileInfo(FileInfo fileInfo, IReadOnlyList<KeyModel18> items)
	{
		string fullName = fileInfo.FullName;
		lock (_syncRoot)
		{
			Dictionary<string, LengthItem> cache = _cache;
			LengthItem lengthItem = new LengthItem();
			lengthItem.SetNumber(7);
			lengthItem.SetNumberInt64(fileInfo.LastWriteTimeUtc.Ticks);
			lengthItem.Length = fileInfo.Length;
			lengthItem.Settings = ResolveKeyModel182(items);
			cache[fullName] = lengthItem;
		}
	}

	private static List<KeyModel18> ResolveKeyModel182(IReadOnlyList<KeyModel18> items)
	{
		if (items != null && items.Count != 0)
		{
			return items.Select(delegate(KeyModel18 keyModel1850)
			{
				KeyModel18 obj = new KeyModel18
				{
					Key = keyModel1850.Key,
					Token = keyModel1850.Token,
					DisplayName = keyModel1850.DisplayName,
					UiDisplayName = keyModel1850.UiDisplayName,
					Description = keyModel1850.Description,
					Icon = keyModel1850.Icon,
					ContextSuffix = keyModel1850.ContextSuffix,
					DuplicateGroupKey = keyModel1850.DuplicateGroupKey,
					StableId = keyModel1850.StableId,
					BiosShownValue = keyModel1850.BiosShownValue,
					CurrentValue = keyModel1850.CurrentValue,
					HasKnownCurrentValue = keyModel1850.HasKnownCurrentValue,
					CurrentValueSource = keyModel1850.CurrentValueSource,
					BiosDefaultValue = keyModel1850.BiosDefaultValue,
					HasKnownBiosDefault = keyModel1850.HasKnownBiosDefault,
					OffsetRaw = keyModel1850.OffsetRaw,
					WidthRaw = keyModel1850.WidthRaw,
					FormSetTitle = keyModel1850.FormSetTitle,
					FormTitle = keyModel1850.FormTitle,
					Subtitle = keyModel1850.Subtitle,
					CategoryPath = keyModel1850.CategoryPath,
					CategoryNodePath = keyModel1850.CategoryNodePath,
					OrderIndex = keyModel1850.OrderIndex
				};
				List<string> allowedValues = keyModel1850.AllowedValues;
				List<string> list;
				if (allowedValues != null)
				{
					list = allowedValues.ToList();
					if (list != null)
					{
						goto IL_0135;
					}
				}
				list = new List<string>();
				goto IL_0135;
				IL_019e:
				Dictionary<string, string> dictionary;
				obj.ValueDisplayToRawMap = (Dictionary<string, string>)dictionary;
				Dictionary<string, string> valueRawToDisplayMap = keyModel1850.ValueRawToDisplayMap;
				Dictionary<string, string> dictionary2;
				if (valueRawToDisplayMap != null)
				{
					dictionary2 = valueRawToDisplayMap.ToDictionary((KeyValuePair<string, string> keyValuePair53) => keyValuePair53.Key, (KeyValuePair<string, string> keyValuePair54) => keyValuePair54.Value, StringComparer.OrdinalIgnoreCase);
					if (dictionary2 != null)
					{
						goto IL_0207;
					}
				}
				dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				goto IL_0207;
				IL_0207:
				obj.ValueRawToDisplayMap = dictionary2;
				return obj;
				IL_0135:
				obj.AllowedValues = list;
				Dictionary<string, string> valueDisplayToRawMap = keyModel1850.ValueDisplayToRawMap;
				if (valueDisplayToRawMap != null)
				{
					dictionary = valueDisplayToRawMap.ToDictionary((KeyValuePair<string, string> keyValuePair51) => keyValuePair51.Key, (KeyValuePair<string, string> keyValuePair52) => keyValuePair52.Value, StringComparer.OrdinalIgnoreCase);
					if (dictionary != null)
					{
						goto IL_019e;
					}
				}
				dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				goto IL_019e;
			}).ToList();
		}
		return new List<KeyModel18>();
	}
}
