using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdCurrentStateService : ObservableViewModelBase
{
	private static readonly object _syncRoot = new object();

	private static readonly HashSet<AmdCurrentStateService> __set = new HashSet<AmdCurrentStateService>();

	private static bool _isEnabled;

	private readonly AmdCompatibilityService _amdCompatibilityService = new AmdCompatibilityService();

	private readonly AmdPboRuntimeService2 _amdPboRuntimeService2;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly Action<string> _callback;

	private CancellationTokenSource _cts;

	private Task _task;

	private CancellationTokenSource _cts2;

	private Task _task2;

	private CpuNameModel _isContentVisible;

	private IReadOnlyList<CSummitCPUModeManager> _coApplyStatusText = Array.Empty<CSummitCPUModeManager>();

	private VersionModel9 _sessionPpt;

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 _hasQualificationResult;

	private SingleManager5 _observedPpt;

	private SourceModel7 _hasTelemetryValidationResult;

	private CpuIdentityModel _hasD5ReadbackResult;

	private CoreController30Manager _hasAodDiscoveryResult;

	private bool _isBusy;

	private bool _isApplying;

	private bool _isEnabled2;

	private readonly Action _callback2;

	private readonly Action _callback3;

	private readonly Func<bool> _factory;

	private readonly Func<DateTimeManager4> _factory2;

	private readonly Func<SingleManager5> _factory3;

	private bool _isEnabled3;

	private string _errorMessage;

	private string _applyMessage;

	private double _pptWatts = double.NaN;

	private double _tdcAmps = double.NaN;

	private double _edcAmps = double.NaN;

	private double _thermalCelsius = double.NaN;

	private int? _scalar;

	private int? _boostOverrideMhz;

	private uint? _boostBaselineText;

	private string _text;

	private IReadOnlyDictionary<AmdPboControl, ControlModel2> _readOnlyDictionary = new Dictionary<AmdPboControl, ControlModel2>();

	private readonly Dictionary<AmdPboControl, long> _cache = new Dictionary<AmdPboControl, long>();

	private readonly HashSet<AmdPboControl> __set2 = new HashSet<AmdPboControl>();

	private bool _flag;

	private readonly Dictionary<AmdPboControl, long> _cache2 = new Dictionary<AmdPboControl, long>();

	private readonly Dictionary<AmdPboControl, long> _cache3 = new Dictionary<AmdPboControl, long>();

	private AmdPboApplyNothingSelectedService __value;

	private int _count;

	private AmdCurrentStateKind _amdCurrentStateKind;

	private bool _flag2;

	private string _text2;

	private AmdPboControl[] _hasPendingApplyPlan = Array.Empty<AmdPboControl>();

	private bool _flag3;

	private Action _callback4;

	public RelayCommand RefreshCommand { get; }

	public BoosterX.Modules.AppFeatures.Modules.StresserX.AmdCpuStabilityService StabilityDiagnostics { get; } = new BoosterX.Modules.AppFeatures.Modules.StresserX.AmdCpuStabilityService();


	public bool IsContentVisible
	{
		get
		{
			if (_isContentVisible != null)
			{
				return !GetFlag2();
			}
			return false;
		}
	}

	public bool IsProcessorUnsupported
	{
		get
		{
			NotAmdMode? notAmdMode = _isContentVisible?.State;
			if (notAmdMode.HasValue)
			{
				NotAmdMode valueOrDefault = notAmdMode.GetValueOrDefault();
				if ((uint)valueOrDefault <= 1u)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool IsInitialLoading
	{
		get
		{
			if (!GetFlag2())
			{
				if (IsBusy)
				{
					return _isContentVisible == null;
				}
				return false;
			}
			return true;
		}
	}

	public MinimumModel2 PptRange => ResolveMinimumModel2(AmdPboControl.Ppt);

	public MinimumModel2 TdcRange => ResolveMinimumModel2(AmdPboControl.Tdc);

	public MinimumModel2 EdcRange => ResolveMinimumModel2(AmdPboControl.Edc);

	public MinimumModel2 ThermalRange => ResolveMinimumModel2(AmdPboControl.ThermalLimit);

	public MinimumModel2 ScalarRange => ResolveMinimumModel2(AmdPboControl.Scalar);

	public MinimumModel2 BoostRange => ResolveMinimumModel2(AmdPboControl.BoostOverride);

	public double? PptEditorValue
	{
		get
		{
			if (!double.IsNaN(PptWatts))
			{
				return PptWatts;
			}
			return null;
		}
		set
		{
			PptWatts = value.GetValueOrDefault(double.NaN);
		}
	}

	public double? TdcEditorValue
	{
		get
		{
			if (!double.IsNaN(TdcAmps))
			{
				return TdcAmps;
			}
			return null;
		}
		set
		{
			TdcAmps = value.GetValueOrDefault(double.NaN);
		}
	}

	public double? EdcEditorValue
	{
		get
		{
			if (!double.IsNaN(EdcAmps))
			{
				return EdcAmps;
			}
			return null;
		}
		set
		{
			EdcAmps = value.GetValueOrDefault(double.NaN);
		}
	}

	public double? ThermalEditorValue
	{
		get
		{
			if (!double.IsNaN(ThermalCelsius))
			{
				return ThermalCelsius;
			}
			return null;
		}
		set
		{
			ThermalCelsius = value.GetValueOrDefault(double.NaN);
		}
	}

	public bool HasPptValue
	{
		get
		{
			if (PptEditorValue.HasValue)
			{
				return PptRange != null;
			}
			return false;
		}
	}

	public bool HasTdcValue
	{
		get
		{
			if (TdcEditorValue.HasValue)
			{
				return TdcRange != null;
			}
			return false;
		}
	}

	public bool HasEdcValue
	{
		get
		{
			if (EdcEditorValue.HasValue)
			{
				return EdcRange != null;
			}
			return false;
		}
	}

	public bool HasThermalValue
	{
		get
		{
			if (ThermalEditorValue.HasValue)
			{
				return ThermalRange != null;
			}
			return false;
		}
	}

	public bool HasScalarValue
	{
		get
		{
			if (Scalar.HasValue)
			{
				return ScalarRange != null;
			}
			return false;
		}
	}

	public bool HasBoostValue
	{
		get
		{
			if (BoostOverrideMhz.HasValue)
			{
				return BoostRange != null;
			}
			return false;
		}
	}

	public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

	public bool HasApplyMessage => !string.IsNullOrWhiteSpace(ApplyMessage);

	public string CpuName
	{
		get
		{
			CpuNameModel isContentVisible = _isContentVisible;
			string text;
			if (isContentVisible != null)
			{
				text = isContentVisible.CpuName;
				if (text != null)
				{
					goto IL_0021;
				}
			}
			text = LocalizationService.GetString("AmdPboUnavailable");
			goto IL_0021;
			IL_0021:
			return text;
		}
	}

	public string CpuSummary
	{
		get
		{
			if (_isContentVisible != null)
			{
				return $"{CodeName} · {_isContentVisible.GetAm4V2Mode()} · PawnIO / RyzenSMU";
			}
			return string.Empty;
		}
	}

	public string CodeName
	{
		get
		{
			CpuNameModel isContentVisible = _isContentVisible;
			if (isContentVisible == null || isContentVisible.GetMatisseMode() != 0)
			{
				return _isContentVisible?.GetMatisseMode().ToString();
			}
			return LocalizationService.GetString("AmdPboUnavailable");
		}
	}

	public string Family => FormatTextInt32(_isContentVisible?.GetNullable(), "h");

	public string Model => FormatTextInt32(_isContentVisible?.GetNullable2(), "h");

	public string SmuVersion
	{
		get
		{
			uint? num = _isContentVisible?.GetUInt32Manager().GetNullable6();
			if (num.HasValue)
			{
				uint valueOrDefault = num.GetValueOrDefault();
				return $"0x{valueOrDefault:X8}";
			}
			return LocalizationService.GetString("AmdPboUnavailable");
		}
	}

	public string PboStatus
	{
		get
		{
			if (!GetFlag2() && !IsBusy)
			{
				if (_isContentVisible != null)
				{
					if (_isContentVisible.State == NotAmdMode.DetectedNotValidated && _isContentVisible.GetFlag7() && _isContentVisible.GetReadOnlyList().Any((StateModel7 stateModel728) => stateModel728.GetFlag6()))
					{
						return LocalizationService.GetString("AmdPboStateDetectedNotValidated");
					}
					if (!IsProcessorUnsupported)
					{
						return LocalizationService.GetString($"AmdPboState{_isContentVisible.State}");
					}
					return LocalizationService.GetString("AmdPboProcessorUnsupported");
				}
				return string.Empty;
			}
			return LocalizationService.GetString("AmdPboUpdating");
		}
	}

	public string Reason
	{
		get
		{
			if (_isContentVisible != null)
			{
				return LocalizationService.GetString(_isContentVisible.GetText2());
			}
			return string.Empty;
		}
	}

	public double MinimumPptWatts => ResolveControlModel2(AmdPboControl.Ppt).Range?.Minimum ?? 0L;

	public double MaximumPptWatts => ResolveControlModel2(AmdPboControl.Ppt).Range?.Maximum ?? 0L;

	public double PptStepWatts => ResolveControlModel2(AmdPboControl.Ppt).Range?.Step ?? 1L;

	public string FirmwarePpt => LocalizationService.GetString("AmdPboFirmwareUnknown");

	public string SessionPpt
	{
		get
		{
			uint? num = _sessionPpt?.UInt32;
			if (num.HasValue)
			{
				uint valueOrDefault = num.GetValueOrDefault();
				return $"{valueOrDefault} W";
			}
			return LocalizationService.GetString("AmdPboSessionNotApplied");
		}
	}

	public string SessionTdc => FormatText4(AmdPboControl.Tdc, "A");

	public string SessionEdc => FormatText4(AmdPboControl.Edc, "A");

	public string SessionThermal => FormatText4(AmdPboControl.ThermalLimit, "°C");

	public string ObservedPpt => FormatTextSingle(_observedPpt?.GetNullable5(), "W", AmdPboControl.Ppt);

	public string ObservedTdc => FormatTextSingle(_observedPpt?.GetNullable6(), "A", AmdPboControl.Tdc);

	public string ObservedEdc => FormatTextSingle(_observedPpt?.GetNullable7(), "A", AmdPboControl.Edc);

	public string ObservedTdcProvenance => FormatText2(_observedPpt?.GetNullable6(), AmdPboControl.Tdc, "AmdPboObservedTdcSource");

	public string ObservedPptProvenance => FormatText2(_observedPpt?.GetNullable5(), AmdPboControl.Ppt, "AmdPboObservedPptSource");

	public string ObservedEdcProvenance => FormatText2(_observedPpt?.GetNullable7(), AmdPboControl.Edc, "AmdPboObservedEdcSource");

	public string CpuTemperature => FormatTextSingle(_observedPpt?.GetNullable9(), "°C", null);

	public string EffectiveClock => FormatTextSingle(_observedPpt?.GetNullable10(), "MHz", null);

	public AmdManualStressService Monitor { get; } = new AmdManualStressService();


	public bool CanApplyPpt => HasPendingApplyPlan;

	public bool CanApplyTdc => ResolveControlModel2(AmdPboControl.Tdc).Editable;

	public bool CanApplyEdc => ResolveControlModel2(AmdPboControl.Edc).Editable;

	public bool CanApplyThermal => ResolveControlModel2(AmdPboControl.ThermalLimit).Editable;

	public bool CanApplyScalar => ResolveControlModel2(AmdPboControl.Scalar).Editable;

	public bool CanApplyBoost => ResolveControlModel2(AmdPboControl.BoostOverride).Editable;

	public int MinimumBoostDeltaMhz
	{
		get
		{
			MinimumModel2 range = ResolveControlModel2(AmdPboControl.BoostOverride).Range;
			if (range == null)
			{
				return 0;
			}
			return checked((int)range.Minimum);
		}
	}

	public int MaximumBoostDeltaMhz
	{
		get
		{
			MinimumModel2 range = ResolveControlModel2(AmdPboControl.BoostOverride).Range;
			if (range == null)
			{
				return 0;
			}
			return checked((int)range.Maximum);
		}
	}

	public string BoostBaselineText
	{
		get
		{
			uint? boostBaselineText = _boostBaselineText;
			if (boostBaselineText.HasValue)
			{
				uint valueOrDefault = boostBaselineText.GetValueOrDefault();
				return string.Format(LocalizationService.GetString("AmdPboBoostBaseline"), valueOrDefault);
			}
			return LocalizationService.GetString("AmdPboBoostBaselineUnknown");
		}
	}

	public string PptBlockReason => FormatText3(AmdPboControl.Ppt, PptWatts);

	public string TdcBlockReason => FormatText3(AmdPboControl.Tdc, TdcAmps);

	public string EdcBlockReason => FormatText3(AmdPboControl.Edc, EdcAmps);

	public string ThermalBlockReason => FormatText3(AmdPboControl.ThermalLimit, ThermalCelsius);

	public string ScalarBlockReason => FormatTextAmdPboControl(AmdPboControl.Scalar);

	public string BoostBlockReason => FormatTextAmdPboControl(AmdPboControl.BoostOverride);

	public string CurveShaperStatus => LocalizationService.GetString("AmdPboOwner" + UnsupportedOnThisCpuHelper.ResolveStateModel10(_isContentVisible?.GetMatisseMode() ?? MatisseMode.Unknown).GetText());

	public int? Scalar
	{
		get
		{
			return _scalar;
		}
		set
		{
			RunAction10(ref _scalar, value, AmdPboControl.Scalar, "Scalar", UserEditMode.UserEdit);
		}
	}

	public int? BoostOverrideMhz
	{
		get
		{
			return _boostOverrideMhz;
		}
		set
		{
			RunAction10(ref _boostOverrideMhz, value, AmdPboControl.BoostOverride, "BoostOverrideMhz", UserEditMode.UserEdit);
		}
	}

	public string CoApplyStatusText
	{
		get
		{
			CSummitCPUModeManager cSummitCPUModeManager = _coApplyStatusText.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode30) => cSummitCPUMode30.GetAmdPboControl() == AmdPboControl.CurveOptimizerPerCore);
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
						goto IL_0054;
					}
				}
				obj = "AmdPboProductCoRuntimeUnqualified";
			}
			goto IL_0054;
			IL_0054:
			string value = (string)obj;
			return string.Format(LocalizationService.GetString("AmdPboProductCoApplyStatus"), LocalizationService.GetString(value));
		}
	}

	public uint MinimumTdcAmps => ResolveUInt32Entry(AmdPboControl.Tdc).GetUInt32();

	public uint MaximumTdcAmps => ResolveUInt32Entry(AmdPboControl.Tdc).GetUInt322();

	public uint MinimumEdcAmps => ResolveUInt32Entry(AmdPboControl.Edc).GetUInt32();

	public uint MaximumEdcAmps => ResolveUInt32Entry(AmdPboControl.Edc).GetUInt322();

	public uint MinimumThermalCelsius => ResolveUInt32Entry(AmdPboControl.ThermalLimit).GetUInt32();

	public uint MaximumThermalCelsius => ResolveUInt32Entry(AmdPboControl.ThermalLimit).GetUInt322();

	public bool IsQualificationVisible => AmdPboHardwareQualificationService.Validate();

	public bool CanRunQualification => GetText7() == null;

	public bool CanRunTdcQualification
	{
		get
		{
			if (!Validate3())
			{
				return GetText() == null;
			}
			return false;
		}
	}

	public bool CanRunEdcQualification => GetText2() == null;

	public bool CanRunThermalQualification => GetText2() == null;

	public string OwnerQualificationAvailability => GetText2() ?? LocalizationService.GetString("AmdPboDirectLimitReady");

	public string TdcQualificationAvailabilityText => "TDC: " + (Validate3() ? LocalizationService.GetString("AmdPboTdcReviewedQualificationInForce") : (GetText() ?? LocalizationService.GetString("AmdActionQualificationReady")));

	public bool CanRunTelemetryValidation => GetText6() == null;

	public bool CanRunD5Readback => GetText5() == null;

	public bool CanRunAodDiscovery => GetText4() == null;

	public string TelemetryAvailabilityText => GetText6() ?? LocalizationService.GetString("AmdActionPmReady");

	public string D5AvailabilityText => GetText5() ?? LocalizationService.GetString("AmdActionD5Ready");

	public string AodAvailabilityText => GetText4() ?? LocalizationService.GetString("AmdActionAodReady");

	public string QualificationAvailabilityText => GetText7() ?? LocalizationService.GetString("AmdActionQualificationReady");

	public bool HasTelemetryValidationResult => _hasTelemetryValidationResult != null;

	public string TelemetryValidationResult
	{
		get
		{
			if (_hasTelemetryValidationResult != null)
			{
				return string.Format(LocalizationService.GetString("AmdPboPmDiagnosticResult"), _hasTelemetryValidationResult.GetExplicitLiveMode(), _hasTelemetryValidationResult.GetObservedExpectedDynamicsMode(), _hasTelemetryValidationResult.GetObservedExpectedDynamicsMode2(), _hasTelemetryValidationResult.GetObservedExpectedDynamicsMode3());
			}
			return string.Empty;
		}
	}

	public bool HasD5ReadbackResult => _hasD5ReadbackResult != null;

	public string D5ReadbackResult
	{
		get
		{
			if (_hasD5ReadbackResult != null)
			{
				return string.Format(LocalizationService.GetString("AmdPboD5ReadbackResult"), _hasD5ReadbackResult.Cores.Count((PhysicalCoreIndexModel physicalCoreIn31) => physicalCoreIn31.RequestedSelector.HasValue), _hasD5ReadbackResult.Cores.Count((PhysicalCoreIndexModel physicalCoreIn32) => !string.IsNullOrWhiteSpace(physicalCoreIn32.SkipReason)), _hasD5ReadbackResult.Failure ?? "-");
			}
			return string.Empty;
		}
	}

	public bool HasAodDiscoveryResult => _hasAodDiscoveryResult != null;

	public string AodDiscoveryResult
	{
		get
		{
			string @string;
			object[] obj;
			object obj2;
			if (_hasAodDiscoveryResult != null)
			{
				@string = LocalizationService.GetString("AmdPboAodDiscoveryResult");
				obj = new object[4]
				{
					_hasAodDiscoveryResult.GetFlag(),
					null,
					null,
					null
				};
				int? nullable = _hasAodDiscoveryResult.GetNullable();
				if (nullable.HasValue)
				{
					obj2 = nullable.GetValueOrDefault().ToString();
					if (obj2 != null)
					{
						goto IL_0062;
					}
				}
				obj2 = "-";
				goto IL_0062;
			}
			return string.Empty;
			IL_0062:
			obj[1] = obj2;
			obj[2] = _hasAodDiscoveryResult.GetReadOnlyList3().Count;
			obj[3] = _hasAodDiscoveryResult.GetText3() ?? "-";
			return string.Format(@string, obj) + Environment.NewLine + LocalizationService.GetString("AmdAodWriteBlockedReadOnlyProvider");
		}
	}

	public bool HasQualificationResult
	{
		get
		{
			if (_hasQualificationResult == null)
			{
				return _isEnabled3;
			}
			return true;
		}
	}

	public string QualificationResult
	{
		get
		{
			string @string;
			object[] obj;
			object obj2;
			string string2;
			object arg;
			string string3;
			object obj3;
			string string4;
			object obj4;
			if (_hasQualificationResult != null)
			{
				uint? nullable;
				if (_hasQualificationResult.GetNullable6().HasValue)
				{
					@string = LocalizationService.GetString("AmdPboDirectLimitResult");
					obj = new object[4]
					{
						AmdStartupGuardHelper2.FormatTextAmdPboControl(_hasQualificationResult.GetAmdPboControl()),
						LocalizationService.GetString("AmdPboDirect" + _hasQualificationResult.GetNullable6().ToString()),
						null,
						null
					};
					nullable = _hasQualificationResult.GetNullable5();
					if (nullable.HasValue)
					{
						obj2 = nullable.GetValueOrDefault().ToString();
						if (obj2 != null)
						{
							goto IL_00a5;
						}
					}
					obj2 = "?";
					goto IL_00a5;
				}
				AmdPboControl amdPboControl = _hasQualificationResult.GetAmdPboControl();
				if ((uint)(amdPboControl - 1) <= 2u)
				{
					string2 = LocalizationService.GetString("AmdPboControlQualificationResult");
					arg = _hasQualificationResult.GetAmdPboControl();
					string3 = LocalizationService.GetString(FormatTextBlockedMode2(_hasQualificationResult.Status));
					nullable = _hasQualificationResult.GetNullable5();
					if (nullable.HasValue)
					{
						obj3 = nullable.GetValueOrDefault().ToString();
						if (obj3 != null)
						{
							goto IL_0151;
						}
					}
					obj3 = "-";
					goto IL_0151;
				}
				string4 = LocalizationService.GetString(_hasQualificationResult.Status switch
				{
					BlockedMode2.Blocked => "AmdPboQualificationBlocked", 
					BlockedMode2.AcceptedAndEffectObserved => "AmdPboQualificationBehaviorObserved", 
					BlockedMode2.AcceptedButEffectUnclear => "AmdPboQualificationNoBehavior", 
					BlockedMode2.CommandRejected => "AmdPboQualificationCommandRejected", 
					_ => "AmdPboQualificationTransportAmbiguous", 
				});
				nullable = _hasQualificationResult.GetNullable();
				if (nullable.HasValue)
				{
					obj4 = nullable.GetValueOrDefault().ToString();
					if (obj4 != null)
					{
						goto IL_01dd;
					}
				}
				obj4 = "-";
				goto IL_01dd;
			}
			return _isEnabled3 ? LocalizationService.GetString("AmdPboQualificationInterrupted") : string.Empty;
			IL_01e7:
			string result;
			return result;
			IL_01e4:
			string text;
			result = text;
			goto IL_01e7;
			IL_01dd:
			text = string.Format(string4, obj4);
			goto IL_01e4;
			IL_0151:
			text = string.Format(string2, arg, string3, obj3);
			goto IL_01e4;
			IL_00a5:
			obj[2] = obj2;
			obj[3] = LocalizationService.GetString(_hasQualificationResult.GetFlag4() ? "AmdPboDirectRebootRequired" : "AmdPboDirectNoWrite");
			result = string.Format(@string, obj);
			goto IL_01e7;
		}
	}

	public double PptWatts
	{
		get
		{
			return _pptWatts;
		}
		set
		{
			AddEntry(ref _pptWatts, value, AmdPboControl.Ppt, "PptWatts", UserEditMode.UserEdit);
		}
	}

	public double TdcAmps
	{
		get
		{
			return _tdcAmps;
		}
		set
		{
			AddEntry(ref _tdcAmps, value, AmdPboControl.Tdc, "TdcAmps", UserEditMode.UserEdit);
		}
	}

	public double EdcAmps
	{
		get
		{
			return _edcAmps;
		}
		set
		{
			AddEntry(ref _edcAmps, value, AmdPboControl.Edc, "EdcAmps", UserEditMode.UserEdit);
		}
	}

	public double ThermalCelsius
	{
		get
		{
			return _thermalCelsius;
		}
		set
		{
			AddEntry(ref _thermalCelsius, value, AmdPboControl.ThermalLimit, "ThermalCelsius", UserEditMode.UserEdit);
		}
	}

	public bool IsBusy
	{
		get
		{
			return _isBusy;
		}
		private set
		{
			if (SetProperty(ref _isBusy, value, "IsBusy", null, Array.Empty<string>()))
			{
				CleanupResources2();
				RunActionString(new string[2] { "PboStatus", "IsInitialLoading" });
			}
		}
	}

	public bool IsApplying
	{
		get
		{
			return _isApplying;
		}
		private set
		{
			if (SetProperty(ref _isApplying, value, "IsApplying", null, Array.Empty<string>()))
			{
				CleanupResources2();
			}
		}
	}

	public string ErrorMessage
	{
		get
		{
			return _errorMessage;
		}
		private set
		{
			SetProperty(ref _errorMessage, value, "ErrorMessage", null, new string[1] { "HasError" });
		}
	}

	public string ApplyMessage
	{
		get
		{
			return _applyMessage;
		}
		private set
		{
			SetProperty(ref _applyMessage, value, "ApplyMessage", null, new string[1] { "HasApplyMessage" });
		}
	}

	public string ApplyPreviewText
	{
		get
		{
			IReadOnlyDictionary<AmdPboControl, int> readOnlyDictionary = GetReadOnlyDictionary2();
			if (readOnlyDictionary.Count != 0)
			{
				return string.Join(", ", readOnlyDictionary.Select((KeyValuePair<AmdPboControl, int> keyValuePair35) => $"{keyValuePair35.Key}={keyValuePair35.Value}"));
			}
			return LocalizationService.GetString("AmdPboApplyNothingSelected");
		}
	}

	public bool HasPendingApplyPlan => _hasPendingApplyPlan.Length != 0;

	internal AmdCurrentStateService(Action callback = null, Action callback2 = null, Func<bool> selector = null, Func<DateTimeManager4> selector2 = null, Func<SingleManager5> selector3 = null, AmdPboRuntimeService2 amdPboRuntimeService2 = null, ExceptionHandler exceptionHandler = null, Action<string> callback3 = null)
	{
		_amdPboRuntimeService2 = amdPboRuntimeService2 ?? new AmdPboRuntimeService2(null, null, null, null, null, null, null, null, null, CalculateValue2);
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		_callback = callback3;
		_callback2 = callback ?? new Action(LibreHardwareService.CancelOperation2);
		_callback3 = callback2 ?? ((Action)delegate
		{
			LibreHardwareService.RunAction3(500);
		});
		_factory = selector ?? ((Func<bool>)(() => LibreHardwareService.Validate()));
		_factory2 = selector2 ?? new Func<DateTimeManager4>(LibreHardwareService.GetDateTimeManager4);
		_factory3 = selector3 ?? ((Func<SingleManager5>)(() => AmdPboRuntimeHelper.ResolveSingleManager5Boolean(enabled: true)));
		RefreshCommand = new RelayCommand(ExecuteRefresh, CanExecuteRefresh);
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal AmdCurrentStateKind GetAmdCurrentStateKind()
	{
		return _amdCurrentStateKind;
	}

	internal bool Validate2()
	{
		return _task2 != null;
	}

	internal bool GetFlag2()
	{
		return _flag2;
	}

	internal void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	internal void RunActionBoolean(bool enabled)
	{
		SetFlagBoolean(enabled);
		RunActionString(new string[3] { "IsContentVisible", "IsInitialLoading", "PboStatus" });
	}

	private MinimumModel2 ResolveMinimumModel2(AmdPboControl amdPboControl)
	{
		MinimumModel2 range = ResolveControlModel2(amdPboControl).Range;
		if (range != null && range.Step > 0L && range.Maximum >= range.Minimum)
		{
			if (!_cache3.TryGetValue(amdPboControl, out var value))
			{
				return range;
			}
			return new MinimumModel2
			{
				Minimum = Math.Min(range.Minimum, value),
				Maximum = Math.Max(range.Maximum, value),
				Step = range.Step,
				IsDelta = range.IsDelta,
				BaselineMhz = range.BaselineMhz
			};
		}
		return null;
	}

	private void RemoveEntry(AmdPboControl amdPboControl, long? count)
	{
		if (count.HasValue)
		{
			_cache3[amdPboControl] = count.Value;
		}
		else
		{
			_cache3.Remove(amdPboControl);
		}
		RunActionString(new string[12]
		{
			"PptRange", "TdcRange", "EdcRange", "ThermalRange", "ScalarRange", "BoostRange", "HasPptValue", "HasTdcValue", "HasEdcValue", "HasThermalValue",
			"HasScalarValue", "HasBoostValue"
		});
	}

	internal void ApplySingleManager5(SingleManager5 singleManager5)
	{
		_observedPpt = singleManager5;
		Monitor.ApplySingleManager5(singleManager5);
		RunActionString(new string[5] { "ObservedPpt", "ObservedTdc", "ObservedEdc", "CpuTemperature", "EffectiveClock" });
		RunActionString(new string[3] { "ObservedPptProvenance", "ObservedTdcProvenance", "ObservedEdcProvenance" });
	}

	private static string FormatText(string value)
	{
		return LocalizationService.GetString(string.IsNullOrEmpty(value) ? "AmdPboProductBlockRuntimeUnqualified" : ("AmdPboOwner" + value));
	}

	internal IReadOnlyDictionary<AmdPboControl, int> GetReadOnlyDictionary()
	{
		Dictionary<AmdPboControl, int> dictionary = new Dictionary<AmdPboControl, int>();
		foreach (AmdPboControl value in Enum.GetValues(typeof(AmdPboControl)))
		{
			if ((uint)(value - 6) > 1u)
			{
				double num = CalculateValue(value);
				if ((!double.IsNaN(num) || __set2.Contains(value) || _cache.ContainsKey(value)) && (double.IsNaN(num) || double.IsInfinity(num) || num < -2147483648.0 || !(num <= 2147483647.0)))
				{
					throw new InvalidOperationException("InvalidDesiredControlValue");
				}
			}
		}
		foreach (AmdPboControl item in _cache.Keys.OrderBy((AmdPboControl amdPboControl29) => amdPboControl29))
		{
			long? num2 = ResolveInt64(item);
			if (num2.HasValue)
			{
				dictionary[item] = checked((int)num2.Value);
				continue;
			}
			throw new InvalidOperationException("InvalidDesiredControlValue");
		}
		return dictionary;
	}

	internal void CleanupResources(IReadOnlyDictionary<AmdPboControl, int> map)
	{
		ResetState();
		if (map == null)
		{
			return;
		}
		foreach (KeyValuePair<AmdPboControl, int> item in map)
		{
			ApplyAmdPboControl(item.Key, item.Value, UserEditMode.ProfileLoad);
			RemoveEntry2(item.Key, item.Value);
		}
		RunAction11();
	}

	private void ApplyAmdPboControl(AmdPboControl amdPboControl, int count, UserEditMode userEditMode)
	{
		switch (amdPboControl)
		{
		case AmdPboControl.Ppt:
			AddEntry(ref _pptWatts, count, amdPboControl, "PptWatts", userEditMode);
			break;
		case AmdPboControl.Tdc:
			AddEntry(ref _tdcAmps, count, amdPboControl, "TdcAmps", userEditMode);
			break;
		case AmdPboControl.Edc:
			AddEntry(ref _edcAmps, count, amdPboControl, "EdcAmps", userEditMode);
			break;
		case AmdPboControl.ThermalLimit:
			AddEntry(ref _thermalCelsius, count, amdPboControl, "ThermalCelsius", userEditMode);
			break;
		case AmdPboControl.Scalar:
			RunAction10(ref _scalar, count, amdPboControl, "Scalar", userEditMode);
			break;
		case AmdPboControl.BoostOverride:
			RunAction10(ref _boostOverrideMhz, count, amdPboControl, "BoostOverrideMhz", userEditMode);
			break;
		}
	}

	internal void ResetState()
	{
		_cache.Clear();
		__set2.Clear();
		_cache2.Clear();
		RunAction10(ref _scalar, null, AmdPboControl.Scalar, "Scalar", UserEditMode.ProfileLoad);
		RunAction10(ref _boostOverrideMhz, null, AmdPboControl.BoostOverride, "BoostOverrideMhz", UserEditMode.ProfileLoad);
		RunAction11();
	}

	private bool Validate3()
	{
		return CpuNameModelHelper.IsValidCpuNameModel(_isContentVisible, AmdPboControl.Tdc);
	}

	private string GetText()
	{
		return GetText7() ?? FormatTextString(CpuNameModelHelper.FormatText(_isContentVisible, AmdPboControl.Tdc, flag2: true, flag3: true, _isEnabled3, _hasTelemetryValidationResult));
	}

	private string GetText2()
	{
		if (_amdCurrentStateKind == (AmdCurrentStateKind)1 && !IsBusy && !IsApplying && AmdOperationHelper.GetText() == null)
		{
			if (!_isEnabled3)
			{
				return FormatTextString(CpuNameModelHelper2.FormatText(_isContentVisible));
			}
			return LocalizationService.GetString("AmdCoRebootBeforeNextCheck");
		}
		return LocalizationService.GetString("AmdActionBusyLocal");
	}

	private string GetText3()
	{
		if (IsQualificationVisible)
		{
			return GetText4();
		}
		return LocalizationService.GetString("AmdActionDeveloperOnly");
	}

	private string GetText4()
	{
		string text = AmdOperationHelper.GetText();
		if (text == null)
		{
			if (!IsBusy && !IsApplying)
			{
				if (_amdCurrentStateKind == (AmdCurrentStateKind)1)
				{
					return null;
				}
				return LocalizationService.GetString("AmdActionPageInactive");
			}
			return LocalizationService.GetString("AmdActionBusyLocal");
		}
		return string.Format(LocalizationService.GetString("AmdActionBusy"), LocalizationService.GetString(text));
	}

	private string GetText5()
	{
		string text = GetText3();
		if (text == null)
		{
			if (_isContentVisible != null)
			{
				return null;
			}
			text = LocalizationService.GetString("AmdCoPrepareFirst");
		}
		return text;
	}

	private string GetText6()
	{
		return GetText5() ?? FormatTextString(MinimumModelManagerHelper.FormatText(_isContentVisible, flag: true));
	}

	private string GetText7()
	{
		string text = GetText5();
		if (text == null)
		{
			if (!_isEnabled3)
			{
				return FormatTextString(CpuNameModelHelper2.FormatTextCpuNameModel(_isContentVisible, flag: true, flag2: true, flag3: false));
			}
			text = LocalizationService.GetString("AmdCoRebootBeforeNextCheck");
		}
		return text;
	}

	private static string FormatTextString(string value)
	{
		if (value != null)
		{
			return LocalizationService.GetString(value);
		}
		return null;
	}

	internal void RunAction2()
	{
		OnPropertyChanged("CanRunEdcQualification");
		OnPropertyChanged("CanRunThermalQualification");
		OnPropertyChanged("OwnerQualificationAvailability");
		OnPropertyChanged("CurveShaperStatus");
		string text = "PM=" + TelemetryAvailabilityText + "; D5=" + D5AvailabilityText + "; AOD=" + AodAvailabilityText + "; qualification=" + QualificationAvailabilityText + "; " + TdcQualificationAvailabilityText;
		if (_text2 != text)
		{
			_text2 = text;
			AppLogger.Info("[AmdDiagnostics] phase=Availability; " + text);
		}
		string[] array = new string[11]
		{
			"CanRunTelemetryValidation", "CanRunD5Readback", "CanRunAodDiscovery", "CanRunQualification", "CanRunTdcQualification", "TelemetryAvailabilityText", "D5AvailabilityText", "AodAvailabilityText", "QualificationAvailabilityText", "TdcQualificationAvailabilityText",
			"IsInitialLoading"
		};
		foreach (string propertyName in array)
		{
			OnPropertyChanged(propertyName);
		}
	}

	internal async Task RefreshAsync(bool enabled)
	{
		await CancelOperationAsync();
		if (enabled)
		{
			__set2.Clear();
			ResetState2();
		}
		CancellationTokenSource cts = new CancellationTokenSource();
		_cts = cts;
		int num = ++_count;
		IsBusy = true;
		ErrorMessage = null;
		Task task = null;
		try
		{
			Task<CpuNameModel> task2 = Task.Run(() => _amdCompatibilityService.ResolveCpuNameModel(cts.Token), cts.Token);
			task = (_task = task2);
			CpuNameModel cpuNameModel = await task2;
			if (num != _count || cts.IsCancellationRequested)
			{
				return;
			}
			_isContentVisible = cpuNameModel;
			_coApplyStatusText = AmdPboProductBlockRangeUnknownHelper.ResolveCSummitCPUModeManager(cpuNameModel, null, null);
			_sessionPpt = _amdPboRuntimeService2.ResolveVersionModel9(cpuNameModel);
			ReasonModel14 reasonModel = cpuNameModel.GetReasonModel14();
			uint? count = ((reasonModel == null || !reasonModel.Validate() || !reasonModel.GetFlag7()) ? null : reasonModel.GetNullable8());
			ApplyVersionModel9(_sessionPpt, count, AmdPboRecoveryHelper.QueryWmi());
			SourceModel4 sourceModel = null;
			if (cpuNameModel.GetReasonModel14()?.Validate() ?? false)
			{
				using (await AmdOperationHelper.RunSynchronizedAsync(cts.Token))
				{
					HardwareSensorService2 hardwareSensorService2 = new HardwareSensorService2();
					Task<SourceModel4> task3 = ResolveSourceModel4Async((CancellationToken cancellationTo8) => hardwareSensorService2.ResolveSourceModel4Async(cpuNameModel, AmdPboControl.Ppt, "CurrentState", _sessionPpt?.BootIdentity, cancellationTo8), cts.Token);
					AmdCurrentStateService amdCurrentStateService = this;
					Task task4;
					task = (task4 = task3);
					amdCurrentStateService._task = task4;
					sourceModel = await task3;
				}
			}
			if (num == _count && !cts.IsCancellationRequested)
			{
				ApplySourceModel4(sourceModel);
				CleanupResources2();
				RunAction3();
				_isEnabled3 = new MarkerService().GetVersionModel2() != null;
				RunAction9();
			}
		}
		catch (OperationCanceledException) when (cts.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboTuner] Capability refresh failed", exception);
			ApplySourceModel4(null);
			RunActionInt32(ref _scalar, null, AmdPboControl.Scalar, "Scalar", "Unavailable");
			RunActionInt32(ref _boostOverrideMhz, null, AmdPboControl.BoostOverride, "BoostOverrideMhz", "Unavailable");
			ErrorMessage = LocalizationService.GetString("AmdPboRefreshFailed");
		}
		finally
		{
			if (_cts == cts)
			{
				_cts = null;
			}
			if (_task == task)
			{
				_task = null;
			}
			cts.Dispose();
			if (num == _count)
			{
				IsBusy = false;
				RunAction6();
			}
		}
	}

	internal static async Task<SourceModel4> ResolveSourceModel4Async(Func<CancellationToken, Task<SourceModel4>> selector, CancellationToken cancellationToken)
	{
		SourceModel4 sourceModel = null;
		for (int num = 1; num <= 3; num++)
		{
			cancellationToken.ThrowIfCancellationRequested();
			sourceModel = await selector(cancellationToken);
			cancellationToken.ThrowIfCancellationRequested();
			object arg;
			object obj;
			if (!(sourceModel?.GetFlag2() ?? false) || sourceModel.GetText5() != null || !new float?[4]
			{
				sourceModel.GetNullable2(),
				sourceModel.GetNullable3(),
				sourceModel.GetNullable(),
				sourceModel.GetNullable4()
			}.All((float? value33) => value33.HasValue && value33.GetValueOrDefault() > 0f && value33 <= 4.2949673E+09f && !float.IsInfinity(value33.Value)))
			{
				arg = num;
				SourceModel4 sourceModel2 = sourceModel;
				if (sourceModel2 != null)
				{
					obj = sourceModel2.GetText3();
					if (obj != null)
					{
						goto IL_0141;
					}
				}
				obj = "Unavailable";
				goto IL_0141;
			}
			return sourceModel;
			IL_0141:
			SourceModel4 sourceModel3 = sourceModel;
			object obj2;
			if (sourceModel3 != null)
			{
				obj2 = sourceModel3.GetText5();
				if (obj2 != null)
				{
					goto IL_015d;
				}
			}
			obj2 = "IncompleteLimits";
			goto IL_015d;
			IL_015d:
			AppLogger.Info($"[AmdCurrentState] phase=ReadLimits; attempt={arg}; status={obj}; reason={obj2}; hardware_writes=0");
			if (num < 3)
			{
				await Task.Delay(150 * num, cancellationToken);
			}
		}
		return sourceModel;
	}

	internal async Task UpdateAsync3()
	{
		if (Validate4())
		{
			await RefreshAsync(enabled: false);
		}
	}

	private void RunAction3()
	{
		ReasonModel14 reasonModel = _isContentVisible?.GetReasonModel14();
		int? count = null;
		checked
		{
			if (reasonModel != null && reasonModel.Validate() && reasonModel.GetFlag8())
			{
				float? nullable = reasonModel.GetNullable9();
				if (nullable.HasValue)
				{
					float valueOrDefault = nullable.GetValueOrDefault();
					if (valueOrDefault > 0f && !float.IsNaN(valueOrDefault) && !float.IsInfinity(valueOrDefault))
					{
						count = (int)Math.Round(valueOrDefault);
					}
				}
			}
			RunActionInt32(ref _scalar, count, AmdPboControl.Scalar, "Scalar", "RSMU/0x6D");
			int? count2 = null;
			if (reasonModel != null && reasonModel.Validate() && reasonModel.GetFlag7())
			{
				uint? nullable2 = reasonModel.GetNullable8();
				if (nullable2.HasValue)
				{
					uint valueOrDefault2 = nullable2.GetValueOrDefault();
					nullable2 = _boostBaselineText;
					if (nullable2.HasValue)
					{
						uint valueOrDefault3 = nullable2.GetValueOrDefault();
						count2 = (int)(unchecked((long)valueOrDefault2) - unchecked((long)valueOrDefault3));
					}
				}
			}
			RunActionInt32(ref _boostOverrideMhz, count2, AmdPboControl.BoostOverride, "BoostOverrideMhz", $"RSMU/0x6E; base={_boostBaselineText}; absolute={reasonModel?.GetNullable8()}");
			RunAction11();
		}
	}

	private bool ContainsItem(AmdPboControl amdPboControl)
	{
		if (!__set2.Contains(amdPboControl))
		{
			if (_cache.ContainsKey(amdPboControl))
			{
				return ResolveInt64(amdPboControl) != CreateInt64(amdPboControl);
			}
			return false;
		}
		return true;
	}

	private void RunActionInt32(ref int? value, int? count, AmdPboControl amdPboControl, string text3, string text4)
	{
		RemoveEntry(amdPboControl, count);
		bool flag = ContainsItem(amdPboControl);
		RemoveEntry2(amdPboControl, count);
		if (!flag)
		{
			RunAction10(ref value, count, amdPboControl, text3, UserEditMode.ProgrammaticRefresh);
		}
		RemoveEntry3(amdPboControl);
		AppLogger.Info($"[AmdCurrentState] control={amdPboControl}; value={count}; source={text4}; valid={count.HasValue}; preserved_edits={flag}");
	}

	internal void ApplySourceModel4(SourceModel4 sourceModel4)
	{
		ApplyDouble(ref _pptWatts, AmdPboControl.Ppt, "PptWatts", sourceModel4, "PM/0x08");
		ApplyDouble(ref _tdcAmps, AmdPboControl.Tdc, "TdcAmps", sourceModel4, "PM/0x20");
		ApplyDouble(ref _edcAmps, AmdPboControl.Edc, "EdcAmps", sourceModel4, "PM/0xF4");
		ApplyDouble(ref _thermalCelsius, AmdPboControl.ThermalLimit, "ThermalCelsius", sourceModel4, "PM/0x28");
		RunAction11();
	}

	private void ApplyDouble(ref double value, AmdPboControl amdPboControl, string text2, SourceModel4 sourceModel4, string text4)
	{
		float? num = ((sourceModel4 == null || !sourceModel4.GetFlag2() || sourceModel4.GetText5() != null) ? null : sourceModel4.ResolveSingle(amdPboControl));
		double num2 = ((!num.HasValue || !(num > 0f) || !(num <= 4.2949673E+09f) || float.IsInfinity(num.Value)) ? double.NaN : Math.Round(num.Value));
		checked
		{
			RemoveEntry(amdPboControl, double.IsNaN(num2) ? null : new long?((long)num2));
			bool flag = ContainsItem(amdPboControl);
			RemoveEntry2(amdPboControl, double.IsNaN(num2) ? null : new long?((long)num2));
			if (!flag)
			{
				AddEntry(ref value, num2, amdPboControl, text2, UserEditMode.ProgrammaticRefresh);
			}
			RemoveEntry3(amdPboControl);
			AppLogger.Info($"[AmdCurrentState] control={amdPboControl}; value={num2}; source={text4}; valid={!double.IsNaN(num2)}; preserved_edits={flag}");
		}
	}

	internal void ApplyUInt32(uint value)
	{
		AddEntry(ref _pptWatts, value, AmdPboControl.Ppt, "PptWatts", UserEditMode.ProgrammaticRefresh);
		RemoveEntry2(AmdPboControl.Ppt, value);
	}

	internal void ApplyUInt322(uint value)
	{
		_boostBaselineText = value;
		CleanupResources2();
	}

	internal void SetIsBusy(bool enabled)
	{
		IsBusy = enabled;
	}

	internal void ApplyCpuNameModel(CpuNameModel cpuNameModel, IReadOnlyList<CSummitCPUModeManager> items, uint? count2)
	{
		_isContentVisible = cpuNameModel;
		_coApplyStatusText = items;
		_boostBaselineText = count2;
		CleanupResources2();
		RunAction3();
	}

	internal bool Validate4()
	{
		lock (_syncRoot)
		{
			if (_isEnabled)
			{
				return false;
			}
			_amdCurrentStateKind = (AmdCurrentStateKind)1;
			__set.Add(this);
		}
		CleanupResources2();
		return true;
	}

	internal async Task RemoveEntryAsync()
	{
		_amdCurrentStateKind = (AmdCurrentStateKind)3;
		await CancelOperationAsync();
		_amdCurrentStateKind = (AmdCurrentStateKind)0;
		lock (_syncRoot)
		{
			__set.Remove(this);
		}
		CleanupResources2();
	}

	internal static void RunAction4()
	{
		AmdCurrentStateService[] array;
		lock (_syncRoot)
		{
			_isEnabled = true;
			array = new List<AmdCurrentStateService>(__set).ToArray();
		}
		AmdCurrentStateService[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].CancelOperation();
		}
	}

	internal IReadOnlyDictionary<AmdPboControl, int> GetReadOnlyDictionary2()
	{
		Dictionary<AmdPboControl, int> dictionary = new Dictionary<AmdPboControl, int>();
		foreach (AmdPboControl item in _hasPendingApplyPlan.OrderBy((AmdPboControl amdPboControl34) => amdPboControl34))
		{
			long? num = ResolveInt64(item);
			if (num.HasValue && num.Value >= -2147483648L && num.Value <= 2147483647L)
			{
				ControlModel2 controlModel = ResolveControlModel2(item);
				if (controlModel.Range == null || controlModel.Range.ContainsItem(num.Value))
				{
					dictionary[item] = checked((int)num.Value);
				}
			}
		}
		return dictionary;
	}

	internal void ResetState2()
	{
		_cache.Clear();
		RunActionString(new string[3] { "ApplyPreviewText", "HasPendingApplyPlan", "CanApplyPpt" });
		RunAction11();
	}

	internal AmdPboApplyNothingSelectedService ResolveAmdPboApplyNothingSelectedService(string value)
	{
		if (value == null)
		{
			value = Guid.NewGuid().ToString("N");
		}
		_exceptionHandler.RunAction("[AmdApplyClick] tx_id=" + value + ";");
		_callback?.Invoke("ApplyClick");
		Dictionary<AmdPboControl, int> dictionary = GetReadOnlyDictionary2().ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair36) => keyValuePair36.Key, (KeyValuePair<AmdPboControl, int> keyValuePair37) => keyValuePair37.Value);
		uint valueOrDefault = _boostBaselineText.GetValueOrDefault();
		string text = AmdPboRuntimeService2.ComputeHash(dictionary, valueOrDefault);
		_exceptionHandler.RunAction($"[AmdApplyFreeze] tx_id={value}; stage=ui; command_can_execute={CanApplyPpt}; busy={IsBusy || IsApplying}; " + "selected_controls=" + string.Join(",", _hasPendingApplyPlan) + "; pending_controls=" + string.Join(",", dictionary.Keys) + "; editor_values=" + string.Join(",", dictionary.OrderBy((KeyValuePair<AmdPboControl, int> keyValuePair38) => keyValuePair38.Key).Select((KeyValuePair<AmdPboControl, int> keyValuePair39) => $"{keyValuePair39.Key}:{keyValuePair39.Value}")) + "; " + $"boost_base_mhz={valueOrDefault}; plan_hash={text};");
		_callback?.Invoke("ApplyFreeze");
		return new AmdPboApplyNothingSelectedService(value, dictionary, valueOrDefault, text, _isContentVisible);
	}

	internal async Task UpdateAsync4()
	{
		await CleanupResourcesAsync(ResolveAmdPboApplyNothingSelectedService(null), flag: false);
	}

	internal bool GetFlag3()
	{
		return _flag3;
	}

	private void SetFlag2(bool enabled)
	{
		_flag3 = enabled;
	}

	internal void RunAction5()
	{
		if (__value == null)
		{
			Dictionary<AmdPboControl, int> map = _cache2.Where(IsValidKeyValuePair).ToDictionary((KeyValuePair<AmdPboControl, long> keyValuePair40) => keyValuePair40.Key, (KeyValuePair<AmdPboControl, long> keyValuePair41) => (int)keyValuePair41.Value);
			uint valueOrDefault = _boostBaselineText.GetValueOrDefault();
			__value = new AmdPboApplyNothingSelectedService(Guid.NewGuid().ToString("N"), map, valueOrDefault, AmdPboRuntimeService2.ComputeHash(map, valueOrDefault), _isContentVisible);
		}
	}

	internal bool Validate5()
	{
		AmdPboApplyNothingSelectedService _value = __value;
		if (_value == null)
		{
			return false;
		}
		return _value.GetReadOnlyDictionary().Count > 0;
	}

	internal bool ContainsItem2()
	{
		bool flag;
		if (flag = __value != null && !GetFlag2() && !IsBusy && !IsApplying)
		{
			AmdCurrentStateKind amdCurrentStateKind = _amdCurrentStateKind;
			bool flag2 = (uint)(amdCurrentStateKind - 1) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			if (Validate5())
			{
				if (BoosterX.Core.CpuNameModelHelper.FormatText(__value.GetCpuNameModel()) == BoosterX.Core.CpuNameModelHelper.FormatText(_isContentVisible) && (!__value.GetReadOnlyDictionary().ContainsKey(AmdPboControl.BoostOverride) || __value.GetUInt32() == _boostBaselineText) && _isContentVisible.GetFlag4() && _isContentVisible.State == NotAmdMode.ReadyForValidatedRuntimeTuning)
				{
					return __value.GetReadOnlyDictionary().All(IsValidKeyValuePair2);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal AmdPboApplyNothingSelectedService GetAmdPboApplyNothingSelectedService()
	{
		if (ContainsItem2())
		{
			return new AmdPboApplyNothingSelectedService(Guid.NewGuid().ToString("N"), __value.GetReadOnlyDictionary(), __value.GetUInt32(), __value.GetText(), _isContentVisible);
		}
		return null;
	}

	internal async Task CleanupResourcesAsync(AmdPboApplyNothingSelectedService input, bool flag)
	{
		SetFlag2(enabled: false);
		if (input?.GetReadOnlyDictionary() != null && input.GetReadOnlyDictionary().Count != 0)
		{
			Dictionary<AmdPboControl, int> map = input.GetReadOnlyDictionary().ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair42) => keyValuePair42.Key, (KeyValuePair<AmdPboControl, int> keyValuePair43) => keyValuePair43.Value);
			CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
			Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> task = null;
			bool flag2 = false;
			try
			{
				IsApplying = true;
				ApplyMessage = null;
				task = (Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4>)(_task = _amdPboRuntimeService2.ResolveReasonModel4Async4(input.GetCpuNameModel() ?? _isContentVisible, map, cancellationTokenSource.Token, input.GetTxId(), input.GetUInt32(), input.GetText()));
				BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel = await task;
				SetFlag2(reasonModel.Status == BlockedMode3.Applied);
				flag2 = true;
				RemoveEntryReasonModel4(reasonModel, flag);
				_callback?.Invoke("BeforeUiRefresh");
				_sessionPpt = _amdPboRuntimeService2.ResolveVersionModel9(_isContentVisible);
				ApplyMessage = LocalizationService.GetString(reasonModel.Status switch
				{
					BlockedMode3.Applied => "AmdPboApplyAccepted", 
					BlockedMode3.CommandRejected => "AmdPboApplyRejected", 
					BlockedMode3.TransportAmbiguous => "AmdPboApplyAmbiguous", 
					_ => "AmdPboApplyBlocked", 
				});
				OnPropertyChanged("SessionPpt");
				OnPropertyChanged("SessionTdc");
				OnPropertyChanged("SessionEdc");
				OnPropertyChanged("SessionThermal");
				return;
			}
			catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
			{
				if (!flag2)
				{
					_exceptionHandler.RunAction("[AmdApplyResult] tx_id=" + input.GetTxId() + "; result=Cancelled; command_attempted=false;");
				}
				return;
			}
			catch (Exception ex2)
			{
				_exceptionHandler.RunActionString("[AmdApplyException] tx_id=" + input.GetTxId() + "; stage=ui-await; type=" + ex2.GetType().Name + "; message=" + ex2.Message, ex2);
				if (!flag2)
				{
					_exceptionHandler.RunAction("[AmdApplyResult] tx_id=" + input.GetTxId() + "; result=Failed; reason=UnhandledException; command_attempted=unknown;");
				}
				ApplyMessage = LocalizationService.GetString("AmdPboApplyAmbiguous");
				return;
			}
			finally
			{
				if (_cts == cancellationTokenSource)
				{
					_cts = null;
				}
				if (_task == task)
				{
					_task = null;
				}
				cancellationTokenSource.Dispose();
				IsApplying = false;
			}
		}
		ExceptionHandler exceptionHandler = _exceptionHandler;
		object obj;
		if (input != null)
		{
			obj = input.GetTxId();
			if (obj != null)
			{
				goto IL_00e3;
			}
		}
		obj = "-";
		goto IL_00e3;
		IL_00e3:
		exceptionHandler.RunAction("[AmdApplyResult] tx_id=" + (string)obj + "; result=Blocked; reason=FrozenPlanEmpty; command_attempted=false;");
		ApplyMessage = LocalizationService.GetString("AmdPboApplyNothingSelected");
	}

	internal async Task CleanupResourcesAsyncAmdPboControl(AmdPboControl amdPboControl, Func<BoosterX.Core.CpuNameModel, bool> selector)
	{
		if (amdPboControl switch
		{
			AmdPboControl.Tdc => !CanRunTdcQualification, 
			AmdPboControl.Edc => !CanRunEdcQualification, 
			AmdPboControl.ThermalLimit => !CanRunThermalQualification, 
			_ => true, 
		} || !(await ValidateAsync(enabled: false)))
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
		IsBusy = true;
		ErrorMessage = null;
		_hasQualificationResult = null;
		OnPropertyChanged("HasQualificationResult");
		OnPropertyChanged("QualificationResult");
		Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> task = null;
		try
		{
			task = (Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2>)(_task = new AmdPboControlQualificationService().ResolveReasonModel2Async(_isContentVisible, amdPboControl, flag2: true, selector, cancellationTokenSource.Token));
			_hasQualificationResult = await task;
			_isEnabled3 = new MarkerService().GetVersionModel2() != null;
			OnPropertyChanged("HasQualificationResult");
			OnPropertyChanged("QualificationResult");
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboControlQualification] Qualification workflow failed before a classified result", exception);
			ErrorMessage = LocalizationService.GetString((new MarkerService().GetVersionModel2()?.CommandAttempted ?? false) ? "AmdPboQualificationUnexpectedFailure" : "AmdPboQualificationUnexpectedPreWriteFailure");
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			if (_task == task)
			{
				_task = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
			RunAction8();
		}
	}

	internal async Task CleanupResourcesAsyncCpuNameModel4(Func<CpuNameModel4, bool> selector)
	{
		if (!(await ValidateAsync(enabled: false)))
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
		IsBusy = true;
		ErrorMessage = null;
		_hasQualificationResult = null;
		OnPropertyChanged("HasQualificationResult");
		OnPropertyChanged("QualificationResult");
		Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> task = null;
		try
		{
			AmdPboHardwareQualificationService amdPboHardwareQualificationService = new AmdPboHardwareQualificationService();
			task = (Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2>)(_task = amdPboHardwareQualificationService.ResolveReasonModel2Async(_isContentVisible, flag: true, selector, cancellationTokenSource.Token));
			_hasQualificationResult = await task;
			_isEnabled3 = new MarkerService().GetVersionModel2() != null;
			OnPropertyChanged("HasQualificationResult");
			OnPropertyChanged("QualificationResult");
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboHardwareQualification] Qualification workflow failed before a classified result", exception);
			ErrorMessage = LocalizationService.GetString((new MarkerService().GetVersionModel2()?.CommandAttempted ?? false) ? "AmdPboQualificationUnexpectedFailure" : "AmdPboQualificationUnexpectedPreWriteFailure");
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			if (_task == task)
			{
				_task = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
			RunAction8();
		}
	}

	internal async Task CleanupResourcesAsync2()
	{
		if (!CanRunTelemetryValidation || !(await ValidateAsync(enabled: false)))
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
		IsBusy = true;
		ErrorMessage = null;
		_hasTelemetryValidationResult = null;
		OnPropertyChanged("HasTelemetryValidationResult");
		OnPropertyChanged("TelemetryValidationResult");
		OnPropertyChanged("CanRunTdcQualification");
		Task<SourceModel7> task = null;
		try
		{
			task = (Task<SourceModel7>)(_task = new AmdPboPmLayoutService().ResolveSourceModel7Async(_isContentVisible, cancellationTokenSource.Token));
			_hasTelemetryValidationResult = await task;
			OnPropertyChanged("HasTelemetryValidationResult");
			OnPropertyChanged("TelemetryValidationResult");
			OnPropertyChanged("CanRunTdcQualification");
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdPboPmLayout] Read-only telemetry validation failed", exception);
			ErrorMessage = LocalizationService.GetString("AmdPboPmDiagnosticFailed");
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			if (_task == task)
			{
				_task = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
			RunAction8();
		}
	}

	internal async Task CleanupResourcesAsync3()
	{
		bool flag;
		if (!(flag = !CanRunD5Readback))
		{
			flag = !(await ValidateAsync(enabled: false));
		}
		if (flag)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
		IsBusy = true;
		ErrorMessage = null;
		_hasD5ReadbackResult = null;
		OnPropertyChanged("HasD5ReadbackResult");
		OnPropertyChanged("D5ReadbackResult");
		Task<CpuIdentityModel> task = null;
		try
		{
			task = (Task<CpuIdentityModel>)(_task = Task.Run((Func<CpuIdentityModel>)CreateCpuIdentityModel, cancellationTokenSource.Token));
			_hasD5ReadbackResult = await task;
			OnPropertyChanged("HasD5ReadbackResult");
			OnPropertyChanged("D5ReadbackResult");
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdCoD5ReadOnly] UI diagnostic failed", exception);
			ErrorMessage = LocalizationService.GetString("AmdPboD5ReadbackFailed");
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			if (_task == task)
			{
				_task = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
			RunAction8();
		}
	}

	internal async Task CleanupResourcesAsync4()
	{
		bool flag;
		if (!(flag = !CanRunAodDiscovery))
		{
			flag = !(await ValidateAsync(enabled: false));
		}
		if (flag)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = (_cts = new CancellationTokenSource());
		IsBusy = true;
		ErrorMessage = null;
		_hasAodDiscoveryResult = null;
		OnPropertyChanged("HasAodDiscoveryResult");
		OnPropertyChanged("AodDiscoveryResult");
		Task<CoreController30Manager> task = null;
		try
		{
			task = (Task<CoreController30Manager>)(_task = Task.Run(() => new AmdAodReadOnlyService().GetCoreController30Manager(), cancellationTokenSource.Token));
			_hasAodDiscoveryResult = await task;
			BoosterX.Core.UInt32Manager uInt32Manager = BoosterX.Core.UInt32Manager.Create(_hasAodDiscoveryResult, null);
			AppLogger.Info("[AmdAodProvider] hardware_writes=0; " + uInt32Manager.BuildText());
			OnPropertyChanged("HasAodDiscoveryResult");
			OnPropertyChanged("AodDiscoveryResult");
		}
		catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[AmdAodReadOnly] UI diagnostic failed", exception);
			ErrorMessage = LocalizationService.GetString("AmdPboAodDiscoveryFailed");
		}
		finally
		{
			if (_cts == cancellationTokenSource)
			{
				_cts = null;
			}
			if (_task == task)
			{
				_task = null;
			}
			cancellationTokenSource.Dispose();
			IsBusy = false;
			RunAction8();
		}
	}

	internal async Task CancelOperationAsync()
	{
		_count++;
		Task task = _task;
		_cts?.Cancel();
		_cts = null;
		if (task != null)
		{
			try
			{
				await task;
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[AmdPboTuner] Active operation failed while stopping", exception);
			}
			if (_task == task)
			{
				_task = null;
			}
		}
		await CancelOperationAsyncBoolean(enabled: false);
	}

	private void RunAction6()
	{
		if (_amdCurrentStateKind == (AmdCurrentStateKind)1 && _isContentVisible != null && _cts2 == null)
		{
			RunAction7();
			_cts2 = new CancellationTokenSource();
			_task2 = ApplyCancellationTokenAsync(_cts2.Token);
		}
	}

	internal async Task<bool> ValidateAsync(bool enabled)
	{
		if (_amdCurrentStateKind != (AmdCurrentStateKind)1)
		{
			return false;
		}
		_amdCurrentStateKind = (AmdCurrentStateKind)2;
		await CancelOperationAsyncBoolean(enabled);
		if (enabled && _amdCurrentStateKind == (AmdCurrentStateKind)2)
		{
			_cts2 = new CancellationTokenSource();
			_task2 = ApplyCancellationTokenAsync(_cts2.Token);
		}
		return _amdCurrentStateKind == (AmdCurrentStateKind)2;
	}

	private void RunAction7()
	{
		_isEnabled2 = _isEnabled2 || !_factory();
		if (_isEnabled2)
		{
			_callback3();
		}
	}

	internal Task<DateTimeManager4> CreateDateTimeManager4Async(CancellationToken cancellationToken)
	{
		return LibreHardwareService.ResolveDateTimeManager4Async(_factory2, RunAction7, TimeSpanManager._duration, TimeSpan.FromSeconds(5.0), cancellationToken);
	}

	internal void Subscribe(Action callback)
	{
		Action action = _callback4;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, callback);
			action = Interlocked.CompareExchange(ref _callback4, value, action2);
		}
		while ((object)action != action2);
	}

	internal void Unsubscribe(Action callback)
	{
		Action action = _callback4;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, callback);
			action = Interlocked.CompareExchange(ref _callback4, value, action2);
		}
		while ((object)action != action2);
	}

	internal void RunAction8()
	{
		if (_amdCurrentStateKind == (AmdCurrentStateKind)2)
		{
			_amdCurrentStateKind = (AmdCurrentStateKind)1;
			CleanupResources2();
			RunAction6();
			RunAction2();
		}
	}

	internal void CancelOperation()
	{
		Monitor.CancelOperation();
		_amdCurrentStateKind = (AmdCurrentStateKind)3;
		_count++;
		_cts?.Cancel();
		_cts2?.Cancel();
	}

	private async Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		try
		{
			while (!cancellationToken.IsCancellationRequested)
			{
				await Task.Delay(650, cancellationToken);
				if (!_factory())
				{
					RunAction7();
				}
				_callback4?.Invoke();
				if (_amdCurrentStateKind != (AmdCurrentStateKind)2 || !Monitor.IsActive)
				{
					SingleManager5 singleManager = ((_amdCurrentStateKind != (AmdCurrentStateKind)2) ? (await Task.Run(_factory3, cancellationToken)) : AmdPboRuntimeHelper.ResolveSingleManager5(_factory2()));
					SingleManager5 singleManager2 = singleManager;
					if (cancellationToken.IsCancellationRequested)
					{
						break;
					}
					ApplySingleManager5(singleManager2);
				}
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
	}

	private async Task CancelOperationAsyncBoolean(bool enabled)
	{
		CancellationTokenSource cts = _cts2;
		Task task = _task2;
		_cts2 = null;
		_task2 = null;
		cts?.Cancel();
		if (task != null)
		{
			try
			{
				await task;
			}
			catch (OperationCanceledException)
			{
			}
		}
		cts?.Dispose();
		if (!enabled)
		{
			if (_isEnabled2)
			{
				_callback2();
			}
			_isEnabled2 = false;
		}
	}

	private void RunAction9()
	{
		OnPropertyChanged("IsContentVisible");
		OnPropertyChanged("CpuName");
		OnPropertyChanged("CpuSummary");
		OnPropertyChanged("CodeName");
		OnPropertyChanged("Family");
		OnPropertyChanged("Model");
		OnPropertyChanged("SmuVersion");
		OnPropertyChanged("PboStatus");
		OnPropertyChanged("IsProcessorUnsupported");
		OnPropertyChanged("Reason");
		OnPropertyChanged("SessionPpt");
		OnPropertyChanged("SessionTdc");
		OnPropertyChanged("SessionEdc");
		OnPropertyChanged("SessionThermal");
		OnPropertyChanged("CanApplyPpt");
		OnPropertyChanged("CanApplyTdc");
		OnPropertyChanged("CanApplyEdc");
		OnPropertyChanged("CanApplyThermal");
		OnPropertyChanged("CanApplyScalar");
		OnPropertyChanged("CanApplyBoost");
		OnPropertyChanged("PptBlockReason");
		OnPropertyChanged("TdcBlockReason");
		OnPropertyChanged("EdcBlockReason");
		OnPropertyChanged("ThermalBlockReason");
		OnPropertyChanged("ScalarBlockReason");
		OnPropertyChanged("BoostBlockReason");
		OnPropertyChanged("MinimumBoostDeltaMhz");
		OnPropertyChanged("MaximumBoostDeltaMhz");
		OnPropertyChanged("BoostBaselineText");
		OnPropertyChanged("CoApplyStatusText");
		OnPropertyChanged("ObservedTdcProvenance");
		OnPropertyChanged("ObservedPptProvenance");
		OnPropertyChanged("ObservedEdcProvenance");
		OnPropertyChanged("CanRunQualification");
		OnPropertyChanged("CanRunTdcQualification");
		OnPropertyChanged("CanRunTelemetryValidation");
		OnPropertyChanged("CanRunD5Readback");
		OnPropertyChanged("CanRunAodDiscovery");
		OnPropertyChanged("HasTelemetryValidationResult");
		OnPropertyChanged("TelemetryValidationResult");
		OnPropertyChanged("HasD5ReadbackResult");
		OnPropertyChanged("D5ReadbackResult");
		OnPropertyChanged("HasAodDiscoveryResult");
		OnPropertyChanged("AodDiscoveryResult");
		OnPropertyChanged("HasQualificationResult");
		OnPropertyChanged("QualificationResult");
	}

	private static string FormatTextSingle(float? value, string text, AmdPboControl? amdPboControl)
	{
		if (!IsValidSingle(value))
		{
			return LocalizationService.GetString("AmdPboUnavailable");
		}
		return $"{value.Value:F1} {text}";
	}

	private static bool IsValidSingle(float? value)
	{
		if (value.HasValue && !float.IsNaN(value.Value))
		{
			return !float.IsInfinity(value.Value);
		}
		return false;
	}

	private static string FormatText2(float? value, AmdPboControl amdPboControl, string text2)
	{
		if (!IsValidSingle(value))
		{
			return LocalizationService.GetString((amdPboControl == AmdPboControl.Edc) ? "AmdPboObservedReasonNoVerifier" : "AmdPboObservedReasonUnavailable") + Environment.NewLine + LocalizationService.GetString(text2);
		}
		return LocalizationService.GetString(text2);
	}

	private bool IsValidAmdPboControl(AmdPboControl amdPboControl, double amount)
	{
		if (_amdCurrentStateKind == (AmdCurrentStateKind)1 && !IsBusy && !IsApplying && BoosterX.Core.CpuNameModelHelper2.IsValidCpuNameModel3(_isContentVisible, amdPboControl) && IsValidAmdPboControl2(amdPboControl) && !double.IsNaN(amount) && !double.IsInfinity(amount))
		{
			return ResolveControlModel2(amdPboControl).Range?.ContainsItem((long)Math.Round(amount)) ?? false;
		}
		return false;
	}

	private ControlModel2 ResolveControlModel2(AmdPboControl amdPboControl)
	{
		if (!_readOnlyDictionary.TryGetValue(amdPboControl, out var value))
		{
			return new ControlModel2
			{
				Control = amdPboControl,
				Reason = "AmdPboProductBlockProtocolUnknown"
			};
		}
		return value;
	}

	private bool IsValidAmdPboControl2(AmdPboControl amdPboControl)
	{
		return ResolveControlModel2(amdPboControl).ProductEnabled;
	}

	private string FormatTextAmdPboControl(AmdPboControl amdPboControl)
	{
		return AmdStartupGuardHelper2.FormatTextString(ResolveControlModel2(amdPboControl).Reason);
	}

	private void CleanupResources2()
	{
		bool flag = _amdCurrentStateKind != (AmdCurrentStateKind)1 || IsBusy || IsApplying;
		_readOnlyDictionary = AmdPboProductBlockBusyHelper.ResolveControlModel2(_isContentVisible, _coApplyStatusText, _boostBaselineText, flag, "AmdPboProductBlockBusy").ToDictionary((ControlModel2 controlModel245) => controlModel245.Control);
		foreach (ControlModel2 value in _readOnlyDictionary.Values)
		{
			AppLogger.Info("[AmdControlAvailability] " + value.GetText());
		}
		RunActionString(new string[6] { "PptRange", "TdcRange", "EdcRange", "ThermalRange", "ScalarRange", "BoostRange" });
		RunActionString(new string[16]
		{
			"IsContentVisible", "CanApplyPpt", "CanApplyTdc", "CanApplyEdc", "CanApplyThermal", "CanApplyScalar", "CanApplyBoost", "MinimumBoostDeltaMhz", "MaximumBoostDeltaMhz", "BoostBaselineText",
			"PptBlockReason", "TdcBlockReason", "EdcBlockReason", "ThermalBlockReason", "ScalarBlockReason", "BoostBlockReason"
		});
		RunAction11();
	}

	private string FormatText3(AmdPboControl amdPboControl, double amount)
	{
		if (_isContentVisible == null)
		{
			return null;
		}
		bool flag = IsBusy || IsApplying || _amdCurrentStateKind != (AmdCurrentStateKind)1;
		MinimumModel2 range = ResolveControlModel2(amdPboControl).Range;
		bool flag2 = range != null;
		bool flag3 = !double.IsNaN(amount) && !double.IsInfinity(amount) && (range?.ContainsItem((long)Math.Round(amount)) ?? false);
		return AmdStartupGuardHelper2.FormatTextString(AmdStartupGuardHelper2.FormatTextCSummitCPUModeManager(_coApplyStatusText.FirstOrDefault((CSummitCPUModeManager cSummitCPUMode16) => cSummitCPUMode16.GetAmdPboControl() == amdPboControl), flag2, flag3, flag));
	}

	private UInt32Entry ResolveUInt32Entry(AmdPboControl amdPboControl)
	{
		MinimumModel2 range = ResolveControlModel2(amdPboControl).Range;
		if (range != null)
		{
			return new UInt32Entry((uint)range.Minimum, (uint)range.Maximum, (uint)range.Step);
		}
		return new UInt32Entry(0u, 0u, 1u);
	}

	private void AddEntry(ref double value, double amount, AmdPboControl amdPboControl, string text3, UserEditMode userEditMode)
	{
		double num = ((double.IsNaN(amount) || double.IsInfinity(amount)) ? amount : Math.Round(amount));
		if (userEditMode == UserEditMode.UserEdit)
		{
			if (!double.IsNaN(num) && !double.IsInfinity(num))
			{
				__set2.Remove(amdPboControl);
			}
			else
			{
				__set2.Add(amdPboControl);
			}
		}
		SetFlag(userEditMode != UserEditMode.UserEdit);
		bool flag;
		try
		{
			flag = SetProperty(ref value, num, text3, null, Array.Empty<string>());
		}
		finally
		{
			SetFlag(enabled: false);
		}
		RunActionString(new string[8] { "PptEditorValue", "TdcEditorValue", "EdcEditorValue", "ThermalEditorValue", "HasPptValue", "HasTdcValue", "HasEdcValue", "HasThermalValue" });
		ApplyAmdPboControl2(amdPboControl, num, userEditMode, flag);
	}

	private void RunAction10(ref int? value, int? count, AmdPboControl amdPboControl, string text3, UserEditMode userEditMode)
	{
		SetFlag(userEditMode != UserEditMode.UserEdit);
		bool flag;
		try
		{
			flag = SetProperty(ref value, count, text3, null, Array.Empty<string>());
		}
		finally
		{
			SetFlag(enabled: false);
		}
		RunActionString(new string[2] { "HasScalarValue", "HasBoostValue" });
		RemoveEntryAmdPboControl(amdPboControl, count, userEditMode, flag);
	}

	private void ApplyAmdPboControl2(AmdPboControl amdPboControl, double? amount, UserEditMode userEditMode, bool flag3)
	{
		long? count = null;
		if (amount.HasValue && !double.IsNaN(amount.Value) && !double.IsInfinity(amount.Value))
		{
			double num = Math.Round(amount.Value);
			if (num >= -9.223372036854776E+18 && num <= 9.223372036854776E+18)
			{
				count = (long)num;
			}
		}
		RemoveEntryAmdPboControl(amdPboControl, count, userEditMode, flag3);
	}

	private void RemoveEntryAmdPboControl(AmdPboControl amdPboControl, long? count, UserEditMode userEditMode, bool flag3)
	{
		if (userEditMode == UserEditMode.UserEdit)
		{
			long value;
			long? count2 = (_cache.TryGetValue(amdPboControl, out value) ? new long?(value) : null);
			if (count.HasValue)
			{
				_cache[amdPboControl] = count.Value;
			}
			else
			{
				_cache.Remove(amdPboControl);
			}
			ApplyAmdPboControl3(amdPboControl, userEditMode, count2, count);
		}
		else if (flag3)
		{
			ApplyAmdPboControl3(amdPboControl, userEditMode, null, count);
		}
		if (flag3 || userEditMode == UserEditMode.UserEdit)
		{
			RunActionString(new string[12]
			{
				"ApplyPreviewText", "HasPendingApplyPlan", "CanApplyPpt", "CanApplyTdc", "CanApplyEdc", "CanApplyThermal", "PptBlockReason", "TdcBlockReason", "EdcBlockReason", "ThermalBlockReason",
				"ScalarBlockReason", "BoostBlockReason"
			});
			RunAction11();
		}
	}

	private static void ApplyAmdPboControl3(AmdPboControl amdPboControl, UserEditMode userEditMode, long? count2, long? count3)
	{
		if (userEditMode != 0 && count2 == count3)
		{
			return;
		}
		object arg = amdPboControl;
		object arg2 = userEditMode;
		object obj;
		if (count2.HasValue)
		{
			obj = count2.GetValueOrDefault().ToString();
			if (obj != null)
			{
				goto IL_0062;
			}
		}
		obj = "-";
		goto IL_0062;
		IL_0062:
		string text = $"[AmdControlEdit] control={arg}; origin={arg2}; old={obj}; ";
		object obj2;
		if (count3.HasValue)
		{
			obj2 = count3.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_0092;
			}
		}
		obj2 = "-";
		goto IL_0092;
		IL_0092:
		AppLogger.Info(text + $"new={obj2}; semantic_changed={count2 != count3};");
	}

	private void RemoveEntryReasonModel4(BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel4, bool flag)
	{
		BlockedMode3 status = reasonModel4.Status;
		if ((uint)(status - 1) > 1u)
		{
			return;
		}
		foreach (BoosterX.Modules.Common.Utils.Hardware.StatusModel2 item in reasonModel4.GetReadOnlyList().Where((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel246) => statusModel246.Status == BlockedMode3.Applied))
		{
			RemoveEntry2(item.GetAmdPboControl(), item.GetNumber());
			if (flag)
			{
				_cache.Remove(item.GetAmdPboControl());
				__set2.Remove(item.GetAmdPboControl());
				ApplyAmdPboControl(item.GetAmdPboControl(), item.GetNumber(), UserEditMode.ProgrammaticRefresh);
			}
			RemoveEntry3(item.GetAmdPboControl());
		}
		RunAction11();
		RunActionString(new string[12]
		{
			"ApplyPreviewText", "HasPendingApplyPlan", "CanApplyPpt", "CanApplyTdc", "CanApplyEdc", "CanApplyThermal", "PptBlockReason", "TdcBlockReason", "EdcBlockReason", "ThermalBlockReason",
			"ScalarBlockReason", "BoostBlockReason"
		});
	}

	private void RunAction11()
	{
		IReadOnlyList<ReasonModel7> reasonModel754 = GetReasonModel7();
		_hasPendingApplyPlan = reasonModel754.Where((ReasonModel7 reasonModel747) => reasonModel747.GetFlag4()).Select((ReasonModel7 reasonModel748) => reasonModel748.GetAmdPboControl()).ToArray();
		_exceptionHandler.RunAction("[AmdApplyPlan] trigger=Rebuild; selected_controls=" + string.Join(",", _cache.Keys.OrderBy((AmdPboControl amdPboControl49) => amdPboControl49)) + "; eligible_controls=" + string.Join(",", reasonModel754.Where((ReasonModel7 reasonModel750) => reasonModel750.GetFlag3()).Select((ReasonModel7 reasonModel751) => reasonModel751.GetAmdPboControl())) + "; pending_controls=" + string.Join(",", _hasPendingApplyPlan) + "; " + $"can_apply={_hasPendingApplyPlan.Length != 0}; " + "reason=" + string.Join("|", reasonModel754.Where((ReasonModel7 reasonModel752) => !reasonModel752.GetFlag4() && reasonModel752.GetFlag()).Select((ReasonModel7 reasonModel753) => $"{reasonModel753.GetAmdPboControl()}:{reasonModel753.Reason}")) + ";");
	}

	private IReadOnlyList<ReasonModel7> GetReasonModel7()
	{
		List<ReasonModel7> list = new List<ReasonModel7>();
		foreach (AmdPboControl value in Enum.GetValues(typeof(AmdPboControl)))
		{
			if ((uint)(value - 6) > 1u)
			{
				list.Add(AmdPboProductDesiredNotSetHelper.ResolveReasonModel7(value, ResolveInt64(value), CreateInt64(value), _cache.ContainsKey(value), ResolveControlModel2(value).Editable));
			}
		}
		return list;
	}

	private double CalculateValue(AmdPboControl amdPboControl)
	{
		return amdPboControl switch
		{
			AmdPboControl.Ppt => _pptWatts, 
			AmdPboControl.Tdc => _tdcAmps, 
			AmdPboControl.Edc => _edcAmps, 
			AmdPboControl.ThermalLimit => _thermalCelsius, 
			AmdPboControl.Scalar => _scalar.GetValueOrDefault(), 
			AmdPboControl.BoostOverride => _boostOverrideMhz.GetValueOrDefault(), 
			_ => 0.0, 
		};
	}

	private long? ResolveInt64(AmdPboControl amdPboControl)
	{
		double num = CalculateValue(amdPboControl);
		if (!double.IsNaN(num) && !double.IsInfinity(num))
		{
			double num2 = Math.Round(num);
			if (!(num2 < -9.223372036854776E+18) && num2 <= 9.223372036854776E+18)
			{
				return (long)num2;
			}
			return null;
		}
		return null;
	}

	private long? CreateInt64(AmdPboControl amdPboControl)
	{
		long value;
		return _cache2.TryGetValue(amdPboControl, out value) ? value : 0L;
	}

	private void RemoveEntry2(AmdPboControl amdPboControl, long? count)
	{
		if (count.HasValue)
		{
			_cache2[amdPboControl] = count.Value;
		}
		else
		{
			_cache2.Remove(amdPboControl);
		}
	}

	private void RemoveEntry3(AmdPboControl amdPboControl)
	{
		if (_cache.TryGetValue(amdPboControl, out var value))
		{
			long? num = ResolveInt64(amdPboControl);
			if (num.HasValue && num.Value == value && value == CreateInt64(amdPboControl))
			{
				_cache.Remove(amdPboControl);
			}
		}
	}

	private string FormatText4(AmdPboControl amdPboControl, string text)
	{
		VersionModel9 sessionPpt = _sessionPpt;
		int value = default(int);
		if (sessionPpt == null || !(sessionPpt.LastAcceptedValues?.TryGetValue(amdPboControl, out value)).GetValueOrDefault())
		{
			return LocalizationService.GetString("AmdPboSessionNotApplied");
		}
		return $"{value} {text}";
	}

	internal void ApplyVersionModel9(VersionModel9 versionModel9, uint? count, string text2)
	{
		string text3 = BoosterX.Core.CpuNameModelHelper.FormatText(_isContentVisible) + ":" + text2;
		bool flag = AmdPboRecoveryHelper.Matches(text2);
		if (_text != text3 || !flag)
		{
			_boostBaselineText = null;
		}
		_text = (flag ? text3 : null);
		if (versionModel9 != null && (versionModel9.BootIdentity != text2 || versionModel9.CpuKey != BoosterX.Core.CpuNameModelHelper2.FormatText(_isContentVisible)))
		{
			versionModel9 = null;
		}
		_boostBaselineText = (flag ? ResolveUInt32(versionModel9, _boostBaselineText ?? count) : null);
		CleanupResources2();
	}

	private static uint? ResolveUInt32(VersionModel9 versionModel9, uint? count)
	{
		uint? num = versionModel9?.BoostBaseMhz;
		if (num.HasValue)
		{
			return num.GetValueOrDefault();
		}
		if (versionModel9 != null && (versionModel9.LastAcceptedValues?.ContainsKey(AmdPboControl.BoostOverride)).GetValueOrDefault())
		{
			return null;
		}
		return count;
	}

	private static string FormatTextInt32(int? value, string text)
	{
		if (!value.HasValue)
		{
			return LocalizationService.GetString("AmdPboUnavailable");
		}
		return $"{value.Value:X}{text}";
	}

	private static string FormatTextBlockedMode2(BlockedMode2 blockedMode2)
	{
		return blockedMode2 switch
		{
			BlockedMode2.Blocked => "AmdPboControlQualificationStatusBlocked", 
			BlockedMode2.AcceptedAndEffectObserved => "AmdPboControlQualificationStatusObserved", 
			BlockedMode2.AcceptedButEffectUnclear => "AmdPboControlQualificationStatusUnclear", 
			BlockedMode2.CommandRejected => "AmdPboControlQualificationStatusRejected", 
			_ => "AmdPboControlQualificationStatusAmbiguous", 
		};
	}

	private uint CalculateValue2()
	{
		return _boostBaselineText.GetValueOrDefault();
	}

	private void ExecuteRefresh(object value)
	{
		RefreshAsync(enabled: false);
	}

	private bool CanExecuteRefresh(object value)
	{
		if (!IsBusy)
		{
			return !IsApplying;
		}
		return false;
	}

	private bool IsValidKeyValuePair(KeyValuePair<AmdPboControl, long> keyValuePair)
	{
		if (keyValuePair.Value >= -2147483648L && keyValuePair.Value <= 2147483647L && ResolveControlModel2(keyValuePair.Key).ProductEnabled && ResolveControlModel2(keyValuePair.Key).ReadbackAvailable)
		{
			return ResolveControlModel2(keyValuePair.Key).Range?.ContainsItem(keyValuePair.Value) ?? false;
		}
		return false;
	}

	private bool IsValidKeyValuePair2(KeyValuePair<AmdPboControl, int> keyValuePair)
	{
		if (ResolveControlModel2(keyValuePair.Key).ProductEnabled && ResolveControlModel2(keyValuePair.Key).ReadbackAvailable)
		{
			return ResolveControlModel2(keyValuePair.Key).Range?.ContainsItem(keyValuePair.Value) ?? false;
		}
		return false;
	}

	private CpuIdentityModel CreateCpuIdentityModel()
	{
		return new AmdCoD5ReadOnlyService().ResolveCpuIdentityModel(_isContentVisible, BoosterX.Core.AmdTopologyHelper.GetNormalizedCoreIndexModelManager(), AmdPboHardwareQualificationService.Validate());
	}
}
