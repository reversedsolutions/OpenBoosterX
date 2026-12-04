using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CurveOptimizer;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Profiles;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.AppFeatures.Modules.Bios;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCpuTopologySnapshot : ObservableViewModelBase
{
	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public bool IsEnabled;

		public AmdCpuTopologySnapshot AmdCpuTopologySnapshot;

		public string[] Entries;

		public SessionIdModel SessionIdModel;

		internal bool IsValidReadOnlyDictionary(IReadOnlyDictionary<string, int> map16)
		{
			if (IsEnabled && AmdCpuTopologySnapshot.GetMinimumModel2() != null && map16 != null && Entries.Length != 0 && Entries.Distinct().Count() == Entries.Length && map16.Count == Entries.Length && Entries.All(map16.ContainsKey))
			{
				return map16.Values.All((int value17) => AmdCpuTopologySnapshot.GetMinimumModel2().ContainsItem(value17));
			}
			return false;
		}

		internal bool Validate(int value17)
		{
			return AmdCpuTopologySnapshot.GetMinimumModel2().ContainsItem(value17);
		}

		internal bool IsValidKeyValuePair(KeyValuePair<string, int> keyValuePair18)
		{
			return SessionIdModel.AcceptedValues[keyValuePair18.Key] == keyValuePair18.Value;
		}
	}

	internal sealed class SubEntry
	{
		public SensorTypeManager[] SensorTypeManagerArray;
	}

	private readonly AmdCompatibilityService _amdCompatibilityService = new AmdCompatibilityService();

	private readonly AmdPboRuntimeService2 _amdPboRuntimeService2 = new AmdPboRuntimeService2(null, null, null, null, null, null, AmdRuntimeHelper.IsValidCpuNameModel);

	private AmdCoSessionService _hasCoSession = new AmdCoSessionService();

	private CoresModel _coresModel;

	private readonly IAmdFirmwareSave _amdFirmwareSave;

	private BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel _catalogIdModel;

	private CatalogIdModelManager _catalogIdModelManager;

	private ScalarModel2 _scalarModel2;

	private string _biosReadbackStatus;

	private string _biosStatus;

	private string _text;

	private readonly AmdProfileService _amdProfileService = new AmdProfileService();

	private readonly bool _isEnabled;

	private readonly Func<AmdAutoCoService> _factory;

	private readonly Func<VerifiedComputationFailuModel> _factory2;

	private readonly Func<string> _factory3;

	private readonly Func<int, CancellationToken, Task<string>> _factory4;

	private readonly Func<string> _factory5;

	private Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> _autoCoBackendReady;

	private Func<CoreModel2, CancellationToken, Task<ClassificationModel>> _factory6;

	private Func<BootIdentityModel2> _factory7;

	private IAmdStartup _amdStartup;

	private readonly StartupProfileService _startupProfileService;

	private CpuNameModel _canUseAcceleratedStart;

	private NormalizedCoreIndexModelManager __value;

	private CpuSetTopologyService _cpuSetTopologyService;

	private Task _task = Task.CompletedTask;

	private IReadOnlyList<CSummitCPUModeManager> _runtimeSupport = Array.Empty<CSummitCPUModeManager>();

	private UnknownNoReliableReaderServiceManager __value2;

	private VersionModel17 _profileQualifiedDesiredSummary;

	private VersionModel17 _canSaveAutoCoResult;

	private readonly string _name;

	private bool _isEnabled2;

	private bool _selectedCoMode;

	private bool _isEnabled3;

	private IReadOnlyDictionary<string, int> _isCurrentCoKnown = new Dictionary<string, int>();

	private IReadOnlyDictionary<string, int> _readOnlyDictionary;

	private string _text2;

	private string _text3;

	private string _text4;

	private string _text5 = "Unknown";

	private string _text6;

	private bool _isEnabled4;

	private bool _canApplyAtStartup;

	private VerifiedComputationFailuModel _verifiedComputationFailuModel;

	private ReasonModel12 _startupEligibilityText;

	private VersionModel10 _isStartupRegistered;

	private ReasonModel25 _reasonModel25;

	private CancellationTokenSource _autoPresentationState;

	private ProgressEntry _canPauseAuto;

	private bool _isEnabled5;

	private Task _task2;

	private bool _isRefreshing;

	private bool _isAutoRunning;

	private LegacyMode _legacyMode;

	private int _selectedAutoMode = 1;

	private int _selectedAutoStartStrategy;

	private string _text7;

	private string _canUsePreviousValidatedStart;

	private IncludeMixedModel _customAutoSettings;

	private AlgorithmVersionModel _algorithmVersionModel;

	private Action<string> _callback;

	private int _selectedCoMode2 = 1;

	private int? _allCoreValue;

	private string _autoProgressText;

	private string _autoResultText;

	private string _simulationResult;

	private string _profileStatus;

	private string _recoveryStatus;

	private string _startupStatus;

	private readonly Func<CpuNameModel, NormalizedCoreIndexModelManager, IReadOnlyDictionary<string, int>, CancellationToken, Task<GuidManager>> _factory8;

	private IsAutoTestingModel _qualificationCore;

	private int _qualificationMargin = -10;

	private string _firstWriteResult;

	private bool _isEnabled6;

	private bool _canUseProfileFiles;

	private string _coPreparationText;

	private readonly object _syncRoot = new object();

	private Task<bool> _task3;

	private CancellationTokenSource _cts;

	private CancellationToken _cancellationToken;

	private Func<CancellationToken, Task<CanRunSmokeModel>> _factory9;

	private Func<CancellationToken, Task<DateTimeManager4>> _factory10;

	private Func<CancellationToken, Task> _factory11;

	private Func<Task<bool>> _factory12;

	private Action _callback2;

	private string _text8;

	private DateTime _timestamp;

	private Func<DateTime> _func = () => DateTime.UtcNow;

	internal static readonly TimeSpan _duration = TimeSpan.FromMinutes(1.0);

	private string _text9;

	private bool _isEnabled7;

	private int _count;

	private string _coSessionResult;

	private bool _isEnabled8;

	private AmdCoSessionService _amdCoSessionService;

	private string _text10;

	private string _text11;

	private Func<bool> _func2 = () => false;

	private Func<DateTimeManager4> _func3 = LibreHardwareService.GetDateTimeManager4;

	private Func<bool> _func4 = () => CoreUtility10.IsValidIMarker(new MarkerService2());

	private string _allCoreQualificationResult;

	private readonly Stopwatch _autoElapsedText = new Stopwatch();

	private DispatcherTimer _timer;

	private TimeSpan _autoClockText;

	private bool _hasPendingCoEdits;

	private bool _flag;

	private bool _isPersisting;

	private bool _persistenceStartupAction;

	private bool _persistenceStartupStatus;

	private string _persistenceStatus;

	public bool IsCurrentCoKnown => _isCurrentCoKnown.Count > 0;

	public string CurrentCoStateText => LocalizationService.GetString(IsCurrentCoKnown ? "AmdCoCurrentStateKnown" : "AmdCoCurrentStateUnknown");

	public bool CanSaveAutoCoResult
	{
		get
		{
			if (_canSaveAutoCoResult != null)
			{
				return !IsAutoRunning;
			}
			return false;
		}
	}

	public bool CanUseProfileFiles
	{
		get
		{
			if (!IsAutoRunning)
			{
				return !_canUseProfileFiles;
			}
			return false;
		}
	}

	public int SelectedAutoStartStrategy
	{
		get
		{
			return _selectedAutoStartStrategy;
		}
		set
		{
			if (!IsAutoRunning)
			{
				switch (value)
				{
				case 1:
					value = 0;
					break;
				case 0:
				case 2:
					break;
				default:
					return;
				}
				if (SetProperty(ref _selectedAutoStartStrategy, value, "SelectedAutoStartStrategy", null, Array.Empty<string>()))
				{
					OnPropertyChanged("AutoStartStrategyDescription");
					RunAction2();
				}
			}
		}
	}

	public string AutoStartStrategyDescription
	{
		get
		{
			string value = ((_selectedAutoStartStrategy != 2) ? "AmdAutoStartDescriptionAdaptive" : (CanUsePreviousValidatedStart ? "AmdAutoStartDescriptionPreviousValidated" : "AmdAutoPreviousNeedsRevalidation"));
			return LocalizationService.GetString(value);
		}
	}

	public bool CanUseAcceleratedStart => AmdCoSessionService2.FormatText(_canUseAcceleratedStart, __value) == null;

	public bool CanUsePreviousValidatedStart
	{
		get
		{
			if (_canUsePreviousValidatedStart != null)
			{
				return AutoCoPreviousHelper.Matches(_canSaveAutoCoResult, _text7, _canUseAcceleratedStart, __value);
			}
			return false;
		}
	}

	public IncludeMixedModel CustomAutoSettings => _customAutoSettings ?? (_customAutoSettings = new IncludeMixedModel(RunAction2, null, GetMinimumModel22));

	public bool IsCustomAutoMode => SelectedAutoMode == 3;

	public string AutoModeDescription => LocalizationService.GetString("AmdAutoDescription" + (AmdAutoCoPreset)SelectedAutoMode);

	public string AutoConfigurationError
	{
		get
		{
			string text = GetText3();
			if (text == null)
			{
				return null;
			}
			return LocalizationService.GetString(text);
		}
	}

	public ObservableCollection<ToolTipModel> Controls { get; } = new ObservableCollection<ToolTipModel>();


	public ObservableCollection<IsAutoTestingModel> Cores { get; } = new ObservableCollection<IsAutoTestingModel>();


	public ObservableCollection<string> DeveloperCapabilities { get; } = new ObservableCollection<string>();


	public string HeaderSummary
	{
		get
		{
			if (_canUseAcceleratedStart != null)
			{
				return $"{_canUseAcceleratedStart.GetMatisseMode()} · {_canUseAcceleratedStart.GetAm4V2Mode()} · PawnIO / RyzenSMU";
			}
			return LocalizationService.GetString("AmdPboUnavailable");
		}
	}

	public string RuntimeSupport
	{
		get
		{
			if (!_runtimeSupport.Any((CSummitCPUModeManager cSummitCPUMode80) => cSummitCPUMode80.GetFlag6()))
			{
				return LocalizationService.GetString("AmdPboProductRuntimeGated");
			}
			return LocalizationService.GetString("AmdPboProductRuntimeAvailable");
		}
	}

	public string TemporaryBadge => LocalizationService.GetString("AmdPboProductTemporaryBadge");

	public string CoRange
	{
		get
		{
			MinimumModel2 minimumModel = GetMinimumModel2();
			if (minimumModel == null)
			{
				return "—";
			}
			return $"{minimumModel.Minimum:+0;-0;0}…{minimumModel.Maximum:+0;-0;0}";
		}
	}

	public string CoRangeDescription
	{
		get
		{
			MinimumModel2 minimumModel = GetMinimumModel2();
			if (minimumModel == null)
			{
				return LocalizationService.GetString("AmdCoAutoRangeUnavailable");
			}
			return string.Format(LocalizationService.GetString("AmdCoEditorRangeDescription"), CoRange, minimumModel.Step);
		}
	}

	public bool CanEditCurveOptimizer
	{
		get
		{
			if (!IsRefreshing && !_canUseProfileFiles && !IsAutoRunning && !GetFunc2()())
			{
				CSummitCPUModeManager cSummitCPUModeManager = _runtimeSupport.FirstOrDefault(IsValidCSummitCPUModeManager);
				if (cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag6())
				{
					return cSummitCPUModeManager.GetFlag10();
				}
				return false;
			}
			return false;
		}
	}

	public int SelectedCoMode
	{
		get
		{
			return _selectedCoMode2;
		}
		set
		{
			int num = Math.Max(0, Math.Min(1, value));
			if (_selectedCoMode2 == num)
			{
				return;
			}
			if (!_selectedCoMode)
			{
				bool selectedCoMode = _selectedCoMode;
				_selectedCoMode = true;
				if (num == 1 && AllCoreValue.HasValue)
				{
					foreach (IsAutoTestingModel core in Cores)
					{
						core.EditorValue = AllCoreValue;
					}
				}
				if (num == 0)
				{
					AllCoreValue = ((Cores.Count <= 0 || !Cores.All((IsAutoTestingModel isAutoTestingM81) => isAutoTestingM81.EditorValue.HasValue) || Cores.Select((IsAutoTestingModel isAutoTestingM82) => isAutoTestingM82.EditorValue).Distinct().Count() != 1) ? null : Cores[0].EditorValue);
				}
				_selectedCoMode = selectedCoMode;
			}
			SetProperty(ref _selectedCoMode2, num, "SelectedCoMode", null, Array.Empty<string>());
			SetAutoResultText(enabled: true);
			RunActionString(new string[3] { "CanSaveToBios", "BiosStatus", "CanEditCurveOptimizer" });
		}
	}

	public int? AllCoreValue
	{
		get
		{
			return _allCoreValue;
		}
		set
		{
			if (SetProperty(ref _allCoreValue, value, "AllCoreValue", null, Array.Empty<string>()) && SelectedCoMode == 0)
			{
				SetAutoResultText(enabled: true);
			}
			RunActionString(new string[2] { "CanSaveToBios", "BiosStatus" });
		}
	}

	public bool IsCoPreparing => _canUseProfileFiles;

	public bool CanRetryCoPreparation
	{
		get
		{
			if (!_canUseProfileFiles && !IsAutoRunning && !IsRefreshing && !GetFunc2()() && !_cancellationToken.IsCancellationRequested && _task3 != null)
			{
				return !_isEnabled6;
			}
			return false;
		}
	}

	public bool HasCoSession => _hasCoSession.Validate();

	public bool CanArchiveCoRecovery
	{
		get
		{
			bool flag;
			if (flag = !IsAutoRunning && !HasCoSession && _verifiedComputationFailuModel != null)
			{
				RestoreStatus restoreStatus = _verifiedComputationFailuModel.RestoreStatus;
				bool flag2 = ((restoreStatus == (RestoreStatus)1 || restoreStatus == (RestoreStatus)3) ? true : false);
				flag = !flag2;
			}
			if (flag && !_verifiedComputationFailuModel.Active)
			{
				return AmdPboRecoveryHelper.Matches(_factory3());
			}
			return false;
		}
	}

	public bool CanCloseCoSession
	{
		get
		{
			if (HasCoSession)
			{
				return !IsAutoRunning;
			}
			return false;
		}
	}

	public bool CanOpenManualCoSession => FormatTextString("Manual", flag: true) == null;

	public string ManualCoSessionAvailability => FormatTextString("Manual", flag: true) ?? LocalizationService.GetString("AmdCoSessionReadyForConsent");

	public string ExperimentalAutoAvailability => FormatTextString("AutoCO", flag: true) ?? LocalizationService.GetString("AmdCoSessionReadyForConsent");

	public bool CanApplyManualCoVector
	{
		get
		{
			if (HasCoSession && !IsAutoRunning && !IsRefreshing && _hasCoSession.GetText2() == "Manual" && !_hasCoSession.GetSessionIdModel().RebootRequired)
			{
				return !_hasCoSession.GetSessionIdModel().PendingTransactionId.HasValue;
			}
			return false;
		}
	}

	public string CoSessionResult => _coSessionResult ?? LocalizationService.GetString("AmdCoSessionDescription");

	public bool CanPrepareCo
	{
		get
		{
			if (GetText6() == null)
			{
				return _canUseAcceleratedStart != null;
			}
			return false;
		}
	}

	public bool CanRunCoQualification => GetText7() == null;

	public string AllCoreQualificationResult => _allCoreQualificationResult;

	public bool CanRunAllCoreQualification
	{
		get
		{
			if (GetText6() == null && !HasCoSession)
			{
				return AmdAllCoreQualificationHelper.FormatText(_canUseAcceleratedStart, __value) == null;
			}
			return false;
		}
	}

	public bool CanRunCoDiagnostic => GetText7() == null;

	public string CoAvailabilityText => GetText7() ?? LocalizationService.GetString("AmdCoPreparedReady");

	public string CoPreparationText => _coPreparationText ?? LocalizationService.GetString("AmdCoPrepareDescription");

	public IsAutoTestingModel QualificationCore
	{
		get
		{
			return _qualificationCore;
		}
		set
		{
			SetProperty(ref _qualificationCore, value, "QualificationCore", null, new string[1] { "CoQualificationPreview" });
			RunAction6();
		}
	}

	public int QualificationMargin
	{
		get
		{
			return _qualificationMargin;
		}
		set
		{
			SetProperty(ref _qualificationMargin, value, "QualificationMargin", null, new string[1] { "CoQualificationPreview" });
			RunAction6();
		}
	}

	public string FirstWriteResult
	{
		get
		{
			return _firstWriteResult;
		}
		private set
		{
			SetProperty(ref _firstWriteResult, value, "FirstWriteResult", null, Array.Empty<string>());
		}
	}

	public string CoQualificationPreview
	{
		get
		{
			if (_canUseAcceleratedStart != null)
			{
				NormalizedCoreIndexModelManager _value = __value;
				if (_value == null || _value.GetReadOnlyList().Count != 0)
				{
					try
					{
						CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
						NormalizedCoreIndexModelManager _value2 = __value;
						int count = QualificationCore?.CoreIndex ?? __value.GetReadOnlyList()[0].NormalizedCoreIndex;
						CoreItem10 coreItem = new CoreItem10();
						coreItem.SetNumber(QualificationMargin);
						CommandModel4 commandModel = AmdSingleCoreQualificationHelper.ResolveCommandModel3(canUseAcceleratedStart, _value2, count, coreItem).Command?.GetCommandModel4();
						return (commandModel == null) ? "—" : string.Format("{0}; command=0x{1:X2}; selector=0x{2:X8}; args={3}; write=False", commandModel.GetMp1Mode(), commandModel.Command, commandModel.GetUInt32(), string.Join(",", commandModel.GetReadOnlyList().Select((uint value88) => $"0x{value88:X8}")));
					}
					catch
					{
						return "—";
					}
				}
			}
			return "—";
		}
	}

	public bool IsRefreshing
	{
		get
		{
			return _isRefreshing;
		}
		private set
		{
			SetProperty(ref _isRefreshing, value, "IsRefreshing", null, new string[5] { "CanApplyAtStartup", "CanToggleStartupApply", "CanSaveToBios", "CanPrepareBiosPreview", "CanEditCurveOptimizer" });
		}
	}

	public bool IsAutoRunning
	{
		get
		{
			return _isAutoRunning;
		}
		private set
		{
			SetProperty(ref _isAutoRunning, value, "IsAutoRunning", null, new string[20]
			{
				"CanRunSimulation", "CanCancelAuto", "CanStartAutoOptimize", "CanUseProfileFiles", "CanSaveAutoCoResult", "CanPauseAuto", "CanResumePausedAuto", "CanEditCurveOptimizer", "IsAutoIdle", "AutoOptimizeToolTip",
				"AutoCoAvailabilityText", "CanResume", "ResumeToolTip", "AutoPresentationState", "AutoSetupVisible", "AutoExecutionVisible", "AutoResumeVisible", "AutoStartVisible", "AutoCancelVisible", "AutoCustomSetupVisible"
			});
		}
	}

	public int SelectedAutoMode
	{
		get
		{
			return _selectedAutoMode;
		}
		set
		{
			SetProperty(ref _selectedAutoMode, Math.Max(0, Math.Min(3, value)), "SelectedAutoMode", RunAction2, new string[3] { "IsCustomAutoMode", "AutoModeDescription", "AutoCustomSetupVisible" });
		}
	}

	public string EstimatedDuration
	{
		get
		{
			if (GetText3() != null)
			{
				return LocalizationService.GetString("AmdAutoEstimateInvalid");
			}
			(double, double) tuple = GetAlgorithmVersionModel2().ResolveValueTuple(Cores.Count, __value);
			string value = SelectedAutoMode switch
			{
				0 => "AmdAutoModeFast", 
				2 => "AmdAutoModeThorough", 
				3 => "AmdAutoModeCustom", 
				_ => "AmdAutoModeRecommended", 
			};
			return string.Format(LocalizationService.GetString("AmdAutoEstimatedDurationByMode"), Math.Ceiling(tuple.Item1), Math.Ceiling(tuple.Item2), LocalizationService.GetString(value));
		}
	}

	public bool AutoCoBackendReady
	{
		get
		{
			if (_autoCoBackendReady != null)
			{
				return _factory6 != null;
			}
			return false;
		}
	}

	public bool CanStartAutoOptimize
	{
		get
		{
			if (!_canUseProfileFiles && !IsRefreshing && !GetFunc2()())
			{
				return FormatTextBoolean(enabled: true) == null;
			}
			return false;
		}
	}

	public string AutoOptimizeToolTip => AutoCoAvailabilityText;

	public string AutoCoAvailabilityText
	{
		get
		{
			if (!_canUseProfileFiles)
			{
				if (_task3 != null && !_isEnabled6)
				{
					return CoPreparationText;
				}
				return LocalizationService.GetString(FormatTextBoolean(enabled: true) ?? "AmdCoAutoReady");
			}
			return LocalizationService.GetString("AmdCoAutoPreparing");
		}
	}

	public bool IsSimulationVisible => AmdPboHardwareQualificationService.Validate();

	public bool CanRunSimulation
	{
		get
		{
			if (IsSimulationVisible && !IsAutoRunning && !HasCoSession && _canUseAcceleratedStart != null)
			{
				return Cores.Count > 0;
			}
			return false;
		}
	}

	public bool CanCancelAuto
	{
		get
		{
			if (!IsAutoRunning && !_canUseProfileFiles)
			{
				return AutoResumeVisible;
			}
			return true;
		}
	}

	public bool IsAutoIdle => !IsAutoRunning;

	public AutoPresentationState AutoPresentationState
	{
		get
		{
			if (IsAutoRunning)
			{
				CancellationTokenSource autoPresentationState = _autoPresentationState;
				if (autoPresentationState != null && autoPresentationState.IsCancellationRequested)
				{
					return (AutoPresentationState)3;
				}
			}
			if (IsAutoRunning && _legacyMode == LegacyMode.Probation)
			{
				return (AutoPresentationState)5;
			}
			if (!IsAutoRunning)
			{
				if (!_canUseProfileFiles)
				{
					if (!AmdAutoCoHelper.IsValidVerifiedComputationFailuModel(_verifiedComputationFailuModel))
					{
						CoresModel coresModel = _coresModel;
						if (coresModel == null || coresModel.State != NotStartedMode.Completed)
						{
							if (_coresModel == null)
							{
								return (AutoPresentationState)0;
							}
							return (AutoPresentationState)7;
						}
						return (AutoPresentationState)6;
					}
					return (AutoPresentationState)4;
				}
				return (AutoPresentationState)1;
			}
			return (AutoPresentationState)2;
		}
	}

	public bool AutoSetupVisible
	{
		get
		{
			AutoPresentationState autoPresentationState = AutoPresentationState;
			if ((uint)autoPresentationState > 1u && (uint)(autoPresentationState - 6) > 1u)
			{
				return false;
			}
			return true;
		}
	}

	public bool AutoExecutionVisible => !AutoSetupVisible;

	public bool AutoResumeVisible => AutoPresentationState == (AutoPresentationState)4;

	public bool AutoStartVisible => AutoSetupVisible;

	public bool AutoCustomSetupVisible
	{
		get
		{
			if (AutoSetupVisible)
			{
				return IsCustomAutoMode;
			}
			return false;
		}
	}

	public bool AutoCancelVisible
	{
		get
		{
			AutoPresentationState autoPresentationState = AutoPresentationState;
			if ((uint)(autoPresentationState - 1) > 1u && (uint)(autoPresentationState - 4) > 1u)
			{
				return false;
			}
			return true;
		}
	}

	public bool CanPauseAuto
	{
		get
		{
			if (IsAutoRunning && _canPauseAuto != null)
			{
				CancellationTokenSource autoPresentationState = _autoPresentationState;
				if (autoPresentationState == null || !autoPresentationState.IsCancellationRequested)
				{
					return !_isEnabled5;
				}
			}
			return false;
		}
	}

	public bool CanResumePausedAuto
	{
		get
		{
			if (IsAutoRunning && _canPauseAuto != null)
			{
				CancellationTokenSource autoPresentationState = _autoPresentationState;
				if (autoPresentationState == null || !autoPresentationState.IsCancellationRequested)
				{
					return _isEnabled5;
				}
			}
			return false;
		}
	}

	public string AutoProgressText
	{
		get
		{
			return _autoProgressText;
		}
		private set
		{
			SetProperty(ref _autoProgressText, value, "AutoProgressText", null, Array.Empty<string>());
		}
	}

	public string AutoResultText
	{
		get
		{
			return _autoResultText;
		}
		private set
		{
			SetProperty(ref _autoResultText, value, "AutoResultText", null, new string[1] { "HasAutoResult" });
		}
	}

	public bool HasAutoResult => !string.IsNullOrWhiteSpace(AutoResultText);

	public string SimulationResult
	{
		get
		{
			return _simulationResult;
		}
		private set
		{
			SetProperty(ref _simulationResult, value, "SimulationResult", null, new string[1] { "HasSimulationResult" });
		}
	}

	public bool HasSimulationResult => !string.IsNullOrWhiteSpace(SimulationResult);

	public string ProfileStatus
	{
		get
		{
			return _profileStatus;
		}
		private set
		{
			SetProperty(ref _profileStatus, value, "ProfileStatus", null, new string[4] { "HasProfileStatus", "CanApplyLoadedProfileTemporarily", "ProfileQualifiedDesiredSummary", "HasProfileQualifiedDesiredSummary" });
		}
	}

	public bool HasProfileStatus => !string.IsNullOrWhiteSpace(ProfileStatus);

	public bool HasProfileQualifiedDesiredSummary => !string.IsNullOrWhiteSpace(ProfileQualifiedDesiredSummary);

	public string ProfileQualifiedDesiredSummary
	{
		get
		{
			if (_profileQualifiedDesiredSummary == null)
			{
				return null;
			}
			Dictionary<AmdPboControl, string> cache = new Dictionary<AmdPboControl, string>();
			foreach (KeyValuePair<AmdPboControl, int> control in _profileQualifiedDesiredSummary.Controls)
			{
				cache[control.Key] = control.Value.ToString();
			}
			if (_profileQualifiedDesiredSummary.CurveOptimizer.Count > 0)
			{
				cache[_profileQualifiedDesiredSummary.CurveOptimizer.ContainsKey("all") ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore] = FormatTextReadOnlyDictionary(_profileQualifiedDesiredSummary.CurveOptimizer);
			}
			List<string> list = cache.Select(delegate(KeyValuePair<AmdPboControl, string> keyValuePair23)
			{
				CSummitCPUModeManager cSummitCPUModeManager = _runtimeSupport.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode163) => cSummitCPUMode163.GetAmdPboControl() == keyValuePair23.Key);
				string text = $"{keyValuePair23.Key} = {keyValuePair23.Value}: ";
				object obj;
				if (cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag6())
				{
					obj = "AmdPboDesiredSetterReady";
				}
				else
				{
					if (cSummitCPUModeManager != null)
					{
						obj = cSummitCPUModeManager.GetText2();
						if (obj != null)
						{
							goto IL_0079;
						}
					}
					obj = "AmdPboProductBlockRuntimeUnqualified";
				}
				goto IL_0079;
				IL_0079:
				return text + LocalizationService.GetString((string)obj);
			}).ToList();
			foreach (CSummitCPUModeManager item in _runtimeSupport.Where((CSummitCPUModeManager cSummitCPUMode24) => !cSummitCPUMode24.GetFlag6() && !cache.ContainsKey(cSummitCPUMode24.GetAmdPboControl())))
			{
				list.Add($"{item.GetAmdPboControl()}: " + LocalizationService.GetString(item.GetText2() ?? "AmdPboProductBlockRuntimeUnqualified"));
			}
			list.Add(LocalizationService.GetString("AmdPboDesiredValuesNeedValidation"));
			return string.Join(Environment.NewLine, list);
		}
	}

	public bool CanApplyLoadedProfileTemporarily
	{
		get
		{
			if (!IsRefreshing && !IsAutoRunning && !_canApplyAtStartup && _profileQualifiedDesiredSummary != null)
			{
				return AmdStartupGuardHelper2.FormatTextVersionModel17(_profileQualifiedDesiredSummary, GetReasonModel16(), _canUseAcceleratedStart, _runtimeSupport) == null;
			}
			return false;
		}
	}

	public bool CanApplyAtStartup
	{
		get
		{
			if (!_canApplyAtStartup && !IsRefreshing && !IsAutoRunning)
			{
				VersionModel10 isStartupRegistered = _isStartupRegistered;
				if (isStartupRegistered == null || !isStartupRegistered.Registered)
				{
					return AmdStartupGuardHelper2.IsValidReasonModel12(GetReasonModel12(), _profileQualifiedDesiredSummary != null);
				}
			}
			return false;
		}
	}

	public bool IsStartupRegistered => _isStartupRegistered?.Registered ?? false;

	public bool CanToggleStartupApply
	{
		get
		{
			if (!IsRefreshing && !IsAutoRunning)
			{
				if (!IsStartupRegistered)
				{
					return CanApplyAtStartup;
				}
				return true;
			}
			return false;
		}
	}

	public bool CanEmergencyDisableStartup => AmdStartupGuardHelper2.Validate(IsStartupRegistered, _isStartupRegistered?.CircuitOpen ?? false, _isStartupRegistered?.EmergencyDisabled ?? false);

	public bool CanResetStartupLock => AmdStartupGuardHelper2.ValidateBoolean(_isStartupRegistered?.EmergencyDisabled ?? false, _isStartupRegistered?.CircuitOpen ?? false, _isStartupRegistered?.ConsecutiveFailures ?? 0);

	public string StartupActionText
	{
		get
		{
			if (!IsStartupRegistered)
			{
				return LocalizationService.GetString("AmdPboProductApplyStartup");
			}
			return LocalizationService.GetString("AmdPboProductStartupDisableAction");
		}
	}

	public string StartupStatus
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_startupStatus))
			{
				return _startupStatus;
			}
			VersionModel10 isStartupRegistered = _isStartupRegistered;
			if (isStartupRegistered != null && isStartupRegistered.EmergencyDisabled)
			{
				return LocalizationService.GetString("AmdPboProductStartupEmergencyDisabled");
			}
			VersionModel10 isStartupRegistered2 = _isStartupRegistered;
			if (isStartupRegistered2 != null && isStartupRegistered2.CircuitOpen)
			{
				return LocalizationService.GetString("AmdPboProductStartupCircuitOpen");
			}
			VersionModel10 isStartupRegistered3 = _isStartupRegistered;
			if (isStartupRegistered3 != null && isStartupRegistered3.Registered)
			{
				return LocalizationService.GetString("AmdPboProductStartupRegistered");
			}
			if (CanApplyAtStartup)
			{
				return LocalizationService.GetString("AmdPboDesiredStartupReady");
			}
			return LocalizationService.GetString(AmdStartupGuardHelper2.FormatTextReasonModel12(_startupEligibilityText));
		}
	}

	public string StartupEligibilityText
	{
		get
		{
			string @string = LocalizationService.GetString("AmdPboProductStartupEligibility");
			ReasonModel12 startupEligibilityText = _startupEligibilityText;
			string text;
			if (startupEligibilityText != null)
			{
				text = startupEligibilityText.State.ToString();
				if (text != null)
				{
					goto IL_003e;
				}
			}
			text = DisabledMode.Disabled.ToString();
			goto IL_003e;
			IL_003e:
			return string.Format(@string, text);
		}
	}

	public bool CanSaveToBios
	{
		get
		{
			if (!_canApplyAtStartup && !IsAutoRunning && !IsRefreshing && GetStateModel13().State == (State9)1)
			{
				ScalarModel2 scalarModel = _scalarModel2;
				if (scalarModel != null && scalarModel.GetToolNameModel().IntegrityVerified)
				{
					return _scalarModel2.GetToolNameModel().LicenseStatus == NotVerifiedMode.Verified;
				}
			}
			return false;
		}
	}

	public string BiosStatus
	{
		get
		{
			string text = _biosStatus;
			object obj;
			if (text == null)
			{
				ReasonModel25 reasonModel = _reasonModel25;
				if (reasonModel != null)
				{
					obj = reasonModel.Reason;
					if (obj != null)
					{
						goto IL_0026;
					}
				}
				obj = "AmdPboProductBiosMappingUnknown";
				goto IL_0026;
			}
			goto IL_002b;
			IL_0026:
			text = LocalizationService.GetString((string)obj);
			goto IL_002b;
			IL_002b:
			return text;
		}
	}

	public string BiosReadbackStatus => _biosReadbackStatus ?? LocalizationService.GetString("AmdPboProductBiosReadbackPending");

	public bool CanPrepareBiosPreview
	{
		get
		{
			if (_profileQualifiedDesiredSummary != null && !_canApplyAtStartup && !IsAutoRunning)
			{
				return !IsRefreshing;
			}
			return false;
		}
	}

	public string CoApplyStatusText
	{
		get
		{
			CSummitCPUModeManager cSummitCPUModeManager = CreateCSummitCPUModeManager();
			object obj;
			if (cSummitCPUModeManager != null && cSummitCPUModeManager.GetFlag6())
			{
				obj = "AmdPboDesiredSetterReady";
			}
			else
			{
				if (cSummitCPUModeManager != null)
				{
					obj = cSummitCPUModeManager.GetText2();
					if (obj != null)
					{
						goto IL_0030;
					}
				}
				obj = "AmdPboProductCoRuntimeUnqualified";
			}
			goto IL_0030;
			IL_0030:
			string value = (string)obj;
			return string.Format(LocalizationService.GetString("AmdPboProductCoApplyStatus"), LocalizationService.GetString(value));
		}
	}

	public string RecoveryStatus
	{
		get
		{
			return _recoveryStatus;
		}
		private set
		{
			SetProperty(ref _recoveryStatus, value, "RecoveryStatus", null, new string[3] { "HasRecoveredSession", "CanResume", "ResumeToolTip" });
		}
	}

	public bool HasRecoveredSession => !string.IsNullOrWhiteSpace(RecoveryStatus);

	public bool CanResume
	{
		get
		{
			CanResumeModel canResumeModel = GetCanResumeModel();
			if (!IsAutoRunning && canResumeModel.CanResume)
			{
				return AmdStartupGuardHelper2.FormatTextCanResumeModel(canResumeModel, Validate2()) == null;
			}
			return false;
		}
	}

	public string ResumeToolTip => LocalizationService.GetString(AmdStartupGuardHelper2.FormatTextCanResumeModel(GetCanResumeModel(), Validate2()) ?? "AmdPboProductResume");

	public string AutoElapsedText => string.Format(LocalizationService.GetString("AmdCoAutoElapsed"), (int)_autoElapsedText.Elapsed.TotalSeconds);

	public string AutoClockText
	{
		get
		{
			if (_autoClockText <= TimeSpan.Zero)
			{
				return AutoElapsedText;
			}
			TimeSpan timeSpan = _autoClockText - _autoElapsedText.Elapsed;
			string text = ((timeSpan > TimeSpan.Zero) ? string.Format(LocalizationService.GetString("AmdCoAutoRemainingApprox"), FormatTextTimeSpan(timeSpan)) : LocalizationService.GetString("AmdCoAutoEstimateExceeded"));
			return AutoElapsedText + "  ·  " + text;
		}
	}

	public bool HasPendingCoEdits => _hasPendingCoEdits;

	public ObservableCollection<PathModel10> SavedSettings { get; } = new ObservableCollection<PathModel10>();


	public bool IsPersisting => _isPersisting;

	public bool CanPersistSettings
	{
		get
		{
			if (!_isPersisting && !IsRefreshing && !IsAutoRunning && !_canUseProfileFiles)
			{
				return !GetFunc2()();
			}
			return false;
		}
	}

	public bool CanRestoreSettings
	{
		get
		{
			if (CanPersistSettings)
			{
				if (!IsStartupRegistered)
				{
					return File.Exists(GetText14());
				}
				return true;
			}
			return false;
		}
	}

	public string PersistenceStatus
	{
		get
		{
			return _persistenceStatus;
		}
		private set
		{
			SetProperty(ref _persistenceStatus, value, "PersistenceStatus", null, Array.Empty<string>());
		}
	}

	public string PersistenceStartupAction => LocalizationService.GetString((!IsStartupRegistered) ? "AmdPboPersistWindows" : ((_persistenceStartupAction || _persistenceStartupStatus) ? "AmdPboPersistUpdateWindows" : "AmdPboPersistDisableWindows"));

	public string PersistenceStartupStatus => LocalizationService.GetString((!IsStartupRegistered) ? "AmdPboPersistWindowsOff" : (_persistenceStartupStatus ? "AmdPboPersistWindowsUpgrade" : (_persistenceStartupAction ? "AmdPboPersistWindowsDirty" : "AmdPboPersistWindowsOn")));

	internal AmdCpuTopologySnapshot(Func<IReadOnlyList<ControlModel>, CancellationToken, Task<GuidManager>> selector = null, Func<CoreModel2, CancellationToken, Task<ClassificationModel>> selector2 = null, IAmdStartup amdStartup = null, StartupProfileService startupProfileService = null, IAmdFirmwareSave amdFirmwareSave = null, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel = null, Func<AmdAutoCoService> selector3 = null, Func<VerifiedComputationFailuModel> selector4 = null, Func<string> selector5 = null, Func<BootIdentityModel2> selector6 = null, AmdCoSessionService amdCoSessionService = null, Func<int, CancellationToken, Task<string>> selector7 = null, Func<string> selector8 = null, string text13 = null, Func<CpuNameModel, NormalizedCoreIndexModelManager, IReadOnlyDictionary<string, int>, CancellationToken, Task<GuidManager>> selector9 = null)
	{
		_factory = selector3;
		if (amdCoSessionService != null)
		{
			_hasCoSession = amdCoSessionService;
		}
		_factory4 = selector7;
		_factory5 = selector8 ?? ((Func<string>)(() => AmdCoSessionService2.GetText2()));
		_factory2 = selector4 ?? ((Func<VerifiedComputationFailuModel>)(() => new SessionService().GetVerifiedComputationFailuModel()));
		_factory3 = selector5 ?? new Func<string>(AmdCpuStabilityHelper.QueryWmi);
		_factory7 = selector6;
		_catalogIdModel = catalogIdModel ?? SCEWIN_64Helper.GetCatalogIdModel();
		_amdFirmwareSave = amdFirmwareSave ?? new BoosterX.Modules.AppFeatures.Modules.Bios.AmdFirmwareSaveService();
		_autoCoBackendReady = selector;
		_factory6 = selector2;
		_amdStartup = amdStartup;
		_startupProfileService = startupProfileService;
		_isEnabled = selector == null && selector2 == null;
		_factory8 = selector9 ?? (_isEnabled ? new Func<CpuNameModel, NormalizedCoreIndexModelManager, IReadOnlyDictionary<string, int>, CancellationToken, Task<GuidManager>>(AmdCoSessionService.ResolveGuidManagerAsyncCpuNameModel) : null);
		_name = text13 ?? (_isEnabled ? AmdProfileService.GetText() : null);
	}

	private bool Validate2()
	{
		if (AutoCoBackendReady)
		{
			return _factory7 != null;
		}
		return false;
	}

	internal CoresModel GetCoresModel()
	{
		return _coresModel;
	}

	internal VerifiedComputationFailuModel GetVerifiedComputationFailuModel()
	{
		return _verifiedComputationFailuModel;
	}

	internal IReadOnlyDictionary<string, int> GetReadOnlyDictionary()
	{
		return _isCurrentCoKnown;
	}

	internal string GetText()
	{
		return _text5;
	}

	private void SetText(string value)
	{
		_text5 = value;
	}

	private MinimumModel2 GetMinimumModel2()
	{
		return AmdPboProductBlockBusyHelper.ResolveControlModel2CpuNameModel(_canUseAcceleratedStart, AmdPboControl.CurveOptimizerPerCore, null, null, flag4: false, null).Range;
	}

	internal VersionModel17 GetVersionModel17()
	{
		if (!CanUsePreviousValidatedStart)
		{
			return null;
		}
		return AmdProfileService.ResolveVersionModel17(_canSaveAutoCoResult);
	}

	internal string GetText2()
	{
		if (_canSaveAutoCoResult != null)
		{
			if (!CanUsePreviousValidatedStart)
			{
				return "NeedsRevalidation";
			}
			return "VectorValidated";
		}
		return "None";
	}

	internal AlgorithmVersionModel GetAlgorithmVersionModel()
	{
		return _algorithmVersionModel;
	}

	private void SetAlgorithmVersionModel(AlgorithmVersionModel algorithmVersionModel)
	{
		_algorithmVersionModel = algorithmVersionModel;
	}

	internal AlgorithmVersionModel GetAlgorithmVersionModel2()
	{
		AlgorithmVersionModel algorithmVersionModel = (IsCustomAutoMode ? CustomAutoSettings.GetAlgorithmVersionModel() : AlgorithmVersionModelHelper.ResolveAlgorithmVersionModel((AmdAutoCoPreset)SelectedAutoMode));
		if (_canUseAcceleratedStart != null)
		{
			if (SelectedAutoStartStrategy == 2 && !CanUsePreviousValidatedStart)
			{
				throw new ArgumentException("AmdAutoConfigStartStrategy");
			}
			algorithmVersionModel = algorithmVersionModel.ResolveAlgorithmVersionModel(GetMinimumModel2(), (AmdAutoCoStartStrategy)SelectedAutoStartStrategy, CanUseAcceleratedStart, (SelectedAutoStartStrategy == 2) ? _canSaveAutoCoResult.CurveOptimizer : null);
		}
		algorithmVersionModel.RunAction();
		return algorithmVersionModel;
	}

	private string GetText3()
	{
		try
		{
			GetAlgorithmVersionModel2().ResolveTimeSpan(Cores.Count, __value);
			return null;
		}
		catch (FormatException)
		{
			return "AmdAutoConfigNumber";
		}
		catch (OverflowException)
		{
			return "AmdAutoConfigNumber";
		}
		catch (ArgumentException ex3)
		{
			return ex3.Message.StartsWith("AmdAutoConfig", StringComparison.Ordinal) ? ex3.Message : "AmdAutoConfigVersion";
		}
	}

	internal void RunActionString(string value, Action<string> callback)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			try
			{
				JObject jObject = JObject.CreateString(value);
				if (((int?)jObject["Version"]).GetValueOrDefault() != 1)
				{
					throw new ArgumentException("Unsupported preferences version");
				}
				int num = (int)jObject["Mode"];
				if (num < 0 || num > 3)
				{
					throw new ArgumentException("Unsupported mode");
				}
				AlgorithmVersionModel algorithmVersionModel = jObject["Custom"].Compute3<AlgorithmVersionModel>();
				algorithmVersionModel.RunAction();
				_customAutoSettings = new IncludeMixedModel(RunAction2, algorithmVersionModel, GetMinimumModel23);
				_selectedAutoMode = num;
				_selectedAutoStartStrategy = ((int?)jObject["StartStrategy"]).GetValueOrDefault();
				if (_selectedAutoStartStrategy < 0 || _selectedAutoStartStrategy > 2)
				{
					throw new ArgumentException("Unsupported start strategy");
				}
				if (_selectedAutoStartStrategy == 1)
				{
					_selectedAutoStartStrategy = 0;
				}
			}
			catch (Exception ex) when (((ex is BoosterXException3 || ex is ArgumentException || ex is InvalidOperationException || ex is NullReferenceException || ex is FormatException || ex is OverflowException) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[AmdAutoCoPreferences] Invalid preferences; using Recommended", ex);
				_selectedAutoMode = 1;
				_selectedAutoStartStrategy = 0;
				_customAutoSettings = new IncludeMixedModel(RunAction2, null, GetMinimumModel24);
			}
		}
		_callback = callback;
		RunActionString(new string[5] { "SelectedAutoMode", "SelectedAutoStartStrategy", "CustomAutoSettings", "IsCustomAutoMode", "AutoModeDescription" });
		RunAction2();
	}

	internal string SerializeJson()
	{
		AlgorithmVersionModel algorithmVersionModel = CustomAutoSettings.GetAlgorithmVersionModel();
		algorithmVersionModel.RunAction();
		return JsonConvert.SerializeObject2(new
		{
			Version = 1,
			Mode = SelectedAutoMode,
			StartStrategy = SelectedAutoStartStrategy,
			Custom = algorithmVersionModel
		});
	}

	private void RunAction2()
	{
		RunAction18();
		RunActionString(new string[5] { "EstimatedDuration", "AutoConfigurationError", "CanStartAutoOptimize", "AutoOptimizeToolTip", "AutoCoAvailabilityText" });
		if (_callback == null)
		{
			return;
		}
		try
		{
			_callback(SerializeJson());
		}
		catch (Exception ex) when (((ex is ArgumentException || ex is FormatException || ex is OverflowException) ? 1 : 0) != 0)
		{
			AppLogger.Info("[AmdAutoCoPreferences] Incomplete editor values remain session-only");
		}
	}

	internal void RunAction3()
	{
		_customAutoSettings = new IncludeMixedModel(RunAction2, null, GetMinimumModel25);
		OnPropertyChanged("CustomAutoSettings");
		RunAction2();
	}

	internal Func<DateTime> GetFunc()
	{
		return _func;
	}

	internal void SetFunc(Func<DateTime> selector)
	{
		_func = selector;
	}

	private string GetText4()
	{
		return _factory3() + "|" + GetText5() + "|" + BoosterX.Core.CpuNameModelHelper.FormatText(_canUseAcceleratedStart) + "|" + BootIdentityModel2.FormatText(_isCurrentCoKnown);
	}

	private bool Validate3()
	{
		if (_isEnabled6 && (!_isEnabled || _amdCoSessionService == _hasCoSession) && _text8 == GetText4() && GetFunc()() >= _timestamp)
		{
			return GetFunc()() - _timestamp < _duration;
		}
		return false;
	}

	internal void RunAction4()
	{
		if (CanArchiveCoRecovery)
		{
			try
			{
				AmdAutoCoHelper.IsValidSessionService(new SessionService(), _factory3, flag2: false);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AmdAutoCo] Recovery archive failed; admission remains closed", exception);
			}
			RunAction16();
			RunAction6();
			RunActionString(new string[1] { "CanArchiveCoRecovery" });
		}
	}

	private bool Validate4()
	{
		if (_isEnabled && !IsAutoRunning && !HasCoSession)
		{
			SessionIdModel sessionIdModel = _hasCoSession.GetSessionIdModel();
			if (sessionIdModel == null || !sessionIdModel.RebootRequired)
			{
				SessionIdModel sessionIdModel2 = _hasCoSession.GetSessionIdModel();
				if (sessionIdModel2 == null || !sessionIdModel2.PendingTransactionId.HasValue)
				{
					if (!AmdAutoCoHelper.IsValidSessionService(new SessionService(), _factory3, flag2: true))
					{
						return false;
					}
					RunAction16();
					AppLogger.Info("[AmdAutoCo] recovery=ReadyForNewRun; previous_evidence_preserved=true; parameter_writes=0");
					return true;
				}
			}
		}
		return false;
	}

	private string FormatText(string value)
	{
		if (_amdCoSessionService != _hasCoSession)
		{
			return "AmdCoPrepareFirst";
		}
		SessionIdModel sessionIdModel = _hasCoSession.GetSessionIdModel();
		if (sessionIdModel != null && sessionIdModel.RebootRequired)
		{
			return "AmdCoRebootBeforeNextCheck";
		}
		SessionIdModel sessionIdModel2 = _hasCoSession.GetSessionIdModel();
		if (sessionIdModel2 != null && sessionIdModel2.PendingTransactionId.HasValue)
		{
			return "AmdCoSessionRecoveryRequired";
		}
		if (!(value == "AutoCO"))
		{
			return _text11;
		}
		return _text10;
	}

	internal async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		AmdCoSessionService amdCoSessionService = _hasCoSession;
		(string, string) tuple = await Task.Run(() => (amdCoSessionService.FormatText("AutoCO"), amdCoSessionService.FormatText("Manual")), cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		if (amdCoSessionService != _hasCoSession)
		{
			throw new InvalidOperationException("AmdCoAutoPreparationChanged");
		}
		_text10 = tuple.Item1;
		_text11 = tuple.Item2;
		_amdCoSessionService = amdCoSessionService;
	}

	private string FormatTextString(string value, bool flag)
	{
		string text = GetText6();
		if (text == null)
		{
			if (!HasCoSession)
			{
				if (_isEnabled6)
				{
					return FormatText2(flag ? FormatText(value) : _hasCoSession.FormatText(value));
				}
				return LocalizationService.GetString("AmdCoPrepareFirst");
			}
			text = LocalizationService.GetString("AmdCoSessionAlreadyOpen");
		}
		return text;
	}

	private static string FormatText2(string value)
	{
		if (value != null)
		{
			return LocalizationService.GetString(value);
		}
		return null;
	}

	internal async Task<bool> Open(bool enabled, bool flag, Func<string, bool> selector, CancellationToken cancellationToken, AlgorithmVersionModel algorithmVersionModel, VerifiedComputationFailuModel input5)
	{
		if (enabled)
		{
			if (algorithmVersionModel == null)
			{
				algorithmVersionModel = GetAlgorithmVersionModel2();
			}
			algorithmVersionModel.RunAction();
		}
		string text = FormatTextString(enabled ? "AutoCO" : "Manual", flag: false);
		if ((input5?.ResumeRequired ?? false) && text == LocalizationService.GetString("AmdPboProductStartupAutoCoResumeRequired"))
		{
			text = null;
		}
		if (text == null)
		{
			cancellationToken.ThrowIfCancellationRequested();
			PolicyIdModel policyIdModel = new PolicyIdModel
			{
				PolicyId = "Co.Session.ReviewedSameBoot",
				Activation = (ActivationKind)1,
				ReviewedEvidenceId = (enabled ? AmdCoSessionService2.FormatTextCpuNameModel(_canUseAcceleratedStart, __value) : _factory5()),
				Purpose = (enabled ? "AutoCO" : "Manual"),
				MaximumCommandCount = (enabled ? __value.GetReadOnlyList().Count : 8),
				MaximumAttemptsPerCore = (enabled ? 128 : 8),
				MaximumSessionAttempts = ((!enabled) ? 16 : (flag ? 8 : algorithmVersionModel.Count13)),
				MaximumDuration = ((!enabled) ? TimeSpan.FromMinutes(15.0) : (flag ? TimeSpan.FromMinutes(10.0) : algorithmVersionModel.ResolveTimeSpan(__value.GetReadOnlyList().Count, __value))),
				MinimumMargin = (int)(enabled ? algorithmVersionModel.MinimumCo : GetMinimumModel2().Minimum),
				MaximumMargin = (int)(enabled ? algorithmVersionModel.MaximumCo : GetMinimumModel2().Maximum),
				AllowedCores = ((!flag) ? __value.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore83) => normalizedCore83.NormalizedCoreIndex).ToArray() : new int[1] { QualificationCore.CoreIndex })
			};
			IsAutoRunning = true;
			try
			{
				using AutoCoTelemetryService autoCoTelemetryService = ((_factory4 != null) ? null : AutocoResultHelper.ResolveAutoCoTelemetryServiceCpuNameModel(_canUseAcceleratedStart, __value, null));
				foreach (int allowedCore in policyIdModel.AllowedCores)
				{
					string text2 = ((_factory4 != null) ? (await _factory4(allowedCore, cancellationToken)) : (await autoCoTelemetryService.FormatTextAsync(AutocoResultHelper.ResolveCoreModel2NormalizedCoreIndexModelManager(__value, allowedCore), _factory3(), cancellationToken)));
					text = text2;
					if (text != null)
					{
						_coSessionResult = text;
						return false;
					}
				}
				text = ((!enabled) ? _hasCoSession.FormatTextPolicyIdModel(policyIdModel, (CpuIdentityModel cpuIdentityMod70) => selector?.Invoke(string.Format(LocalizationService.GetString("AmdCoSessionConsent"), policyIdModel.Purpose, string.Join(",", policyIdModel.AllowedCores), policyIdModel.MinimumMargin, policyIdModel.MaximumMargin, policyIdModel.MaximumSessionAttempts, policyIdModel.MaximumDuration.TotalMinutes, BootIdentityModel2.FormatText(BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityMod70)))) ?? false) : ((input5 == null) ? _hasCoSession.FormatText2(policyIdModel) : _hasCoSession.FormatText3(policyIdModel, input5)));
				_isEnabled7 = flag;
				_count = QualificationCore.CoreIndex;
				_isEnabled8 = false;
				_coSessionResult = text ?? LocalizationService.GetString("AmdCoSessionOpened");
				if (text == null && _isEnabled6)
				{
					_text8 = GetText4();
					_timestamp = GetFunc()();
				}
				return text == null;
			}
			catch (Exception ex)
			{
				AppLogger.WarnString("[AmdCoSession] Open failed", ex);
				_coSessionResult = ex.Message;
				return false;
			}
			finally
			{
				IsAutoRunning = false;
				RunAction6();
			}
		}
		_coSessionResult = text;
		RunAction6();
		return false;
	}

	internal async Task AddEntryAsync(bool enabled, CancellationToken cancellationToken)
	{
		if (!CanApplyManualCoVector)
		{
			return;
		}
		NormalizedCoreIndexModel[] array = (enabled ? __value.GetReadOnlyList().ToArray() : __value.GetReadOnlyList().Where(IsValidNormalizedCoreIndexModel).ToArray());
		List<ControlModel> list = new List<ControlModel>(array.Length);
		NormalizedCoreIndexModel[] array2 = array;
		int num = 0;
		string text;
		while (true)
		{
			if (num < array2.Length)
			{
				NormalizedCoreIndexModel normalizedCoreIndexModel = array2[num];
				int count = ((!enabled) ? QualificationMargin : ((SelectedCoMode == 0) ? AllCoreValue.GetValueOrDefault(int.MaxValue) : Cores.Single((IsAutoTestingModel isAutoTestingM4) => isAutoTestingM4.CoreIndex == normalizedCoreIndexModel.NormalizedCoreIndex).EditorValue.GetValueOrDefault(int.MaxValue)));
				if (!AmdTopologyHelper.TryGetValue(normalizedCoreIndexModel, count, out var controlModel3, out text))
				{
					break;
				}
				list.Add(ResolveControlModel(controlModel3, "ManualSession"));
				num++;
				continue;
			}
			ControlModel[] array3 = list.ToArray();
			IsAutoRunning = true;
			_isEnabled8 = false;
			SetAutoResultText(enabled: true);
			try
			{
				GuidManager guidManager = await _hasCoSession.ResolveGuidManagerAsync(array3, cancellationToken, flag2: false);
				string text2 = "NotRun";
				if (guidManager.Validate() && !guidManager.GetFlag2())
				{
					using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCoSession", _hasCoSession.GetText());
					if (disposable == null)
					{
						throw new InvalidOperationException("AnotherAmdOperationIsRunning");
					}
					Func<CoreModel2, CancellationToken, Task<ClassificationModel>> func = ((_isEnabled || _factory6 == null) ? AutocoResultHelper.CreateCoreModel2(_hasCoSession, _canUseAcceleratedStart, __value, null) : _factory6);
					NormalizedCoreIndexModel[] array4 = array;
					foreach (NormalizedCoreIndexModel normalizedCoreIndexModel2 in array4)
					{
						CoreModel2 coreModel = new CoreModel2();
						coreModel.SetGuid(_hasCoSession.GetSessionIdModel().SessionId.Value);
						coreModel.Core = normalizedCoreIndexModel2;
						coreModel.SetNumber2(array3.Single((ControlModel controlModel2) => controlModel2.NormalizedCoreIndex == normalizedCoreIndexModel2.NormalizedCoreIndex).Margin);
						coreModel.SetAmdAutoCoOption((AmdAutoCoOption)0);
						ClassificationModel classificationModel = await func(coreModel, cancellationToken);
						text2 = $"{classificationModel.Status}: {classificationModel.Reason}";
						if (classificationModel.Classification == BoosterX.Core.PassedMode.Passed)
						{
							_isEnabled8 = normalizedCoreIndexModel2 == array.Last();
							continue;
						}
						_hasCoSession.RunAction(text2);
						break;
					}
				}
				SelectedCoMode = 1;
				foreach (IsAutoTestingModel core in Cores)
				{
					core.EditorValue = (_hasCoSession.GetBootIdentityModel2().Values.TryGetValue($"{core.CcdIndex}:{core.CoreWithinCcd}", out var value) ? new int?(value) : null);
					core.ValidationState = LocalizationService.GetString("AmdPboProductNeedsValidation");
				}
				_coSessionResult = string.Format(LocalizationService.GetString("AmdCoSessionStepResult"), string.Join("; ", guidManager.GetReadOnlyList().Select((BoosterX.Core.StatusModel2 statusModel284) => $"{statusModel284.GetControlModel().NormalizedCoreIndex}: {statusModel284.Status}/{statusModel284.GetText()}")), text2, BootIdentityModel2.FormatText(_hasCoSession.GetBootIdentityModel2().Values), _hasCoSession.GetSessionIdModel().ParameterWrites, _hasCoSession.GetSessionIdModel().RebootRequired);
				return;
			}
			catch (Exception ex)
			{
				AppLogger.WarnString("[AmdCoSession] Manual step stopped", ex);
				_coSessionResult = ex.Message;
				_hasCoSession.RunAction(ex.GetType().Name);
				return;
			}
			finally
			{
				IsAutoRunning = false;
				RunAction6();
			}
		}
		_coSessionResult = LocalizationService.GetString(text);
	}

	internal void RunAction5(string value)
	{
		if (!HasCoSession || IsAutoRunning)
		{
			return;
		}
		SessionIdModel sessionIdModel = _hasCoSession.GetSessionIdModel();
		try
		{
			_hasCoSession.RunActionString(value);
			if (_isEnabled && _isEnabled8 && !sessionIdModel.RebootRequired && !sessionIdModel.PendingTransactionId.HasValue)
			{
				AmdCoSessionService2.SetManualSessionVerified(AmdCoSessionService2.GetText2(), sessionIdModel.VerifiedChanges);
			}
			_coSessionResult = string.Format(LocalizationService.GetString("AmdCoSessionClosed"), sessionIdModel.ParameterWrites, sessionIdModel.RebootRequired, BootIdentityModel2.FormatText(sessionIdModel.VerifiedValues));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCoSession] Close/evidence persistence failed; inspect recovery before next session", exception);
			_coSessionResult = LocalizationService.GetString("AmdCoSessionJournalUnavailable");
		}
		finally
		{
			RunAction6();
		}
	}

	internal Func<bool> GetFunc2()
	{
		return _func2;
	}

	internal void SetFuncBoolean(Func<bool> selector)
	{
		_func2 = selector;
	}

	internal Func<DateTimeManager4> GetFunc3()
	{
		return _func3;
	}

	internal void SetFuncDateTimeManager4(Func<DateTimeManager4> selector)
	{
		_func3 = selector;
	}

	internal Func<bool> GetFunc4()
	{
		return _func4;
	}

	internal void SetFunc2(Func<bool> selector)
	{
		_func4 = selector;
	}

	internal CpuNameModel GetCpuNameModel()
	{
		return _canUseAcceleratedStart;
	}

	internal string GetText5()
	{
		string text;
		object obj;
		if (_canUseAcceleratedStart != null)
		{
			text = $"{BoosterX.Core.CpuNameModelHelper2.FormatText(_canUseAcceleratedStart)}:{_canUseAcceleratedStart.GetUInt32Manager().GetNullable6()}:";
			NormalizedCoreIndexModelManager _value = __value;
			if (_value != null)
			{
				obj = _value.GetReadOnlyList();
				if (obj != null)
				{
					goto IL_0054;
				}
			}
			obj = Array.Empty<NormalizedCoreIndexModel>();
			goto IL_0054;
		}
		return null;
		IL_0054:
		return text + string.Join(";", ((IEnumerable<NormalizedCoreIndexModel>)obj).Select((NormalizedCoreIndexModel normalizedCore85) => string.Format("{0}/{1}/{2}", normalizedCore85.NormalizedCoreIndex, normalizedCore85.SmuCoreSelector, string.Join(",", normalizedCore85.LogicalProcessors.Select((GroupModel groupModel86) => groupModel86.Label)))));
	}

	private static ControlModel ResolveControlModel(ControlModel controlModel, string text)
	{
		return new ControlModel
		{
			Control = controlModel.Control,
			Family = controlModel.Family,
			NormalizedCoreIndex = controlModel.NormalizedCoreIndex,
			CcdIndex = controlModel.CcdIndex,
			CoreWithinCcd = controlModel.CoreWithinCcd,
			SmuCoreSelector = controlModel.SmuCoreSelector,
			Margin = controlModel.Margin,
			SessionId = controlModel.SessionId,
			Source = text
		};
	}

	private string GetText6()
	{
		string text = AmdOperationHelper.GetText();
		if (text == null)
		{
			if (!_canUseProfileFiles && !IsAutoRunning && !IsRefreshing && !GetFunc2()())
			{
				return null;
			}
			return LocalizationService.GetString("AmdActionBusyLocal");
		}
		return string.Format(LocalizationService.GetString("AmdActionBusy"), LocalizationService.GetString(text));
	}

	private string GetText7()
	{
		if (!AmdPboHardwareQualificationService.Validate())
		{
			return LocalizationService.GetString("AmdActionDeveloperOnly");
		}
		if (GetText6() != null)
		{
			return GetText6();
		}
		if (HasCoSession)
		{
			return LocalizationService.GetString("AmdCoSessionAlreadyOpen");
		}
		if (GetFunc4()())
		{
			return LocalizationService.GetString("AmdCoRebootBeforeNextCheck");
		}
		if (!_isEnabled6)
		{
			return LocalizationService.GetString("AmdCoPrepareFirst");
		}
		DateTimeManager4 dateTimeManager = GetFunc3()();
		if (dateTimeManager != null && dateTimeManager.Validate() && dateTimeManager.GetUnavailableMode() == BoosterX.Core.UnavailableMode.Success)
		{
			double? num = dateTimeManager.ResolveDouble(DateTime.UtcNow);
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault <= TimeSpanManager._duration.TotalMilliseconds)
				{
					if (QualificationCore == null)
					{
						return LocalizationService.GetString("AmdCoSelectCore");
					}
					CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
					NormalizedCoreIndexModelManager _value = __value;
					int coreIndex = QualificationCore.CoreIndex;
					CoreController41 coreController = new CoreController41();
					coreController.SetNumber(QualificationMargin);
					CoreModel coreModel = CapabilityUnavailableHelper.ResolveCoreModel(canUseAcceleratedStart, _value, coreIndex, coreController);
					if (!coreModel.Validate())
					{
						return string.Format(LocalizationService.GetString("AmdCoPlanBlocked"), coreModel.GetText());
					}
					return null;
				}
			}
		}
		return LocalizationService.GetString("AmdCoWaitForSensors");
	}

	internal async Task ApplyCpuNameModel2Async(Func<CpuNameModel2, bool> selector, CancellationToken cancellationToken)
	{
		if (!CanRunAllCoreQualification || selector == null)
		{
			return;
		}
		IsRefreshing = true;
		try
		{
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel reasonModel = await Task.Run(() => new AmdCoAllCoreQualificationService().ResolveReasonModelAsync(_canUseAcceleratedStart, __value, flag2: true, selector, cancellationToken, null), cancellationToken);
			AmdCpuTopologySnapshot amdCpuTopologySnapshot = this;
			string @string = LocalizationService.GetString("AmdPboAllCoreQualificationResult");
			object[] array = new object[4];
			int? nullable = reasonModel.GetNullable3();
			object obj;
			if (nullable.HasValue)
			{
				obj = nullable.GetValueOrDefault().ToString();
				if (obj != null)
				{
					goto IL_010d;
				}
			}
			obj = "?";
			goto IL_010d;
			IL_010d:
			array[0] = obj;
			array[1] = LocalizationService.GetString(reasonModel.GetFlag9() ? "AmdPboAllCoreVectorVerified" : "AmdPboAllCoreVectorUnverified");
			array[2] = (reasonModel.GetFlag() ? 1 : 0);
			array[3] = LocalizationService.GetString(reasonModel.GetFlag3() ? "AmdPboDirectRebootRequired" : "AmdPboDirectNoWrite");
			amdCpuTopologySnapshot._allCoreQualificationResult = string.Format(@string, array);
			if (!reasonModel.GetFlag() && !string.IsNullOrWhiteSpace(reasonModel.Reason))
			{
				_allCoreQualificationResult = _allCoreQualificationResult + Environment.NewLine + LocalizationService.GetString("AmdPboAllCorePreflightBlocked");
			}
		}
		catch (OperationCanceledException)
		{
			_allCoreQualificationResult = LocalizationService.GetString("AmdPboDirectCancelled");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboQualification] All-core qualification interrupted; inspect durable recovery", exception);
			_allCoreQualificationResult = LocalizationService.GetString("AmdPboQualificationUnexpectedFailure");
		}
		finally
		{
			IsRefreshing = false;
			RunAction16();
			RunActionString(new string[2] { "AllCoreQualificationResult", "CanRunAllCoreQualification" });
			RunAction6();
		}
	}

	internal void RunAction6()
	{
		OnPropertyChanged("CanRunAllCoreQualification");
		string coAvailabilityText = CoAvailabilityText;
		if (_text9 != coAvailabilityText)
		{
			_text9 = coAvailabilityText;
			AppLogger.Info("[AmdCoPreparation] phase=Availability; reason=" + coAvailabilityText);
		}
		RunActionString(new string[8] { "CanCancelAuto", "IsCoPreparing", "CanRetryCoPreparation", "CanPrepareCo", "CanRunCoQualification", "CanRunCoDiagnostic", "CoAvailabilityText", "CoPreparationText" });
		RunActionString(new string[2] { "CanEditCurveOptimizer", "CanUseProfileFiles" });
		RunActionString(new string[11]
		{
			"HasCoSession", "CanOpenManualCoSession", "ManualCoSessionAvailability", "ExperimentalAutoAvailability", "CanArchiveCoRecovery", "CanCloseCoSession", "CanApplyManualCoVector", "CoSessionResult", "CanStartAutoOptimize", "AutoOptimizeToolTip",
			"AutoCoAvailabilityText"
		});
	}

	internal void ApplyCancellationToken(Func<CancellationToken, Task<CanRunSmokeModel>> selector, Func<CancellationToken, Task<DateTimeManager4>> selector2, CancellationToken cancellationToken, Func<CancellationToken, Task> selector3, Func<Task<bool>> selector4, Action callback)
	{
		Task<bool> task = _task3;
		if (task == null || task.IsCompleted)
		{
			if (_cancellationToken != cancellationToken)
			{
				_isEnabled6 = false;
				_task3 = null;
				_text8 = null;
			}
			_factory9 = selector;
			_factory10 = selector2;
			_cancellationToken = cancellationToken;
			_factory11 = selector3;
			_factory12 = selector4;
			_callback2 = callback;
		}
	}

	internal Task<bool> ValidateAsync(bool enabled)
	{
		Task<bool> task;
		TaskCompletionSource<bool> taskCompletionSource;
		lock (_syncRoot)
		{
			task = _task3;
			if (task != null && !task.IsCompleted)
			{
				task = _task3;
			}
			else if (_cancellationToken.IsCancellationRequested)
			{
				task = Task.FromResult(result: false);
			}
			else if (!enabled && Validate3())
			{
				task = _task3 ?? Task.FromResult(result: true);
			}
			else
			{
				if (enabled)
				{
					goto IL_00f4;
				}
				Task<bool> task2 = _task3;
				if (task2 == null || task2.Status != TaskStatus.RanToCompletion || _task3.Result || _isEnabled6 || !(_text8 == GetText4()) || !(GetFunc()() >= _timestamp) || !(GetFunc()() - _timestamp < _duration))
				{
					goto IL_00f4;
				}
				task = _task3;
			}
			goto end_IL_0009;
			IL_00f4:
			if (_factory9 != null || _isEnabled)
			{
				taskCompletionSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
				_task3 = taskCompletionSource.Task;
				_cts = CancellationTokenSource.CreateLinkedTokenSource(_cancellationToken);
				_canUseProfileFiles = true;
				RunAction7();
				_isEnabled6 = false;
				_coPreparationText = LocalizationService.GetString("AmdCoAutoPreparing");
				goto IL_0170;
			}
			task = Task.FromResult(result: true);
			end_IL_0009:;
		}
		return task;
		IL_0170:
		CleanupResourcesAsync(taskCompletionSource, _cts);
		return taskCompletionSource.Task;
	}

	private async Task CleanupResourcesAsync(TaskCompletionSource<bool> taskCompletionSource, CancellationTokenSource cancellationTokenSource)
	{
		IDisposable disposable = null;
		bool flag = false;
		RunAction6();
		AppLogger.Info("[AmdCoPreparation] phase=Start; source=AutoOptimize; hardware_writes=0; workload_started=false");
		try
		{
			CancellationToken cancellationToken = cancellationTokenSource.Token;
			cancellationToken.ThrowIfCancellationRequested();
			if (_factory9 != null && _factory10 != null)
			{
				if (!IsAutoRunning && !HasCoSession && !IsRefreshing && !GetFunc2()())
				{
					if (_factory12 != null)
					{
						flag = await _factory12();
						if (!flag)
						{
							throw new InvalidOperationException("AmdActionBusyLocal");
						}
					}
					string text = _factory3();
					if (_factory11 == null)
					{
						if (_isEnabled)
						{
							await CleanupResourcesAsyncBoolean(enabled: false, flag: false, cancellationToken);
						}
					}
					else
					{
						await _factory11(cancellationToken);
					}
					cancellationToken.ThrowIfCancellationRequested();
					if (_isEnabled)
					{
						string text2 = FormatTextCpuNameModel(_canUseAcceleratedStart, __value, IsCurrentCoKnown, GetMinimumModel2() != null);
						if (text2 != null)
						{
							AppLogger.Warn("[AmdCoPreparation] block=" + text2 + "; handshake=" + _canUseAcceleratedStart?.GetReasonModel14()?.GetText() + "; apic=" + __value?.GetText2() + "; smu_map=" + __value?.GetText3() + "; readback=" + _text6);
							throw new InvalidOperationException(text2);
						}
					}
					string text3 = GetText4();
					disposable = AmdOperationHelper.RunSynchronized("AmdActionCoPrepare", null);
					if (disposable == null)
					{
						throw new InvalidOperationException("AmdActionBusyLocal");
					}
					await CleanupResourcesAsyncCancellationToken(_factory9, _factory10, cancellationToken);
					cancellationToken.ThrowIfCancellationRequested();
					if (_isEnabled || _factory4 != null)
					{
						await ApplyCancellationTokenAsync(cancellationToken);
						string text4 = _text10;
						if (text4 != null && (!(_verifiedComputationFailuModel?.ResumeRequired ?? false) || !(text4 == "AmdPboProductStartupAutoCoResumeRequired")))
						{
							throw new InvalidOperationException(text4);
						}
					}
					if (_isEnabled)
					{
						_canUsePreviousValidatedStart = await Task.Run((Func<string>)AutoCoPreviousHelper.GetText, cancellationToken);
						_text7 = await Task.Run(() => AutoCoPreviousHelper.FormatText(__value, text, _canUsePreviousValidatedStart, cancellationToken), cancellationToken);
						if (_text7 == null)
						{
							throw new InvalidOperationException("AmdCoAutoConditionsUnavailable");
						}
					}
					if (text != _factory3() || text3 != GetText4())
					{
						throw new InvalidOperationException("AmdCoAutoPreparationChanged");
					}
					_isEnabled6 = true;
					_coPreparationText = LocalizationService.GetString("AmdCoAutoReady");
					return;
				}
				throw new InvalidOperationException("AmdActionBusyLocal");
			}
			throw new InvalidOperationException("AmdCoAutoPreparationUnavailable");
		}
		catch (OperationCanceledException)
		{
			_isEnabled6 = false;
			_coPreparationText = LocalizationService.GetString("AmdCoAutoPreparationCancelled");
		}
		catch (Exception ex2)
		{
			_isEnabled6 = false;
			AppLogger.WarnString("[AmdCoPreparation] Read-only preparation failed", ex2);
			_coPreparationText = string.Format(LocalizationService.GetString("AmdCoAutoPreparationFailed"), LocalizationService.GetString(ex2.Message));
		}
		finally
		{
			disposable?.Dispose();
			_text8 = GetText4();
			_timestamp = GetFunc()();
			_canUseProfileFiles = false;
			RunAction7();
			lock (_syncRoot)
			{
				_cts = null;
			}
			cancellationTokenSource.Dispose();
			if (flag)
			{
				_callback2?.Invoke();
			}
			RunAction6();
			RunActionString(new string[3] { "CanUseAcceleratedStart", "CanUsePreviousValidatedStart", "AutoStartStrategyDescription" });
			AppLogger.Info($"[AmdCoPreparation] phase=End; ready={_isEnabled6}; hardware_writes=0; workload_started=false");
			taskCompletionSource.TrySetResult(_isEnabled6);
		}
	}

	internal static string FormatTextCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, bool flag2, bool flag3)
	{
		object obj;
		if (cpuNameModel == null || !(cpuNameModel.GetReasonModel14()?.Validate()).GetValueOrDefault())
		{
			if (cpuNameModel != null && cpuNameModel.GetFlag())
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
				if (uInt32Manager != null && uInt32Manager.GetNullable() == false)
				{
					return "AmdCoAutoDriverUnavailable";
				}
			}
			string text = cpuNameModel?.GetReasonModel14()?.GetText();
			if (!(text == "AmdPboHandshakeSmuUnavailable"))
			{
				if (!(text == "AmdPboHandshakeCapabilityGateMissing"))
				{
					if (cpuNameModel != null)
					{
						ReasonModel14 reasonModel = cpuNameModel.GetReasonModel14();
						if (reasonModel != null)
						{
							obj = reasonModel.GetText();
							if (obj != null)
							{
								goto IL_00c1;
							}
						}
					}
					obj = "AmdCoAutoCompatibilityUnavailable";
					goto IL_00c1;
				}
				return cpuNameModel.GetReasonModel14().GetNullable2().HasValue ? "AmdCoAutoFirmwareBlocked" : "AmdCoAutoFirmwareReplyUnavailable";
			}
			return "AmdCoAutoSmuUnavailable";
		}
		if (input1 != null && input1.GetFlag() && input1.GetReadOnlyList().Count != 0)
		{
			if (AmdTopologyHelper.ResolveNoActiveCoreInCcdService(input1).GetFlag() && !input1.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore87) => !AmdCoD5ReadOnlyService.TryGetValue(normalizedCore87, out var _, out var _)))
			{
				if (!flag3)
				{
					return "AmdCoAutoRangeUnavailable";
				}
				if (!flag2)
				{
					return "AmdCoAutoCurrentValuesUnavailable";
				}
				return null;
			}
			return "AmdCoAutoPhysicalMapUnavailable";
		}
		return "AmdCoAutoApicUnavailable";
		IL_00c1:
		return (string)obj;
	}

	internal Task ApplyCancellationTokenAsyncCancellationToken(Func<CancellationToken, Task<CanRunSmokeModel>> selector, Func<CancellationToken, Task<DateTimeManager4>> selector2, CancellationToken cancellationToken)
	{
		ApplyCancellationToken(selector, selector2, cancellationToken, null, null, null);
		return ValidateAsync(enabled: true);
	}

	private async Task CleanupResourcesAsyncCancellationToken(Func<CancellationToken, Task<CanRunSmokeModel>> selector, Func<CancellationToken, Task<DateTimeManager4>> selector2, CancellationToken cancellationToken)
	{
		string text = GetText5();
		CanRunSmokeModel canRunSmokeModel = await selector(cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		string text2;
		if (!canRunSmokeModel.CanRunSmoke)
		{
			text2 = canRunSmokeModel.GetText();
			if (text2 == null)
			{
				BaselineModel baselineModel = canRunSmokeModel.GetBaselineModel();
				if (baselineModel != null)
				{
					text2 = baselineModel.GetText();
					if (text2 != null)
					{
						goto IL_00e2;
					}
				}
				text2 = canRunSmokeModel.Status.ToString();
			}
			goto IL_00e2;
		}
		if (text != GetText5())
		{
			throw new InvalidOperationException("TopologyContextChanged");
		}
		__value = canRunSmokeModel.GetNormalizedCoreIndexModelManager();
		if (_isEnabled)
		{
			_runtimeSupport = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(_canUseAcceleratedStart, __value, null);
			RunAction10();
		}
		SetQualificationCore();
		_coPreparationText = LocalizationService.GetString("AmdCoAutoPreparing");
		RunAction6();
		DateTimeManager4 dateTimeManager = await selector2(cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		if (_isEnabled)
		{
			using AutoCoTelemetryService autoCoTelemetryService = ((_factory4 != null) ? null : AutocoResultHelper.ResolveAutoCoTelemetryServiceCpuNameModel(_canUseAcceleratedStart, __value, null));
			string text3 = ((_factory4 != null) ? (await _factory4(QualificationCore.CoreIndex, cancellationToken)) : (await autoCoTelemetryService.FormatTextAsync(AutocoResultHelper.ResolveCoreModel2NormalizedCoreIndexModelManager(__value, QualificationCore.CoreIndex), _factory3(), cancellationToken)));
			string text4 = text3;
			if (text4 != null)
			{
				throw new InvalidOperationException(text4);
			}
		}
		AppLogger.Info($"[AmdCoPreparation] phase=FreshSnapshot; epoch={dateTimeManager.GetNumber()}; generation={dateTimeManager.GetNumber2()}; age_ms={dateTimeManager.ResolveDouble(DateTime.UtcNow)}; hardware_writes=0");
		return;
		IL_00e2:
		throw new InvalidOperationException(text2);
	}

	internal async Task CleanupResourcesAsyncCpuNameModel3(Func<CpuNameModel3, bool> selector, CancellationToken cancellationToken)
	{
		if (!CanRunCoQualification)
		{
			FirstWriteResult = CoAvailabilityText;
			return;
		}
		AppLogger.Info("[AmdCoFirstWrite] source=UI:CoFirstWrite_Click; phase=Launch");
		CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
		NormalizedCoreIndexModelManager _value = __value;
		int coreIndex = QualificationCore.CoreIndex;
		CoreController41 coreController = new CoreController41();
		coreController.SetNumber(QualificationMargin);
		CoreModel coreModel = CapabilityUnavailableHelper.ResolveCoreModel(canUseAcceleratedStart, _value, coreIndex, coreController);
		IsAutoRunning = true;
		try
		{
			using AutoCoTelemetryService autoCoTelemetryService = AutocoResultHelper.ResolveAutoCoTelemetryService(coreModel, null);
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel5 reasonModel = await AutocoResultHelper.ResolveAmdCoFirstWriteService(coreModel, autoCoTelemetryService, null).ResolveReasonModel5Async(coreModel, flag: true, selector, cancellationToken);
			FirstWriteResult = string.Format(LocalizationService.GetString("AmdCoDifferentialSummary"), LocalizationService.GetString(reasonModel.GetFlag2() ? "AmdCoCommandAccepted" : (reasonModel.GetFlag() ? "AmdCoCommandAttempted" : "AmdCoCommandNotSent")), FormatText3(reasonModel.Reason), LocalizationService.GetString(reasonModel.GetFlag9() ? "AmdCoAbsoluteConfirmed" : "AmdCoAbsoluteUnknown"), LocalizationService.GetString(reasonModel.GetFlag3() ? "AmdCoRebootRequired" : "AmdCoRebootNotRequired"));
			string firstWriteResult = FirstWriteResult;
			string newLine = Environment.NewLine;
			string @string = LocalizationService.GetString("AmdCoDifferentialResult");
			FirstWriteResult = firstWriteResult + newLine + string.Format(@string, reasonModel.GetNullable() switch
			{
				MatchedMode.Matched => LocalizationService.GetString("AmdCoD5Matched"), 
				MatchedMode.Mismatch => LocalizationService.GetString("AmdCoD5Mismatch"), 
				MatchedMode.Incomplete => LocalizationService.GetString("AmdCoD5Incomplete"), 
				MatchedMode.NoChangeDemonstrated => LocalizationService.GetString("AmdCoD5NoChangeDemonstrated"), 
				_ => "NotPerformed", 
			}, (reasonModel.GetCpuIdentityModel3() == null) ? "Unknown" : BootIdentityModel2.FormatText(BoosterX.Core.CpuNameModelHelper.ResolveDictionary(reasonModel.GetCpuIdentityModel3())));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] CO qualification interrupted; inspect durable marker", exception);
			FirstWriteResult = LocalizationService.GetString("AmdPboQualificationUnexpectedFailure");
		}
		finally
		{
			IsAutoRunning = false;
			RunAction6();
		}
	}

	internal async Task CleanupResourcesAsync2(CancellationToken cancellationToken)
	{
		if (!CanRunCoDiagnostic)
		{
			FirstWriteResult = CoAvailabilityText;
			return;
		}
		AppLogger.Info("[AmdCoFirstWrite] source=UI:CoTelemetryDiagnostic_Click; phase=Launch; diagnostic=true; hardware_writes=0");
		CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
		NormalizedCoreIndexModelManager _value = __value;
		int coreIndex = QualificationCore.CoreIndex;
		CoreController41 coreController = new CoreController41();
		coreController.SetNumber(QualificationMargin);
		CoreModel coreModel = CapabilityUnavailableHelper.ResolveCoreModel(canUseAcceleratedStart, _value, coreIndex, coreController);
		IsAutoRunning = true;
		string text = "unknown";
		string text2 = "NotStarted";
		try
		{
			text = AmdPboRecoveryHelper.QueryWmi();
			using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdActionCoDiagnostic", null);
			if (disposable == null)
			{
				text2 = "AnotherAmdOperationIsRunning";
				return;
			}
			if (!coreModel.Validate())
			{
				text2 = coreModel.GetText();
				return;
			}
			using AutoCoTelemetryService autoCoTelemetryService = AutocoResultHelper.ResolveAutoCoTelemetryService(coreModel, null);
			CoreModel2 coreModel2 = AutocoResultHelper.ResolveCoreModel2(coreModel);
			text2 = await autoCoTelemetryService.FormatTextAsync(coreModel2, text, cancellationToken);
			if (text2 == null)
			{
				AppLogger.Info($"[AmdCoFirstWrite] SessionId={coreModel.GetGuid()}; BootIdentity={text}; phase=VerificationStart; diagnostic=true; hardware_writes=0");
				text2 = (await autoCoTelemetryService.ResolveUnknownFirmwareOrRuntimeStateModeManagerAsync(coreModel2, cancellationToken)).GetText();
			}
		}
		catch (Exception ex)
		{
			text2 = ((ex is OperationCanceledException) ? "Cancelled" : "Failed") + ":" + ex.GetType().Name;
		}
		finally
		{
			AppLogger.Info($"[AmdCoFirstWrite] SessionId={coreModel.GetGuid()}; BootIdentity={text}; phase=Result; diagnostic=true; {text2}; hardware_writes=0; absolute_co_effect=false");
			FirstWriteResult = string.Format(LocalizationService.GetString("AmdCoDifferentialSummary"), LocalizationService.GetString("AmdCoCommandNotSent"), FormatText3(text2), LocalizationService.GetString("AmdCoAbsoluteUnknown"), LocalizationService.GetString(GetFunc4()() ? "AmdCoRebootRequired" : "AmdCoRebootNotRequired"));
			IsAutoRunning = false;
			RunAction6();
		}
	}

	private static string FormatText3(string value)
	{
		return string.Format(LocalizationService.GetString((value == null || !value.Contains("RuntimeValidation=Passed;")) ? "AmdCoValidationNotCompleted" : "AmdCoValidationPerformed"), value);
	}

	private void RunAction7()
	{
		RunActionString(new string[8] { "AutoPresentationState", "AutoSetupVisible", "AutoExecutionVisible", "AutoResumeVisible", "AutoStartVisible", "AutoCancelVisible", "AutoCustomSetupVisible", "CanCancelAuto" });
	}

	internal void SetAutoProgressText()
	{
		if (CanPauseAuto)
		{
			_canPauseAuto.RunAction();
			_isEnabled5 = true;
			AutoProgressText = LocalizationService.GetString("AmdCoAutoPausing");
			RunActionString(new string[2] { "CanPauseAuto", "CanResumePausedAuto" });
		}
	}

	internal void SetAutoProgressText2()
	{
		if (CanResumePausedAuto)
		{
			_canPauseAuto.RunAction2();
			_isEnabled5 = false;
			AutoProgressText = LocalizationService.GetString("AmdCoAutoResuming");
			RunActionString(new string[2] { "CanPauseAuto", "CanResumePausedAuto" });
		}
	}

	internal void RunAction8()
	{
		if (CanPrepareBiosPreview)
		{
			_profileQualifiedDesiredSummary = AmdProfileService.ResolveVersionModel174(_profileQualifiedDesiredSummary);
			StateModel13 stateModel = GetStateModel13();
			AppLogger.Info($"[AmdBios] phase=MappingPreview; mapping_version={_catalogIdModel.CatalogId}; board={_scalarModel2?.GetVendorModel().Product}; bios={_scalarModel2?.GetVendorModel().BiosVersion}; mapped={_scalarModel2?.CreateGuidModel3().Count((GuidModel3 guidModel389) => !string.IsNullOrEmpty(guidModel389.GetText8()))}; missing={_scalarModel2?.CreateGuidModel3().Count((GuidModel3 guidModel390) => guidModel390.State == MissingMode.Missing)}; ambiguous={_scalarModel2?.CreateGuidModel3().Count((GuidModel3 guidModel391) => guidModel391.State == MissingMode.Ambiguous)}; write_qualified=False");
			_biosStatus = string.Join(Environment.NewLine, stateModel.GetReadOnlyList2()) + ((stateModel.State == (State9)1) ? string.Empty : (Environment.NewLine + LocalizationService.GetString(stateModel.GetText())));
			RunActionString(new string[2] { "BiosStatus", "CanSaveToBios" });
		}
	}

	internal async Task UpdateAsync3()
	{
		if (_amdFirmwareSave is BoosterX.Modules.AppFeatures.Modules.Bios.AmdFirmwareSaveService amdFirmwareSaveService)
		{
			await amdFirmwareSaveService.UpdateAsync();
		}
		_text = null;
		_scalarModel2 = null;
		_catalogIdModelManager = null;
		_biosReadbackStatus = null;
		RunActionString(new string[2] { "BiosReadbackStatus", "CanSaveToBios" });
	}

	internal async Task CleanupResourcesAsync3(CancellationToken cancellationToken, bool flag)
	{
		if (IsAutoRunning || IsRefreshing)
		{
			return;
		}
		IsRefreshing = true;
		try
		{
			using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken))
			{
				ReasonModel19 reasonModel = await _amdFirmwareSave.ResolveReasonModel19Async(new CoreController19(), cancellationToken);
				if (!reasonModel.GetFlag())
				{
					throw new InvalidOperationException(reasonModel.Reason);
				}
				BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel = SCEWIN_64Helper.GetCatalogIdModel2();
				if (catalogIdModel.Matches(reasonModel.GetVendorModel(), reasonModel.GetToolNameModel(), reasonModel.GetText4()))
				{
					_catalogIdModel = catalogIdModel;
				}
				_catalogIdModelManager = CatalogIdModelManager.Create(_catalogIdModel, reasonModel.GetVendorModel(), reasonModel.GetToolNameModel(), reasonModel.GetText4(), CatalogIdModelManager.FormatTextCpuNameModel(_canUseAcceleratedStart, __value), null, Path.Combine(GetText13(), "bios-write-evidence.json"));
				if (flag)
				{
					ExportTextModel.RunAction(GetText14(), reasonModel, _catalogIdModel);
				}
				ReasonModel10 reasonModel2 = new AmdFirmwareExportEmptyService().MatchPattern(reasonModel.GetText(), _catalogIdModel, reasonModel.GetVendorModel(), _catalogIdModelManager.GetToolNameModel(), reasonModel.GetText4());
				if (!reasonModel2.GetFlag())
				{
					throw new InvalidOperationException(reasonModel2.Reason);
				}
				_scalarModel2 = reasonModel2.GetScalarModel2();
				_text = reasonModel.GetText2();
				ReasonModel23 reasonModel3 = AmdFirmwareSnapshotMissingHelper.ResolveReasonModel23(_scalarModel2, _catalogIdModel, _catalogIdModelManager);
				AppLogger.Info("[AmdBios] phase=MappingPreview; hardware_writes=0; " + reasonModel3.BuildText());
				_biosReadbackStatus = string.Format(LocalizationService.GetString("AmdPboFirmwareReadbackSummary"), _scalarModel2.GetGuidModel3().GetText3(), _scalarModel2.GetGuidModel32().GetText3(), string.Join("; ", _scalarModel2.CreateGuidModel3().Select((GuidModel3 guidModel392) => $"{guidModel392.GetPboModeMode()}: {guidModel392.State} ({guidModel392.GetText3()})")), string.Join("; ", _scalarModel2.GetReadOnlyDictionary3().Select(delegate(KeyValuePair<string, StateModel11> keyValuePair93)
				{
					string key = keyValuePair93.Key;
					object arg = keyValuePair93.Value.State;
					int? nullable = keyValuePair93.Value.GetNullable();
					object obj;
					if (nullable.HasValue)
					{
						obj = nullable.GetValueOrDefault().ToString();
						if (obj != null)
						{
							goto IL_0050;
						}
					}
					obj = "?";
					goto IL_0050;
					IL_0050:
					return $"{key}: {arg} ({obj})";
				})), _text);
				_biosReadbackStatus = _biosReadbackStatus + Environment.NewLine + LocalizationService.GetString(reasonModel3.Reason);
				if (reasonModel3.GetFlag())
				{
					_biosStatus = LocalizationService.GetString("AmdPboBiosReadbackMapped");
				}
			}
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("[AmdPboProduct] Firmware readback failed", ex);
			_scalarModel2 = null;
			_catalogIdModelManager = null;
			_biosReadbackStatus = LocalizationService.GetString("AmdPboFirmwareReadFailed") + " " + ex.Message;
		}
		finally
		{
			IsRefreshing = false;
			RunActionString(new string[3] { "BiosReadbackStatus", "CanSaveToBios", "BiosStatus" });
		}
	}

	internal StateModel13 GetStateModel13()
	{
		CatalogIdModelManager catalogIdModelManager = _catalogIdModelManager;
		if (catalogIdModelManager != null && catalogIdModelManager.Validate2() && _catalogIdModelManager.GetText2() != CatalogIdModelManager.FormatTextCpuNameModel(_canUseAcceleratedStart, __value))
		{
			return StateModel13.Create("AmdFirmwareCoreTopologyMappingUnknown", _scalarModel2);
		}
		VersionModel17 profileQualifiedDesiredSummary = _profileQualifiedDesiredSummary;
		Dictionary<AmdPboControl, int> dictionary;
		if (profileQualifiedDesiredSummary != null)
		{
			dictionary = profileQualifiedDesiredSummary.BiosDesired;
			if (dictionary != null)
			{
				goto IL_0063;
			}
		}
		dictionary = new Dictionary<AmdPboControl, int>();
		goto IL_0063;
		IL_0063:
		IReadOnlyDictionary<AmdPboControl, int> readOnlyDictionary = dictionary;
		VersionModel17 profileQualifiedDesiredSummary2 = _profileQualifiedDesiredSummary;
		Dictionary<string, int> dictionary2;
		if (profileQualifiedDesiredSummary2 != null)
		{
			dictionary2 = profileQualifiedDesiredSummary2.BiosCurveOptimizer;
			if (dictionary2 != null)
			{
				goto IL_007f;
			}
		}
		dictionary2 = new Dictionary<string, int>();
		goto IL_007f;
		IL_007f:
		IReadOnlyDictionary<string, int> readOnlyDictionary2 = dictionary2;
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		if (!readOnlyDictionary2.ContainsKey("all"))
		{
			foreach (KeyValuePair<string, int> item in readOnlyDictionary2)
			{
				string text = item.Key;
				string[] array = _catalogIdModel.PerCoreFields.Where((CoreKeyModel coreKeyModel66) => coreKeyModel66.RuntimeCoreKey == text).Select((CoreKeyModel coreKeyModel94) => coreKeyModel94.CoreKey).Distinct(StringComparer.Ordinal)
					.ToArray();
				if (array.Length == 1 && !dictionary3.ContainsKey(array[0]))
				{
					dictionary3[array[0]] = item.Value;
					continue;
				}
				return StateModel13.Create("AmdFirmwareCoreTopologyMappingUnknown", _scalarModel2);
			}
		}
		AmdFirmwareSnapshotMissingService amdFirmwareSnapshotMissingService = new AmdFirmwareSnapshotMissingService();
		ScalarModel2 scalarModel = _scalarModel2;
		BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel = _catalogIdModel;
		ScalarModel scalarModel2 = new ScalarModel();
		scalarModel2.SetInt64(readOnlyDictionary.TryGetValue(AmdPboControl.Ppt, out var value) ? new long?(value) : null);
		scalarModel2.SetInt642(readOnlyDictionary.TryGetValue(AmdPboControl.Tdc, out var value2) ? new long?(value2) : null);
		scalarModel2.SetInt643(readOnlyDictionary.TryGetValue(AmdPboControl.Edc, out var value3) ? new long?(value3) : null);
		scalarModel2.SetInt644(readOnlyDictionary.TryGetValue(AmdPboControl.ThermalLimit, out var value4) ? new long?(value4) : null);
		scalarModel2.Scalar = (readOnlyDictionary.TryGetValue(AmdPboControl.Scalar, out var value5) ? new long?(value5) : null);
		scalarModel2.BoostOverrideMhz = (readOnlyDictionary.TryGetValue(AmdPboControl.BoostOverride, out var value6) ? new long?(value6) : null);
		scalarModel2.SetDisabledMode2(readOnlyDictionary2.ContainsKey("all") ? new DisabledMode2?(DisabledMode2.AllCore) : ((readOnlyDictionary2.Count > 0) ? new DisabledMode2?(DisabledMode2.PerCore) : null));
		scalarModel2.SetInt32(readOnlyDictionary2.TryGetValue("all", out var value7) ? new int?(value7) : null);
		scalarModel2.SetReadOnlyDictionary(dictionary3);
		return amdFirmwareSnapshotMissingService.ResolveStateModel13(scalarModel, catalogIdModel, scalarModel2, _catalogIdModelManager);
	}

	internal async Task ApplyStateModel13Async(Func<StateModel13, bool> selector, CancellationToken cancellationToken)
	{
		if (!CanSaveToBios || selector == null)
		{
			return;
		}
		StateModel13 stateModel = GetStateModel13();
		if (!(await ValidateAsync2(Validate8, CreateStateModel8Async)))
		{
			_biosStatus = LocalizationService.GetString("AmdPboPersistDisableFailed");
			return;
		}
		IAmdFirmwareSave amdFirmwareSave = _amdFirmwareSave;
		SchemaVersionService schemaVersionService = new SchemaVersionService(FirmwareIntentService.GetText());
		CoreController42 coreController = new CoreController42();
		coreController.SetFlag(enabled: true);
		coreController.SetFlagBoolean(enabled: true);
		BoosterX.Core.AmdFirmwareSaveService amdFirmwareSaveService = new BoosterX.Core.AmdFirmwareSaveService(amdFirmwareSave, schemaVersionService, coreController, () => FirmwareIntentServiceHelper.ResolveCoreController36(AmdPboRecoveryHelper.QueryWmi(), null).GetText());
		IsRefreshing = true;
		try
		{
			StateModelManager stateModelManager = new StateModelManager();
			stateModelManager.SetFlag(enabled: true);
			stateModelManager.SetStateModel13(selector);
			stateModelManager.SetCatalogIdModel(_catalogIdModel);
			stateModelManager.SetVendorModel(_scalarModel2.GetVendorModel());
			stateModelManager.SetToolNameModel(_scalarModel2.GetToolNameModel());
			stateModelManager.SetText(Path.GetDirectoryName(_text));
			stateModelManager.SetTextString(Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "SettingsBackups"));
			AmdFirmwareSaveService2 amdFirmwareSaveService2 = await amdFirmwareSaveService.ResolveAmdFirmwareSaveService2Async(stateModel, stateModelManager, cancellationToken);
			_biosStatus = $"{amdFirmwareSaveService2.GetBlockedMode()}: {amdFirmwareSaveService2.Reason}; settings backup: {amdFirmwareSaveService2.GetText2()}";
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Firmware save interrupted; inspect durable journal", exception);
			_biosStatus = LocalizationService.GetString("AmdPboFirmwareSaveUncertain");
		}
		finally
		{
			IsRefreshing = false;
			RunActionString(new string[2] { "BiosStatus", "CanSaveToBios" });
		}
	}

	internal async Task CleanupResourcesAsyncBoolean(bool enabled, bool flag, CancellationToken cancellationToken)
	{
		if (IsRefreshing)
		{
			return;
		}
		if (flag)
		{
			_hasPendingCoEdits = false;
			_isEnabled3 = false;
		}
		string profileStatus = ProfileStatus;
		string text = GetText5();
		IsRefreshing = true;
		try
		{
			RunAction16();
			_canUseAcceleratedStart = await Task.Run(() => _amdCompatibilityService.ResolveCpuNameModel(cancellationToken), cancellationToken);
			__value = await Task.Run((Func<NormalizedCoreIndexModelManager>)BoosterX.Core.AmdTopologyHelper.GetNormalizedCoreIndexModelManager, cancellationToken);
			_runtimeSupport = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(_canUseAcceleratedStart, __value, null);
			foreach (CSummitCPUModeManager item in _runtimeSupport)
			{
				AppLogger.Info(string.Format("[AmdCapabilityEvidence] control={0}; cpu={1}; evidence={2}; RuntimeHardwareQualified={3}; TelemetryQualified={4}; ProductEnabled={5}; reason={6}", item.GetAmdPboControl(), BoosterX.Core.CpuNameModelHelper.FormatText(_canUseAcceleratedStart), item.GetText3() ?? "none", item.GetFlag2(), item.GetFlag5(), item.GetFlag6(), item.GetText2() ?? "Reviewed"));
			}
			VersionModel9 versionModel = _amdPboRuntimeService2.ResolveVersionModel9(_canUseAcceleratedStart);
			SingleManager5 singleManager = await Task.Run(() => AmdPboRuntimeHelper.ResolveSingleManager5Boolean(enabled: true));
			SessionIdModel sessionIdModel = _hasCoSession.ResolveSessionIdModel(BoosterX.Core.CpuNameModelHelper2.FormatText(_canUseAcceleratedStart));
			CpuIdentityModel cpuIdentityModel = await Task.Run(() => new AmdCoD5ReadOnlyService().ResolveCpuIdentityModelCpuNameModel(_canUseAcceleratedStart, __value, null), cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			ApplyCpuNameModel(_canUseAcceleratedStart, __value, _runtimeSupport, AmdPmTableLayoutHelper.ResolveUnknownNoReliableReaderServiceManager(versionModel, singleManager, sessionIdModel), cpuIdentityModel, sessionIdModel);
			if (_isEnabled && _isEnabled6 && !_canUseProfileFiles)
			{
				await ApplyCancellationTokenAsync(cancellationToken);
			}
			RunAction16();
			RunAction11();
			RunAction13();
			RunActionString(new string[13]
			{
				"HeaderSummary", "RuntimeSupport", "CoRange", "CanEditCurveOptimizer", "CoQualificationPreview", "CanStartAutoOptimize", "AutoOptimizeToolTip", "AutoCoAvailabilityText", "CanRunSimulation", "EstimatedDuration",
				"CanApplyLoadedProfileTemporarily", "CanResume", "ResumeToolTip"
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Read-only product refresh failed", exception);
			CleanupResourcesCpuIdentityModel(null, null);
			ProfileStatus = LocalizationService.GetString("AmdPboProductRefreshFailed");
		}
		finally
		{
			IsRefreshing = false;
			if (text != GetText5())
			{
				_isEnabled6 = false;
				_coPreparationText = null;
			}
			RunAction6();
			if (enabled)
			{
				ProfileStatus = profileStatus;
			}
		}
	}

	internal void ApplyCpuNameModel(CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, IReadOnlyList<CSummitCPUModeManager> items, UnknownNoReliableReaderServiceManager input3, CpuIdentityModel cpuIdentityModel, SessionIdModel sessionIdModel)
	{
		string text = GetText5();
		_canUseAcceleratedStart = cpuNameModel;
		__value = input1;
		if (text != GetText5())
		{
			_isEnabled6 = false;
			_coPreparationText = null;
		}
		_runtimeSupport = items;
		__value2 = input3;
		_customAutoSettings?.CleanupResources();
		RunAction10();
		SetQualificationCore();
		CleanupResourcesCpuIdentityModel(cpuIdentityModel, sessionIdModel);
		if (_isEnabled2 || _name == null)
		{
			return;
		}
		_isEnabled2 = true;
		if (!File.Exists(_name))
		{
			return;
		}
		try
		{
			VersionModelManager versionModelManager = _amdProfileService.ReadFileString(_name, _canUseAcceleratedStart, __value);
			if (versionModelManager.GetFlag())
			{
				_canSaveAutoCoResult = AmdProfileService.ResolveVersionModel17(versionModelManager.GetVersionModel17());
				AutoResultText = string.Format(LocalizationService.GetString("AmdCoProfileHistoricalResult"), _canSaveAutoCoResult.Confidence ?? _canSaveAutoCoResult.ValidationScope.ToString(), FormatTextReadOnlyDictionary(_canSaveAutoCoResult.CurveOptimizer));
				OnPropertyChanged("CanSaveAutoCoResult");
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdProfile] Stored result could not be restored", exception);
		}
	}

	internal async Task CleanupResourcesAsyncAlgorithmVersionModel(AlgorithmVersionModel algorithmVersionModel, CancellationToken cancellationToken)
	{
		if (!(await ValidateAsync(enabled: false)))
		{
			AutoResultText = AutoCoAvailabilityText;
			return;
		}
		if (GetText3() != null)
		{
			AutoResultText = AutoConfigurationError;
			return;
		}
		AlgorithmVersionModel algorithmVersionModel2 = algorithmVersionModel ?? GetAlgorithmVersionModel2();
		algorithmVersionModel2.RunAction();
		bool flag;
		if (flag = _isEnabled && !HasCoSession)
		{
			flag = !(await Open(enabled: true, flag: false, null, _cancellationToken, algorithmVersionModel2, null));
		}
		if (flag)
		{
			AutoResultText = CoSessionResult;
			return;
		}
		string text = FormatTextBoolean(enabled: false);
		if (text != null)
		{
			AutoResultText = LocalizationService.GetString(text);
			if (HasCoSession && _hasCoSession.GetText2() == "AutoCO" && _hasCoSession.GetSessionIdModel().ParameterWrites == 0 && !_hasCoSession.GetSessionIdModel().RebootRequired && !_hasCoSession.GetSessionIdModel().PendingTransactionId.HasValue)
			{
				RunAction5("AutoCoStartBlocked");
			}
			return;
		}
		SetAlgorithmVersionModel(algorithmVersionModel2);
		CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		_autoPresentationState = cts;
		AmdCpuTopologySnapshot amdCpuTopologySnapshot = this;
		ProgressEntry progressEntry = new ProgressEntry();
		progressEntry.SetProgress(new Progress<bool>(delegate
		{
			if (_isEnabled5 && IsAutoRunning && !cts.IsCancellationRequested)
			{
				AutoProgressText = LocalizationService.GetString("AmdCoAutoPaused");
			}
		}));
		amdCpuTopologySnapshot._canPauseAuto = progressEntry;
		_isEnabled5 = false;
		CleanupResources3();
		IsAutoRunning = true;
		_coresModel = null;
		ApplyAlgorithmVersionModel(algorithmVersionModel2);
		AutoResultText = null;
		AutoProgressText = LocalizationService.GetString("AmdPboProductAutoStarting");
		try
		{
			AmdAutoCoService amdAutoCoService;
			if (_isEnabled && HasCoSession)
			{
				amdAutoCoService = AutocoResultHelper.ResolveAmdAutoCoService(_hasCoSession, _canUseAcceleratedStart, __value, _isEnabled7, _count, null, GetAlgorithmVersionModel(), GetText11);
			}
			else
			{
				Func<AmdAutoCoService> factory = _factory;
				if (factory != null)
				{
					amdAutoCoService = factory();
					if (amdAutoCoService != null)
					{
						goto IL_0343;
					}
				}
				amdAutoCoService = AmdStartupGuardHelper2.ResolveAmdAutoCoService(_autoCoBackendReady, _factory6, __value, null, null, null, null, _factory7, GetAlgorithmVersionModel());
			}
			goto IL_0343;
			IL_0343:
			Progress<StateModel9> progress = new Progress<StateModel9>(delegate(StateModel9 stateModel937)
			{
				if (_autoPresentationState == cts)
				{
					SetAutoProgressTextStateModel9(stateModel937);
				}
			});
			AmdAutoCoService amdAutoCoService2 = amdAutoCoService;
			CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
			NormalizedCoreIndexModelManager _value = __value;
			CoresModel coresModel = await (Task<CoresModel>)(_task2 = amdAutoCoService2.ResolveCoresModelAsync(canUseAcceleratedStart, _value, GetAlgorithmVersionModel().Mode switch
			{
				AmdAutoCoPreset.Thorough => (AmdAutoCoOption)2, 
				AmdAutoCoPreset.Fast => (AmdAutoCoOption)0, 
				_ => (AmdAutoCoOption)1, 
			}, flag3: false, progress, cts.Token, _canPauseAuto));
			if (HasCoSession && coresModel.GetFlag6())
			{
				_hasCoSession.RunAction(coresModel.GetText3());
			}
			CleanupResources(coresModel);
			if (flag = cts.IsCancellationRequested)
			{
				NotStartedMode state = coresModel.State;
				bool flag2 = (uint)(state - 7) <= 1u;
				flag = !flag2;
			}
			if (flag)
			{
				AutoResultText = LocalizationService.GetString("AmdCoAutoInterrupted") + " " + AutoResultText;
			}
			if (coresModel.State == NotStartedMode.Completed && coresModel.GetVersionModel17() != null)
			{
				EnsureDirectoryVersionModel17(coresModel.GetVersionModel17());
			}
		}
		catch (OperationCanceledException) when (cts.IsCancellationRequested)
		{
			AutoResultText = LocalizationService.GetString("AmdCoAutoInterrupted");
		}
		catch (Exception ex2)
		{
			AppLogger.WarnString("[AmdPboProduct] Auto CO run failed", ex2);
			if (HasCoSession)
			{
				_hasCoSession.RunAction(ex2.GetType().Name);
			}
			AutoResultText = LocalizationService.GetString("AmdPboProductAutoResultFailed") + ": " + ex2.Message;
		}
		finally
		{
			_task2 = null;
			CoresModel coresModel2 = _coresModel;
			if (coresModel2 == null || coresModel2.State != NotStartedMode.Completed)
			{
				IReadOnlyDictionary<string, int> readOnlyDictionary = _hasCoSession.GetSessionIdModel()?.VerifiedValues;
				if (readOnlyDictionary != null && readOnlyDictionary.Count > 0)
				{
					CleanupResourcesReadOnlyDictionary(readOnlyDictionary);
				}
			}
			_canPauseAuto?.RunAction2();
			_canPauseAuto = null;
			_isEnabled5 = false;
			if (_autoPresentationState == cts)
			{
				_autoPresentationState = null;
			}
			cts.Dispose();
			IsAutoRunning = false;
			CleanupResources4();
			RunAction16();
			RunAction13();
		}
	}

	internal async Task CleanupResourcesAsync4()
	{
		if (!CanRunSimulation || GetText3() != null)
		{
			return;
		}
		AlgorithmVersionModel algorithmVersionModel = GetAlgorithmVersionModel2();
		CancellationTokenSource cancellationTokenSource = (_autoPresentationState = new CancellationTokenSource());
		IsAutoRunning = true;
		SimulationResult = null;
		ApplyAlgorithmVersionModel(algorithmVersionModel);
		AutoProgressText = LocalizationService.GetString("AmdPboProductAutoStarting");
		try
		{
			string path = Path.Combine(DisabledDevicesService.Text9, "AmdAutoCo", "Simulation");
			SyntheticCombinedPassService @object = new SyntheticCombinedPassService(DictionaryManager5.Create());
			CoresModel coresModel = await (Task<CoresModel>)(_task2 = AmdStartupGuardHelper2.ResolveAmdAutoCoService(@object.ResolveGuidManagerAsync, @object.ResolveClassificationModelAsync, __value, Path.Combine(path, "session.json"), Path.Combine(path, "evidence.jsonl"), null, null, null, algorithmVersionModel).ResolveCoresModelAsync(progress: new Progress<StateModel9>(SetAutoProgressTextStateModel9), cpuNameModel: _canUseAcceleratedStart, input1: __value, amdAutoCoOption: GetAmdAutoCoOption(), flag3: true, cancellationToken: cancellationTokenSource.Token, progressEntry: null));
			SimulationResult = ((coresModel.State == NotStartedMode.Completed) ? string.Format(LocalizationService.GetString("AmdPboProductSimulationCompleted"), FormatTextReadOnlyDictionary(coresModel.GetReadOnlyDictionary())) : string.Format(LocalizationService.GetString("AmdPboProductSimulationStopped"), coresModel.State, coresModel.GetText3() ?? "—"));
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
			SimulationResult = LocalizationService.GetString("AmdPboProductSimulationCancelled");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Synthetic Auto CO failed", exception);
			SimulationResult = LocalizationService.GetString("AmdPboProductSimulationFailed");
		}
		finally
		{
			_task2 = null;
			if (_autoPresentationState == cancellationTokenSource)
			{
				_autoPresentationState = null;
			}
			cancellationTokenSource.Dispose();
			IsAutoRunning = false;
			RunAction12();
			RunAction16();
			RunAction13();
		}
	}

	internal void CancelOperation()
	{
		_canPauseAuto?.RunAction2();
		if (IsAutoRunning)
		{
			CancellationTokenSource autoPresentationState = _autoPresentationState;
			if (autoPresentationState != null && !autoPresentationState.IsCancellationRequested)
			{
				AutoProgressText = LocalizationService.GetString("AmdCoAutoCancelling");
			}
		}
		_autoPresentationState?.Cancel();
		RunAction7();
		RunActionString(new string[2] { "CanPauseAuto", "CanResumePausedAuto" });
	}

	internal async Task CancelOperationAsync()
	{
		if (!AutoResumeVisible || IsAutoRunning)
		{
			Task task;
			lock (_syncRoot)
			{
				_cts?.Cancel();
				task = _task3;
			}
			CancelOperation();
			Task task2 = _task2;
			if (task != null)
			{
				await task;
			}
			if (task2 == null)
			{
				return;
			}
			try
			{
				await task2;
				return;
			}
			catch (OperationCanceledException)
			{
				return;
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AmdPboProduct] Auto CO run failed while cancelling", exception);
				return;
			}
		}
		await CleanupResourcesAsyncBoolean(enabled: true, flag: false, default(CancellationToken));
		BootIdentityModel2 bootIdentityModel = GetBootIdentityModel2();
		IReadOnlyDictionary<string, int> readOnlyDictionary = _verifiedComputationFailuModel?.PreSessionAppliedVector?.Values;
		if (readOnlyDictionary != null && BootIdentityModelHelper.IsValidBootIdentityModel2(bootIdentityModel, readOnlyDictionary))
		{
			if (_verifiedComputationFailuModel.Active ? AmdAutoCoHelper.IsValidSessionService2(new SessionService(), _factory3) : AmdAutoCoHelper.IsValidSessionService(new SessionService(), _factory3, flag2: false))
			{
				RunAction16();
			}
			else
			{
				RecoveryStatus = LocalizationService.GetString("AmdAutoRecoveryCancelBlocked");
			}
			RunAction6();
		}
		else
		{
			RecoveryStatus = LocalizationService.GetString("AmdAutoRecoveryD5Mismatch");
		}
	}

	internal async Task<bool> ValidateAsyncBoolean(bool enabled, CancellationToken cancellationToken)
	{
		if (enabled && !IsAutoRunning)
		{
			VerifiedComputationFailuModel verifiedComputationFailuModel = _verifiedComputationFailuModel;
			if (verifiedComputationFailuModel == null || !verifiedComputationFailuModel.ResumeRequired)
			{
				return false;
			}
			CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _cancellationToken);
			try
			{
				if (_isEnabled && !HasCoSession)
				{
					if (!(await ValidateAsync(enabled: false)))
					{
						RecoveryStatus = AutoCoAvailabilityText;
						return false;
					}
					AlgorithmVersionModel algorithmVersionModel = _verifiedComputationFailuModel?.Configuration;
					bool flag;
					if (!(flag = algorithmVersionModel == null))
					{
						flag = !(await Open(enabled: true, flag: false, null, cts.Token, algorithmVersionModel, _verifiedComputationFailuModel));
					}
					if (flag)
					{
						RecoveryStatus = CoSessionResult;
						return false;
					}
				}
				string text = AmdStartupGuardHelper2.FormatTextCanResumeModel(GetCanResumeModel(), Validate2());
				if (text != null)
				{
					RecoveryStatus = LocalizationService.GetString(text);
					if (HasCoSession && _hasCoSession.GetSessionIdModel().ParameterWrites == 0 && !_hasCoSession.GetSessionIdModel().RebootRequired && !_hasCoSession.GetSessionIdModel().PendingTransactionId.HasValue)
					{
						RunAction5("AutoCoResumeBlocked");
					}
					return false;
				}
				_autoPresentationState = cts;
				IsAutoRunning = true;
				try
				{
					_coresModel = null;
					ApplyAlgorithmVersionModel(null);
					AmdAutoCoService amdAutoCoService;
					if (_isEnabled && HasCoSession)
					{
						amdAutoCoService = AutocoResultHelper.ResolveAmdAutoCoService(_hasCoSession, _canUseAcceleratedStart, __value, _isEnabled7, _count, null, _verifiedComputationFailuModel.Configuration, GetText11);
					}
					else
					{
						Func<AmdAutoCoService> factory = _factory;
						if (factory != null)
						{
							amdAutoCoService = factory();
							if (amdAutoCoService != null)
							{
								goto IL_0312;
							}
						}
						amdAutoCoService = AmdStartupGuardHelper2.ResolveAmdAutoCoService(_autoCoBackendReady, _factory6, __value, null, null, null, null, _factory7, _verifiedComputationFailuModel.Configuration);
					}
					goto IL_0312;
					IL_0312:
					CoresModel coresModel = await (Task<CoresModel>)(_task2 = amdAutoCoService.ResolveCoresModelAsyncCpuNameModel(_canUseAcceleratedStart, __value, _verifiedComputationFailuModel.SearchTier, flag3: true, flag4: false, new Progress<StateModel9>(delegate(StateModel9 stateModel9178)
					{
						if (_autoPresentationState == cts)
						{
							SetAutoProgressTextStateModel9(stateModel9178);
						}
					}), cts.Token));
					if (HasCoSession && coresModel.GetFlag6())
					{
						_hasCoSession.RunAction(coresModel.GetText3());
					}
					CleanupResources(coresModel);
					if (coresModel.State == NotStartedMode.Completed && coresModel.GetVersionModel17() != null)
					{
						EnsureDirectoryVersionModel17(coresModel.GetVersionModel17());
					}
					return coresModel.State == NotStartedMode.Completed;
				}
				catch (Exception ex)
				{
					AppLogger.WarnString("[AmdPboProduct] Explicit Auto CO resume failed", ex);
					if (HasCoSession)
					{
						_hasCoSession.RunAction(ex.GetType().Name);
					}
					RecoveryStatus = LocalizationService.GetString("AmdPboProductAutoResultFailed");
					return false;
				}
				finally
				{
					_task2 = null;
					_autoPresentationState = null;
					IsAutoRunning = false;
					CleanupResources4();
					RunAction16();
					RunAction13();
				}
			}
			finally
			{
				if (cts != null)
				{
					((IDisposable)cts).Dispose();
				}
			}
		}
		RecoveryStatus = LocalizationService.GetString("AmdPboProductResumeConfirmation");
		return false;
	}

	internal void CleanupResources(CoresModel coresModel)
	{
		_coresModel = null;
		SelectedCoMode = 1;
		AutoResultText = FormatTextCoresModel(coresModel);
		if (coresModel?.GetVersionModel17() != null)
		{
			_canSaveAutoCoResult = AmdProfileService.ResolveVersionModel17(coresModel.GetVersionModel17());
			_selectedCoMode = true;
			_profileQualifiedDesiredSummary = AmdProfileService.ResolveVersionModel17(coresModel.GetVersionModel17());
			_isEnabled4 = false;
			_canApplyAtStartup = false;
			foreach (IsAutoTestingModel core in Cores)
			{
				core.EditorValue = (coresModel.GetReadOnlyDictionary().TryGetValue($"{core.CcdIndex}:{core.CoreWithinCcd}", out var value) ? new int?(value) : null);
				core.ValidationState = LocalizationService.GetString(AmdStartupGuardHelper2.FormatTextAmdWindowsValidationScope(coresModel.GetVersionModel17().ValidationScope));
			}
			_selectedCoMode = false;
		}
		RunAction14();
		_hasPendingCoEdits = false;
		OnPropertyChanged("HasPendingCoEdits");
		_coresModel = coresModel;
		RunActionString(new string[3] { "CanSaveAutoCoResult", "CanUsePreviousValidatedStart", "AutoStartStrategyDescription" });
	}

	internal void SetAutoResultText(bool enabled)
	{
		if (!_selectedCoMode && enabled)
		{
			_hasPendingCoEdits = !Validate5();
			OnPropertyChanged("HasPendingCoEdits");
		}
		if (_selectedCoMode || (_coresModel?.GetVersionModel17() == null && _profileQualifiedDesiredSummary == null))
		{
			return;
		}
		_isEnabled4 |= enabled;
		_canApplyAtStartup = true;
		_profileQualifiedDesiredSummary = AmdProfileService.ResolveVersionModel175(_profileQualifiedDesiredSummary ?? _coresModel?.GetVersionModel17());
		_coresModel = null;
		AutoResultText = LocalizationService.GetString("AmdPboProductNeedsValidation");
		foreach (IsAutoTestingModel core in Cores)
		{
			core.ValidationState = AutoResultText;
		}
		RunAction13();
	}

	internal StateModel8 CreateStateModel8()
	{
		return ResolveStateModel8(ResolveStateModel82);
	}

	internal StateModel8 CreateStateModel82()
	{
		return ResolveStateModel8((AmdStartupService amdStartupServ97) => amdStartupServ97.GetStateModel8());
	}

	internal StateModel8 CreateStateModel83()
	{
		return ResolveStateModel8((AmdStartupService amdStartupServ98) => amdStartupServ98.ResolveStateModel8String("AmdPboProductStartupEmergencyDisabled"));
	}

	internal StateModel8 CreateStateModel84()
	{
		return ResolveStateModel8((AmdStartupService amdStartupServ99) => amdStartupServ99.GetStateModel83());
	}

	internal Task<StateModel8> GetStateModel8Async()
	{
		if (!_canApplyAtStartup && !IsRefreshing && !IsAutoRunning)
		{
			ExecutablePathModel2 executablePathModel3 = new ExecutablePathModel2();
			executablePathModel3.SetVersionModel17(AmdProfileService.ResolveVersionModel176(_profileQualifiedDesiredSummary, _canUseAcceleratedStart, __value));
			executablePathModel3.SetCpuNameModel(_canUseAcceleratedStart);
			executablePathModel3.SetNormalizedCoreIndexModelManager(__value);
			executablePathModel3.SetFlag(enabled: true);
			executablePathModel3.ExecutablePath = GetText8();
			executablePathModel3.SetText(AppContext.BaseDirectory);
			ExecutablePathModel2 executablePathModel2 = executablePathModel3;
			return ResolveStateModel8Async((AmdStartupService amdStartupServ39) => amdStartupServ39.ResolveStateModel8(executablePathModel2));
		}
		StateModel8 stateModel = new StateModel8();
		stateModel.State = (AmdStartupOption)2;
		stateModel.SetText("AmdPboProductNeedsValidation");
		return Task.FromResult(stateModel);
	}

	internal Task<StateModel8> CreateStateModel8Async()
	{
		return ResolveStateModel8Async((AmdStartupService amdStartupServ100) => amdStartupServ100.GetStateModel8());
	}

	internal Task<StateModel8> CreateStateModel8Async2()
	{
		return ResolveStateModel8Async((AmdStartupService amdStartupServ101) => amdStartupServ101.ResolveStateModel8String("AmdPboProductStartupEmergencyDisabled"));
	}

	internal Task<StateModel8> CreateStateModel8Async3()
	{
		return ResolveStateModel8Async((AmdStartupService amdStartupServ102) => amdStartupServ102.GetStateModel83());
	}

	private async Task<StateModel8> ResolveStateModel8Async(Func<AmdStartupService, StateModel8> selector)
	{
		IsRefreshing = true;
		try
		{
			StateModel8 stateModel = await Task.Run(() => ResolveStateModel8AmdStartupService(selector));
			ApplyStateModel8(stateModel);
			return stateModel;
		}
		finally
		{
			IsRefreshing = false;
			RunAction13();
		}
	}

	private StateModel8 ResolveStateModel8(Func<AmdStartupService, StateModel8> selector)
	{
		StateModel8 stateModel = ResolveStateModel8AmdStartupService(selector);
		ApplyStateModel8(stateModel);
		return stateModel;
	}

	private StateModel8 ResolveStateModel8AmdStartupService(Func<AmdStartupService, StateModel8> selector)
	{
		try
		{
			AmdStartupService arg = new AmdStartupService(_amdStartup ?? (_amdStartup = new AmdStartupService2()), null, null, _startupProfileService, null, null, null, ExceptionHandler._exceptionHandler);
			return selector(arg);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Startup apply operation failed", exception);
			StateModel8 stateModel = new StateModel8();
			stateModel.State = (AmdStartupOption)10;
			stateModel.SetText("AmdPboProductStartupRegistrationFailed");
			return stateModel;
		}
	}

	private void ApplyStateModel8(StateModel8 stateModel8)
	{
		_startupStatus = LocalizationService.GetString(AmdStartupGuardHelper2.FormatTextAmdStartupOption(stateModel8.State, stateModel8.GetText()));
		RunAction11();
		RunAction13();
	}

	private static string GetText8()
	{
		try
		{
			using Process process = Process.GetCurrentProcess();
			return process.MainModule?.FileName;
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal string GetText9()
	{
		if (_profileQualifiedDesiredSummary == null)
		{
			return LocalizationService.GetString("AmdPboProductProfileMissing");
		}
		IReadOnlyList<ValueModel10> source = AmdStartupGuardHelper2.ResolveValueModel10(new HardwareSensorService(_amdPboRuntimeService2).ResolveGuidEntry(_canUseAcceleratedStart, _runtimeSupport, _profileQualifiedDesiredSummary.Controls.Select(delegate(KeyValuePair<AmdPboControl, int> keyValuePair103)
		{
			ValueModel3 valueModel10106 = new ValueModel3();
			valueModel10106.SetAmdPboControl(keyValuePair103.Key);
			valueModel10106.Value = keyValuePair103.Value;
			return valueModel10106;
		})));
		return string.Format(LocalizationService.GetString("AmdPboProductProfileApplyDetails"), FormatTextValueModel10(source.Where((ValueModel10 valueModel10104) => valueModel10104.GetFlag())), FormatTextValueModel10(source.Where((ValueModel10 valueModel10105) => !valueModel10105.GetFlag()))) + ((_profileQualifiedDesiredSummary.CurveOptimizer.Count > 0) ? (Environment.NewLine + "CO = " + FormatTextReadOnlyDictionary(_profileQualifiedDesiredSummary.CurveOptimizer)) : string.Empty);
	}

	internal void CleanupResources2()
	{
		if (IsAutoRunning)
		{
			return;
		}
		_profileQualifiedDesiredSummary = null;
		_coresModel = null;
		_selectedCoMode = true;
		AllCoreValue = null;
		foreach (IsAutoTestingModel core in Cores)
		{
			core.EditorValue = null;
		}
		_selectedCoMode = false;
		_hasPendingCoEdits = false;
		OnPropertyChanged("HasPendingCoEdits");
		_isEnabled4 = false;
		_canApplyAtStartup = true;
		ProfileStatus = LocalizationService.GetString("AmdPboDesiredProfileHint");
		RunAction13();
	}

	internal void ResetState(string value, IReadOnlyDictionary<AmdPboControl, int> map)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return;
		}
		if (IsAutoRunning)
		{
			throw new InvalidOperationException("AutoCoIsRunning");
		}
		if (_isEnabled4 || (_profileQualifiedDesiredSummary == null && _coresModel?.GetVersionModel17() == null))
		{
			IEnumerable<int> source;
			if (SelectedCoMode == 0 && AllCoreValue.HasValue)
			{
				IEnumerable<int> enumerable = new BoosterX.Core.SingleItemReadOnlyList<int>(AllCoreValue.Value);
				source = enumerable;
			}
			else
			{
				source = Cores.Where((IsAutoTestingModel isAutoTestingM106) => isAutoTestingM106.EditorValue.HasValue).Select((IsAutoTestingModel isAutoTestingM107) => isAutoTestingM107.EditorValue.Value);
			}
			MinimumModel2 minimumModel2 = GetMinimumModel2();
			if (source.Any(delegate(int value32)
			{
				MinimumModel2 minimumModel3 = minimumModel2;
				return minimumModel3 == null || !minimumModel3.ContainsItem(value32);
			}))
			{
				throw new InvalidOperationException(LocalizationService.GetString("AmdPboProductProfileValueInvalid"));
			}
		}
		ProfileStatus = null;
		if (_coresModel?.GetVersionModel17() == null && _profileQualifiedDesiredSummary == null)
		{
			Dictionary<AmdPboControl, int> dictionary = new Dictionary<AmdPboControl, int>();
			foreach (KeyValuePair<AmdPboControl, int> item in map ?? new Dictionary<AmdPboControl, int>())
			{
				dictionary[item.Key] = item.Value;
			}
			Dictionary<string, int> dictionary2 = Cores.Where((IsAutoTestingModel isAutoTestingM111) => isAutoTestingM111.EditorValue.HasValue).ToDictionary((IsAutoTestingModel isAutoTestingM112) => $"{isAutoTestingM112.CcdIndex}:{isAutoTestingM112.CoreWithinCcd}", (IsAutoTestingModel isAutoTestingM113) => isAutoTestingM113.EditorValue.Value);
			if (SelectedCoMode == 0 && AllCoreValue.HasValue)
			{
				dictionary2.Clear();
				dictionary2["all"] = AllCoreValue.Value;
			}
			VersionModel17 versionModel = new VersionModel17();
			versionModel.Name = Path.GetFileNameWithoutExtension(value);
			versionModel.CpuName = _canUseAcceleratedStart?.CpuName;
			versionModel.Family = _canUseAcceleratedStart?.GetNullable();
			versionModel.Model = _canUseAcceleratedStart?.GetNullable2();
			versionModel.Stepping = _canUseAcceleratedStart?.GetNullable3();
			versionModel.PackageType = _canUseAcceleratedStart?.GetNullable4();
			versionModel.IsX3D = _canUseAcceleratedStart?.GetFlag5() ?? false;
			versionModel.SmuVersion = _canUseAcceleratedStart?.GetUInt32Manager()?.GetNullable6();
			versionModel.CodeName = _canUseAcceleratedStart?.GetMatisseMode() ?? MatisseMode.Unknown;
			versionModel.ProtocolGroup = _canUseAcceleratedStart?.GetAm4V2Mode() ?? Am4V2Mode.Unknown;
			versionModel.Topology = PhysicalCoreCountModel.Create(__value);
			versionModel.Controls = dictionary;
			versionModel.CurveOptimizer = dictionary2;
			versionModel.ValidationScope = AmdWindowsValidationScope.NeedsValidation;
			versionModel.Environment = WmiQueryHelper12.ResolveValidationEnvironmentModel(__value);
			versionModel.Confidence = "UnvalidatedEditorProfile";
			versionModel.Source = AmdTuningProfileSource.Manual;
			versionModel.QualifiedControls = dictionary.Keys.Concat((dictionary2.Count == 0) ? Array.Empty<AmdPboControl>() : new AmdPboControl[1] { dictionary2.ContainsKey("all") ? AmdPboControl.CurveOptimizerAllCore : AmdPboControl.CurveOptimizerPerCore }).Where(IsValidAmdPboControl).ToArray();
			VersionModel17 versionModel2 = versionModel;
			_amdProfileService.RunActionString(value, versionModel2);
			_profileQualifiedDesiredSummary = versionModel2;
			_canApplyAtStartup = false;
			_isEnabled4 = false;
			RunAction13();
			ProfileStatus = LocalizationService.GetString("AmdPboProductProfileSaved");
			return;
		}
		VersionModel17 versionModel3 = _profileQualifiedDesiredSummary ?? _canSaveAutoCoResult;
		Dictionary<AmdPboControl, int> dictionary3 = new Dictionary<AmdPboControl, int>(versionModel3.Controls);
		foreach (KeyValuePair<AmdPboControl, int> item2 in map ?? new Dictionary<AmdPboControl, int>())
		{
			dictionary3[item2.Key] = item2.Value;
		}
		VersionModel17 versionModel4 = AmdProfileService.ResolveVersionModel172(versionModel3, dictionary3);
		if (_isEnabled4)
		{
			Dictionary<string, int> map2 = Cores.Where((IsAutoTestingModel isAutoTestingM108) => isAutoTestingM108.EditorValue.HasValue).ToDictionary((IsAutoTestingModel isAutoTestingM109) => $"{isAutoTestingM109.CcdIndex}:{isAutoTestingM109.CoreWithinCcd}", (IsAutoTestingModel isAutoTestingM110) => isAutoTestingM110.EditorValue.Value);
			if (SelectedCoMode == 0 && AllCoreValue.HasValue)
			{
				map2 = new Dictionary<string, int> { ["all"] = AllCoreValue.Value };
			}
			versionModel4 = AmdProfileService.ResolveVersionModel173(versionModel4, map2);
		}
		_amdProfileService.RunActionString(value, versionModel4);
		_profileQualifiedDesiredSummary = versionModel4;
		_canApplyAtStartup = false;
		_isEnabled4 = false;
		RunAction13();
		ProfileStatus = LocalizationService.GetString("AmdPboProductProfileSaved");
	}

	internal VersionModel17 ResolveVersionModel17(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		if (IsAutoRunning)
		{
			throw new InvalidOperationException("AutoCoIsRunning");
		}
		VersionModelManager versionModelManager;
		try
		{
			versionModelManager = _amdProfileService.ReadFileString(value, _canUseAcceleratedStart, __value);
		}
		catch (Exception exception)
		{
			ProfileStatus = LocalizationService.GetString("AmdPboProductProfileLoadFailed");
			AmdProfileService.RunAction("Load", value, "Failed", null, exception);
			throw;
		}
		if (!versionModelManager.GetFlag())
		{
			ProfileStatus = LocalizationService.GetString("AmdPboProductProfileLoadFailed");
			AmdProfileService.RunAction("Load", value, "Rejected:" + string.Join(",", versionModelManager.GetReadOnlyList()), null, null);
			return null;
		}
		VersionModel17 versionModel = versionModelManager.GetVersionModel17();
		_isEnabled3 = true;
		_coresModel = null;
		_selectedCoMode = true;
		if (versionModel.CurveOptimizer.TryGetValue("all", out var value2))
		{
			SelectedCoMode = 0;
			AllCoreValue = value2;
		}
		else
		{
			SelectedCoMode = 1;
			AllCoreValue = null;
		}
		foreach (IsAutoTestingModel core in Cores)
		{
			core.EditorValue = (versionModel.CurveOptimizer.TryGetValue($"{core.CcdIndex}:{core.CoreWithinCcd}", out var value3) ? new int?(value3) : null);
			core.ValidationState = LocalizationService.GetString(AmdStartupGuardHelper2.FormatTextAmdWindowsValidationScope(AmdWindowsValidationScope.NeedsValidation));
		}
		if (!versionModel.CurveOptimizer.ContainsKey("all"))
		{
			RunAction14();
		}
		_selectedCoMode = false;
		_hasPendingCoEdits = false;
		OnPropertyChanged("HasPendingCoEdits");
		_profileQualifiedDesiredSummary = AmdProfileService.ResolveVersionModel17(versionModel);
		_isEnabled4 = false;
		_canApplyAtStartup = false;
		_canSaveAutoCoResult = AmdProfileService.ResolveVersionModel17(versionModel);
		AutoResultText = string.Format(LocalizationService.GetString("AmdCoProfileHistoricalResult"), versionModel.Confidence ?? versionModel.ValidationScope.ToString(), FormatTextReadOnlyDictionary(versionModel.CurveOptimizer));
		ProfileStatus = LocalizationService.GetString("AmdPboProductProfileLoadedEditorOnly");
		AmdProfileService.RunAction("Load", value, "LoadedDataOnly", versionModel, null);
		RunAction13();
		RunActionString(new string[5] { "CanApplyLoadedProfileTemporarily", "CanSaveAutoCoResult", "CanUsePreviousValidatedStart", "AutoStartStrategyDescription", "CanStartAutoOptimize" });
		return versionModel;
	}

	internal void RunAction9(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			if (!CanSaveAutoCoResult)
			{
				throw new InvalidOperationException("AutoCoResultUnavailable");
			}
			ProfileStatus = null;
			_amdProfileService.RunActionString(value, _canSaveAutoCoResult);
			ProfileStatus = LocalizationService.GetString("AmdPboProductProfileSaved");
		}
	}

	internal async Task<bool> IsValidCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (_canApplyAtStartup)
		{
			return false;
		}
		string text = AmdStartupGuardHelper2.FormatTextVersionModel17(_profileQualifiedDesiredSummary, GetReasonModel16(), _canUseAcceleratedStart, _runtimeSupport);
		if (text == null)
		{
			VersionModel17 versionModel = AmdProfileService.ResolveVersionModel17(_profileQualifiedDesiredSummary);
			CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
			NormalizedCoreIndexModelManager _value = __value;
			IsRefreshing = true;
			try
			{
				IReadOnlyList<ControlModelManager> readOnlyList = MixedCoVectorHelper.ResolveControlModelManager(canUseAcceleratedStart, _value, versionModel.CurveOptimizer);
				if (!readOnlyList.Any((ControlModelManager controlModelMa114) => !controlModelMa114.GetFlag() || !controlModelMa114.GetFlag2()) && (readOnlyList.Count <= 0 || _factory8 != null))
				{
					HardwareSensorService hardwareSensorService = new HardwareSensorService(_amdPboRuntimeService2);
					GuidEntry guidEntry = hardwareSensorService.ResolveGuidEntry(canUseAcceleratedStart, _runtimeSupport, versionModel.Controls.Select(delegate(KeyValuePair<AmdPboControl, int> keyValuePair115)
					{
						ValueModel3 valueModel5117 = new ValueModel3();
						valueModel5117.SetAmdPboControl(keyValuePair115.Key);
						valueModel5117.Value = keyValuePair115.Value;
						return valueModel5117;
					}));
					if (guidEntry.GetReadOnlyList().Any((ValueModel5 valueModel5116) => !valueModel5116.GetFlag2()))
					{
						return false;
					}
					BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel = ((versionModel.Controls.Count > 0) ? (await hardwareSensorService.ResolveReasonModel4Async(canUseAcceleratedStart, guidEntry, cancellationToken)) : new BoosterX.Modules.Common.Utils.Hardware.ReasonModel4
					{
						Status = BlockedMode3.Applied
					});
					BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel2 = reasonModel;
					bool flag = reasonModel2.Status == BlockedMode3.Applied;
					if (flag && readOnlyList.Count > 0)
					{
						cancellationToken.ThrowIfCancellationRequested();
						GuidManager guidManager = await _factory8(canUseAcceleratedStart, _value, versionModel.CurveOptimizer, cancellationToken);
						flag = guidManager != null && guidManager.Validate() && !guidManager.GetFlag2();
					}
					ProfileStatus = LocalizationService.GetString(flag ? "AmdPboProductProfileAppliedTemporarily" : "AmdPboDesiredApplyIncomplete");
					await CleanupResourcesAsyncBoolean(enabled: false, flag: false, default(CancellationToken));
					return flag;
				}
				ProfileStatus = LocalizationService.GetString("AmdPboProductProfileCoPending");
				return false;
			}
			finally
			{
				IsRefreshing = false;
			}
		}
		ProfileStatus = LocalizationService.GetString(text);
		return false;
	}

	private ReasonModel16 GetReasonModel16()
	{
		if (_profileQualifiedDesiredSummary != null)
		{
			return AmdProfileValidator.Check(_profileQualifiedDesiredSummary, _canUseAcceleratedStart, __value);
		}
		return null;
	}

	private ReasonModel12 GetReasonModel12()
	{
		VersionModel17 versionModel = AmdProfileService.ResolveVersionModel176(_profileQualifiedDesiredSummary, _canUseAcceleratedStart, __value);
		ReasonModel16 reasonModel = GetReasonModel16();
		IReadOnlyList<CSummitCPUModeManager> runtimeSupport = _runtimeSupport;
		VerifiedComputationFailuModel verifiedComputationFailuModel = _verifiedComputationFailuModel;
		return AmdStartupGuardHelper.ResolveReasonModel12(versionModel, reasonModel, runtimeSupport, (verifiedComputationFailuModel != null && verifiedComputationFailuModel.ResumeRequired) || IsAutoRunning);
	}

	private void RunAction10()
	{
		if (_isEnabled && _canUseAcceleratedStart != null)
		{
			NormalizedCoreIndexModelManager _value = __value;
			if ((_value == null || _value.GetReadOnlyList().Count != 0) && !_hasCoSession.Validate())
			{
				_hasCoSession = AutocoResultHelper.ResolveAmdCoSessionService(_canUseAcceleratedStart, __value, null);
				_autoCoBackendReady = AutocoResultHelper.ResolveReadOnlyList(_hasCoSession, _canUseAcceleratedStart, _runtimeSupport);
				_factory6 = AutocoResultHelper.ResolveCoreModel2CpuNameModel(_canUseAcceleratedStart, __value, null);
				_factory7 = new NoCurrentBootRuntimeVectorService(_hasCoSession, BoosterX.Core.CpuNameModelHelper2.FormatText(_canUseAcceleratedStart)).GetBootIdentityModel2;
				RunActionString(new string[4] { "AutoCoBackendReady", "CanStartAutoOptimize", "AutoOptimizeToolTip", "AutoCoAvailabilityText" });
			}
		}
	}

	private void RunAction11()
	{
		try
		{
			_isStartupRegistered = new VersionModelHandler(_startupProfileService?.GetText3()).GetVersionModel10();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Failed to read startup apply state", exception);
			_isStartupRegistered = null;
		}
	}

	private CSummitCPUModeManager CreateCSummitCPUModeManager()
	{
		return _runtimeSupport.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode117) => cSummitCPUMode117.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore);
	}

	private string FormatTextBoolean(bool enabled)
	{
		object obj = GetText3();
		if (obj == null)
		{
			if (!_canUseProfileFiles)
			{
				if (_factory9 != null && !_isEnabled6)
				{
					obj = "AmdCoAutoPreparationUnavailable";
				}
				else
				{
					if (!_isEnabled && !HasCoSession)
					{
						return AmdStartupGuardHelper2.FormatTextBoolean(IsAutoRunning, _verifiedComputationFailuModel?.ResumeRequired ?? false, _canUseAcceleratedStart != null, CreateCSummitCPUModeManager(), AutoCoBackendReady);
					}
					if (!IsAutoRunning)
					{
						VerifiedComputationFailuModel verifiedComputationFailuModel = _verifiedComputationFailuModel;
						if (verifiedComputationFailuModel == null || !verifiedComputationFailuModel.ResumeRequired)
						{
							if (!HasCoSession)
							{
								if (_isEnabled6)
								{
									if (!enabled)
									{
										return _hasCoSession.FormatText("AutoCO");
									}
									return FormatText("AutoCO");
								}
								return "AmdCoAutoPreparing";
							}
							if (!(_hasCoSession.GetText2() != "AutoCO"))
							{
								if (!enabled)
								{
									return _hasCoSession.FormatText("AutoCO");
								}
								return FormatText("AutoCO");
							}
							return "AmdCoSessionAlreadyOpen";
						}
						return "AmdCoAutoResumeRequired";
					}
					obj = "AmdActionBusyLocal";
				}
			}
			else
			{
				obj = "AmdCoAutoPreparing";
			}
		}
		return (string)obj;
	}

	private CanResumeModel GetCanResumeModel()
	{
		try
		{
			VerifiedComputationFailuModel verifiedComputationFailuModel = _verifiedComputationFailuModel;
			CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
			NormalizedCoreIndexModelManager _value = __value;
			VersionModelManager2 versionModelManager = new VersionModelManager2();
			versionModelManager.SetFlag(enabled: true);
			versionModelManager.SetAmdAutoCoOption(_verifiedComputationFailuModel?.SearchTier ?? ((AmdAutoCoOption)0));
			versionModelManager.SetText(_factory3());
			versionModelManager.SetCSummitCPUModeManager(CreateCSummitCPUModeManager());
			versionModelManager.SetVersionModel15((!_isEnabled || !HasCoSession) ? VersionModel15.GetInstance() : AutocoResultHelper.ResolveVersionModel15(_hasCoSession, _isEnabled7, _count, null));
			versionModelManager.SetBootIdentityModel2((!HasCoSession) ? GetBootIdentityModel2() : _factory7?.Invoke());
			versionModelManager.SetFlag2(enabled: true);
			return AmdAutoCoRecoveryHelper.ResolveCanResumeModelVerifiedComputationFailuModel(verifiedComputationFailuModel, canUseAcceleratedStart, _value, versionModelManager);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Failed to evaluate Auto CO resume state", exception);
			CanResumeModel canResumeModel = new CanResumeModel();
			canResumeModel.SetText("ResumeEvaluationFailed");
			return canResumeModel;
		}
	}

	private void SetAutoProgressTextStateModel9(StateModel9 stateModel9)
	{
		if (stateModel9 == null || !IsAutoRunning)
		{
			return;
		}
		_legacyMode = stateModel9.GetLegacyMode();
		RunAction7();
		if (stateModel9.GetNullable2().HasValue)
		{
			_autoClockText = _autoElapsedText.Elapsed + stateModel9.GetNullable2().Value;
			RunActionString(new string[1] { "AutoClockText" });
		}
		HashSet<int> _set = (stateModel9.GetReadOnlyList2() ?? Array.Empty<int>()).ToHashSet();
		foreach (IsAutoTestingModel core in Cores)
		{
			core.IsAutoTesting = _set.Contains(core.CoreIndex);
			IReadOnlyDictionary<int, CandidateMode2> readOnlyDictionary = stateModel9.GetReadOnlyDictionary();
			CandidateMode2 value;
			CandidateMode2 candidateMode = ((readOnlyDictionary != null && readOnlyDictionary.TryGetValue(core.CoreIndex, out value)) ? value : CandidateMode2.Candidate);
			IsAutoTestingModel isAutoTestingModel = core;
			string value2;
			if (core.IsAutoTesting)
			{
				value2 = "AmdAutoCoreTesting";
			}
			else
			{
				string text;
				if (candidateMode == CandidateMode2.ClockStretchDetected)
				{
					text = "AmdAutoCoreStretch";
				}
				else
				{
					string text2;
					if (candidateMode == CandidateMode2.PerformanceRegression)
					{
						text2 = "AmdAutoCorePerformanceRegression";
					}
					else
					{
						string text3;
						if (candidateMode == CandidateMode2.StableButNoBenefit)
						{
							text3 = "AmdAutoCoreNoBenefit";
						}
						else
						{
							string text4;
							if (candidateMode == CandidateMode2.Failed)
							{
								text4 = "AmdAutoCoreUnstable";
							}
							else
							{
								IReadOnlyList<int> readOnlyList = stateModel9.GetReadOnlyList3();
								string text5;
								if (readOnlyList != null && readOnlyList.Contains(core.CoreIndex))
								{
									text5 = "AmdAutoCoreFrozen";
								}
								else
								{
									bool flag = (uint)(candidateMode - 1) <= 1u;
									text5 = (flag ? "AmdAutoCoreVerified" : "AmdAutoCoreWaiting");
								}
								text4 = text5;
							}
							text3 = text4;
						}
						text2 = text3;
					}
					text = text2;
				}
				value2 = text;
			}
			isAutoTestingModel.AutoStatus = LocalizationService.GetString(value2);
		}
		if (stateModel9.GetReadOnlyDictionary2() != null)
		{
			CleanupResourcesReadOnlyDictionary(stateModel9.GetReadOnlyDictionary2());
			foreach (IsAutoTestingModel core2 in Cores)
			{
				core2.AutoAppliedCo = (stateModel9.GetReadOnlyDictionary2().TryGetValue($"{core2.CcdIndex}:{core2.CoreWithinCcd}", out var value3) ? new int?(value3) : null);
			}
		}
		if (_isEnabled5)
		{
			return;
		}
		CancellationTokenSource autoPresentationState = _autoPresentationState;
		if (autoPresentationState != null && autoPresentationState.IsCancellationRequested)
		{
			return;
		}
		string text6 = LocalizationService.GetString("AmdCoAutoStage" + stateModel9.GetText());
		if (!string.IsNullOrEmpty(stateModel9.GetText2()))
		{
			text6 = text6 + ": " + LocalizationService.GetString("AmdCoAutoWorkload" + stateModel9.GetText2());
		}
		string @string = LocalizationService.GetString("AmdAutoRunningProgress");
		string arg = text6;
		object obj;
		if (_set.Count <= 1)
		{
			IsAutoTestingModel isAutoTestingModel2 = Cores.FirstOrDefault((IsAutoTestingModel isAutoTestingM56) => isAutoTestingM56.CoreIndex == stateModel9.GetNumber2());
			if (isAutoTestingModel2 != null)
			{
				obj = isAutoTestingModel2.TopologyLabel;
				if (obj != null)
				{
					goto IL_0378;
				}
			}
			obj = "—";
		}
		else
		{
			obj = string.Join(", ", Cores.Where((IsAutoTestingModel isAutoTestingM55) => _set.Contains(isAutoTestingM55.CoreIndex)).Select((IsAutoTestingModel isAutoTestingM118) => isAutoTestingM118.TopologyLabel));
		}
		goto IL_0378;
		IL_0378:
		int? nullable = stateModel9.GetNullable();
		object obj2;
		if (nullable.HasValue)
		{
			obj2 = nullable.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_03aa;
			}
		}
		obj2 = "—";
		goto IL_03aa;
		IL_03aa:
		AutoProgressText = string.Format(@string, arg, obj, obj2);
	}

	internal Task UpdateAsync4()
	{
		if (!_task.IsCompleted)
		{
			return Task.CompletedTask;
		}
		if (AutoExecutionVisible && __value != null)
		{
			return _task = ApplyNormalizedCoreIndexModelManagerAsync(__value);
		}
		return CleanupResourcesAsync5();
	}

	private async Task ApplyNormalizedCoreIndexModelManagerAsync(NormalizedCoreIndexModelManager input)
	{
		IReadOnlyDictionary<int, DateTimeManager5> map = null;
		try
		{
			map = await Task.Run(delegate
			{
				if (_cpuSetTopologyService == null)
				{
					_cpuSetTopologyService = CpuSetTopologyService.Create(input);
				}
				return _cpuSetTopologyService.ResolveReadOnlyDictionary(input);
			});
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AutoCoPresentationTelemetry] Snapshot unavailable", exception);
		}
		ApplyDateTime(DateTime.UtcNow, LibreHardwareService.GetDateTimeManager4(), LibreHardwareService.GetSensorTypeManager(), map);
	}

	internal async Task CleanupResourcesAsync5()
	{
		await _task;
		_cpuSetTopologyService?.Dispose();
		_cpuSetTopologyService = null;
	}

	internal void ApplyDateTime(DateTime timestamp, DateTimeManager4 dateTimeManager4, IReadOnlyList<SensorTypeManager> items, IReadOnlyDictionary<int, DateTimeManager5> map)
	{
		if (AutoExecutionVisible)
		{
			CleanupResourcesDateTime(timestamp, dateTimeManager4, items, map, flag4: false);
		}
	}

	internal void ApplyDateTime2(DateTime timestamp, DateTimeManager4 dateTimeManager4, IReadOnlyList<SensorTypeManager> items)
	{
		CleanupResourcesDateTime(timestamp, dateTimeManager4, items, null, flag4: true);
	}

	private void CleanupResourcesDateTime(DateTime timestamp, DateTimeManager4 dateTimeManager4, IReadOnlyList<SensorTypeManager> items, IReadOnlyDictionary<int, DateTimeManager5> map, bool flag4)
	{
		SubEntry subEntry2 = new SubEntry();
		int num2;
		if (dateTimeManager4 != null && dateTimeManager4.GetUnavailableMode() == BoosterX.Core.UnavailableMode.Success)
		{
			double? num = dateTimeManager4.ResolveDouble(timestamp);
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				num2 = ((valueOrDefault <= 2500.0) ? 1 : 0);
				goto IL_0040;
			}
		}
		num2 = 0;
		goto IL_0040;
		IL_0040:
		bool flag5 = (byte)num2 != 0;
		subEntry2.SensorTypeManagerArray = ((!flag5 || items == null) ? Array.Empty<SensorTypeManager>() : items.Where((SensorTypeManager sensorTypeMana119) => sensorTypeMana119.GetText3() == "Cpu" && sensorTypeMana119.GetSensorType() == SensorType.Clock && sensorTypeMana119.GetText7().StartsWith("Core #", StringComparison.Ordinal)).ToArray());
		bool flag6 = Cores.Count > 0 && Cores.Select((IsAutoTestingModel isAutoTestingM120) => isAutoTestingM120.CoreIndex).OrderBy((int value121) => value121).SequenceEqual(Enumerable.Range(0, Cores.Count)) && Cores.Select((IsAutoTestingModel isAutoTestingM122) => isAutoTestingM122.CcdIndex).Distinct().Count() == 1 && subEntry2.SensorTypeManagerArray.Count((SensorTypeManager sensorTypeMana123) => !sensorTypeMana123.GetText7().Contains("(Effective)")) == Cores.Count && subEntry2.SensorTypeManagerArray.Count((SensorTypeManager sensorTypeMana124) => sensorTypeMana124.GetText7().EndsWith("(Effective)", StringComparison.Ordinal)) == Cores.Count && subEntry2.SensorTypeManagerArray.Select((SensorTypeManager sensorTypeMana125) => sensorTypeMana125.GetText()).Distinct().Count() == 1;
		SensorTypeManager[] source = ((!flag5 || items == null) ? Array.Empty<SensorTypeManager>() : items.Where((SensorTypeManager sensorTypeMana126) => sensorTypeMana126.GetText3() == "Cpu" && sensorTypeMana126.GetSensorType() == SensorType.Temperature).ToArray());
		using IEnumerator<IsAutoTestingModel> enumerator = Cores.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SubEntry subEntry = subEntry2;
			IsAutoTestingModel isAutoTestingModel = enumerator.Current;
			if (!flag4 && AutoPresentationState == (AutoPresentationState)4 && _isCurrentCoKnown.TryGetValue($"{isAutoTestingModel.CcdIndex}:{isAutoTestingModel.CoreWithinCcd}", out var value133))
			{
				isAutoTestingModel.AutoAppliedCo = value133;
			}
			string text = $"Core #{isAutoTestingModel.CoreIndex + 1}";
			DateTimeManager5 value134 = null;
			map?.TryGetValue(isAutoTestingModel.CoreIndex, out value134);
			int num3;
			float? obj;
			if (value134 != null && timestamp >= value134.GetDateTime())
			{
				num3 = (((timestamp - value134.GetDateTime()).TotalMilliseconds <= 2500.0) ? 1 : 0);
				if (num3 != 0)
				{
					obj = value134.GetNullable5();
					goto IL_0353;
				}
			}
			else
			{
				num3 = 0;
			}
			obj = null;
			goto IL_0353;
			IL_0353:
			float? num4 = obj;
			float? num5 = ((num3 != 0) ? value134.GetNullable() : null);
			float? amount = null;
			NormalizedCoreIndexModelManager _value = __value;
			if (_value != null && _value.GetFlag())
			{
				NormalizedCoreIndexModel normalizedCoreIndexModel = __value.GetReadOnlyList().FirstOrDefault((NormalizedCoreIndexModel normalizedCore8) => normalizedCore8.NormalizedCoreIndex == isAutoTestingModel.CoreIndex);
				uint[] values = normalizedCoreIndexModel?.LogicalProcessors.Where((GroupModel groupModel127) => groupModel127.ApicId.HasValue).Select((GroupModel groupModel128) => groupModel128.ApicId.Value).ToArray();
				uint[] array = values;
				if (array != null && array.Length != 0 && values.Length == normalizedCoreIndexModel.LogicalProcessors.Count && values.Distinct().Count() == values.Length)
				{
					SensorTypeManager[] array2 = source.Where((SensorTypeManager sensorTypeMana200) => sensorTypeMana200.GetReadOnlyList2().Any(((IEnumerable<uint>)values).Contains<uint>)).ToArray();
					if (array2.Length == 1 && array2[0].GetReadOnlyList2().OrderBy((uint value129) => value129).SequenceEqual(values.OrderBy((uint value130) => value130)))
					{
						amount = array2[0].GetNullable();
					}
					if (flag4)
					{
						SensorTypeManager[] source2 = subEntry.SensorTypeManagerArray.Where((SensorTypeManager sensorTypeMana201) => sensorTypeMana201.GetReadOnlyList2().OrderBy((uint value131) => value131).SequenceEqual(values.OrderBy((uint value132) => value132))).ToArray();
						SensorTypeManager[] array3 = source2.Where((SensorTypeManager sensorTypeMana133) => !sensorTypeMana133.GetText7().Contains("(Effective)")).ToArray();
						SensorTypeManager[] array4 = source2.Where((SensorTypeManager sensorTypeMana134) => sensorTypeMana134.GetText7().EndsWith("(Effective)", StringComparison.Ordinal)).ToArray();
						num4 = ((array3.Length == 1) ? array3[0].GetNullable() : null);
						num5 = ((array4.Length == 1) ? array4[0].GetNullable() : null);
					}
				}
			}
			if (!amount.HasValue && flag6)
			{
				SensorTypeManager[] array5 = source.Where((SensorTypeManager sensorTypeMana60) => sensorTypeMana60.GetText() == subEntry.SensorTypeManagerArray[0].GetText() && sensorTypeMana60.GetReadOnlyList2().Count == 0 && sensorTypeMana60.GetText7() == text).ToArray();
				if (array5.Length == 1)
				{
					amount = array5[0].GetNullable();
				}
			}
			bool flag7;
			if (amount.HasValue)
			{
				float valueOrDefault2 = amount.GetValueOrDefault();
				if (valueOrDefault2 > 0f && valueOrDefault2 <= 150f)
				{
					flag7 = false;
					goto IL_0623;
				}
			}
			flag7 = true;
			goto IL_0623;
			IL_0623:
			if (flag7 || float.IsNaN(amount.GetValueOrDefault()))
			{
				amount = null;
			}
			IsAutoTestingModel isAutoTestingModel2;
			object monitorEffectiveClock;
			if (flag4)
			{
				if (flag6)
				{
					SensorTypeManager[] array6 = subEntry.SensorTypeManagerArray.Where((SensorTypeManager sensorTypeMana61) => sensorTypeMana61.GetReadOnlyList2().Count == 0 && sensorTypeMana61.GetText7() == text).ToArray();
					SensorTypeManager[] array7 = subEntry.SensorTypeManagerArray.Where((SensorTypeManager sensorTypeMana62) => sensorTypeMana62.GetReadOnlyList2().Count == 0 && sensorTypeMana62.GetText7() == text + " (Effective)").ToArray();
					float? num6 = num4;
					if (!num6.HasValue)
					{
						num4 = ((array6.Length == 1) ? array6[0].GetNullable() : null);
					}
					num6 = num5;
					if (!num6.HasValue)
					{
						num5 = ((array7.Length == 1) ? array7[0].GetNullable() : null);
					}
				}
				isAutoTestingModel.MonitorTemperature = (amount.HasValue ? (amount.Value.ToString("F1") + " °C") : "—");
				isAutoTestingModel2 = isAutoTestingModel;
				if (num5.HasValue)
				{
					float valueOrDefault2 = num5.GetValueOrDefault();
					if (valueOrDefault2 >= 0f && !(valueOrDefault2 >= 10000f))
					{
						monitorEffectiveClock = (num5.Value / 1000f).ToString("F2") + " GHz";
						goto IL_078e;
					}
				}
				monitorEffectiveClock = "—";
				goto IL_078e;
			}
			isAutoTestingModel.ApplyDateTime(timestamp, amount, num5, num4);
			continue;
			IL_078e:
			isAutoTestingModel2.MonitorEffectiveClock = (string)monitorEffectiveClock;
			IsAutoTestingModel isAutoTestingModel3 = isAutoTestingModel;
			object monitorCoreClock;
			if (num4.HasValue)
			{
				float valueOrDefault2 = num4.GetValueOrDefault();
				if (valueOrDefault2 > 0f && !(valueOrDefault2 >= 10000f))
				{
					monitorCoreClock = (num4.Value / 1000f).ToString("F2") + " GHz";
					goto IL_07ea;
				}
			}
			monitorCoreClock = "—";
			goto IL_07ea;
			IL_07ea:
			isAutoTestingModel3.MonitorCoreClock = (string)monitorCoreClock;
		}
	}

	private void CleanupResources3()
	{
		foreach (IsAutoTestingModel core in Cores)
		{
			core.ResetState();
		}
	}

	private void CleanupResourcesReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		_selectedCoMode = true;
		try
		{
			foreach (IsAutoTestingModel core in Cores)
			{
				core.EditorValue = (map.TryGetValue($"{core.CcdIndex}:{core.CoreWithinCcd}", out var value) ? new int?(value) : null);
			}
		}
		finally
		{
			_selectedCoMode = false;
		}
	}

	private string FormatTextCoresModel(CoresModel coresModel)
	{
		if (coresModel == null)
		{
			return LocalizationService.GetString("AmdPboProductAutoResultFailed");
		}
		if (coresModel.GetRestoreStatus() == (RestoreStatus)2)
		{
			return LocalizationService.GetString("AmdCoAutoStoppedRestored");
		}
		if (coresModel.GetRestoreStatus() == (RestoreStatus)3)
		{
			return string.Format(LocalizationService.GetString("AmdCoAutoRestoreUncertain"), coresModel.GetText(), coresModel.GetText2());
		}
		if (coresModel.State == NotStartedMode.Cancelled)
		{
			return LocalizationService.GetString("AmdCoAutoInterrupted");
		}
		if (coresModel.State == NotStartedMode.Completed && coresModel.GetVersionModel17()?.Confidence == "FunctionalSmokeOnly")
		{
			return string.Format(LocalizationService.GetString("AmdCoAutoSmokeCompleted"), FormatTextReadOnlyDictionary(coresModel.GetReadOnlyDictionary()));
		}
		if (coresModel.State != NotStartedMode.Completed)
		{
			string text = coresModel.GetText3();
			if (text != null && text.IndexOf("telemetry", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return LocalizationService.GetString("AmdCoAutoStoppedTelemetry");
			}
			return string.Format(LocalizationService.GetString("AmdPboProductAutoResultStopped"), coresModel.State, coresModel.GetText3() ?? "—");
		}
		string text2 = ((coresModel.GetCandidateMode2() == CandidateMode2.VectorValidated) ? string.Format(LocalizationService.GetString("AmdPboProductAutoResultCompleted"), FormatTextReadOnlyDictionary(coresModel.GetReadOnlyDictionary())) : (LocalizationService.GetString("AmdAutoFastPreliminary") + Environment.NewLine + FormatTextReadOnlyDictionary(coresModel.GetReadOnlyDictionary())));
		if (coresModel.GetVersionModel17()?.Confidence == "FastPreliminary")
		{
			text2 = text2 + Environment.NewLine + LocalizationService.GetString("AmdAutoFastPreliminary");
		}
		VersionModel17 versionModel = coresModel.GetVersionModel17();
		ParentModel value = default(ParentModel);
		if (versionModel != null && (versionModel.ExtensionData?.TryGetValue("AutoCoConfiguration", out value)).GetValueOrDefault())
		{
			AlgorithmVersionModel algorithmVersionModel = value.Compute3<AlgorithmVersionModel>();
			text2 = text2 + Environment.NewLine + string.Format(LocalizationService.GetString("AmdAutoResultDetails"), LocalizationService.GetString("AmdAutoMode" + algorithmVersionModel.Mode), coresModel.GetVersionModel17().ExtensionData["AutoCoDurationSeconds"]?.Compute3<double>().ToString("F0"));
		}
		return text2;
	}

	private BootIdentityModel2 GetBootIdentityModel2()
	{
		return new BootIdentityModel2
		{
			BootIdentity = _factory3(),
			CpuKey = ((_canUseAcceleratedStart == null) ? null : BoosterX.Core.CpuNameModelHelper2.FormatText(_canUseAcceleratedStart)),
			Source = (IsCurrentCoKnown ? BoosterX.UI.UnavailableMode.D5Readback : BoosterX.UI.UnavailableMode.Unavailable),
			Values = _isCurrentCoKnown.ToDictionary((KeyValuePair<string, int> keyValuePair135) => keyValuePair135.Key, (KeyValuePair<string, int> keyValuePair136) => keyValuePair136.Value)
		};
	}

	private static string FormatTextTimeSpan(TimeSpan timeout)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Ceiling(timeout.TotalSeconds));
		return $"{(int)timeSpan.TotalHours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
	}

	private void ApplyAlgorithmVersionModel(AlgorithmVersionModel algorithmVersionModel)
	{
		_autoClockText = ((algorithmVersionModel == null) ? TimeSpan.Zero : TimeSpan.FromMinutes(Math.Ceiling(algorithmVersionModel.ResolveValueTuple(Cores.Count, __value).Item2)));
		_timer?.Stop();
		_autoElapsedText.Restart();
		_timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(1.0)
		};
		_timer.Tick += OnTick;
		_timer.Start();
		RunActionString(new string[2] { "AutoElapsedText", "AutoClockText" });
	}

	private void RunAction12()
	{
		_timer?.Stop();
		_autoElapsedText.Stop();
		_autoClockText = TimeSpan.Zero;
		RunActionString(new string[2] { "AutoElapsedText", "AutoClockText" });
	}

	private void CleanupResources4()
	{
		foreach (IsAutoTestingModel core in Cores)
		{
			core.IsAutoTesting = false;
		}
		RunAction12();
		SessionIdModel sessionIdModel = _hasCoSession.GetSessionIdModel();
		object obj;
		if (HasCoSession && _hasCoSession.GetText2() == "AutoCO")
		{
			CoresModel coresModel = _coresModel;
			if (coresModel != null)
			{
				obj = coresModel.State.ToString();
				if (obj != null)
				{
					goto IL_008f;
				}
			}
			obj = "Failed";
			goto IL_008f;
		}
		goto IL_009a;
		IL_01cf:
		object obj2;
		string text;
		((object[])obj2)[4] = text;
		((object[])obj2)[5] = "; ";
		string arg;
		((object[])obj2)[6] = $"last_candidate={_coresModel?.GetNullable2()}; actual_vector={arg}; ";
		((object[])obj2)[7] = $"parameter_writes={sessionIdModel?.ParameterWrites}; combined_attempted={_coresModel?.GetFlag3() ?? false}; combined_validated={_coresModel?.GetFlag4() ?? false}; ";
		object arg2 = HasCoSession;
		CoresModel coresModel2 = _coresModel;
		object obj3;
		if (coresModel2 != null)
		{
			bool? nullable = coresModel2.GetNullable();
			if (nullable.HasValue)
			{
				obj3 = nullable.GetValueOrDefault().ToString();
				if (obj3 != null)
				{
					goto IL_02ac;
				}
			}
		}
		obj3 = "Unknown";
		goto IL_02ac;
		IL_0349:
		object obj4;
		((object[])obj2)[10] = $"profile={obj4}; validation_scope={_coresModel?.GetAmdWindowsValidationScope()}; elapsed_s={_autoElapsedText.Elapsed.TotalSeconds:F1}";
		AppLogger.Info(string.Concat((string[])obj2));
		return;
		IL_01a8:
		object obj5;
		((object[])obj2)[2] = obj5;
		((object[])obj2)[3] = "; reason=";
		CoresModel coresModel3 = _coresModel;
		if (coresModel3 != null)
		{
			text = coresModel3.GetText3();
			if (text != null)
			{
				goto IL_01cf;
			}
		}
		text = AutoResultText;
		goto IL_01cf;
		IL_02ac:
		((object[])obj2)[8] = $"session_running=False; co_session_open={arg2}; vector_differs_from_pre_session={obj3}; ";
		((object[])obj2)[9] = $"restore={_coresModel?.GetRestoreStatus()}; ResumeEligible={_hasCoSession.Validate2()}; RebootRequired={(sessionIdModel != null && sessionIdModel.RebootRequired) || (_coresModel?.GetFlag6() ?? false)}; ";
		CoresModel coresModel4 = _coresModel;
		if (coresModel4 != null)
		{
			VersionModel17 versionModel = coresModel4.GetVersionModel17();
			if (versionModel != null)
			{
				obj4 = versionModel.Confidence;
				if (obj4 != null)
				{
					goto IL_0349;
				}
			}
		}
		obj4 = "NotCreated";
		goto IL_0349;
		IL_0120:
		object obj6;
		arg = (string)obj6;
		obj2 = new string[11]
		{
			$"[AmdAutoCo] phase=Terminal; runtime_session={sessionIdModel?.SessionId}; session={_coresModel?.GetGuid()}; ",
			"outcome=",
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null,
			null
		};
		CoresModel coresModel5 = _coresModel;
		if (coresModel5 != null)
		{
			obj5 = coresModel5.State.ToString();
			if (obj5 != null)
			{
				goto IL_01a8;
			}
		}
		obj5 = "Failed";
		goto IL_01a8;
		IL_008f:
		RunAction5("AutoCo" + (string)obj);
		goto IL_009a;
		IL_009a:
		try
		{
			Validate4();
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdAutoCo] Failed to archive stopped run; recovery marker preserved", exception);
		}
		AutoProgressText = null;
		CoresModel coresModel6 = _coresModel;
		string value = ((coresModel6 != null && coresModel6.GetFlag3()) ? "AmdCoAutoCombinedRan" : "AmdCoAutoCombinedSkipped");
		AutoResultText = (AutoResultText ?? LocalizationService.GetString("AmdPboProductAutoResultFailed")) + " " + LocalizationService.GetString(value);
		CoresModel coresModel7 = _coresModel;
		if (coresModel7 != null)
		{
			obj6 = coresModel7.GetText6();
			if (obj6 != null)
			{
				goto IL_0120;
			}
		}
		obj6 = "Unknown";
		goto IL_0120;
	}

	private static string FormatTextValueModel10(IEnumerable<ValueModel10> items)
	{
		string[] array = items.Select((ValueModel10 valueModel10137) => (!valueModel10137.GetFlag()) ? string.Format(LocalizationService.GetString("AmdPboProductProfileApplySkipped"), AmdStartupGuardHelper2.FormatTextAmdPboControl(valueModel10137.GetAmdPboControl()), LocalizationService.GetString(valueModel10137.GetText())) : $"{AmdStartupGuardHelper2.FormatTextAmdPboControl(valueModel10137.GetAmdPboControl())}={valueModel10137.Value}").ToArray();
		if (array.Length != 0)
		{
			return string.Join("; ", array);
		}
		return "—";
	}

	internal string GetText10()
	{
		return JsonConvert.FormatText13(new
		{
			SchemaVersion = 1,
			CapturedUtc = DateTime.UtcNow,
			Cpu = new
			{
				Family = _canUseAcceleratedStart?.GetNullable(),
				Model = _canUseAcceleratedStart?.GetNullable2(),
				Stepping = _canUseAcceleratedStart?.GetNullable3(),
				PackageType = _canUseAcceleratedStart?.GetNullable4(),
				Class = _canUseAcceleratedStart?.GetCSummitCPUMode2().ToString(),
				IsX3D = _canUseAcceleratedStart?.GetFlag5(),
				Protocol = _canUseAcceleratedStart?.GetText3(),
				SmuVersion = _canUseAcceleratedStart?.GetUInt32Manager()?.GetNullable6(),
				CapabilityReply = _canUseAcceleratedStart?.GetUInt32Manager()?.GetNullable9(),
				PmTableVersion = _canUseAcceleratedStart?.GetUInt32Manager()?.GetNullable10()
			},
			Metadata = new
			{
				ProviderVersion = _canUseAcceleratedStart?.GetUInt32Manager2()?.GetNullable(),
				Capabilities = _canUseAcceleratedStart?.GetUInt32Manager2()?.GetReadOnlyList3()
			},
			Features = AmdPboProductBlockBusyHelper.ResolveControlModel2(_canUseAcceleratedStart, _runtimeSupport, _canUseAcceleratedStart?.GetReasonModel14()?.GetNullable8() ?? _canUseAcceleratedStart?.GetUInt32Manager()?.GetNullable13(), flag3: false, null),
			Topology = __value?.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore138) => new
			{
				NormalizedCoreIndex = normalizedCore138.NormalizedCoreIndex,
				CcdIndex = normalizedCore138.CcdIndex,
				CoreIndexWithinCcd = normalizedCore138.CoreIndexWithinCcd,
				SmuCoreSelector = normalizedCore138.SmuCoreSelector,
				SelectorEvidence = normalizedCore138.SelectorEvidence,
				Logical = normalizedCore138.LogicalProcessors.Select((GroupModel groupModel139) => new { groupModel139.Group, groupModel139.Index, groupModel139.ApicId, groupModel139.ApicSmtShift, groupModel139.ApicSource }).ToArray()
			}).ToArray(),
			CurrentCo = _isCurrentCoKnown,
			Mode = ((AmdAutoCoPreset)(((int?)GetAlgorithmVersionModel()?.Mode) ?? SelectedAutoMode)).ToString(),
			ValidationContract = 7,
			Algorithm = "AdaptiveVectorDescent-2",
			Preparation = new
			{
				Ready = _isEnabled6,
				Busy = _canUseProfileFiles,
				Detail = _coPreparationText
			},
			Result = new
			{
				State = _coresModel?.State.ToString(),
				Failure = _coresModel?.GetText3(),
				AppliedVectorFingerprint = _coresModel?.GetText6(),
				RestoreStatus = _coresModel?.GetRestoreStatus(),
				RebootRequired = _coresModel?.GetFlag6(),
				CombinedValidated = _coresModel?.GetFlag4(),
				ValidationScope = _coresModel?.GetAmdWindowsValidationScope()
			},
			Recovery = new
			{
				ResumeRequired = _verifiedComputationFailuModel?.ResumeRequired,
				SessionOpen = HasCoSession
			},
			FirmwarePersistence = "SeparateEvidenceRequired",
			LogsExplicitlyDisabled = (AppSettings.Stored.GetWriteLogs() == false)
		}, (JsonSerializerResult3)1);
	}

	private void RunAction13()
	{
		VersionModel17 profileQualifiedDesiredSummary = _profileQualifiedDesiredSummary;
		ReasonModel16 reasonModel = GetReasonModel16();
		IReadOnlyList<CSummitCPUModeManager> runtimeSupport = _runtimeSupport;
		VerifiedComputationFailuModel verifiedComputationFailuModel = _verifiedComputationFailuModel;
		_startupEligibilityText = AmdStartupGuardHelper.ResolveReasonModel12(profileQualifiedDesiredSummary, reasonModel, runtimeSupport, (verifiedComputationFailuModel != null && verifiedComputationFailuModel.ResumeRequired) || IsAutoRunning);
		_reasonModel25 = AmdStartupGuardHelper2.ResolveReasonModel25(_profileQualifiedDesiredSummary);
		RunActionString(new string[21]
		{
			"CanApplyAtStartup", "IsStartupRegistered", "CanToggleStartupApply", "CanEmergencyDisableStartup", "CanResetStartupLock", "StartupActionText", "StartupStatus", "StartupEligibilityText", "CanSaveToBios", "CanPrepareBiosPreview",
			"BiosStatus", "BiosReadbackStatus", "CoApplyStatusText", "ProfileQualifiedDesiredSummary", "HasProfileQualifiedDesiredSummary", "CanApplyLoadedProfileTemporarily", "CanStartAutoOptimize", "AutoOptimizeToolTip", "AutoCoAvailabilityText", "CanResume",
			"ResumeToolTip"
		});
		RunActionString(new string[2] { "CanUseProfileFiles", "CanSaveAutoCoResult" });
	}

	private void SetQualificationCore()
	{
		Controls.Clear();
		DeveloperCapabilities.Clear();
		foreach (CSummitCPUModeManager item in _runtimeSupport)
		{
			DeveloperCapabilities.Add(string.Format("{0}: {1}; command={2}; protocol={3}; telemetry={4}; runtime={5}; product={6}; auto={7}; BIOS={8}", item.GetAmdPboControl(), item.GetRsmuMode(), item.GetNullable2().HasValue ? $"0x{item.GetNullable2():X2}" : "—", item.GetFlag(), item.GetFlag5(), item.GetFlag2(), item.GetFlag6(), item.GetFlag7(), item.GetFlag9()));
		}
		IReadOnlyList<CSummitCPUModeManager> runtimeSupport = _runtimeSupport;
		UnknownNoReliableReaderServiceManager _value = __value2;
		VersionModel17 profileQualifiedDesiredSummary = _profileQualifiedDesiredSummary;
		Dictionary<AmdPboControl, int> dictionary;
		if (profileQualifiedDesiredSummary != null)
		{
			dictionary = profileQualifiedDesiredSummary.Controls;
			if (dictionary != null)
			{
				goto IL_0136;
			}
		}
		dictionary = new Dictionary<AmdPboControl, int>();
		goto IL_0136;
		IL_026b:
		int num;
		AmdWindowsValidationScope amdWindowsValidationScope = (AmdWindowsValidationScope)num;
		NormalizedCoreIndexModelManager _value2 = __value;
		object obj;
		if (_value2 != null)
		{
			obj = _value2.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_0288;
			}
		}
		obj = Array.Empty<NormalizedCoreIndexModel>();
		goto IL_0288;
		IL_02fa:
		object obj2;
		bool showCcd;
		int minimum;
		int maximum;
		Dictionary<string, int?> dictionary2;
		foreach (NormalizedCoreIndexModel item2 in ((IEnumerable<NormalizedCoreIndexModel>)obj2).OrderBy((NormalizedCoreIndexModel normalizedCore144) => normalizedCore144.CcdIndex).ThenBy((NormalizedCoreIndexModel normalizedCore145) => normalizedCore145.CoreIndexWithinCcd))
		{
			string key = $"{item2.CcdIndex}:{item2.CoreIndexWithinCcd}";
			int? value;
			IsAutoTestingModel obj3 = new IsAutoTestingModel
			{
				CoreIndex = item2.NormalizedCoreIndex,
				ShowCcd = showCcd,
				CcdIndex = item2.CcdIndex,
				CoreWithinCcd = item2.CoreIndexWithinCcd,
				SmuCoreSelector = item2.SmuCoreSelector,
				Minimum = minimum,
				Maximum = maximum,
				Step = (int)(GetMinimumModel2()?.Step ?? 1L),
				EditorValue = (dictionary2.TryGetValue(key, out value) ? value : null)
			};
			UnknownNoReliableReaderServiceManager _value3 = __value2;
			object sessionValue;
			if (_value3 == null || !_value3.GetReadOnlyDictionary().TryGetValue(key, out var value2))
			{
				UnknownNoReliableReaderServiceManager _value4 = __value2;
				sessionValue = ((_value4 != null && _value4.GetReadOnlyDictionary().TryGetValue("all", out var value3)) ? value3.ToString() : LocalizationService.GetString("AmdPboProductNotApplied"));
			}
			else
			{
				sessionValue = value2.ToString();
			}
			obj3.SessionValue = (string)sessionValue;
			obj3.ValidationState = LocalizationService.GetString(AmdStartupGuardHelper2.FormatTextAmdWindowsValidationScope(amdWindowsValidationScope));
			IsAutoTestingModel isAutoTestingModel = obj3;
			isAutoTestingModel.SetAction(delegate
			{
				SetAutoResultText(enabled: true);
				RunActionString(new string[2] { "CanSaveToBios", "BiosStatus" });
			});
			Cores.Add(isAutoTestingModel);
		}
		int? count;
		QualificationCore = Cores.FirstOrDefault((IsAutoTestingModel isAutoTestingM196) => isAutoTestingM196.CoreIndex == count) ?? Cores.FirstOrDefault();
		if (dictionary2.Count == 0)
		{
			RunAction14();
		}
		OnPropertyChanged("EstimatedDuration");
		return;
		IL_0288:
		showCcd = ((IEnumerable<NormalizedCoreIndexModel>)obj).Where((NormalizedCoreIndexModel normalizedCore142) => normalizedCore142.CcdIndex.HasValue).Select((NormalizedCoreIndexModel normalizedCore143) => normalizedCore143.CcdIndex).Distinct()
			.Count() > 1;
		NormalizedCoreIndexModelManager _value5 = __value;
		if (_value5 != null)
		{
			obj2 = _value5.GetReadOnlyList();
			if (obj2 != null)
			{
				goto IL_02fa;
			}
		}
		obj2 = Array.Empty<NormalizedCoreIndexModel>();
		goto IL_02fa;
		IL_0136:
		foreach (ToolTipModel item3 in AmdStartupGuardHelper2.ResolveToolTipModel(runtimeSupport, _value, dictionary))
		{
			Controls.Add(item3);
		}
		dictionary2 = Cores.ToDictionary((IsAutoTestingModel isAutoTestingM140) => $"{isAutoTestingM140.CcdIndex}:{isAutoTestingM140.CoreWithinCcd}", (IsAutoTestingModel isAutoTestingM141) => isAutoTestingM141.EditorValue);
		count = QualificationCore?.CoreIndex;
		Cores.Clear();
		minimum = (int)(GetMinimumModel2()?.Minimum ?? 0L);
		maximum = (int)(GetMinimumModel2()?.Maximum ?? 0L);
		VersionModel17 profileQualifiedDesiredSummary2 = _profileQualifiedDesiredSummary;
		if (profileQualifiedDesiredSummary2 == null || profileQualifiedDesiredSummary2.Source != AmdTuningProfileSource.Imported)
		{
			ReasonModel16 reasonModel = GetReasonModel16();
			if (reasonModel != null && reasonModel.GetFlag())
			{
				num = (int)(_profileQualifiedDesiredSummary?.ValidationScope ?? AmdWindowsValidationScope.NeedsValidation);
				goto IL_026b;
			}
		}
		num = 0;
		goto IL_026b;
	}

	private string GetText11()
	{
		string text = AutoCoPreviousHelper.FormatText(__value, _factory3(), _canUsePreviousValidatedStart, default(CancellationToken));
		if (text == null || text != _text7)
		{
			throw new InvalidOperationException("AutoCoConditionsChangedReprepareRequired");
		}
		return text;
	}

	internal void CleanupResourcesCpuIdentityModel(CpuIdentityModel cpuIdentityModel, SessionIdModel sessionIdModel)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.AmdCpuTopologySnapshot = this;
		closure0.SessionIdModel = sessionIdModel;
		string text = (_text3 = _factory3());
		NormalizedCoreIndexModelManager _value = __value;
		object obj;
		if (_value != null)
		{
			obj = _value.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_0043;
			}
		}
		obj = Array.Empty<NormalizedCoreIndexModel>();
		goto IL_0043;
		IL_02b7:
		object obj2;
		_text6 = (string)obj2;
		bool flag;
		Dictionary<string, int> dictionary;
		_isCurrentCoKnown = (flag ? dictionary : new Dictionary<string, int>());
		string text2;
		SetText(flag ? text2 : "Unknown");
		bool flag2 = HasPendingCoEdits || _isEnabled3;
		_selectedCoMode = true;
		try
		{
			foreach (IsAutoTestingModel core in Cores)
			{
				string key = $"{core.CcdIndex}:{core.CoreWithinCcd}";
				int? editorValue = (flag ? new int?(dictionary[key]) : null);
				string text3;
				if (editorValue.HasValue)
				{
					text3 = editorValue.GetValueOrDefault().ToString();
					if (text3 != null)
					{
						goto IL_0383;
					}
				}
				text3 = LocalizationService.GetString("AmdPboUnavailable");
				goto IL_0383;
				IL_0383:
				core.SessionValue = text3;
				if (!flag2)
				{
					core.EditorValue = editorValue;
				}
			}
			if (!flag2)
			{
				RunAction14();
			}
		}
		finally
		{
			_selectedCoMode = false;
		}
		if (_hasPendingCoEdits && Validate5())
		{
			_hasPendingCoEdits = false;
		}
		RunActionString(new string[3] { "IsCurrentCoKnown", "CurrentCoStateText", "HasPendingCoEdits" });
		RunActionString(new string[1] { "CoRangeDescription" });
		string text4;
		AppLogger.Info(string.Format("[AmdCoCurrentState] source={0}; expected_cores={1}; observed_cores={2}; complete={3}; mode={4}; vector={5}; preserved_edits={6}; reason={7}", GetText(), closure0.Entries.Length, cpuIdentityModel?.CoresSucceeded ?? 0, flag, (flag && dictionary.Values.Distinct().Count() == 1) ? "AllCore" : (flag ? "PerCore" : "Unknown"), FormatTextReadOnlyDictionary(_isCurrentCoKnown), flag2, text4 ?? "Valid"));
		return;
		IL_0043:
		closure0.Entries = ((IEnumerable<NormalizedCoreIndexModel>)obj).Select((NormalizedCoreIndexModel normalizedCore146) => $"{normalizedCore146.CcdIndex}:{normalizedCore146.CoreIndexWithinCcd}").ToArray();
		closure0.IsEnabled = closure0.Entries.Length != 0 && closure0.Entries.Distinct().Count() == closure0.Entries.Length && __value.GetReadOnlyList().All((NormalizedCoreIndexModel normalizedCore147) => AmdCoD5ReadOnlyService.TryGetValue(normalizedCore147, out var _, out var _));
		text4 = (closure0.IsEnabled ? BoosterX.Core.CpuNameModelHelper.FormatTextCpuIdentityModel(cpuIdentityModel, _canUseAcceleratedStart, __value, text, DateTime.UtcNow) : "TopologyIncomplete");
		dictionary = ((text4 == null) ? BoosterX.Core.CpuNameModelHelper.ResolveDictionary(cpuIdentityModel) : null);
		text2 = "RSMU/0xD5";
		bool flag3;
		if (flag3 = dictionary == null && (cpuIdentityModel == null || cpuIdentityModel.Cores.Count == 0))
		{
			bool flag4;
			switch (cpuIdentityModel?.Failure)
			{
			default:
				flag4 = false;
				break;
			case "RuntimeTargetChanged":
			case "BootIdentityChangedDuringRead":
			case "UnsupportedCpu":
			case "QualificationTargetMismatch":
				flag4 = true;
				break;
			}
			flag3 = !flag4;
		}
		if (flag3 && closure0.SessionIdModel != null && AmdPboRecoveryHelper.Matches(text) && closure0.SessionIdModel.BootIdentity == text && closure0.SessionIdModel.CpuKey == BoosterX.Core.CpuNameModelHelper2.FormatText(_canUseAcceleratedStart) && closure0.SessionIdModel.ExactCpuIdentity == BoosterX.Core.CpuNameModelHelper.FormatText(_canUseAcceleratedStart) && closure0.SessionIdModel.TopologyIdentity == BoosterX.Core.CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(__value) && !closure0.SessionIdModel.RebootRequired && !closure0.SessionIdModel.PendingTransactionId.HasValue && closure0.IsValidReadOnlyDictionary(closure0.SessionIdModel.VerifiedValues) && closure0.IsValidReadOnlyDictionary(closure0.SessionIdModel.AcceptedValues) && closure0.SessionIdModel.VerifiedValues.All((KeyValuePair<string, int> keyValuePair18) => closure0.SessionIdModel.AcceptedValues[keyValuePair18.Key] == keyValuePair18.Value))
		{
			dictionary = new Dictionary<string, int>(closure0.SessionIdModel.VerifiedValues);
			text2 = "DurableSameBootAcceptedState";
		}
		flag = closure0.IsValidReadOnlyDictionary(dictionary);
		if (!flag)
		{
			if (cpuIdentityModel != null)
			{
				obj2 = cpuIdentityModel.Failure;
				if (obj2 != null)
				{
					goto IL_02b7;
				}
			}
			obj2 = text4 ?? "IncompleteCurrentVector";
		}
		else
		{
			obj2 = null;
		}
		goto IL_02b7;
	}

	internal void RunAction14()
	{
		bool flag = Cores.Count > 0 && Cores.All((IsAutoTestingModel isAutoTestingM148) => isAutoTestingM148.EditorValue.HasValue) && Cores.Select((IsAutoTestingModel isAutoTestingM149) => isAutoTestingM149.EditorValue).Distinct().Count() == 1;
		_selectedCoMode2 = ((!flag) ? 1 : 0);
		_allCoreValue = (flag ? Cores[0].EditorValue : null);
		RunActionString(new string[3] { "SelectedCoMode", "AllCoreValue", "CanEditCurveOptimizer" });
	}

	private bool Validate5()
	{
		if (IsCurrentCoKnown && _isCurrentCoKnown.Count == Cores.Count)
		{
			return Cores.All(IsValidIsAutoTestingModel);
		}
		return false;
	}

	internal IReadOnlyDictionary<string, int> GetReadOnlyDictionary2()
	{
		if (!HasPendingCoEdits)
		{
			return new Dictionary<string, int>();
		}
		if (SelectedCoMode == 0)
		{
			if (!AllCoreValue.HasValue)
			{
				return null;
			}
			return new Dictionary<string, int> { ["all"] = AllCoreValue.Value };
		}
		if (Cores.Count != 0 && !Cores.Any((IsAutoTestingModel isAutoTestingM150) => !isAutoTestingM150.EditorValue.HasValue || !isAutoTestingM150.SelectorQualified))
		{
			return Cores.ToDictionary((IsAutoTestingModel isAutoTestingM151) => $"{isAutoTestingM151.CcdIndex}:{isAutoTestingM151.CoreWithinCcd}", (IsAutoTestingModel isAutoTestingM152) => isAutoTestingM152.EditorValue.Value);
		}
		return null;
	}

	internal bool IsValidReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		if (map != null && !IsRefreshing && !_canUseProfileFiles && !IsAutoRunning && !HasCoSession && !GetFunc2()())
		{
			if (map.Count != 0)
			{
				if (_factory8 != null)
				{
					IReadOnlyList<ControlModelManager> readOnlyList = MixedCoVectorHelper.ResolveControlModelManager(_canUseAcceleratedStart, __value, map);
					if (readOnlyList != null && readOnlyList.Count > 0)
					{
						return readOnlyList.All((ControlModelManager controlModelMa153) => controlModelMa153.GetFlag() && controlModelMa153.GetFlag2());
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal void RunAction15()
	{
		if (_readOnlyDictionary == null)
		{
			_readOnlyDictionary = new ReadOnlyDictionary<string, int>(_isCurrentCoKnown.ToDictionary((KeyValuePair<string, int> keyValuePair154) => keyValuePair154.Key, (KeyValuePair<string, int> keyValuePair155) => keyValuePair155.Value));
			_text2 = GetText12();
			_text4 = _text3;
		}
	}

	private string GetText12()
	{
		return BoosterX.Core.CpuNameModelHelper.FormatText(_canUseAcceleratedStart) + "|" + BoosterX.Core.CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(__value);
	}

	internal bool Validate6()
	{
		IReadOnlyDictionary<string, int> readOnlyDictionary = _readOnlyDictionary;
		if (readOnlyDictionary == null)
		{
			return false;
		}
		return readOnlyDictionary.Count > 0;
	}

	internal bool Validate7()
	{
		if (_readOnlyDictionary != null && (!Validate6() || (_text2 == GetText12() && _text4 == _text3)))
		{
			return IsValidReadOnlyDictionary(_readOnlyDictionary);
		}
		return false;
	}

	internal IReadOnlyDictionary<string, int> GetReadOnlyDictionary3()
	{
		if (Validate7() && (!Validate6() || _text4 == _factory3()))
		{
			return _readOnlyDictionary;
		}
		return null;
	}

	internal async Task ApplyReadOnlyDictionaryAsync(IReadOnlyDictionary<string, int> map, Func<Task<bool>> selector, CancellationToken cancellationToken, bool flag3, string text4, bool flag5)
	{
		if (!IsValidReadOnlyDictionary(map))
		{
			return;
		}
		CpuNameModel canUseAcceleratedStart = _canUseAcceleratedStart;
		NormalizedCoreIndexModelManager _value = __value;
		Dictionary<string, int> dictionary = map.ToDictionary((KeyValuePair<string, int> keyValuePair156) => keyValuePair156.Key, (KeyValuePair<string, int> keyValuePair157) => keyValuePair157.Value);
		bool flag6 = false;
		SetFlag(enabled: false);
		IsRefreshing = true;
		try
		{
			cancellationToken.ThrowIfCancellationRequested();
			bool flag7 = await selector();
			flag6 = flag7 && flag3;
			AppLogger.Info($"[AmdCombinedApply] tx_id={text4}; stage=PBO; requested={flag3}; success={flag7}; co_pending={dictionary.Count}");
			object[] obj;
			object obj2;
			if (flag7 && dictionary.Count > 0)
			{
				cancellationToken.ThrowIfCancellationRequested();
				GuidManager guidManager = await _factory8(canUseAcceleratedStart, _value, dictionary, cancellationToken);
				flag7 = guidManager != null && guidManager.Validate() && !guidManager.GetFlag2();
				SetFlag(!flag7 && (flag6 || (guidManager?.Validate2() ?? false)));
				obj = new object[6]
				{
					text4,
					guidManager?.GetGuid(),
					flag7,
					guidManager?.GetFlag2(),
					null,
					null
				};
				if (guidManager != null)
				{
					obj2 = guidManager.GetReadOnlyList().Select((BoosterX.Core.StatusModel2 statusModel2158) => $"{statusModel2158.GetControlModel()?.NormalizedCoreIndex}:{statusModel2158.Status}:{statusModel2158.GetText()}");
					if (obj2 != null)
					{
						goto IL_031b;
					}
				}
				obj2 = Array.Empty<string>();
				goto IL_031b;
			}
			goto IL_0452;
			IL_0452:
			ProfileStatus = LocalizationService.GetString((!flag7) ? (flag6 ? "AmdPboCombinedPartialSuccess" : "AmdPboDesiredApplyIncomplete") : (flag5 ? "AmdPboInitialSettingsRestored" : "AmdPboProductProfileAppliedTemporarily"));
			goto end_IL_00d7;
			IL_031b:
			obj[4] = string.Join(",", (IEnumerable<string>)obj2);
			obj[5] = GetFlag();
			AppLogger.Info(string.Format("[AmdCombinedApply] tx_id={0}; stage=CO; co_tx_id={1}; success={2}; journal_failed={3}; outcomes={4}; partial={5}", obj));
			if (flag7)
			{
				_isCurrentCoKnown = (dictionary.TryGetValue("all", out var count) ? Cores.ToDictionary((IsAutoTestingModel isAutoTestingM159) => $"{isAutoTestingM159.CcdIndex}:{isAutoTestingM159.CoreWithinCcd}", (IsAutoTestingModel isAutoTestingM20) => count) : dictionary);
				SetText("DurableSameBootAcceptedState");
				_isEnabled3 = false;
				RunActionString(new string[2] { "IsCurrentCoKnown", "CurrentCoStateText" });
				if (flag5)
				{
					CleanupResourcesReadOnlyDictionary(_isCurrentCoKnown);
					RunAction14();
				}
				IReadOnlyDictionary<string, int> readOnlyDictionary = GetReadOnlyDictionary2();
				_hasPendingCoEdits = !flag5 && (readOnlyDictionary == null || readOnlyDictionary.Count != dictionary.Count || dictionary.Any((KeyValuePair<string, int> keyValuePair21) => !readOnlyDictionary.TryGetValue(keyValuePair21.Key, out var value) || value != keyValuePair21.Value));
				OnPropertyChanged("HasPendingCoEdits");
			}
			goto IL_0452;
			end_IL_00d7:;
		}
		catch (Exception exception)
		{
			SetFlag(flag6);
			ProfileStatus = LocalizationService.GetString(flag6 ? "AmdPboCombinedPartialSuccess" : "AmdPboDesiredApplyIncomplete");
			AppLogger.WarnString("[AmdPboProduct] Combined temporary apply incomplete", exception);
			throw;
		}
		finally
		{
			IsRefreshing = false;
		}
		if (_isEnabled)
		{
			await CleanupResourcesAsyncBoolean(enabled: true, flag: false, default(CancellationToken));
		}
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private void RunAction16()
	{
		try
		{
			_verifiedComputationFailuModel = _factory2();
			RecoveryStatus = ((!AmdAutoCoHelper.IsValidVerifiedComputationFailuModel(_verifiedComputationFailuModel)) ? null : (_hasCoSession.Validate2() ? LocalizationService.GetString("AmdAutoRecoveryInterrupted") : (LocalizationService.GetString((_verifiedComputationFailuModel.Active || _verifiedComputationFailuModel.RebootRequired) ? "AmdCoAutoResumeClosed" : "AmdAutoNewRunAvailable") + " " + _verifiedComputationFailuModel.Failure)));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboProduct] Failed to read Auto CO recovery state", exception);
			RecoveryStatus = LocalizationService.GetString("AmdPboProductRecoveryUnavailable");
		}
		RunAction7();
	}

	private AmdAutoCoOption GetAmdAutoCoOption()
	{
		return SelectedAutoMode switch
		{
			2 => (AmdAutoCoOption)2, 
			0 => (AmdAutoCoOption)0, 
			_ => (AmdAutoCoOption)1, 
		};
	}

	private static string FormatTextReadOnlyDictionary(IReadOnlyDictionary<string, int> map)
	{
		return string.Join(", ", (map ?? new Dictionary<string, int>()).OrderBy((KeyValuePair<string, int> keyValuePair160) => keyValuePair160.Key).Select((KeyValuePair<string, int> keyValuePair161) => $"{keyValuePair161.Key}={keyValuePair161.Value}"));
	}

	private static string GetText13()
	{
		return Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "SavedSettings");
	}

	private static string GetText14()
	{
		return Path.Combine(GetText13(), "bios-original.json");
	}

	internal void RunAction17()
	{
		RunActionString(new string[4] { "CanPersistSettings", "CanRestoreSettings", "PersistenceStartupAction", "PersistenceStartupStatus" });
	}

	private void RunActionBoolean(bool enabled)
	{
		SetProperty(ref _isPersisting, enabled, "IsPersisting", null, Array.Empty<string>());
	}

	internal void RunAction18()
	{
		if (!_isPersisting && !IsRefreshing && !_selectedCoMode)
		{
			_persistenceStartupAction = true;
			RunAction17();
		}
	}

	internal void ResetState2()
	{
		int persistenceStartupStatus;
		if (IsStartupRegistered)
		{
			string planHash = _isStartupRegistered.PlanHash;
			ExecutablePathModel3 executablePathModel = new ExecutablePathModel3();
			executablePathModel.SetText3((_startupProfileService ?? new StartupProfileService()).GetText2());
			persistenceStartupStatus = ((planHash != CryptoHelper.ComputeHash(executablePathModel)) ? 1 : 0);
		}
		else
		{
			persistenceStartupStatus = 0;
		}
		_persistenceStartupStatus = (byte)persistenceStartupStatus != 0;
		SavedSettings.Clear();
		RunAction17();
		if (!Directory.Exists(GetText13()))
		{
			return;
		}
		foreach (string item in Directory.EnumerateFiles(GetText13(), "saved-*.json").OrderByDescending(Path.GetFileName))
		{
			try
			{
				string arg = (string)_amdProfileService.ResolveVersionModel17String(item).ExtensionData["PersistenceTarget"];
				SavedSettings.Add(new PathModel10
				{
					Path = item,
					Label = $"{File.GetLastWriteTime(item):g} · {arg}"
				});
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AmdPersistence] History entry unreadable", exception);
			}
		}
		RunAction17();
	}

	internal VersionModel17 ResolveVersionModel17PathModel10(PathModel10 pathModel10)
	{
		if (pathModel10 != null && CanPersistSettings)
		{
			VersionModel17 versionModel = ResolveVersionModel17(pathModel10.Path);
			if (versionModel == null)
			{
				return null;
			}
			if (versionModel.ExtensionData.TryGetValue("AutoPreferences", out var value))
			{
				RunActionString((string)value, _callback);
			}
			RunAction18();
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistHistoryLoaded");
			return versionModel;
		}
		return null;
	}

	private void EnsureDirectory(IReadOnlyDictionary<AmdPboControl, int> map)
	{
		Directory.CreateDirectory(GetText13());
		ResetState(Path.Combine(GetText13(), "editor-draft.json"), map);
		_profileQualifiedDesiredSummary.ExtensionData["AutoPreferences"] = SerializeJson();
	}

	private void RunAction19(string value)
	{
		_profileQualifiedDesiredSummary.ExtensionData["PersistenceTarget"] = value;
		_amdProfileService.RunActionString(Path.Combine(GetText13(), $"saved-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}.json"), _profileQualifiedDesiredSummary);
		_persistenceStartupAction = false;
		ResetState2();
	}

	private void EnsureDirectoryVersionModel17(VersionModel17 versionModel17)
	{
		bool num = versionModel17?.SyntheticEvidence ?? true;
		bool flag = num;
		if (!num)
		{
			AmdWindowsValidationScope validationScope = versionModel17.ValidationScope;
			bool flag2 = (uint)(validationScope - 1) <= 1u;
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		try
		{
			DateTime now = DateTime.Now;
			string text = string.Format(LocalizationService.GetString("AmdCoAutoHistoryName"), now);
			JObject jObject = JObject.Create3(versionModel17);
			jObject["Name"] = text;
			VersionModel17 versionModel18 = jObject.Compute3<VersionModel17>();
			versionModel18.ExtensionData["PersistenceTarget"] = text;
			Directory.CreateDirectory(GetText13());
			string value = Path.Combine(GetText13(), $"saved-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}.json");
			_amdProfileService.RunActionString(value, versionModel18);
			ResetState2();
			ProfileStatus = LocalizationService.GetString("AmdCoAutoHistorySaved");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdAutoCo] Completed result could not be added to history", exception);
			ProfileStatus = LocalizationService.GetString("AmdCoAutoHistorySaveFailed");
		}
	}

	internal async Task ApplyReadOnlyDictionaryAsyncReadOnlyDictionary(IReadOnlyDictionary<AmdPboControl, int> map)
	{
		if (!CanPersistSettings)
		{
			return;
		}
		RunActionBoolean(enabled: true);
		RunAction17();
		try
		{
			if (!IsStartupRegistered || _persistenceStartupAction || _persistenceStartupStatus)
			{
				EnsureDirectory(map);
				StateModel8 obj = await GetStateModel8Async();
				PersistenceStatus = StartupStatus;
				if (obj.State == (AmdStartupOption)11)
				{
					RunAction19("Windows");
				}
			}
			else
			{
				await CreateStateModel8Async();
				PersistenceStatus = StartupStatus;
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPersistence] Windows persistence failed", exception);
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistFailed");
		}
		finally
		{
			RunActionBoolean(enabled: false);
			RunAction17();
		}
	}

	internal async Task ApplyReadOnlyDictionaryAsync2(IReadOnlyDictionary<AmdPboControl, int> map, Func<string, bool> selector, CancellationToken cancellationToken)
	{
		if (!CanPersistSettings)
		{
			return;
		}
		RunActionBoolean(enabled: true);
		RunAction17();
		try
		{
			EnsureDirectory(map);
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosReading");
			await CleanupResourcesAsync3(cancellationToken, flag: true);
			cancellationToken.ThrowIfCancellationRequested();
			if (_scalarModel2 == null)
			{
				PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosUnavailable");
				return;
			}
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosChecking");
			_profileQualifiedDesiredSummary = AmdProfileService.ResolveVersionModel174(_profileQualifiedDesiredSummary);
			StateModel13 stateModel = GetStateModel13();
			if (stateModel.State != (State9)2)
			{
				if (CanSaveToBios && stateModel.State == (State9)1)
				{
					string arg = FormatTextStateModel13(stateModel);
					if (!selector(arg))
					{
						PersistenceStatus = LocalizationService.GetString("AmdPboPersistCancelled");
						return;
					}
					if (!(await ValidateAsync2(Validate10, CreateStateModel8Async)))
					{
						PersistenceStatus = LocalizationService.GetString("AmdPboPersistDisableFailed");
						return;
					}
					PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosSaving");
					AmdFirmwareSaveService2 amdFirmwareSaveService = await ResolveAmdFirmwareSaveService2Async(stateModel, cancellationToken, flag2: false);
					if (amdFirmwareSaveService.GetBlockedMode() == BoosterX.Core.BlockedMode.Verified)
					{
						RunAction19("BIOS");
						PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosSaved");
					}
					else
					{
						PersistenceStatus = LocalizationService.GetString((amdFirmwareSaveService.GetBlockedMode() == BoosterX.Core.BlockedMode.Blocked) ? "AmdPboPersistBiosUnavailable" : "AmdPboPersistBiosUncertain");
					}
				}
				else
				{
					AppLogger.Info("[AmdPersistence] BIOS save blocked: " + stateModel.GetText());
					PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosUnavailable") + " (" + stateModel.GetText() + ")";
				}
			}
			else if (!(await ValidateAsync2(Validate9, CreateStateModel8Async)))
			{
				PersistenceStatus = LocalizationService.GetString("AmdPboPersistDisableFailed");
			}
			else
			{
				PersistenceStatus = LocalizationService.GetString(((await ResolveAmdFirmwareSaveService2Async(stateModel, cancellationToken, flag2: false)).GetBlockedMode() == BoosterX.Core.BlockedMode.NoChanges) ? "AmdPboPersistBiosSaved" : "AmdPboPersistBiosUncertain");
			}
		}
		catch (OperationCanceledException)
		{
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistCancelled");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPersistence] BIOS operation failed", exception);
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosUncertain");
		}
		finally
		{
			RunActionBoolean(enabled: false);
			RunAction17();
		}
	}

	internal static async Task<bool> ValidateAsync2(Func<bool> selector, Func<Task> selector2)
	{
		if (!selector())
		{
			return true;
		}
		await selector2();
		return !selector();
	}

	private static string FormatTextStateModel13(StateModel13 stateModel13)
	{
		return string.Join(Environment.NewLine, AmdFirmwareCoModeRequiredHelper.ResolveString(stateModel13.GetReadOnlyList()));
	}

	private async Task<AmdFirmwareSaveService2> ResolveAmdFirmwareSaveService2Async(StateModel13 stateModel13, CancellationToken cancellationToken, bool flag2)
	{
		IAmdFirmwareSave amdFirmwareSave = _amdFirmwareSave;
		SchemaVersionService schemaVersionService = new SchemaVersionService(FirmwareIntentService.GetText());
		CoreController42 coreController = new CoreController42();
		coreController.SetFlag(enabled: true);
		coreController.SetFlagBoolean(enabled: true);
		BoosterX.Core.AmdFirmwareSaveService amdFirmwareSaveService = new BoosterX.Core.AmdFirmwareSaveService(amdFirmwareSave, schemaVersionService, coreController, () => FirmwareIntentServiceHelper.ResolveCoreController36(_factory3(), null).GetText());
		StateModelManager stateModelManager = new StateModelManager();
		stateModelManager.SetFlag(enabled: true);
		stateModelManager.SetStateModel13(delegate(StateModel13 stateModel13174)
		{
			if (!flag2)
			{
				ExportTextModel.AddEntry(GetText14(), _scalarModel2, File.ReadAllText(_text), stateModel13174);
			}
			return true;
		});
		stateModelManager.SetCatalogIdModel(_catalogIdModel);
		stateModelManager.SetVendorModel(_scalarModel2.GetVendorModel());
		stateModelManager.SetToolNameModel(_scalarModel2.GetToolNameModel());
		stateModelManager.SetText(Path.GetDirectoryName(_text));
		stateModelManager.SetTextString(Path.Combine(DisabledDevicesService.Text9, "AmdPboTuner", "SettingsBackups"));
		return await amdFirmwareSaveService.ResolveAmdFirmwareSaveService2Async(stateModel13, stateModelManager, cancellationToken);
	}

	internal async Task Restore(Func<string, bool> selector, CancellationToken cancellationToken)
	{
		if (!CanRestoreSettings || !selector(LocalizationService.GetString(File.Exists(GetText14()) ? "AmdPboPersistRestoreBiosConfirm" : "AmdPboPersistRestoreWindowsConfirm")))
		{
			return;
		}
		RunActionBoolean(enabled: true);
		RunAction17();
		try
		{
			if (!(await ValidateAsync2(Validate11, CreateStateModel8Async)))
			{
				PersistenceStatus = LocalizationService.GetString("AmdPboPersistDisableFailed");
				return;
			}
			if (!File.Exists(GetText14()))
			{
				PersistenceStatus = LocalizationService.GetString("AmdPboPersistRestoreWindowsDone");
				return;
			}
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosReading");
			await CleanupResourcesAsync3(cancellationToken, flag: false);
			cancellationToken.ThrowIfCancellationRequested();
			StateModel13 stateModel = ExportTextModel.ResolveStateModel13(GetText14(), _scalarModel2, _catalogIdModel, _catalogIdModelManager);
			if (stateModel.State != (State9)2)
			{
				if (stateModel.State != (State9)1)
				{
					PersistenceStatus = LocalizationService.GetString("AmdPboPersistRestoreUnavailable");
					return;
				}
				if (!selector(FormatTextStateModel13(stateModel)))
				{
					PersistenceStatus = LocalizationService.GetString("AmdPboPersistCancelled");
					return;
				}
				PersistenceStatus = LocalizationService.GetString("AmdPboPersistBiosSaving");
				PersistenceStatus = LocalizationService.GetString(((await ResolveAmdFirmwareSaveService2Async(stateModel, cancellationToken, flag2: true)).GetBlockedMode() == BoosterX.Core.BlockedMode.Verified) ? "AmdPboPersistRestored" : "AmdPboPersistBiosUncertain");
			}
			else
			{
				PersistenceStatus = LocalizationService.GetString(((await ResolveAmdFirmwareSaveService2Async(stateModel, cancellationToken, flag2: true)).GetBlockedMode() == BoosterX.Core.BlockedMode.NoChanges) ? "AmdPboPersistAlreadyRestored" : "AmdPboPersistBiosUncertain");
			}
		}
		catch (OperationCanceledException)
		{
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistCancelled");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPersistence] Restore failed", exception);
			PersistenceStatus = LocalizationService.GetString("AmdPboPersistRestoreUnavailable");
		}
		finally
		{
			RunActionBoolean(enabled: false);
			RunAction17();
		}
	}

	private MinimumModel2 GetMinimumModel22()
	{
		return GetMinimumModel2();
	}

	private MinimumModel2 GetMinimumModel23()
	{
		return GetMinimumModel2();
	}

	private MinimumModel2 GetMinimumModel24()
	{
		return GetMinimumModel2();
	}

	private MinimumModel2 GetMinimumModel25()
	{
		return GetMinimumModel2();
	}

	private bool IsValidCSummitCPUModeManager(CSummitCPUModeManager cSummitCPUModeManager)
	{
		return cSummitCPUModeManager.GetAmdPboControl() == (AmdPboControl)((SelectedCoMode == 0) ? 6 : 7);
	}

	private bool IsValidNormalizedCoreIndexModel(NormalizedCoreIndexModel normalizedCoreIndexModel)
	{
		return normalizedCoreIndexModel.NormalizedCoreIndex == QualificationCore?.CoreIndex;
	}

	private bool Validate8()
	{
		return IsStartupRegistered;
	}

	private StateModel8 ResolveStateModel82(AmdStartupService amdStartupService)
	{
		ExecutablePathModel2 executablePathModel = new ExecutablePathModel2();
		executablePathModel.SetVersionModel17(AmdProfileService.ResolveVersionModel176(_profileQualifiedDesiredSummary, _canUseAcceleratedStart, __value));
		executablePathModel.SetCpuNameModel(_canUseAcceleratedStart);
		executablePathModel.SetNormalizedCoreIndexModelManager(__value);
		executablePathModel.SetFlag(enabled: true);
		executablePathModel.ExecutablePath = GetText8();
		executablePathModel.SetText(AppContext.BaseDirectory);
		return amdStartupService.ResolveStateModel8(executablePathModel);
	}

	private bool IsValidAmdPboControl(AmdPboControl amdPboControl)
	{
		return _runtimeSupport.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode49) => cSummitCPUMode49.GetAmdPboControl() == amdPboControl)?.GetFlag6() ?? false;
	}

	private void OnTick(object sender, EventArgs e)
	{
		RunActionString(new string[2] { "AutoElapsedText", "AutoClockText" });
	}

	private bool IsValidIsAutoTestingModel(IsAutoTestingModel isAutoTestingModel)
	{
		if (_isCurrentCoKnown.TryGetValue($"{isAutoTestingModel.CcdIndex}:{isAutoTestingModel.CoreWithinCcd}", out var value))
		{
			return ((SelectedCoMode == 0) ? AllCoreValue : isAutoTestingModel.EditorValue) == value;
		}
		return false;
	}

	private bool Validate9()
	{
		return IsStartupRegistered;
	}

	private bool Validate10()
	{
		return IsStartupRegistered;
	}

	private bool Validate11()
	{
		return IsStartupRegistered;
	}
}
