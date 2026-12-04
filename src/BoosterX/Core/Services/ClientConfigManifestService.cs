using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ClientConfigManifestService
{
	private static readonly UTF8Encoding _uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "json-tweak", "tweaking-page", "app-feature", "setting" };

	private static readonly HashSet<string> __set2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "enabled", "disabled", "hidden" };

	private readonly object _syncRoot = new object();

	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private Dictionary<string, ResourcePathModel> _cache = new Dictionary<string, ResourcePathModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, ResourcePathModel> _cache2 = new Dictionary<string, ResourcePathModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, TargetTypeModel> _dictionary = new Dictionary<string, TargetTypeModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, BaseSha256Model> _cache4 = new Dictionary<string, BaseSha256Model>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, string> _cache5 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private string _text = string.Empty;

	private long _length;

	private string _text2 = string.Empty;

	private Dictionary<string, string> _cache6 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private List<DisplayNameModel11> _items = GetDisplayNameModel11();

	private bool _isEnabled;

	private Timer _timer;

	private static readonly ClientConfigManifestService __value = new ClientConfigManifestService();

	private Action _callback;

	private ClientConfigManifestService()
	{
	}

	internal void RunAction()
	{
		lock (_syncRoot)
		{
			if (_timer == null)
			{
				_timer = new Timer(RunAction5, null, TimeSpan.FromMinutes(15.0), TimeSpan.FromMinutes(15.0));
			}
		}
	}

	internal void CleanupResources()
	{
		lock (_syncRoot)
		{
			_timer?.Dispose();
			_timer = null;
		}
	}

	internal static ClientConfigManifestService GetInstance()
	{
		return __value;
	}

	internal void Subscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Unsubscribe(Action callback)
	{
		Action action = _callback;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback, value, action2);
		}
		while ((object)action != action2);
	}

	private static string GetText()
	{
		return Path.Combine(DisabledDevicesService.Text24, "7f2a1c4e9b8d4630a5e71f3c6d9248ab");
	}

	private static string GetText2()
	{
		return Path.Combine(DisabledDevicesService.Text24, "3d8c6a1f5e724b90a4c9137f2b685de1-v2");
	}

	internal void RunAction2()
	{
		lock (_syncRoot)
		{
			if (_isEnabled)
			{
				return;
			}
			try
			{
				SchemaVersionModel schemaVersionModel = JsonConvert.DeserializeObject<SchemaVersionModel>(CoreItem45.FormatText("BoosterX.Resources.Data.ClientConfigManifest.json"));
				if (schemaVersionModel == null || schemaVersionModel.SchemaVersion != 1)
				{
					throw new InvalidDataException("Client configuration manifest schema is unsupported.");
				}
				ResourcePathModel[] source = schemaVersionModel.Catalogs ?? Array.Empty<ResourcePathModel>();
				if (source.Any((ResourcePathModel resourcePathMo3) => string.IsNullOrWhiteSpace(resourcePathMo3.Id) || string.IsNullOrWhiteSpace(resourcePathMo3.ResourcePath) || resourcePathMo3.Revision <= 0L))
				{
					throw new InvalidDataException("Client configuration manifest contains an invalid catalog.");
				}
				_cache = source.ToDictionary((ResourcePathModel resourcePathMo4) => resourcePathMo4.Id, StringComparer.OrdinalIgnoreCase);
				_cache2 = source.ToDictionary((ResourcePathModel resourcePathMo5) => resourcePathMo5.ResourcePath, StringComparer.OrdinalIgnoreCase);
				_cache6 = source.Where((ResourcePathModel resourcePathMo6) => resourcePathMo6.OverrideAllowed).ToDictionary((ResourcePathModel resourcePathMo7) => resourcePathMo7.Id, (ResourcePathModel resourcePathMo8) => ComputeHash(CoreItem45.FormatText(resourcePathMo8.ResourcePath)), StringComparer.OrdinalIgnoreCase);
				_isEnabled = true;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Client configuration manifest could not be loaded.", exception);
				_isEnabled = true;
				return;
			}
		}
		DeletePath();
		RunAction3();
		RunAction4();
	}

	internal async Task<IReadOnlyList<DisplayNameModel11>> GetReadOnlyListAsync()
	{
		RunAction2();
		try
		{
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			object obj;
			if ((object)version != null)
			{
				obj = version.ToString();
				if (obj != null)
				{
					goto IL_0040;
				}
			}
			obj = "0.0.0.0";
			goto IL_0040;
			IL_0040:
			var target = new
			{
				AppVersion = (string)obj,
				CatalogVersion = 2
			};
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("AiModels", target).ConfigureAwait(continueOnCapturedContext: false);
			if (successModel.Success && TryGetValueString(successModel.Message, out var items))
			{
				lock (_syncRoot)
				{
					_items = items;
				}
				RunActionString(successModel.Message);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("AI model catalog synchronization failed.", exception);
		}
		lock (_syncRoot)
		{
			return _items.Select(ResolveDisplayNameModel11).ToArray();
		}
	}

	internal async Task RunSynchronizedAsync()
	{
		RunAction2();
		await _semaphore.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			DictionaryManager2 dictionaryManager = new DictionaryManager2();
			dictionaryManager.SetTextString(GetVersion().ToString());
			dictionaryManager.SetNumber(1);
			dictionaryManager.SetNumberInt64(CalculateValue());
			dictionaryManager.SetDictionary2(GetDictionary());
			dictionaryManager.SetText2(CultureInfo.CurrentUICulture.Name);
			dictionaryManager.SetText3(GetText3());
			dictionaryManager.SetDictionary(new Dictionary<string, string>(_cache6));
			dictionaryManager.SetText(_text2);
			DictionaryManager2 target = dictionaryManager;
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("ClientConfig", target).ConfigureAwait(continueOnCapturedContext: false);
			if (!successModel.Success || string.IsNullOrWhiteSpace(successModel.Message))
			{
				return;
			}
			UnchangedModel unchangedModel = JsonConvert.DeserializeObject<UnchangedModel>(successModel.Message);
			if (unchangedModel != null && !unchangedModel.Unchanged && unchangedModel.Revision >= CalculateValue())
			{
				if (!ContainsItem(unchangedModel.Revision, unchangedModel.PayloadJson, unchangedModel.Sha256, unchangedModel.Signature))
				{
					AppLogger.Warn($"Client configuration revision {unchangedModel.Revision} was rejected.");
					return;
				}
				ApplyRevisionModel(new RevisionModel
				{
					Revision = unchangedModel.Revision,
					PayloadJson = unchangedModel.PayloadJson,
					Sha256 = unchangedModel.Sha256,
					Signature = unchangedModel.Signature
				});
				_callback?.Invoke();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Client configuration synchronization failed.", exception);
		}
		finally
		{
			_semaphore.Release();
		}
	}

	internal T Compute<T>(string value)
	{
		RunAction2();
		string text = null;
		lock (_syncRoot)
		{
			if (_cache2.TryGetValue(value, out var value2) && _cache4.TryGetValue(value2.Id, out var value3))
			{
				text = value3.Content;
			}
		}
		try
		{
			return JsonConvert.DeserializeObject<T>(text ?? CoreItem45.FormatText(value));
		}
		catch (Exception exception) when (text != null)
		{
			AppLogger.WarnString("Remote client catalog was invalid and the embedded catalog is used: " + value, exception);
			return JsonConvert.DeserializeObject<T>(CoreItem45.FormatText(value));
		}
	}

	internal EnabledMode ResolveEnabledMode(string value, string text)
	{
		RunAction2();
		if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(text))
		{
			lock (_syncRoot)
			{
				TargetTypeModel value2;
				EnabledMode result;
				return (_dictionary.TryGetValue(FormatTextString(value, text), out value2) && Enum.TryParse<EnabledMode>(value2.State, ignoreCase: true, out result)) ? result : EnabledMode.Enabled;
			}
		}
		return EnabledMode.Enabled;
	}

	internal bool Validate(string value, string text)
	{
		return ResolveEnabledMode(value, text) != EnabledMode.Hidden;
	}

	internal bool ValidateString(string value, string text)
	{
		return ResolveEnabledMode(value, text) == EnabledMode.Enabled;
	}

	internal string FormatText(string value, string text)
	{
		lock (_syncRoot)
		{
			TargetTypeModel value2;
			return _dictionary.TryGetValue(FormatTextString(value, text), out value2) ? (value2.Reason ?? string.Empty) : string.Empty;
		}
	}

	internal bool TryGetValue(string value, out string text)
	{
		text = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		lock (_syncRoot)
		{
			return string.Equals(_text, CultureInfo.CurrentUICulture.Name, StringComparison.OrdinalIgnoreCase) && _cache5.TryGetValue(value, out text);
		}
	}

	internal bool IsValidType(Type type)
	{
		if (!(type == null) && TryGetValue3(type.Name, out var text, out var text2))
		{
			if (Validate(text, text2))
			{
				return ValidateString(text, text2);
			}
			return false;
		}
		return true;
	}

	private long CalculateValue()
	{
		lock (_syncRoot)
		{
			return _length;
		}
	}

	private string GetText3()
	{
		lock (_syncRoot)
		{
			return _text;
		}
	}

	private Dictionary<string, long> GetDictionary()
	{
		lock (_syncRoot)
		{
			return _cache.Values.ToDictionary((ResourcePathModel resourcePathMo9) => resourcePathMo9.Id, CalculateValueResourcePathModel, StringComparer.OrdinalIgnoreCase);
		}
	}

	private void RunAction3()
	{
		try
		{
			if (File.Exists(GetText()))
			{
				RevisionModel revisionModel = JsonConvert.DeserializeObject<RevisionModel>(ReadFile(GetText(), 8388608L));
				if (revisionModel == null || !ContainsItem(revisionModel.Revision, revisionModel.PayloadJson, revisionModel.Sha256, revisionModel.Signature))
				{
					AppLogger.Warn("Cached client configuration was rejected.");
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Cached client configuration could not be loaded.", exception);
		}
	}

	private static void DeletePath()
	{
		string text = Path.Combine(DisabledDevicesService.Text8, "ClientConfig");
		try
		{
			string[] array = new string[4] { "snapshot.json", "snapshot.json.tmp", "ai-models.json", "ai-models.json.tmp" };
			foreach (string path in array)
			{
				string path2 = Path.Combine(text, path);
				if (File.Exists(path2))
				{
					File.Delete(path2);
				}
			}
			if (Directory.Exists(text) && !Directory.EnumerateFileSystemEntries(text).Any())
			{
				Directory.Delete(text);
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Legacy client cache could not be removed.", exception);
		}
	}

	private void RunAction4()
	{
		try
		{
			if (File.Exists(GetText2()) && TryGetValueString(ReadFile(GetText2(), 262144L), out var items))
			{
				lock (_syncRoot)
				{
					_items = items;
					return;
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("Cached AI model catalog could not be loaded.", exception);
		}
	}

	internal static bool TryGetValueString(string value, out List<DisplayNameModel11> items)
	{
		items = null;
		try
		{
			CatalogVersionModel catalogVersionModel = JsonConvert.DeserializeObject<CatalogVersionModel>(value ?? string.Empty);
			DisplayNameModel11[] array = catalogVersionModel?.Models;
			bool flag;
			if (!(flag = catalogVersionModel == null || catalogVersionModel.CatalogVersion != 2 || array == null))
			{
				int num = array.Length;
				bool flag2 = ((num > 100 || num == 0) ? true : false);
				flag = flag2;
			}
			if (!flag && !array.Any((DisplayNameModel11 displayNameMod10) => displayNameMod10 == null))
			{
				List<DisplayNameModel11> list = array.OrderBy((DisplayNameModel11 displayNameMod11) => displayNameMod11.SortOrder).ThenBy((DisplayNameModel11 displayNameMod12) => displayNameMod12.DisplayName, StringComparer.OrdinalIgnoreCase).ToList();
				if (list.Count((DisplayNameModel11 displayNameMod13) => displayNameMod13.IsDefault) == 1 && list.Single((DisplayNameModel11 displayNameMod14) => displayNameMod14.IsDefault).Enabled && list.Any((DisplayNameModel11 displayNameMod15) => displayNameMod15.Enabled && !displayNameMod15.RequiresPro) && !list.Any(delegate(DisplayNameModel11 displayNameMod16)
				{
					int num2;
					if (!string.IsNullOrWhiteSpace(displayNameMod16.Id) && displayNameMod16.Id.Length <= 64)
					{
						string displayName = displayNameMod16.DisplayName;
						if (displayName == null || displayName.Length <= 80)
						{
							num2 = (string.IsNullOrWhiteSpace(displayNameMod16.DisplayName) ? 1 : 0);
							goto IL_0042;
						}
					}
					num2 = 1;
					goto IL_0042;
					IL_0070:
					bool flag3;
					bool flag4 = flag3;
					goto IL_0072;
					IL_0072:
					bool flag5;
					if (!(flag5 = flag4))
					{
						int? maxOutputTokens = displayNameMod16.MaxOutputTokens;
						if (maxOutputTokens.HasValue)
						{
							int valueOrDefault = maxOutputTokens.GetValueOrDefault();
							if (valueOrDefault <= 0 || valueOrDefault > 10000000)
							{
								flag3 = true;
								goto IL_00a2;
							}
						}
						flag3 = false;
						goto IL_00a2;
					}
					goto IL_00a5;
					IL_00a5:
					if (!flag5 && (!displayNameMod16.ContextWindow.HasValue || !(displayNameMod16.MaxOutputTokens > displayNameMod16.ContextWindow)))
					{
						if (!displayNameMod16.SupportsReasoning)
						{
							string[] reasoningLevels = displayNameMod16.ReasoningLevels;
							if (reasoningLevels == null || reasoningLevels.Length == 0)
							{
								return !string.IsNullOrEmpty(displayNameMod16.DefaultReasoningEffort);
							}
							return true;
						}
						if (displayNameMod16.ReasoningLevels != null && displayNameMod16.ReasoningLevels.Length != 0 && displayNameMod16.ReasoningLevels.Distinct(StringComparer.Ordinal).Count() == displayNameMod16.ReasoningLevels.Length && !displayNameMod16.ReasoningLevels.Any(delegate(string value17)
						{
							bool flag6;
							switch (value17)
							{
							case "low":
							case "max":
							case "high":
							case "none":
							case "xhigh":
							case "medium":
							case "minimal":
								flag6 = true;
								break;
							default:
								flag6 = false;
								break;
							}
							return !flag6;
						}))
						{
							return !displayNameMod16.ReasoningLevels.Contains(displayNameMod16.DefaultReasoningEffort);
						}
						return true;
					}
					return true;
					IL_00a2:
					flag5 = flag3;
					goto IL_00a5;
					IL_0042:
					flag4 = (byte)num2 != 0;
					if (num2 == 0)
					{
						int? maxOutputTokens = displayNameMod16.ContextWindow;
						if (maxOutputTokens.HasValue)
						{
							int valueOrDefault = maxOutputTokens.GetValueOrDefault();
							if (valueOrDefault <= 0 || valueOrDefault > 100000000)
							{
								flag3 = true;
								goto IL_0070;
							}
						}
						flag3 = false;
						goto IL_0070;
					}
					goto IL_0072;
				}) && list.Select((DisplayNameModel11 displayNameMod18) => displayNameMod18.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() == list.Count)
				{
					items = list.Select(ResolveDisplayNameModel11).ToList();
					return true;
				}
				return false;
			}
			return false;
		}
		catch (BoosterXException3)
		{
			return false;
		}
	}

	private static void RunActionString(string value)
	{
		WriteFile(GetText2(), value);
	}

	private static List<DisplayNameModel11> GetDisplayNameModel11()
	{
		List<DisplayNameModel11> list = new List<DisplayNameModel11>(2);
		list.Add(new DisplayNameModel11
		{
			Id = "basic",
			DisplayName = "Basic",
			IsDefault = true,
			SupportsImages = true
		});
		list.Add(new DisplayNameModel11
		{
			Id = "reasoner",
			DisplayName = "Reasoner",
			RequiresPro = true,
			SortOrder = 10,
			SupportsReasoning = true,
			ReasoningLevels = new string[3] { "low", "high", "max" },
			DefaultReasoningEffort = "high"
		});
		return list;
	}

	private static DisplayNameModel11 ResolveDisplayNameModel11(DisplayNameModel11 displayNameModel11)
	{
		DisplayNameModel11 obj = new DisplayNameModel11
		{
			Id = displayNameModel11.Id,
			DisplayName = displayNameModel11.DisplayName,
			RequiresPro = displayNameModel11.RequiresPro,
			Enabled = displayNameModel11.Enabled,
			IsDefault = displayNameModel11.IsDefault,
			SortOrder = displayNameModel11.SortOrder,
			SupportsImages = displayNameModel11.SupportsImages,
			SupportsTools = displayNameModel11.SupportsTools,
			ContextWindow = displayNameModel11.ContextWindow,
			MaxOutputTokens = displayNameModel11.MaxOutputTokens,
			SupportsReasoning = displayNameModel11.SupportsReasoning
		};
		string[] reasoningLevels = displayNameModel11.ReasoningLevels;
		string[] array;
		if (reasoningLevels != null)
		{
			array = reasoningLevels.ToArray();
			if (array != null)
			{
				goto IL_00a5;
			}
		}
		array = Array.Empty<string>();
		goto IL_00a5;
		IL_00a5:
		obj.ReasoningLevels = array;
		obj.DefaultReasoningEffort = displayNameModel11.DefaultReasoningEffort;
		return obj;
	}

	private bool ContainsItem(long value, string text, string text2, string text3)
	{
		if (value <= 0 || string.IsNullOrWhiteSpace(text) || !string.Equals(ComputeHash(text), text2, StringComparison.OrdinalIgnoreCase) || !CryptoHelper8.Validate(text, text3))
		{
			return false;
		}
		CatalogBaseFingerprintModel catalogBaseFingerprintModel;
		try
		{
			catalogBaseFingerprintModel = JsonConvert.DeserializeObject<CatalogBaseFingerprintModel>(text);
		}
		catch (BoosterXException3)
		{
			return false;
		}
		if (catalogBaseFingerprintModel == null || catalogBaseFingerprintModel.SchemaVersion != 1 || !IsValidCatalogBaseFingerprintModel(catalogBaseFingerprintModel))
		{
			return false;
		}
		Dictionary<string, TargetTypeModel> dictionary = new Dictionary<string, TargetTypeModel>(StringComparer.OrdinalIgnoreCase);
		TargetTypeModel[] array = catalogBaseFingerprintModel.Items ?? Array.Empty<TargetTypeModel>();
		foreach (TargetTypeModel targetTypeModel in array)
		{
			string key = ((targetTypeModel == null) ? string.Empty : FormatTextString(targetTypeModel.TargetType ?? string.Empty, targetTypeModel.TargetId ?? string.Empty));
			if (targetTypeModel == null || !__set.Contains(targetTypeModel.TargetType ?? string.Empty) || string.IsNullOrWhiteSpace(targetTypeModel.TargetId) || !__set2.Contains(targetTypeModel.State ?? string.Empty) || dictionary.ContainsKey(key))
			{
				return false;
			}
			dictionary.Add(key, targetTypeModel);
		}
		Dictionary<string, BaseSha256Model> dictionary2 = new Dictionary<string, BaseSha256Model>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, BaseSha256Model> dictionary3 = new Dictionary<string, BaseSha256Model>(StringComparer.OrdinalIgnoreCase);
		BaseSha256Model[] array2 = catalogBaseFingerprintModel.Catalogs ?? Array.Empty<BaseSha256Model>();
		foreach (BaseSha256Model baseSha256Model in array2)
		{
			string text4 = baseSha256Model?.Id ?? string.Empty;
			if (baseSha256Model == null || !_cache.TryGetValue(text4, out var value2) || !value2.OverrideAllowed || !string.Equals(ComputeHash(baseSha256Model.Content ?? string.Empty), baseSha256Model.Sha256, StringComparison.OrdinalIgnoreCase) || !(SchemaVersionHelper.Validate(text4) ? SchemaVersionHelper.MatchPattern(baseSha256Model.Content, out var _, out var _) : Validate2(baseSha256Model.Content)) || dictionary2.ContainsKey(text4))
			{
				return false;
			}
			dictionary2.Add(text4, baseSha256Model);
			if (!_cache6.TryGetValue(text4, out var value3) || !Matches(baseSha256Model.BaseSha256, value3) || baseSha256Model.Revision < value2.Revision)
			{
				continue;
			}
			if (baseSha256Model.Revision == value2.Revision)
			{
				if (!string.Equals(baseSha256Model.Sha256, value2.Sha256, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			else
			{
				dictionary3.Add(text4, baseSha256Model);
			}
		}
		string text6 = catalogBaseFingerprintModel.LocalizationLocale?.Trim() ?? string.Empty;
		Dictionary<string, string> dictionary4 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		CatalogIdModel[] array3 = catalogBaseFingerprintModel.Localizations ?? Array.Empty<CatalogIdModel>();
		BaseSha256Model value4 = default(BaseSha256Model);
		foreach (CatalogIdModel catalogIdModel in array3)
		{
			bool flag = catalogIdModel == null || string.IsNullOrWhiteSpace(catalogIdModel.CatalogId) || !dictionary2.TryGetValue(catalogIdModel.CatalogId, out value4) || catalogIdModel.Revision != value4.Revision || string.IsNullOrWhiteSpace(catalogIdModel.Locale) || !string.Equals(catalogIdModel.Locale, text6, StringComparison.OrdinalIgnoreCase) || catalogIdModel.Values == null;
			if (!flag)
			{
				int count = catalogIdModel.Values.Count;
				bool flag2 = ((count > 5000 || count == 0) ? true : false);
				flag = flag2;
			}
			if (flag || !TryGetValue2(value4.Content, out var set))
			{
				return false;
			}
			if (!dictionary3.ContainsKey(value4.Id))
			{
				continue;
			}
			foreach (KeyValuePair<string, string> value6 in catalogIdModel.Values)
			{
				string text7 = value6.Key?.Trim() ?? string.Empty;
				string text8 = value6.Value ?? string.Empty;
				flag = !set.Contains(text7);
				if (!flag)
				{
					int count = text8.Length;
					bool flag2 = ((count > 8192 || count == 0) ? true : false);
					flag = flag2;
				}
				if (flag || (dictionary4.TryGetValue(text7, out var value5) && !string.Equals(value5, text8, StringComparison.Ordinal)))
				{
					return false;
				}
				dictionary4[text7] = text8;
			}
		}
		lock (_syncRoot)
		{
			if (value < _length || (value == _length && string.Equals(text6, _text, StringComparison.OrdinalIgnoreCase) && string.Equals(catalogBaseFingerprintModel.CatalogBaseFingerprint ?? string.Empty, _text2, StringComparison.Ordinal)))
			{
				return false;
			}
			_dictionary = dictionary;
			_cache4 = dictionary3;
			_cache5 = dictionary4;
			_text = text6;
			_length = value;
			_text2 = catalogBaseFingerprintModel.CatalogBaseFingerprint ?? string.Empty;
		}
		return true;
	}

	internal static bool Matches(string value, string text)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return string.Equals(value, text, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool Validate2(string value)
	{
		try
		{
			JArray source = JArray.Create11(value ?? string.Empty);
			HashSet<Guid> _set = new HashSet<Guid>();
			return source.All(delegate(ParentModel parentModel25)
			{
				if (parentModel25 is JObject jObject)
				{
					ParentModel parentModel26 = jObject["Id"];
					if (parentModel26 != null && parentModel26.Type == BoosterX.UI.ObjectMode.String && Guid.TryParse(jObject["Id"].Value<string>(), out var result) && result != Guid.Empty && _set.Add(result))
					{
						ParentModel parentModel27 = jObject["Name"];
						if (parentModel27 != null && parentModel27.Type == BoosterX.UI.ObjectMode.String && !string.IsNullOrWhiteSpace(jObject["Name"].Value<string>()))
						{
							ParentModel parentModel28 = jObject["Type"];
							if (parentModel28 != null && parentModel28.Type == BoosterX.UI.ObjectMode.String && !string.IsNullOrWhiteSpace(jObject["Type"].Value<string>()) && jObject["Tweaks"] is JArray jArray)
							{
								return jArray.Count > 0;
							}
						}
					}
				}
				return false;
			});
		}
		catch (BoosterXException3)
		{
			return false;
		}
	}

	internal static bool TryGetValue2(string value, out HashSet<string> set)
	{
		set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			foreach (JObject item in JArray.Create11(value ?? string.Empty).OfType<JObject>())
			{
				string text = item["Name"]?.Value<string>()?.Trim();
				AddEntry(set, text);
				string[] array;
				if (!string.IsNullOrWhiteSpace(text))
				{
					array = new string[6] { "Desc", "Recommendation", "Nuances", "QuickDesk", "SimpleDesc", "DeepDesc" };
					foreach (string text2 in array)
					{
						set.Add(text + text2);
					}
				}
				array = new string[4] { "Description", "ExpDesc", "Group", "Category" };
				foreach (string key in array)
				{
					AddEntry(set, item[key]?.Value<string>());
				}
				array = new string[2] { "Alert", "WillBrake" };
				foreach (string key2 in array)
				{
					foreach (ParentModel item2 in (item[key2] as JArray) ?? new JArray())
					{
						AddEntry(set, item2.Value<string>());
					}
				}
				foreach (JObject item3 in item.GetParentModel6().OfType<JObject>())
				{
					AddEntry(set, item3["ValueName"]?.Value<string>());
				}
			}
			return true;
		}
		catch (BoosterXException3)
		{
			set.Clear();
			return false;
		}
	}

	private static void AddEntry(ISet<string> set, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			set.Add(text.Trim());
		}
	}

	private static bool IsValidCatalogBaseFingerprintModel(CatalogBaseFingerprintModel input)
	{
		Version version = GetVersion();
		if (Version.TryParse(input.MinAppVersion, out var result) && version >= result)
		{
			if (!string.IsNullOrWhiteSpace(input.MaxAppVersion))
			{
				if (Version.TryParse(input.MaxAppVersion, out var result2))
				{
					return version <= result2;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static Version GetVersion()
	{
		Version version;
		if (!Version.TryParse(ProcessService.GetText2()?.Replace(",", "."), out var result))
		{
			version = Assembly.GetExecutingAssembly().GetName().Version;
			if ((object)version == null)
			{
				return new Version(0, 0);
			}
		}
		else
		{
			version = result;
		}
		return version;
	}

	private static void ApplyRevisionModel(RevisionModel revisionModel)
	{
		WriteFile(GetText(), JsonConvert.FormatText13(revisionModel, (JsonSerializerResult3)0));
	}

	internal static string ReadFile(string value, long count)
	{
		FileInfo fileInfo = new FileInfo(value);
		if (fileInfo.Length <= 0L || fileInfo.Length > count)
		{
			throw new InvalidDataException($"Encrypted cache size is invalid: {fileInfo.Length} bytes.");
		}
		return PinCryptoService.Decrypt(File.ReadAllText(value, Encoding.UTF8));
	}

	internal static void WriteFile(string value, string text)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(value) ?? throw new InvalidDataException("Encrypted cache path has no directory."));
		string text2 = value + ".tmp";
		try
		{
			File.WriteAllText(text2, PinCryptoService.Encrypt(text), _uTF8Encoding);
			if (File.Exists(value))
			{
				File.Replace(text2, value, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text2, value);
			}
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	private static string FormatTextString(string value, string text)
	{
		return value.Trim() + "\n" + text.Trim();
	}

	private static bool TryGetValue3(string value, out string text, out string text2)
	{
		text = "tweaking-page";
		string text3;
		switch (value)
		{
		case "TasksPage":
			text3 = "tasks";
			break;
		case "AudioPage":
			text3 = "audio";
			break;
		case "NvidiaPage":
			text3 = "nvidia";
			break;
		case "DevicesPage":
			text3 = "devices";
			break;
		case "WinServices":
			text3 = "services";
			break;
		case "PlaceboPage":
			text3 = "placebo";
			break;
		case "DebloatPage":
			text3 = "apps";
			break;
		case "CleanUpPage":
			text3 = "cleanup";
			break;
		case "AutoRunsPage":
			text3 = "autoruns";
			break;
		case "FeaturesPage":
			text3 = "features";
			break;
		case "SecurityPage":
			text3 = "security";
			break;
		case "AddTweakPage":
		case "MyTweaksPage":
			text3 = "my-tweaks";
			break;
		case "TelemetryPage":
			text3 = "telemetry";
			break;
		case "PowerSettings":
			text3 = "power";
			break;
		case "BasicSettings":
			text3 = "basic-settings";
			break;
		case "InterruptsPage":
			text3 = "affinity";
			break;
		case "BiosTweakingPage":
			text3 = "bios";
			break;
		case "CustomizationPage":
			text3 = "customization";
			break;
		case "RegistryTweaksPage":
			text3 = "registry";
			break;
		case "NetworkAdapterPage":
			text3 = "network-adapter";
			break;
		case "WinServicesManagerPage":
			text3 = "services-manager";
			break;
		case "BackgroundProcessesPage":
			text3 = "background-processes";
			break;
		default:
			text3 = null;
			break;
		}
		text2 = text3;
		if (text2 != null)
		{
			return true;
		}
		text = "app-feature";
		switch (value)
		{
		case "MSIPage":
			text3 = "MSI Mode Tool";
			break;
		case "IFEOPage":
			text3 = "IFEO Manager";
			break;
		case "GameModeX":
			text3 = "GMX";
			break;
		case "ProcessXPage":
			text3 = "ProcessX";
			break;
		case "TrustedRunPage":
			text3 = "Trusted Run";
			break;
		case "GameReadyXPage":
			text3 = "GameReadyX";
			break;
		case "BiosModulePage":
			text3 = "BIOS";
			break;
		case "InternetTestPage":
			text3 = "InternetTest";
			break;
		case "StoreXPage":
		case "StoreXWelcomePage":
			text3 = "StoreX";
			break;
		case "AmdPboTunerPage":
		case "AmdPboWelcomePage":
			text3 = "AMD PBO Tuner";
			break;
		case "HardwareMonitorPage":
			text3 = "Hardware Monitor";
			break;
		case "SteamPage":
		case "SteamOptimizationPage":
			text3 = "Steam";
			break;
		case "ContextMenuEditorPage":
			text3 = "Context Menu Editor";
			break;
		case "BottleneckCheckerPage":
			text3 = "BottleneckChecker";
			break;
		case "CpuPerformanceStackPage":
			text3 = "CPU Performance Stack";
			break;
		default:
			text3 = null;
			break;
		}
		text2 = text3;
		return text2 != null;
	}

	private static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return string.Concat(sHA.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty)).Select((byte data19) => data19.ToString("X2")));
	}

	private void RunAction5(object value)
	{
		if (_semaphore.CurrentCount > 0)
		{
			RunSynchronizedAsync();
		}
	}

	private long CalculateValueResourcePathModel(ResourcePathModel resourcePathModel)
	{
		if (!_cache4.TryGetValue(resourcePathModel.Id, out var value))
		{
			return resourcePathModel.Revision;
		}
		return value.Revision;
	}
}
