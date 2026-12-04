using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

public sealed class IsActiveModel
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public IsActiveModel IsActiveModel;

		public KeyModel12 KeyModel12;

		public Dictionary<string, string> Cache;

		internal object Compute(IEnumerable<string> items6)
		{
			EffectModel value8;
			return (items6 ?? Enumerable.Empty<string>()).Select((string value7) => (!IsActiveModel._cache4.TryGetValue(value7, out value8)) ? ((object)value7) : ((object)new
			{
				Effect = value8.Effect,
				Status = value8.Status,
				Expression = value8.Expression,
				Program = value8.RawProgram.Select((SourceOffsetModel sourceOffsetMo84) => new { sourceOffsetMo84.Op, sourceOffsetMo84.RawData })
			}));
		}

		internal object ComputeString(string value7)
		{
			if (!IsActiveModel._cache4.TryGetValue(value7, out var value8))
			{
				return value7;
			}
			return new
			{
				Effect = value8.Effect,
				Status = value8.Status,
				Expression = value8.Expression,
				Program = value8.RawProgram.Select((SourceOffsetModel sourceOffsetMo84) => new { sourceOffsetMo84.Op, sourceOffsetMo84.RawData })
			};
		}

		internal bool IsValidKeyModel17(KeyModel17 keyModel178)
		{
			return keyModel178.FormSetKey == KeyModel12.Key;
		}

		internal bool IsValidKeyModel172(KeyModel17 keyModel179)
		{
			return keyModel179.FormSetKey == KeyModel12.Key;
		}

		internal bool IsValidKeyModel11(KeyModel11 keyModel1110)
		{
			return keyModel1110.FormSetKey == KeyModel12.Key;
		}

		internal bool IsValidKeyModel14(KeyModel14 keyModel1411)
		{
			return keyModel1411.FormSetKey == KeyModel12.Key;
		}

		internal BoosterX.Core.FormModel2<string, string, string, string, string, string, string, int?, string, string, string, bool, List<TextModel>, List<DefaultIdModel>, object> ResolveFormModel2(KeyModel14 keyModel1412)
		{
			string value;
			return new BoosterX.Core.FormModel2<string, string, string, string, string, string, string, int?, string, string, string, bool, List<TextModel>, List<DefaultIdModel>, object>(Cache.TryGetValue(keyModel1412.FormKey, out value) ? value : keyModel1412.FormKey, keyModel1412.QuestionId, keyModel1412.QuestionType, keyModel1412.Prompt, keyModel1412.Help, keyModel1412.VarStoreId, keyModel1412.VarStoreInfo, keyModel1412.WidthBits, keyModel1412.Min, keyModel1412.Max, keyModel1412.Step, keyModel1412.SchemaWritable, keyModel1412.Options, keyModel1412.Defaults, Compute(keyModel1412.ConditionIds));
		}

		internal bool IsValidKeyModel7(KeyModel7 keyModel713)
		{
			return keyModel713.FormSetKey == KeyModel12.Key;
		}

		internal BoosterX.Core.FormModel<string, string, string, string, string, object> ResolveFormModel(KeyModel7 keyModel714)
		{
			string value;
			return new BoosterX.Core.FormModel<string, string, string, string, string, object>(Cache.TryGetValue(keyModel714.SourceFormKey, out value) ? value : keyModel714.SourceFormKey, keyModel714.Prompt, keyModel714.TargetFormId, keyModel714.TargetQuestionId, keyModel714.TargetFormSetGuid, Compute(keyModel714.ConditionIds));
		}
	}

	internal sealed class SubEntry
	{
		private readonly Dictionary<string, List<KeyModel18>> _dictionary = new Dictionary<string, List<KeyModel18>>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, List<KeyModel18>> _dictionary2 = new Dictionary<string, List<KeyModel18>>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, KeyModel17> _dictionary3 = new Dictionary<string, KeyModel17>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, KeyModel12> _dictionary4 = new Dictionary<string, KeyModel12>(StringComparer.OrdinalIgnoreCase);

		public Dictionary<string, List<KeyModel18>> GetDictionary()
		{
			return _dictionary;
		}

		public Dictionary<string, List<KeyModel18>> GetDictionary2()
		{
			return _dictionary2;
		}

		public Dictionary<string, KeyModel17> GetDictionary3()
		{
			return _dictionary3;
		}

		public Dictionary<string, KeyModel12> GetDictionary4()
		{
			return _dictionary4;
		}
	}

	private sealed class SubEntry2
	{
		private readonly string _name;

		private readonly string _name2;

		private readonly string _name3;

		private readonly string _name4;

		private readonly string _name5;

		private readonly string _name6;

		private readonly string _name7;

		private readonly string _name8;

		private readonly int _count;

		private readonly string _name9;

		private readonly List<string> _list;

		private readonly Dictionary<string, string> _cache;

		private readonly Dictionary<string, string> _cache2;

		public SubEntry2(KeyModel18 keyModel18)
		{
			_name = keyModel18.DisplayName;
			_name2 = keyModel18.UiDisplayName;
			_name3 = keyModel18.Description;
			_name4 = keyModel18.FormSetTitle;
			_name5 = keyModel18.FormTitle;
			_name6 = keyModel18.Subtitle;
			_name7 = keyModel18.CategoryPath;
			_name8 = keyModel18.CategoryNodePath;
			_count = keyModel18.OrderIndex;
			_name9 = keyModel18.CurrentValue;
			List<string> allowedValues = keyModel18.AllowedValues;
			List<string> list;
			if (allowedValues != null)
			{
				list = allowedValues.ToList();
				if (list != null)
				{
					goto IL_009a;
				}
			}
			list = new List<string>();
			goto IL_009a;
			IL_0103:
			Dictionary<string, string> dictionary;
			_cache = (Dictionary<string, string>)dictionary;
			Dictionary<string, string> valueRawToDisplayMap = keyModel18.ValueRawToDisplayMap;
			Dictionary<string, string> dictionary2;
			if (valueRawToDisplayMap != null)
			{
				dictionary2 = valueRawToDisplayMap.ToDictionary((KeyValuePair<string, string> keyValuePair34) => keyValuePair34.Key, (KeyValuePair<string, string> keyValuePair35) => keyValuePair35.Value, StringComparer.OrdinalIgnoreCase);
				if (dictionary2 != null)
				{
					goto IL_016c;
				}
			}
			dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			goto IL_016c;
			IL_016c:
			_cache2 = dictionary2;
			return;
			IL_009a:
			_list = list;
			Dictionary<string, string> valueDisplayToRawMap = keyModel18.ValueDisplayToRawMap;
			if (valueDisplayToRawMap != null)
			{
				dictionary = valueDisplayToRawMap.ToDictionary((KeyValuePair<string, string> keyValuePair32) => keyValuePair32.Key, (KeyValuePair<string, string> keyValuePair33) => keyValuePair33.Value, StringComparer.OrdinalIgnoreCase);
				if (dictionary != null)
				{
					goto IL_0103;
				}
			}
			dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			goto IL_0103;
		}

		public void ApplyKeyModel18(KeyModel18 keyModel18)
		{
			keyModel18.DisplayName = _name;
			keyModel18.UiDisplayName = _name2;
			keyModel18.Description = _name3;
			keyModel18.FormSetTitle = _name4;
			keyModel18.FormTitle = _name5;
			keyModel18.Subtitle = _name6;
			keyModel18.CategoryPath = _name7;
			keyModel18.CategoryNodePath = _name8;
			keyModel18.OrderIndex = _count;
			keyModel18.CurrentValue = _name9;
			keyModel18.AllowedValues = _list.ToList();
			keyModel18.ValueDisplayToRawMap = _cache.ToDictionary((KeyValuePair<string, string> keyValuePair36) => keyValuePair36.Key, (KeyValuePair<string, string> keyValuePair37) => keyValuePair37.Value, StringComparer.OrdinalIgnoreCase);
			keyModel18.ValueRawToDisplayMap = _cache2.ToDictionary((KeyValuePair<string, string> keyValuePair38) => keyValuePair38.Key, (KeyValuePair<string, string> keyValuePair39) => keyValuePair39.Value, StringComparer.OrdinalIgnoreCase);
		}
	}

	internal sealed class StatusItem
	{
		private KeyModel18 _keyModel18;

		private double _amount;

		public string Status { get; set; } = string.Empty;


		public KeyModel18 GetKeyModel18()
		{
			return _keyModel18;
		}

		public void SetKeyModel18(KeyModel18 keyModel18)
		{
			_keyModel18 = keyModel18;
		}

		public double GetAmount()
		{
			return _amount;
		}

		public void SetAmount(double value)
		{
			_amount = value;
		}
	}

	internal readonly struct NumberEntry
	{
		private readonly bool _flag;

		private readonly string _text;

		public ulong? Number { get; }

		private NumberEntry(bool enabled, string text, ulong? count2)
		{
			_flag = enabled;
			_text = text;
			Number = count2;
		}

		public static NumberEntry GetInstance()
		{
			return new NumberEntry(enabled: false, string.Empty, null);
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public string GetText()
		{
			return _text;
		}

		public static NumberEntry Create(string value)
		{
			ulong count;
			if (!string.IsNullOrWhiteSpace(value))
			{
				return new NumberEntry(enabled: true, IsAlphanumeric(value), TryGetValue(value, out count) ? new ulong?(count) : null);
			}
			return GetInstance();
		}

		public static NumberEntry CreateBoolean(bool enabled)
		{
			return new NumberEntry(enabled: true, enabled ? "true" : "false", (ulong)(enabled ? 1 : 0));
		}

		public bool Validate()
		{
			if (!Number.HasValue)
			{
				return !string.IsNullOrWhiteSpace(GetText());
			}
			return Number.Value > 0L;
		}
	}

	private static readonly Regex _regex = new Regex("\\x1B(?:\\{[^#\\r\\n]*#|\\[[0-9;?]*[A-Za-z])", RegexOptions.Compiled);

	private SchemaVersionModel5 _isActive;

	private readonly Dictionary<string, KeyModel18> _cache = new Dictionary<string, KeyModel18>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<KeyModel18, SubEntry2> _cache2 = new Dictionary<KeyModel18, SubEntry2>();

	private readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, KeyModel7> _cache3 = new Dictionary<string, KeyModel7>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, EffectModel> _cache4 = new Dictionary<string, EffectModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, KeyModel14> _cache5 = new Dictionary<string, KeyModel14>(StringComparer.OrdinalIgnoreCase);

	public bool IsActive => _isActive != null;

	public CoreController8 ResolveCoreController8(SchemaVersionModel5 schemaVersionModel5, IList<KeyModel18> items)
	{
		_isActive = schemaVersionModel5 ?? throw new ArgumentNullException("schema");
		_cache4 = schemaVersionModel5.Conditions.ToDictionary((EffectModel effectModel59) => effectModel59.Id, StringComparer.OrdinalIgnoreCase);
		_cache5 = schemaVersionModel5.Questions.GroupBy((KeyModel14 keyModel1460) => FormatTextKeyModel14(keyModel1460, keyModel1460.QuestionId), StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, KeyModel14> grouping61) => grouping61.Key, (IGrouping<string, KeyModel14> grouping62) => grouping62.First(), StringComparer.OrdinalIgnoreCase);
		_cache.Clear();
		__set.Clear();
		foreach (KeyValuePair<KeyModel18, SubEntry2> item in _cache2)
		{
			if (items.Contains(item.Key))
			{
				item.Value.ApplyKeyModel18(item.Key);
			}
		}
		for (int num = items.Count - 1; num >= 0; num--)
		{
			if (items[num].IsSchemaSynthetic)
			{
				items.RemoveAt(num);
			}
		}
		List<KeyModel18> list = items.ToList();
		_cache2.Clear();
		foreach (KeyModel18 item2 in list)
		{
			ApplyKeyModel182(item2);
			_cache2[item2] = new SubEntry2(item2);
		}
		HashSet<KeyModel18> _set = new HashSet<KeyModel18>();
		SubEntry subEntry = ResolveSubEntry(list, schemaVersionModel5);
		CoreController8 coreController = new CoreController8();
		coreController.SetNumber(schemaVersionModel5.Questions.Count);
		CoreController8 coreController2 = coreController;
		foreach (KeyModel14 keyModel17167 in schemaVersionModel5.Questions.OrderBy((KeyModel14 keyModel1463) => keyModel1463.Order))
		{
			if (string.IsNullOrWhiteSpace(NormalizeText(keyModel17167.Prompt)))
			{
				int number = coreController2.GetNumber6();
				coreController2.SetNumber5(number + 1);
				continue;
			}
			StatusItem statusItem = ResolveStatusItem(keyModel17167, subEntry, _set);
			if (statusItem.Status == "matched")
			{
				KeyModel18 keyModel17168 = statusItem.GetKeyModel18();
				if (_set.Contains(keyModel17168))
				{
					keyModel17168 = ResolveKeyModel183(keyModel17168);
					keyModel17168.IsSchemaSynthetic = true;
					items.Add(keyModel17168);
				}
				_set.Add(statusItem.GetKeyModel18());
				ApplyKeyModel18(keyModel17168, keyModel17167, statusItem.GetAmount());
				_cache[keyModel17167.Key] = keyModel17168;
				int number = coreController2.GetNumber2();
				coreController2.SetNumberInt32(number + 1);
				continue;
			}
			KeyModel18 keyModel17169 = ResolveKeyModel18KeyModel14(keyModel17167, statusItem.Status);
			keyModel17169.FormTitle = NormalizeText(_isActive.Forms.FirstOrDefault((KeyModel17 keyModel17166) => keyModel17166.Key == keyModel17167.FormKey)?.Title);
			keyModel17169.FormSetTitle = NormalizeText(_isActive.FormSets.FirstOrDefault((KeyModel12 keyModel12167) => keyModel12167.Key == keyModel17167.FormSetKey)?.Title);
			items.Add(keyModel17169);
			_cache[keyModel17167.Key] = keyModel17169;
			if (statusItem.Status == "ambiguous")
			{
				int number = coreController2.GetNumber5();
				coreController2.SetNumber4(number + 1);
			}
			else
			{
				int number = coreController2.GetNumber6();
				coreController2.SetNumber5(number + 1);
			}
		}
		foreach (KeyModel18 item3 in list.Where((KeyModel18 keyModel1816) => !_set.Contains(keyModel1816)))
		{
			item3.SchemaMatchStatus = "scewinOnly";
			item3.SchemaToolTip = LocalizationService.GetString("BiosSchemaScewinOnlyToolTip");
			item3.CategoryPath = "schema/scewin-only";
			item3.CategoryNodePath = string.Empty;
			int number = coreController2.GetNumber7();
			coreController2.SetNumber6(number + 1);
		}
		coreController2.SetNumber2(_set.Count);
		coreController2.SetNumber3(list.Count);
		ResetState2();
		AddEntry();
		return coreController2;
	}

	public bool ContainsItem(KeyModel18 keyModel18)
	{
		if (keyModel18 != null && string.Equals(keyModel18.SchemaMatchStatus, "matched", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(keyModel18.SchemaQuestionKey))
		{
			return __set.Contains(keyModel18.SchemaQuestionKey);
		}
		return false;
	}

	public IReadOnlyList<KeyModel18> ResolveKeyModel18(IEnumerable<KeyModel18> items)
	{
		return items.Where(ContainsItem).GroupBy((KeyModel18 keyModel1864) => keyModel1864.Key, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, KeyModel18> grouping65) => grouping65.OrderByDescending((KeyModel18 keyModel1866) => keyModel1866.IsSchemaVisible).ThenByDescending((KeyModel18 keyModel1867) => keyModel1867.IsSchemaEditable).ThenByDescending((KeyModel18 keyModel1868) => keyModel1868.SchemaMatchConfidence)
			.ThenBy((KeyModel18 keyModel1869) => keyModel1869.IsSchemaSynthetic)
			.ThenBy((KeyModel18 keyModel1870) => keyModel1870.OrderIndex)
			.First())
			.ToList();
	}

	public IReadOnlyList<KeyModel18> ResolveKeyModel182(IEnumerable<KeyModel18> items)
	{
		return items.Where(ContainsItemKeyModel18).GroupBy((KeyModel18 keyModel1871) => keyModel1871.Key, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, KeyModel18> grouping72) => grouping72.OrderByDescending((KeyModel18 keyModel1873) => keyModel1873.IsSchemaVisible).ThenByDescending((KeyModel18 keyModel1874) => keyModel1874.SchemaMatchConfidence).First())
			.ToList();
	}

	public void CleanupResources()
	{
		if (_isActive == null)
		{
			return;
		}
		foreach (KeyModel14 question in _isActive.Questions)
		{
			if (_cache.TryGetValue(question.Key, out var value))
			{
				value.CategoryPath = question.FormKey;
				value.CategoryNodePath = string.Empty;
			}
		}
		foreach (KeyModel18 item in _cache2.Keys.Where((KeyModel18 keyModel1875) => keyModel1875.SchemaMatchStatus == "scewinOnly"))
		{
			item.CategoryPath = "schema/scewin-only";
			item.CategoryNodePath = string.Empty;
		}
	}

	public void ResetState(IList<KeyModel18> items)
	{
		_isActive = null;
		_cache.Clear();
		__set.Clear();
		_cache3.Clear();
		_cache4.Clear();
		_cache5.Clear();
		foreach (KeyValuePair<KeyModel18, SubEntry2> item in _cache2)
		{
			if (items.Contains(item.Key))
			{
				item.Value.ApplyKeyModel18(item.Key);
			}
		}
		_cache2.Clear();
		for (int num = items.Count - 1; num >= 0; num--)
		{
			if (items[num].IsSchemaSynthetic)
			{
				items.RemoveAt(num);
			}
			else
			{
				ApplyKeyModel182(items[num]);
			}
		}
	}

	public void AddEntry()
	{
		if (_isActive == null)
		{
			return;
		}
		Dictionary<string, EffectModel> cache = _cache4;
		Dictionary<string, KeyModel17> dictionary = _isActive.Forms.ToDictionary((KeyModel17 keyModel1776) => keyModel1776.Key, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, KeyModel12> dictionary2 = _isActive.FormSets.ToDictionary((KeyModel12 keyModel1277) => keyModel1277.Key, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary3 = ResolveDictionary(dictionary, dictionary2);
		ResolveDictionary2(dictionary3, dictionary, dictionary2);
		foreach (KeyModel14 question in _isActive.Questions)
		{
			if (!_cache.TryGetValue(question.Key, out var value))
			{
				continue;
			}
			bool flag = true;
			bool flag2 = question.SchemaWritable && value.SchemaMatchStatus == "matched" && __set.Contains(question.Key);
			bool flag3 = false;
			bool flag4 = false;
			List<(IEnumerable<string>, KeyModel14, bool)> list = new List<(IEnumerable<string>, KeyModel14, bool)> { (question.ConditionIds, question, true) };
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string text = question.FormKey;
			string value2;
			while (hashSet.Add(text) && dictionary3.TryGetValue(text, out value2))
			{
				if (_cache3.TryGetValue(text, out var value3))
				{
					list.Add((value3.ConditionIds, CreateKeyModel14(value3), false));
				}
				text = value2;
			}
			foreach (var item in list)
			{
				foreach (string item2 in item.Item1 ?? Enumerable.Empty<string>())
				{
					if (cache.TryGetValue(item2, out var value4) && string.Equals(value4.Status, "supported", StringComparison.OrdinalIgnoreCase) && value4.Expression != null)
					{
						bool? flag5 = ResolveBoolean(value4.Expression, item.Item2);
						if (!flag5.HasValue)
						{
							flag3 |= item.Item3;
							flag4 |= !item.Item3;
						}
						else if (flag5.Value)
						{
							if (string.Equals(value4.Effect, "suppressWhenTrue", StringComparison.OrdinalIgnoreCase))
							{
								flag = false;
							}
							else
							{
								flag2 = false;
							}
						}
					}
					else
					{
						flag3 |= item.Item3;
						flag4 |= !item.Item3;
					}
				}
			}
			if (value.SchemaMatchStatus != "matched")
			{
				value.SchemaToolTip = LocalizationService.GetString((value.SchemaMatchStatus == "ambiguous") ? "BiosSchemaAmbiguousToolTip" : "BiosSchemaNoScewinMatchToolTip");
			}
			else if (flag3)
			{
				flag2 = false;
				value.SchemaToolTip = LocalizationService.GetString("BiosSchemaUnknownConditionToolTip");
			}
			else if (!flag)
			{
				value.SchemaToolTip = LocalizationService.GetString("BiosSchemaHiddenConditionToolTip");
			}
			else if (!flag2)
			{
				value.SchemaToolTip = LocalizationService.GetString("BiosSchemaDisabledConditionToolTip");
			}
			else
			{
				value.SchemaToolTip = (flag4 ? LocalizationService.GetString("BiosSchemaNavigationConditionUnknown") : string.Empty);
			}
			value.IsSchemaVisible = flag;
			value.IsSchemaEditable = flag2;
		}
	}

	private void ResetState2()
	{
		__set.Clear();
		if (_isActive == null)
		{
			return;
		}
		Dictionary<string, List<KeyModel14>> cache = _isActive.Questions.GroupBy((KeyModel14 keyModel1478) => keyModel1478.FormSetKey, StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, KeyModel14> grouping79) => grouping79.Key, (IGrouping<string, KeyModel14> grouping80) => grouping80.ToList(), StringComparer.OrdinalIgnoreCase);
		foreach (IGrouping<string, KeyModel12> item in _isActive.FormSets.GroupBy((KeyModel12 keyModel1281) => (!string.IsNullOrWhiteSpace(keyModel1281.Title)) ? IsAlphanumeric(keyModel1281.Title) : keyModel1281.Key, StringComparer.OrdinalIgnoreCase))
		{
			List<KeyModel12> list = item.GroupBy(SerializeJson, StringComparer.Ordinal).Select((IGrouping<string, KeyModel12> grouping187) => grouping187.OrderByDescending((KeyModel12 keyModel12188) => CreateInt32(keyModel12188.Key, cache)).ThenBy((KeyModel12 keyModel1282) => keyModel1282.Order).First()).OrderByDescending((KeyModel12 keyModel12189) => CreateInt32(keyModel12189.Key, cache))
				.ThenByDescending((KeyModel12 keyModel12190) => CreateDouble(keyModel12190.Key, cache))
				.ThenBy((KeyModel12 keyModel1283) => keyModel1283.Order)
				.ToList();
			if ((Matches(list[0].Title, "AMD CBS") || Matches(list[0].Title, "AMD Overclocking")) && list.Count > 1 && CreateInt32(list[0].Key, cache) > CreateInt32(list[1].Key, cache))
			{
				list = list.Take(1).ToList();
			}
			foreach (KeyModel12 item2 in list)
			{
				if (!cache.TryGetValue(item2.Key, out var value))
				{
					continue;
				}
				foreach (KeyModel14 item3 in value)
				{
					__set.Add(item3.Key);
				}
			}
		}
	}

	private string SerializeJson(KeyModel12 keyModel12)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.IsActiveModel = this;
		closure0.KeyModel12 = keyModel12;
		closure0.Cache = _isActive.Forms.Where((KeyModel17 keyModel178) => keyModel178.FormSetKey == closure0.KeyModel12.Key).ToDictionary((KeyModel17 keyModel1785) => keyModel1785.Key, (KeyModel17 keyModel1786) => keyModel1786.FormId, StringComparer.OrdinalIgnoreCase);
		string value2;
		string value;
		return JsonConvert.SerializeObject2(new
		{
			Identity = (string.IsNullOrWhiteSpace(closure0.KeyModel12.Guid) ? closure0.KeyModel12.Key : closure0.KeyModel12.Guid),
			Title = closure0.KeyModel12.Title,
			Help = closure0.KeyModel12.Help,
			Forms = _isActive.Forms.Where((KeyModel17 keyModel179) => keyModel179.FormSetKey == closure0.KeyModel12.Key).Select((KeyModel17 keyModel1787) => new { keyModel1787.FormId, keyModel1787.Title }),
			Stores = _isActive.VarStores.Where((KeyModel11 keyModel1110) => keyModel1110.FormSetKey == closure0.KeyModel12.Key).Select((KeyModel11 keyModel1188) => new { keyModel1188.VarStoreId, keyModel1188.Kind, keyModel1188.Guid, keyModel1188.Name, keyModel1188.SizeBytes }),
			Questions = _isActive.Questions.Where((KeyModel14 keyModel1411) => keyModel1411.FormSetKey == closure0.KeyModel12.Key).Select((KeyModel14 keyModel1412) => new BoosterX.Core.FormModel2<string, string, string, string, string, string, string, int?, string, string, string, bool, List<TextModel>, List<DefaultIdModel>, object>(closure0.Cache.TryGetValue(keyModel1412.FormKey, out value2) ? value2 : keyModel1412.FormKey, keyModel1412.QuestionId, keyModel1412.QuestionType, keyModel1412.Prompt, keyModel1412.Help, keyModel1412.VarStoreId, keyModel1412.VarStoreInfo, keyModel1412.WidthBits, keyModel1412.Min, keyModel1412.Max, keyModel1412.Step, keyModel1412.SchemaWritable, keyModel1412.Options, keyModel1412.Defaults, closure0.Compute(keyModel1412.ConditionIds))),
			References = _isActive.References.Where((KeyModel7 keyModel713) => keyModel713.FormSetKey == closure0.KeyModel12.Key).Select((KeyModel7 keyModel714) => new BoosterX.Core.FormModel<string, string, string, string, string, object>(closure0.Cache.TryGetValue(keyModel714.SourceFormKey, out value) ? value : keyModel714.SourceFormKey, keyModel714.Prompt, keyModel714.TargetFormId, keyModel714.TargetQuestionId, keyModel714.TargetFormSetGuid, closure0.Compute(keyModel714.ConditionIds)))
		});
	}

	private int CreateInt32(string value, IReadOnlyDictionary<string, List<KeyModel14>> map)
	{
		if (!map.TryGetValue(value, out var value2))
		{
			return 0;
		}
		return value2.Count(MatchesKeyModel14);
	}

	private double CreateDouble(string value, IReadOnlyDictionary<string, List<KeyModel14>> map)
	{
		if (!map.TryGetValue(value, out var value2))
		{
			return 0.0;
		}
		return ((IEnumerable<KeyModel14>)value2).Sum((Func<KeyModel14, double>)CalculateValue4);
	}

	public ParentIdModelManager ResolveParentIdModelManager(IReadOnlyList<KeyModel18> items)
	{
		ParentIdModelManager parentIdModelManager = new ParentIdModelManager();
		if (_isActive == null)
		{
			return parentIdModelManager;
		}
		CleanupResources();
		List<KeyModel18> list3 = items.Where((KeyModel18 keyModel1889) => keyModel1889.IsSchemaVisible).ToList();
		ParentIdModel item = ResolveParentIdModel(parentIdModelManager, new ParentIdModel
		{
			Id = "__all__",
			FullPath = "__all__",
			Title = LocalizationService.GetString("BiosCategoryAllSettings"),
			Icon = "TuneVariant",
			NodeType = "All",
			SettingsCount = list3.Count
		});
		parentIdModelManager.GetList().Add(item);
		Dictionary<string, KeyModel17> cache3 = _isActive.Forms.ToDictionary((KeyModel17 keyModel1790) => keyModel1790.Key, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, KeyModel12> cache2 = _isActive.FormSets.ToDictionary((KeyModel12 keyModel1291) => keyModel1291.Key, StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> cache = ResolveDictionary(cache3, cache2);
		Dictionary<string, int> cache5 = ResolveDictionary2(cache, cache3, cache2);
		HashSet<string> _set2 = list3.Select((KeyModel18 keyModel1892) => keyModel1892.CategoryPath).Where(cache3.ContainsKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
		Queue<string> queue = new Queue<string>(_set2);
		while (queue.Count > 0)
		{
			string key = queue.Dequeue();
			if (cache.TryGetValue(key, out var value157) && cache3.ContainsKey(value157) && _set2.Add(value157))
			{
				queue.Enqueue(value157);
			}
		}
		HashSet<string> _set = _set2.Where(delegate(string value153)
		{
			if (cache.TryGetValue(value153, out var value165))
			{
				if (cache2.TryGetValue(value165, out var value166) && Matches(cache3[value153].Title, value166.Title))
				{
					return true;
				}
				if (cache3.TryGetValue(value165, out var value167))
				{
					return Matches(cache3[value153].Title, value167.Title);
				}
				return false;
			}
			return false;
		}).ToHashSet(StringComparer.OrdinalIgnoreCase);
		_set.UnionWith(ResolveString(cache3, cache2).Where(_set2.Contains));
		Dictionary<string, string> cache4 = _set2.ToDictionary((string value93) => value93, (string value154) => FormatText(value154, cache, _set), StringComparer.OrdinalIgnoreCase);
		Dictionary<string, List<string>> dictionary = _set.GroupBy((string value155) => cache4[value155], StringComparer.OrdinalIgnoreCase).ToDictionary((IGrouping<string, string> grouping94) => grouping94.Key, (IGrouping<string, string> grouping95) => grouping95.ToList(), StringComparer.OrdinalIgnoreCase);
		HashSet<string> _set3 = _set2.Select((string value156) => FormatTextString(value156, cache4, cache3, cache2)).Where((string value96) => !string.IsNullOrWhiteSpace(value96)).ToHashSet(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, int> dictionary2 = cache4.Where((KeyValuePair<string, string> keyValuePair157) => _set2.Contains(keyValuePair157.Key) && !_set.Contains(keyValuePair157.Key)).Select((KeyValuePair<string, string> keyValuePair97) => keyValuePair97.Value).Where(cache3.ContainsKey)
			.GroupBy((string value98) => value98, StringComparer.OrdinalIgnoreCase)
			.ToDictionary((IGrouping<string, string> grouping99) => grouping99.Key, (IGrouping<string, string> grouping100) => grouping100.Count(), StringComparer.OrdinalIgnoreCase);
		foreach (KeyModel12 item4 in _isActive.FormSets.Where((KeyModel12 keyModel12158) => _set3.Contains(keyModel12158.Key)).OrderBy((KeyModel12 keyModel12101) => keyModel12101.Order))
		{
			ParentIdModel item2 = ResolveParentIdModel(parentIdModelManager, new ParentIdModel
			{
				Id = item4.Key,
				FullPath = item4.Key,
				Title = FormatText2(item4.Title, LocalizationService.GetString("BiosSchemaDefaultFormSet")),
				Icon = "CogSync",
				NodeType = "CustomGroup",
				Level = 0
			});
			parentIdModelManager.GetList().Add(item2);
		}
		foreach (KeyModel17 item5 in _isActive.Forms.Where((KeyModel17 keyModel17159) => _set2.Contains(keyModel17159.Key) && !_set.Contains(keyModel17159.Key)).OrderBy((KeyModel17 keyModel17102) => keyModel17102.Order))
		{
			string value158;
			string parentId = (cache4.TryGetValue(item5.Key, out value158) ? value158 : item5.FormSetKey);
			ResolveParentIdModel(parentIdModelManager, new ParentIdModel
			{
				Id = item5.Key,
				ParentId = parentId,
				FullPath = item5.Key,
				Title = FormatText2(item5.Title, LocalizationService.GetString("BiosSchemaUnnamedForm")),
				Icon = (dictionary2.ContainsKey(item5.Key) ? "FolderOutline" : "ListBox"),
				NodeType = (dictionary2.ContainsKey(item5.Key) ? "CustomGroup" : "Form"),
				Level = 1
			});
		}
		foreach (KeyModel17 item6 in _isActive.Forms.Where((KeyModel17 keyModel17160) => _set2.Contains(keyModel17160.Key) && !_set.Contains(keyModel17160.Key)).OrderBy((KeyModel17 keyModel17103) => keyModel17103.Order))
		{
			ParentIdModel parentIdModel165 = parentIdModelManager.GetDictionary()[item6.Key];
			if (parentIdModelManager.GetDictionary().TryGetValue(parentIdModel165.ParentId, out var value159))
			{
				value159.Children.Add(parentIdModel165);
			}
			else
			{
				parentIdModelManager.GetList().Add(parentIdModel165);
			}
		}
		if (list3.Any((KeyModel18 keyModel18104) => keyModel18104.SchemaMatchStatus == "scewinOnly"))
		{
			ParentIdModel item3 = ResolveParentIdModel(parentIdModelManager, new ParentIdModel
			{
				Id = "schema/scewin-only",
				FullPath = "schema/scewin-only",
				Title = LocalizationService.GetString("BiosSchemaScewinOnlyCategory"),
				Icon = "DatabaseOutline",
				NodeType = "CustomGroup",
				Level = 0
			});
			parentIdModelManager.GetList().Add(item3);
		}
		foreach (ParentIdModel item7 in parentIdModelManager.GetList().Where((ParentIdModel parentIdModel105) => Matches(parentIdModel105.Title, "Setup") && parentIdModel105.Children.Count > 0).ToList())
		{
			int index = parentIdModelManager.GetList().IndexOf(item7);
			parentIdModelManager.GetList().RemoveAt(index);
			int value164;
			foreach (ParentIdModel item8 in item7.Children.OrderBy((ParentIdModel parentIdModel161) => (!cache5.TryGetValue(parentIdModel161.FullPath, out value164)) ? int.MaxValue : value164))
			{
				item8.ParentId = string.Empty;
				parentIdModelManager.GetList().Insert(index++, item8);
			}
			item7.Children.Clear();
			if (dictionary.TryGetValue(item7.FullPath, out var list2) && list3.Any((KeyModel18 keyModel1848) => list2.Contains(keyModel1848.CategoryPath)))
			{
				parentIdModelManager.GetList().Add(item7);
			}
			else
			{
				parentIdModelManager.GetDictionary().Remove(item7.FullPath);
			}
		}
		if (cache5.Count > 0)
		{
			ParentIdModel parentIdModel166 = parentIdModelManager.GetList().FirstOrDefault((ParentIdModel parentIdModel162) => cache5.ContainsKey(parentIdModel162.FullPath) && Matches(parentIdModel162.Title, "Advanced"));
			if (parentIdModel166 != null && _isActive.Questions.Any((KeyModel14 keyModel14106) => Matches(keyModel14106.Prompt, "Active Page on Entry")))
			{
				foreach (ParentIdModel item9 in parentIdModelManager.GetList().Where((ParentIdModel parentIdModel107) => Matches(parentIdModel107.Title, "AMD Overclocking")).ToList())
				{
					parentIdModelManager.GetList().Remove(item9);
					item9.ParentId = parentIdModel166.FullPath;
					parentIdModel166.Children.Add(item9);
					parentIdModel166.NodeType = "CustomGroup";
				}
			}
			List<ParentIdModel> list4 = parentIdModelManager.GetList().Where((ParentIdModel parentIdModel163) => parentIdModel163.NodeType != "All" && parentIdModel163.FullPath != "schema/scewin-only" && !cache5.ContainsKey(parentIdModel163.FullPath)).ToList();
			if (list4.Count > 0)
			{
				ParentIdModel parentIdModel167 = ResolveParentIdModel(parentIdModelManager, new ParentIdModel
				{
					Id = "schema/other-sections",
					FullPath = "schema/other-sections",
					Title = LocalizationService.GetString("BiosSchemaOtherSections"),
					Icon = "FolderOutline",
					NodeType = "CustomGroup"
				});
				foreach (ParentIdModel item10 in list4)
				{
					parentIdModelManager.GetList().Remove(item10);
					item10.ParentId = parentIdModel167.FullPath;
					parentIdModel167.Children.Add(item10);
				}
				parentIdModelManager.GetList().Add(parentIdModel167);
			}
			parentIdModelManager.SetList(parentIdModelManager.GetList().OrderBy((ParentIdModel parentIdModel164) => (!(parentIdModel164.NodeType == "All")) ? ((!cache5.TryGetValue(parentIdModel164.FullPath, out var value163)) ? int.MaxValue : value163) : (-1)).ToList());
		}
		Queue<ParentIdModel> queue2 = new Queue<ParentIdModel>(parentIdModelManager.GetList());
		while (queue2.Count > 0)
		{
			ParentIdModel parentIdModel168 = queue2.Dequeue();
			foreach (ParentIdModel child in parentIdModel168.Children)
			{
				child.Level = parentIdModel168.Level + 1;
				queue2.Enqueue(child);
			}
		}
		CleanupResourcesParentIdModel(parentIdModelManager.GetList());
		foreach (ParentIdModel value168 in parentIdModelManager.GetDictionary().Values)
		{
			List<string> list = ResolveStringParentIdModel(value168, cache3, parentIdModelManager.GetDictionary(), dictionary);
			parentIdModelManager.GetDictionary4()[value168.FullPath] = list;
			List<string> list5 = new List<string>();
			if (cache3.ContainsKey(value168.FullPath) || value168.FullPath == "schema/scewin-only")
			{
				list5.Add(value168.FullPath);
			}
			if (dictionary.TryGetValue(value168.FullPath, out var value160))
			{
				list5.AddRange(value160);
			}
			parentIdModelManager.GetDictionary2()[value168.FullPath] = list5;
			value168.SettingsCount = list3.Count((KeyModel18 keyModel1829) => list.Contains(keyModel1829.CategoryPath, StringComparer.OrdinalIgnoreCase));
		}
		foreach (KeyModel18 item11 in list3)
		{
			if (cache3.TryGetValue(item11.CategoryPath, out var value161))
			{
				string text = (_set.Contains(value161.Key) ? cache4[value161.Key] : value161.Key);
				item11.CategoryNodePath = ((!parentIdModelManager.GetDictionary().TryGetValue(text, out var value162)) ? string.Empty : (_set.Contains(value161.Key) ? value162.FullPath : value162.ParentId));
				parentIdModelManager.GetDictionary3()[value161.Key] = text;
				parentIdModelManager.GetDictionary5()[value161.Key] = item11.CategoryNodePath;
			}
		}
		return parentIdModelManager;
	}

	private Dictionary<string, string> ResolveDictionary(IReadOnlyDictionary<string, KeyModel17> map, IReadOnlyDictionary<string, KeyModel12> map2)
	{
		_cache3.Clear();
		Dictionary<string, string> dictionary = map.Values.ToDictionary((KeyModel17 keyModel17108) => keyModel17108.Key, (KeyModel17 keyModel17109) => keyModel17109.FormSetKey, StringComparer.OrdinalIgnoreCase);
		foreach (KeyModel7 item in _isActive.References.OrderBy(CalculateValueKeyModel7).ThenBy((KeyModel7 keyModel7110) => keyModel7110.Order))
		{
			if (!string.IsNullOrWhiteSpace(item.SourceFormKey) && map.ContainsKey(item.SourceFormKey) && !string.IsNullOrWhiteSpace(item.TargetFormId) && (!TryGetValueString(item.TargetQuestionId, out var count) || count == 0L))
			{
				KeyModel17 keyModel17110 = ResolveKeyModel17(item, map, map2);
				if (keyModel17110 != null && !Validate(keyModel17110.Key, item.SourceFormKey, dictionary))
				{
					dictionary[keyModel17110.Key] = item.SourceFormKey;
					_cache3[keyModel17110.Key] = item;
				}
			}
		}
		return dictionary;
	}

	private int CalculateValue(KeyModel7 keyModel7)
	{
		int num = 2;
		IEnumerable<string> conditionIds = keyModel7.ConditionIds;
		foreach (string item in conditionIds ?? Enumerable.Empty<string>())
		{
			_cache4.TryGetValue(item, out var value);
			if (!(value?.Status != "supported") && value.Expression != null)
			{
				bool? flag = ResolveBoolean(value.Expression, CreateKeyModel14(keyModel7));
				if (flag.GetValueOrDefault())
				{
					return 0;
				}
				if (!flag.HasValue)
				{
					num = Math.Min(num, 1);
				}
			}
			else
			{
				num = Math.Min(num, 1);
			}
		}
		return num;
	}

	private static KeyModel14 CreateKeyModel14(KeyModel7 keyModel7)
	{
		return new KeyModel14
		{
			PackageIndex = keyModel7.PackageIndex,
			FormSetKey = keyModel7.FormSetKey,
			FormKey = keyModel7.SourceFormKey
		};
	}

	private Dictionary<string, int> ResolveDictionary2(Dictionary<string, string> map, IReadOnlyDictionary<string, KeyModel17> map2, IReadOnlyDictionary<string, KeyModel12> map3)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		KeyModel14 keyModel17186 = _isActive.Questions.FirstOrDefault((KeyModel14 keyModel14111) => Matches(keyModel14111.Prompt, "Active Page on Entry") && keyModel14111.Options.Count >= 4);
		if (keyModel17186 == null)
		{
			KeyModel12 value2;
			foreach (KeyModel17 keyModel17190 in map2.Values.Where((KeyModel17 keyModel17174) => Matches(keyModel17174.Title, "Setup") && map3.TryGetValue(keyModel17174.FormSetKey, out value2) && Matches(value2.Title, "Setup")))
			{
				List<KeyModel17> list = _isActive.References.Where((KeyModel7 keyModel721) => keyModel721.SourceFormKey == keyModel17190.Key).OrderBy((KeyModel7 keyModel7112) => keyModel7112.Order).Select((KeyModel7 keyModel7175) => ResolveKeyModel17(keyModel7175, map2, map3))
					.Where((KeyModel17 keyModel1722) => keyModel1722 != null && keyModel1722.Key != keyModel17190.Key)
					.GroupBy((KeyModel17 keyModel17113) => keyModel17113.Key)
					.Select((IGrouping<string, KeyModel17> grouping114) => grouping114.First())
					.ToList();
				if (list.Count >= 4)
				{
					KeyModel17 keyModel17189 = list.FirstOrDefault((KeyModel17 keyModel17115) => Matches(keyModel17115.Title, "Settings"));
					if (keyModel17189 != null && list.Any((KeyModel17 keyModel17116) => Matches(keyModel17116.Title, "Overclocking")) && list.Any((KeyModel17 keyModel17117) => Matches(keyModel17117.Title, "M-Flash")) && list.Any((KeyModel17 keyModel17118) => Matches(keyModel17118.Title, "OC Profiles")))
					{
						KeyModel17 keyModel17188 = list.First((KeyModel17 keyModel17119) => Matches(keyModel17119.Title, "Overclocking"));
						list = list.Where((KeyModel17 keyModel1753) => keyModel1753 == keyModel17189 || keyModel1753 == keyModel17188 || Matches(keyModel1753.Title, "M-Flash") || Matches(keyModel1753.Title, "OC Profiles")).ToList();
						List<KeyModel17> list2 = map2.Values.Where((KeyModel17 keyModel1754) => keyModel1754.FormSetKey == keyModel17190.FormSetKey && keyModel1754.Order > keyModel17189.Order && keyModel1754.Order < keyModel17188.Order && Matches(keyModel1754.Title, "Security")).ToList();
						if (list2.Count == 1 && map[list2[0].Key] == keyModel17190.FormSetKey)
						{
							map[list2[0].Key] = keyModel17189.Key;
						}
					}
					else
					{
						KeyModel17 keyModel17187 = map2.Values.FirstOrDefault((KeyModel17 keyModel1723) => keyModel1723.FormSetKey == keyModel17190.FormSetKey && Matches(keyModel1723.Title, "M.I.T."));
						if (keyModel17187 != null && list.Any((KeyModel17 keyModel17120) => Matches(keyModel17120.Title, "Peripherals")) && list.Any((KeyModel17 keyModel17121) => Matches(keyModel17121.Title, "Chipset")))
						{
							list.RemoveAll((KeyModel17 keyModel1725) => keyModel1725.Key == keyModel17187.Key);
							list.Insert(0, keyModel17187);
							list.AddRange(map2.Values.Where((KeyModel17 keyModel1756) => keyModel1756.FormSetKey == keyModel17190.FormSetKey && Matches(keyModel1756.Title, "Power") && list.All((KeyModel17 keyModel17185) => keyModel17185.Key != keyModel1756.Key)));
						}
					}
					foreach (KeyModel17 item in list)
					{
						map[item.Key] = keyModel17190.FormSetKey;
						dictionary[item.Key] = dictionary.Count;
					}
				}
			}
			return dictionary;
		}
		foreach (TextModel textModel in keyModel17186.Options)
		{
			foreach (KeyModel17 item2 in map2.Values.Where((KeyModel17 keyModel17177) => keyModel17177.FormSetKey == keyModel17186.FormSetKey && Matches(keyModel17177.Title, textModel.Text)))
			{
				string text = map[item2.Key];
				bool flag = false;
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				KeyModel17 value;
				while (map2.TryGetValue(text, out value) && hashSet.Add(text))
				{
					flag |= Matches(value.Title, item2.Title);
					text = map[text];
				}
				if (!flag)
				{
					map[item2.Key] = keyModel17186.FormSetKey;
					dictionary[item2.Key] = keyModel17186.Options.IndexOf(textModel);
				}
			}
		}
		return dictionary;
	}

	private HashSet<string> ResolveString(IReadOnlyDictionary<string, KeyModel17> map, IReadOnlyDictionary<string, KeyModel12> map2)
	{
		HashSet<string> _set = _isActive.Questions.Where((KeyModel14 keyModel14122) => !string.IsNullOrWhiteSpace(NormalizeText(keyModel14122.Prompt))).Select((KeyModel14 keyModel14123) => keyModel14123.FormKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
		HashSet<string> _set2 = _isActive.References.Select((KeyModel7 keyModel7124) => keyModel7124.SourceFormKey).ToHashSet(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (var item in _isActive.References.Where((KeyModel7 keyModel7179) => !string.IsNullOrWhiteSpace(keyModel7179.SourceFormKey) && !_set.Contains(keyModel7179.SourceFormKey)).Select((KeyModel7 keyModel7180) => new
		{
			Reference = keyModel7180,
			Target = ResolveKeyModel17(keyModel7180, map, map2)
		}).Where(input125 => input125.Target != null)
			.GroupBy(input126 => input126.Reference.SourceFormKey, StringComparer.OrdinalIgnoreCase))
		{
			var list = item.ToList();
			var list2 = list.GroupBy(input127 => input127.Target.Key, StringComparer.OrdinalIgnoreCase).Select(grouping128 => grouping128.First()).ToList();
			if (list.Count != 2 || list2.Count != 2 || !list2.Any(input129 => !Matches(input129.Reference.Prompt, input129.Target.Title)))
			{
				continue;
			}
			foreach (var item2 in list2.Where(input181 => (_set.Contains(input181.Target.Key) || _set2.Contains(input181.Target.Key)) && Matches(input181.Reference.Prompt, input181.Target.Title)))
			{
				hashSet.Add(item2.Target.Key);
			}
			if (map2.TryGetValue(map[item.Key].FormSetKey, out var keyModel14124) && list2.Any(input183 => Matches(input183.Target.Title, keyModel14124.Title)))
			{
				hashSet.Add(item.Key);
			}
		}
		return hashSet;
	}

	private static KeyModel17 ResolveKeyModel17(KeyModel7 keyModel7, IReadOnlyDictionary<string, KeyModel17> map, IReadOnlyDictionary<string, KeyModel12> map2)
	{
		IEnumerable<KeyModel17> source;
		if (!string.IsNullOrWhiteSpace(keyModel7.TargetFormSetGuid))
		{
			HashSet<string> _set = map2.Values.Where((KeyModel12 keyModel1250) => string.Equals(keyModel1250.Guid, keyModel7.TargetFormSetGuid, StringComparison.OrdinalIgnoreCase)).Select((KeyModel12 keyModel12130) => keyModel12130.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
			source = map.Values.Where((KeyModel17 keyModel1746) => string.Equals(keyModel1746.FormId, keyModel7.TargetFormId, StringComparison.OrdinalIgnoreCase) && _set.Contains(keyModel1746.FormSetKey));
		}
		else
		{
			source = map.Values.Where((KeyModel17 keyModel1751) => keyModel1751.PackageIndex == keyModel7.PackageIndex && string.Equals(keyModel1751.FormId, keyModel7.TargetFormId, StringComparison.OrdinalIgnoreCase) && string.Equals(keyModel1751.FormSetKey, keyModel7.FormSetKey, StringComparison.OrdinalIgnoreCase));
		}
		return source.OrderBy((KeyModel17 keyModel17131) => keyModel17131.Order).FirstOrDefault();
	}

	private static bool Validate(string value, string text, IReadOnlyDictionary<string, string> map)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { value };
		string text2 = text;
		while (true)
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				if (!hashSet.Add(text2))
				{
					break;
				}
				text2 = (map.TryGetValue(text2, out var value2) ? value2 : null);
				continue;
			}
			return false;
		}
		return true;
	}

	private static string FormatText(string value, IReadOnlyDictionary<string, string> map, ISet<string> set)
	{
		string value2;
		string text = (map.TryGetValue(value, out value2) ? value2 : string.Empty);
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { value };
		while (set.Contains(text) && hashSet.Add(text))
		{
			text = (map.TryGetValue(text, out value2) ? value2 : string.Empty);
		}
		return text;
	}

	private static string FormatTextString(string value, IReadOnlyDictionary<string, string> map, IReadOnlyDictionary<string, KeyModel17> map2, IReadOnlyDictionary<string, KeyModel12> map3)
	{
		string text = value;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string value2;
		while (hashSet.Add(text) && map.TryGetValue(text, out value2))
		{
			if (!map3.ContainsKey(value2))
			{
				if (map2.ContainsKey(value2))
				{
					text = value2;
					continue;
				}
				return string.Empty;
			}
			return value2;
		}
		return string.Empty;
	}

	private static void CleanupResourcesParentIdModel(IEnumerable<ParentIdModel> items)
	{
		List<ParentIdModel> list = items.ToList();
		foreach (IGrouping<string, ParentIdModel> item in list.Where((ParentIdModel parentIdModel132) => !string.IsNullOrWhiteSpace(parentIdModel132.Title)).GroupBy((ParentIdModel parentIdModel133) => IsAlphanumeric(parentIdModel133.Title), StringComparer.OrdinalIgnoreCase).Where((IGrouping<string, ParentIdModel> grouping134) => grouping134.Count() > 1))
		{
			List<ParentIdModel> list2 = item.OrderBy((ParentIdModel parentIdModel135) => parentIdModel135.Id, StringComparer.OrdinalIgnoreCase).ToList();
			for (int i = 0; i < list2.Count; i++)
			{
				list2[i].Title = string.Format(CultureInfo.CurrentCulture, LocalizationService.GetString("BiosSchemaVariantTitleFormat"), list2[i].Title, i + 1);
			}
		}
		foreach (ParentIdModel item2 in list)
		{
			CleanupResourcesParentIdModel(item2.Children);
		}
	}

	private static ParentIdModel ResolveParentIdModel(ParentIdModelManager parentIdModelManager, ParentIdModel parentIdModel)
	{
		parentIdModelManager.GetDictionary()[parentIdModel.FullPath] = parentIdModel;
		return parentIdModel;
	}

	private static List<string> ResolveStringParentIdModel(ParentIdModel parentIdModel, IReadOnlyDictionary<string, KeyModel17> map, IReadOnlyDictionary<string, ParentIdModel> map2, IReadOnlyDictionary<string, List<string>> map3)
	{
		if (parentIdModel.NodeType == "All")
		{
			return map.Keys.Concat(new string[1] { "schema/scewin-only" }).ToList();
		}
		if (parentIdModel.FullPath == "schema/scewin-only")
		{
			return new List<string> { parentIdModel.FullPath };
		}
		List<string> list = new List<string>();
		Queue<ParentIdModel> queue = new Queue<ParentIdModel>();
		queue.Enqueue(parentIdModel);
		while (queue.Count > 0)
		{
			ParentIdModel parentIdModel2 = queue.Dequeue();
			if (map3.TryGetValue(parentIdModel2.FullPath, out var value))
			{
				list.AddRange(value);
			}
			if (map.ContainsKey(parentIdModel2.FullPath))
			{
				list.Add(parentIdModel2.FullPath);
			}
			foreach (ParentIdModel child in parentIdModel2.Children)
			{
				if (map2.ContainsKey(child.FullPath))
				{
					queue.Enqueue(child);
				}
			}
		}
		return list.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
	}

	private StatusItem ResolveStatusItem(KeyModel14 keyModel14, SubEntry subEntry, HashSet<KeyModel18> set)
	{
		string text = IsAlphanumeric(keyModel14.Prompt);
		if (string.IsNullOrWhiteSpace(text))
		{
			return new StatusItem
			{
				Status = "firmwareOnly"
			};
		}
		bool flag;
		IEnumerable<KeyModel18> source;
		if (flag = subEntry.GetDictionary().TryGetValue(text, out var value))
		{
			value = value.Where((KeyModel18 keyModel1841) => IsValidKeyModel143(keyModel14, keyModel1841, subEntry)).ToList();
			if (value.Count == 0)
			{
				return new StatusItem
				{
					Status = "firmwareOnly"
				};
			}
			List<KeyModel18> list = value.Where((KeyModel18 keyModel1842) => IsValidKeyModel14(keyModel14, keyModel1842)).ToList();
			List<KeyModel18> list2 = ((list.Count > 0) ? list : value);
			if (list2.Count == 1)
			{
				return ResolveStatusItemKeyModel14(keyModel14, list2[0], set);
			}
			List<KeyModel18> list3 = list2.Where((KeyModel18 keyModel1843) => IsValidKeyModel142(keyModel14, keyModel1843, subEntry)).ToList();
			if (list3.Count == 1)
			{
				return ResolveStatusItemKeyModel14(keyModel14, list3[0], set);
			}
			source = ((list3.Count > 0) ? list3 : list2);
		}
		else
		{
			HashSet<KeyModel18> hashSet = new HashSet<KeyModel18>();
			string[] array = text.Split(' ');
			foreach (string key in array)
			{
				if (subEntry.GetDictionary2().TryGetValue(key, out var value2))
				{
					hashSet.UnionWith(value2);
				}
			}
			source = hashSet;
		}
		List<StatusItem> list4 = source.Select(delegate(KeyModel18 keyModel1844)
		{
			StatusItem statusItem137 = new StatusItem();
			statusItem137.SetKeyModel18(keyModel1844);
			statusItem137.SetAmount(CalculateValueKeyModel14(keyModel14, keyModel1844) - (set.Contains(keyModel1844) ? 0.01 : 0.0));
			return statusItem137;
		}).OrderByDescending((StatusItem statusItem136) => statusItem136.GetAmount()).ToList();
		if (list4.Count != 0 && list4[0].GetAmount() >= 0.82)
		{
			if (((list4.Count > 1) ? (list4[0].GetAmount() - list4[1].GetAmount()) : 1.0) < 0.08)
			{
				return new StatusItem
				{
					Status = "ambiguous"
				};
			}
			if (!flag)
			{
				return new StatusItem
				{
					Status = "ambiguous"
				};
			}
			list4[0].Status = "matched";
			return list4[0];
		}
		return new StatusItem
		{
			Status = "firmwareOnly"
		};
	}

	private static StatusItem ResolveStatusItemKeyModel14(KeyModel14 keyModel14, KeyModel18 keyModel18, HashSet<KeyModel18> set)
	{
		StatusItem statusItem = new StatusItem();
		statusItem.Status = "matched";
		statusItem.SetKeyModel18(keyModel18);
		statusItem.SetAmount(CalculateValueKeyModel14(keyModel14, keyModel18) - (set.Contains(keyModel18) ? 0.01 : 0.0));
		return statusItem;
	}

	private static bool IsValidKeyModel14(KeyModel14 keyModel14, KeyModel18 keyModel18)
	{
		if (TryGetValueString(keyModel14.VarStoreInfo, out var count) && TryGetValueString(keyModel18.OffsetRaw, out var count2) && count == count2)
		{
			if (!keyModel14.WidthBits.HasValue)
			{
				return true;
			}
			if (TryGetValueString(keyModel18.WidthRaw, out var count3))
			{
				if (count3 != (ulong)keyModel14.WidthBits.Value)
				{
					return count3 * 8L == (ulong)keyModel14.WidthBits.Value;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool IsValidKeyModel142(KeyModel14 keyModel14, KeyModel18 keyModel18, SubEntry subEntry)
	{
		KeyModel17 value;
		KeyModel12 value2;
		return (subEntry.GetDictionary3().TryGetValue(keyModel14.FormKey, out value) && Matches(value.Title, keyModel18.FormTitle)) | (subEntry.GetDictionary4().TryGetValue(keyModel14.FormSetKey, out value2) && Matches(value2.Title, keyModel18.FormSetTitle));
	}

	private static bool IsValidKeyModel143(KeyModel14 keyModel14, KeyModel18 keyModel18, SubEntry subEntry)
	{
		if (TryGetValueString(keyModel14.VarStoreInfo, out var count) && TryGetValueString(keyModel18.OffsetRaw, out var count2) && count != count2)
		{
			return false;
		}
		if (keyModel14.WidthBits.HasValue && TryGetValueString(keyModel18.WidthRaw, out var count3) && count3 != (ulong)keyModel14.WidthBits.Value && count3 * 8L != (ulong)keyModel14.WidthBits.Value)
		{
			return false;
		}
		if (TryGetValueString(keyModel14.QuestionId, out var count4) && TryGetValueString(keyModel18.Token, out var count5) && count4 != count5)
		{
			return false;
		}
		if (subEntry.GetDictionary4().TryGetValue(keyModel14.FormSetKey, out var value) && !string.IsNullOrWhiteSpace(keyModel18.FormSetTitle))
		{
			return Matches(value.Title, keyModel18.FormSetTitle);
		}
		return true;
	}

	private static SubEntry ResolveSubEntry(IEnumerable<KeyModel18> items, SchemaVersionModel5 schemaVersionModel5)
	{
		SubEntry subEntry = new SubEntry();
		foreach (KeyModel17 form in schemaVersionModel5.Forms)
		{
			subEntry.GetDictionary3()[form.Key] = form;
		}
		foreach (KeyModel12 formSet in schemaVersionModel5.FormSets)
		{
			subEntry.GetDictionary4()[formSet.Key] = formSet;
		}
		foreach (KeyModel18 item in items)
		{
			foreach (string item2 in new string[3] { item.DisplayName, item.UiDisplayName, item.Token }.Select(IsAlphanumeric).Where((string value137) => !string.IsNullOrWhiteSpace(value137)).Distinct(StringComparer.OrdinalIgnoreCase))
			{
				AddEntryDictionary(subEntry.GetDictionary(), item2, item);
				foreach (string item3 in item2.Split(' ').Distinct(StringComparer.OrdinalIgnoreCase))
				{
					AddEntryDictionary(subEntry.GetDictionary2(), item3, item);
				}
			}
		}
		return subEntry;
	}

	private static void AddEntryDictionary(IDictionary<string, List<KeyModel18>> map, string text, KeyModel18 keyModel18)
	{
		if (!map.TryGetValue(text, out var value))
		{
			value = (map[text] = new List<KeyModel18>());
		}
		if (!value.Contains(keyModel18))
		{
			value.Add(keyModel18);
		}
	}

	private static double CalculateValueKeyModel14(KeyModel14 keyModel14, KeyModel18 keyModel18)
	{
		string text = IsAlphanumeric(keyModel14.Prompt);
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0.0;
		}
		List<string> list = new string[3] { keyModel18.DisplayName, keyModel18.UiDisplayName, keyModel18.Token }.Select(IsAlphanumeric).Where((string value138) => !string.IsNullOrWhiteSpace(value138)).Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
		double num = ((list.Count == 0) ? 0.0 : list.Max((string value169) => CalculateValueString(text, value169)));
		double num2 = CalculateValue2(keyModel14, keyModel18);
		double num3 = Math.Max(CalculateValueString(IsAlphanumeric(keyModel14.Prompt), IsAlphanumeric(keyModel18.FormTitle)), CalculateValueString(IsAlphanumeric(keyModel14.Prompt), IsAlphanumeric(keyModel18.FormSetTitle)));
		double num4 = CalculateValue3(keyModel14, keyModel18);
		if (num >= 0.999)
		{
			return Math.Min(1.0, 0.9 + num2 * 0.07 + num4 * 0.03);
		}
		return Math.Min(1.0, num * 0.76 + num2 * 0.14 + num3 * 0.04 + num4 * 0.06);
	}

	private static double CalculateValue2(KeyModel14 keyModel14, KeyModel18 keyModel18)
	{
		HashSet<string> hashSet = (keyModel14.Options ?? new List<TextModel>()).Select((TextModel textModel139) => IsAlphanumeric(textModel139.Text)).Where((string value140) => !string.IsNullOrWhiteSpace(value140)).ToHashSet(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = (keyModel18.AllowedValues ?? new List<string>()).Select(IsAlphanumeric).Where((string value141) => !string.IsNullOrWhiteSpace(value141)).ToHashSet(StringComparer.OrdinalIgnoreCase);
		if (hashSet.Count != 0 && hashSet2.Count != 0)
		{
			return (double)hashSet.Intersect(hashSet2, StringComparer.OrdinalIgnoreCase).Count() / (double)hashSet.Union(hashSet2, StringComparer.OrdinalIgnoreCase).Count();
		}
		return 0.0;
	}

	private static double CalculateValue3(KeyModel14 keyModel14, KeyModel18 keyModel18)
	{
		double num = 0.0;
		if (TryGetValueString(keyModel14.VarStoreInfo, out var count) && TryGetValueString(keyModel18.OffsetRaw, out var count2) && count == count2)
		{
			num += 0.7;
		}
		if (keyModel14.WidthBits.HasValue && TryGetValueString(keyModel18.WidthRaw, out var count3) && (count3 == (ulong)keyModel14.WidthBits.Value || count3 * 8L == (ulong)keyModel14.WidthBits.Value))
		{
			num += 0.3;
		}
		return num;
	}

	private void ApplyKeyModel18(KeyModel18 keyModel18, KeyModel14 keyModel14, double amount2)
	{
		KeyModel17 keyModel1719 = _isActive.Forms.FirstOrDefault((KeyModel17 keyModel1718) => string.Equals(keyModel1718.Key, keyModel14.FormKey, StringComparison.OrdinalIgnoreCase));
		KeyModel12 keyModel1720 = _isActive.FormSets.FirstOrDefault((KeyModel12 keyModel1219) => string.Equals(keyModel1219.Key, keyModel14.FormSetKey, StringComparison.OrdinalIgnoreCase));
		keyModel18.SchemaQuestionKey = keyModel14.Key;
		keyModel18.SchemaQuestionId = keyModel14.QuestionId;
		keyModel18.SchemaMatchStatus = "matched";
		keyModel18.SchemaMatchConfidence = amount2;
		keyModel18.IsSchemaEditable = keyModel14.SchemaWritable;
		keyModel18.IsSchemaVisible = true;
		keyModel18.DisplayName = FormatText2(keyModel14.Prompt, keyModel18.DisplayName);
		keyModel18.UiDisplayName = keyModel18.DisplayName;
		keyModel18.Description = NormalizeText(keyModel14.Help);
		keyModel18.FormTitle = FormatText2(keyModel1719?.Title, keyModel18.FormTitle);
		keyModel18.FormSetTitle = FormatText2(keyModel1720?.Title, keyModel18.FormSetTitle);
		keyModel18.CategoryPath = keyModel14.FormKey;
		keyModel18.OrderIndex = keyModel14.Order;
		CleanupResourcesKeyModel18(keyModel18, keyModel14);
	}

	private static void CleanupResourcesKeyModel18(KeyModel18 keyModel18, KeyModel14 keyModel14)
	{
		if (keyModel14.Options == null || keyModel14.Options.Count == 0 || keyModel18.AllowedValues == null || keyModel18.AllowedValues.Count == 0)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (TextModel option in keyModel14.Options)
		{
			string text = NormalizeText(option.Text);
			string text2 = keyModel18.AllowedValues.FirstOrDefault((string value27) => string.Equals(IsAlphanumeric(value27), IsAlphanumeric(text), StringComparison.OrdinalIgnoreCase));
			string value28;
			string text3 = ((text2 == null || !keyModel18.ValueDisplayToRawMap.TryGetValue(text2, out value28)) ? FormatTextKeyModel18(keyModel18, option.Value?.Raw) : value28);
			if (!string.IsNullOrWhiteSpace(text3) && !string.IsNullOrWhiteSpace(text))
			{
				dictionary[text] = text3;
				dictionary2[text3] = text;
				continue;
			}
			return;
		}
		keyModel18.AllowedValues = keyModel14.Options.Select((TextModel textModel142) => NormalizeText(textModel142.Text)).ToList();
		keyModel18.ValueDisplayToRawMap = dictionary;
		keyModel18.ValueRawToDisplayMap = dictionary2;
		if (keyModel18.ValueRawToDisplayMap.TryGetValue(keyModel18.CurrentValue, out var value29))
		{
			keyModel18.CurrentValue = value29;
		}
	}

	private static string FormatTextKeyModel18(KeyModel18 keyModel18, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		return keyModel18.ValueRawToDisplayMap.Keys.FirstOrDefault((string value4) => MatchesString(value4, text));
	}

	private static KeyModel18 ResolveKeyModel18KeyModel14(KeyModel14 keyModel14, string text)
	{
		List<TextModel> options = keyModel14.Options;
		List<string> list;
		if (options != null)
		{
			list = options.Select((TextModel textModel143) => NormalizeText(textModel143.Text)).Where((string value144) => !string.IsNullOrWhiteSpace(value144)).ToList();
			if (list != null)
			{
				goto IL_0063;
			}
		}
		list = new List<string>();
		goto IL_0063;
		IL_0063:
		List<string> allowedValues = list;
		return new KeyModel18
		{
			Key = "schema:" + keyModel14.Key,
			StableId = "schema:" + keyModel14.Key,
			DisplayName = FormatText2(keyModel14.Prompt, keyModel14.QuestionId),
			UiDisplayName = FormatText2(keyModel14.Prompt, keyModel14.QuestionId),
			Description = NormalizeText(keyModel14.Help),
			CurrentValue = string.Empty,
			HasKnownCurrentValue = false,
			AllowedValues = allowedValues,
			CategoryPath = keyModel14.FormKey,
			OrderIndex = keyModel14.Order,
			SchemaQuestionKey = keyModel14.Key,
			SchemaQuestionId = keyModel14.QuestionId,
			SchemaMatchStatus = text,
			SchemaToolTip = LocalizationService.GetString((text == "ambiguous") ? "BiosSchemaAmbiguousToolTip" : "BiosSchemaNoScewinMatchToolTip"),
			IsSchemaEditable = false,
			IsSchemaVisible = true,
			IsSchemaSynthetic = true
		};
	}

	private bool? ResolveBoolean(QuestionIdModel questionIdModel, KeyModel14 keyModel14)
	{
		NumberEntry numberEntry = ResolveNumberEntry(questionIdModel, keyModel14);
		if (!numberEntry.GetFlag())
		{
			return null;
		}
		return numberEntry.Validate();
	}

	private NumberEntry ResolveNumberEntry(QuestionIdModel questionIdModel, KeyModel14 keyModel14)
	{
		if (questionIdModel == null)
		{
			return NumberEntry.GetInstance();
		}
		switch (questionIdModel.Op)
		{
		case "or":
		{
			NumberEntry numberEntry2 = ResolveNumberEntryQuestionIdModel(questionIdModel, 0, keyModel14);
			NumberEntry numberEntry3 = ResolveNumberEntryQuestionIdModel(questionIdModel, 1, keyModel14);
			if ((numberEntry2.GetFlag() && numberEntry2.Validate()) || (numberEntry3.GetFlag() && numberEntry3.Validate()))
			{
				return NumberEntry.CreateBoolean(enabled: true);
			}
			if (numberEntry2.GetFlag() && numberEntry3.GetFlag())
			{
				return NumberEntry.CreateBoolean(enabled: false);
			}
			return NumberEntry.GetInstance();
		}
		case "not":
		{
			NumberEntry numberEntry6 = ResolveNumberEntryQuestionIdModel(questionIdModel, 0, keyModel14);
			if (!numberEntry6.GetFlag())
			{
				return NumberEntry.GetInstance();
			}
			return NumberEntry.CreateBoolean(!numberEntry6.Validate());
		}
		case "and":
		{
			NumberEntry numberEntry4 = ResolveNumberEntryQuestionIdModel(questionIdModel, 0, keyModel14);
			NumberEntry numberEntry5 = ResolveNumberEntryQuestionIdModel(questionIdModel, 1, keyModel14);
			if ((numberEntry4.GetFlag() && !numberEntry4.Validate()) || (numberEntry5.GetFlag() && !numberEntry5.Validate()))
			{
				return NumberEntry.CreateBoolean(enabled: false);
			}
			if (numberEntry4.GetFlag() && numberEntry5.GetFlag())
			{
				return NumberEntry.CreateBoolean(enabled: true);
			}
			return NumberEntry.GetInstance();
		}
		case "const":
			return NumberEntry.Create(questionIdModel.Value?.Raw);
		case "eqIdId":
		{
			int? num5 = ResolveInt32(ResolveNumberEntryKeyModel14(keyModel14, questionIdModel.QuestionId), ResolveNumberEntryKeyModel14(keyModel14, questionIdModel.OtherQuestionId));
			if (!num5.HasValue)
			{
				return NumberEntry.GetInstance();
			}
			int? num2 = num5;
			int num3 = 0;
			return NumberEntry.CreateBoolean((num2.GetValueOrDefault() == 0) & num2.HasValue);
		}
		case "eqIdVal":
		{
			int? num4 = ResolveInt32(ResolveNumberEntryKeyModel14(keyModel14, questionIdModel.QuestionId), NumberEntry.Create(questionIdModel.Value?.Raw));
			if (!num4.HasValue)
			{
				return NumberEntry.GetInstance();
			}
			int? num2 = num4;
			int num3 = 0;
			return NumberEntry.CreateBoolean((num2.GetValueOrDefault() == 0) & num2.HasValue);
		}
		case "question":
			return ResolveNumberEntryKeyModel14(keyModel14, questionIdModel.QuestionId);
		case "eqIdValList":
		{
			NumberEntry numberEntry = ResolveNumberEntryKeyModel14(keyModel14, questionIdModel.QuestionId);
			if (!numberEntry.GetFlag())
			{
				return NumberEntry.GetInstance();
			}
			return NumberEntry.CreateBoolean((questionIdModel.Values ?? new List<KindModel9>()).Any(delegate(KindModel9 kindModel92)
			{
				int? num6 = ResolveInt32(numberEntry, NumberEntry.Create(kindModel92.Raw));
				return (num6.GetValueOrDefault() == 0) & num6.HasValue;
			}));
		}
		case "equal":
		case "lessThan":
		case "notEqual":
		case "lessEqual":
		case "greaterThan":
		case "greaterEqual":
		{
			int? num = ResolveInt32(ResolveNumberEntryQuestionIdModel(questionIdModel, 0, keyModel14), ResolveNumberEntryQuestionIdModel(questionIdModel, 1, keyModel14));
			if (!num.HasValue)
			{
				return NumberEntry.GetInstance();
			}
			bool enabled;
			switch (questionIdModel.Op)
			{
			default:
			{
				int? num2 = num;
				int num3 = 0;
				enabled = num2 <= 0;
				break;
			}
			case "lessThan":
			{
				int? num2 = num;
				int num3 = 0;
				enabled = num2 < 0;
				break;
			}
			case "greaterEqual":
			{
				int? num2 = num;
				int num3 = 0;
				enabled = num2 >= 0;
				break;
			}
			case "greaterThan":
			{
				int? num2 = num;
				int num3 = 0;
				enabled = num2 > 0;
				break;
			}
			case "notEqual":
			{
				int? num2 = num;
				int num3 = 0;
				enabled = !((num2.GetValueOrDefault() == 0) & num2.HasValue);
				break;
			}
			case "equal":
			{
				int? num2 = num;
				int num3 = 0;
				enabled = (num2.GetValueOrDefault() == 0) & num2.HasValue;
				break;
			}
			}
			return NumberEntry.CreateBoolean(enabled);
		}
		default:
			return NumberEntry.GetInstance();
		}
	}

	private NumberEntry ResolveNumberEntryQuestionIdModel(QuestionIdModel questionIdModel, int count, KeyModel14 keyModel14)
	{
		if (questionIdModel.Children != null && questionIdModel.Children.Count > count)
		{
			return ResolveNumberEntry(questionIdModel.Children[count], keyModel14);
		}
		return NumberEntry.GetInstance();
	}

	private NumberEntry ResolveNumberEntryKeyModel14(KeyModel14 keyModel14, string text)
	{
		_cache5.TryGetValue(FormatTextKeyModel14(keyModel14, text), out var value);
		string text3;
		string text4;
		string text5;
		if (value != null && _cache.TryGetValue(value.Key, out var value2) && value2.HasKnownCurrentValue)
		{
			text3 = value2.EffectiveValue;
			if (value2.ValueDisplayToRawMap.TryGetValue(text3 ?? string.Empty, out var text2))
			{
				List<TextModel> options = value.Options;
				if (options != null)
				{
					TextModel textModel173 = options.FirstOrDefault((TextModel textModel171) => MatchesString(text2, textModel171.Value?.Raw));
					if (textModel173 != null)
					{
						KindModel9 value3 = textModel173.Value;
						if (value3 != null)
						{
							text4 = value3.Raw;
							if (text4 != null)
							{
								goto IL_00b3;
							}
						}
					}
				}
				text4 = text2;
				goto IL_00b3;
			}
			TextModel textModel174 = value.Options?.FirstOrDefault((TextModel textModel172) => string.Equals(IsAlphanumeric(textModel172.Text), IsAlphanumeric(text3), StringComparison.OrdinalIgnoreCase));
			if (textModel174 != null)
			{
				KindModel9 value4 = textModel174.Value;
				if (value4 != null)
				{
					text5 = value4.Raw;
					if (text5 != null)
					{
						goto IL_00fc;
					}
				}
			}
			text5 = text3;
			goto IL_00fc;
		}
		return NumberEntry.GetInstance();
		IL_00fc:
		text3 = text5;
		goto IL_0101;
		IL_00b3:
		text3 = text4;
		goto IL_0101;
		IL_0101:
		return NumberEntry.Create(text3);
	}

	private static string FormatTextKeyModel14(KeyModel14 keyModel14, string text)
	{
		return keyModel14.PackageIndex.ToString(CultureInfo.InvariantCulture) + "/" + keyModel14.FormSetKey + "/" + text;
	}

	private static int? ResolveInt32(NumberEntry numberEntry, NumberEntry numberEntry2)
	{
		if (numberEntry.GetFlag() && numberEntry2.GetFlag())
		{
			if (numberEntry.Number.HasValue && numberEntry2.Number.HasValue)
			{
				return numberEntry.Number.Value.CompareTo(numberEntry2.Number.Value);
			}
			return string.Compare(numberEntry.GetText(), numberEntry2.GetText(), StringComparison.OrdinalIgnoreCase);
		}
		return null;
	}

	private static void ApplyKeyModel182(KeyModel18 keyModel18)
	{
		keyModel18.SchemaQuestionKey = string.Empty;
		keyModel18.SchemaQuestionId = string.Empty;
		keyModel18.SchemaMatchStatus = string.Empty;
		keyModel18.SchemaMatchConfidence = 0.0;
		keyModel18.SchemaToolTip = string.Empty;
		keyModel18.IsSchemaEditable = true;
		keyModel18.IsSchemaVisible = true;
		keyModel18.IsSchemaSynthetic = false;
	}

	private static KeyModel18 ResolveKeyModel183(KeyModel18 keyModel18)
	{
		KeyModel18 obj = new KeyModel18
		{
			Key = keyModel18.Key,
			Token = keyModel18.Token,
			DisplayName = keyModel18.DisplayName,
			UiDisplayName = keyModel18.UiDisplayName,
			Description = keyModel18.Description,
			Icon = keyModel18.Icon,
			StableId = keyModel18.StableId,
			BiosShownValue = keyModel18.BiosShownValue,
			CurrentValue = keyModel18.CurrentValue,
			HasKnownCurrentValue = keyModel18.HasKnownCurrentValue,
			CurrentValueSource = keyModel18.CurrentValueSource,
			FormSetTitle = keyModel18.FormSetTitle,
			FormTitle = keyModel18.FormTitle,
			Subtitle = keyModel18.Subtitle,
			BiosDefaultValue = keyModel18.BiosDefaultValue,
			HasKnownBiosDefault = keyModel18.HasKnownBiosDefault,
			OffsetRaw = keyModel18.OffsetRaw,
			WidthRaw = keyModel18.WidthRaw
		};
		List<string> allowedValues = keyModel18.AllowedValues;
		List<string> list;
		if (allowedValues != null)
		{
			list = allowedValues.ToList();
			if (list != null)
			{
				goto IL_00f9;
			}
		}
		list = new List<string>();
		goto IL_00f9;
		IL_0162:
		Dictionary<string, string> dictionary;
		obj.ValueDisplayToRawMap = (Dictionary<string, string>)dictionary;
		Dictionary<string, string> valueRawToDisplayMap = keyModel18.ValueRawToDisplayMap;
		Dictionary<string, string> dictionary2;
		if (valueRawToDisplayMap != null)
		{
			dictionary2 = valueRawToDisplayMap.ToDictionary((KeyValuePair<string, string> keyValuePair147) => keyValuePair147.Key, (KeyValuePair<string, string> keyValuePair148) => keyValuePair148.Value, StringComparer.OrdinalIgnoreCase);
			if (dictionary2 != null)
			{
				goto IL_01cb;
			}
		}
		dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		goto IL_01cb;
		IL_01cb:
		obj.ValueRawToDisplayMap = dictionary2;
		return obj;
		IL_00f9:
		obj.AllowedValues = list;
		Dictionary<string, string> valueDisplayToRawMap = keyModel18.ValueDisplayToRawMap;
		if (valueDisplayToRawMap != null)
		{
			dictionary = valueDisplayToRawMap.ToDictionary((KeyValuePair<string, string> keyValuePair145) => keyValuePair145.Key, (KeyValuePair<string, string> keyValuePair146) => keyValuePair146.Value, StringComparer.OrdinalIgnoreCase);
			if (dictionary != null)
			{
				goto IL_0162;
			}
		}
		dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		goto IL_0162;
	}

	private static string FormatText2(string value, string text)
	{
		string text2 = NormalizeText(value);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text2;
		}
		return NormalizeText(text);
	}

	private static string IsAlphanumeric(string value)
	{
		value = NormalizeText(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		bool flag = false;
		string text = value.Normalize(NormalizationForm.FormKD);
		foreach (char c in text)
		{
			if (char.IsLetterOrDigit(c))
			{
				stringBuilder.Append(char.ToLowerInvariant(c));
				flag = false;
			}
			else if (!flag && stringBuilder.Length > 0)
			{
				stringBuilder.Append(' ');
				flag = true;
			}
		}
		return stringBuilder.ToString().Trim();
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string source = _regex.Replace(value, string.Empty);
		return string.Join(" ", new string(source.Select((char ch149) => (!char.IsControl(ch149)) ? ch149 : ' ').ToArray()).Split((char[])null, StringSplitOptions.RemoveEmptyEntries));
	}

	private static bool Matches(string value, string text)
	{
		return string.Equals(IsAlphanumeric(value), IsAlphanumeric(text), StringComparison.OrdinalIgnoreCase);
	}

	private static double CalculateValueString(string value, string text)
	{
		if (value == text && value.Length > 0)
		{
			return 1.0;
		}
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			HashSet<string> hashSet = value.Split(' ').Where((string value150) => value150.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
			HashSet<string> hashSet2 = text.Split(' ').Where((string value151) => value151.Length > 0).ToHashSet(StringComparer.OrdinalIgnoreCase);
			double num = 2.0 * (double)hashSet.Intersect(hashSet2, StringComparer.OrdinalIgnoreCase).Count() / (double)(hashSet.Count + hashSet2.Count);
			double num2 = (double)Math.Min(value.Length, text.Length) / (double)Math.Max(value.Length, text.Length);
			double num3 = ((value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0) ? 1.0 : 0.0);
			return num * 0.7 + num2 * 0.15 + num3 * 0.15;
		}
		return 0.0;
	}

	private static bool MatchesString(string value, string text)
	{
		if (((value != null && value.TrimStart().StartsWith("0x", StringComparison.OrdinalIgnoreCase)) || (text != null && text.TrimStart().StartsWith("0x", StringComparison.OrdinalIgnoreCase))) && TryGetValueString(value, out var count) && TryGetValueString(text, out var count2))
		{
			return count == count2;
		}
		if (TryGetValue(value, out var count3) && TryGetValue(text, out var count4))
		{
			return count3 == count4;
		}
		return string.Equals(IsAlphanumeric(value), IsAlphanumeric(text), StringComparison.OrdinalIgnoreCase);
	}

	private static bool TryGetValue(string value, out ulong count)
	{
		count = 0uL;
		string text = value?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			return ulong.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count);
		}
		if (ulong.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out count))
		{
			return true;
		}
		string text2 = IsAlphanumeric(text);
		bool flag;
		switch (text2)
		{
		default:
			flag = false;
			break;
		case "enabled":
		case "enable":
		case "true":
		case "on":
		case "yes":
			flag = true;
			break;
		}
		if (flag)
		{
			count = 1uL;
			return true;
		}
		switch (text2)
		{
		default:
			flag = false;
			break;
		case "disabled":
		case "disable":
		case "false":
		case "off":
		case "no":
			flag = true;
			break;
		}
		if (flag)
		{
			return true;
		}
		return false;
	}

	private static bool TryGetValueString(string value, out ulong count)
	{
		count = 0uL;
		string text = value?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		return ulong.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count);
	}

	private bool ContainsItemKeyModel18(KeyModel18 keyModel18)
	{
		if (!(keyModel18.SchemaMatchStatus == "scewinOnly"))
		{
			return __set.Contains(keyModel18.SchemaQuestionKey);
		}
		return true;
	}

	private bool MatchesKeyModel14(KeyModel14 keyModel14)
	{
		if (_cache.TryGetValue(keyModel14.Key, out var value))
		{
			return string.Equals(value.SchemaMatchStatus, "matched", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private double CalculateValue4(KeyModel14 keyModel14)
	{
		if (!_cache.TryGetValue(keyModel14.Key, out var value))
		{
			return 0.0;
		}
		return value.SchemaMatchConfidence;
	}

	private int CalculateValueKeyModel7(KeyModel7 keyModel7)
	{
		return CalculateValue(keyModel7);
	}
}
