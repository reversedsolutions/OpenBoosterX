using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class DisplayNameModel2 : ObservableViewModelBase
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public DisplayNameModel2 DisplayNameModel2;

		public List<ProcessPathModel> List;

		internal void ResetState()
		{
			DisplayNameModel2.ActionProcessSuggestions.Clear();
			foreach (ProcessPathModel item in List)
			{
				DisplayNameModel2.ActionProcessSuggestions.Add(item);
			}
		}
	}

	private readonly ExeNameModel _name;

	private readonly IRegistry4 _registry4;

	private readonly IReadOnlyList<DisplayNameModel16> _list;

	private readonly IReadOnlyList<DisplayNameModel16> _list2;

	private readonly IReadOnlyList<DisplayNameModel16> _list3;

	private readonly RegistryService7 _registryService7;

	private readonly CoreItem22 _coreItem22;

	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private AppMode _processType;

	private string _gameName;

	private bool _enabled;

	private bool _clearRamCache;

	private DisplayNameModel16 _selectedCpuPriority;

	private DisplayNameModel16 _selectedIoPriority;

	private DisplayNameModel16 _selectedPagePriority;

	private DisableHyperThreadingMode _affinityPreset;

	private bool _isEnabled4;

	private int _affinityDelaySeconds;

	private string _exePath;

	private ImageSource _icon;

	private bool _disableFullscreenOptimizations;

	private bool _highDpiAware;

	private bool _isEnabled5;

	private ExePathModel _exePathModel;

	private GuidModel _powerPlanOnStart;

	private GuidModel _powerPlanOnExit;

	private TitleModel13 _selectedPriorityPreset;

	public Style EnabledStyle2 = LocalizationService.GetStyle("InitialRightONSwitchStyle");

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private SolidColorBrush _statusColor2 = VisualUtils.greenColor;

	private double _statusOpacity;

	public string Name => _name.GetText();

	public string DisplayName
	{
		get
		{
			string value = _name.ExeName;
			if (string.IsNullOrWhiteSpace(value))
			{
				string name = Name;
				value = ((name != null && name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) ? Name : (Name + ".exe"));
			}
			return FormatText(value);
		}
	}

	public string ExeName => DisplayName;

	public string GameName
	{
		get
		{
			return _gameName;
		}
		set
		{
			if (SetProperty(ref _gameName, value, "GameName", null, Array.Empty<string>()))
			{
				_name.RunAction(value);
				OnPropertyChanged("Title");
			}
		}
	}

	public Style EnabledStyle
	{
		get
		{
			return EnabledStyle2;
		}
		set
		{
			SetProperty(ref EnabledStyle2, value, "EnabledStyle", null, Array.Empty<string>());
		}
	}

	public string Title
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(GameName))
			{
				return GameName;
			}
			return DisplayName;
		}
	}

	public string ExePath
	{
		get
		{
			return _exePath;
		}
		set
		{
			if (SetProperty(ref _exePath, value, "ExePath", null, Array.Empty<string>()))
			{
				_name.ExecutablePath = value;
				RunAction11();
				RunAction4();
			}
		}
	}

	public ImageSource Icon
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

	public bool DisableFullscreenOptimizations
	{
		get
		{
			return _disableFullscreenOptimizations;
		}
		set
		{
			if (SetProperty(ref _disableFullscreenOptimizations, value, "DisableFullscreenOptimizations", null, Array.Empty<string>()))
			{
				RunAction5();
			}
		}
	}

	public bool HighDpiAware
	{
		get
		{
			return _highDpiAware;
		}
		set
		{
			if (SetProperty(ref _highDpiAware, value, "HighDpiAware", null, Array.Empty<string>()))
			{
				RunAction5();
			}
		}
	}

	public AppMode ProcessType
	{
		get
		{
			return _processType;
		}
		set
		{
			if (SetProperty(ref _processType, value, "ProcessType", null, new string[1] { "ProcessTypeDisplay" }))
			{
				_name.ApplyAppMode(value);
			}
		}
	}

	public string ProcessTypeDisplay => _processType.ToString();

	public bool IsSystemProcess => ContainsItem(ExeName);

	public bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			if (SetProperty(ref _enabled, value, "Enabled", null, Array.Empty<string>()))
			{
				_name.Enabled = value;
				RunAction6();
				RunAction7();
				RunAction2();
			}
		}
	}

	public bool ClearRamCache
	{
		get
		{
			return _clearRamCache;
		}
		set
		{
			if (SetProperty(ref _clearRamCache, value, "ClearRamCache", null, Array.Empty<string>()))
			{
				_name.ClearRamCache = value;
			}
		}
	}

	public ObservableCollection<DisplayNameModel16> CpuPriorityOptions { get; }

	public ObservableCollection<DisplayNameModel16> IoPriorityOptions { get; }

	public ObservableCollection<DisplayNameModel16> PagePriorityOptions { get; }

	public ObservableCollection<TitleModel13> PriorityPresets { get; }

	public DisplayNameModel16 SelectedCpuPriority
	{
		get
		{
			DisplayNameModel16 displayNameModel = _selectedCpuPriority;
			if (displayNameModel == null)
			{
				IReadOnlyList<DisplayNameModel16> list = _list;
				if (list == null)
				{
					return null;
				}
				displayNameModel = list.FirstOrDefault();
			}
			return displayNameModel;
		}
		set
		{
			value = ResolveDisplayNameModel162(value, _list) ?? _selectedCpuPriority;
			if (value != null && SetProperty(ref _selectedCpuPriority, value, "SelectedCpuPriority", null, Array.Empty<string>()))
			{
				_name.RunActionString(value?.RegistryValue);
				RunAction6();
				RunAction10();
			}
		}
	}

	public DisplayNameModel16 SelectedIoPriority
	{
		get
		{
			DisplayNameModel16 displayNameModel = _selectedIoPriority;
			if (displayNameModel == null)
			{
				IReadOnlyList<DisplayNameModel16> list = _list2;
				if (list == null)
				{
					return null;
				}
				displayNameModel = list.FirstOrDefault();
			}
			return displayNameModel;
		}
		set
		{
			value = ResolveDisplayNameModel162(value, _list2) ?? _selectedIoPriority;
			if (value != null && SetProperty(ref _selectedIoPriority, value, "SelectedIoPriority", null, Array.Empty<string>()))
			{
				_name.RunAction2(value?.RegistryValue);
				RunAction6();
				RunAction10();
			}
		}
	}

	public DisplayNameModel16 SelectedPagePriority
	{
		get
		{
			DisplayNameModel16 displayNameModel = _selectedPagePriority;
			if (displayNameModel == null)
			{
				IReadOnlyList<DisplayNameModel16> list = _list3;
				if (list == null)
				{
					return null;
				}
				displayNameModel = list.FirstOrDefault();
			}
			return displayNameModel;
		}
		set
		{
			value = ResolveDisplayNameModel162(value, _list3) ?? _selectedPagePriority;
			if (value != null && SetProperty(ref _selectedPagePriority, value, "SelectedPagePriority", null, Array.Empty<string>()))
			{
				_name.RunAction3(value?.RegistryValue);
				RunAction6();
				RunAction10();
			}
		}
	}

	public ObservableCollection<IndexModel> AffinityCores { get; } = new ObservableCollection<IndexModel>();


	public bool HasHybridCores { get; private set; }

	public ObservableCollection<GuidModel> PowerSchemes { get; }

	public TitleModel13 SelectedPriorityPreset
	{
		get
		{
			return _selectedPriorityPreset;
		}
		set
		{
			TitleModel13 titleModel = value ?? PriorityPresets?.FirstOrDefault();
			if (titleModel != null)
			{
				if (_isEnabled3)
				{
					SetProperty(ref _selectedPriorityPreset, titleModel, "SelectedPriorityPreset", null, Array.Empty<string>());
				}
				else if (SetProperty(ref _selectedPriorityPreset, titleModel, "SelectedPriorityPreset", null, Array.Empty<string>()))
				{
					ApplyDisplayNameOption(titleModel.GetDisplayNameOption());
				}
			}
		}
	}

	public GuidModel PowerPlanOnStart
	{
		get
		{
			return _powerPlanOnStart;
		}
		set
		{
			if (!SetProperty(ref _powerPlanOnStart, value, "PowerPlanOnStart", null, Array.Empty<string>()))
			{
				return;
			}
			ExeNameModel name = _name;
			string text;
			if (value != null)
			{
				text = value.Guid;
				if (text != null)
				{
					goto IL_0036;
				}
			}
			text = string.Empty;
			goto IL_0036;
			IL_0036:
			name.PowerPlanOnStart = text;
		}
	}

	public GuidModel PowerPlanOnExit
	{
		get
		{
			return _powerPlanOnExit;
		}
		set
		{
			if (!SetProperty(ref _powerPlanOnExit, value, "PowerPlanOnExit", null, Array.Empty<string>()))
			{
				return;
			}
			ExeNameModel name = _name;
			string text;
			if (value != null)
			{
				text = value.Guid;
				if (text != null)
				{
					goto IL_0036;
				}
			}
			text = string.Empty;
			goto IL_0036;
			IL_0036:
			name.PowerPlanOnExit = text;
		}
	}

	public ObservableCollection<DisplayNameModel> OnStartActions { get; } = new ObservableCollection<DisplayNameModel>();


	public ObservableCollection<DisplayNameModel> OnExitActions { get; } = new ObservableCollection<DisplayNameModel>();


	public ObservableCollection<ProcessPathModel> ActionProcessSuggestions { get; } = new ObservableCollection<ProcessPathModel>();


	public RelayCommand AddStartActionCommand { get; }

	public RelayCommand AddExitActionCommand { get; }

	public RelayCommand RemoveStartActionCommand { get; }

	public RelayCommand RemoveExitActionCommand { get; }

	public RelayCommand RefreshActionSuggestionsCommand { get; }

	public RelayCommand CopyAllSettingsCommand { get; }

	public RelayCommand PasteAllSettingsCommand { get; }

	public RelayCommand CopyPriorityCommand { get; }

	public RelayCommand PastePriorityCommand { get; }

	public RelayCommand CopyAffinityCommand { get; }

	public RelayCommand PasteAffinityCommand { get; }

	public RelayCommand CopyStartActionsCommand { get; }

	public RelayCommand PasteStartActionsCommand { get; }

	public RelayCommand CopyExitActionsCommand { get; }

	public RelayCommand PasteExitActionsCommand { get; }

	public IEnumerable<DisableHyperThreadingMode> AvailableAffinityPresets
	{
		get
		{
			if (HasHybridCores)
			{
				return new DisableHyperThreadingMode[6]
				{
					DisableHyperThreadingMode.Default,
					DisableHyperThreadingMode.DisableHyperThreading,
					DisableHyperThreadingMode.SkipFirstThread,
					DisableHyperThreadingMode.PerformanceCoresOnly,
					DisableHyperThreadingMode.EfficiencyCoresOnly,
					DisableHyperThreadingMode.Custom
				};
			}
			return new DisableHyperThreadingMode[4]
			{
				DisableHyperThreadingMode.Default,
				DisableHyperThreadingMode.DisableHyperThreading,
				DisableHyperThreadingMode.SkipFirstThread,
				DisableHyperThreadingMode.Custom
			};
		}
	}

	public DisableHyperThreadingMode AffinityPreset
	{
		get
		{
			return _affinityPreset;
		}
		set
		{
			if (SetProperty(ref _affinityPreset, value, "AffinityPreset", null, Array.Empty<string>()))
			{
				ApplyDisableHyperThreadingMode(value);
			}
		}
	}

	public int AffinityDelaySeconds
	{
		get
		{
			return _affinityDelaySeconds;
		}
		set
		{
			int num = CalculateValue(value);
			if (SetProperty(ref _affinityDelaySeconds, num, "AffinityDelaySeconds", null, Array.Empty<string>()))
			{
				_name.AffinityDelaySeconds = num;
			}
		}
	}

	public bool HasAllSettingsClipboard => ActionHelper.Validate();

	public bool HasPriorityClipboard => ActionHelper.Validate2();

	public bool HasAffinityClipboard => ActionHelper.Validate3();

	public bool HasStartActionsClipboard => ActionHelper.Validate4();

	public bool HasExitActionsClipboard => ActionHelper.Validate5();

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			SetProperty(ref _statusText, value, "StatusText", null, Array.Empty<string>());
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			SetProperty(ref _statusColor, value, "StatusColor", null, Array.Empty<string>());
		}
	}

	public SolidColorBrush StatusColor2
	{
		get
		{
			return _statusColor2;
		}
		set
		{
			SetProperty(ref _statusColor2, value, "StatusColor2", null, Array.Empty<string>());
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			SetProperty(ref _statusOpacity, value, "StatusOpacity", null, Array.Empty<string>());
		}
	}

	public DisplayNameModel2(ExeNameModel exeNameModel, IRegistry4 registry4)
	{
		_name = exeNameModel;
		_registry4 = registry4;
		_registryService7 = new RegistryService7();
		_coreItem22 = new CoreItem22();
		ActionHelper.Subscribe(ExecuteAddStartAction);
		AddStartActionCommand = new RelayCommand(RunAction13);
		AddExitActionCommand = new RelayCommand(ExecuteAddExitAction);
		RemoveStartActionCommand = new RelayCommand(RunAction14, (object value11) => value11 is DisplayNameModel);
		RemoveExitActionCommand = new RelayCommand(RunAction15, (object value12) => value12 is DisplayNameModel);
		RefreshActionSuggestionsCommand = new RelayCommand(ExecuteRefreshActionSuggestions);
		CopyAllSettingsCommand = new RelayCommand(ExecuteCopyAllSettings);
		PasteAllSettingsCommand = new RelayCommand(ExecutePasteAllSettings, CanExecutePasteAllSettings);
		CopyPriorityCommand = new RelayCommand(ExecuteCopyPriority);
		PastePriorityCommand = new RelayCommand(ExecutePastePriority, CanExecutePastePriority);
		CopyAffinityCommand = new RelayCommand(ExecuteCopyAffinity);
		PasteAffinityCommand = new RelayCommand(ExecutePasteAffinity, CanExecutePasteAffinity);
		CopyStartActionsCommand = new RelayCommand(ExecuteCopyStartActions);
		PasteStartActionsCommand = new RelayCommand(ExecutePasteStartActions, CanExecutePasteStartActions);
		CopyExitActionsCommand = new RelayCommand(ExecuteCopyExitActions);
		PasteExitActionsCommand = new RelayCommand(ExecutePasteExitActions, CanExecutePasteExitActions);
		_processType = exeNameModel.GetAppMode();
		_enabled = exeNameModel.Enabled;
		_clearRamCache = exeNameModel.ClearRamCache;
		_list = ProcessPriorityHelper.Items.Select(((string, string) valueTuple13) => new DisplayNameModel16(valueTuple13.Item1, valueTuple13.Item2)).ToList();
		_list2 = ProcessPriorityHelper.Items2.Select(((string, string) valueTuple14) => new DisplayNameModel16(valueTuple14.Item1, valueTuple14.Item2)).ToList();
		_list3 = ProcessPriorityHelper._list5.Select(((string, string) valueTuple15) => new DisplayNameModel16(valueTuple15.Item1, valueTuple15.Item2)).ToList();
		CpuPriorityOptions = new ObservableCollection<DisplayNameModel16>(_list);
		IoPriorityOptions = new ObservableCollection<DisplayNameModel16>(_list2);
		PagePriorityOptions = new ObservableCollection<DisplayNameModel16>(_list3);
		PriorityPresets = GetTitleModel13();
		_selectedCpuPriority = ResolveDisplayNameModel16(_list, exeNameModel.GetText3());
		_selectedIoPriority = ResolveDisplayNameModel16(_list2, exeNameModel.GetText4());
		_selectedPagePriority = ResolveDisplayNameModel16(_list3, exeNameModel.GetText5());
		_selectedPriorityPreset = GetTitleModel132();
		OnPropertyChanged("SelectedPriorityPreset");
		_exePath = exeNameModel.ExecutablePath ?? string.Empty;
		_gameName = exeNameModel.GetText2() ?? string.Empty;
		RunAction11();
		RunAction4();
		PowerSchemes = new ObservableCollection<GuidModel>(GetGuidModel());
		PowerPlanOnStart = ResolveGuidModel(PowerSchemes, exeNameModel.PowerPlanOnStart);
		PowerPlanOnExit = ResolveGuidModel(PowerSchemes, exeNameModel.PowerPlanOnExit);
		SetHasHybridCores();
		SetAffinityPreset();
		_affinityDelaySeconds = CalculateValue(exeNameModel.AffinityDelaySeconds);
		ResetState();
		RefreshActionSuggestions();
		RunActionString(new string[3] { "SelectedCpuPriority", "SelectedIoPriority", "SelectedPagePriority" });
		EnabledStyle = LocalizationService.GetStyle(StoredIsReversedHelper.FormatText(enabled: true, _enabled));
		if (_enabled)
		{
			RunAction6();
		}
		RunAction2();
	}

	private void RunAction2()
	{
		if (_enabled)
		{
			RunAction12(LocalizationService.GetString("enabled"), VisualUtils.mainColor);
		}
		else
		{
			RunAction12(LocalizationService.GetString("disabled"), VisualUtils.redColor);
		}
	}

	public void RunAction3()
	{
		_coreItem22.RunActionString(ExeName);
		_registry4.ReadRegistryValue(ExeName);
		_name.DeleteRegistryEntry();
	}

	private void RunAction4()
	{
		if (!string.IsNullOrWhiteSpace(_exePath))
		{
			_isEnabled5 = true;
			_exePathModel = _registryService7.ResolveExePathModel(_exePath);
			_disableFullscreenOptimizations = _exePathModel.DisableFullscreenOptimizations;
			_highDpiAware = _exePathModel.HighDpiAware;
			_isEnabled5 = false;
			RunActionString(new string[2] { "DisableFullscreenOptimizations", "HighDpiAware" });
		}
	}

	private void RunAction5()
	{
		if (!_isEnabled5 && !string.IsNullOrWhiteSpace(_exePath))
		{
			if (_exePathModel == null || !_exePath.Equals(_exePathModel.ExePath, StringComparison.OrdinalIgnoreCase))
			{
				_exePathModel = _registryService7.ResolveExePathModel(_exePath);
			}
			_exePathModel.DisableFullscreenOptimizations = _disableFullscreenOptimizations;
			_exePathModel.HighDpiAware = _highDpiAware;
			_registryService7.WriteRegistryValue(_exePathModel);
		}
	}

	private IEnumerable<GuidModel> GetGuidModel()
	{
		List<GuidModel> list = new List<GuidModel>();
		try
		{
			foreach (Guid item in RegistryHelper2.CreateGuid())
			{
				string value = RegistryHelper2.FormatText(item);
				if (string.IsNullOrWhiteSpace(value))
				{
					value = item.ToString();
				}
				list.Add(new GuidModel(value, item.ToString()));
			}
			list = list.OrderBy((GuidModel guidModel16) => guidModel16.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
		}
		catch
		{
		}
		finally
		{
			list.Insert(0, new GuidModel(LocalizationService.GetString("disabled"), string.Empty));
		}
		return list;
	}

	private static GuidModel ResolveGuidModel(IEnumerable<GuidModel> items, string text)
	{
		List<GuidModel> list;
		if (items != null)
		{
			list = items.ToList();
			if (list != null)
			{
				goto IL_0022;
			}
		}
		list = new List<GuidModel>();
		goto IL_0022;
		IL_0022:
		List<GuidModel> list2 = list;
		if (string.IsNullOrWhiteSpace(text))
		{
			return ByteHelper.Compute(list2);
		}
		return list2.FirstOrDefault((GuidModel guidModel51) => string.Equals(guidModel51.Guid, text, StringComparison.OrdinalIgnoreCase)) ?? ByteHelper.Compute(list2);
	}

	private void RunAction6()
	{
		IRegistry4 registry;
		string exeName;
		string text;
		if (Enabled)
		{
			registry = _registry4;
			exeName = ExeName;
			DisplayNameModel16 selectedCpuPriority = SelectedCpuPriority;
			if (selectedCpuPriority != null)
			{
				text = selectedCpuPriority.RegistryValue;
				if (text != null)
				{
					goto IL_002f;
				}
			}
			text = string.Empty;
			goto IL_002f;
		}
		_registry4.ReadRegistryValue(ExeName);
		return;
		IL_002f:
		DisplayNameModel16 selectedIoPriority = SelectedIoPriority;
		string text2;
		if (selectedIoPriority != null)
		{
			text2 = selectedIoPriority.RegistryValue;
			if (text2 != null)
			{
				goto IL_004a;
			}
		}
		text2 = string.Empty;
		goto IL_004a;
		IL_004a:
		DisplayNameModel16 selectedPagePriority = SelectedPagePriority;
		string text3;
		if (selectedPagePriority != null)
		{
			text3 = selectedPagePriority.RegistryValue;
			if (text3 != null)
			{
				goto IL_0065;
			}
		}
		text3 = string.Empty;
		goto IL_0065;
		IL_0065:
		registry.CleanupResources(exeName, text, text2, text3);
	}

	private void RunAction7()
	{
		try
		{
			if (Enabled)
			{
				_coreItem22.RunAction(ExeName);
			}
			else
			{
				_coreItem22.RunActionString(ExeName);
			}
		}
		catch
		{
		}
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim().Trim('"');
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			value += ".exe";
		}
		return value;
	}

	private static int CalculateValue(int value)
	{
		return Math.Max(0, Math.Min(value, 60));
	}

	private static bool ValidateString(string value)
	{
		if (!Validate2())
		{
			return ContainsItem(value);
		}
		return false;
	}

	private static bool ContainsItem(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim().Trim('"');
		string item = (text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? text.Substring(0, text.Length - 4) : text);
		if (!BoosterXService._set2.Contains(text.ToLower()) && !BoosterXService._set2.Contains(text.ToLower()))
		{
			if (!BoosterXService._set.Contains(text))
			{
				return BoosterXService._set.Contains(item);
			}
			return true;
		}
		return false;
	}

	private static bool Validate2()
	{
		if (AppSettings.Stored.GetTweakerMode().GetValueOrDefault())
		{
			return LicenseStateStore.IsProActive();
		}
		return false;
	}

	private void ResetState()
	{
		_isEnabled = true;
		_isEnabled2 = true;
		OnStartActions.Clear();
		OnExitActions.Clear();
		foreach (ExeNameDto item in _name.GetExeNameDto() ?? new List<ExeNameDto>())
		{
			OnStartActions.Add(CreateDisplayNameModel(item, flag: false));
		}
		foreach (ExeNameDto item2 in _name.GetExeNameDto2() ?? new List<ExeNameDto>())
		{
			OnExitActions.Add(CreateDisplayNameModel(item2, flag: true));
		}
		_isEnabled2 = false;
		_isEnabled = false;
	}

	private DisplayNameModel CreateDisplayNameModel(ExeNameDto exeNameDto, bool flag)
	{
		return new DisplayNameModel(exeNameDto, RunAction8, HasHybridCores, flag);
	}

	private void AddEntry()
	{
		DisplayNameModel item = CreateDisplayNameModel(new ExeNameDto(), flag: false);
		OnStartActions.Add(item);
		RunAction8();
	}

	private void AddExitAction()
	{
		DisplayNameModel item = CreateDisplayNameModel(new ExeNameDto
		{
			ActionKind = RestoreDefaultsMode.RestoreDefaults.ToString()
		}, flag: true);
		OnExitActions.Add(item);
		RunAction8();
	}

	private void RemoveEntry(DisplayNameModel displayNameModel, ObservableCollection<DisplayNameModel> observableCollection)
	{
		if (displayNameModel != null && observableCollection != null && observableCollection.Remove(displayNameModel))
		{
			RunAction8();
		}
	}

	private void RunAction8()
	{
		if (!_isEnabled && !_isEnabled2)
		{
			RunAction9();
		}
	}

	private void RunAction9()
	{
		_name.ApplyExeNameDto(OnStartActions.Select((DisplayNameModel displayNameMod17) => displayNameMod17.GetExeNameDto()).ToList());
		_name.ApplyExeNameDto2(OnExitActions.Select((DisplayNameModel displayNameMod18) => displayNameMod18.GetExeNameDto()).ToList());
	}

	private void RefreshActionSuggestions()
	{
		UpdateUiAsync().ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync()
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.DisplayNameModel2 = this;
		ActionProcessSuggestions.Clear();
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		closure0.List = await Task.Run(async delegate
		{
			List<ProcessPathModel> list = new List<ProcessPathModel>();
			try
			{
				List<Process> list2 = Process.GetProcesses().GroupBy((Process process20) => process20.ProcessName, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, Process> grouping21) => grouping21.First())
					.OrderBy((Process process22) => process22.ProcessName, StringComparer.OrdinalIgnoreCase)
					.ToList();
				foreach (Process item in list2)
				{
					string value = (item.ProcessName.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? item.ProcessName : (item.ProcessName + ".exe"));
					if (!ValidateString(value))
					{
						try
						{
							ProcessModule mainModule = item.MainModule;
							string text;
							if (mainModule != null)
							{
								text = mainModule.FileName;
								if (text != null)
								{
									goto IL_0127;
								}
							}
							text = string.Empty;
							goto IL_0127;
							IL_0127:
							string text2 = text;
							list.Add(new ProcessPathModel(value, text2, await FileUtilsService.UpdateUiAsync(text2)));
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			return list;
		});
		if (closure0.List == null || closure0.List.Count == 0)
		{
			return;
		}
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.Invoke(delegate
			{
				closure0.DisplayNameModel2.ActionProcessSuggestions.Clear();
				foreach (ProcessPathModel item2 in closure0.List)
				{
					closure0.DisplayNameModel2.ActionProcessSuggestions.Add(item2);
				}
			});
		}
		else
		{
			closure0.ResetState();
		}
	}

	private static DisplayNameModel16 ResolveDisplayNameModel16(IReadOnlyList<DisplayNameModel16> items, string text)
	{
		if (!string.IsNullOrWhiteSpace(text))
		{
			return items.FirstOrDefault((DisplayNameModel16 displayNameMod41) => string.Equals(displayNameMod41.RegistryValue, text, StringComparison.OrdinalIgnoreCase));
		}
		return items.FirstOrDefault();
	}

	private static DisplayNameModel16 ResolveDisplayNameModel162(DisplayNameModel16 displayNameModel16, IReadOnlyList<DisplayNameModel16> items)
	{
		DisplayNameModel16 displayNameModel17 = displayNameModel16;
		if (displayNameModel17 == null)
		{
			if (items == null)
			{
				return null;
			}
			displayNameModel17 = items.FirstOrDefault();
		}
		return displayNameModel17;
	}

	private ObservableCollection<TitleModel13> GetTitleModel13()
	{
		return new ObservableCollection<TitleModel13>(new TitleModel13[4]
		{
			new TitleModel13((DisplayNameOption)0, LocalizationService.GetString("ProcessX_Preset_Default_Title"), LocalizationService.GetString("ProcessX_Preset_Default_Desc"), MaterialIconKind.Tune),
			new TitleModel13((DisplayNameOption)1, LocalizationService.GetString("ProcessX_Preset_BackgroundCpu_Title"), LocalizationService.GetString("ProcessX_Preset_BackgroundCpu_Desc"), MaterialIconKind.Cpu64Bit),
			new TitleModel13((DisplayNameOption)2, LocalizationService.GetString("ProcessX_Preset_BackgroundIo_Title"), LocalizationService.GetString("ProcessX_Preset_BackgroundIo_Desc"), MaterialIconKind.CloudDownload),
			new TitleModel13((DisplayNameOption)3, LocalizationService.GetString("ProcessX_Preset_Custom_Title"), LocalizationService.GetString("ProcessX_Preset_Custom_Desc"), MaterialIconKind.Cog)
		});
	}

	private void ApplyDisplayNameOption(DisplayNameOption displayNameOption)
	{
		_isEnabled3 = true;
		switch (displayNameOption)
		{
		case (DisplayNameOption)0:
			SelectedCpuPriority = ResolveDisplayNameModel16(_list, string.Empty);
			SelectedIoPriority = ResolveDisplayNameModel16(_list2, string.Empty);
			SelectedPagePriority = ResolveDisplayNameModel16(_list3, string.Empty);
			break;
		case (DisplayNameOption)1:
			SelectedCpuPriority = ResolveDisplayNameModel16(_list, "5");
			SelectedIoPriority = ResolveDisplayNameModel16(_list2, "1");
			SelectedPagePriority = ResolveDisplayNameModel16(_list3, "3");
			break;
		case (DisplayNameOption)2:
			SelectedCpuPriority = ResolveDisplayNameModel16(_list, "5");
			SelectedIoPriority = ResolveDisplayNameModel16(_list2, "0");
			SelectedPagePriority = ResolveDisplayNameModel16(_list3, "2");
			break;
		}
		_isEnabled3 = false;
		RunAction10();
	}

	private void RunAction10()
	{
		if (_isEnabled3)
		{
			return;
		}
		DisplayNameOption displayNameOption = GetDisplayNameOption();
		ObservableCollection<TitleModel13> priorityPresets = PriorityPresets;
		TitleModel13 titleModel133;
		if (priorityPresets != null)
		{
			titleModel133 = priorityPresets.FirstOrDefault((TitleModel13 titleModel132) => titleModel132.GetDisplayNameOption() == displayNameOption);
			if (titleModel133 != null)
			{
				goto IL_0043;
			}
		}
		titleModel133 = _selectedPriorityPreset;
		goto IL_0043;
		IL_0043:
		TitleModel13 titleModel134 = titleModel133;
		if (titleModel134 != null && titleModel134 != _selectedPriorityPreset)
		{
			_isEnabled3 = true;
			SetProperty(ref _selectedPriorityPreset, titleModel134, "SelectedPriorityPreset", null, Array.Empty<string>());
			_isEnabled3 = false;
		}
	}

	private DisplayNameOption GetDisplayNameOption()
	{
		DisplayNameModel16 selectedCpuPriority = SelectedCpuPriority;
		string text;
		if (selectedCpuPriority != null)
		{
			text = selectedCpuPriority.RegistryValue;
			if (text != null)
			{
				goto IL_001b;
			}
		}
		text = string.Empty;
		goto IL_001b;
		IL_0037:
		string text2;
		string text3 = (string)text2;
		DisplayNameModel16 selectedPagePriority = SelectedPagePriority;
		string text4;
		if (selectedPagePriority != null)
		{
			text4 = selectedPagePriority.RegistryValue;
			if (text4 != null)
			{
				goto IL_0053;
			}
		}
		text4 = string.Empty;
		goto IL_0053;
		IL_0053:
		string text5 = text4;
		string value;
		if (Matches(value, text3, text5, string.Empty, string.Empty, string.Empty))
		{
			return (DisplayNameOption)0;
		}
		if (Matches(value, text3, text5, "5", "1", "3"))
		{
			return (DisplayNameOption)1;
		}
		if (Matches(value, text3, text5, "5", "0", "2"))
		{
			return (DisplayNameOption)2;
		}
		return (DisplayNameOption)3;
		IL_001b:
		value = text;
		DisplayNameModel16 selectedIoPriority = SelectedIoPriority;
		if (selectedIoPriority != null)
		{
			text2 = selectedIoPriority.RegistryValue;
			if (text2 != null)
			{
				goto IL_0037;
			}
		}
		text2 = string.Empty;
		goto IL_0037;
	}

	private TitleModel13 GetTitleModel132()
	{
		DisplayNameOption displayNameOption = GetDisplayNameOption();
		ObservableCollection<TitleModel13> priorityPresets = PriorityPresets;
		TitleModel13 titleModel1350;
		if (priorityPresets != null)
		{
			titleModel1350 = priorityPresets.FirstOrDefault((TitleModel13 titleModel1349) => titleModel1349.GetDisplayNameOption() == displayNameOption);
			if (titleModel1350 != null)
			{
				goto IL_0045;
			}
		}
		ObservableCollection<TitleModel13> priorityPresets2 = PriorityPresets;
		if (priorityPresets2 == null)
		{
			return null;
		}
		titleModel1350 = priorityPresets2.FirstOrDefault();
		goto IL_0045;
		IL_0045:
		return titleModel1350;
	}

	private static bool Matches(string value, string text, string text2, string text3, string text4, string text5)
	{
		if (string.Equals(value ?? string.Empty, text3, StringComparison.OrdinalIgnoreCase) && string.Equals(text ?? string.Empty, text4, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text2 ?? string.Empty, text5, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private void SetHasHybridCores()
	{
		AffinityCores.Clear();
		List<CoreModel4> list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List;
		if ((list == null || list.Count == 0) && !BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled2)
		{
			BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.RunAction();
			list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List;
		}
		HasHybridCores = list?.Any((CoreModel4 coreModel423) => coreModel423.IsECore) ?? false;
		OnPropertyChanged("HasHybridCores");
		OnPropertyChanged("AvailableAffinityPresets");
		Dictionary<int, CoreModel4> dictionary = null;
		if (list != null && list.Count > 0)
		{
			dictionary = list.GroupBy((CoreModel4 coreModel424) => coreModel424.Thread).ToDictionary((IGrouping<int, CoreModel4> grouping25) => grouping25.Key, (IGrouping<int, CoreModel4> grouping26) => grouping26.First());
		}
		int val = ((list == null || list.Count <= 0) ? Math.Max(Environment.ProcessorCount, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count2) : (list.Max((CoreModel4 coreModel427) => coreModel427.Thread) + 1));
		val = Math.Min(val, 64);
		for (int i = 0; i < val; i++)
		{
			CoreModel4 value = null;
			dictionary?.TryGetValue(i, out value);
			int count = value?.Core ?? (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled ? (i / 2) : i);
			int count2 = value?.Thread ?? i;
			bool flag = value?.IsECore ?? false;
			string text = value?.TopologyLabel;
			bool flag2 = value?.GetNullable().HasValue ?? false;
			IndexModel indexModel = new IndexModel(i, flag: true, count, count2, flag, text, flag2);
			indexModel.PropertyChanged += OnPropertyChanged2;
			AffinityCores.Add(indexModel);
		}
	}

	private void OnPropertyChanged2(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected" || e.PropertyName == "IsChosen")
		{
			RunActionBoolean(enabled: false);
		}
	}

	private void SetAffinityPreset()
	{
		if (_name.GetUInt64().HasValue)
		{
			ApplyUInt64(_name.GetUInt64().Value);
			SetProperty(ref _affinityPreset, DisableHyperThreadingMode.Custom, "AffinityPreset", null, Array.Empty<string>());
			RunActionBoolean(enabled: true);
		}
		else
		{
			AffinityPreset = DisableHyperThreadingMode.Default;
		}
	}

	private void ApplyDisableHyperThreadingMode(DisableHyperThreadingMode disableHyperThreadingMode)
	{
		_isEnabled4 = true;
		switch (disableHyperThreadingMode)
		{
		case DisableHyperThreadingMode.Default:
			CleanupResourcesBoolean(enabled: true);
			_name.ApplyUInt64(null);
			break;
		case DisableHyperThreadingMode.DisableHyperThreading:
			AddEntry2();
			break;
		case DisableHyperThreadingMode.SkipFirstThread:
			CleanupResourcesBoolean(enabled: true);
			if (AffinityCores.Count > 0)
			{
				AffinityCores[0].RunActionBoolean(enabled: false);
			}
			RunActionBoolean(enabled: true);
			break;
		case DisableHyperThreadingMode.PerformanceCoresOnly:
			CleanupResources(enabled: false);
			break;
		case DisableHyperThreadingMode.EfficiencyCoresOnly:
			CleanupResources(enabled: true);
			break;
		}
		_isEnabled4 = false;
		RunActionBoolean(enabled: true);
	}

	private void AddEntry2()
	{
		if (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled && AffinityCores.Count != 0)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (IndexModel affinityCore in AffinityCores)
			{
				bool enabled = hashSet.Add(affinityCore.Core);
				affinityCore.RunActionBoolean(enabled);
			}
			RunActionBoolean(enabled: true);
		}
		else
		{
			CleanupResourcesBoolean(enabled: true);
			RunActionBoolean(enabled: true);
		}
	}

	private void CleanupResources(bool enabled)
	{
		if (!HasHybridCores)
		{
			CleanupResourcesBoolean(enabled: true);
			RunActionBoolean(enabled: true);
			return;
		}
		foreach (IndexModel affinityCore in AffinityCores)
		{
			affinityCore.RunActionBoolean(affinityCore.IsECore == enabled);
		}
		RunActionBoolean(enabled: true);
	}

	private void CleanupResourcesBoolean(bool enabled)
	{
		foreach (IndexModel affinityCore in AffinityCores)
		{
			affinityCore.RunActionBoolean(enabled);
		}
	}

	private void ApplyUInt64(ulong value)
	{
		_isEnabled4 = true;
		for (int i = 0; i < AffinityCores.Count; i++)
		{
			bool enabled = (value & (ulong)(1L << i)) > 0L;
			AffinityCores[i].RunActionBoolean(enabled);
		}
		_isEnabled4 = false;
	}

	private void RunActionBoolean(bool enabled)
	{
		if (_isEnabled4)
		{
			return;
		}
		ulong num = 0uL;
		bool flag = true;
		for (int i = 0; i < AffinityCores.Count; i++)
		{
			if (AffinityCores[i].IsSelected)
			{
				num |= (ulong)(1L << AffinityCores[i].Index);
			}
			else
			{
				flag = false;
			}
		}
		_name.ApplyUInt64(flag ? null : new ulong?(num));
		if (!enabled)
		{
			DisableHyperThreadingMode item = ResolveDisableHyperThreadingMode(flag);
			SetProperty(ref _affinityPreset, item, "AffinityPreset", null, Array.Empty<string>());
		}
	}

	private DisableHyperThreadingMode ResolveDisableHyperThreadingMode(bool enabled)
	{
		if (enabled)
		{
			return DisableHyperThreadingMode.Default;
		}
		List<IndexModel> list = AffinityCores.Where((IndexModel indexModel28) => indexModel28.IsSelected).ToList();
		if (list.Count == 0)
		{
			return DisableHyperThreadingMode.Custom;
		}
		int num = AffinityCores.Select((IndexModel indexModel29) => indexModel29.Core).Distinct().Count();
		if (list.GroupBy((IndexModel indexModel30) => indexModel30.Core).All((IGrouping<int, IndexModel> grouping31) => grouping31.Count() == 1) && list.Select((IndexModel indexModel32) => indexModel32.Core).Distinct().Count() == num)
		{
			return DisableHyperThreadingMode.DisableHyperThreading;
		}
		if (AffinityCores.Count > 0 && !AffinityCores[0].IsSelected && AffinityCores.Skip(1).All((IndexModel indexModel33) => indexModel33.IsSelected))
		{
			return DisableHyperThreadingMode.SkipFirstThread;
		}
		if (HasHybridCores)
		{
			if (list.All((IndexModel indexModel34) => !indexModel34.IsECore))
			{
				return DisableHyperThreadingMode.PerformanceCoresOnly;
			}
			if (list.All((IndexModel indexModel35) => indexModel35.IsECore))
			{
				return DisableHyperThreadingMode.EfficiencyCoresOnly;
			}
		}
		return DisableHyperThreadingMode.Custom;
	}

	private void RunAction11()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	private async Task UpdateAsync3()
	{
		try
		{
			Icon = await FileUtilsService.UpdateUiAsync(ExePath);
		}
		catch
		{
			Icon = FileUtilsService.UpdateUi2();
		}
	}

	private void ExecuteAddStartAction()
	{
		OnPropertyChanged("HasAllSettingsClipboard");
		OnPropertyChanged("HasPriorityClipboard");
		OnPropertyChanged("HasAffinityClipboard");
		OnPropertyChanged("HasStartActionsClipboard");
		OnPropertyChanged("HasExitActionsClipboard");
		CommandManager.InvalidateRequerySuggested();
	}

	private void CopyAllSettings()
	{
		ActionHelper.EnabledItem obj = new ActionHelper.EnabledItem
		{
			Enabled = Enabled,
			ClearRamCache = ClearRamCache,
			DisableFullscreenOptimizations = DisableFullscreenOptimizations,
			HighDpiAware = HighDpiAware
		};
		DisplayNameModel16 selectedCpuPriority = SelectedCpuPriority;
		string text;
		if (selectedCpuPriority != null)
		{
			text = selectedCpuPriority.RegistryValue;
			if (text != null)
			{
				goto IL_0051;
			}
		}
		text = string.Empty;
		goto IL_0051;
		IL_0093:
		string text2;
		obj.SetText2((string)text2);
		obj.SetDisplayNameOption(GetDisplayNameOption());
		obj.AffinityPreset = AffinityPreset;
		obj.SetUInt64(_name.GetUInt64());
		obj.AffinityDelaySeconds = AffinityDelaySeconds;
		GuidModel powerPlanOnStart = PowerPlanOnStart;
		string text3;
		if (powerPlanOnStart != null)
		{
			text3 = powerPlanOnStart.Guid;
			if (text3 != null)
			{
				goto IL_00e9;
			}
		}
		text3 = string.Empty;
		goto IL_00e9;
		IL_00e9:
		obj.PowerPlanOnStart = text3;
		GuidModel powerPlanOnExit = PowerPlanOnExit;
		string text4;
		if (powerPlanOnExit != null)
		{
			text4 = powerPlanOnExit.Guid;
			if (text4 != null)
			{
				goto IL_010a;
			}
		}
		text4 = string.Empty;
		goto IL_010a;
		IL_0051:
		obj.SetText(text);
		DisplayNameModel16 selectedIoPriority = SelectedIoPriority;
		string text5;
		if (selectedIoPriority != null)
		{
			text5 = selectedIoPriority.RegistryValue;
			if (text5 != null)
			{
				goto IL_0072;
			}
		}
		text5 = string.Empty;
		goto IL_0072;
		IL_0156:
		List<ExeNameDto> list;
		obj.SetExeNameDto2((List<ExeNameDto>)list);
		ActionHelper.ApplyEnabledItem(obj);
		return;
		IL_010a:
		obj.PowerPlanOnExit = text4;
		List<ExeNameDto> exeNameDto = _name.GetExeNameDto();
		List<ExeNameDto> list2;
		if (exeNameDto != null)
		{
			list2 = exeNameDto.ToList();
			if (list2 != null)
			{
				goto IL_0130;
			}
		}
		list2 = new List<ExeNameDto>();
		goto IL_0130;
		IL_0072:
		obj.SetTextString(text5);
		DisplayNameModel16 selectedPagePriority = SelectedPagePriority;
		if (selectedPagePriority != null)
		{
			text2 = selectedPagePriority.RegistryValue;
			if (text2 != null)
			{
				goto IL_0093;
			}
		}
		text2 = string.Empty;
		goto IL_0093;
		IL_0130:
		obj.SetExeNameDto(list2);
		List<ExeNameDto> exeNameDto2 = _name.GetExeNameDto2();
		if (exeNameDto2 != null)
		{
			list = exeNameDto2.ToList();
			if (list != null)
			{
				goto IL_0156;
			}
		}
		list = new List<ExeNameDto>();
		goto IL_0156;
	}

	private void PasteAllSettings()
	{
		if (!ActionHelper.TryGetValue(out var enabledItem))
		{
			return;
		}
		try
		{
			_isEnabled2 = true;
			ClearRamCache = enabledItem.ClearRamCache;
			DisableFullscreenOptimizations = enabledItem.DisableFullscreenOptimizations;
			HighDpiAware = enabledItem.HighDpiAware;
			SelectedCpuPriority = ResolveDisplayNameModel16(_list, enabledItem.GetText());
			SelectedIoPriority = ResolveDisplayNameModel16(_list2, enabledItem.GetText2());
			SelectedPagePriority = ResolveDisplayNameModel16(_list3, enabledItem.GetText3());
			SelectedPriorityPreset = PriorityPresets.FirstOrDefault((TitleModel13 titleModel138) => titleModel138.GetDisplayNameOption() == enabledItem.GetDisplayNameOption()) ?? SelectedPriorityPreset;
			SetAffinityPresetDisableHyperThreadingMode(enabledItem.AffinityPreset, enabledItem.GetNullable());
			AffinityDelaySeconds = enabledItem.AffinityDelaySeconds;
			PowerPlanOnStart = ResolveGuidModel(PowerSchemes, enabledItem.PowerPlanOnStart);
			PowerPlanOnExit = ResolveGuidModel(PowerSchemes, enabledItem.PowerPlanOnExit);
			ResetStateExeNameDto(enabledItem.GetList(), OnStartActions, flag2: false);
			ResetStateExeNameDto(enabledItem.GetList2(), OnExitActions, flag2: true);
			Enabled = enabledItem.Enabled;
		}
		finally
		{
			_isEnabled2 = false;
			ActionHelper.RunAction();
		}
	}

	private void CopyPriority()
	{
		ActionHelper.SubEntry subEntry = new ActionHelper.SubEntry();
		DisplayNameModel16 selectedCpuPriority = SelectedCpuPriority;
		string text;
		if (selectedCpuPriority != null)
		{
			text = selectedCpuPriority.RegistryValue;
			if (text != null)
			{
				goto IL_0021;
			}
		}
		text = string.Empty;
		goto IL_0021;
		IL_0042:
		string text2;
		subEntry.SetTextString((string)text2);
		DisplayNameModel16 selectedPagePriority = SelectedPagePriority;
		string text3;
		if (selectedPagePriority != null)
		{
			text3 = selectedPagePriority.RegistryValue;
			if (text3 != null)
			{
				goto IL_0063;
			}
		}
		text3 = string.Empty;
		goto IL_0063;
		IL_0063:
		subEntry.SetText2(text3);
		subEntry.SetDisplayNameOption(GetDisplayNameOption());
		ActionHelper.ApplySubEntry(subEntry);
		return;
		IL_0021:
		subEntry.SetText(text);
		DisplayNameModel16 selectedIoPriority = SelectedIoPriority;
		if (selectedIoPriority != null)
		{
			text2 = selectedIoPriority.RegistryValue;
			if (text2 != null)
			{
				goto IL_0042;
			}
		}
		text2 = string.Empty;
		goto IL_0042;
	}

	private void PastePriority()
	{
		if (ActionHelper.TryGetValueSubEntry(out var subEntry))
		{
			SelectedCpuPriority = ResolveDisplayNameModel16(_list, subEntry.GetText());
			SelectedIoPriority = ResolveDisplayNameModel16(_list2, subEntry.GetText2());
			SelectedPagePriority = ResolveDisplayNameModel16(_list3, subEntry.GetText3());
			SelectedPriorityPreset = PriorityPresets.FirstOrDefault((TitleModel13 titleModel134) => titleModel134.GetDisplayNameOption() == subEntry.GetDisplayNameOption()) ?? SelectedPriorityPreset;
			ActionHelper.RunAction2();
		}
	}

	private void CopyAffinity()
	{
		ActionHelper.AffinityPresetItem affinityPresetItem = new ActionHelper.AffinityPresetItem();
		affinityPresetItem.AffinityPreset = AffinityPreset;
		affinityPresetItem.SetUInt64(_name.GetUInt64());
		affinityPresetItem.AffinityDelaySeconds = AffinityDelaySeconds;
		ActionHelper.ApplyAffinityPresetItem(affinityPresetItem);
	}

	private void PasteAffinity()
	{
		if (ActionHelper.TryGetValueAffinityPresetItem(out var affinityPresetItem))
		{
			SetAffinityPresetDisableHyperThreadingMode(affinityPresetItem.AffinityPreset, affinityPresetItem.GetNullable());
			AffinityDelaySeconds = affinityPresetItem.AffinityDelaySeconds;
			ActionHelper.RunAction3();
		}
	}

	private void CopyStartActions()
	{
		ActionHelper.ApplyExeNameDto(OnStartActions.Select((DisplayNameModel displayNameMod36) => displayNameMod36.GetExeNameDto()));
	}

	private void PasteStartActions()
	{
		if (ActionHelper.TryGetValueExeNameDto(out var items))
		{
			ResetStateExeNameDto(items, OnStartActions, flag2: false);
			ActionHelper.RunAction4();
		}
	}

	private void CopyExitActions()
	{
		ActionHelper.ApplyExeNameDto2(OnExitActions.Select((DisplayNameModel displayNameMod37) => displayNameMod37.GetExeNameDto()));
	}

	private void PasteExitActions()
	{
		if (ActionHelper.TryGetValue2(out var items))
		{
			ResetStateExeNameDto(items, OnExitActions, flag2: true);
			ActionHelper.RunAction5();
		}
	}

	private void ResetStateExeNameDto(IEnumerable<ExeNameDto> items, ObservableCollection<DisplayNameModel> observableCollection, bool flag2)
	{
		_isEnabled = true;
		_isEnabled2 = true;
		observableCollection.Clear();
		foreach (ExeNameDto item in items ?? Enumerable.Empty<ExeNameDto>())
		{
			observableCollection.Add(CreateDisplayNameModel(item, flag2));
		}
		_isEnabled2 = false;
		_isEnabled = false;
		RunAction9();
	}

	private void SetAffinityPresetDisableHyperThreadingMode(DisableHyperThreadingMode disableHyperThreadingMode, ulong? count)
	{
		if (count.HasValue)
		{
			_isEnabled4 = true;
			ApplyUInt64(count.Value);
			_name.ApplyUInt64(count);
			SetProperty(ref _affinityPreset, DisableHyperThreadingMode.Custom, "AffinityPreset", null, Array.Empty<string>());
			_isEnabled4 = false;
			RunActionBoolean(enabled: true);
		}
		else
		{
			AffinityPreset = disableHyperThreadingMode;
		}
	}

	private void RunAction12(string value, SolidColorBrush brush)
	{
		UpdateAsyncString(value, brush).ApplyTask(flag: false);
	}

	private async Task UpdateAsyncString(string value, SolidColorBrush brush)
	{
		while (!(StatusOpacity <= 0.0))
		{
			StatusOpacity -= 0.1;
			if (StatusOpacity < 0.05)
			{
				StatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusColor2 = ((brush == VisualUtils.mainColor) ? VisualUtils.greenColor : brush);
		StatusText = value;
		while (StatusOpacity < 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}

	private void RunAction13(object value)
	{
		AddEntry();
	}

	private void ExecuteAddExitAction(object value)
	{
		AddExitAction();
	}

	private void RunAction14(object value)
	{
		RemoveEntry(value as DisplayNameModel, OnStartActions);
	}

	private void RunAction15(object value)
	{
		RemoveEntry(value as DisplayNameModel, OnExitActions);
	}

	private void ExecuteRefreshActionSuggestions(object value)
	{
		RefreshActionSuggestions();
	}

	private void ExecuteCopyAllSettings(object value)
	{
		CopyAllSettings();
	}

	private void ExecutePasteAllSettings(object value)
	{
		PasteAllSettings();
	}

	private bool CanExecutePasteAllSettings(object value)
	{
		return HasAllSettingsClipboard;
	}

	private void ExecuteCopyPriority(object value)
	{
		CopyPriority();
	}

	private void ExecutePastePriority(object value)
	{
		PastePriority();
	}

	private bool CanExecutePastePriority(object value)
	{
		return HasPriorityClipboard;
	}

	private void ExecuteCopyAffinity(object value)
	{
		CopyAffinity();
	}

	private void ExecutePasteAffinity(object value)
	{
		PasteAffinity();
	}

	private bool CanExecutePasteAffinity(object value)
	{
		return HasAffinityClipboard;
	}

	private void ExecuteCopyStartActions(object value)
	{
		CopyStartActions();
	}

	private void ExecutePasteStartActions(object value)
	{
		PasteStartActions();
	}

	private bool CanExecutePasteStartActions(object value)
	{
		return HasStartActionsClipboard;
	}

	private void ExecuteCopyExitActions(object value)
	{
		CopyExitActions();
	}

	private void ExecutePasteExitActions(object value)
	{
		PasteExitActions();
	}

	private bool CanExecutePasteExitActions(object value)
	{
		return HasExitActionsClipboard;
	}
}
