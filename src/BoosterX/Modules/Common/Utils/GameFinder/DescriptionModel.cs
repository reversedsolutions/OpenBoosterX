using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class DescriptionModel : ObservableViewModelBase
{
	private readonly Action _callback;

	private Dictionary<string, ExistsModel> _hasPendingChanges = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, ExistsModel> _isEnabled = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);

	private bool _isEnabled2;

	private string _selectedOption;

	private string _text;

	private bool _isEnabled3;

	private double _statusOpacity = 1.0;

	private CancellationTokenSource _cts = new CancellationTokenSource();

	private readonly MaterialIconKindManager _materialIconKindManager;

	public string Name => LocalizationService.GetString(GetMaterialIconKindManager().GetText2());

	public string Description => LocalizationService.GetString(GetMaterialIconKindManager().GetText2() + "Desc");

	public MaterialIconKind Icon => GetMaterialIconKindManager().GetMaterialIconKind();

	public Visibility ProVisibility => Visibility.Collapsed;

	public Visibility ToggleVisibility
	{
		get
		{
			if (!GetMaterialIconKindManager().Validate2())
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility SelectionVisibility
	{
		get
		{
			if (!GetMaterialIconKindManager().Validate2())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility ActionVisibility => Visibility.Collapsed;

	public RelayCommand ActionCommand => null;

	public string ActionText => string.Empty;

	public MaterialIconKind ActionIcon => MaterialIconKind.Cog;

	public bool IsActionEnabled => false;

	public bool IsPolicyEnabled => GetMaterialIconKindManager().Validate4();

	public ObservableCollection<ValueModel4> Options { get; }

	public bool? IsEnabled
	{
		get
		{
			return ResolveBoolean(CreateExistsModel(_isEnabled));
		}
		set
		{
			if (!GetMaterialIconKindManager().Validate2() && GetMaterialIconKindManager().Validate4() && value.HasValue)
			{
				string[] @string = GetString();
				foreach (string key in @string)
				{
					_isEnabled[key] = GetMaterialIconKindManager().ResolveExistsModel(value.Value);
				}
				_isEnabled2 = false;
				_selectedOption = null;
				RunAction2();
				_callback();
			}
		}
	}

	public bool? IsToggleChecked
	{
		get
		{
			return IsEnabled;
		}
		set
		{
			IsEnabled = value;
		}
	}

	public ValueModel4 SelectedOption
	{
		get
		{
			return ResolveValueModel4(FormatTextExistsModel(CreateExistsModel(_isEnabled)));
		}
		set
		{
			if (GetMaterialIconKindManager().Validate2() && GetMaterialIconKindManager().Validate4() && value != null)
			{
				string[] @string = GetString();
				foreach (string key in @string)
				{
					_isEnabled[key] = GetMaterialIconKindManager().ResolveExistsModelString(value.Value);
				}
				_isEnabled2 = false;
				_selectedOption = null;
				RunAction2();
				_callback();
			}
		}
	}

	public Style CheckBoxStyle => LocalizationService.GetStyle(FormatText(GetMaterialIconKindManager().GetNullable2(), IsToggleChecked));

	public string ToggleText => string.Empty;

	public string StatusText
	{
		get
		{
			if (!GetMaterialIconKindManager().Validate4())
			{
				if (!string.IsNullOrWhiteSpace(GetMaterialIconKindManager().GetText11()))
				{
					return GetMaterialIconKindManager().GetText11();
				}
				return LocalizationService.GetString("Unavailable");
			}
			if (!string.IsNullOrWhiteSpace(_selectedOption))
			{
				if (!_selectedOption.StartsWith("SteamOptimization", StringComparison.Ordinal))
				{
					return LocalizationService.GetString("SteamOptimizationApplyFailed");
				}
				return LocalizationService.GetString(_selectedOption);
			}
			if (Validate2())
			{
				if (GetMaterialIconKindManager().Validate2())
				{
					if (SelectedOption != null)
					{
						return string.Format(LocalizationService.GetString("SteamOptimizationWillSet"), SelectedOption.Name);
					}
					return LocalizationService.GetString("SteamOptimizationWillRestoreOriginal");
				}
				bool? flag = ResolveBoolean(CreateExistsModel(_isEnabled));
				if (!flag.GetValueOrDefault())
				{
					if (flag != false)
					{
						return LocalizationService.GetString("SteamOptimizationWillRestoreOriginal");
					}
					return LocalizationService.GetString("willbedisabled");
				}
				return LocalizationService.GetString("willbeenabled");
			}
			if (_isEnabled2)
			{
				return LocalizationService.GetString("Applied");
			}
			if (GetMaterialIconKindManager().Validate2())
			{
				ValueModel4 valueModel = ResolveValueModel4(FormatTextExistsModel(CreateExistsModel(_hasPendingChanges)));
				if (valueModel != null)
				{
					return valueModel.Name;
				}
				if (!CreateBoolean(CreateExistsModel(_hasPendingChanges)))
				{
					return LocalizationService.GetString("Unknown");
				}
				return LocalizationService.GetString("SteamOptimizationDifferentAccountValues");
			}
			if (!TryGetValue(CreateExistsModel(_hasPendingChanges), out var count, out var count2))
			{
				return LocalizationService.GetString("Unknown");
			}
			if (count != count2)
			{
				if (count != 0)
				{
					return string.Format(LocalizationService.GetString("SteamOptimizationEnabledAccountCount"), count, count2);
				}
				return LocalizationService.GetString("disabled");
			}
			return LocalizationService.GetString("enabled");
		}
	}

	public Brush StatusForeground
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_selectedOption))
			{
				if (!GetMaterialIconKindManager().Validate2() && IsToggleChecked.HasValue)
				{
					if (IsToggleChecked.Value != (GetMaterialIconKindManager().GetNullable2() != false))
					{
						return VisualUtils.redColor;
					}
					return VisualUtils.mainColor;
				}
				if (!Validate2())
				{
					return VisualUtils.inactiveColor;
				}
				return VisualUtils.mainColor;
			}
			return VisualUtils.redColor;
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		private set
		{
			SetProperty(ref _statusOpacity, value, "StatusOpacity", null, Array.Empty<string>());
		}
	}

	public bool HasPendingChanges => !Matches(_hasPendingChanges, null);

	internal DescriptionModel(MaterialIconKindManager materialIconKindManager, Int64Handler2Manager int64Handler2Manager, Action callback)
	{
		_materialIconKindManager = materialIconKindManager;
		_callback = callback;
		Options = new ObservableCollection<ValueModel4>(materialIconKindManager.GetReadOnlyList().Select((CoreItem2 coreItem216) => new ValueModel4(coreItem216)));
		CleanupResources(int64Handler2Manager, null, flag2: false, null);
		_isEnabled3 = true;
	}

	internal MaterialIconKindManager GetMaterialIconKindManager()
	{
		return _materialIconKindManager;
	}

	internal static string FormatText(bool? enabled, bool? flag)
	{
		if (!flag.HasValue)
		{
			if (enabled != false)
			{
				return "InitialDashRightONSwitchStyle";
			}
			return "InitialDashRightONBadSwitchStyle";
		}
		if (enabled != false)
		{
			return StoredIsReversedHelper.FormatText(enabled: true, flag);
		}
		if (!flag.Value)
		{
			return "InitialLeftOFFGoodSwitchStyle";
		}
		return "InitialRightONBadSwitchStyle";
	}

	private bool Validate2()
	{
		return !Matches(_hasPendingChanges, _text);
	}

	internal void ApplyDictionary(Dictionary<string, ExistsModel> map, string text)
	{
		if (GetMaterialIconKindManager().GetBoosterXOptionKind31() == (BoosterXOptionKind31)0 && text != null)
		{
			if (map.TryGetValue(text, out var value))
			{
				_isEnabled[text] = value.CreateExistsModel();
			}
		}
		else
		{
			_isEnabled = ResolveDictionary(map);
		}
		_isEnabled2 = false;
		_selectedOption = null;
		RunAction2();
	}

	internal bool Matches(IReadOnlyDictionary<string, ExistsModel> map, string text)
	{
		if (text != null)
		{
			if (_isEnabled.TryGetValue(text, out var value) && map != null && map.TryGetValue(text, out var value2))
			{
				return value.Equals(value2);
			}
			return false;
		}
		ExistsModel value3;
		if (map != null && _isEnabled.Count == map.Count)
		{
			return _isEnabled.All((KeyValuePair<string, ExistsModel> keyValuePair4) => map.TryGetValue(keyValuePair4.Key, out value3) && keyValuePair4.Value.Equals(value3));
		}
		return false;
	}

	internal Dictionary<string, ExistsModel> GetDictionary()
	{
		return ResolveDictionary(_isEnabled);
	}

	internal void RunActionString(string value)
	{
		_text = ((GetMaterialIconKindManager().GetBoosterXOptionKind31() == (BoosterXOptionKind31)0) ? value : null);
		RunAction2();
	}

	internal void CleanupResources(Int64Handler2Manager int64Handler2Manager, IReadOnlyDictionary<string, ExistsModel> map, bool flag2, string text3)
	{
		_hasPendingChanges = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);
		if (GetMaterialIconKindManager().GetBoosterXOptionKind31() != 0)
		{
			if (int64Handler2Manager.GetDictionary2().TryGetValue(GetMaterialIconKindManager().GetText(), out var value))
			{
				_hasPendingChanges["@global"] = value.CreateExistsModel();
			}
		}
		else
		{
			foreach (DictionaryManager6 item in int64Handler2Manager.GetList())
			{
				if (item.GetDictionary2().TryGetValue(GetMaterialIconKindManager().GetText(), out var value2))
				{
					_hasPendingChanges[item.GetText()] = value2.CreateExistsModel();
				}
			}
		}
		_isEnabled = ((map == null) ? ResolveDictionary(_hasPendingChanges) : ResolveDictionary(map));
		_isEnabled2 = flag2;
		_selectedOption = text3;
		RunAction2();
	}

	private bool? ResolveBoolean(IEnumerable<ExistsModel> items)
	{
		if (!TryGetValue(items, out var count, out var count2))
		{
			return null;
		}
		if (count != count2)
		{
			if (count != 0)
			{
				return null;
			}
			return false;
		}
		return true;
	}

	private string FormatTextExistsModel(IEnumerable<ExistsModel> items)
	{
		string text = null;
		foreach (ExistsModel item in items)
		{
			if (GetMaterialIconKindManager().TryGetValueExistsModel(item, out var text2))
			{
				if (text == null || string.Equals(text, text2, StringComparison.Ordinal))
				{
					text = text2;
					continue;
				}
				return null;
			}
			return null;
		}
		return text;
	}

	private bool TryGetValue(IEnumerable<ExistsModel> items, out int count, out int count2)
	{
		count = 0;
		count2 = 0;
		foreach (ExistsModel item in items)
		{
			if (GetMaterialIconKindManager().TryGetValue(item, out var flag))
			{
				count += (flag ? 1 : 0);
				count2++;
				continue;
			}
			return false;
		}
		return count2 > 0;
	}

	private bool CreateBoolean(IEnumerable<ExistsModel> items)
	{
		ExistsModel[] array = items.ToArray();
		if (array.Length != 0)
		{
			return array.All(IsValidExistsModel);
		}
		return false;
	}

	private IEnumerable<ExistsModel> CreateExistsModel(IReadOnlyDictionary<string, ExistsModel> map)
	{
		if (_text != null)
		{
			if (map.TryGetValue(_text, out var value))
			{
				yield return value;
			}
			yield break;
		}
		foreach (ExistsModel value2 in map.Values)
		{
			yield return value2;
		}
	}

	private string[] GetString()
	{
		if (_text != null)
		{
			if (!_isEnabled.ContainsKey(_text))
			{
				return Array.Empty<string>();
			}
			return new string[1] { _text };
		}
		return _isEnabled.Keys.ToArray();
	}

	private ValueModel4 ResolveValueModel4(string value)
	{
		if (value != null)
		{
			return Options.FirstOrDefault((ValueModel4 valueModel420) => string.Equals(valueModel420.Value, value, StringComparison.Ordinal));
		}
		return null;
	}

	private static Dictionary<string, ExistsModel> ResolveDictionary(IReadOnlyDictionary<string, ExistsModel> map)
	{
		Dictionary<string, ExistsModel> dictionary;
		if (map != null)
		{
			dictionary = map.ToDictionary((KeyValuePair<string, ExistsModel> keyValuePair17) => keyValuePair17.Key, (KeyValuePair<string, ExistsModel> keyValuePair18) => keyValuePair18.Value.CreateExistsModel(), StringComparer.OrdinalIgnoreCase);
			if (dictionary != null)
			{
				goto IL_005d;
			}
		}
		dictionary = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);
		goto IL_005d;
		IL_005d:
		return dictionary;
	}

	private void RunAction2()
	{
		RunActionString(new string[4] { "IsEnabled", "IsToggleChecked", "SelectedOption", "HasPendingChanges" });
		if (!_isEnabled3)
		{
			RunActionString(new string[2] { "StatusText", "StatusForeground" });
		}
		else
		{
			CancelOperationAsync().ApplyTask(flag: false);
		}
	}

	private async Task CancelOperationAsync()
	{
		_cts.Cancel();
		_cts = new CancellationTokenSource();
		CancellationToken token = _cts.Token;
		try
		{
			await DoubleHelper3.ApplyDoubleAsyncDouble(CalculateValue, SetStatusOpacity, RunAction3, token);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
		}
	}

	private bool IsValidExistsModel(ExistsModel existsModel)
	{
		if (GetMaterialIconKindManager().TryGetValueExistsModel(existsModel, out var text))
		{
			return ResolveValueModel4(text) != null;
		}
		return false;
	}

	private double CalculateValue()
	{
		return StatusOpacity;
	}

	private void SetStatusOpacity(double value)
	{
		StatusOpacity = value;
	}

	private void RunAction3()
	{
		RunActionString(new string[2] { "StatusText", "StatusForeground" });
	}
}
