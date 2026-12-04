using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.UI;
using Material.Icons;

namespace BoosterX.Modules.AppFeatures.Modules.ProcessX;

internal sealed class DisplayNameModel : ObservableViewModelBase
{
	private enum Kind
	{

	}

	internal sealed class KindItem
	{
		public RestoreDefaultsMode Kind { get; }

		public string Title { get; }

		public KindItem(RestoreDefaultsMode restoreDefaultsMode, string text)
		{
			Kind = restoreDefaultsMode;
			Title = text;
		}
	}

	private readonly ExeNameDto _exeNameDto;

	private readonly Action _callback;

	private readonly bool _hasHybridCores;

	private readonly bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	private string _exeName;

	private string _processPath;

	private bool _useManualInput;

	private bool _closeProcess;

	private bool _changePriority;

	private bool _startProcess;

	private bool _changeAffinity;

	private bool _efficiencyMode;

	private int _timeoutSeconds;

	private ProcessPathModel _selectedSuggestion;

	private RestoreDefaultsMode _actionKind;

	private DisableHyperThreadingMode _affinityPreset;

	private ulong? _length;

	private TitleModel13 _selectedPriorityPreset;

	private DisplayNameModel16 _selectedCpuPriority;

	private DisplayNameModel16 _selectedIoPriority;

	private DisplayNameModel16 _selectedPagePriority;

	private bool _startMinimized;

