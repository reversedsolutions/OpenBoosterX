using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking.Modules;
using BoosterX.UI;
using Material.Icons;
using Microsoft.Win32;
using TsudaKageyu;

namespace BoosterX.Modules.Tweaking;

internal sealed class TweakingStateViewModel : ObservableViewModelBase
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(2, 2);

	private static readonly object _syncRoot = new object();

	private static readonly Dictionary<string, BitmapSource> _cache = new Dictionary<string, BitmapSource>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, bool> _cache2 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private readonly StableIdModelManager _stableIdModelManager;

	private readonly ProcessService2 _processService2;

	private readonly bool _isEnabled;

	private readonly Action<TweakingStateViewModel> _callback;

	private readonly IReadOnlyList<string> _warningText;

	private bool _canDelete;

	private bool _toDelete;

	private bool _sourcesEnabled;

	private SortMode _statusValue;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private BitmapSource _icon;

	private bool _isTerminating;

	private NameBModel _nameBModel;

	public string Key => _stableIdModelManager.GetStableIdModel().StableId;

	public string RowSignature => FormatTextStableIdModelManager(_stableIdModelManager);

	public string DisplayName => _stableIdModelManager.GetStableIdModel().DisplayName;

	public string Publisher => _stableIdModelManager.GetStableIdModel().Publisher;

	public string Version => _stableIdModelManager.GetStableIdModel().DisplayVersion;

	public string InstallLocation => _stableIdModelManager.GetStableIdModel().InstallLocation;

	public string UninstallSource => _stableIdModelManager.GetStableIdModel().Source.ToString();

	public string RegistryPath => _stableIdModelManager.GetStableIdModel().RegistryPath;

	public string MemoryText => FormatTextInt64(_stableIdModelManager.CreateInt64());

	public string CpuCyclesText => _stableIdModelManager.CreateUInt64().ToString("N0");

	public string OpenPortsText => _stableIdModelManager.CalculateValue().ToString();

	public bool CanUninstall => _stableIdModelManager.Validate();

	public bool IsTweakerModeEnabled
	{
		get
		{
			if (AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
			{
				return LicenseStateStore.IsProActive();
			}
			return false;
		}
	}

	public bool HasCleanupTargets
	{
		get
		{
			if (GetString().Count <= 0)
			{
				return _stableIdModelManager.GetList3().Any((KeyModel4 keyModel416) => keyModel416.Type != BoosterX.UI.FileMode.Service);
			}
			return true;
		}
	}

	public bool IsWidgetsGroup => TweakingModeHelper.IsValidStableIdModelManager6(_stableIdModelManager);

	public bool IsWebView2Runtime => TweakingModeHelper.IsValidStableIdModelManager5(_stableIdModelManager);

	public bool CanDelete
	{
		get
		{
			if (!_canDelete && !IsWidgetsGroup && Validate2(IsWebView2Runtime, IsTweakerModeEnabled))
			{
				if (!CanUninstall)
				{
					if (IsTweakerModeEnabled)
					{
						return HasCleanupTargets;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanToggleSources
	{
		get
		{
			if (!_canDelete)
			{
				if (!IsWidgetsGroup)
				{
					if (_stableIdModelManager.Validate2())
					{
						return Validate2(IsWebView2Runtime, IsTweakerModeEnabled);
					}
					return false;
				}
				return _nameBModel?.Validate2() ?? false;
			}
			return false;
		}
	}

	public bool IsSavedDisabled => _stableIdModelManager.GetFlag();

	public string UninstallToolTip
	{
		get
		{
			if (!_canDelete)
			{
				if (!IsWidgetsGroup)
				{
					if (IsWebView2Runtime && !IsTweakerModeEnabled)
					{
						return LocalizationService.GetString("BackgroundActivityTweakerModeRequired");
					}
					if (!CanDelete)
					{
						if (CanUninstall)
						{
							return LocalizationService.GetString("BackgroundProcessesNoUninstall");
						}
						return LocalizationService.GetString("BackgroundActivityNoInstalledAppDeleteToolTip");
					}
					return string.Empty;
				}
				return LocalizationService.GetString("BackgroundActivityWidgetsDeleteBlockedToolTip");
			}
			return LocalizationService.GetString("BackgroundActivityServiceCannotChange");
		}
	}

	public string SourcesToolTip
	{
		get
		{
			if (!_canDelete)
			{
				if (!IsWidgetsGroup)
				{
					if (IsWebView2Runtime && !IsTweakerModeEnabled)
					{
						return LocalizationService.GetString("BackgroundActivityTweakerModeRequired");
					}
					if (!CanToggleSources)
					{
						return LocalizationService.GetString("BackgroundActivityNoStartupSourcesToolTip");
					}
					return null;
				}
				return LocalizationService.GetString("BackgroundActivityWidgetsToggleToolTip");
			}
			return LocalizationService.GetString("BackgroundActivityServiceCannotChange");
		}
	}

	public string WarningText
	{
		get
		{
			if (_warningText.Count != 0)
			{
				return string.Join("\n\n", _warningText.Select(FormatText));
			}
			return string.Empty;
		}
	}

	public MaterialIconKind WarningIcon
	{
		get
		{
			if (!_warningText.Contains("BackgroundActivityWarningWindowsExperiencePack", StringComparer.Ordinal) && !IsWebView2Runtime)
			{
				return MaterialIconKind.AlertBox;
			}
			return MaterialIconKind.SkullScan;
		}
	}

	public SolidColorBrush WarningBrush
	{
		get
		{
			if (!IsWebView2Runtime)
			{
				return VisualUtils.yellowColor;
			}
			return VisualUtils.redColor;
		}
	}

	public Visibility WarningVisibility
	{
		get
		{
			if (_warningText.Count <= 0)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public ObservableCollection<TitleModel7> Groups { get; } = new ObservableCollection<TitleModel7>();


	public RelayCommand OpenInstallLocationCommand => new RelayCommand(ExecuteOpenInstallLocation);

	public RelayCommand TerminateAllProcessesCommand { get; }

	public bool HasRunningProcesses
	{
		get
		{
			if (!_canDelete)
			{
				return _stableIdModelManager.GetList().Any((KindModel kindModel17) => kindModel17.Kind == ProcessMode.Process && kindModel17.GetFlag() && kindModel17.ProcessId.HasValue);
			}
			return false;
		}
	}

	public Visibility TerminateAllProcessesVisibility
	{
		get
		{
			if (HasRunningProcesses && !IsTerminating)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public bool IsTerminating
	{
		get
		{
			return _isTerminating;
		}
		private set
		{
			if (SetProperty(ref _isTerminating, value, "IsTerminating", null, Array.Empty<string>()))
			{
				OnPropertyChanged("TerminateAllProcessesVisibility");
				RunAction5();
			}
		}
	}

	public string StatusLabel
	{
		get
		{
			if (IsTerminating)
			{
				return LocalizationService.GetString("BackgroundActivityTerminating");
			}
			return _statusValue switch
			{
				(SortMode)3 => string.Empty, 
				(SortMode)2 => string.Empty, 
				_ => LocalizationService.GetString("BackgroundProcessesBackgroundTasks"), 
			};
		}
	}

	public string StatusValue => _statusValue switch
	{
		(SortMode)3 => FormatTextInt64(_stableIdModelManager.CreateInt64()), 
		(SortMode)2 => UInt64Helper3.FormatText(_stableIdModelManager.CreateUInt64()), 
		_ => _stableIdModelManager.CreateInt32().ToString(), 
	};

	public string StatusSuffix
	{
		get
		{
			if (_statusValue != (SortMode)2)
			{
				return string.Empty;
			}
			return "Cycles";
		}
	}

	public Visibility StatusLabelVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(StatusLabel))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility StatusSuffixVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(StatusSuffix))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility MetricStatusVisibility
	{
		get
		{
			if (!HasQueuedAction)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility ActionStatusVisibility
	{
		get
		{
			if (!HasQueuedAction)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Thickness StatusValueMargin
	{
		get
		{
			if (StatusLabelVisibility != 0)
			{
				return new Thickness(0.0);
			}
			return new Thickness(6.0, 0.0, 0.0, 0.0);
		}
	}

	public string ActionStatusText
	{
		get
		{
			if (ToDelete)
			{
				return LocalizationService.GetString("BackgroundProcessesWillBeDeleted");
			}
			if (HasSourceChanges)
			{
				if (!SourcesEnabled)
				{
					return LocalizationService.GetString("BackgroundProcessesWillBeDisabled");
				}
				return LocalizationService.GetString("BackgroundProcessesWillBeEnabled");
			}
			if (IsSavedDisabled)
			{
				return LocalizationService.GetString("BackgroundActivityStartupDisabled");
			}
			return string.Empty;
		}
	}

	public SolidColorBrush ActionStatusBrush
	{
		get
		{
			if (!ValidateBoolean(ToDelete, HasSourceChanges, SourcesEnabled, IsSavedDisabled))
			{
				return VisualUtils.mainColor;
			}
			return VisualUtils.redColor;
		}
	}

	public SolidColorBrush StatusValueBrush => VisualUtils.mainColor;

	public SolidColorBrush StatusTextBrush
	{
		get
		{
			if (_statusValue != (SortMode)3)
			{
				return System.Windows.Media.Brushes.Gray;
			}
			return VisualUtils.mainColor;
		}
	}

	public bool HasSourceChanges
	{
		get
		{
			if (!IsWidgetsGroup)
			{
				if (CanToggleSources)
				{
					return SourcesEnabled != _isEnabled;
				}
				return false;
			}
			return _nameBModel?.HasChanges ?? false;
		}
	}

	public bool HasQueuedAction
	{
		get
		{
			if (!ToDelete && !HasSourceChanges && !IsSavedDisabled)
			{
				return IsTerminating;
			}
			return true;
		}
	}

	public BitmapSource Icon
	{
		get
		{
			return _icon;
		}
		private set
		{
			SetProperty(ref _icon, value, "Icon", null, Array.Empty<string>());
		}
	}

	public SortMode SortMode
	{
		get
		{
			return _statusValue;
		}
		set
		{
			if (SetProperty(ref _statusValue, value, "SortMode", null, Array.Empty<string>()))
			{
				OnPropertyChanged("StatusLabel");
				OnPropertyChanged("StatusValue");
				OnPropertyChanged("StatusSuffix");
				OnPropertyChanged("StatusLabelVisibility");
				OnPropertyChanged("StatusSuffixVisibility");
				OnPropertyChanged("StatusValueMargin");
				OnPropertyChanged("StatusTextBrush");
			}
		}
	}

	public bool ToDelete
	{
		get
		{
			return _toDelete;
		}
		set
		{
			if ((!value || CanDelete) && SetProperty(ref _toDelete, value, "ToDelete", null, new string[1] { "DeleteButtonText" }))
			{
				RunAction4();
			}
		}
	}

	public bool SourcesEnabled
	{
		get
		{
			return _sourcesEnabled;
		}
		set
		{
			if ((value == _isEnabled || CanToggleSources) && SetProperty(ref _sourcesEnabled, value, "SourcesEnabled", null, Array.Empty<string>()))
			{
				OnPropertyChanged("SourcesDisabled");
				RunAction5();
				CleanupResources();
			}
		}
	}

	public Style SourcesCheckBoxStyle => LocalizationService.GetStyle(FormatTextBoolean(SourcesEnabled, CanToggleSources));

	public bool SourcesDisabled
	{
		get
		{
			return !SourcesEnabled;
		}
		set
		{
			SourcesEnabled = !value;
		}
	}

	public string DeleteButtonText
	{
		get
		{
			if (!ToDelete)
			{
				return LocalizationService.GetString("BackgroundProcessesUninstall");
			}
			return LocalizationService.GetString("BackgroundProcessesCancel");
		}
	}

	public Visibility PublisherVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Publisher))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility VersionVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Version))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility InstallLocationVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(InstallLocation))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public Visibility RegistryPathVisibility
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(RegistryPath))
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public TweakingStateViewModel(StableIdModelManager stableIdModelManager, SortMode sortMode, Action<TweakingStateViewModel> callback = null)
	{
		_stableIdModelManager = stableIdModelManager;
		_canDelete = BackgroundProcessSafetyHelper.IsValidStableIdModelManager(stableIdModelManager);
		_processService2 = new ProcessService2();
		_statusValue = sortMode;
		_isEnabled = _stableIdModelManager.Validate3();
		_sourcesEnabled = _isEnabled;
		_callback = callback;
		_warningText = StableIdModelManagerHelper.ResolveString(_stableIdModelManager);
		TerminateAllProcessesCommand = new RelayCommand(ExecuteTerminateAllProcesses);
		if (IsWidgetsGroup)
		{
			UpdateUiAsync().ApplyTask(flag: false);
		}
	}

	private static string FormatText(string value)
	{
		return LocalizationService.GetString(StableIdModelManagerHelper.FormatText(value));
	}

	internal static bool ValidateBoolean(bool enabled, bool flag, bool flag2, bool flag3)
	{
		if (!enabled)
		{
			if (!flag)
			{
				return flag3;
			}
			return !flag2;
		}
		return true;
	}

	internal static bool Validate2(bool enabled, bool flag)
	{
		return !enabled || flag;
	}

	internal static string FormatTextBoolean(bool enabled, bool flag)
	{
		return StoredIsReversedHelper.FormatText(enabled: true, flag ? new bool?(enabled) : null);
	}

	public void RunAction2()
	{
		if (!_isEnabled2)
		{
			_isEnabled2 = true;
			UpdateAsync3().ApplyTask(flag: false);
		}
	}

	public void RunAction3()
	{
		if (!_isEnabled3)
		{
			_isEnabled3 = true;
			AddEntry();
		}
	}

	private void RunAction4()
	{
		RunAction5();
		if (ToDelete && CanDelete)
		{
			TweakQueueManager instance = TweakQueueManager.GetInstance();
			string key = Key;
			Func<ProcessService2> selector = GetProcessService2;
			DisplayNameModel displayNameModel = new DisplayNameModel();
			displayNameModel.SetStableIdModelManager(_stableIdModelManager);
			displayNameModel.DisplayName = DisplayName;
			displayNameModel.SetList(GetDisplayNameModel7());
			displayNameModel.SetListKeyModel4(IsTweakerModeEnabled ? _stableIdModelManager.GetList3().Where((KeyModel4 keyModel418) => keyModel418.Type != BoosterX.UI.FileMode.Service).ToList() : new List<KeyModel4>());
			displayNameModel.SetListString(IsTweakerModeEnabled ? GetString() : new List<string>());
			displayNameModel.SetList2(_warningText.ToList());
			displayNameModel.SetFlag(IsTweakerModeEnabled);
			instance.ComputeString(key, selector, displayNameModel, flag3: false, flag4: true);
		}
		else
		{
			TweakQueueManager.GetInstance().ValidateString<ProcessService2>(Key);
		}
	}

	private void RunAction5()
	{
		OnPropertyChanged("HasSourceChanges");
		OnPropertyChanged("HasQueuedAction");
		OnPropertyChanged("MetricStatusVisibility");
		OnPropertyChanged("ActionStatusVisibility");
		OnPropertyChanged("ActionStatusText");
		OnPropertyChanged("ActionStatusBrush");
	}

	private void CleanupResources()
	{
		if (_canDelete)
		{
			return;
		}
		if (IsWidgetsGroup)
		{
			if (_nameBModel != null)
			{
				_nameBModel.IsChecked = !SourcesEnabled;
			}
			return;
		}
		if (!HasSourceChanges)
		{
			TweakQueueManager.GetInstance().ValidateString<CustomNameModel2>("BackgroundProcessesSnapshot:" + Key);
			{
				foreach (KeyModel4 item in _stableIdModelManager.GetList3())
				{
					TweakQueueManager.GetInstance().ValidateString<AutorunsTweakService>(FormatTextKeyModel4(item));
				}
				return;
			}
		}
		TweakQueueManager instance = TweakQueueManager.GetInstance();
		string value = "BackgroundProcessesSnapshot:" + Key;
		Func<CustomNameModel2> selector = () => new CustomNameModel2();
		StableIdModelManagerEntry stableIdModelManagerEntry = new StableIdModelManagerEntry();
		stableIdModelManagerEntry.SetStableIdModelManager(_stableIdModelManager);
		stableIdModelManagerEntry.SetFlag(!SourcesEnabled);
		instance.ComputeString(value, selector, stableIdModelManagerEntry, flag3: false, flag4: true);
		foreach (KeyModel4 keyModel4 in _stableIdModelManager.GetList3())
		{
			string value2 = FormatTextKeyModel4(keyModel4);
			if (keyModel4.IsEnabled == SourcesEnabled)
			{
				TweakQueueManager.GetInstance().ValidateString<AutorunsTweakService>(value2);
				continue;
			}
			TweakQueueManager.GetInstance().ComputeString(value2, () => new AutorunsTweakService(ResolveAutorunVMService(keyModel4), flag: true), SourcesEnabled ? "Enable" : "Disable", flag3: false, flag4: true);
		}
	}

	public void RunAction6()
	{
		ToDelete = false;
		if (IsWidgetsGroup)
		{
			_nameBModel?.RunAction13();
		}
		else
		{
			SourcesEnabled = _isEnabled;
		}
	}

	public void RunAction7()
	{
		_canDelete = BackgroundProcessSafetyHelper.IsValidStableIdModelManager(_stableIdModelManager);
		if (IsWebView2Runtime && !IsTweakerModeEnabled)
		{
			RunAction6();
		}
		if (IsWidgetsGroup && _nameBModel != null)
		{
			_sourcesEnabled = !_nameBModel.IsChecked.GetValueOrDefault();
			OnPropertyChanged("SourcesEnabled");
			OnPropertyChanged("SourcesDisabled");
		}
		OnPropertyChanged("CanToggleSources");
		OnPropertyChanged("SourcesCheckBoxStyle");
		OnPropertyChanged("CanDelete");
		OnPropertyChanged("SourcesToolTip");
		OnPropertyChanged("UninstallToolTip");
		RunAction5();
	}

	private async Task UpdateUiAsync()
	{
		NameBModel nameBModel21 = (await TweaksResourceLoader.UpdateUiAsync(typeof(CustomizationPage), flag: false))?.FirstOrDefault((NameBModel nameBModel20) => string.Equals(nameBModel20.GetText4(), "W11Widgets", StringComparison.Ordinal));
		if (nameBModel21 == null)
		{
			return;
		}
		for (int i = 0; i < 250; i++)
		{
			if (nameBModel21._isEnabled3)
			{
				break;
			}
			await Task.Delay(20);
		}
		_nameBModel = nameBModel21;
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			_sourcesEnabled = !nameBModel21.IsChecked.GetValueOrDefault();
			OnPropertyChanged("SourcesEnabled");
			OnPropertyChanged("SourcesDisabled");
			OnPropertyChanged("SourcesCheckBoxStyle");
			OnPropertyChanged("CanToggleSources");
			OnPropertyChanged("SourcesToolTip");
			RunAction5();
		});
	}

	private static string FormatTextKeyModel4(KeyModel4 keyModel4)
	{
		return "BackgroundProcessesSource:" + keyModel4.Key;
	}

	private static AutorunVMService ResolveAutorunVMService(KeyModel4 keyModel4)
	{
		return new AutorunVMService
		{
			Type = keyModel4.Type,
			Name = keyModel4.Name,
			ARPath = keyModel4.Path,
			Runs = keyModel4.Runs,
			Description = keyModel4.Name
		};
	}

	private void AddEntry()
	{
		AddEntryString("BackgroundProcessesProcesses", ProcessMode.Process);
		AddEntryString("BackgroundProcessesServices", ProcessMode.Service);
		AddEntryString("BackgroundProcessesAutoruns", ProcessMode.Autorun);
		AddEntryString("BackgroundProcessesTasks", ProcessMode.Task);
		if (_stableIdModelManager.GetList4().Count > 1)
		{
			TitleModel7 titleModel = new TitleModel7
			{
				Title = LocalizationService.GetString("Features")
			};
			foreach (StableIdModel item in _stableIdModelManager.GetList4().OrderBy((StableIdModel stableIdModel21) => stableIdModel21.DisplayName, StringComparer.CurrentCultureIgnoreCase))
			{
				string text = ((item.Source == RegistryMode.Uwp) ? "AppX" : "MSI/Win32");
				titleModel.Items.Add(ResolveTextModel5(item.DisplayName + " | " + text, string.Empty, (TweakingStateOption)0));
			}
			Groups.Add(titleModel);
		}
		if (_stableIdModelManager.GetList2().Count <= 0)
		{
			return;
		}
		TitleModel7 titleModel2 = new TitleModel7
		{
			Title = LocalizationService.GetString("BackgroundProcessesOpenPorts")
		};
		foreach (ProcessIdModel2 item2 in _stableIdModelManager.GetList2().OrderBy((ProcessIdModel2 processIdModel22) => processIdModel22.GetText()).ThenBy((ProcessIdModel2 processIdModel23) => processIdModel23.GetNumber()))
		{
			titleModel2.Items.Add(ResolveTextModel5(item2.GetText4(), string.Empty, (TweakingStateOption)0));
		}
		Groups.Add(titleModel2);
	}

	private List<DisplayNameModel7> GetDisplayNameModel7()
	{
		IEnumerable<StableIdModel> source;
		if (_stableIdModelManager.GetList4().Count <= 0)
		{
			IEnumerable<StableIdModel> enumerable = new StableIdModel[1] { _stableIdModelManager.GetStableIdModel() };
			source = enumerable;
		}
		else
		{
			IEnumerable<StableIdModel> enumerable = _stableIdModelManager.GetList4();
			source = enumerable;
		}
		return source.Where((StableIdModel stableIdModel24) => stableIdModel24?.IsUninstallable ?? false).GroupBy((StableIdModel stableIdModel25) => stableIdModel25.StableId, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, StableIdModel> grouping26) => grouping26.First())
			.Select(delegate(StableIdModel stableIdModel27)
			{
				DisplayNameModel7 displayNameModel = new DisplayNameModel7();
				displayNameModel.DisplayName = stableIdModel27.DisplayName;
				displayNameModel.Source = stableIdModel27.Source;
				displayNameModel.Command = stableIdModel27.PreferredUninstallString;
				displayNameModel.SetText(stableIdModel27.PackageName);
				return displayNameModel;
			})
			.ToList();
	}

	private List<string> GetString()
	{
		return _stableIdModelManager.GetList().Where((KindModel kindModel28) => kindModel28.Kind == ProcessMode.Service).Select((KindModel kindModel29) => string.IsNullOrWhiteSpace(kindModel29.Description) ? kindModel29.GetKeyModel4()?.Name : kindModel29.Description)
			.Where((string value30) => !string.IsNullOrWhiteSpace(value30))
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	private void AddEntryString(string value, ProcessMode processMode)
	{
		List<KindModel> list = _stableIdModelManager.GetList().Where((KindModel kindModel4) => kindModel4.Kind == processMode).ToList();
		if (list.Count == 0)
		{
			return;
		}
		TitleModel7 titleModel = new TitleModel7
		{
			Title = LocalizationService.GetString(value)
		};
		foreach (KindModel item in list)
		{
			string text = item.Name ?? string.Empty;
			string text2 = FormatTextKindModel(item);
			if (!string.IsNullOrWhiteSpace(text2))
			{
				text = text + " | " + text2;
			}
			if (item.ProcessId.HasValue)
			{
				text += $" | PID {item.ProcessId.Value}";
			}
			if (item.GetNumber() > 0L)
			{
				text = text + " | " + LocalizationService.GetString("BackgroundProcessesMemory") + ": " + FormatTextInt64(item.GetNumber());
			}
			if (item.GetUInt64() > 0L)
			{
				text += string.Format(" | {0}: {1:N0}", LocalizationService.GetString("BackgroundProcessesCpuCycles"), item.GetUInt64());
			}
			TryResolve(item, out var text3, out var tweakingStateOption);
			TextModel5 textModel = ResolveTextModel5(text, text3, tweakingStateOption);
			textModel.PathText = item.Path ?? string.Empty;
			titleModel.Items.Add(textModel);
		}
		Groups.Add(titleModel);
	}

	private static string FormatTextKindModel(KindModel kindModel)
	{
		if (kindModel == null)
		{
			return string.Empty;
		}
		ProcessMode kind = kindModel.Kind;
		if ((uint)kind <= 1u)
		{
			if (!kindModel.GetFlag())
			{
				return LocalizationService.GetString("BackgroundActivityNotRunning");
			}
			return LocalizationService.GetString("BackgroundActivityRunning");
		}
		kind = kindModel.Kind;
		if ((uint)(kind - 3) <= 1u)
		{
			KeyModel4 keyModel = kindModel.GetKeyModel4();
			if (keyModel == null || !keyModel.IsEnabled)
			{
				return LocalizationService.GetString("BackgroundActivityStartupDisabled");
			}
			return LocalizationService.GetString("BackgroundActivityStartupEnabled");
		}
		return string.Empty;
	}

	private static TextModel5 ResolveTextModel5(string value, string text, TweakingStateOption tweakingStateOption)
	{
		return new TextModel5
		{
			Text = value,
			OpenPath = (text ?? string.Empty),
			OpenTargetKind = tweakingStateOption,
			OpenCommand = new RelayCommand(delegate
			{
				OpenInstallLocation(text, tweakingStateOption);
			})
		};
	}

	private async Task TerminateAllProcessesAsync()
	{
		if (IsTerminating || !HasRunningProcesses)
		{
			return;
		}
		IsTerminating = true;
		bool isEnabled = true;
		Task task = Task.Delay(TimeSpan.FromSeconds(2.0));
		try
		{
			List<KindModel> list = _stableIdModelManager.GetList().Where((KindModel kindModel31) => kindModel31.Kind == ProcessMode.Process && kindModel31.GetFlag() && kindModel31.ProcessId.HasValue).GroupBy((KindModel kindModel32) => kindModel32.ProcessId.Value)
				.Select((IGrouping<int, KindModel> grouping33) => grouping33.First())
				.ToList();
			await Task.Run(delegate
			{
				foreach (KindModel item in list)
				{
					try
					{
						isEnabled &= Matches(item.ProcessId.Value, item.Path);
					}
					catch (Exception exception2)
					{
						isEnabled = false;
						AppLogger.WarnString($"[BackgroundProcessAppVM] Failed to terminate PID {item.ProcessId.Value}", exception2);
					}
				}
			});
		}
		catch (Exception exception)
		{
			isEnabled = false;
			AppLogger.WarnString("[BackgroundProcessAppVM] Failed to terminate processes for " + DisplayName, exception);
		}
		await task;
		IsTerminating = false;
		if (isEnabled)
		{
			_callback?.Invoke(this);
		}
	}

	private static bool Matches(int value, string text)
	{
		if (value > 0 && value != Process.GetCurrentProcess().Id)
		{
			using Process process = Process.GetProcessById(value);
			string text2 = WindowsPathHelper.FormatText(process.MainModule?.FileName);
			string text3 = WindowsPathHelper.FormatText(text);
			if (!string.IsNullOrWhiteSpace(text2) && !string.IsNullOrWhiteSpace(text3) && string.Equals(text2, text3, StringComparison.OrdinalIgnoreCase) && !BackgroundProcessSafetyHelper.ContainsItem(text2, BackgroundProcessSafetyHelper.FormatText(text2)))
			{
				process.Kill();
				process.WaitForExit(3000);
				return process.HasExited;
			}
			AppLogger.Warn($"[BackgroundProcessAppVM] Refusing to terminate protected, reused or mismatched PID {value}");
			return false;
		}
		return false;
	}

	private static void TryResolve(KindModel kindModel, out string text, out TweakingStateOption tweakingStateOption)
	{
		text = string.Empty;
		tweakingStateOption = (TweakingStateOption)0;
		if (kindModel == null)
		{
			return;
		}
		if (kindModel.Kind == ProcessMode.Service)
		{
			text = kindModel.GetKeyModel4()?.Path;
			tweakingStateOption = ((!string.IsNullOrWhiteSpace(text)) ? ((TweakingStateOption)3) : ((TweakingStateOption)0));
			return;
		}
		if (kindModel.GetKeyModel4() != null)
		{
			text = kindModel.GetKeyModel4().Path;
			tweakingStateOption = kindModel.GetKeyModel4().Type switch
			{
				BoosterX.UI.FileMode.File => (TweakingStateOption)2, 
				BoosterX.UI.FileMode.Registry => (TweakingStateOption)3, 
				BoosterX.UI.FileMode.Task => (TweakingStateOption)4, 
				BoosterX.UI.FileMode.Service => (TweakingStateOption)3, 
				_ => (TweakingStateOption)0, 
			};
			if (tweakingStateOption != 0)
			{
				return;
			}
		}
		text = kindModel.Path;
		tweakingStateOption = ((!string.IsNullOrWhiteSpace(text)) ? ((TweakingStateOption)1) : ((TweakingStateOption)0));
	}

	private static void OpenInstallLocation(string value, TweakingStateOption tweakingStateOption)
	{
		try
		{
			switch (tweakingStateOption)
			{
			case (TweakingStateOption)1:
				LaunchProcessString(value);
				break;
			case (TweakingStateOption)2:
				LaunchProcess(value);
				break;
			case (TweakingStateOption)3:
				WriteRegistryValue(value);
				break;
			case (TweakingStateOption)4:
				ProcessUtilsHelper.LaunchProcess6("control schedtasks");
				break;
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[BackgroundProcesses] Failed to open detail location", exception);
		}
	}

	private static void LaunchProcess(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			string text = WindowsPathHelper.FormatTextString(value);
			if (Directory.Exists(text))
			{
				Process.Start("explorer.exe", "\"" + text + "\"");
			}
			else
			{
				LaunchProcessString(value);
			}
		}
	}

	private static void LaunchProcessString(string value)
	{
		value = WindowsPathHelper.FormatText(value);
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		if (File.Exists(value))
		{
			Process.Start("explorer.exe", "/select,\"" + value + "\"");
			return;
		}
		string text = WindowsPathHelper.FormatTextString(value);
		if (Directory.Exists(text))
		{
			Process.Start("explorer.exe", "\"" + text + "\"");
		}
	}

	private static void WriteRegistryValue(string value)
	{
		value = FormatTextString(value);
		if (!string.IsNullOrWhiteSpace(value))
		{
			ProcessUtilsHelper.LaunchProcess3("taskkill /F /IM regedit.exe");
			Registry.SetValue("HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Applets\\Regedit", "LastKey", value);
			ProcessUtilsHelper.LaunchProcess6("regedit");
		}
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim();
		if (value.StartsWith("Microsoft.Win32.RegistryKey", StringComparison.OrdinalIgnoreCase))
		{
			int num = value.IndexOf(':');
			if (num >= 0 && num + 1 < value.Length)
			{
				value = value.Substring(num + 1).Trim();
			}
		}
		if (value.StartsWith("Computer\\", StringComparison.OrdinalIgnoreCase))
		{
			value = value.Substring(9).Trim();
		}
		if (value.StartsWith("HKEY_", StringComparison.OrdinalIgnoreCase))
		{
			return value;
		}
		string[] array = value.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return string.Empty;
		}
		string text = FormatText2(array[0]);
		if (string.IsNullOrWhiteSpace(text))
		{
			return value;
		}
		int num2 = 1;
		if (array.Length > 1 && (array[1].Equals("Registry64", StringComparison.OrdinalIgnoreCase) || array[1].Equals("Registry32", StringComparison.OrdinalIgnoreCase) || array[1].Equals("Default", StringComparison.OrdinalIgnoreCase)))
		{
			num2 = 2;
		}
		string text2 = ((num2 < array.Length) ? string.Join("\\", array.Skip(num2)) : string.Empty);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text + "\\" + text2;
		}
		return text;
	}

	private static string FormatText2(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim();
		if (value.StartsWith("RegistryHive.", StringComparison.OrdinalIgnoreCase))
		{
			value = value.Substring(13);
		}
		switch (value.ToUpperInvariant())
		{
		case "HKU":
		case "USERS":
			return "HKEY_USERS";
		case "HKCU":
		case "CURRENTUSER":
			return "HKEY_CURRENT_USER";
		case "HKCR":
		case "CLASSESROOT":
			return "HKEY_CLASSES_ROOT";
		case "HKLM":
		case "LOCALMACHINE":
			return "HKEY_LOCAL_MACHINE";
		case "HKCC":
		case "CURRENTCONFIG":
			return "HKEY_CURRENT_CONFIG";
		default:
			return string.Empty;
		}
	}

	private async Task UpdateAsync3()
	{
		try
		{
			string value = await Task.Run((Func<string>)GetText);
			if (!string.IsNullOrWhiteSpace(value))
			{
				Icon = await RunSynchronizedAsync(value);
			}
		}
		catch
		{
			Icon = null;
		}
	}

	private static async Task<BitmapSource> RunSynchronizedAsync(string value)
	{
		lock (_syncRoot)
		{
			if (_cache.TryGetValue(value, out var value2))
			{
				return value2;
			}
		}
		await _semaphore.WaitAsync();
		try
		{
			lock (_syncRoot)
			{
				if (_cache.TryGetValue(value, out var value3))
				{
					return value3;
				}
			}
			BitmapSource bitmapSource = await Task.Run(async () => await FileUtilsService.UpdateUiAsync(value));
			if (bitmapSource != null && bitmapSource.CanFreeze)
			{
				bitmapSource.Freeze();
			}
			lock (_syncRoot)
			{
				_cache[value] = bitmapSource;
			}
			return bitmapSource;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private string FormatText3(bool enabled)
	{
		List<string> list = ResolveString(enabled).Select(WindowsPathHelper.FormatText).Where((string value34) => !string.IsNullOrWhiteSpace(value34) && File.Exists(value34)).Distinct(StringComparer.OrdinalIgnoreCase)
			.OrderByDescending(CalculateValue)
			.ToList();
		return list.FirstOrDefault(ValidateString) ?? ByteHelper.Compute(list);
	}

	private IEnumerable<string> ResolveString(bool enabled)
	{
		if (!string.IsNullOrWhiteSpace(_stableIdModelManager.GetStableIdModel().DisplayIcon))
		{
			yield return _stableIdModelManager.GetStableIdModel().DisplayIcon;
		}
		foreach (KeyModel4 item in _stableIdModelManager.GetList3())
		{
			yield return item.CleanLaunchPath;
			yield return item.Runs;
		}
		if (enabled)
		{
			foreach (string item2 in GetString2())
			{
				yield return item2;
			}
		}
		foreach (KindModel item3 in _stableIdModelManager.GetList().Where((KindModel kindModel35) => kindModel35.Kind == ProcessMode.Process).OrderByDescending((KindModel kindModel36) => kindModel36.GetUInt64())
			.ThenByDescending((KindModel kindModel37) => kindModel37.GetNumber()))
		{
			yield return item3.Path;
			if (MatchesKindModel(item3))
			{
				yield return item3.GetText4();
			}
		}
		foreach (KindModel item4 in _stableIdModelManager.GetList().Where((KindModel kindModel38) => kindModel38.Kind != ProcessMode.Process))
		{
			yield return item4.Path;
		}
	}

	private IEnumerable<string> GetString2()
	{
		List<string> list = new List<string>();
		AddEntryCollection(list, _stableIdModelManager.GetStableIdModel().InstallLocation);
		AddEntry2(list, _stableIdModelManager.GetStableIdModel().DisplayIcon);
		AddEntry2(list, _stableIdModelManager.GetStableIdModel().UninstallString);
		AddEntry2(list, _stableIdModelManager.GetStableIdModel().QuietUninstallString);
		foreach (KindModel item in _stableIdModelManager.GetList())
		{
			string text = WindowsPathHelper.FormatText(item.Path);
			AddEntryCollection(list, text);
			AddEntry2(list, text);
			if (MatchesKindModel(item))
			{
				AddEntryCollection(list, item.GetText4());
			}
		}
		return list.Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists).SelectMany(ResolveString2)
			.Concat(GetString3())
			.GroupBy((string value39) => value39, StringComparer.OrdinalIgnoreCase)
			.Select((IGrouping<string, string> grouping40) => grouping40.First())
			.OrderByDescending(CalculateValue)
			.ToList();
	}

	private IEnumerable<string> GetString3()
	{
		string text = WindowsPathHelper.FormatTextString(_stableIdModelManager.GetStableIdModel().InstallLocation);
		if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
		{
			try
			{
				return Directory.GetDirectories(text, "*", SearchOption.TopDirectoryOnly).Take(32).SelectMany(ResolveString2)
					.Take(128)
					.ToList();
			}
			catch
			{
				return Enumerable.Empty<string>();
			}
		}
		return Enumerable.Empty<string>();
	}

	private bool MatchesKindModel(KindModel kindModel)
	{
		string text = WindowsPathHelper.FormatText(kindModel?.GetText4());
		if (!string.IsNullOrWhiteSpace(text) && File.Exists(text) && !WindowsPathHelper.Validate2(text))
		{
			string path = WindowsPathHelper.FormatText(kindModel.Path);
			string directoryName = Path.GetDirectoryName(text);
			string directoryName2 = Path.GetDirectoryName(path);
			if (!string.IsNullOrWhiteSpace(directoryName) && string.Equals(directoryName, directoryName2, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			string text2 = WindowsPathHelper.FormatText4(text);
			return WindowsPathHelper.ContainsItemString(_stableIdModelManager.GetStableIdModel().DisplayName, text2, text);
		}
		return false;
	}

	private static bool ValidateString(string value)
	{
		lock (_syncRoot)
		{
			if (_cache2.TryGetValue(value, out var value2))
			{
				return value2;
			}
		}
		bool flag = false;
		try
		{
			Icon[] allIcons = new IconExtractor(value).GetAllIcons();
			flag = allIcons != null && allIcons.Length != 0;
		}
		catch
		{
			flag = false;
		}
		lock (_syncRoot)
		{
			_cache2[value] = flag;
			return flag;
		}
	}

	private static void AddEntryCollection(ICollection<string> items, string text)
	{
		string text2 = WindowsPathHelper.FormatTextString(text);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			items.Add(text2);
		}
	}

	private static void AddEntry2(ICollection<string> items, string text)
	{
		try
		{
			string text2 = WindowsPathHelper.FormatText(text);
			if (string.IsNullOrWhiteSpace(text2))
			{
				return;
			}
			string text3;
			if (!File.Exists(text2))
			{
				text3 = WindowsPathHelper.FormatTextString(text2);
				if (text3 == null)
				{
					goto IL_002d;
				}
			}
			else
			{
				text3 = Path.GetDirectoryName(text2);
				if (text3 == null)
				{
					goto IL_002d;
				}
			}
			goto IL_0033;
			IL_0033:
			string text4 = Directory.GetParent(text3)?.FullName;
			if (!string.IsNullOrWhiteSpace(text4))
			{
				items.Add(text4);
			}
			return;
			IL_002d:
			text3 = string.Empty;
			goto IL_0033;
		}
		catch
		{
		}
	}

	private static IEnumerable<string> ResolveString2(string value)
	{
		try
		{
			return Directory.GetFiles(value, "*.exe", SearchOption.TopDirectoryOnly);
		}
		catch
		{
			return Enumerable.Empty<string>();
		}
	}

	private int CalculateValue(string value)
	{
		string text2 = Path.GetFileNameWithoutExtension(value) ?? string.Empty;
		string text = WindowsPathHelper.FormatText4(value);
		int num = 0;
		if (WindowsPathHelper.ContainsItemString(_stableIdModelManager.GetStableIdModel().DisplayName, text, value))
		{
			num += 500;
		}
		if (string.Equals(WindowsPathHelper.FormatText(_stableIdModelManager.GetStableIdModel().DisplayIcon), WindowsPathHelper.FormatText(value), StringComparison.OrdinalIgnoreCase))
		{
			num += 350;
		}
		if (WindowsPathHelper.Matches(value, _stableIdModelManager.GetStableIdModel().InstallLocation))
		{
			num += 250;
		}
		if (_stableIdModelManager.GetList().Any((KindModel kindModel10) => WindowsPathHelper.ContainsItemString(kindModel10.Name, text, value)))
		{
			num += 400;
		}
		if (_stableIdModelManager.GetList().Any((KindModel kindModel11) => string.Equals(Path.GetFileNameWithoutExtension(WindowsPathHelper.FormatText(kindModel11.Path)), text2, StringComparison.OrdinalIgnoreCase)))
		{
			num += 150;
		}
		string text3 = text2.ToLowerInvariant();
		if (text3.Contains("service") || text3.Contains("helper") || text3.Contains("update") || text3.Contains("setup") || text3.Contains("uninstall") || text3.Contains("crash"))
		{
			num -= 250;
		}
		if (text3.EndsWith("d", StringComparison.OrdinalIgnoreCase))
		{
			num -= 50;
		}
		return num;
	}

	private static string FormatTextInt64(long value)
	{
		if ((double)value < 1024.0)
		{
			return $"{value} B";
		}
		if ((double)value < 1048576.0)
		{
			return $"{(double)value / 1024.0:F1} KB";
		}
		if ((double)value < 1073741824.0)
		{
			return $"{(double)value / 1024.0 / 1024.0:F1} MB";
		}
		return $"{(double)value / 1024.0 / 1024.0 / 1024.0:F1} GB";
	}

	public static string FormatTextStableIdModelManager(StableIdModelManager stableIdModelManager)
	{
		if (stableIdModelManager == null)
		{
			return string.Empty;
		}
		string text = string.Join(";", stableIdModelManager.GetList().Select((KindModel kindModel41) => $"{kindModel41.Kind}:{kindModel41.Name}:{kindModel41.Path}:{kindModel41.ProcessId}:{kindModel41.GetFlag()}:{kindModel41.GetKeyModel4()?.IsEnabled}"));
		string text2 = string.Join(";", stableIdModelManager.GetList3().Select((KeyModel4 keyModel442) => $"{keyModel442.Key}:{keyModel442.IsEnabled}:{keyModel442.Runs}"));
		string text3 = string.Join(";", stableIdModelManager.GetList4().Select((StableIdModel stableIdModel43) => stableIdModel43.StableId));
		return $"{stableIdModelManager.GetStableIdModel()?.StableId}:{stableIdModelManager.GetFlag()}:{stableIdModelManager.CreateInt32()}:{stableIdModelManager.CreateUInt64()}:{stableIdModelManager.CreateInt64()}:{stableIdModelManager.CalculateValue()}:{text}:{text2}:{text3}";
	}

	private void ExecuteTerminateAllProcesses(object value)
	{
		TerminateAllProcessesAsync().ApplyTask(flag: false);
	}

	private void ExecuteOpenInstallLocation(object value)
	{
		OpenInstallLocation(InstallLocation, (TweakingStateOption)2);
	}

	private ProcessService2 GetProcessService2()
	{
		return _processService2;
	}

	private string GetText()
	{
		return FormatText3(enabled: true);
	}
}