	private string _startArguments;

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(ExeName))
			{
				return ExeName;
			}
			return LocalizationService.GetString("ProcessX_DefaultProcessName");
		}
	}

	public string ExeName
	{
		get
		{
			return _exeName;
		}
		set
		{
			string text = FormatText(value);
			if (ValidateString(text))
			{
				text = string.Empty;
			}
			if (SetProperty(ref _exeName, text, "ExeName", null, Array.Empty<string>()))
			{
				_exeNameDto.ExeName = _exeName;
				UseManualInput = true;
				OnPropertyChanged("IsSystemProcess");
				_callback?.Invoke();
			}
		}
	}

	public ProcessPathModel SelectedSuggestion
	{
		get
		{
			return _selectedSuggestion;
		}
		set
		{
			if (SetProperty(ref _selectedSuggestion, value, "SelectedSuggestion", null, Array.Empty<string>()) && value != null)
			{
				ExeName = value.Name;
				ProcessPath = value.ProcessPath;
			}
		}
	}

	public string ProcessPath
	{
		get
		{
			return _processPath;
		}
		set
		{
			if (ValidateString(_exeName))
			{
				value = string.Empty;
			}
			if (SetProperty(ref _processPath, value ?? string.Empty, "ProcessPath", null, Array.Empty<string>()))
			{
				_exeNameDto.ProcessPath = _processPath;
				_callback?.Invoke();
			}
		}
	}

	public bool UseManualInput
	{
		get
		{
			return _useManualInput;
		}
		set
		{
			if (SetProperty(ref _useManualInput, value, "UseManualInput", null, Array.Empty<string>()))
			{
				_exeNameDto.UseManualInput = value;
				_callback?.Invoke();
			}
		}
	}

	public bool CloseProcess
	{
		get
		{
			return _closeProcess;
		}
		set
		{
			if (SetProperty(ref _closeProcess, value, "CloseProcess", null, Array.Empty<string>()))
			{
				RunActionBoolean(value, (Kind)1);
				_exeNameDto.CloseProcess = value;
				_callback?.Invoke();
			}
		}
	}

	public bool ChangePriority
	{
		get
		{
			return _changePriority;
		}
		set
		{
			if (SetProperty(ref _changePriority, value, "ChangePriority", null, Array.Empty<string>()))
			{
				RunActionBoolean(value, (Kind)2);
				_exeNameDto.ChangePriority = value;
				OnPropertyChanged("IsPriorityEnabled");
				OnPropertyChanged("IsPriorityVisible");
				OnPropertyChanged("IsAffinityVisible");
				_callback?.Invoke();
			}
		}
	}

	public bool StartProcess
	{
		get
		{
			return _startProcess;
		}
		set
		{
			if (SetProperty(ref _startProcess, value, "StartProcess", null, Array.Empty<string>()))
			{
				RunActionBoolean(value, (Kind)0);
				_exeNameDto.StartProcess = value;
				_callback?.Invoke();
			}
		}
	}

	public bool ChangeAffinity
	{
		get
		{
			return _changeAffinity;
		}
		set
		{
			if (SetProperty(ref _changeAffinity, value, "ChangeAffinity", null, Array.Empty<string>()))
			{
				RunActionBoolean(value, (Kind)3);
				_exeNameDto.ChangeAffinity = value;
				OnPropertyChanged("IsAffinityVisible");
				_callback?.Invoke();
			}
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
				_callback?.Invoke();
			}
		}
	}

	public bool EfficiencyMode
	{
		get
		{
			return _efficiencyMode;
		}
		set
		{
			if (_isEnabled)
			{
				SetProperty(ref _efficiencyMode, item2: false, "EfficiencyMode", null, Array.Empty<string>());
				_exeNameDto.EfficiencyMode = false;
			}
			else if (SetProperty(ref _efficiencyMode, value, "EfficiencyMode", null, Array.Empty<string>()))
			{
				_exeNameDto.EfficiencyMode = value;
				_callback?.Invoke();
			}
		}
	}

	public int TimeoutSeconds
	{
		get
		{
			return _timeoutSeconds;
		}
		set
		{
			int num = Math.Max(0, Math.Min(60, value));
			if (SetProperty(ref _timeoutSeconds, num, "TimeoutSeconds", null, Array.Empty<string>()))
			{
				_exeNameDto.TimeoutSeconds = num;
				_callback?.Invoke();
			}
		}
	}

	public RestoreDefaultsMode ActionKind
	{
		get
		{
			return _actionKind;
		}
		set
		{
			if (SetProperty(ref _actionKind, value, "ActionKind", null, Array.Empty<string>()))
			{
				ApplyRestoreDefaultsMode(value, flag: false);
				_exeNameDto.ActionKind = value.ToString();
				_callback?.Invoke();
			}
		}
	}

	public bool StartMinimized
	{
		get
		{
			return _startMinimized;
		}
		set
		{
			if (SetProperty(ref _startMinimized, value, "StartMinimized", null, Array.Empty<string>()))
			{
				_exeNameDto.StartMinimized = value;
				_callback?.Invoke();
			}
		}
	}

	public string StartArguments
	{
		get
		{
			return _startArguments;
		}
		set
		{
			if (SetProperty(ref _startArguments, value ?? string.Empty, "StartArguments", null, Array.Empty<string>()))
			{
				_exeNameDto.StartArguments = _startArguments;
				_callback?.Invoke();
			}
		}
	}

	public ObservableCollection<KindItem> ActionKindOptions { get; }

	public bool IsProcessStart => ActionKind == RestoreDefaultsMode.StartProcess;

	public bool IsTimeoutVisible
	{
		get
		{
			if (ActionKind != RestoreDefaultsMode.CloseProcess)
			{
				return IsProcessStart;
			}
			return true;
		}
	}

	public ObservableCollection<DisableHyperThreadingMode> AvailableAffinityPresets { get; }

	public bool IsSystemProcess => ContainsItem(ExeName);

	public bool IsPriorityEnabled => ChangePriority;

	public bool IsPriorityVisible => ChangePriority;

	public bool IsAffinityVisible => ChangeAffinity;

	public bool HasHybridCores => _hasHybridCores;

	public ObservableCollection<DisplayNameModel16> CpuPriorityOptions { get; }

	public ObservableCollection<DisplayNameModel16> IoPriorityOptions { get; }

	public ObservableCollection<DisplayNameModel16> PagePriorityOptions { get; }

	public ObservableCollection<TitleModel13> PriorityPresets { get; }

	public ObservableCollection<IndexModel> AffinityCores { get; } = new ObservableCollection<IndexModel>();


	public DisplayNameModel16 SelectedCpuPriority
	{
		get
		{
			DisplayNameModel16 displayNameModel = _selectedCpuPriority;
			if (displayNameModel == null)
			{
				ObservableCollection<DisplayNameModel16> cpuPriorityOptions = CpuPriorityOptions;
				if (cpuPriorityOptions == null)
				{
					return null;
				}
				displayNameModel = cpuPriorityOptions.FirstOrDefault();
			}
			return displayNameModel;
		}
		set
		{
			value = ResolveDisplayNameModel162(value, CpuPriorityOptions) ?? _selectedCpuPriority;
			if (value == null || !SetProperty(ref _selectedCpuPriority, value, "SelectedCpuPriority", null, Array.Empty<string>()))
			{
				return;
			}
			ExeNameDto exeNameDto = _exeNameDto;
			string text;
			if (value != null)
			{
				text = value.RegistryValue;
				if (text != null)
				{
					goto IL_0052;
				}
			}
			text = string.Empty;
			goto IL_0052;
			IL_0052:
			exeNameDto.CpuPriority = text;
			RunAction2();
			_callback?.Invoke();
		}
	}

	public DisplayNameModel16 SelectedIoPriority
	{
		get
		{
			DisplayNameModel16 displayNameModel = _selectedIoPriority;
			if (displayNameModel == null)
			{
				ObservableCollection<DisplayNameModel16> ioPriorityOptions = IoPriorityOptions;
				if (ioPriorityOptions == null)
				{
					return null;
				}
				displayNameModel = ioPriorityOptions.FirstOrDefault();
			}
			return displayNameModel;
		}
		set
		{
			value = ResolveDisplayNameModel162(value, IoPriorityOptions) ?? _selectedIoPriority;
			if (value == null || !SetProperty(ref _selectedIoPriority, value, "SelectedIoPriority", null, Array.Empty<string>()))
			{
				return;
			}
			ExeNameDto exeNameDto = _exeNameDto;
			string text;
			if (value != null)
			{
				text = value.RegistryValue;
				if (text != null)
				{
					goto IL_0052;
				}
			}
			text = string.Empty;
			goto IL_0052;
			IL_0052:
			exeNameDto.IoPriority = text;
			RunAction2();
			_callback?.Invoke();
		}
	}

	public DisplayNameModel16 SelectedPagePriority
	{
		get
		{
			DisplayNameModel16 displayNameModel = _selectedPagePriority;
			if (displayNameModel == null)
			{
				ObservableCollection<DisplayNameModel16> pagePriorityOptions = PagePriorityOptions;
				if (pagePriorityOptions == null)
				{
					return null;
				}
				displayNameModel = pagePriorityOptions.FirstOrDefault();
			}
			return displayNameModel;
		}
		set
		{
			value = ResolveDisplayNameModel162(value, PagePriorityOptions) ?? _selectedPagePriority;
			if (value == null || !SetProperty(ref _selectedPagePriority, value, "SelectedPagePriority", null, Array.Empty<string>()))
			{
				return;
			}
			ExeNameDto exeNameDto = _exeNameDto;
			string text;
			if (value != null)
			{
				text = value.RegistryValue;
				if (text != null)
				{
					goto IL_0052;
				}
			}
			text = string.Empty;
			goto IL_0052;
			IL_0052:
			exeNameDto.PagePriority = text;
			RunAction2();
			_callback?.Invoke();
		}
	}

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
				if (_isEnabled4)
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

	public DisplayNameModel(ExeNameDto exeNameDto, Action callback, bool flag2, bool flag3 = false)
	{
		_exeNameDto = exeNameDto ?? new ExeNameDto();
		_callback = callback;
		_hasHybridCores = flag2;
		_isEnabled = flag3;
		if (ValidateString(_exeNameDto.ExeName))
		{
			_exeNameDto.ExeName = string.Empty;
			_exeNameDto.ProcessPath = string.Empty;
		}
		CpuPriorityOptions = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items.Select(((string, string) valueTuple10) => new DisplayNameModel16(valueTuple10.Item1, valueTuple10.Item2)));
		IoPriorityOptions = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper.Items2.Select(((string, string) valueTuple11) => new DisplayNameModel16(valueTuple11.Item1, valueTuple11.Item2)));
		PagePriorityOptions = new ObservableCollection<DisplayNameModel16>(ProcessPriorityHelper._list5.Select(((string, string) valueTuple12) => new DisplayNameModel16(valueTuple12.Item1, valueTuple12.Item2)));
		AvailableAffinityPresets = new ObservableCollection<DisableHyperThreadingMode>((!flag2) ? new DisableHyperThreadingMode[4]
		{
			DisableHyperThreadingMode.Default,
			DisableHyperThreadingMode.DisableHyperThreading,
			DisableHyperThreadingMode.SkipFirstThread,
			DisableHyperThreadingMode.Custom
		} : new DisableHyperThreadingMode[6]
		{
			DisableHyperThreadingMode.Default,
			DisableHyperThreadingMode.DisableHyperThreading,
			DisableHyperThreadingMode.SkipFirstThread,
			DisableHyperThreadingMode.PerformanceCoresOnly,
			DisableHyperThreadingMode.EfficiencyCoresOnly,
			DisableHyperThreadingMode.Custom
		});
		ActionKindOptions = new ObservableCollection<KindItem>((!_isEnabled) ? new KindItem[6]
		{
			new KindItem(RestoreDefaultsMode.CloseProcess, LocalizationService.GetString("ProcessX_ActionKind_CloseProcess")),
			new KindItem(RestoreDefaultsMode.StartProcess, LocalizationService.GetString("ProcessX_ActionKind_StartProcess")),
			new KindItem(RestoreDefaultsMode.SuspendProcess, LocalizationService.GetString("ProcessX_ActionKind_SuspendProcess")),
			new KindItem(RestoreDefaultsMode.ResumeProcess, LocalizationService.GetString("ProcessX_ActionKind_ResumeProcess")),
			new KindItem(RestoreDefaultsMode.ChangePriorityAndAffinity, LocalizationService.GetString("ProcessX_ActionKind_ChangePriority")),
			new KindItem(RestoreDefaultsMode.EfficiencyMode, LocalizationService.GetString("ProcessX_ActionKind_EfficiencyMode"))
		} : new KindItem[6]
		{
			new KindItem(RestoreDefaultsMode.RestoreDefaults, LocalizationService.GetString("ProcessX_ActionKind_RestoreDefaults")),
			new KindItem(RestoreDefaultsMode.CloseProcess, LocalizationService.GetString("ProcessX_ActionKind_CloseProcess")),
			new KindItem(RestoreDefaultsMode.StartProcess, LocalizationService.GetString("ProcessX_ActionKind_StartProcess")),
			new KindItem(RestoreDefaultsMode.SuspendProcess, LocalizationService.GetString("ProcessX_ActionKind_SuspendProcess")),
			new KindItem(RestoreDefaultsMode.ResumeProcess, LocalizationService.GetString("ProcessX_ActionKind_ResumeProcess")),
			new KindItem(RestoreDefaultsMode.ChangePriorityAndAffinity, LocalizationService.GetString("ProcessX_ActionKind_ChangePriority"))
		});
		_exeName = _exeNameDto.ExeName ?? string.Empty;
		_processPath = _exeNameDto.ProcessPath ?? string.Empty;
		_useManualInput = _exeNameDto.UseManualInput;
		_closeProcess = _exeNameDto.CloseProcess;
		_changePriority = _exeNameDto.ChangePriority;
		_startProcess = _exeNameDto.StartProcess;
		_changeAffinity = _exeNameDto.ChangeAffinity;
		_efficiencyMode = !_isEnabled && _exeNameDto.EfficiencyMode;
		_timeoutSeconds = Math.Max(0, Math.Min(60, (_exeNameDto.TimeoutSeconds > 0) ? _exeNameDto.TimeoutSeconds : 0));
		_actionKind = ResolveRestoreDefaultsMode(_exeNameDto.ActionKind);
		if (_isEnabled && _actionKind == RestoreDefaultsMode.StartProcess)
		{
			_actionKind = RestoreDefaultsMode.CloseProcess;
		}
		_exeNameDto.AffinityPreset = string.Empty;
		_length = ResolveUInt64(_exeNameDto.AffinityMask);
		_affinityPreset = (_length.HasValue ? DisableHyperThreadingMode.Custom : DisableHyperThreadingMode.Default);
		_startMinimized = _exeNameDto.StartMinimized;
		_startArguments = _exeNameDto.StartArguments ?? string.Empty;
		_selectedCpuPriority = ResolveDisplayNameModel16(CpuPriorityOptions, _exeNameDto.CpuPriority);
		_selectedIoPriority = ResolveDisplayNameModel16(IoPriorityOptions, _exeNameDto.IoPriority);
		_selectedPagePriority = ResolveDisplayNameModel16(PagePriorityOptions, _exeNameDto.PagePriority);
		PriorityPresets = GetTitleModel13();
		_selectedPriorityPreset = GetTitleModel132();
		OnPropertyChanged("SelectedPriorityPreset");
		if (_isEnabled && !ActionKindOptions.Any(IsValidKindItem))
		{
			_actionKind = RestoreDefaultsMode.CloseProcess;
		}
		ResetState();
		RunAction3();
		ApplyRestoreDefaultsMode(_actionKind, flag: true);
		RunActionString(new string[3] { "SelectedCpuPriority", "SelectedIoPriority", "SelectedPagePriority" });
	}

	public ExeNameDto GetExeNameDto()
	{
		return _exeNameDto;
	}

	private void ApplyRestoreDefaultsMode(RestoreDefaultsMode restoreDefaultsMode, bool flag)
	{
		if (!_isEnabled2)
		{
			try
			{
				_isEnabled2 = true;
				_startProcess = restoreDefaultsMode == RestoreDefaultsMode.StartProcess;
				_closeProcess = restoreDefaultsMode == RestoreDefaultsMode.CloseProcess;
				_changePriority = restoreDefaultsMode == RestoreDefaultsMode.ChangePriorityAndAffinity;
				_changeAffinity = restoreDefaultsMode == RestoreDefaultsMode.ChangePriorityAndAffinity;
				_efficiencyMode = !_isEnabled && restoreDefaultsMode == RestoreDefaultsMode.EfficiencyMode;
				_exeNameDto.StartProcess = _startProcess;
				_exeNameDto.CloseProcess = _closeProcess;
				_exeNameDto.ChangePriority = _changePriority;
				_exeNameDto.ChangeAffinity = _changeAffinity;
				_exeNameDto.EfficiencyMode = _efficiencyMode;
				_exeNameDto.ActionKind = restoreDefaultsMode.ToString();
				OnPropertyChanged("StartProcess");
				OnPropertyChanged("CloseProcess");
				OnPropertyChanged("ChangePriority");
				OnPropertyChanged("ChangeAffinity");
				OnPropertyChanged("EfficiencyMode");
				OnPropertyChanged("IsPriorityEnabled");
				OnPropertyChanged("IsPriorityVisible");
				OnPropertyChanged("IsAffinityVisible");
				OnPropertyChanged("IsTimeoutVisible");
				OnPropertyChanged("IsProcessStart");
				RunActionString(new string[4] { "SelectedCpuPriority", "SelectedIoPriority", "SelectedPagePriority", "SelectedPriorityPreset" });
			}
			finally
			{
				_isEnabled2 = false;
			}
			if (!flag)
			{
				_callback?.Invoke();
			}
		}
	}

	private void RunActionBoolean(bool enabled, Kind kind)
	{
		if (_isEnabled || !enabled || _isEnabled2)
		{
			return;
		}
		try
		{
			_isEnabled2 = true;
			if (kind != 0)
			{
				StartProcess = false;
			}
			if (kind != (Kind)1)
			{
				CloseProcess = false;
			}
			if (kind != (Kind)2)
			{
				ChangePriority = false;
			}
			if (kind != (Kind)3)
			{
				ChangeAffinity = false;
			}
		}
		finally
		{
			_isEnabled2 = false;
		}
	}

	private static DisplayNameModel16 ResolveDisplayNameModel16(ObservableCollection<DisplayNameModel16> observableCollection, string text)
	{
		if (!string.IsNullOrWhiteSpace(text) && observableCollection.Any((DisplayNameModel16 displayNameMod4) => displayNameMod4.RegistryValue == text))
		{
			return observableCollection.FirstOrDefault((DisplayNameModel16 displayNameMod5) => displayNameMod5.RegistryValue == text);
		}
		return observableCollection.FirstOrDefault();
	}

	private static DisplayNameModel16 ResolveDisplayNameModel162(DisplayNameModel16 displayNameModel16, ObservableCollection<DisplayNameModel16> observableCollection)
	{
		DisplayNameModel16 displayNameModel17 = displayNameModel16;
		if (displayNameModel17 == null)
		{
			if (observableCollection == null)
			{
				return null;
			}
			displayNameModel17 = observableCollection.FirstOrDefault();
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
		_isEnabled4 = true;
		switch (displayNameOption)
		{
		case (DisplayNameOption)0:
			SelectedCpuPriority = ResolveDisplayNameModel16(CpuPriorityOptions, string.Empty);
			SelectedIoPriority = ResolveDisplayNameModel16(IoPriorityOptions, string.Empty);
			SelectedPagePriority = ResolveDisplayNameModel16(PagePriorityOptions, string.Empty);
			break;
		case (DisplayNameOption)1:
			SelectedCpuPriority = ResolveDisplayNameModel16(CpuPriorityOptions, "5");
			SelectedIoPriority = ResolveDisplayNameModel16(IoPriorityOptions, "1");
			SelectedPagePriority = ResolveDisplayNameModel16(PagePriorityOptions, "3");
			break;
		case (DisplayNameOption)2:
			SelectedCpuPriority = ResolveDisplayNameModel16(CpuPriorityOptions, "5");
			SelectedIoPriority = ResolveDisplayNameModel16(IoPriorityOptions, "0");
			SelectedPagePriority = ResolveDisplayNameModel16(PagePriorityOptions, "2");
			break;
		}
		_isEnabled4 = false;
		RunAction2();
	}

	private void RunAction2()
	{
		if (_isEnabled4)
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
			_isEnabled4 = true;
			SetProperty(ref _selectedPriorityPreset, titleModel134, "SelectedPriorityPreset", null, Array.Empty<string>());
			_isEnabled4 = false;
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
		TitleModel13 titleModel138;
		if (priorityPresets != null)
		{
			titleModel138 = priorityPresets.FirstOrDefault((TitleModel13 titleModel137) => titleModel137.GetDisplayNameOption() == displayNameOption);
			if (titleModel138 != null)
			{
				goto IL_0045;
			}
		}
		ObservableCollection<TitleModel13> priorityPresets2 = PriorityPresets;
		if (priorityPresets2 == null)
		{
			return null;
		}
		titleModel138 = priorityPresets2.FirstOrDefault();
		goto IL_0045;
		IL_0045:
		return titleModel138;
	}

	private static bool Matches(string value, string text, string text2, string text3, string text4, string text5)
	{
		if (string.Equals(value ?? string.Empty, text3, StringComparison.OrdinalIgnoreCase) && string.Equals(text ?? string.Empty, text4, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(text2 ?? string.Empty, text5, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static RestoreDefaultsMode ResolveRestoreDefaultsMode(string value)
	{
		if (Enum.TryParse<RestoreDefaultsMode>(value, ignoreCase: true, out var result))
		{
			return result;
		}
		return RestoreDefaultsMode.StartProcess;
	}

	private void ResetState()
	{
		AffinityCores.Clear();
		List<CoreModel4> list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List;
		if ((list == null || list.Count == 0) && !BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled2)
		{
			BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.RunAction();
			list = BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.List;
		}
		int val = ((list == null || list.Count <= 0) ? Math.Max(Environment.ProcessorCount, BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.Count2) : (list.Max((CoreModel4 coreModel413) => coreModel413.Thread) + 1));
		val = Math.Min(val, 64);
		Dictionary<int, CoreModel4> dictionary = list?.GroupBy((CoreModel4 coreModel414) => coreModel414.Thread).ToDictionary((IGrouping<int, CoreModel4> grouping15) => grouping15.Key, (IGrouping<int, CoreModel4> grouping16) => grouping16.First());
		for (int i = 0; i < val; i++)
		{
			int count;
			int count2;
			bool flag;
			string text;
			bool flag2;
			if (dictionary != null && dictionary.TryGetValue(i, out var value))
			{
				count = value.Core;
				count2 = value.Thread;
				flag = value.IsECore;
				text = value.TopologyLabel;
				flag2 = value.GetNullable().HasValue;
			}
			else
			{
				count = (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled ? (i / 2) : i);
				count2 = i;
				flag = false;
				text = null;
				flag2 = false;
			}
			IndexModel indexModel = new IndexModel(i, flag: true, count, count2, flag, text, flag2);
			indexModel.PropertyChanged += OnPropertyChanged;
			AffinityCores.Add(indexModel);
		}
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsSelected" || e.PropertyName == "IsChosen")
		{
			RunAction4(enabled: false);
		}
	}

	private void RunAction3()
	{
		if (_isEnabled)
		{
			CleanupResources(enabled: true);
			RunAction4(enabled: true);
		}
		else if (_length.HasValue)
		{
			ApplyUInt64(_length.Value);
			SetProperty(ref _affinityPreset, DisableHyperThreadingMode.Custom, "AffinityPreset", null, Array.Empty<string>());
			RunAction4(enabled: true);
		}
		else
		{
			SetProperty(ref _affinityPreset, DisableHyperThreadingMode.Default, "AffinityPreset", null, Array.Empty<string>());
			ApplyDisableHyperThreadingMode(_affinityPreset);
		}
	}

	private void ApplyDisableHyperThreadingMode(DisableHyperThreadingMode disableHyperThreadingMode)
	{
		_isEnabled3 = true;
		switch (disableHyperThreadingMode)
		{
		case DisableHyperThreadingMode.Default:
			CleanupResources(enabled: true);
			break;
		case DisableHyperThreadingMode.DisableHyperThreading:
			AddEntry();
			break;
		case DisableHyperThreadingMode.SkipFirstThread:
			CleanupResources(enabled: true);
			if (AffinityCores.Count > 0)
			{
				AffinityCores[0].RunActionBoolean(enabled: false);
			}
			RunAction4(enabled: true);
			break;
		case DisableHyperThreadingMode.PerformanceCoresOnly:
			CleanupResourcesBoolean(enabled: false);
			break;
		case DisableHyperThreadingMode.EfficiencyCoresOnly:
			CleanupResourcesBoolean(enabled: true);
			break;
		}
		_isEnabled3 = false;
		RunAction4(enabled: true);
	}

	private void ApplyUInt64(ulong value)
	{
		_isEnabled3 = true;
		for (int i = 0; i < AffinityCores.Count; i++)
		{
			bool enabled = (value & (ulong)(1L << i)) > 0L;
			AffinityCores[i].RunActionBoolean(enabled);
		}
		_isEnabled3 = false;
	}

	private void RunAction4(bool enabled)
	{
		if (_isEnabled3)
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
		_length = (flag ? null : new ulong?(num));
		ExeNameDto exeNameDto = _exeNameDto;
		ref ulong? length = ref _length;
		string text;
		if (length.HasValue)
		{
			text = length.GetValueOrDefault().ToString();
			if (text != null)
			{
				goto IL_00ad;
			}
		}
		text = string.Empty;
		goto IL_00ad;
		IL_00ad:
		exeNameDto.AffinityMask = text;
		if (!enabled)
		{
			DisableHyperThreadingMode item = ResolveDisableHyperThreadingMode(flag);
			SetProperty(ref _affinityPreset, item, "AffinityPreset", null, Array.Empty<string>());
		}
		_callback?.Invoke();
	}

	private DisableHyperThreadingMode ResolveDisableHyperThreadingMode(bool enabled)
	{
		if (enabled)
		{
			return DisableHyperThreadingMode.Default;
		}
		List<IndexModel> list = AffinityCores.Where((IndexModel indexModel17) => indexModel17.IsSelected).ToList();
		if (list.Count == 0)
		{
			return DisableHyperThreadingMode.Custom;
		}
		int num = AffinityCores.Select((IndexModel indexModel18) => indexModel18.Core).Distinct().Count();
		if (list.GroupBy((IndexModel indexModel19) => indexModel19.Core).All((IGrouping<int, IndexModel> grouping20) => grouping20.Count() == 1) && list.Select((IndexModel indexModel21) => indexModel21.Core).Distinct().Count() == num)
		{
			return DisableHyperThreadingMode.DisableHyperThreading;
		}
		if (AffinityCores.Count > 0 && !AffinityCores[0].IsSelected && AffinityCores.Skip(1).All((IndexModel indexModel22) => indexModel22.IsSelected))
		{
			return DisableHyperThreadingMode.SkipFirstThread;
		}
		if (_hasHybridCores)
		{
			if (list.All((IndexModel indexModel23) => !indexModel23.IsECore))
			{
				return DisableHyperThreadingMode.PerformanceCoresOnly;
			}
			if (list.All((IndexModel indexModel24) => indexModel24.IsECore))
			{
				return DisableHyperThreadingMode.EfficiencyCoresOnly;
			}
		}
		return DisableHyperThreadingMode.Custom;
	}

	private void CleanupResources(bool enabled)
	{
		foreach (IndexModel affinityCore in AffinityCores)
		{
			affinityCore.RunActionBoolean(enabled);
		}
	}

	private void AddEntry()
	{
		if (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.WmiQueryService.IsEnabled && AffinityCores.Count != 0)
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (IndexModel affinityCore in AffinityCores)
			{
				bool enabled = hashSet.Add(affinityCore.Core);
				affinityCore.RunActionBoolean(enabled);
			}
			RunAction4(enabled: true);
		}
		else
		{
			CleanupResources(enabled: true);
			RunAction4(enabled: true);
		}
	}

	private void CleanupResourcesBoolean(bool enabled)
	{
		if (!_hasHybridCores)
		{
			CleanupResources(enabled: true);
			RunAction4(enabled: true);
			return;
		}
		foreach (IndexModel affinityCore in AffinityCores)
		{
			affinityCore.RunActionBoolean(affinityCore.IsECore == enabled);
		}
		RunAction4(enabled: true);
	}

	private static ulong? ResolveUInt64(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (ulong.TryParse(value, out var result))
		{
			return result;
		}
		if (ulong.TryParse(value.TrimStart('0', 'x', 'X'), NumberStyles.HexNumber, null, out result))
		{
			return result;
		}
		return null;
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		value = value.Trim();
		if (!value.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
		{
			value += ".exe";
		}
		return value;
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
		string text2 = (text.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? text.Substring(0, text.Length - 4) : text);
		if (!BoosterXService._set2.Contains(text.ToLower()) && !BoosterXService._set2.Contains(text.ToLower()))
		{
			if (!BoosterXService._set.Contains(text.ToLower()))
			{
				return BoosterXService._set.Contains(text2.ToLower());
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

	private bool IsValidKindItem(KindItem kindItem)
	{
		return kindItem.Kind == _actionKind;
	}
}
